using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Data;
using project_management_sales_sys.DAL;

namespace project_management_sales_sys.BL
{
    internal class CLS_SUPPLIERS
    {
        DataAccessLayer dal = new();
        // دالة جلب جميع الموردين
        public DataTable GetAllSuppliersFull()
        {
            return dal.Select_Data("SP_GET_ALL_SUPPLIERS_FULL", null);
        }

        public DataTable GetActiveSuppliersFull()
        {
            return dal.Select_Data("SP_GET_ACTIVE_SUPPLIERS_FOR_PURCHES", null);
        }

        public long InsertSupplier(string name, string taxNo, string contact, string phone, string email, string address, decimal? creditLimit, bool isActive, string accountId)
        {
            SqlParameter[] param = new SqlParameter[]
            {
                //new SqlParameter("@SUPPLYER_CODE", SqlDbType.BigInt) { Value = supplierCod },
                new SqlParameter("@SUPPLIER_NAME", SqlDbType.NVarChar, 200) { Value = name },
                new SqlParameter("@TAX_NUMBER", SqlDbType.NVarChar, 50) { Value = (object)taxNo ?? DBNull.Value },
                new SqlParameter("@CONTACT_PERSON", SqlDbType.NVarChar, 100) { Value = (object)contact ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_PHONE", SqlDbType.NVarChar, 20) { Value = (object)phone ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_EMAIL", SqlDbType.NVarChar, 100) { Value = (object)email ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_ADDRESS", SqlDbType.NVarChar, -1) { Value = (object)address ?? DBNull.Value },
                new SqlParameter("@CREDIT_LIMIT", SqlDbType.Decimal, 18) { Value = (object?)creditLimit ?? DBNull.Value },
                new SqlParameter("@IS_ACTIVE", SqlDbType.Bit) { Value = isActive },
                new SqlParameter("@AccountID", SqlDbType.NVarChar, 20) { Value = string.IsNullOrEmpty(accountId) ? (object)DBNull.Value : accountId }
            };
            object result = dal.ExecuteScalar("SP_INSERT_SUPPLIER", param);
            return Convert.ToInt64(result);
        }

        public void EditSupplier(long code, string name, string taxNo, string contact, string phone, string email, string address, decimal? creditLimit, bool isActive)
        {
            SqlParameter[] param = new SqlParameter[]
            {

                new SqlParameter("@SUPPLYER_CODE", SqlDbType.BigInt) { Value = code },
                new SqlParameter("@SUPPLIER_NAME", SqlDbType.NVarChar, 200) { Value = name },
                new SqlParameter("@TAX_NUMBER", SqlDbType.NVarChar, 50) { Value = (object)taxNo ?? DBNull.Value },
                new SqlParameter("@CONTACT_PERSON", SqlDbType.NVarChar, 100) { Value = (object)contact ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_PHONE", SqlDbType.NVarChar, 20) { Value = (object)phone ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_EMAIL", SqlDbType.NVarChar, 100) { Value = (object)email ?? DBNull.Value },
                new SqlParameter("@SUPPLIER_ADDRESS", SqlDbType.NVarChar, -1) { Value = (object)address ?? DBNull.Value },
                new SqlParameter("@CREDIT_LIMIT", SqlDbType.Decimal) { Value = (object ?)creditLimit ?? DBNull.Value },
                new SqlParameter("@IS_ACTIVE", SqlDbType.Bit) { Value = isActive },
            };
            dal.Excute_command("SP_UPDATE_SUPPLIER", param);
        }

        // دالة البحث عن مورد
        public void CancelSupplier(long supplierCode)
        {
            SqlParameter[] param = { new SqlParameter("@SUPPLYER_CODE", SqlDbType.BigInt) { Value = supplierCode } };
            dal.ExecuteScalar("SP_CANCEL_SUPPLIER", param);
        }

        public DataTable SearchSupplier(string searchText)
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@searchText", SqlDbType.NVarChar, 100);
            param[0].Value = searchText;
            return dal.Select_Data("SP_SEARCH_SUPPLIERS", param);
        }

        // دالة للحصول على الرقم التالي للمورد
        public string GetLastSupplierID()
        {
            DataTable dt = dal.Select_Data("SP_GetLastSupplierID", null);
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["NEXT_ID"].ToString()!;
            return "SUP-001";
        }

        public bool? IsSupplierActive(long supplierCode)
        {
            SqlParameter[] param = { new SqlParameter("@SUPPLYER_CODE", SqlDbType.BigInt) { Value = supplierCode } };
            DataTable dt = dal.Select_Data("SP_CHECK_SUPPLIER_ACTIVE", param);
            if (dt.Rows.Count == 0) return null; // لم يوجد المورد
            int result = Convert.ToInt32(dt.Rows[0]["IS_ACTIVE"]);
            if (result == -1) return null;
            return result == 1;
        }
    }
}
