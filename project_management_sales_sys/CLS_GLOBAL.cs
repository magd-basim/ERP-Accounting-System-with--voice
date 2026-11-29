using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys
{
    public static class CLS_GLOBAL
    {//متغييرات عامة ستحتفظ بالبيانات طوال فترة عمل البرنامج 
        public static string CurrentUsername = "";
        public static string CurrentRole = "";
        public static int Current_userID = 0;
        
        public static Guid CurrentSessionID { get; set; } = Guid.NewGuid();
        public static int CurrentSqlSessionID = 0;
        public static long LoggedWarehouseID = 0; // سيتم تحديثه عند تسجيل الدخول
        //دالة لادخال قيم افتراضية في اول تشغيل البرنامج
        public static void InitializeDefaultData()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();
            // استدعاء الإجراء المخزن الذي أنشأناه في السكربت
            dal.Excute_command("SP_SEED_DEFAULT_DATA", null);
            dal.Close();
        }



    }

}



 

