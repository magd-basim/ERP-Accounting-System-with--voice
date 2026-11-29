using System;

namespace project_management_sales_sys.PL.Reports.Models
{
    public class ReportInfo
    {
        //=========================================
        // معلومات التقرير
        //=========================================

        public string ReportTitle { get; set; }

        public string ReportDescription { get; set; }

        //=========================================
        // معلومات المؤسسة
        //=========================================

        public string CompanyName { get; set; }

        public string SystemName { get; set; }

        public string LogoPath { get; set; }

        //=========================================
        // الفترة
        //=========================================

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        //=========================================
        // معلومات الإصدار
        //=========================================

        public DateTime PrintDate { get; set; }

        public string UserName { get; set; }

        //=========================================
        // القالب
        //=========================================

        public string TemplateName { get; set; }

        //=========================================
        // Widgets (الإضافات الجديدة)
        //=========================================

        // بطاقات الإحصائيات
        public string KPIHtml { get; set; }

        // الرسوم البيانية
        public string ChartsHtml { get; set; }

        // أي JavaScript خاص بالتقرير
        public string ReportScripts { get; set; }

        //=========================================
        // Constructor
        //=========================================

        public ReportInfo()
        {
            PrintDate = DateTime.Now;

            SystemName = "Asset Management System";

            KPIHtml = "";

            ChartsHtml = "";

            ReportScripts = "";
        }
    }
}