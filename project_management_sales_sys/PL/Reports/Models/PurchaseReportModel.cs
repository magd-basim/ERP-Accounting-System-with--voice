using System.Data;

namespace project_management_sales_sys.PL.Reports.Models
{
    public class PurchaseReportModel
    {
        public DataTable Summary { get; set; }

        public DataTable InvoiceDetails { get; set; }

        public DataTable ItemDetails { get; set; }

        public DataTable Returns { get; set; }

        public DataTable Requests { get; set; }

        public DataTable Suppliers { get; set; }
    }
}