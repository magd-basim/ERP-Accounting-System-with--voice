using System;
using System.Data;
using Microsoft.Data.SqlClient;
using project_management_sales_sys.DAL;

namespace project_management_sales_sys.BL
{
    internal class CLS_PURCHASE_REQUEST
    {
        private readonly DataAccessLayer dal = new DataAccessLayer();

        public string GetNextRequestNo()
        {
            DataTable dt = dal.Select_Data("SP_GET_NEXT_REQUEST_NO", null);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["NEXT_NO"].ToString();
            return "PR-00001";
        }

        public bool DeletePurchaseRequest(long requestId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            object result = dal.ExecuteScalar("SP_DELETE_PURCHASE_REQUEST", param);
            return result != null && Convert.ToInt32(result) == 1;
        }

        // ✅ تم حذف معامل supplierCode
        public long InsertPurchaseRequest(
            string requestNo,
            DateTime requestDate,
            long warehouseId,
            int userId,
            string reason,
            string notes,
            string status,
            string priority,
            DateTime? expectedDate,
            DataTable details)
        {
            SqlParameter[] param = new SqlParameter[10];

            param[0] = new SqlParameter("@REQUEST_NO", SqlDbType.NVarChar, 50) { Value = requestNo };
            param[1] = new SqlParameter("@REQUEST_DATE", SqlDbType.DateTime) { Value = requestDate };
            param[2] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = warehouseId };
            param[3] = new SqlParameter("@UserID", SqlDbType.Int) { Value = userId };
            param[4] = new SqlParameter("@REASON", SqlDbType.NVarChar, 500)
            {
                Value = string.IsNullOrEmpty(reason) ? (object)DBNull.Value : reason
            };
            param[5] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 500)
            {
                Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes
            };
            param[6] = new SqlParameter("@STATUS", SqlDbType.NVarChar, 20) { Value = status };
            param[7] = new SqlParameter("@PRIORITY", SqlDbType.NVarChar, 20)
            {
                Value = string.IsNullOrEmpty(priority) ? (object)DBNull.Value : priority
            };
            param[8] = new SqlParameter("@EXPECTED_DATE", SqlDbType.Date)
            {
                Value = expectedDate.HasValue ? (object)expectedDate.Value : DBNull.Value
            };
            param[9] = new SqlParameter("@DETAILS", SqlDbType.Structured)
            {
                TypeName = "dbo.PURCHASE_REQUEST_DETAILS_TYPE",
                Value = details
            };

            DataTable dt = dal.Select_Data("SP_INSERT_PURCHASE_REQUEST", param);
            if (dt.Rows.Count > 0)
                return Convert.ToInt64(dt.Rows[0]["REQUEST_ID"]);
            return 0;
        }

        // ✅ تم حذف معامل supplierCode
        public long UpdatePurchaseRequest(
            long requestId,
            string requestNo,
            DateTime requestDate,
            long warehouseId,
            int userId,
            string reason,
            string notes,
            string status,
            string priority,
            DateTime? expectedDate,
            DataTable details)
        {
            SqlParameter[] param = new SqlParameter[11];

            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };
            param[1] = new SqlParameter("@REQUEST_NO", SqlDbType.NVarChar, 50) { Value = requestNo };
            param[2] = new SqlParameter("@REQUEST_DATE", SqlDbType.DateTime) { Value = requestDate };
            param[3] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt) { Value = warehouseId };
            param[4] = new SqlParameter("@UserID", SqlDbType.Int) { Value = userId };
            param[5] = new SqlParameter("@REASON", SqlDbType.NVarChar, 500)
            {
                Value = string.IsNullOrEmpty(reason) ? (object)DBNull.Value : reason
            };
            param[6] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 500)
            {
                Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes
            };
            param[7] = new SqlParameter("@STATUS", SqlDbType.NVarChar, 20) { Value = status };
            param[8] = new SqlParameter("@PRIORITY", SqlDbType.NVarChar, 20)
            {
                Value = string.IsNullOrEmpty(priority) ? (object)DBNull.Value : priority
            };
            param[9] = new SqlParameter("@EXPECTED_DATE", SqlDbType.Date)
            {
                Value = expectedDate.HasValue ? (object)expectedDate.Value : DBNull.Value
            };
            param[10] = new SqlParameter("@DETAILS", SqlDbType.Structured)
            {
                TypeName = "dbo.PURCHASE_REQUEST_DETAILS_TYPE",
                Value = details
            };

            DataTable dt = dal.Select_Data("SP_UPDATE_PURCHASE_REQUEST", param);
            if (dt.Rows.Count > 0)
                return Convert.ToInt64(dt.Rows[0]["REQUEST_ID"]);
            return 0;
        }
        /// <summary>
        /// جلب طلب شراء برقمه مع تفاصيله
        /// </summary>
        public DataSet GetPurchaseRequestById(long requestId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            return dal.ExecuteDataSet("SP_GETBYID_PURCHASE_REQUEST", param);
        }

        public DataTable GetPurchaseRequest(long requestId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            return dal.Select_Data("SP_GETBYID_PURCHASE_REQUEST", param);
        }

        /// <summary>
        /// جلب جميع طلبات الشراء النشطة
        /// </summary>
        public DataTable GetAllPurchaseRequests()
        {
            return dal.Select_Data("SP_GETALL_PURCHASE_REQUEST", null);
        }

        /// <summary>
        /// البحث في طلبات الشراء مع مرشحات
        /// </summary>
        public DataTable SearchPurchaseRequests(
            string searchText = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string status = null,
            long? warehouseId = null,
            long? supplierCode = null)
        {
            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@SEARCH_TEXT", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText
            };
            param[1] = new SqlParameter("@FROM_DATE", SqlDbType.Date)
            {
                Value = fromDate.HasValue ? (object)fromDate.Value : DBNull.Value
            };
            param[2] = new SqlParameter("@TO_DATE", SqlDbType.Date)
            {
                Value = toDate.HasValue ? (object)toDate.Value : DBNull.Value
            };
            param[3] = new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)
            {
                Value = string.IsNullOrEmpty(status) ? (object)DBNull.Value : status
            };
            param[4] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt)
            {
                Value = warehouseId.HasValue ? (object)warehouseId.Value : DBNull.Value
            };
            param[5] = new SqlParameter("@SUPPLYER_CODE", SqlDbType.BigInt)
            {
                Value = supplierCode.HasValue ? (object)supplierCode.Value : DBNull.Value
            };

            return dal.Select_Data("SP_SEARCH_PURCHASE_REQUEST", param);
        }

        /// <summary>
        /// اعتماد طلب الشراء (تغيير الحالة إلى Approved)
        /// </summary>
        public bool ApprovePurchaseRequest(long requestId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            object result = dal.ExecuteScalar("SP_APPROVE_PURCHASE_REQUEST", param);
            return result != null && Convert.ToInt32(result) == 1;
        }

        /// <summary>
        /// إلغاء طلب الشراء (تغيير الحالة إلى Cancelled)
        /// </summary>
        public bool CancelPurchaseRequest(long requestId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };

            object result = dal.ExecuteScalar("SP_CANCEL_PURCHASE_REQUEST", param);
            return result != null && Convert.ToInt32(result) == 1;
        }

        /// <summary>
        /// جلب بيانات طلب الشراء للطباعة
        /// </summary>
        public DataSet GetPrintData(long requestId)
        {
            return GetPurchaseRequestById(requestId); // نفس البيانات
        }

        // ===================== دوال التفاصيل الفردية =====================

        /// <summary>
        /// إضافة تفصيل واحد لطلب شراء
        /// </summary>
        public long InsertDetail(
            long requestId,
            long codeItem,
            long unitId,
            decimal quantity,
            string specification = null,
            string notes = null)
        {
            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@REQUEST_ID", SqlDbType.BigInt) { Value = requestId };
            param[1] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = codeItem };
            param[2] = new SqlParameter("@UNIT_ID", SqlDbType.BigInt) { Value = unitId };
            param[3] = new SqlParameter("@QUANTITY", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = quantity };
            param[4] = new SqlParameter("@SPECIFICATION", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrEmpty(specification) ? (object)DBNull.Value : specification
            };
            param[5] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes
            };

            DataTable dt = dal.Select_Data("PRD_INSERT_PURCHASE_REQUEST_DETAILS", param);
            if (dt.Rows.Count > 0)
                return Convert.ToInt64(dt.Rows[0]["DETAIL_ID"]);
            return 0;
        }

        /// <summary>
        /// تحديث تفصيل واحد
        /// </summary>
        public bool UpdateDetail(
            long detailId,
            long codeItem,
            long unitId,
            decimal quantity,
            string specification = null,
            string notes = null)
        {
            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@DETAIL_ID", SqlDbType.BigInt) { Value = detailId };
            param[1] = new SqlParameter("@CODE_ITEM", SqlDbType.BigInt) { Value = codeItem };
            param[2] = new SqlParameter("@UNIT_ID", SqlDbType.BigInt) { Value = unitId };
            param[3] = new SqlParameter("@QUANTITY", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = quantity };
            param[4] = new SqlParameter("@SPECIFICATION", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrEmpty(specification) ? (object)DBNull.Value : specification
            };
            param[5] = new SqlParameter("@NOTES", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes
            };

            DataTable dt = dal.Select_Data("PRD_UPDATE_PURCHASE_REQUEST_DETAILS", param);
            return dt.Rows.Count > 0 && Convert.ToInt64(dt.Rows[0]["DETAIL_ID"]) == detailId;
        }

        /// <summary>
        /// حذف تفصيل واحد
        /// </summary>
        public bool DeleteDetail(long detailId)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@DETAIL_ID", SqlDbType.BigInt) { Value = detailId };

            object result = dal.ExecuteScalar("PRD_DELETE_PURCHASE_REQUEST_DETAILS", param);
            return result != null && Convert.ToInt32(result) == 1;
        }

        // ===================== دوال مساعدة (للـ ComboBox) =====================

        /// <summary>
        /// جلب جميع الأصناف النشطة للـ ComboBox
        /// </summary>
        public DataTable GetActiveItems()
        {
            //return dal.Select_Data("SP_GET_ACTIVE_ITEMS_FOR_PURCHASE", null);
            return dal.Select_Data("SP_GET_ACTIVE_ITEMS", null);
        }

        /// <summary>
        /// جلب وحدات صنف معين
        /// </summary>
        public DataTable GetItemUnits(long codeItem)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CodeItem", SqlDbType.BigInt) { Value = codeItem };
            return dal.Select_Data("SP_GET_ITEM_UNITS", param);
        }

        /// <summary>
        /// جلب جميع المخازن النشطة
        /// </summary>
        public DataTable GetAllWarehouses()
        {
            return dal.Select_Data("SP_GET_ALL_WAREHOUSES_FOR_PURCHASE", null);
        }

        /// <summary>
        /// جلب جميع الموردين النشطين
        /// </summary>
        public DataTable GetActiveSuppliers()
        {
            return dal.Select_Data("SP_GET_ACTIVE_SUPPLIERS_FOR_PURCHES", null);
        }

        // ===================== دوال جلب الأصناف للاختيار =====================

        /// <summary>
        /// جلب الأصناف الأكثر مبيعاً في فترة محددة
        /// </summary>
        public DataTable GetTopSellingItems(int daysBack = 30, int topCount = 50)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@DaysBack", SqlDbType.Int) { Value = daysBack };
            param[1] = new SqlParameter("@TopCount", SqlDbType.Int) { Value = topCount };
            return dal.Select_Data("SP_GET_TOP_SELLING_ITEMS", param);
        }

        /// <summary>
        /// جلب الأصناف التي نسبة المخزون فيها أقل من النسبة المحددة
        /// </summary>
        public DataTable GetLowStockItems(decimal stockThreshold = 50, int topCount = 100)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@StockThreshold", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = stockThreshold };
            param[1] = new SqlParameter("@TopCount", SqlDbType.Int) { Value = topCount };
            return dal.Select_Data("SP_GET_LOW_STOCK_ITEMS", param);
        }

        /// <summary>
        /// البحث المتقدم عن طلبات الشراء
        /// </summary>
        public DataTable SearchPurchaseRequestsAdvanced(
            string requestNo = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string status = null,
            long? warehouseId = null,
            string priority = null,
            string searchText = null)
        {
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@REQUEST_NO", SqlDbType.NVarChar, 50)
            {
                Value = string.IsNullOrEmpty(requestNo) ? (object)DBNull.Value : requestNo
            };
            param[1] = new SqlParameter("@FROM_DATE", SqlDbType.Date)
            {
                Value = fromDate.HasValue ? (object)fromDate.Value : DBNull.Value
            };
            param[2] = new SqlParameter("@TO_DATE", SqlDbType.Date)
            {
                Value = toDate.HasValue ? (object)toDate.Value : DBNull.Value
            };
            param[3] = new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)
            {
                Value = string.IsNullOrEmpty(status) ? (object)DBNull.Value : status
            };
            param[4] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt)
            {
                Value = warehouseId.HasValue ? (object)warehouseId.Value : DBNull.Value
            };
            param[5] = new SqlParameter("@PRIORITY", SqlDbType.NVarChar, 20)
            {
                Value = string.IsNullOrEmpty(priority) ? (object)DBNull.Value : priority
            };
            param[6] = new SqlParameter("@SEARCH_TEXT", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText
            };
            return dal.Select_Data("SP_SEARCH_PURCHASE_REQUESTS", param);
        }

        /// <summary>
        /// جلب جميع المستخدمين النشطين لملء كومبوبوكس طالب الشراء
        /// </summary>
        public DataTable GetActiveUsers()
        {
            return dal.Select_Data("SP_GET_ACTIVE_USERS_FOR_PURCHASE", null);
        }
    }
}