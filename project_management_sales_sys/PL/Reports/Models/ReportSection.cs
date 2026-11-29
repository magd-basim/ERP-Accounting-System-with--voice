namespace project_management_sales_sys.PL.Reports.Models
{
    public class ReportSection
    {
        public string Title { get; set; }

        public string HtmlContent { get; set; }

        public bool PageBreakAfter { get; set; } = false;

        public string CssClass { get; set; } = "";
    }
}