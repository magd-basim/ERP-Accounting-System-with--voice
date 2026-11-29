using System.Data;

namespace project_management_sales_sys.PL.Reports.Models
{
    public class SalesReportModel
    {

        public DataTable Summary { get; set; }

        public DataTable InvoiceDetails { get; set; }

        public DataTable ItemsDetails { get; set; }

        public DataTable Returns { get; set; }


    }
}