//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using ClosedXML.Excel;
//using HtmlAgilityPack;
//using MailKit.Net.Smtp;
//using MailKit.Security;
//using Microsoft.Web.WebView2.Core;
//using Microsoft.Web.WebView2.WinForms;
//using MimeKit;
//using NAudio.Midi;
//using System;
//using System.Data;
//using System.IO;
//using System.Net.Mail;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using AgilityHtmlDocument = HtmlAgilityPack.HtmlDocument;
using ClosedXML.Excel;
using MailKit.Security;
using Microsoft.Data.SqlClient;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using MimeKit;
using project_management_sales_sys.DAL;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// Aliases لحل تعارض الأسماء مع System.Windows.Forms و System.Net.Mail
using AgilityHtmlDocument = HtmlAgilityPack.HtmlDocument;
using MailKitSmtpClient = MailKit.Net.Smtp.SmtpClient;
using System.Diagnostics;

namespace project_management_sales_sys.BL
{


    // NuGet المطلوبة:
    // Microsoft.Web.WebView2 / HtmlAgilityPack / ClosedXML / MailKit

    /// <summary>
    /// كلاس واحد في طبقة BL يضم كل منطق خيارات الطباعة:
    /// (النموذج + التحويل PDF/Excel + الطباعة + الإيميل + المعاينة)
    /// أي واجهة في النظام تستخدم نفس هذا الكلاس دون تكرار.
    /// </summary>
    public class PrintOptionsBL : IDisposable
    {
        // ================== الأنواع المشتركة (Nested Types) ==================
        DataAccessLayer DAL;
        public enum ReportOutputType
        {
            DirectPrint,
            SavePdf,
            ExportExcel,
            SendEmail,
            SendWhatsApp
        }

        public static string SenderEmail { get; set; } = "mohammedmoneer711@gmail.com";

        public static class WhatsAppHelper
        {
            public static void OpenWhatsApp(
                string phone,
                string message)
            {
                try
                {
                    // إزالة أي رموز من الرقم
                    phone = phone.Replace("+", "")
                                 .Replace(" ", "")
                                 .Replace("-", "");

                    string url =
                        $"https://wa.me/{phone}?text={Uri.EscapeDataString(message)}";


                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    throw new Exception(
                        "تعذر فتح الواتساب: " + ex.Message);
                }
            }
        }

        public PrintOptionsBL()
        {
            DAL = new DataAccessLayer();
        }

        public class ReportTypeItem
        {
            public string Key { get; set; }
            public string Text { get; set; }

            public ReportTypeItem(string key, string text)
            {
                Key = key;
                Text = text;
            }

            public override string ToString() => Text;
        }




        public class ReportPrintOptions
        {
            public string WhatsAppNumber { get; set; }
            public string ReportTypeKey { get; set; }
            public string ReportTypeText { get; set; }

            public bool ShowItemDetails { get; set; } = true;
            public bool ShowCompanyLogo { get; set; } = true;
            public bool ShowSignature { get; set; } = true;
            public bool ShowDateTime { get; set; } = true;

            public ReportOutputType OutputType { get; set; } = ReportOutputType.DirectPrint;

            public string FileName { get; set; } = "Report";
            public string SavePath { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            public string EmailTo { get; set; }
            public string EmailSubject { get; set; }
            public string EmailExtraAttachmentPath { get; set; }

            public string FullFilePathWithoutExtension =>
                Path.Combine(SavePath ?? "", FileName ?? "Report");
        }

        // كل واجهة تمرر دالة من هذا النوع لتوليد HTML الخاص بتقريرها
        public delegate string GenerateReportHtmlHandler(ReportPrintOptions options);

        // ================== إعدادات البريد (Gmail) ==================

      
        public string SenderAppPassword { get; set; } = "ydlf rneq wyqp owtc"; // App Password وليس كلمة المرور العادية
        public string SenderDisplayName { get; set; } = "الدغيش ";

        // ================== WebView2 (مستضاف داخلياً وبشكل مخفي) ==================

        private Form _hostForm;
        private WebView2 _webView;
        private bool _initialized;

        private void EnsureHost()
        {
            if (_webView != null) return;

            _webView = new WebView2 { Dock = DockStyle.Fill };
            _hostForm = new Form
            {
                ShowInTaskbar = false,
                WindowState = FormWindowState.Minimized,
                FormBorderStyle = FormBorderStyle.None,
                Size = new System.Drawing.Size(2, 2),
                StartPosition = FormStartPosition.Manual,
                Location = new System.Drawing.Point(-2000, -2000)
            };
            _hostForm.Controls.Add(_webView);
            _hostForm.Show();
        }

        private async Task EnsureInitializedAsync()
        {
            EnsureHost();
            if (_initialized) return;
            await _webView.EnsureCoreWebView2Async(null);
            _initialized = true;
        }

        private async Task NavigateAndWaitAsync(string html)
        {
            await EnsureInitializedAsync();

            var tcs = new TaskCompletionSource<bool>();
            void Handler(object s, CoreWebView2NavigationCompletedEventArgs e)
            {
                _webView.CoreWebView2.NavigationCompleted -= Handler;
                tcs.TrySetResult(e.IsSuccess);
            }
            _webView.CoreWebView2.NavigationCompleted += Handler;
            _webView.CoreWebView2.NavigateToString(html);
            await tcs.Task;
        }

        // ================== PDF ==================

        public async Task<string> SaveAsPdfAsync(string html, string fullPathWithoutExtension)
        {
            await NavigateAndWaitAsync(html);

            var pdfPath = fullPathWithoutExtension + ".pdf";
            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath) ?? ".");

            var printSettings = _webView.CoreWebView2.Environment.CreatePrintSettings();
            printSettings.ShouldPrintBackgrounds = true;
            printSettings.ShouldPrintHeaderAndFooter = false;

            await _webView.CoreWebView2.PrintToPdfAsync(pdfPath, printSettings);
            return pdfPath;
        }

        // ================== طباعة مباشرة ==================

        public async Task PrintDirectAsync(string html, bool showPrintDialog)
        {
            await NavigateAndWaitAsync(html);

            if (showPrintDialog)
            {
                _webView.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.System);
            }
            else
            {
                var printSettings = _webView.CoreWebView2.Environment.CreatePrintSettings();
                await _webView.CoreWebView2.PrintAsync(printSettings);
            }
        }



        private static string CleanText(string raw) =>
                System.Net.WebUtility.HtmlDecode(raw).Trim();

        // ================== إرسال بريد Gmail ==================

        public async Task SendEmailAsync(
    string toEmail,
    string subject,
    string bodyHtml,
    string attachmentPath,
    string extraAttachmentPath = null)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(SenderDisplayName, SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = bodyHtml };

            if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
                builder.Attachments.Add(attachmentPath);

            if (!string.IsNullOrWhiteSpace(extraAttachmentPath) && File.Exists(extraAttachmentPath))
                builder.Attachments.Add(extraAttachmentPath);

            message.Body = builder.ToMessageBody();

            using var client = new MailKitSmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(SenderEmail, SenderAppPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        // ================== معاينة HTML ==================
        // بدل عمل فورم منفصل، المعاينة تُبنى هنا ديناميكياً داخل نفس الكلاس

        public void ShowPreview(string html, IWin32Window owner = null)
        {
            using var previewForm = new Form
            {
                Text = "معاينة التقرير",
                Size = new System.Drawing.Size(2000, 2000),
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            var wv = new WebView2 { Dock = DockStyle.Fill };
            previewForm.Controls.Add(wv);

            previewForm.Load += async (s, e) =>
            {
                await wv.EnsureCoreWebView2Async(null);
                wv.CoreWebView2.NavigateToString(html);
            };

            if (owner != null)
                previewForm.ShowDialog(owner);
            else
                previewForm.ShowDialog();
        }




        // ================== تنظيف الموارد ==================

        public void Dispose()
        {
            _webView?.Dispose();
            _hostForm?.Close();
            _hostForm?.Dispose();
        }








      



        public string SaveAsExcel(string html, string fullPathWithoutExtension, string sheetName = "التقرير")
        {
            var doc = new AgilityHtmlDocument();
            doc.LoadHtml(html);

            var table = doc.DocumentNode.SelectSingleNode("//table");
            if (table == null)
                throw new InvalidOperationException("لم يتم العثور على جدول بيانات (table) داخل التقرير لتصديره إلى Excel.");

            var dt = new DataTable();
            var rows = table.SelectNodes(".//tr");
            if (rows == null || rows.Count == 0)
                throw new InvalidOperationException("جدول التقرير لا يحتوي على صفوف بيانات.");

            var headerCells = rows[0].SelectNodes("th|td");
            foreach (var cell in headerCells)
                dt.Columns.Add(CleanText(cell.InnerText));

            for (int r = 1; r < rows.Count; r++)
            {
                var cells = rows[r].SelectNodes("td|th");
                if (cells == null) continue;

                var dr = dt.NewRow();
                for (int c = 0; c < cells.Count && c < dt.Columns.Count; c++)
                    dr[c] = CleanText(cells[c].InnerText);

                dt.Rows.Add(dr);
            }

            var xlsxPath = fullPathWithoutExtension + ".xlsx";
            Directory.CreateDirectory(Path.GetDirectoryName(xlsxPath) ?? ".");

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(dt, sheetName);
            ws.RightToLeft = true;
            ws.Columns().AdjustToContents();
            workbook.SaveAs(xlsxPath);

            return xlsxPath;
        }

        internal DataRow GetCompanyInfo()
        {
            throw new NotImplementedException();
        }



        public async Task ShowPreview(WebView2 webView, string htmlContent)
        {
            try
            {
                // 1. التأكد من تهيئة WebView2
                await webView.EnsureCoreWebView2Async(null);

                // 2. التحقق من أن نص الـ HTML ليس فارغاً أو null
                if (string.IsNullOrWhiteSpace(htmlContent))
                {
                    htmlContent = "<html><body><h2 style='color:red;text-align:center;'>لا توجد بيانات أو حدث خطأ أثناء إنشاء التقرير</h2></body></html>";
                }

                // 3. إذا كان الحجم كبيراً جداً، يفضل استخدام NavigateToString بآمان أو حفظه كملف مؤقت
                if (htmlContent.Length > 1_500_000) // أكثر من 1.5 ميجابايت تقريباً
                {
                    string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "temp_report.html");
                    System.IO.File.WriteAllText(tempPath, htmlContent, Encoding.UTF8);
                    webView.CoreWebView2.Navigate(tempPath);
                }
                else
                {
                    // الاستدعاء المباشر بعد التأكد من صحة النص
                    webView.CoreWebView2.NavigateToString(htmlContent);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل معاينة التقرير: " + ex.Message, "خطأ معاينة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




    }
}
