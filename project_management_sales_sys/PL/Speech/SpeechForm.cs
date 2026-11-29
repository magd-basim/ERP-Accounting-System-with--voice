using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Shapes;
using System.Threading.Tasks;
namespace project_management_sales_sys.PL.Speech
{
    public partial class SpeechForm : Form
    {

        public SpeechForm()
        {
            InitializeComponent();
        }

        public event Action<string> SpeechReceived;
        private bool isReady = false;

        private async void SpeechForm_Load(object sender, EventArgs e)
        {
            string userDataFolder = System.IO.Path.Combine(
     Application.StartupPath,
     "WebView2Data");

            var environment = await CoreWebView2Environment.CreateAsync(
                userDataFolder: userDataFolder);

            await wvSpeech.EnsureCoreWebView2Async(environment);

            wvSpeech.CoreWebView2.PermissionRequested += CoreWebView2_PermissionRequested;


            isReady = true;

            // إضافة مجلد PL للمسار لكي يطابق الهيكلية الناتجة في مجلد bin
            string path = System.IO.Path.Combine(
                Application.StartupPath,
                "PL",
                "Speech",
                "speech.html");

            // تحويل المسار إلى صيغة URI صريحة يفهمها المتصفح (file:///)
            wvSpeech.Source = new Uri(new Uri(path).AbsoluteUri);


            wvSpeech.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
        }
        private void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();

            SpeechReceived?.Invoke(message);
        }

        private void CoreWebView2_PermissionRequested(
    object sender,
    CoreWebView2PermissionRequestedEventArgs e)
        {
            if (e.PermissionKind == CoreWebView2PermissionKind.Microphone)
            {
                e.State = CoreWebView2PermissionState.Allow;
            }
        }

        public async Task Start()
        {
            if (!isReady) return;

            await wvSpeech.CoreWebView2.ExecuteScriptAsync("startRecognition();");
        }
        public async Task Stop()
        {
            if (!isReady) return;

            await wvSpeech.CoreWebView2.ExecuteScriptAsync("stopRecognition();");
        }

        private void wvSpeech_KeyDown(object sender, KeyEventArgs e)
        {
           
            // التحقق مما إذا كان المفتاح المضغوط هو Escape
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); // إغلاق الواجهة الحالية
            }
        
    }
    }

}