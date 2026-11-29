using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using project_management_sales_sys.DAL;

namespace project_management_sales_sys.BL
{
    class CLS_SYSTEM_CONFIG
    {
        // 1. دالة جلب الإعدادات الحالية من قاعدة البيانات
        public DataTable GET_SYSTEM_CONFIG()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();

            // استدعاء الإجراء المخزن الذي أنشأناه سابقاً
            dt = DAL.Select_Data("SP_GET_SYSTEM_CONFIG", null);
            DAL.Close();

            return dt;
        }

        // 2. دالة تحديث وحفظ الإعدادات المركزية
      
            public void UPDATE_SYSTEM_CONFIG(
                string CashSalesAccount, string CustomersAccount, string AllowedDiscountAccount, string SalesReturnsAccount,
                string PurchasesAccount, string SuppliersAccount, string EarnedDiscountAccount, string PurchasesReturnsAccount,
                string MainBoxAccount, string TaxAccount, string CurrencyDiffAccount, string RetainedEarningsAccount,
                string InventoryAccount, string COGSAccount, string PartnersAccount, string ScrapLossesAccount, string FixedAssetsAccount , string CurrentAssetsAccount)
            {
                DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
                DAL.Open();

                SqlParameter[] param = new SqlParameter[18];

                // 1. إعدادات حركة المبيعات والعملاء
                param[0] = new SqlParameter("@CashSalesAccount", SqlDbType.NVarChar, 20) { Value = CashSalesAccount };
                param[1] = new SqlParameter("@CustomersAccount", SqlDbType.NVarChar, 20) { Value = CustomersAccount };
                param[2] = new SqlParameter("@AllowedDiscountAccount", SqlDbType.NVarChar, 20) { Value = AllowedDiscountAccount };
                param[3] = new SqlParameter("@SalesReturnsAccount", SqlDbType.NVarChar, 20) { Value = SalesReturnsAccount };

                // 2. إعدادات حركة المشتريات والموردين
                param[4] = new SqlParameter("@PurchasesAccount", SqlDbType.NVarChar, 20) { Value = PurchasesAccount };
                param[5] = new SqlParameter("@SuppliersAccount", SqlDbType.NVarChar, 20) { Value = SuppliersAccount };
                param[6] = new SqlParameter("@EarnedDiscountAccount", SqlDbType.NVarChar, 20) { Value = EarnedDiscountAccount };
                param[7] = new SqlParameter("@PurchasesReturnsAccount", SqlDbType.NVarChar, 20) { Value = PurchasesReturnsAccount };

                // 3. الحسابات العامة والضرائب
                param[8] = new SqlParameter("@MainBoxAccount", SqlDbType.NVarChar, 20) { Value = MainBoxAccount };
                param[9] = new SqlParameter("@TaxAccount", SqlDbType.NVarChar, 20) { Value = TaxAccount };
                param[10] = new SqlParameter("@PartnersAccount", SqlDbType.NVarChar, 20) { Value = PartnersAccount };
                param[11] = new SqlParameter("@RetainedEarningsAccount", SqlDbType.NVarChar, 20) { Value = RetainedEarningsAccount };

                // 4. حسابات المخازن والتوالف
                param[12] = new SqlParameter("@InventoryAccount", SqlDbType.NVarChar, 20) { Value = InventoryAccount };
                param[13] = new SqlParameter("@COGSAccount", SqlDbType.NVarChar, 20) { Value = COGSAccount };
                param[14] = new SqlParameter("@ScrapLossesAccount", SqlDbType.NVarChar, 20) { Value = ScrapLossesAccount };
                param[15] = new SqlParameter("@CurrencyDifferencesAccount", SqlDbType.NVarChar, 20) { Value = CurrencyDiffAccount };

                param[16] = new SqlParameter("@FixedAssetsAccount", SqlDbType.NVarChar, 20) { Value = FixedAssetsAccount };
                param[17] = new SqlParameter("@CurrentAssetsAccount", SqlDbType.NVarChar, 20) { Value = CurrentAssetsAccount };
            DAL.Excute_command("SP_UPDATE_SYSTEM_CONFIG", param);
                DAL.Close();
            }
        }
    }





