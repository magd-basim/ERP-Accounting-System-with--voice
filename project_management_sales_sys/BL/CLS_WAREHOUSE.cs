using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace project_management_sales_sys.BL
{
    internal class CLS_WAREHOUSE
    {

        public DataTable GET_ACTIVE_WAREHOUSES()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            // استدعاء الإجراء المخزن لجلب بيانات المخازن
            dt = dal.Select_Data("SP_GET_ACTIVE_WAREHOUSES", null);
            dal.Close();

            return dt;
        }




        // 1. دالة جلب كل المخازن (النشطة والمعطلة) لعرضها في الداتا جريد فيو
        public DataTable GET_ALL_WAREHOUSES()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            dt = DAL.Select_Data("SP_GET_ALL_WAREHOUSES", null);
            return dt;
        }







        public DataTable CHECK_QUANTITY(long itemID, long unitID, long warehouseID)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            // افترض أن لديك كلاس للتعامل مع الداتا بيز اسمه DataAccessLayer
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = itemID };
            param[1] = new SqlParameter("@UNIT_ID", SqlDbType.BigInt) { Value = unitID };
            param[2] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = warehouseID };

          
            DataTable dt = new DataTable();
            dt = dal.Select_Data("SP_CHECK_QUANTITY", param); // استبدل DAL بالاسم الذي تستخدمه لاتصالك
            return dt;
        }


        // دالة إضافة مخزن جديد المعدلة لتستقبل الرقم التلقائي
        // 3. دالة إضافة مخزن جديد (تأخذ الحالة مباشرة من راديو بوتون الشاشة)
        public void ADD_WAREHOUSE(string WAREHOUSE_NAME, string LOCATION, bool IS_ACTIVE,string AccountID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@WAREHOUSE_NAME", SqlDbType.NVarChar, 150) { Value = WAREHOUSE_NAME };
            param[1] = new SqlParameter("@LOCATION", SqlDbType.NVarChar, 150) { Value = LOCATION };
            param[2] = new SqlParameter("@IS_ACTIVE", SqlDbType.Bit) { Value = IS_ACTIVE };
            param[3] = new SqlParameter("@AccountID", SqlDbType.NVarChar,20) { Value = AccountID };

            DAL.Excute_command("SP_ADD_WAREHOUSE", param);
            DAL.Close();
        }


        // 4. دالة تعديل بيانات المخزن بالكامل (بما فيها تحويله لنشط أو ملغي)
        public void UPDATE_WAREHOUSE(long WAREHOUSE_ID, string WAREHOUSE_NAME, string LOCATION, bool IS_ACTIVE,string ACCOUNT_ID)
        {

            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();

            // تحديث المخزن
            SqlParameter[] paramWarehouse = new SqlParameter[4];
            paramWarehouse[0] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = WAREHOUSE_ID };
            paramWarehouse[1] = new SqlParameter("@WAREHOUSE_NAME", SqlDbType.NVarChar, 150) { Value = WAREHOUSE_NAME };
            paramWarehouse[2] = new SqlParameter("@LOCATION", SqlDbType.NVarChar, 150) { Value = LOCATION };
            paramWarehouse[3] = new SqlParameter("@IS_ACTIVE", SqlDbType.Bit) { Value = IS_ACTIVE };
            DAL.Excute_command("SP_UPDATE_WAREHOUSE", paramWarehouse);

            // تحديث الحساب المرتبط (نفس الاسم والحالة)
            SqlParameter[] paramAccount = new SqlParameter[3];
            paramAccount[0] = new SqlParameter("@AccountID", SqlDbType.NVarChar, 20) { Value = ACCOUNT_ID };
            paramAccount[1] = new SqlParameter("@AccountName", SqlDbType.NVarChar, 200) { Value = WAREHOUSE_NAME };
            paramAccount[2] = new SqlParameter("@IsActive", SqlDbType.Bit) { Value = IS_ACTIVE };
            DAL.Excute_command("SP_UPDATE_ACCOUNT", paramAccount);

            DAL.Close();
        }


        // 5. دالة البحث عن مخزن (بالاسم أو الموقع)
        public DataTable SEARCH_WAREHOUSES(string Criterion)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Criterion", SqlDbType.NVarChar, 100) { Value = Criterion };

            DataTable dt = new DataTable();
            dt = DAL.Select_Data("SP_SEARCH_WAREHOUSES", param);
            return dt;
        }

  
        // دالة الحذف الآمن (تعيد رقم 1 إذا تم الحذف، ورقم 0 إذا رفض النظام الحذف لوجود حركات)
        public int DELETE_WAREHOUSE(long WAREHOUSE_ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();

            // مصفوفة تتسع لـ 2 بارامتر (المدخل والمخرج)
            SqlParameter[] param = new SqlParameter[2];

            // 1. بارامتر المدخل (رقم المخزن المراد حذفه)
            param[0] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = WAREHOUSE_ID };

            // 2. بارامتر المخرج (الذي سيعود بالقيمة من الـ SQL)
            param[1] = new SqlParameter("@CanDelete", SqlDbType.Bit);
            param[1].Direction = ParameterDirection.Output; // تحديد أنه متغير خارج

            // تنفيذ الأمر عبر الدالة القياسية المعتادة في مشروعك
            DAL.Excute_command("SP_DELETE_WAREHOUSE", param);
            DAL.Close();

            // السحر هنا: نقرأ القيمة الراجعة مباشرة من العنصر الثاني في المصفوفة!
            return Convert.ToBoolean(param[1].Value) ? 1 : 0;
        }



        public DataTable GET_ACTIVE_WAREHOUSES_EXCLUDE(long currentWHID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CURRENT_WH_ID", SqlDbType.BigInt);
            param[0].Value = currentWHID;

            return DAL.Select_Data("SP_GET_ACTIVE_WAREHOUSES_EXCLUDE", param);
        }











    }
}
