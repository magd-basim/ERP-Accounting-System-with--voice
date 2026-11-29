using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using project_management_sales_sys.DAL;
using System;
using System.Data;

namespace project_management_sales_sys.BL
{
    public class CLS_REPORT_BLL
    {

        private readonly CLS_REPORT_DAL dal;


        public CLS_REPORT_BLL()
        {
            dal = new CLS_REPORT_DAL();
        }



        // تقرير المبيعات الشامل

        public DataSet GetSalesReport(
            DateTime fromDate,
            DateTime toDate)
        {

            return dal.GetSalesReport(
                fromDate,
                toDate);

        }
        // تقرير المشتريات الشامل

        public DataSet GetPurchaseReport(
    DateTime fromDate,
    DateTime toDate)
        {
            CLS_REPORT_DAL dal =
                new CLS_REPORT_DAL();

            return dal.GetPurchaseReport(
                fromDate,
                toDate);
        }

        // تقرير المخازن الشاملر رقم 1
        //




        public DataSet GetStockReport(
DateTime fromDate,
DateTime toDate)
        {
            return dal.GetStockReport(
                fromDate,
                toDate);
        }

        public DataSet GetStockTransactionReport(
    DateTime fromDate,
    DateTime toDate)
        {
            return dal.GetStockTransactionReport(
                fromDate,
                toDate);
        }

        public DataSet GetJournalReport(
    DateTime fromDate,
    DateTime toDate)
        {

            return dal.GetJournalReport(
                fromDate,
                toDate);

        }
        public DataSet GetSalesCustomerProfitReport
(
DateTime fromDate,
DateTime toDate
)
        {


            return dal.GetSalesCustomerProfitReport
            (
                fromDate,
                toDate
            );


        }

        public DataSet GetStockValuationReport()
        {

            return dal.GetStockValuationReport();

        }
    }
}