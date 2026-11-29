using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.PL.Speech
{
    public class SpeechController
    {
        private SpeechForm form;
        private Control currentControl;
        private bool isRunning = false;
        private bool processingF4 = false;
   


        public SpeechController()
        {
            form = new SpeechForm();

            form.SpeechReceived += OnSpeechReceived;
        }

        public void Initialize(Form mainForm)
        {
            mainForm.KeyPreview = true;
            mainForm.KeyDown += MainForm_KeyDown;

            foreach (Control c in mainForm.Controls)
            {
                RegisterFocus(c);
            }
        }

        private void RegisterFocus(Control control)
        {
            control.Enter += (s, e) =>
            {
                currentControl = control;
            };

            if (control.HasChildren)
            {
                foreach (Control child in control.Controls)
                {
                    RegisterFocus(child);
                }
            }
        }

        private async void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F4) return;

            if (processingF4) return;

            processingF4 = true;

            try
            {
                if (form == null || form.IsDisposed)
                {
                    form = new SpeechForm();
                    form.SpeechReceived += OnSpeechReceived;
                }

                if (!form.Visible)
                {
                    form.Show();
                    form.Activate();
                    form.BringToFront();

                    await Task.Delay(500);

                    await form.Start();
                    isRunning = true;
                }
                else
                {
                    await form.Stop();
                    form.Hide();
                    isRunning = false;
                }
            }
            finally
            {
                processingF4 = false;
            }
        }
        private void OnSpeechReceived(string text)
        {
            if (text == "__STARTED__" || text == "__STOPPED__")
                return;

            if (currentControl is TextBox txt)
            {
                txt.SelectedText = text;
            }
        }
    }
}