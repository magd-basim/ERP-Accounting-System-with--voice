using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.BL
{  
                  
    
        internal class CLS_ACCOUNTS
        {
            // دالة جلب شجرة الحسابات
            public DataTable GetAccountsTree()
            {
                // 1. إنشاء كائن الداتا أكسس لاير داخل الدالة كما تفعل تماماً
                DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

                DataTable dt = new DataTable();
                dt = DAL.Select_Data("SP_GET_ALL_ACCOUNTS", null);

                return dt;
            }

        public void ADD_ACCOUNT(string accountID, string accountName, string parentID, int accountType, int accountLevel, int finalAccount)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = accountID;

            param[1] = new SqlParameter("@AccountName", SqlDbType.NVarChar, 200);
            param[1].Value = accountName;

            param[2] = new SqlParameter("@ParentID", SqlDbType.NVarChar, 20);
            param[2].Value = string.IsNullOrEmpty(parentID) ? (object)DBNull.Value : parentID; // للتعامل مع الحساب الماستر بدون أب

            param[3] = new SqlParameter("@AccountType", SqlDbType.TinyInt);
            param[3].Value = accountType;

            param[4] = new SqlParameter("@AccountLevel", SqlDbType.Int);
            param[4].Value = accountLevel;

            param[5] = new SqlParameter("@FinalAccount", SqlDbType.TinyInt);
            param[5].Value = finalAccount;

            DAL.Open();
            DAL.Excute_command("SP_ADD_ACCOUNT", param); 
            DAL.Close();
        }
        // 1. دالة تعديل الحساب
        public void UPDATE_ACCOUNT(string accountID, string accountName, bool isActive)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = accountID;

            param[1] = new SqlParameter("@AccountName", SqlDbType.NVarChar, 200);
            param[1].Value = accountName;

            param[2] = new SqlParameter("@IsActive", SqlDbType.Bit);
            param[2].Value = isActive;

            DAL.Open();
            DAL.Excute_command("SP_UPDATE_ACCOUNT", param);
            DAL.Close();
        }

        // 2. دالة حذف الحساب
        public void DELETE_ACCOUNT(string accountID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = accountID;

            DAL.Open();
            DAL.Excute_command("SP_DELETE_ACCOUNT", param);
            DAL.Close();
        }

        // 3. دالة جلب الرقم التالي المقترح للحساب
        public DataTable GET_NEXT_ACCOUNT_ID(string parentID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];

            param[0] = new SqlParameter("@ParentID", SqlDbType.NVarChar, 20);
            param[0].Value = parentID;

            DataTable dt = new DataTable();
            dt = DAL.Select_Data("SP_GET_NEXT_ACCOUNT_ID", param);

            return dt;
        }
        // دالة للتحقق من وجود رقم الحساب مسبقاً
        public DataTable CHECK_ACCOUNT_EXISTS(string accountID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = accountID;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن 
            dt = DAL.Select_Data("SP_CHECK_ACCOUNT_EXISTS", param);

            return dt;
        }
        public DataTable GetAllAccountsForConfig()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            dt = DAL.Select_Data("SP_GET_ALL_ACCOUNTS_2", null); // استدعاء الإجراء الشامل
            DAL.Close();
            return dt;
        }
        public DataTable GET_ACCOUNTS_WITH_BALANCES()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();

            // استدعاء الإجراء المخزن
            Dt = DAL.Select_Data("SP_GET_ACCOUNTS_WITH_BALANCES", null);
            DAL.Close();

            return Dt;
        }
        public DataTable GET_ACCOUNTS_TOTAL(string parentID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = parentID;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن 
            dt = DAL.Select_Data("SP_GET_ACCOUNT_TOTAL_BY_ID", param);

            return dt;
        }
        // دالة لجلب أكبر معرف حساب للمستوى الأول (Level 1)
        public DataTable GetMaxAccountIDForLevelOne()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            

            dt = DAL.Select_Data("SP_GET_MAX_ACCOUNT_ID_OR_LEVEL_ONE", null);
            return dt;
        }

        public DataTable GET_ACCOUNT_NAME_BY_ID(string AccountID)
        {
            // تهيئة الاتصال بقاعدة البيانات
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();

            // إنشاء البارامتر الذي سيحمل رقم الحساب لإرساله لـ SQL
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20);
            param[0].Value = AccountID;

            // تنفيذ الاستعلام وجلب النتيجة
            Dt = DAL.Select_Data("SP_GET_ACCOUNT_NAME_BY_ID", param);
            DAL.Close();

            return Dt; // سترجع الدالة جدولاً يحتوي على اسم الحساب (إن وجد)
        }







    }
}



