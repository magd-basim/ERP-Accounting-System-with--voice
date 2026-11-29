using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace project_management_sales_sys.PL.Reports.forms
{
    public partial class FrmReportViewer : Form
    {

        private readonly string _htmlContent;
        public FrmReportViewer(string htmlContent)
        {
            InitializeComponent();

            if (string.IsNullOrEmpty(htmlContent))
            {
                throw new Exception("محتوى التقرير HTML فارغ");
            }

            _htmlContent = htmlContent;
        }

        private async void FrmReportViewer_Load(object sender, EventArgs e)
        {

            try
            {
                await btnPrintExport.EnsureCoreWebView2Async();

                btnPrintExport.NavigateToString(_htmlContent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ في عرض التقرير"
                );
            }
        }

        private void btnPrintTransaction_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
      "سيتم فتح مركز الطباعة والتصدير"
  );
        }
    }
}

