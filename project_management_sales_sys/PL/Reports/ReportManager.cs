using project_management_sales_sys.BL;
using project_management_sales_sys.Models;
using project_management_sales_sys.PL.Reports.Engine;
using project_management_sales_sys.PL.Reports.forms;
using project_management_sales_sys.PL.Reports.Models;
using System;
using System.Data;
using System.Text;
namespace project_management_sales_sys.PL.Reports
{
    public class ReportManager
    {

        HtmlBuilder builder = new HtmlBuilder();


        // ============================================
        // Sales Comprehensive Report
        // ============================================

        public SalesReportModel GetSalesReport(
            DateTime fromDate,
            DateTime toDate)
        {


            CLS_REPORT_BLL bll =
                new CLS_REPORT_BLL();



            DataSet ds =
                bll.GetSalesReport(
                    fromDate,
                    toDate);



            SalesReportModel model =
                new SalesReportModel();



            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];


            if (ds.Tables.Count > 1)
                model.InvoiceDetails = ds.Tables[1];


            if (ds.Tables.Count > 2)
                model.ItemsDetails = ds.Tables[2];


            if (ds.Tables.Count > 3)
                model.Returns = ds.Tables[3];

            return model;

        }
        public string GenerateSalesReportHtml(
  DateTime fromDate,
  DateTime toDate)
        {

            SalesReportModel model =
                GetSalesReport(fromDate, toDate);


            ReportEngine engine =
                new ReportEngine();


            ReportInfo info = new ReportInfo
            {
                ReportTitle = "تقرير المبيعات الشامل",
                ReportDescription = "تقرير تحليل المبيعات",
                FromDate = fromDate,
                ToDate = toDate,
                CompanyName = "اسم المؤسسة",
                SystemName = "نظام ERP",
                UserName = Environment.UserName,
                
            };


          
            List<ReportSection> sections =
                new List<ReportSection>();

            sections.Insert(0, new ReportSection
            {

                Title = "مؤشرات المبيعات",

                HtmlContent =

 "<div class='cards-container'>"

 +

 builder.GenerateCard(
 "عدد الفواتير",
 model.Summary.Rows[0]["InvoiceCount"].ToString()
 )

 +

 builder.GenerateCard(
 "إجمالي المبيعات",
 model.Summary.Rows[0]["TotalSales"].ToString()
 )

 +

 builder.GenerateCard(
 "المدفوع",
 model.Summary.Rows[0]["TotalPaid"].ToString()
 )

 +

 builder.GenerateCard(
 "المتبقي",
 model.Summary.Rows[0]["TotalRemaining"].ToString()
 )

 +

 "</div>"

            });

            sections.Add(new ReportSection
            {

                Title = "التحليل البياني للمبيعات",

                HtmlContent =

            builder.GenerateChart(
            "salesChart",
            "حركة المبيعات"
            )

            });


            sections.Add(new ReportSection
            {
                Title = "ملخص المبيعات",
                HtmlContent =
                    new HtmlBuilder()
                    .GenerateTable(model.Summary)
            });



            sections.Add(new ReportSection
            {
                Title = "تفاصيل الفواتير",
                HtmlContent =
                    new HtmlBuilder()
                    .GenerateTable(model.InvoiceDetails)
            });



            sections.Add(new ReportSection
            {
                Title = "تفاصيل الأصناف",
                HtmlContent =
                    new HtmlBuilder()
                    .GenerateTable(model.ItemsDetails)
            });



            sections.Add(new ReportSection
            {
                Title = "المرتجعات",
                HtmlContent =
                    new HtmlBuilder()
                    .GenerateTable(model.Returns)
            });

            string chartScript = "";

            if (model.Summary.Rows.Count > 0)
            {

                DataRow row = model.Summary.Rows[0];


                chartScript = $@"

<script>

window.totalSales = {row["TotalSales"]};
window.totalPaid = {row["TotalPaid"]};
window.totalRemaining = {row["TotalRemaining"]};
window.totalReturns = 0;

window.onload=function()
{{
CreateSalesChart();
}}

</script>

";

            }

            string script =
                GenerateSalesChartsScript(model);


            ReportResult result =
                engine.GenerateReport(
                    info,
                    sections,
                    script);


           

            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;

        }
        private string GenerateSalesChartsScript(
    SalesReportModel model)
        {

            StringBuilder script =
                new StringBuilder();


            script.AppendLine("<script>");



            // ==========================
            // رسم حركة المبيعات
            // ==========================

            script.AppendLine(
            "window.salesDates=[");


            if (model.InvoiceDetails != null)
            {

                foreach (DataRow row in model.InvoiceDetails.Rows)
                {

                    DateTime date =
                        Convert.ToDateTime(
                            row["InvoiceDate"]
                        );


                    script.Append(
                        "'" +
                        date.ToString("yyyy-MM-dd")
                        +
                        "',"
                    );

                }

            }


            script.AppendLine("];");



            script.AppendLine(
            "window.salesValues=[");



            if (model.InvoiceDetails != null)
            {

                foreach (DataRow row in model.InvoiceDetails.Rows)
                {

                    script.Append(
                        row["NET_AMOUNT"]
                        +
                        ","
                    );
                }}


            script.AppendLine("];");



            // ==========================
            // طرق الدفع
            // ==========================


            script.AppendLine(
            "window.paymentLabels=[");


            script.AppendLine(
            "'نقدي','شبكة','آجل'"
            );


            script.AppendLine("];");



            script.AppendLine(
            "window.paymentValues=[");


            if (model.Summary.Rows.Count > 0)
            {

                script.Append(
                    model.Summary.Rows[0]["TotalSales"]
                );

            }


            script.AppendLine("];");



            script.AppendLine("</script>");



            return script.ToString();

        }



        // ==========================
        // تقرير المشتريات
        // ==========================


        public PurchaseReportModel GetPurchaseReport(
    DateTime fromDate,
    DateTime toDate)
        {

            CLS_REPORT_BLL bll =
                new CLS_REPORT_BLL();

            DataSet ds =
                bll.GetPurchaseReport(
                    fromDate,
                    toDate);

            PurchaseReportModel model =
                new PurchaseReportModel();

            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];

            if (ds.Tables.Count > 1)
                model.InvoiceDetails = ds.Tables[1];

            if (ds.Tables.Count > 2)
                model.ItemDetails = ds.Tables[2];

            if (ds.Tables.Count > 3)
                model.Returns = ds.Tables[3];

            if (ds.Tables.Count > 4)
                model.Requests = ds.Tables[4];

            if (ds.Tables.Count > 5)
                model.Suppliers = ds.Tables[5];

            return model;
        }

        public string GeneratePurchaseReportHtml(
DateTime fromDate,
DateTime toDate)
        {

            PurchaseReportModel model =
                GetPurchaseReport(fromDate, toDate);

            ReportInfo info =
                new ReportInfo
                {
                    ReportTitle = "تقرير المشتريات الشامل",

                    ReportDescription =
                    "Purchase Comprehensive Report",

                    FromDate = fromDate,

                    ToDate = toDate,

                    CompanyName = "اسم المؤسسة",

                    SystemName = "ERP",

                    UserName = Environment.UserName

                    // Logo مؤجل C
                };

            HtmlBuilder builder =
                new HtmlBuilder();

            List<ReportSection> sections =
                new List<ReportSection>();


            sections.Add(new ReportSection
            {
                Title = "ملخص المشتريات",
                HtmlContent =
                    builder.GenerateTable(model.Summary)
            });

            sections.Add(new ReportSection
            {
                Title = "تفاصيل الفواتير",
                HtmlContent =
                    builder.GenerateTable(model.InvoiceDetails)
            });

            sections.Add(new ReportSection
            {
                Title = "تفاصيل الأصناف",
                HtmlContent =
                    builder.GenerateTable(model.ItemDetails)
            });

            sections.Add(new ReportSection
            {
                Title = "مرتجعات المشتريات",
                HtmlContent =
                    builder.GenerateTable(model.Returns)
            });

            sections.Add(new ReportSection
            {
                Title = "طلبات الشراء",
                HtmlContent =
                    builder.GenerateTable(model.Requests)
            });

            sections.Add(new ReportSection
            {
                Title = "كشف الموردين",
                HtmlContent =
                    builder.GenerateTable(model.Suppliers)
            });

            ReportEngine engine =
                new ReportEngine();

            ReportResult result =
                engine.GenerateReport(
                    info,
                    sections);

            return result.HtmlContent;
        }


        //==================================================
        // STOCK REPORT
        //==================================================

        public StockReportModel GetStockReport(
            DateTime fromDate,
            DateTime toDate)
        {

            CLS_REPORT_BLL bll =
                new CLS_REPORT_BLL();


            DataSet ds =
                bll.GetStockReport(
                    fromDate,
                    toDate);


            StockReportModel model =
                new StockReportModel();


            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];


            if (ds.Tables.Count > 1)
                model.CurrentStock = ds.Tables[1];


            if (ds.Tables.Count > 2)
                model.SupplyDetails = ds.Tables[2];


            if (ds.Tables.Count > 3)
                model.IssueDetails = ds.Tables[3];


            if (ds.Tables.Count > 4)
                model.Requests = ds.Tables[4];


            return model;

        }



        public string GenerateStockReportHtml(
            DateTime fromDate,
            DateTime toDate)
        {

            StockReportModel model =
                GetStockReport(
                    fromDate,
                    toDate);



            ReportInfo info =
                new ReportInfo
                {

                    ReportTitle =
                        "تقرير المخزون الشامل",


                    ReportDescription =
                        "تقرير حركة وأرصدة المخزون",


                    FromDate =
                        fromDate,


                    ToDate =
                        toDate,


                    CompanyName =
                        "اسم المؤسسة",


                    SystemName =
                        "ERP",


                    UserName =
                        Environment.UserName

                    // Logo مؤجل C

                };



            HtmlBuilder builder =
                new HtmlBuilder();



            List<ReportSection> sections =
                new List<ReportSection>();



            //============================================
            // ملخص المخزون
            //============================================

            if (model.Summary != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "ملخص المخزون",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Summary)

                });
            }



            //============================================
            // الرصيد الحالي
            //============================================

            if (model.CurrentStock != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "الرصيد الحالي",


                    HtmlContent =
                        builder.GenerateTable(
                            model.CurrentStock)

                });
            }



            //============================================
            // التوريدات
            //============================================

            if (model.SupplyDetails != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "التوريدات",


                    HtmlContent =
                        builder.GenerateTable(
                            model.SupplyDetails)

                });
            }



            //============================================
            // الصرف
            //============================================

            if (model.IssueDetails != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "الصرف",


                    HtmlContent =
                        builder.GenerateTable(
                            model.IssueDetails)

                });
            }



            //============================================
            // طلبات المخزن
            //============================================

            if (model.Requests != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "طلبات المخزن",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Requests)

                });
            }




            ReportEngine engine =
                new ReportEngine();



            ReportResult result =
                engine.GenerateReport(
                    info,
                    sections);



            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;

        }


        //============================================
        // تقرير حركة الاصناف
        //============================================

        public StockTransactionReportModel GetStockTransactionReport(
      DateTime fromDate,
      DateTime toDate)
        {

            CLS_REPORT_BLL bll =
                new CLS_REPORT_BLL();



            DataSet ds =
                bll.GetStockTransactionReport(
                    fromDate,
                    toDate);



            StockTransactionReportModel model =
                new StockTransactionReportModel();



            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];



            if (ds.Tables.Count > 1)
                model.Transactions = ds.Tables[1];



            return model;

        }






        public string GenerateStockTransactionReportHtml(
            DateTime fromDate,
            DateTime toDate)
        {


            StockTransactionReportModel model =
                GetStockTransactionReport(
                    fromDate,
                    toDate);




            ReportInfo info =
                new ReportInfo
                {

                    ReportTitle =
                        "تقرير حركة الأصناف",


                    ReportDescription =
                        "تقرير يوضح حركة دخول وخروج الأصناف",


                    FromDate =
                        fromDate,


                    ToDate =
                        toDate,


                    CompanyName =
                        "اسم المؤسسة",


                    SystemName =
                        "ERP",


                    UserName =
                        Environment.UserName

                    // Logo مؤجل C

                };




            HtmlBuilder builder =
                new HtmlBuilder();




            List<ReportSection> sections =
                new List<ReportSection>();




            //============================================
            // ملخص حركة الأصناف
            //============================================

            if (model.Summary != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "ملخص حركة الأصناف",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Summary)

                });
            }






            //============================================
            // تفاصيل الحركات
            //============================================

            if (model.Transactions != null)
            {
                sections.Add(new ReportSection
                {

                    Title =
                        "تفاصيل حركة الأصناف",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Transactions)

                });
            }






            ReportEngine engine =
                new ReportEngine();




            ReportResult result =
                engine.GenerateReport(
                    info,
                    sections);




            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;


        }


        //============================================
        // تقرير القيود اليومية
        //============================================

        public JournalReportModel GetJournalReport(
    DateTime fromDate,
    DateTime toDate)
        {

            CLS_REPORT_BLL bll =
                new CLS_REPORT_BLL();



            DataSet ds =
                bll.GetJournalReport(
                    fromDate,
                    toDate);



            JournalReportModel model =
                new JournalReportModel();



            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];



            if (ds.Tables.Count > 1)
                model.JournalDetails = ds.Tables[1];



            if (ds.Tables.Count > 2)
                model.CostCenterSummary = ds.Tables[2];



            if (ds.Tables.Count > 3)
                model.SystemSettings = ds.Tables[3];



            return model;

        }

        public string GenerateJournalReportHtml(
    DateTime fromDate,
    DateTime toDate)
        {


            JournalReportModel model =
                GetJournalReport(
                    fromDate,
                    toDate);




            ReportInfo info =
                new ReportInfo
                {

                    ReportTitle =
                        "تقرير القيود اليومية",


                    ReportDescription =
                        "تقرير تفاصيل وحركة القيود المحاسبية",


                    FromDate =
                        fromDate,


                    ToDate =
                        toDate,


                    CompanyName =
                        "اسم المؤسسة",


                    SystemName =
                        "ERP",


                    UserName =
                        Environment.UserName

                };




            HtmlBuilder builder =
                new HtmlBuilder();




            List<ReportSection> sections =
                new List<ReportSection>();




            //============================================
            // ملخص القيود
            //============================================

            if (model.Summary != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "ملخص القيود اليومية",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Summary)

                });

            }






            //============================================
            // تفاصيل القيود
            //============================================

            if (model.JournalDetails != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تفاصيل القيود اليومية",


                    HtmlContent =
                        builder.GenerateTable(
                            model.JournalDetails)

                });

            }






            //============================================
            // تحليل مراكز التكلفة
            //============================================

            if (model.CostCenterSummary != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تحليل مراكز التكلفة",


                    HtmlContent =
                        builder.GenerateTable(
                            model.CostCenterSummary)

                });

            }





            //============================================
            // بيانات المؤسسة
            //============================================

            if (model.SystemSettings != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "بيانات المؤسسة",


                    HtmlContent =
                        builder.GenerateTable(
                            model.SystemSettings)

                });

            }





            ReportEngine engine =
                new ReportEngine();




            ReportResult result =
                engine.GenerateReport(
                    info,
                    sections);




            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;


        }



        public SalesCustomerProfitReportModel GetSalesCustomerProfitReport
(
DateTime fromDate,
DateTime toDate
)
        {


            CLS_REPORT_BLL bll =
            new CLS_REPORT_BLL();



            DataSet ds =
            bll.GetSalesCustomerProfitReport
            (
            fromDate,
            toDate
            );



            SalesCustomerProfitReportModel model =
            new SalesCustomerProfitReportModel();



            if (ds.Tables.Count > 0)
                model.Summary = ds.Tables[0];



            if (ds.Tables.Count > 1)
                model.CustomersSales = ds.Tables[1];



            if (ds.Tables.Count > 2)
                model.ItemsProfit = ds.Tables[2];



            if (ds.Tables.Count > 3)
                model.WarehouseSales = ds.Tables[3];



            return model;


        }

        public string GenerateSalesCustomerProfitReportHtml
(
    DateTime fromDate,
    DateTime toDate
)
        {


            SalesCustomerProfitReportModel model =
                GetSalesCustomerProfitReport
                (
                    fromDate,
                    toDate
                );



            ReportInfo info =
                new ReportInfo
                {

                    ReportTitle =
                        "تقرير المبيعات والعملاء والربحية",


                    ReportDescription =
                        "تحليل المبيعات والعملاء وتكلفة الأصناف والأرباح",


                    FromDate =
                        fromDate,


                    ToDate =
                        toDate,


                    CompanyName =
                        "اسم المؤسسة",


                    SystemName =
                        "ERP",


                    UserName =
                        Environment.UserName

                };



            HtmlBuilder builder =
                new HtmlBuilder();



            List<ReportSection> sections =
                new List<ReportSection>();



            //============================================
            // ملخص المبيعات والربحية
            //============================================

            if (model.Summary != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "ملخص المبيعات والربحية",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Summary)

                });

            }




            //============================================
            // مبيعات العملاء
            //============================================

            if (model.CustomersSales != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تحليل مبيعات العملاء",


                    HtmlContent =
                        builder.GenerateTable(
                            model.CustomersSales)

                });

            }





            //============================================
            // ربحية الأصناف
            //============================================

            if (model.ItemsProfit != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تحليل ربحية الأصناف",


                    HtmlContent =
                        builder.GenerateTable(
                            model.ItemsProfit)

                });

            }





            //============================================
            // المبيعات حسب المخزن
            //============================================

            if (model.WarehouseSales != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "المبيعات حسب المخزن",


                    HtmlContent =
                        builder.GenerateTable(
                            model.WarehouseSales)

                });

            }





            ReportEngine engine =
                new ReportEngine();



            ReportResult result =
                engine.GenerateReport
                (
                    info,
                    sections
                );



            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;


        }

        // تقرير تقييم المخزون

        public StockValuationReportModel GetStockValuationReport()
        {


            CLS_REPORT_BLL bll =
            new CLS_REPORT_BLL();



            DataSet ds =
            bll.GetStockValuationReport();



            StockValuationReportModel model =
            new StockValuationReportModel();



            if (ds.Tables.Count > 0)

                model.Summary =
                ds.Tables[0];



            if (ds.Tables.Count > 1)

                model.ItemsValuation =
                ds.Tables[1];



            if (ds.Tables.Count > 2)

                model.WarehouseValuation =
                ds.Tables[2];



            if (ds.Tables.Count > 3)

                model.LastPurchasePrice =
                ds.Tables[3];



            return model;


        }


        public string GenerateStockValuationReportHtml()
        {


            StockValuationReportModel model =
                GetStockValuationReport();



            ReportInfo info =
                new ReportInfo
                {

                    ReportTitle =
                        "تقرير تقييم المخزون",


                    ReportDescription =
                        "تقييم قيمة المخزون حسب متوسط التكلفة المرجح",


                    CompanyName =
                        "اسم المؤسسة",


                    SystemName =
                        "ERP",


                    UserName =
                        Environment.UserName

                };



            HtmlBuilder builder =
                new HtmlBuilder();



            List<ReportSection> sections =
                new List<ReportSection>();




            //============================================
            // ملخص تقييم المخزون
            //============================================

            if (model.Summary != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "ملخص تقييم المخزون",


                    HtmlContent =
                        builder.GenerateTable(
                            model.Summary)

                });

            }




            //============================================
            // تقييم الأصناف
            //============================================

            if (model.ItemsValuation != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تقييم المخزون حسب الصنف",


                    HtmlContent =
                        builder.GenerateTable(
                            model.ItemsValuation)

                });

            }




            //============================================
            // تقييم المخازن
            //============================================

            if (model.WarehouseValuation != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "تقييم المخزون حسب المخزن",


                    HtmlContent =
                        builder.GenerateTable(
                            model.WarehouseValuation)

                });

            }




            //============================================
            // آخر أسعار الشراء
            //============================================

            if (model.LastPurchasePrice != null)
            {

                sections.Add(new ReportSection
                {

                    Title =
                        "آخر أسعار الشراء",


                    HtmlContent =
                        builder.GenerateTable(
                            model.LastPurchasePrice)

                });

            }




            ReportEngine engine =
                new ReportEngine();



            ReportResult result =
                engine.GenerateReport
                (
                    info,
                    sections
                );



            return result.Success
                ? result.HtmlContent
                : result.ErrorMessage;


        }
    }
}