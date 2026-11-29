using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using project_management_sales_sys.PL.Reports;  
using project_management_sales_sys.PL.Reports.Engine;
using project_management_sales_sys.PL.Reports.Models;
using project_management_sales_sys.PL.Reports.forms;
using System.Runtime.InteropServices;

namespace project_management_sales_sys.PL;

public partial class reports1 : Form
{
    public reports1()
    {
        InitializeComponent();
    }
    private void btnMenu_Click(object sender, EventArgs e)
    {
        if (MenuVertical.Width == 250)
        {
            MenuVertical.Width = 70;
        }
        else
            MenuVertical.Width = 250;
    }

    private void iconcerrar_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void iconmaximizar_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Maximized;
        iconrestaurar.Visible = true;
        iconmaximizar.Visible = false;
    }

    private void iconrestaurar_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Normal;
        iconrestaurar.Visible = false;
        iconmaximizar.Visible = true;
    }

    private void iconminimizar_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Minimized;
    }

    [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
    private extern static void ReleaseCapture();
    [DllImport("user32.DLL", EntryPoint = "SendMessage")]
    private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

    private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
    {
        ReleaseCapture();
        SendMessage(this.Handle, 0x112, 0xf012, 0);
    }

    private void AbrirFormEnPanel(object Formhijo)
    {
        if (this.panelContenedor.Controls.Count > 0)
            this.panelContenedor.Controls.RemoveAt(0);
        Form fh = Formhijo as Form;
        fh.TopLevel = false;
        fh.Dock = DockStyle.Fill;
        this.panelContenedor.Controls.Add(fh);
        this.panelContenedor.Tag = fh;
        fh.Show();
    }

    private void btnprod_Click(object sender, EventArgs e)
    {
        ReportManager manager =
    new ReportManager();

        string html =
            manager.GeneratePurchaseReportHtml(
                dtFrom.Value,
                dtTo.Value);

        FrmReportViewer frm =
            new FrmReportViewer(html);

        frm.ShowDialog();
    }

    private void btnlogoInicio_Click(object sender, EventArgs e)
    {

    }

    private void Form1_Load(object sender, EventArgs e)
    {




        dtFrom.Value = new DateTime(
            DateTime.Now.Year,
            1,
            1
        );


        dtTo.Value = DateTime.Now;

    }

    private void panel7_Paint(object sender, PaintEventArgs e)
    {

    }

    private void timer1_Tick_1(object sender, EventArgs e)
    {
        lblhora.Text = DateTime.Now.ToString("hh:mm:ss ");
        lblFecha.Text = DateTime.Now.ToLongDateString();
    }

    private void panelContenedor_Paint(object sender, PaintEventArgs e)
    {

    }

    private void button2_Click(object sender, EventArgs e)
    {
        ReportManager manager =
          new ReportManager();



        string html =
            manager.GenerateSalesReportHtml(
                dtFrom.Value,
                dtTo.Value
            );



        FrmReportViewer frm =
            new FrmReportViewer(html);

        frm.ShowDialog();

    }

    private void button4_Click(object sender, EventArgs e)
    {
        ReportManager manager = new ReportManager();

        string html = manager.GenerateStockReportHtml(dtFrom.Value, dtTo.Value);

        new FrmReportViewer(html).ShowDialog();
    }

    private void button1_Click(object sender, EventArgs e)
    {

        ReportManager manager =
        new ReportManager();



        string html =
            manager.GenerateStockTransactionReportHtml(
                dtFrom.Value,
                dtTo.Value
            );




        FrmReportViewer frm =
            new FrmReportViewer(html);



        frm.ShowDialog();



    }

    private void button3_Click(object sender, EventArgs e)
    {
        ReportManager manager =
       new ReportManager();



        string html =
            manager.GenerateJournalReportHtml(
                dtFrom.Value,
                dtTo.Value);



        FrmReportViewer frm =
            new FrmReportViewer(html);



        frm.ShowDialog();
    }

    private void button5_Click(object sender, EventArgs e)
    {

        ReportManager manager =
            new ReportManager();



        string html =
            manager.GenerateSalesCustomerProfitReportHtml
            (
                dtFrom.Value,
                dtTo.Value
            );



        FrmReportViewer frm =
            new FrmReportViewer(html);



        frm.ShowDialog();
    }

    private void button6_Click(object sender, EventArgs e)
    {
        ReportManager manager =
       new ReportManager();



        string html =
            manager.GenerateStockValuationReportHtml();



        FrmReportViewer frm =
            new FrmReportViewer(html);



        frm.ShowDialog();

    }
}
