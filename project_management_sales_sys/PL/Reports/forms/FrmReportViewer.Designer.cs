namespace project_management_sales_sys.PL.Reports.forms
{
    partial class FrmReportViewer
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
            btnPrintExport = new Microsoft.Web.WebView2.WinForms.WebView2();
            btnPrintTransaction = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)btnPrintExport).BeginInit();
            SuspendLayout();
            // 
            // btnPrintExport
            // 
            btnPrintExport.AllowExternalDrop = true;
            btnPrintExport.CreationProperties = null;
            btnPrintExport.DefaultBackgroundColor = Color.White;
            btnPrintExport.Dock = DockStyle.Fill;
            btnPrintExport.Location = new Point(0, 0);
            btnPrintExport.Name = "btnPrintExport";
            btnPrintExport.Size = new Size(800, 450);
            btnPrintExport.TabIndex = 1;
            btnPrintExport.ZoomFactor = 1D;
            // 
            // btnPrintTransaction
            // 
            btnPrintTransaction.Dock = DockStyle.Bottom;
            btnPrintTransaction.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintTransaction.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnPrintTransaction.IconColor = Color.Black;
            btnPrintTransaction.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPrintTransaction.IconSize = 32;
            btnPrintTransaction.ImageAlign = ContentAlignment.MiddleRight;
            btnPrintTransaction.Location = new Point(0, 419);
            btnPrintTransaction.Margin = new Padding(2);
            btnPrintTransaction.Name = "btnPrintTransaction";
            btnPrintTransaction.Size = new Size(800, 31);
            btnPrintTransaction.TabIndex = 20;
            btnPrintTransaction.Text = "خيارات الطباعة";
            btnPrintTransaction.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrintTransaction.UseVisualStyleBackColor = true;
            btnPrintTransaction.Click += btnPrintTransaction_Click;
            // 
            // FrmReportViewer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPrintTransaction);
            Controls.Add(btnPrintExport);
            Name = "FrmReportViewer";
            Text = "FrmReportViewer";
            Load += FrmReportViewer_Load;
            ((System.ComponentModel.ISupportInitialize)btnPrintExport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 btnPrintExport;
        private FontAwesome.Sharp.IconButton btnPrintTransaction;
    }
}