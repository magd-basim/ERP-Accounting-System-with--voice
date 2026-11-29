using MaterialSkin.Controls;
using project_management_sales_sys.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.PL
{
    public partial class FRM_AUDIT_LOG_Settings : MaterialForm
    {
        CLS_AUDIT_LOG audit = new CLS_AUDIT_LOG();
        public FRM_AUDIT_LOG_Settings()
        {
            InitializeComponent();

            Load += FRM_AUDIT_LOG_Settings_Load;

            btnSave.Click += btnSave_Click;
            btnClose.Click += btnClose_Click;
            btnRestoreDefaults.Click += btnRestoreDefaults_Click;

            btnDeleteBeforeDate.Click += btnDeleteBeforeDate_Click;
            btnDeleteRange.Click += btnDeleteRange_Click;
            btnDeleteAll.Click += btnDeleteAll_Click;
            btnCleanupNow.Click += btnCleanupNow_Click;

            tmrAutoRefresh.Tick += tmrAutoRefresh_Tick;
        }



        private void FRM_AUDIT_LOG_Settings_Load(object sender, EventArgs e)
        {
            LoadSettings();
            LoadAuditInformation();
        }



        private void LoadSettings()
        {
            DataTable dt = audit.GetSettings();

            if (dt.Rows.Count > 0)
            {
                numRetentionDays.Value =
                    Convert.ToInt32(dt.Rows[0]["RetentionDays"]);

                chkEnableAutoCleanup.Checked =
                    Convert.ToBoolean(dt.Rows[0]["AutoCleanup"]);
            }
        }



        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                bool result = audit.SaveSettings(
                    (int)numRetentionDays.Value,
                    chkEnableAutoCleanup.Checked,
                    chkBackupBeforeDelete.Checked,
                    chkAdminOnlyDelete.Checked,
                    (int)numMaxRows.Value,
                    (int)numRefreshSeconds.Value,
                    CLS_GLOBAL.CurrentUsername
                );


                if (result)
                {
                    MessageBox.Show(
                        "تم حفظ إعدادات سجل التدقيق بنجاح",
                        "حفظ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadSettings();
                }
                else
                {
                    MessageBox.Show(
                        "فشل حفظ إعدادات سجل التدقيق",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء حفظ الإعدادات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDeleteBeforeDate_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    $"سيتم حذف جميع السجلات قبل تاريخ {dtpDeleteBefore.Value:yyyy/MM/dd}\nهل تريد المتابعة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }


                bool result = audit.DeleteBeforeDate(
                    dtpDeleteBefore.Value.Date
                );


                if (result)
                {
                    MessageBox.Show(
                        "تم حذف السجلات المحددة بنجاح",
                        "تم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadAuditInformation();
                }
                else
                {
                    MessageBox.Show(
                        "لم يتم حذف السجلات",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء الحذف:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnRestoreDefaults_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "هل تريد استعادة الإعدادات الافتراضية؟",
                    "تأكيد",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;


                // سياسة الاحتفاظ
                numRetentionDays.Value = 30;
                chkEnableAutoCleanup.Checked = false;

                // الحذف
                chkBackupBeforeDelete.Checked = false;
                chkAdminOnlyDelete.Checked = true;


                // العرض
                numMaxRows.Value = 100;
                numRefreshSeconds.Value = 60;


                MessageBox.Show(
                    "تمت استعادة القيم الافتراضية، اضغط حفظ لتطبيقها.",
                    "استعادة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء استعادة الإعدادات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //private void btnDeleteBeforeDate_Click(object sender, EventArgs e)
        //{

        //    bool result =
        //        audit.DeleteBeforeDate(
        //            dtpDeleteBefore.Value);


        //    if (result)
        //    {
        //        MessageBox.Show("تم حذف السجلات بنجاح");
        //        LoadAuditInformation();
        //    }

        //}



        //private void btnDeleteRange_Click(object sender, EventArgs e)
        //{

        //    bool result =
        //        audit.DeleteBetweenDates(
        //            dtpDeleteFrom.Value,
        //            dtpDeleteTo.Value);


        //    if (result)
        //    {
        //        MessageBox.Show("تم حذف السجلات بين التاريخين");
        //        LoadAuditInformation();
        //    }

        //}
        private void btnDeleteRange_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkBackupBeforeDelete.Checked)
                {
                    BackupAuditLog();
                }
                if (dtpDeleteFrom.Value.Date > dtpDeleteTo.Value.Date)
                {
                    MessageBox.Show(
                        "تاريخ البداية يجب أن يكون قبل تاريخ النهاية",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                DialogResult confirm = MessageBox.Show(
                    $"سيتم حذف السجلات من {dtpDeleteFrom.Value:yyyy/MM/dd} إلى {dtpDeleteTo.Value:yyyy/MM/dd}\nهل تريد المتابعة؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);


                if (confirm != DialogResult.Yes)
                    return;


                bool result = audit.DeleteBetweenDates(
                    dtpDeleteFrom.Value.Date,
                    dtpDeleteTo.Value.Date
                );


                if (result)
                {
                    MessageBox.Show(
                        "تم حذف السجلات بين التاريخين بنجاح",
                        "تم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadAuditInformation();
                }
                else
                {
                    MessageBox.Show(
                        "لم يتم حذف أي سجلات",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء حذف النطاق:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnDeleteAll_Click(object sender, EventArgs e)
        {

            try
            {

                if (chkBackupBeforeDelete.Checked)
                {
                    BackupAuditLog();
                }
                DialogResult confirm = MessageBox.Show(
                    "سيتم حذف جميع سجلات التدقيق نهائياً ولا يمكن التراجع عن العملية.\nهل تريد المتابعة؟",
                    "تأكيد حذف الكل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);


                if (confirm != DialogResult.Yes)
                    return;


                bool result = audit.DeleteAll();


                if (result)
                {
                    MessageBox.Show(
                        "تم حذف جميع سجلات التدقيق بنجاح",
                        "تم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadAuditInformation();
                }
                else
                {
                    MessageBox.Show(
                        "فشل حذف سجلات التدقيق",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء حذف جميع السجلات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }



        private void btnCleanupNow_Click(object sender, EventArgs e)
        {

            //bool result =
            //    audit.CleanupNow(
            //        (int)numRetentionDays.Value);

            try
            {

                if (chkBackupBeforeDelete.Checked)
                {
                    BackupAuditLog();
                }
                int days = (int)numRetentionDays.Value;


                DialogResult confirm = MessageBox.Show(
                    $"سيتم حذف جميع السجلات الأقدم من {days} يوم.\nهل تريد المتابعة؟",
                    "تنظيف سجل التدقيق",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);


                if (confirm != DialogResult.Yes)
                    return;


                bool result = audit.CLEANUP_AUDIT_LOGS(days);


                if (result)
                {
                    MessageBox.Show(
                        "تم تنظيف سجل التدقيق بنجاح",
                        "تم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadAuditInformation();
                }
                else
                {
                    MessageBox.Show(
                        "لم يتم تنفيذ عملية التنظيف",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء تنظيف السجلات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void LoadAuditInformation()
        {

            try
            {
                DataTable dt = audit.GetAuditInformation();

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblCurrentLogCountValue.Text =
                        row["TotalLogs"].ToString();

                    lblOldestRecordValue.Text =
                        row["OldestDate"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(row["OldestDate"]).ToString("yyyy/MM/dd HH:mm");

                    lblNewestRecordValue.Text =
                        row["NewestDate"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(row["NewestDate"]).ToString("yyyy/MM/dd HH:mm");

                    lblLastCleanupValue.Text =
                        row["LastCleanupDate"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(row["LastCleanupDate"]).ToString("yyyy/MM/dd HH:mm");

                    decimal size = 0;

                    if (row["LogSizeKB"] != DBNull.Value)
                        size = Convert.ToDecimal(row["LogSizeKB"]);

                    if (size < 1024)
                        lblDatabaseSizeValue.Text = size.ToString("N2") + " KB";
                    else
                        lblDatabaseSizeValue.Text = (size / 1024).ToString("N2") + " MB";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل معلومات سجل التدقيق\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        

        }
        private void BackupAuditLog()
        {
            DataTable dt = audit.GetAllAuditLogs();

            if (dt.Rows.Count == 0)
                return;

            string html =
                BuildHtmlTable(
                    "النسخة الاحتياطية لسجل التدقيق",
                    dt);

            SaveBackupFile(html);
        }
        private void SaveBackupFile(string html)
        {
            string folder = Path.Combine(
                Application.StartupPath,
                "Audit Backups");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName =
                "AuditBackup_" +
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") +
                ".html";

            string fullPath =
                Path.Combine(folder, fileName);

            File.WriteAllText(
                fullPath,
                html,
                Encoding.UTF8);

            Process.Start(new ProcessStartInfo(fullPath)
            {
                UseShellExecute = true
            });
        }
        private string BuildHtmlTable(string title, DataTable dt)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<html dir='rtl'>");
            sb.Append("<head>");
            sb.Append("<meta charset='utf-8'>");

            sb.Append(@"
<style>

body{
font-family:Tahoma;
margin:20px;
}

table{
border-collapse:collapse;
width:100%;
}

th{
background:#1976D2;
color:white;
padding:8px;
border:1px solid #999;
}

td{
padding:6px;
border:1px solid #999;
}

h2{
text-align:center;
}

</style>");

            sb.Append("</head>");
            sb.Append("<body>");

            sb.Append("<h2>" + title + "</h2>");

            sb.Append("<table>");

            sb.Append("<tr>");

            foreach (DataColumn col in dt.Columns)
            {
                sb.Append("<th>");
                sb.Append(col.ColumnName);
                sb.Append("</th>");
            }

            sb.Append("</tr>");

            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");

                foreach (DataColumn col in dt.Columns)
                {
                    sb.Append("<td>");
                    sb.Append(row[col]?.ToString());
                    sb.Append("</td>");
                }

                sb.Append("</tr>");
            }

            sb.Append("</table>");

            sb.Append("</body></html>");

            return sb.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            btnClose.Click += btnClose_Click;
        }



        //private void btnRestoreDefaults_Click(object sender, EventArgs e)
        //{

        //    numRetentionDays.Value = 30;
        //    chkEnableAutoCleanup.Checked = false;
        //    chkBackupBeforeDelete.Checked = false;
        //    chkAdminOnlyDelete.Checked = true;

        //    numMaxRows.Value = 50;
        //    numRefreshSeconds.Value = 60;

        //}



        private void tmrAutoRefresh_Tick(object sender, EventArgs e)
        {
            LoadAuditInformation();
        }
       
    }
}
