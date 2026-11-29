using project_management_sales_sys.PL.Reports.Models;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace project_management_sales_sys.PL.Reports.Engine
{
    public class ReportEngine
    {

        public ReportResult GenerateReport(
            ReportInfo info,
            List<ReportSection> sections,
            string scriptContent = "")
        {

            ReportResult result = new ReportResult();
            
            try
            {

                string templatePath =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "PL",
                        "Reports",
                        "Templates",
                        "BaseReport.html"
                    );


                string cssPath =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "PL",
                        "Reports",
                        "Templates",
                        "Report.css"
                    );


                string jsPath =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "PL",
                        "Reports",
                        "Templates",
                        "Report.js"
                    );



                string html =
                    File.ReadAllText(templatePath);



                string css = "";

                if (File.Exists(cssPath))
                {
                    css =
                    File.ReadAllText(cssPath);
                }



                string js = "";

                if (File.Exists(jsPath))
                {
                    js =
                    File.ReadAllText(jsPath);
                }



                // دمج CSS

                html =
                html.Replace(
                    "<link rel=\"stylesheet\" href=\"Report.css\">",
                    "<style>" + css + "</style>"
                );



                // دمج JavaScript العام

                html =
                html.Replace(
                    "</body>",
                    "<script>"
                    + js +
                    "</script></body>"
                );



                // =========================
                // بيانات التقرير
                // =========================


                html =
                html.Replace(
                    "{{REPORT_TITLE}}",
                    info.ReportTitle ?? ""
                );


                html =
                html.Replace(
                    "{{REPORT_DESCRIPTION}}",
                    info.ReportDescription ?? ""
                );


                html =
                html.Replace(
                    "{{COMPANY_NAME}}",
                    info.CompanyName ?? ""
                );


                html =
                html.Replace(
                    "{{SYSTEM_NAME}}",
                    info.SystemName ?? ""
                );


                html =
                html.Replace(
                    "{{FROM_DATE}}",
                    info.FromDate.ToString("yyyy/MM/dd")
                );


                html =
                html.Replace(
                    "{{TO_DATE}}",
                    info.ToDate.ToString("yyyy/MM/dd")
                );


                html =
                html.Replace(
                    "{{PRINT_DATE}}",
                    DateTime.Now.ToString("yyyy/MM/dd")
                );


                html =
                html.Replace(
                    "{{PRINT_TIME}}",
                    DateTime.Now.ToString("HH:mm")
                );


                html =
                html.Replace(
                    "{{USER_NAME}}",
                    info.UserName ?? ""
                );



                // =========================
                // Logo
                // =========================


                string logo =
                    ConvertImageToBase64(
                        info.LogoPath
                    );


                html =
                html.Replace(
                    "{{LOGO}}",
                    logo
                );



                // =========================
                // Sections
                // =========================


                StringBuilder body =
                    new StringBuilder();



                foreach (var section in sections)
                {

                    body.AppendLine($@"

<div class='report-section {section.CssClass}'>

<h2>{section.Title}</h2>

{section.HtmlContent}

</div>


");


                    if (section.PageBreakAfter)
                    {

                        body.AppendLine(
                            "<div class='page-break'></div>"
                        );

                    }

                }

                html = html.Replace(
                    "{{KPI_CARDS}}",
                    info.KPIHtml);

                html = html.Replace(
                    "{{CHARTS}}",
                    info.ChartsHtml);

                html = html.Replace(
                    "{{REPORT_SCRIPTS}}",
                    info.ReportScripts);


                html =
                html.Replace(
                    "{{REPORT_CONTENT}}",
                    body.ToString()
                );



                html =
                html.Replace(
                    "{{Content}}",
                    body.ToString()
                );



                // =========================
                // Chart / Dynamic JS Data
                // =========================


                html =
                html.Replace(
                    "{{SCRIPT_DATA}}",
                    scriptContent ?? ""
                );



                result.ReportTitle =
                    info.ReportTitle;



                result.ScriptContent =
                    scriptContent;



                result.HtmlContent =
                    html;



                result.Success = true;


            }
            catch (Exception ex)
            {

                result.Success = false;

                result.ErrorMessage =
                    ex.Message;

            }


            return result;

        }



        private string ConvertImageToBase64(
            string imagePath)
        {


            if (string.IsNullOrEmpty(imagePath))
                return "";



            if (!File.Exists(imagePath))
                return "";



            byte[] bytes =
                File.ReadAllBytes(
                    imagePath
                );


            return
            "data:image/png;base64,"
            +
            Convert.ToBase64String(bytes);


        }



        public string GenerateSection(
            string title,
            string htmlContent)
        {

            return $@"

<div class='report-section'>

<h2>{title}</h2>

{htmlContent}

</div>

";

        }


    }
}