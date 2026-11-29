using project_management_sales_sys.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;   // ← تأكد أنها Microsoft وليس System.Data.SqlClient

namespace project_management_sales_sys.BL
{
    internal class CLS_AUDIT_LOG
    {
        /// <summary>
        /// طبقة منطق الأعمال لشاشة سجل العمليات / التدقيق (FRM_AUDIT_LOG)
        /// قراءة فقط (Read-Only) — لا Update ولا Delete عمدًا، الجدول Append-Only
        /// </summary>
       
            DataAccessLayer dal = new DataAccessLayer();

            public DataTable SearchAuditLog(
                DateTime? fromDate,
                DateTime? toDate,
                int? userId,
                string actionType,
                string screenName,
                string moduleName,
                 string status = null,
            string severity = null,
            long? recordId = null,
            string quickSearch = null
                )
            {
                SqlParameter[] param = new SqlParameter[]
                {
                new SqlParameter("@FromDate",   (object)fromDate    ?? DBNull.Value),
                new SqlParameter("@ToDate",     (object)toDate      ?? DBNull.Value),
                new SqlParameter("@UserID",     (object)userId      ?? DBNull.Value),
                new SqlParameter("@ActionType", string.IsNullOrWhiteSpace(actionType) ? (object)DBNull.Value : actionType),
                new SqlParameter("@ScreenName", string.IsNullOrWhiteSpace(screenName) ? (object)DBNull.Value : screenName),
                new SqlParameter("@ModuleName", string.IsNullOrWhiteSpace(moduleName) ? (object)DBNull.Value : moduleName),
                new SqlParameter("@Status",     string.IsNullOrWhiteSpace(status)     ? (object)DBNull.Value : status),
                new SqlParameter("@Severity",   string.IsNullOrWhiteSpace(severity)   ? (object)DBNull.Value : severity),
                new SqlParameter("@RecordID",   (object)recordId ?? DBNull.Value),
                new SqlParameter("@QuickSearch",string.IsNullOrWhiteSpace(quickSearch)? (object)DBNull.Value : quickSearch),
            
        };

                return dal.Select_Data("SP_SEARCH_AUDIT_LOG", param);
            }



        #region Statistics

        /// <summary>
        /// جلب إحصائيات سجل التدقيق
        /// </summary>
        public DataTable GetAuditStatistics()
        {
            return dal.Select_Data("SP_GET_AUDIT_STATISTICS", null);
        }

        #endregion
        #region Logging
        // الدالة الأساسية — استدعها من أي كلاس BL آخر في نظامك بعد أي عملية ناجحة
        public void LogAction(
    int userId,
    string userName,
    string actionType,
    string screenName,
    string moduleName,
    string tableName = null,
    long? recordId = null,
    string description = "",
    string oldValue = null,
    string newValue = null,
    string status = "نجاح",
    string severity = "منخفض")
        {
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@UserID", userId),
            new SqlParameter("@UserName", (object)userName ?? DBNull.Value),
            new SqlParameter("@ActionType", actionType),
            new SqlParameter("@ScreenName", screenName),
            new SqlParameter("@ModuleName", moduleName),
            new SqlParameter("@TableName", (object)tableName ?? DBNull.Value),
            new SqlParameter("@RecordID", (object)recordId ?? DBNull.Value),
            new SqlParameter("@Description", description ?? ""),
            new SqlParameter("@OldValue", (object)oldValue ?? DBNull.Value),
            new SqlParameter("@NewValue", (object)newValue ?? DBNull.Value),
            new SqlParameter("@MachineName", Environment.MachineName),
            new SqlParameter("@IPAddress", (object)GetLocalIPAddress() ?? DBNull.Value),
            new SqlParameter("@SessionID", (object)CLS_GLOBAL.CurrentSessionID ?? DBNull.Value),
new SqlParameter("@Status", status),
new SqlParameter("@Severity", severity)
                };

                dal.Excute_command("SP_INSERT_AUDIT_LOG", param);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في حفظ سجل التدقيق:\n" + ex.Message,
                    "Audit Log Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // نسخة مختصرة تسحب المستخدم الحالي تلقائيًا من CLS_GLOBAL
        // استخدمها في أغلب الحالات لتقليل الأسطر في كل شاشة أخرى
        //public void LogAction(
        //    string actionType, string screenName, string moduleName,
        //    string tableName = null, long? recordId = null, string description = "",
        //    string oldValue = null, string newValue = null)
        public void LogAction(
    string actionType,
    string screenName,
    string moduleName,
    string tableName = null,
    long? recordId = null,
    string description = "",
    string oldValue = null,
    string newValue = null,
    string status = "نجاح",
    string severity = "منخفض")
        {
            LogAction(CLS_GLOBAL.Current_userID, CLS_GLOBAL.CurrentUsername,
                actionType, screenName, moduleName, tableName, recordId, description, oldValue, newValue, status, severity);
        }
        #endregion

        #region Admin / Delete (استثناء صريح على مبدأ Append-Only)

        /// <summary>
        /// حذف كامل سجل التدقيق. عملية حساسة - يجب تأكيدها من الواجهة قبل الاستدعاء.
        /// </summary>
        public void DeleteAllAuditLogs()
        {
            dal.Excute_command("SP_DELETE_ALL_AUDIT_LOG", null);
        }

        /// <summary>
        /// حذف السجلات الأقدم من تاريخ معيّن (أرشفة/تنظيف دوري).
        /// </summary>
        public void DeleteAuditLogsBeforeDate(DateTime beforeDate)
        {
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@BeforeDate", beforeDate.Date)
            };
            dal.Excute_command("SP_DELETE_AUDIT_LOG_BEFORE_DATE", param);
        }

        #endregion

        private string GetLocalIPAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        return ip.ToString();
            }
            catch { }
            return null;
        }

        public DataTable GetAuditUsers()
            {
                return dal.Select_Data("SP_GET_AUDIT_LOG_USERS", null);
            }

            public DataTable GetAuditModules()
            {
                return dal.Select_Data("SP_GET_AUDIT_LOG_MODULES", null);
            }

            public DataTable GetAuditScreens()
            {
                return dal.Select_Data("SP_GET_AUDIT_LOG_SCREENS", null);
            }

            public DataTable GetAuditLogById(long logId)
            {
                SqlParameter[] param = new SqlParameter[]
                {
                new SqlParameter("@LogID", logId)
                };
                return dal.Select_Data("SP_GET_AUDIT_LOG_BY_ID", param);
            }


        // اعداد ات سجل التدقيق

        // جلب إعدادات سجل التدقيق
        // جلب إعدادات سجل التدقيق
        public DataTable GetSettings()
        {
            return dal.Select_Data(
                "SP_GET_AUDIT_SETTINGS",
                Array.Empty<SqlParameter>());
        }

        public bool CLEANUP_AUDIT_LOGS(int days)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@Days", days)
    };

            try
            {
                dal.Excute_command(
                    "SP_CLEANUP_AUDIT_LOGS",
                    param);

                return true;
            }
            catch
            {
                return false;
            }
        }

        // حفظ إعدادات سجل التدقيق
        public bool SaveSettings(
            int retentionDays,
            bool autoCleanup,
            bool backupBeforeDelete,
            bool adminOnlyDelete,
            int maxRows,
            int refreshSeconds,
            string updatedBy)
        {

            SqlParameter[] param =
            {
        new SqlParameter("@RetentionDays", retentionDays),
        new SqlParameter("@AutoCleanup", autoCleanup),
        new SqlParameter("@BackupBeforeDelete", backupBeforeDelete),
        new SqlParameter("@AdminOnlyDelete", adminOnlyDelete),
        new SqlParameter("@MaxRows", maxRows),
        new SqlParameter("@RefreshSeconds", refreshSeconds),
        new SqlParameter("@UpdatedBy", updatedBy)
    };


            try
            {
                dal.Excute_command(
                    "SP_SAVE_AUDIT_SETTINGS",
                    param);

                return true;
            }
            catch
            {
                return false;
            }

        }



        // حذف السجلات قبل تاريخ
        public bool DeleteBeforeDate(DateTime date)
        {

            SqlParameter[] param =
            {
        new SqlParameter("@DeleteDate", date)
    };


            try
            {
                dal.Excute_command(
                    "SP_DELETE_AUDIT_BEFORE_DATE",
                    param);

                return true;
            }
            catch
            {
                return false;
            }

        }



        // حذف بين تاريخين
        public bool DeleteBetweenDates(
            DateTime fromDate,
            DateTime toDate)
        {

            SqlParameter[] param =
            {
        new SqlParameter("@FromDate", fromDate),
        new SqlParameter("@ToDate", toDate)
    };


            try
            {
                dal.Excute_command(
                    "SP_DELETE_AUDIT_BETWEEN_DATE",
                    param);

                return true;
            }
            catch
            {
                return false;
            }

        }



        // حذف جميع السجلات
        public bool DeleteAll()
        {

            try
            {
                dal.Excute_command(
                    "SP_DELETE_ALL_AUDIT_LOG",
                    Array.Empty<SqlParameter>());

                return true;
            }
            catch
            {
                return false;
            }

        }



        // تنظيف تلقائي
        public bool CleanupNow(int days)
        {

            SqlParameter[] param =
            {
        new SqlParameter("@Days", days)
    };


            try
            {
                dal.Excute_command(
                    "SP_CLEANUP_AUDIT_LOGS",
                    param);

                return true;
            }
            catch
            {
                return false;
            }

        }



        // معلومات سجل التدقيق
        public DataTable GetAuditInformation()
        {

            return dal.Select_Data(
                "SP_GET_AUDIT_INFORMATION",
                Array.Empty<SqlParameter>());
             dal.Close();
        }
        public DataTable GetAllAuditLogs()
        {
         

            DataTable dt = dal.Select_Data(
                "SP_GET_ALL_AUDIT_LOGS",
                null);

            dal.Close();

            return dt;
        }
    }
}
