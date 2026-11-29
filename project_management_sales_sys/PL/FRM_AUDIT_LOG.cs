using MaterialSkin.Controls;
using project_management_sales_sys.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.PL
{

    public partial class FRM_AUDIT_LOG : MaterialForm
    {
        private CLS_AUDIT_LOG clsAudit = new CLS_AUDIT_LOG();
        private CLS_AUDIT_LOG clsAuditSettings = new CLS_AUDIT_LOG();

        public FRM_AUDIT_LOG()
        {
            InitializeComponent();
            this.Load += FRM_AUDIT_LOG_Load;
            LoadScreensFilter();
            LoadAuditSettings();
            ApplyAutoCleanup();
            // أزرار أساسية
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnClose.Click += btnClose_Click;
            btnExporthtml.Click += btnExporthtml_Click;

            // أزرار جديدة

            btnSettings.Click += btnSettings_Click;

            // فلاتر جديدة
            cmbStatus.SelectedIndexChanged += Filter_Changed;
            cmbSeverity.SelectedIndexChanged += Filter_Changed;
            txtQuickSearch.KeyDown += txtQuickSearch_KeyDown;

            // الجدول
            dgvLogs.CellDoubleClick += dgvLogs_CellDoubleClick;
            dgvLogs.CellFormatting += dgvLogs_CellFormatting;
            dgvLogs.MouseDown += dgvLogs_MouseDown;

            // قائمة السياق (كليك يمين)
            mnuView.Click += mnuView_Click;
            mnuCopy.Click += mnuCopy_Click;
            mnuCopyDescription.Click += mnuCopyDescription_Click;
            mnuCopyOldValue.Click += mnuCopyOldValue_Click;
            mnuCopyNewValue.Click += mnuCopyNewValue_Click;
            mnuExportRow.Click += mnuExportRow_Click;
            mnuPrintRow.Click += mnuPrintRow_Click;
            mnuRefresh.Click += (s, e) => { LoadGrid(); LoadStatistics(); };

            // تعطيل عناصر القائمة عند عدم وجود صف محدد
            cmsAudit.Opening += CmsAudit_Opening;
            //btnSearch.Click += btnSearch_Click;
            //btnRefresh.Click += btnRefresh_Click;
            //btnClose.Click += btnClose_Click;
            //btnExporthtml.Click += btnExporthtml_Click;
            //dgvLogs.CellDoubleClick += dgvLogs_CellDoubleClick;
            //dgvLogs.CellFormatting += dgvLogs_CellFormatting;

            dgvLogs.AutoGenerateColumns = true;
            LoadGrid();
        }
        private void LoadAuditSettings()
        {
            DataTable dt = clsAudit.GetSettings();

            if (dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            bool autoCleanup = Convert.ToBoolean(row["AutoCleanup"]);
            int retentionDays = Convert.ToInt32(row["RetentionDays"]);
            int maxRows = Convert.ToInt32(row["MaxRows"]);
            int refreshSeconds = Convert.ToInt32(row["RefreshSeconds"]);

            // عدد السجلات المعروضة
            if (maxRows > 0)
                dgvLogs.RowTemplate.Height = dgvLogs.RowTemplate.Height;

            // التحديث التلقائي
            if (refreshSeconds > 0)
            {
                timer1.Interval = refreshSeconds * 1000;
                timer1.Enabled = autoCleanup;
            }

            // الحذف التلقائي
            if (autoCleanup)
            {
                clsAudit.CLEANUP_AUDIT_LOGS(retentionDays);
            }
        }
        private void FRM_AUDIT_LOG_Load(object sender, EventArgs e)
        {

            ApplyAutoCleanup();
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            LoadStatistics();
            LoadActionTypes();
            LoadUsersFilter();
            LoadModulesFilter();
            LoadScreensFilter();

            dgvLogs.AutoGenerateColumns = true;
            LoadGrid();

            new BL.CLS_AUDIT_LOG().LogAction(
    actionType: "عرض",
    screenName: "شاشة تدقيق العمليات",
    moduleName: "المراقبة",
    description: $"قام المستخدم {CLS_GLOBAL.CurrentUsername} بفتح شاشة سجل التدقيق وعرض العمليات",
    status: "نجاح",
    severity: "منخفض"
);
        }

        private void LoadStatistics()
        {
            try
            {
                DataTable dt = clsAudit.GetAuditStatistics();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblTotalLogs.Text = row["TotalLogs"].ToString();

                    lblTodayLogs.Text = row["TodayLogs"].ToString();

                    lblUsersCount.Text = row["UsersCount"].ToString();

                    lblErrorsCount.Text = row["ErrorCount"].ToString();
                }
                else
                {
                    lblTotalLogs.Text = "0";
                    lblTodayLogs.Text = "0";
                    lblUsersCount.Text = "0";
                    lblErrorsCount.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل إحصائيات سجل التدقيق:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LoadActionTypes()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("الكل");
            comboBox1.Items.AddRange(new object[] { "إضافة", "تعديل", "حذف", "إلغاء", "دخول", "خروج" });
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadUsersFilter()
        {
            DataTable dt = clsAudit.GetAuditUsers();

            DataRow allRow = dt.NewRow();
            allRow["USER_ID"] = DBNull.Value;
            allRow["USER_NAME"] = "الكل";
            dt.Rows.InsertAt(allRow, 0);

            cmbUser.DataSource = dt;
            cmbUser.DisplayMember = "USER_NAME";
            cmbUser.ValueMember = "USER_ID";
            cmbUser.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUser.SelectedIndex = 0;
        }

        // ملاحظة: القيم الفعلية بقاعدة البيانات هي "نجاح"/"فشل" (انظر دالة التلوين أدناه)
        private void LoadStatusFilter()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "الكل", "نجاح", "فشل" });
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.SelectedIndex = 0;
        }



        private void ApplyGridHeadersAndVisibility()
        {
            void SetHeader(string col, string text, bool visible = true)
            {
                if (dgvLogs.Columns.Contains(col))
                {
                    dgvLogs.Columns[col].HeaderText = text;
                    dgvLogs.Columns[col].Visible = visible;
                }
            }

            SetHeader("LOG_ID", "الرقم", false);
            SetHeader("USER_ID", "", false);
            SetHeader("USER_NAME", "المستخدم");
            SetHeader("ACTION_TYPE", "نوع العملية");
            SetHeader("SCREEN_NAME", "الشاشة");
            SetHeader("MODULE_NAME", "الوحدة");
            SetHeader("TABLE_NAME", "الجدول");
            SetHeader("RECORD_ID", "رقم السجل");
            SetHeader("DESCRIPTION", "الوصف");
            SetHeader("OLD_VALUE", "", false);
            SetHeader("NEW_VALUE", "", false);
            SetHeader("MACHINE_NAME", "الجهاز", false);
            SetHeader("IP_ADDRESS", "", false);
            SetHeader("ACTION_DATE", "التاريخ والوقت");
            SetHeader("SESSION_ID", "", false);
            SetHeader("STATUS", "الحالة");
            SetHeader("SEVERITY", "الخطورة");

            if (dgvLogs.Columns.Contains("ACTION_DATE"))
                dgvLogs.Columns["ACTION_DATE"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm";
        }

        private void LoadGrid()
        {
            DateTime? fromDate = dtpFrom.Value.Date;
            DateTime? toDate = dtpTo.Value.Date;

            int? userId = null;
            if (cmbUser.SelectedValue != null && cmbUser.SelectedValue != DBNull.Value)
                userId = Convert.ToInt32(cmbUser.SelectedValue);

            string actionType = (comboBox1.SelectedIndex <= 0) ? null : comboBox1.Text;
            string screenName = (txtScreenName.SelectedIndex <= 0) ? null : txtScreenName.Text;
            string moduleName = (txtModuleName.SelectedIndex <= 0) ? null : txtModuleName.Text;
            string status = (cmbStatus.SelectedIndex <= 0) ? null : cmbStatus.Text;
            string severity = (cmbSeverity.SelectedIndex <= 0) ? null : cmbSeverity.Text;

            long? recordId = null;
            if (long.TryParse(txtRecordID.Text, out long parsedId))
                recordId = parsedId;

            string quickSearch = string.IsNullOrWhiteSpace(txtQuickSearch.Text) ? null : txtQuickSearch.Text.Trim();

            DataTable dt = clsAudit.SearchAuditLog(
     fromDate, toDate, userId, actionType, screenName, moduleName,
     status, severity, recordId, quickSearch);

            DataTable settings = clsAudit.GetSettings();

            if (settings.Rows.Count > 0)
            {
                int maxRows = Convert.ToInt32(settings.Rows[0]["MaxRows"]);

                if (dt.Rows.Count > maxRows)
                {
                    DataTable temp = dt.Clone();

                    for (int i = 0; i < maxRows; i++)
                        temp.ImportRow(dt.Rows[i]);

                    dt = temp;
                }
            }

            dgvLogs.DataSource = dt;
            ApplyGridHeadersAndVisibility();
        }

        private void Filter_Changed(object sender, EventArgs e) => LoadGrid();

        private void txtQuickSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadGrid();
            }
        }
        private void dgvLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLogs.Rows[e.RowIndex];

            if (dgvLogs.Columns.Contains("STATUS"))
            {
                string status = row.Cells["STATUS"].Value?.ToString();

                if (status == "فشل")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (status == "نجاح")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }


            if (dgvLogs.Columns.Contains("SEVERITY"))
            {
                string severity = row.Cells["SEVERITY"].Value?.ToString();

                if (severity == "حرج")
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (severity == "مرتفع")
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                }
            }
        }
        // تحديد الصف تحت مؤشر الفأرة عند الكليك اليمين قبل فتح القائمة
        private void dgvLogs_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dgvLogs.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvLogs.ClearSelection();
                    dgvLogs.Rows[hit.RowIndex].Selected = true;
                    dgvLogs.CurrentCell = dgvLogs.Rows[hit.RowIndex].Cells[Math.Max(hit.ColumnIndex, 0)];
                }
            }
        }

        private void CmsAudit_Opening(object sender, CancelEventArgs e)
        {
            bool hasSelection = dgvLogs.CurrentRow != null && dgvLogs.CurrentRow.DataBoundItem != null;
            mnuView.Enabled = hasSelection;
            mnuCopy.Enabled = hasSelection;
            mnuCopyDescription.Enabled = hasSelection;
            mnuCopyOldValue.Enabled = hasSelection;
            mnuCopyNewValue.Enabled = hasSelection;
            mnuExportRow.Enabled = hasSelection;
            mnuPrintRow.Enabled = hasSelection;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MaterialSkin.Controls.MaterialMessageBox.Show(
                    "تاريخ البداية أكبر من تاريخ النهاية، الرجاء التصحيح.", "تنبيه");
                return;
            }
            LoadGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            comboBox1.SelectedIndex = 0;
            cmbUser.SelectedIndex = 0;
            txtScreenName.SelectedIndex = 0;
            txtModuleName.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            cmbSeverity.SelectedIndex = 0;
            txtRecordID.Text = string.Empty;
            txtQuickSearch.Text = string.Empty;
            LoadGrid();
            LoadStatistics();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExporthtml_Click(object sender, EventArgs e)
        {
            if (dgvLogs.Rows.Count == 0)
            {
                MaterialSkin.Controls.MaterialMessageBox.Show("لا توجد بيانات لتصديرها.", "تنبيه");
                return;
            }

            var sb = new System.Text.StringBuilder();
            sb.Append("<html dir='rtl'><head><meta charset='utf-8'>");
            sb.Append("<style>table{border-collapse:collapse;width:100%;font-family:Tahoma}");
            sb.Append("td,th{border:1px solid #999;padding:6px;font-size:13px}</style></head><body>");
            sb.Append("<h3>سجل العمليات / التدقيق</h3><table><tr>");

            foreach (DataGridViewColumn col in dgvLogs.Columns)
                if (col.Visible) sb.Append("<th>" + col.HeaderText + "</th>");
            sb.Append("</tr>");

            foreach (DataGridViewRow row in dgvLogs.Rows)
            {
                sb.Append("<tr>");
                foreach (DataGridViewColumn col in dgvLogs.Columns)
                    if (col.Visible) sb.Append("<td>" + row.Cells[col.Index].Value + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table></body></html>");

            string path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "AuditLog_" + DateTime.Now.Ticks + ".html");
            System.IO.File.WriteAllText(path, sb.ToString(), System.Text.Encoding.UTF8);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
            {
                UseShellExecute = true
            });
        }

        private void dgvLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView rowView = (DataRowView)dgvLogs.Rows[e.RowIndex].DataBoundItem;
            if (rowView == null) return;

            long logId = Convert.ToInt64(rowView["LOG_ID"]);
            DataTable detail = clsAudit.GetAuditLogById(logId);
            if (detail.Rows.Count == 0) return;

            DataRow r = detail.Rows[0];
            string message =
                "الوصف: " + r["DESCRIPTION"] + Environment.NewLine + Environment.NewLine +
                "القيمة قبل التعديل:" + Environment.NewLine + (r["OLD_VALUE"] == DBNull.Value ? "-" : r["OLD_VALUE"].ToString()) + Environment.NewLine + Environment.NewLine +
                "القيمة بعد التعديل:" + Environment.NewLine + (r["NEW_VALUE"] == DBNull.Value ? "-" : r["NEW_VALUE"].ToString()) + Environment.NewLine + Environment.NewLine +
                "الجهاز: " + r["MACHINE_NAME"] + " | IP: " + r["IP_ADDRESS"];

            MessageBox.Show(message, "تفاصيل العملية رقم " + logId,
                MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
        private void LoadModulesFilter()
        {
            txtModuleName.Items.Clear();
            txtModuleName.Items.Add("الكل");
            txtModuleName.Items.AddRange(new object[]
            {
        "المخازن", "المبيعات", "المشتريات", "الإعدادات", "الحسابات"
            });
            txtModuleName.SelectedIndex = 0;
            txtModuleName.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadScreensFilter()
        {
            txtScreenName.Items.Clear();
            txtScreenName.Items.Add("الكل");
            txtScreenName.Items.AddRange(new object[]
            {
     "شاشة الأصناف","شاشة إضافة التصنيفات","شاشة إضافة الوحدات","شاشة المخازن",
                "شاشة الصرف الرئيسي","شاشة إتلاف الأصناف","شاشة نقاط البيع","شاشة إضافة العملاء",
                "شاشة خدمة العملاء","شاشة الموردين","شاشة التوريد الرئيسي","شاشة فواتير المشتريات",
                "شاشة مرتجعات المشتريات","شاشة تسجيل الدخول","شاشة المستخدمين","شاشة إعدادات النظام",
                "شاشة العملات","شاشة التدفق النقدي"

            });
            txtScreenName.SelectedIndex = 0;
            txtScreenName.DropDownStyle = ComboBoxStyle.DropDownList;

            // txtRecordId.DropDownStyle = ComboBoxStyle.DropDown;
            // txtRecordId.Items.Clear();
        }

        //private void btnDeleteAll_Click(object sender, EventArgs e)
        //{
        //    var confirm = MessageBox.Show(
        //        "سيتم حذف كامل سجل التدقيق نهائيًا ولا يمكن التراجع عن ذلك.\nهل أنت متأكد من المتابعة؟",
        //        "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        //    if (confirm != DialogResult.Yes) return;

        //    try
        //    {
        //        clsAudit.DeleteAllAuditLogs();

        //        // نسجّل عملية الحذف نفسها (يُنشأ كسجل جديد بعد التفريغ)
        //        clsAudit.LogAction(
        //            actionType: "حذف",
        //            screenName: "شاشة تدقيق العمليات",
        //            moduleName: "المراقبة",
        //            description: $"قام المستخدم {CLS_GLOBAL.CurrentUsername} بحذف كامل سجل التدقيق",
        //            status: "نجاح",
        //            severity: "مرتفع");

        //        LoadGrid();
        //        LoadStatistics();
        //        MaterialSkin.Controls.MaterialMessageBox.Show("تم حذف سجل التدقيق بالكامل.", "تم");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}





        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!CanDeleteAudit())
            {
                MessageBox.Show(
                    "لا تملك صلاحية حذف سجل التدقيق.",
                    "صلاحيات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            else
            {
                MessageBox.Show(
                    "الواجه لازالت في وضع التطوير " +
                    " ",
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                FRM_AUDIT_LOG_Settings FRM = new FRM_AUDIT_LOG_Settings();
                FRM.ShowDialog(this);
            }

        }



        private DataRowView GetSelectedRowView()
        {
            if (dgvLogs.CurrentRow == null) return null;
            return dgvLogs.CurrentRow.DataBoundItem as DataRowView;
        }

        private void ShowLogDetails(long logId)
        {
            DataTable detail = clsAudit.GetAuditLogById(logId);
            if (detail.Rows.Count == 0) return;

            DataRow r = detail.Rows[0];
            string message =
                "الوصف: " + r["DESCRIPTION"] + Environment.NewLine + Environment.NewLine +
                "القيمة قبل التعديل:" + Environment.NewLine + (r["OLD_VALUE"] == DBNull.Value ? "-" : r["OLD_VALUE"].ToString()) + Environment.NewLine + Environment.NewLine +
                "القيمة بعد التعديل:" + Environment.NewLine + (r["NEW_VALUE"] == DBNull.Value ? "-" : r["NEW_VALUE"].ToString()) + Environment.NewLine + Environment.NewLine +
                "الجهاز: " + r["MACHINE_NAME"] + " | IP: " + r["IP_ADDRESS"];

            MessageBox.Show(message, "تفاصيل العملية رقم " + logId,
                MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }



        private void mnuView_Click(object sender, EventArgs e)
        {
            var rowView = GetSelectedRowView();
            if (rowView == null) return;
            ShowLogDetails(Convert.ToInt64(rowView["LOG_ID"]));
        }

        private void mnuCopy_Click(object sender, EventArgs e)
        {
            if (dgvLogs.CurrentRow == null) return;

            var sb = new StringBuilder();
            foreach (DataGridViewColumn col in dgvLogs.Columns)
            {
                if (!col.Visible) continue;
                sb.Append(dgvLogs.CurrentRow.Cells[col.Index].Value).Append('\t');
            }
            Clipboard.SetText(sb.ToString().TrimEnd('\t'));
        }

        private void CopyField(string columnName)
        {
            var rowView = GetSelectedRowView();
            if (rowView == null) return;
            if (!dgvLogs.Columns.Contains(columnName)) return;

            object val = rowView[columnName];
            Clipboard.SetText(val == DBNull.Value ? "" : val.ToString());
        }

        private void mnuCopyDescription_Click(object sender, EventArgs e) => CopyField("DESCRIPTION");
        private void mnuCopyOldValue_Click(object sender, EventArgs e) => CopyField("OLD_VALUE");
        private void mnuCopyNewValue_Click(object sender, EventArgs e) => CopyField("NEW_VALUE");

        private void mnuExportRow_Click(object sender, EventArgs e)
        {
            if (dgvLogs.CurrentRow == null) return;
            string html = BuildHtmlTable("سجل عملية مفردة", new[] { dgvLogs.CurrentRow });
            OpenHtmlInBrowser(html, "AuditLogRow");
        }

        private void mnuPrintRow_Click(object sender, EventArgs e)
        {
            // أبسط تنفيذ متسق مع آلية التصدير الحالية: يفتح الصف كصفحة HTML
            // ليقوم المستخدم بالطباعة عبر متصفحه (Ctrl+P).
            if (dgvLogs.CurrentRow == null) return;
            string html = BuildHtmlTable("طباعة عملية", new[] { dgvLogs.CurrentRow });
            OpenHtmlInBrowser(html, "AuditLogPrint");
        }


        private string BuildHtmlTable(string title, IEnumerable<DataGridViewRow> rows)
        {
            var sb = new StringBuilder();
            sb.Append("<html dir='rtl'><head><meta charset='utf-8'>");
            sb.Append("<style>table{border-collapse:collapse;width:100%;font-family:Tahoma}");
            sb.Append("td,th{border:1px solid #999;padding:6px;font-size:13px}</style></head><body>");
            sb.Append($"<h3>{title}</h3><table><tr>");

            foreach (DataGridViewColumn col in dgvLogs.Columns)
                if (col.Visible) sb.Append("<th>" + col.HeaderText + "</th>");
            sb.Append("</tr>");

            foreach (DataGridViewRow row in rows)
            {
                sb.Append("<tr>");
                foreach (DataGridViewColumn col in dgvLogs.Columns)
                    if (col.Visible) sb.Append("<td>" + row.Cells[col.Index].Value + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table></body></html>");
            return sb.ToString();
        }

        private void OpenHtmlInBrowser(string html, string fileNamePrefix)
        {
            string path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), $"{fileNamePrefix}_{DateTime.Now.Ticks}.html");
            System.IO.File.WriteAllText(path, html, Encoding.UTF8);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
            {
                UseShellExecute = true
            });
        }


        private bool CanDeleteAudit()
        {
            DataTable dt = clsAudit.GetSettings();

            if (dt.Rows.Count == 0)
                return true;

            bool adminOnly = Convert.ToBoolean(dt.Rows[0]["AdminOnlyDelete"]);

            if (!adminOnly)
                return true;

            return CLS_GLOBAL.CurrentRole == "Admin";
        }
        private void HEADER_Paint(object sender, PaintEventArgs e)
        {

        }

        //private void label3_Click(object sender, EventArgs e)
        //{

        //}

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void MAIN_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void label6_Click(object sender, EventArgs e)
        //{

        //}

        private void iconPictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click_1(object sender, EventArgs e)
        {


        }
        private void ApplyAutoCleanup()
        {
            DataTable dt = clsAudit.GetSettings();

            if (dt.Rows.Count == 0)
                return;

            bool autoCleanup = Convert.ToBoolean(dt.Rows[0]["AutoCleanup"]);

            if (!autoCleanup)
                return;

            int retentionDays = Convert.ToInt32(dt.Rows[0]["RetentionDays"]);

            clsAudit.CLEANUP_AUDIT_LOGS(retentionDays);
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
//    } } 
//hdhdhhdhdhd
