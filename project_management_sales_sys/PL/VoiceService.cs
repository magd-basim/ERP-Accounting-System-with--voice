using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace project_management_sales_sys.PL
{
    public static class VoiceService
    {
        public static WebView2 localWebView;
        private static bool isPageLoaded = false;

        public static async void InitializeForForm(Form currentForm, int x = 520, int y = 80, int width = 430, int height = 350)
{
    if (localWebView != null)
    {
        if (localWebView.Parent != null)
        {
            localWebView.Parent.Controls.Remove(localWebView);
        }
    }
    else
    {
        localWebView = new WebView2();
    }

    try
    {
        // إعدادات الأبعاد والموقع
        localWebView.Width = width;
        localWebView.Height = height;
        localWebView.Location = new Point(x, y);
        localWebView.Visible = true;

        // إضافته للواجهة الحالية فوراً
        currentForm.Controls.Add(localWebView);

        // 🔥 [الحل القاطع]: إجبار الويندوز على وضع المتصفح في الطبقة العليا فوق كل الأزرار واللوحات
        localWebView.BringToFront(); 
        currentForm.Refresh(); // إنعاش الشاشة برمجياً لإظهار العنصر الجديد

        // تهيئة النواة
        await localWebView.EnsureCoreWebView2Async(null);

        // الموافقة التلقائية الصامتة على المايك
        localWebView.CoreWebView2.PermissionRequested += (s, args) =>
        {
            if (args.PermissionKind == Microsoft.Web.WebView2.Core.CoreWebView2PermissionKind.Microphone)
            {
                args.State = Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Allow;
            }
        };

        // زرع كود الـ HTML المباشر
        string inlineHtml = @"
        <!DOCTYPE html>
        <html lang='ar' dir='rtl'>
        <head>
            <meta charset='UTF-8'>
            <style>
                body { font-family: 'Segoe UI', Tahoma; background-color: #1e1e2e; color: #cdd6f4; text-align: center; margin: 0; padding: 10px; }
                .container { background-color: #313244; padding: 15px; border-radius: 12px; border: 2px solid #2ecc71; }
                button { color: white; border: none; padding: 12px; font-weight: bold; border-radius: 8px; cursor: pointer; width: 100%; margin-bottom: 10px; font-size: 16px; }
                #startBtn { background-color: #2ecc71; }
                textarea { width: 100%; height: 120px; background-color: #181825; color: #cdd6f4; border: 1px solid #45475a; border-radius: 6px; padding: 8px; resize: none; box-sizing: border-box; font-size: 15px; }
            </style>
        </head>
        <body>
        <div class='container'>
            <h3>🎙️ واجهة اختبار الصوت النشطة</h3>
            <button id='startBtn' onclick='toggleListening()'>🎤 ابدأ التحدث (Tab)</button>
            <textarea id='resultBox' placeholder='تحدث هنا للاختبار...'></textarea>
        </div>
        <script>
            const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
            const recognition = SpeechRecognition ? new SpeechRecognition() : null;
            if(recognition) {
                recognition.continuous = true;
                recognition.interimResults = true;
                recognition.lang = 'ar-YE';
            }
            let isListening = false;
            let ultimateText = '';

            function toggleListening() {
                if(!recognition) { alert('التعرف على الصوت غير مدعوم!'); return; }
                if (!isListening) { recognition.start(); } else { recognition.stop(); }
            }
            if(recognition) {
                recognition.onstart = function() { isListening = true; document.getElementById('startBtn').style.backgroundColor = '#e74c3c'; document.getElementById('startBtn').textContent = '🛑 إيقاف الاستماع'; };
                recognition.onend = function() { isListening = false; document.getElementById('startBtn').style.backgroundColor = '#2ecc71'; document.getElementById('startBtn').textContent = '🎤 ابدأ التحدث'; };
                recognition.onresult = function(event) {
                    let interimTranscript = '';
                    let newlyConfirmed = '';
                    for (let i = event.resultIndex; i < event.results.length; ++i) {
                        if (event.results[i].isFinal) { newlyConfirmed += event.results[i][0].transcript + ' '; }
                        else { interimTranscript += event.results[i][0].transcript; }
                    }
                    if (newlyConfirmed !== '') { ultimateText += newlyConfirmed; }
                    let liveOutput = ultimateText + interimTranscript;
                    document.getElementById('resultBox').value = liveOutput;
                    if (window.chrome && window.chrome.webview) { window.chrome.webview.postMessage(liveOutput); }
                };
            }
        </script>
        </body>
        </html>";

        localWebView.CoreWebView2.NavigateToString(inlineHtml);

        localWebView.NavigationCompleted += (s, e) => { isPageLoaded = true; };
        localWebView.WebMessageReceived += (s, args) =>
        {
            string speechText = args.TryGetWebMessageAsString();
            Form activeForm = Form.ActiveForm;
            if (activeForm == null) return;

            Control focusedControl = GetFocusedControl(activeForm);

            if (focusedControl is TextBox textBox)
            {
                textBox.Text = speechText;
                textBox.SelectionStart = textBox.Text.Length;
            }
            else if (focusedControl is RichTextBox richTextBox)
            {
                richTextBox.Text = speechText;
                richTextBox.SelectionStart = richTextBox.Text.Length;
            }
        };
    }
    catch (Exception ex)
    {
        MessageBox.Show("خطأ حرج في نواة المتصفح: " + ex.Message);
    }
}
        private static Control GetFocusedControl(ContainerControl container)
        {
            Control activeControl = container.ActiveControl;
            if (activeControl == null) return container;
            if (activeControl is ContainerControl subContainer)
            {
                return GetFocusedControl(subContainer);
            }
            return activeControl;
        }

        public static void TriggerToggle()
        {
            if (localWebView != null && isPageLoaded && localWebView.CoreWebView2 != null)
            {
                localWebView.CoreWebView2.ExecuteScriptAsync("toggleListening();");
            }
        }

        public static void TriggerClear()
        {
            if (localWebView != null && isPageLoaded && localWebView.CoreWebView2 != null)
            {
                localWebView.CoreWebView2.ExecuteScriptAsync("document.getElementById('resultBox').value = '';");
            }
        }
    }
}