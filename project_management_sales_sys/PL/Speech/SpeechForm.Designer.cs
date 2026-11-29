namespace project_management_sales_sys.PL.Speech
{
    partial class SpeechForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            wvSpeech = new Microsoft.Web.WebView2.WinForms.WebView2();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            ((System.ComponentModel.ISupportInitialize)wvSpeech).BeginInit();
            SuspendLayout();
            // 
            // wvSpeech
            // 
            wvSpeech.AllowExternalDrop = true;
            wvSpeech.CreationProperties = null;
            wvSpeech.DefaultBackgroundColor = Color.White;
            wvSpeech.Dock = DockStyle.Fill;
            wvSpeech.Location = new Point(0, 0);
            wvSpeech.Name = "wvSpeech";
            wvSpeech.Size = new Size(800, 450);
            wvSpeech.TabIndex = 0;
            wvSpeech.ZoomFactor = 1D;
            wvSpeech.KeyDown += wvSpeech_KeyDown;
            // 
            // SpeechForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(wvSpeech);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SpeechForm";
            Text = "SpeechForm";
            Load += SpeechForm_Load;
            ((System.ComponentModel.ISupportInitialize)wvSpeech).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 wvSpeech;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
    }
}