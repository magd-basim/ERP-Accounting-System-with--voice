namespace project_management_sales_sys.PL.Reports.Models
{
    public class ReportResult
    {

     
        // محتوى HTML النهائي
        public string HtmlContent { get; set; }


        // عنوان التقرير
        public string ReportTitle { get; set; }


        // عدد السجلات
        public int RecordsCount { get; set; }


        // حالة التنفيذ
        public bool Success { get; set; }


        // رسالة الخطأ
        public string ErrorMessage { get; set; }
        // الكود الخاص في JS
        

        public string ScriptContent { get; set; }
    }
}