using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_management_sales_sys.BL
{
    internal class CLS_ISSUE
    {

        //دالة ادخال راس سند توريد صنف لجدول السندات التوريد
       
        public DataTable ADD_ISSUE(DateTime ISSUE_DATE, int ISSUE_TYPE, object ID_CUSTEMER, object WAREHOUSE_ID,
            object DOC_ID, string NOTES, int UserID)
        {
                DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
                SqlParameter[] param = new SqlParameter[7];

                param[0] = new SqlParameter("@ISSUE_DATE", SqlDbType.Date) { Value = ISSUE_DATE };
                param[1] = new SqlParameter("@ISSUE_TYPE", SqlDbType.Int) { Value = ISSUE_TYPE };

                // التعديل هنا: استخدام القيمة أو تمرير DBNull إذا كانت القيمة غير موجودة
                param[2] = new SqlParameter("@ID_CUSTEMER", SqlDbType.BigInt) { Value = ID_CUSTEMER ?? (object)DBNull.Value };
                param[3] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = WAREHOUSE_ID ?? (object)DBNull.Value };
                param[4] = new SqlParameter("@DOC_ID", SqlDbType.BigInt) { Value = DOC_ID ?? (object)DBNull.Value };

                param[5] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 250) { Value = (object)NOTES ?? DBNull.Value };
                param[6] = new SqlParameter("@UserID", SqlDbType.Int) { Value = UserID };

                DataTable dt = DAL.Select_Data("SP_ADD_ISSUE_MAIN", param);
                DAL.Close();
                return dt;
        }

        

        //دالة اضافة تفاصيل سند التوريد
        public void ADD_ISSUE_DETAILS(long ISSUE_CODE, long CODE_ITEM, long UNIT_ID, decimal QUANTITY,long WARE_HOUSE)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@ISSUE_CODE", SqlDbType.BigInt) { Value = ISSUE_CODE };
            param[1] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = CODE_ITEM };
            param[2] = new SqlParameter("@UNIT_ID", SqlDbType.Int) { Value = UNIT_ID };
            param[3] = new SqlParameter("@QUANTITY", SqlDbType.Decimal) { Value = QUANTITY };
            param[4] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = WARE_HOUSE }; // البارامتر الجديد

            DAL.Excute_command("SP_ADD_ISSUE_DETAILS", param);
            DAL.Close();
        }


        //دالة لجلب رمز السند الاخير مع اضافة واحد
        public DataTable GetLastIssueID()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            // استدعاء الإجراء المخزن الجديد الخاص بالصرف وبدون بارامترات (null)
            dt = dal.Select_Data("SP_GetLastIssueID", null);
            dal.Close();

            return dt;
        }

        // دالة لجلب جميع سندات الصرف لإدارة واستعراضها
        public DataTable GET_ALL_ISSUE_ORDERS_MANAGE()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            // استدعاء الإجراء المخزن الجديد الخاص بإدارة واستعراض سندات الصرف
            dt = dal.Select_Data("SP_GET_ALL_ISSUE_ORDERS_MANAGE", null);
            dal.Close();

            return dt;
        }


        //دالة للبحث في سندات الصرف
        public DataTable SEARCH_ISSUE_WITH_FILTERS(DateTime START_DATE, DateTime END_DATE, string SEARCH_TEXT)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[3];

            // 1. تمرير تاريخ البداية
            param[0] = new SqlParameter("@StartDate", SqlDbType.Date);
            param[0].Value = START_DATE;

            // 2. تمرير تاريخ النهاية
            param[1] = new SqlParameter("@EndDate", SqlDbType.Date);
            param[1].Value = END_DATE;

            // 3. تمرير نص البحث (الرقم، الرمز، اسم العميل/المخزن، أو الملاحظة)
            param[2] = new SqlParameter("@Criterion", SqlDbType.NVarChar, 100);
            param[2].Value = SEARCH_TEXT;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن الخاص ببحث سندات الصرف
            dt = DAL.Select_Data("SP_SEARCH_ISSUE_WITH_FILTERS", param);
            DAL.Close();

            return dt;
        }


        //دالة لاغاء سندات الصرف
        public void CANCEL_ISSUE_ORDER(long ISSUE_CODE)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ISSUE_CODE", SqlDbType.BigInt);
            param[0].Value = ISSUE_CODE;

            // استدعاء الإجراء المخزن الذي قمنا بإنشائه لإلغاء السند
            dal.Excute_command("SP_CANCEL_ISSUE_ORDER", param);
            dal.Close();
        }

        //دالة لجلب راس سند الصرف
        public DataTable GET_ISSUE_MASTER_BY_ID(long ISSUE_CODE)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ISSUE_CODE", SqlDbType.BigInt);
            param[0].Value = ISSUE_CODE;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن الخاص بجلب بيانات رأس سند الصرف
            dt = dal.Select_Data("SP_GET_ISSUE_MASTER_BY_ID", param);
            dal.Close();

            return dt;
        }


        // دالة جلب تفاصيل سند الصرف لعرضها داخل داتا جريد فيو
        public DataTable GET_ISSUE_DETAILS(long ISSUE_CODE)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ISSUE_CODE", SqlDbType.BigInt);
            param[0].Value = ISSUE_CODE;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن لجلب تفاصيل الصرف الذي قمنا بإنشائه سابقاً
            dt = dal.Select_Data("SP_GET_ISSUE_DETAILS", param);
            dal.Close();

            return dt;
        }


        public DataTable GET_ISSUE_REPORT_DATA(long ISSUE_CODE)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ISSUE_CODE", SqlDbType.BigInt);
            param[0].Value = ISSUE_CODE;

            DataTable dt = new DataTable();
            // استدعاء الإجراء المخزن المدمج الجديد المخصص لتقرير الفاست ريبورت
            dt = dal.Select_Data("SP_PRINT_ISSUE_FASTREPORT", param);
            dal.Close();

            return dt;
        }

        
        //عملية كسر الوحدة الكبرى لوحدات اصغر
        public DataTable CheckStockAndAutoBreak(long codeItem, long requestedUnitId, long warehouseId, decimal requestedQty)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[4];

            param[0] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = codeItem };
            param[1] = new SqlParameter("@REQUESTED_UNIT_ID", SqlDbType.BigInt) { Value = requestedUnitId };
            param[2] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = warehouseId };
            param[3] = new SqlParameter("@REQUESTED_QTY", SqlDbType.Decimal) { Value = requestedQty };

            return DAL.Select_Data("SP_EXECUTE_AUTO_BREAK_AND_CHECK", param);
        }


        //عملية إضافة الكمية عند عملية التحويل لمخزن اخر
        public void ADD_STOCK_QUANTITY(long CODE_ITEM, long UNIT_ID, decimal QUANTITY, long WAREHOUSE_ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = CODE_ITEM };
            param[1] = new SqlParameter("@UNIT_ID", SqlDbType.BigInt) { Value = UNIT_ID };
            param[2] = new SqlParameter("@QUANTITY", SqlDbType.Decimal) { Value = QUANTITY };
            param[3] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = WAREHOUSE_ID };

            DAL.Excute_command("SP_ADD_STOCK_QUANTITY", param);
            DAL.Close();
        }





        public DataTable ADD_ISSUE_WITH_TRANS(DateTime ISSUE_DATE, int ISSUE_TYPE, object ID_CUSTEMER, object WAREHOUSE_ID,
    object DOC_ID, string NOTES, int UserID, SqlTransaction transaction)
        {
            // هذه الدالة تفترض أن الاتصال والترانزاكشن مفتوحان من الخارج
            using (SqlCommand cmd = new SqlCommand("SP_ADD_ISSUE_MAIN", transaction.Connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;
                cmd.Parameters.AddWithValue("@ISSUE_DATE", ISSUE_DATE);
                cmd.Parameters.AddWithValue("@ISSUE_TYPE", ISSUE_TYPE);
                cmd.Parameters.AddWithValue("@ID_CUSTEMER", ID_CUSTEMER ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", WAREHOUSE_ID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DOC_ID", DOC_ID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NOTES", (object)NOTES ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        public void ADD_ISSUE_DETAILS_WITH_TRANS(long ISSUE_CODE, long CODE_ITEM, long UNIT_ID, decimal QUANTITY,
       long WAREHOUSE_ID, SqlTransaction transaction, out int isBelowMin)
        {
            using (SqlCommand cmd = new SqlCommand("SP_ADD_ISSUE_DETAILS", transaction.Connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;
                cmd.Parameters.AddWithValue("@ISSUE_CODE", ISSUE_CODE);
                cmd.Parameters.AddWithValue("@CODE_ITEM", CODE_ITEM);
                cmd.Parameters.AddWithValue("@UNIT_ID", UNIT_ID);
                cmd.Parameters.AddWithValue("@QUANTITY", QUANTITY);
                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", WAREHOUSE_ID);
                SqlParameter outParam = new SqlParameter("@IsBelowMin", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                cmd.ExecuteNonQuery();

                // 🔥 التحقق من DBNull قبل التحويل
                if (outParam.Value != DBNull.Value)
                {
                    isBelowMin = Convert.ToInt32(outParam.Value);
                }
                else
                {
                    isBelowMin = 0; // القيمة الافتراضية
                }
            }
        }

        public void ADD_STOCK_QUANTITY_WITH_TRANS(
        long CODE_ITEM,
        long UNIT_ID,
        decimal QUANTITY,
        long WAREHOUSE_ID,
        SqlTransaction transaction,
        string DOC_TYPE = null,
        long? DOC_ID = null,
        int? USER_ID = null,
        string NOTES = null)
        {
            using (SqlCommand cmd = new SqlCommand("SP_ADD_STOCK_QUANTITY", transaction.Connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = transaction;
                cmd.Parameters.AddWithValue("@CODE_ITEM", CODE_ITEM);
                cmd.Parameters.AddWithValue("@UNIT_ID", UNIT_ID);
                cmd.Parameters.AddWithValue("@QUANTITY", QUANTITY);
                cmd.Parameters.AddWithValue("@WAREHOUSE_ID", WAREHOUSE_ID);
                cmd.Parameters.AddWithValue("@DOC_TYPE", (object)DOC_TYPE ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DOC_ID", (object)DOC_ID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@USER_ID", (object)USER_ID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NOTES", (object)NOTES ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }




        //دالة ادخال رأس طلب الصرف
        // أضف هذه الدالة في الكلاس المناسب (مثلاً: CLS_ISSUE_REQUESTS أو CLS_STOCK)
        public DataTable AddIssueRequest(
         DateTime requestDate,
         long? warehouseId,
         long? customerId,
         int userId,
         string notes,
         int issueType,
        byte status = 1)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[7];

            param[0] = new SqlParameter("@REQUEST_DATE", SqlDbType.DateTime);
            param[0].Value = requestDate;

            param[1] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt);
            param[1].Value = (object)warehouseId ?? DBNull.Value;

            param[2] = new SqlParameter("@CUSTOMER_ID", SqlDbType.BigInt);
            param[2].Value = (object)customerId ?? DBNull.Value;

            param[3] = new SqlParameter("@USER_BY", SqlDbType.Int);
            param[3].Value = userId;

            param[4] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 500);
            param[4].Value = (object)notes ?? DBNull.Value;

            param[5] = new SqlParameter("@ISSUE_TYPE", SqlDbType.Int);
            param[5].Value = issueType;

            param[6] = new SqlParameter("@STATUS", SqlDbType.TinyInt);
            param[6].Value = status;

            DataTable dt = dal.Select_Data("SP_ADD_ISSUE_REQUEST", param);
            dal.Close();
            return dt;
        }



        // دالة ادخال تفاصيل طلب الصرف
        public void AddIssueRequestDetails(
        long requestId,
        long codeItem,
        long unitId,
        decimal quantity,
        long warehouseId)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[5];

            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt);
            param[0].Value = requestId;

            param[1] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt);
            param[1].Value = codeItem;

            param[2] = new SqlParameter("@UNIT_ID", SqlDbType.BigInt);
            param[2].Value = unitId;

            param[3] = new SqlParameter("@QUANTITY", SqlDbType.Decimal);
            param[3].Precision = 18;
            param[3].Scale = 2;
            param[3].Value = quantity;

            param[4] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt);
            param[4].Value = warehouseId;

            // تنفيذ الإجراء (لا نحتاج إلى إرجاع قيمة، لأن الإجراء يُرجع DETAIL_ID في ResultSet)
            dal.Excute_command("SP_ADD_ISSUE_REQUEST_DETAILS", param);
            dal.Close();
        }


        public DataTable GetLastIssueRequestID()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            // استدعاء الإجراء المخزن الجديد الخاص بالصرف وبدون بارامترات (null)
            dt = dal.Select_Data("SP_GetLastIssueRequestID", null);
            dal.Close();

            return dt;
        }



        //جلب طلبات الصرف
        public DataTable GET_ALL_ISSUE_REQUESTS()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = dal.Select_Data("SP_GET_ALL_ISSUE_REQUESTS", null);
            dal.Close();
            return dt;
        }



        // البحث والفلترة في طلبات الصرف (نصي + تاريخي)
        public DataTable SEARCH_ISSUE_REQUESTS(DateTime fromDate, DateTime toDate, string searchText)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[3];

            param[0] = new SqlParameter("@SearchText", SqlDbType.NVarChar, 100);
            param[0].Value = string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText;

            param[1] = new SqlParameter("@FromDate", SqlDbType.Date);
            param[1].Value = fromDate;

            param[2] = new SqlParameter("@ToDate", SqlDbType.Date);
            param[2].Value = toDate;

            DataTable dt = dal.Select_Data("SP_SEARCH_ISSUE_REQUESTS", param);
            dal.Close();
            return dt;
        }

    
        /// جلب رأس وتفاصيل طلب الصرف المحدد
       public DataTable GET_ISSUE_REQUEST_DETAILS(long requestId)
       {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            DataTable dt = dal.Select_Data("SP_GET_ISSUE_REQUEST_DETAILS", param);
            dal.Close();
            return dt; // يعرض بيانات الرأس والتفاصيل معاً
       }



        /// <summary>
        /// إلغاء طلب الصرف
        /// </summary>
        public void CANCEL_ISSUE_REQUEST(long requestId)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            dal.Excute_command("SP_CANCEL_ISSUE_REQUEST", param);
            dal.Close();
        }

      // الموافقة على طلب الصرف
        public DataTable APPROVE_ISSUE_REQUEST(long requestId, int userId)
        {
            // إنشاء كائن من طبقة الوصول إلى البيانات
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            // تعريف مصفوفة المعاملات (2 معاملات)
            SqlParameter[] param = new SqlParameter[2];

            // المعامل الأول: رقم طلب الصرف
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt);
            param[0].Value = requestId;

            // المعامل الثاني: معرف المستخدم المنفذ
            param[1] = new SqlParameter("@USER_ID", SqlDbType.Int);
            param[1].Value = userId;

            // تنفيذ الإجراء المخزن وإرجاع النتيجة كـ DataTable
            DataTable dt = dal.Select_Data("SP_APPROVE_ISSUE_REQUEST", param);

            // إغلاق الاتصال بقاعدة البيانات
            dal.Close();

            // إرجاع النتيجة (ستحتوي على ISSUE_CODE و MESSAGE)
            return dt;
        }





        public DataRow GET_COMPANY_INFORMATION()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = dal.Select_Data(
                "SP_GET_SYSTEM_SETTINGS",
                null);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];

            return null;
        }


        public DataTable GET_ACTIVE_CUSTOMER()
        {

            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();
            DataTable dt  = dal.Select_Data("SP_GET_ACTIVE_CUSTOMERS_FOR_ISSUE", null);
            dal.Close();
            return dt;
        }
    }
}
