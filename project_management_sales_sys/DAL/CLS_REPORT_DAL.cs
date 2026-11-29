using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace project_management_sales_sys.DAL
{
    public class CLS_REPORT_DAL
    {

        private readonly DataAccessLayer dal;


        public CLS_REPORT_DAL()
        {
            dal = new DataAccessLayer();
        }

        // تقرير المبيعات الشامل

        public DataSet GetSalesReport(
            DateTime fromDate,
            DateTime toDate)
        {

            SqlParameter[] param =
            {
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate)
            };


            DataSet ds =
                dal.Select_Data_Set(
                    "SP_REPORT_SALES_COMPREHENSIVE",
                    param);


            return ds;

        }
        // تقرير المشريات الشامل

        public DataSet GetPurchaseReport(
    DateTime fromDate,
    DateTime toDate)
        {
            DataAccessLayer dal = new DataAccessLayer();

            SqlParameter[] param =
            {
        new SqlParameter("@FromDate", fromDate),
        new SqlParameter("@ToDate", toDate)
    };

            return dal.Select_Data_Set(
                "SP_REPORT_PURCHASES_COMPREHENSIVE",
                param);
        }

        // تقرير المخزون الشامل رقم 1
        public DataSet GetStockReport(DateTime fromDate, DateTime toDate)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@FromDate", fromDate),
        new SqlParameter("@ToDate", toDate)
    };

            return dal.Select_Data_Set(
                "SP_REPORT_STOCK_COMPREHENSIVE",
                param);
        }
        // تقرير حركة الاصناف في المخزن
        public DataSet GetStockTransactionReport(
    DateTime fromDate,
    DateTime toDate)
        {
            SqlParameter[] param =
            {
        new SqlParameter("@FROM_DATE", fromDate),
        new SqlParameter("@TO_DATE", toDate)
    };


            return dal.Select_Data_Set(
                "SP_REPORT_STOCK_TRANSACTION",
                param);
        }
        // تقرير القيود اليومية رقم 1
        public DataSet GetJournalReport(
    DateTime fromDate,
    DateTime toDate)
        {

            SqlParameter[] param =
            {

        new SqlParameter("@FROM_DATE",fromDate),

        new SqlParameter("@TO_DATE",toDate)

    };


            return dal.Select_Data_Set(
                "SP_REPORT_JOURNAL",
                param);

        }

        public DataSet GetSalesCustomerProfitReport
(
DateTime fromDate,
DateTime toDate
)
        {


            SqlParameter[] param =
            {

        new SqlParameter("@FROM_DATE",fromDate),

        new SqlParameter("@TO_DATE",toDate)

    };



            return dal.Select_Data_Set(
                "SP_REPORT_SALES_CUSTOMERS_PROFIT",
                param);


        }
        public DataSet GetStockValuationReport()
        {


            return dal.Select_Data_Set(
                "SP_REPORT_STOCK_VALUATION",
                null
            );


        }
    }
}