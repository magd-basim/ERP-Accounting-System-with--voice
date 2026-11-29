using System.Data;

namespace project_management_sales_sys.Models
{
    public class StockTransactionReportModel
    {
        public DataTable Summary { get; set; }

        public DataTable Transactions { get; set; }
    }
}