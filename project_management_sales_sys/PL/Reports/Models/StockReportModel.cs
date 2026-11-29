using System.Data;

namespace project_management_sales_sys.PL.Reports.Models
{

    public class StockReportModel
    {
        public DataTable Summary { get; set; }

        public DataTable CurrentStock { get; set; }

        public DataTable SupplyDetails { get; set; }

        public DataTable IssueDetails { get; set; }

        public DataTable Requests { get; set; }
    }
}