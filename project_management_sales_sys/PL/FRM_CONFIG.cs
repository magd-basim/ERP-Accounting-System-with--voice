using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Data.Sql;
using Microsoft.Data.SqlClient;
using MimeKit;
using Org.BouncyCastle.Tls;
using project_management_sales_sys.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.PL
{
    public partial class FRM_CONFIG : MaterialForm
    {
        public FRM_CONFIG()
        {
            InitializeComponent();

            txtServer.Text = Properties.Settings.Default.ServerName;
            txtServerIp.Text = Properties.Settings.Default.ServerIp;
            combintance.Text = Properties.Settings.Default.Instance;

            // تحقق: القيمة المحفوظة يجب أن تكون اسم قاعدة بيانات فقط، وليست مسار ملف (.mdf)
            string savedDb = Properties.Settings.Default.Database;
            if (!string.IsNullOrWhiteSpace(savedDb) && !savedDb.Contains("\\") && !savedDb.EndsWith(".mdf", StringComparison.OrdinalIgnoreCase))
            {
                cmbDatabase.Text = savedDb;
            }
            else
            {
                cmbDatabase.Text = "";
            }

            if (Properties.Settings.Default.Mode == "SQL")
            {
                rbSQL.Checked = true;
                txtID.Text = Properties.Settings.Default.ID;

                string savedPassword = Properties.Settings.Default.SetupPassword;

                if (string.IsNullOrEmpty(savedPassword))
                {
                    txtPWD.Text = "";
                }
                else
                {
                    try
                    {
                        txtPWD.Text = SecureStorage.Decrypt(savedPassword);
                    }
                    catch
                    {
                        txtPWD.Text = savedPassword;
                    }
                }
            }
            else
            {
                rbWindows.Checked = true;
                txtID.Clear();
                txtPWD.Clear();
                txtID.ReadOnly = true;
                txtPWD.ReadOnly = true;
            }

            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                txtServer.Text = Environment.MachineName;
            }
        }

        private async void FRM_CONFIG_Load(object sender, EventArgs e)
        {
            numport.Maximum = 65535;
            numport.Value = Properties.Settings.Default.Port > 0 ? Properties.Settings.Default.Port : 1433;
            cmbSecurityProtocol.SelectedIndex = 0;

            if (Properties.Settings.Default.ConnectionType >= 0 &&
                Properties.Settings.Default.ConnectionType < cmbConnectionType.Items.Count)
            {
                cmbConnectionType.SelectedIndex = Properties.Settings.Default.ConnectionType;
            }
            else
            {
                cmbConnectionType.SelectedIndex = 0;
            }

            txtServerIp.Text = Properties.Settings.Default.ServerIp;
            chkEncryptConnection.Checked = Properties.Settings.Default.EncryptConnection;
            chkTrustServerCertificate.Checked = Properties.Settings.Default.TrustServerCertificate;

            UpdateFieldsVisibility();
            UpdateStatusIndicator(false, "غير متصل");

            chkAutoReconnect.Checked = Properties.Settings.Default.AutoReconnect;
            chkTestConnectionOnStartup.Checked = Properties.Settings.Default.CheckOnStartup;

            // 1. اكتشاف نسخ SQL في الخلفية دون تجميد الواجهة
            if (cmbConnectionType.SelectedIndex == 0)
            {
                _ = LoadSqlInstancesAsync();
            }

            // 2. جلب قواعد البيانات فقط إذا لم يكن أول تشغيل وكانت بيانات السيرفر مضبوطة مسبقاً
            if (!Properties.Settings.Default.IsFirstRun && !string.IsNullOrWhiteSpace(Properties.Settings.Default.ServerName))
            {
                await LoadDatabasesAsync(showError: false);
            }

            if (chkTestConnectionOnStartup.Checked && !Properties.Settings.Default.IsFirstRun)
            {
                btnTestConnection_Click(sender, e);
            }
        }

        private void UpdateFieldsVisibility()
        {
            bool isRemote = cmbConnectionType.SelectedIndex == 1;

            txtServer.Enabled = !isRemote;
            combintance.Enabled = !isRemote;
            txtServerIp.Enabled = isRemote;
        }

        private void cmbConnectionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFieldsVisibility();

            if (cmbConnectionType.SelectedIndex == 0)
            {
                _ = LoadSqlInstancesAsync();
            }

            if (cmbConnectionType.SelectedIndex == 1)
            {
                cmdDatabaseLast.Items.Clear();
            }
        }

        private void rbWindows_CheckedChanged(object sender, EventArgs e)
        {
            if (rbWindows.Checked)
            {
                txtID.ReadOnly = true;
                txtPWD.ReadOnly = true;
                txtID.Text = "";
                txtPWD.Text = "";
            }
        }

        private void rbSQL_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSQL.Checked)
            {
                txtID.ReadOnly = false;
                txtPWD.ReadOnly = false;
                txtID.Text = "AppUser";
            }
        }

        private string BuildConnectionString()
        {
            string dataSource;

            if (cmbConnectionType.SelectedIndex == 1)
            {
                dataSource = txtServerIp.Text.Trim();
            }
            else
            {
                dataSource = txtServer.Text.Trim();
                string instance = combintance.Text.Trim();

                if (!string.IsNullOrWhiteSpace(instance))
                {
                    dataSource += "\\" + instance;
                }
            }

            dataSource += "," + numport.Value;

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = dataSource,
                InitialCatalog = cmbDatabase.Text.Trim(),
                ConnectTimeout = 10
            };

            if (rbWindows.Checked)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;
                builder.UserID = txtID.Text.Trim();
                builder.Password = txtPWD.Text.Trim();
            }

            builder.Encrypt = chkEncryptConnection.Checked;
            builder.TrustServerCertificate = chkTrustServerCertificate.Checked;

            return builder.ConnectionString;
        }

        private async Task LoadDatabasesAsync(bool showError = true)
        {
            string connString = BuildConnectionStringWithoutDatabase();

            try
            {
                var databases = await Task.Run(() =>
                {
                    var list = new List<string>();
                    using (SqlConnection con = new SqlConnection(connString))
                    {
                        con.Open();
                        string sql = @"
                            SELECT name 
                            FROM sys.databases
                            ORDER BY name";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(reader["name"].ToString());
                            }
                        }
                    }
                    return list;
                });

                if (this.IsDisposed) return;

                cmdDatabaseLast.Items.Clear();
                foreach (var db in databases)
                {
                    cmdDatabaseLast.Items.Add(db);
                }
            }
            catch (Exception ex)
            {
                if (showError)
                {
                    MessageBox.Show("تعذر جلب قائمة قواعد البيانات:\n" + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("LoadDatabasesAsync: " + ex.Message);
                }
            }
        }

        private string BuildConnectionStringWithoutDatabase()
        {
            string dataSource;

            if (cmbConnectionType.SelectedIndex == 1)
            {
                dataSource = txtServerIp.Text.Trim();
            }
            else
            {
                dataSource = txtServer.Text.Trim();
                string instance = combintance.Text.Trim();

                if (!string.IsNullOrWhiteSpace(instance))
                {
                    dataSource += "\\" + instance;
                }
            }

            dataSource += "," + numport.Value;

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = dataSource,
                InitialCatalog = "master",
                ConnectTimeout = 10
            };

            if (rbWindows.Checked)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;
                builder.UserID = txtID.Text.Trim();
                builder.Password = txtPWD.Text.Trim();
            }

            builder.Encrypt = chkEncryptConnection.Checked;
            builder.TrustServerCertificate = chkTrustServerCertificate.Checked;

            return builder.ConnectionString;
        }

        private void cmdDatabaseLast_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDatabase.Text = cmdDatabaseLast.Text;
        }

        private void UpdateStatusIndicator(bool isConnected, string text)
        {
            lblStatusText.Text = text;

            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Color dotColor = isConnected ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
                using (SolidBrush brush = new SolidBrush(dotColor))
                {
                    g.FillEllipse(brush, 10, (pictureBox1.Height / 2) - 15, 30, 30);
                }
            }
            pictureBox1.Image = bmp;
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void rbLocal_CheckedChanged(object sender, EventArgs e) { }
        private void txtPWD_TextChanged(object sender, EventArgs e) { }

        private void btnTogglePwd_Click(object sender, EventArgs e)
        {
            txtPWD.PasswordChar = (txtPWD.PasswordChar == '\0') ? '●' : '\0';
        }

        private async Task LoadSqlInstancesAsync()
        {
            string currentServer = txtServer.Text.Trim();

            try
            {
                var instances = await Task.Run(() =>
                {
                    var list = new List<string>();
                    DataTable dt = SqlDataSourceEnumerator.Instance.GetDataSources();

                    foreach (DataRow row in dt.Rows)
                    {
                        string server = row["ServerName"]?.ToString() ?? "";
                        string instance = row["InstanceName"]?.ToString() ?? "";

                        if (server.Equals(currentServer, StringComparison.OrdinalIgnoreCase) &&
                            !string.IsNullOrWhiteSpace(instance))
                        {
                            list.Add(instance);
                        }
                    }
                    return list;
                });

                if (this.IsDisposed) return;

                combintance.Items.Clear();
                foreach (var inst in instances)
                {
                    combintance.Items.Add(inst);
                }

                if (combintance.Items.Count > 0 && string.IsNullOrWhiteSpace(combintance.Text))
                    combintance.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("تعذر اكتشاف نسخ SQL المحلية: " + ex.Message);
            }
        }

        private void LoadDatabaseInfo()
        {
            try
            {
                string connString = BuildConnectionString();

                using (SqlConnection con = new SqlConnection(connString))
                {
                    con.Open();

                    lblDbNameValue.Text = string.IsNullOrWhiteSpace(cmbDatabase.Text) ? "-" : cmbDatabase.Text;

                    string sizeQuery = @"
                        SELECT CAST(SUM(size) * 8.0 / 1024 AS DECIMAL(10,2)) AS SizeMB
                        FROM sys.master_files
                        WHERE database_id = DB_ID(@dbName)";

                    using (SqlCommand cmdSize = new SqlCommand(sizeQuery, con))
                    {
                        cmdSize.Parameters.AddWithValue("@dbName", cmbDatabase.Text);
                        object result = cmdSize.ExecuteScalar();
                        lblDbSizeValue.Text = (result != null && result != DBNull.Value)
                            ? $"{result} MB"
                            : "-";
                    }

                    using (SqlCommand cmdTables = new SqlCommand("SELECT COUNT(*) FROM sys.tables", con))
                    {
                        lblTablesCountValue.Text = cmdTables.ExecuteScalar().ToString();
                    }

                    using (SqlCommand cmdProc = new SqlCommand("SELECT COUNT(*) FROM sys.procedures", con))
                    {
                        lblProceduresCountValue.Text = cmdProc.ExecuteScalar().ToString();
                    }

                    using (SqlCommand cmdViews = new SqlCommand("SELECT COUNT(*) FROM sys.views", con))
                    {
                        lblViewsCountValue.Text = cmdViews.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                lblDbNameValue.Text = "-";
                lblDbSizeValue.Text = "-";
                lblTablesCountValue.Text = "-";
                lblProceduresCountValue.Text = "-";
                lblViewsCountValue.Text = "-";

                System.Diagnostics.Debug.WriteLine("خطأ بجلب معلومات قاعدة البيانات: " + ex.Message);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbConnectionType.SelectedIndex == 1 && string.IsNullOrWhiteSpace(txtServerIp.Text))
            {
                MessageBox.Show("الرجاء إدخال عنوان الخادم عن بعد (IP) قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServerIp.Focus();
                return;
            }

            if (cmbConnectionType.SelectedIndex == 0 && string.IsNullOrWhiteSpace(txtServer.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم الخادم قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServer.Focus();
                return;
            }

            if (cmbDatabase.SelectedIndex == -1 && string.IsNullOrWhiteSpace(cmbDatabase.Text))
            {
                MessageBox.Show("الرجاء اختيار قاعدة بيانات من القائمة قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbSQL.Checked && (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(txtPWD.Text)))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور لوضع مصادقة SQL.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ اختبار الاتصال الفعلي قبل الحفظ
            try
            {
                lblStatusText.Text = "جاري التحقق من الاتصال قبل الحفظ...";
                this.Refresh();

                using (SqlConnection testConn = new SqlConnection(BuildConnectionString()))
                {
                    await testConn.OpenAsync();
                }

                UpdateStatusIndicator(true, "متصل بنجاح");
            }
            catch (Exception ex)
            {
                UpdateStatusIndicator(false, "فشل الاتصال");
                MessageBox.Show("لا يمكن حفظ الإعدادات لأن الاتصال بقاعدة البيانات فشل:\n\n" + ex.Message,
                    "فشل الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // إيقاف كامل: لا حفظ ولا إغلاق للشاشة
            }

            try
            {
                Properties.Settings.Default.ServerName = txtServer.Text.Trim();
                Properties.Settings.Default.Database = cmbDatabase.Text.Trim();
                Properties.Settings.Default.Mode = rbSQL.Checked ? "SQL" : "Windows";
                Properties.Settings.Default.Instance = combintance.Text.Trim();
                Properties.Settings.Default.ServerIp = txtServerIp.Text.Trim();
                Properties.Settings.Default.ConnectionType = cmbConnectionType.SelectedIndex;
                Properties.Settings.Default.Port = (int)numport.Value;
                Properties.Settings.Default.EncryptConnection = chkEncryptConnection.Checked;
                Properties.Settings.Default.TrustServerCertificate = chkTrustServerCertificate.Checked;
                Properties.Settings.Default.AutoReconnect = chkAutoReconnect.Checked;
                Properties.Settings.Default.CheckOnStartup = chkTestConnectionOnStartup.Checked;

                if (chkRememberCredentials.Checked)
                {
                    Properties.Settings.Default.ID = txtID.Text;
                    Properties.Settings.Default.SetupPassword = chkEncryptConnectionString.Checked
                        ? SecureStorage.Encrypt(txtPWD.Text)
                        : txtPWD.Text;
                }
                else
                {
                    Properties.Settings.Default.ID = "";
                    Properties.Settings.Default.SetupPassword = "";
                }

                Properties.Settings.Default.IsFirstRun = false;
                Properties.Settings.Default.Save();

                new BL.CLS_AUDIT_LOG().LogAction(
                    actionType: "احفظ الاعدادات لاتصال",
                    screenName: "إعدادات الاتصال بقاعدة البيانات",
                    moduleName: "Connection Manager",
                    tableName: "SQL Server",
                    recordId: 0,
                    description: "تم حفظ إعدادات الاتصال بقاعدة البيانات بنجاح.",
                    oldValue: null,
                    newValue:
                        $"اسم الخادم: {txtServer.Text}{Environment.NewLine}" +
                        $"عنوان الخادم: {txtServerIp.Text}{Environment.NewLine}" +
                        $"رقم المنفذ: {numport.Text}{Environment.NewLine}" +
                        $"قاعدة البيانات: {cmbDatabase.Text}{Environment.NewLine}" +
                        $"نوع المصادقة: {cmbConnectionType.Text}{Environment.NewLine}" +
                        $"SQL Session ID: {CLS_GLOBAL.CurrentSqlSessionID}"
                );

                MessageBox.Show("تم حفظ إعدادات الاتصال بنجاح! سيتم اعتماد الإعدادات الجديدة عند تشغيل النظام.",
                    "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الإعدادات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtServerIp.Text) && cmbConnectionType.SelectedIndex == 1)
            {
                MessageBox.Show("الرجاء إدخال عنوان الـ IP الخاص بالخادم عن بعد أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbDatabase.Text))
            {
                MessageBox.Show("الرجاء كتابة اسم قاعدة البيانات المراد الاتصال بها أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDatabase.Focus();
                return;
            }

            string connString = BuildConnectionString();
            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    lblStatusText.Text = "جاري الفحص...";
                    this.Refresh();

                    await connection.OpenAsync();

                    LoadDatabaseInfo();
                    await LoadDatabasesAsync(showError: false);

                    // ✅ التعديل هنا: لا يسجّل في سجل التدقيق إلا إذا كانت الإعدادات محفوظة مسبقاً
                    if (!Properties.Settings.Default.IsFirstRun && !string.IsNullOrWhiteSpace(Properties.Settings.Default.ServerName))
                    {
                        new BL.CLS_AUDIT_LOG().LogAction(
                            actionType: "اختبار الاتصال",
                            screenName: "إعدادات الاتصال بقاعدة البيانات",
                            moduleName: "Connection Manager",
                            tableName: "SQL Server",
                            recordId: 0,
                            description: "تم اختبار الاتصال بقاعدة البيانات بنجاح.",
                            oldValue: null,
                            newValue:
                                $"اسم الخادم: {txtServer.Text}{Environment.NewLine}" +
                                $"عنوان الخادم: {txtServerIp.Text}{Environment.NewLine}" +
                                $"رقم المنفذ: {numport.Text}{Environment.NewLine}" +
                                $"قاعدة البيانات: {cmbDatabase.Text}{Environment.NewLine}" +
                                $"نوع المصادقة: {cmbConnectionType.Text}{Environment.NewLine}" +
                                $"SQL Session ID: {CLS_GLOBAL.CurrentSqlSessionID}"
                        );
                    }

                    UpdateStatusIndicator(true, "متصل بنجاح");
                    MessageBox.Show("تم الاتصال بقاعدة البيانات (" + cmbDatabase.Text + ") بنجاح!", "نجاح فحص الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    UpdateStatusIndicator(false, "فشل الاتصال");
                    MessageBox.Show("لم نتمكن من الاتصال بالخادم عن بعد.\n\nتأكد من:\n1. أن تطبيق Tailscale يعمل على هذا الجهاز وجهاز السيرفر.\n2. صحة الـ IP وبيانات الحساب.\n3. فتح بورت 1433 في جدار حماية السيرفر.\n\nتفاصيل الخطأ: " + ex.Message, "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}