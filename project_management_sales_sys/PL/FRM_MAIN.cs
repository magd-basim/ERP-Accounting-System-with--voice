using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using MaterialSkin;
using MaterialSkin.Controls;
using project_management_sales_sys.BL;

namespace project_management_sales_sys.PL
{
    public partial class FRM_MAIN : MaterialForm
    {
        public FRM_MAIN()
        {
            InitializeComponent();
            menuStrip1.Height = 60;
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.Padding = new Padding(15, 10, 15, 10);
            }

        }

        private void FRM_MAIN_Load(object sender, EventArgs e)
        {     //الترحيب في المستخدم في الشريط السفلي 
            IblUserName.Text = " المستخدم الحالي :" + CLS_GLOBAL.CurrentUsername + "  |   الصلاحية: " + CLS_GLOBAL.CurrentRole;

            //طبيق الصلاحيات
            if (CLS_GLOBAL.CurrentUsername == "كاشير")//اذا كان المستخدم كاشير نغلق علية الشاشات التي لا يستطيع التعامل معها 
            { //اخفاء اعدادات النظام على الكاشير 
                this.اعداداتالنضامToolStripMenuItem.Visible = false;
                this.اضافهمستخدمToolStripMenuItem.Visible = false;
            }
            else if (CLS_GLOBAL.CurrentUsername == "مدير")//اذا كان مدير (هنا لا نغلق اي شى لانة المدير
            {
                ///
            }

            // في FRM_MAIN
            Label lblWelcome = new Label
            {
                Text = "اهلا بك يا " + CLS_GLOBAL.CurrentUsername,
                AutoSize = false,
                Size = new Size(400, 50),
                Location = new Point(this.Width / 2 - 200, 10),
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.RoyalBlue,
                BackColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(lblWelcome);
            lblWelcome.BringToFront();

            // إخفاء بعد 3 ثوانٍ
            System.Threading.Tasks.Task.Delay(2000).ContinueWith(_ =>
            {
                this.Invoke(new Action(() => lblWelcome.Visible = false));
            });
        }

        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void iconButton6_Click(object sender, EventArgs e)
        {

        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void toolStripContainer3_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void toolStripContainer2_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void اضافهصنفToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ادارهالموردينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_SUPPLIERS frm_supliers = new();
            frm_supliers.ShowDialog();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ادارهالمخزنToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_CATAGORIES_MANAGE frm = new FRM_CATAGORIES_MANAGE();
            frm.ShowDialog();
        }

        private void شاشهادارهالفوتيرToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //FRM_PURCHASES_LIST frm_ord = new();
            //frm_ord.ShowDialog();
        }

        private void طلبشراءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_PURCHASES_INVOCE frm_pur = new();
            //frm_pur.ShowDialog();
        }





        private void اعداداتالنضامToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void اضافهمستخدمToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            //FRM_USERS fRM = new FRM_USERS();

            //fRM.Show();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {//عرض تاريخ اليوم 
            IblDate.Text = "  | التاريخ والوقت:  " + DateTime.Now.ToString("yyyy/MM/dd | hh:mm:ss  tt");

        }

        private void إدارةالعملاتوأسعارالصرفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_CURRENCIES fRM = new FRM_CURRENCIES();
            fRM.Show();
        }

        private void شاشهاعداداتالنضامكاملToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FOM_SYSTEM_SETTINGS frm = new FOM_SYSTEM_SETTINGS();
            frm.ShowDialog();
        }

        private void شاشةادارةالسنداتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void اضافةسندجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SUPPLY_MAIN frm = new FRM_SUPPLY_MAIN();
            //frm.ShowDialog();
        }

        private void شاشهالغاءصنفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_DESTROY_ITEM frm = new FRM_DESTROY_ITEM();
            //frm.ShowDialog();
        }

        private void شاشةاتلافصنفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_DESTROY_ITEM frm = new FRM_DESTROY_ITEM();
            //frm.ShowDialog();
        }

        private void ادارهالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FOM_SYSTEM_SETTINGS FRM = new FOM_SYSTEM_SETTINGS();
            FRM.ShowDialog();
        }

        private void شاشهادارهالعملاءToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void اضافهعميلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ADD_CUSTEMER frm = new FRM_ADD_CUSTEMER();
            //frm.ShowDialog();
        }

        private void اضافةسندصرفجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_ISSUE_MAIN frm = new FRM_ISSUE_MAIN();
            frm.ShowDialog();
        }

        private void شاشةادارةسنداتالتوريدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SUPPLY_MANAGE frm = new FRM_SUPPLY_MANAGE();
            //frm.ShowDialog();
        }

        private void شاشةادارةسنداتالصرفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ISSUE_MANAGE frm = new FRM_ISSUE_MANAGE();
            //frm.ShowDialog();
        }

        private void إضافةوحداتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ADD_UNITS frm = new FRM_ADD_UNITS();
            //frm.ShowDialog();
        }

        private void إدارةالوحداتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_UNIT_MANAGE frm = new FRM_UNIT_MANAGE();
            //frm.ShowDialog();
        }

        private void شاشةإدارةالمخازنToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_WAREHOUSES frm = new FRM_WAREHOUSES();
            //frm.ShowDialog();
        }

        private void شاشةإدارةالاصنافToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_CATAGORIES_MANAGE frm = new FRM_CATAGORIES_MANAGE();
            frm.ShowDialog();
        }

        private void إضافةصنفجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ADD_CATEGORIES frm = new FRM_ADD_CATEGORIES();
            //frm.ShowDialog();
        }

        private void إضافةتصنيفجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ITEMS frm = new FRM_ITEMS();
            //frm.ShowDialog();
        }

        private void شاشةإدارةالتصنيفاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_CATEGOREIS frm = new FRM_CATEGOREIS();
            //frm.ShowDialog();
        }

        private void إتلافصنفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // إنشاء كائن من شاشة الإتلاف
            //FRM_DESTROY_ITEM frm = new FRM_DESTROY_ITEM(); // استبدل الاسم باسم الكلاس الخاص بشاشت
            //frm.ShowDialog();

        }

        private void بحثعنصنفتالفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SELECT_STOCK_FOR_DESTROY frm = new FRM_SELECT_STOCK_FOR_DESTROY();
            //frm.ShowDialog();
        }

        private void بحثفيأصنافالمخزونالمنتهيةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SEARCH_DESTROY_ITEMS frm = new FRM_SEARCH_DESTROY_ITEMS();
            //frm.ShowDialog();
        }

        private void إدارةالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_PURCHASES_LIST frm = new FRM_PURCHASES_LIST();
            //frm.ShowDialog();
        }


        private void materialToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void القيوداليوميةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_JOURNAL_VOUCHER frm = new FRM_JOURNAL_VOUCHER();
            //frm.ShowDialog();
        }

        private void دفترالأستاذالعامToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ACOUNT_STATMENT frm = new FRM_ACOUNT_STATMENT();
            //frm.ShowDialog();
        }

        private void ميزانالمراجعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_TRIAL_BALANCE frm = new FRM_TRIAL_BALANCE();
            //frm.ShowDialog();
        }

        private void قائمةالأرباحToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_INCOME_STATEMMENT frm = new FRM_INCOME_STATEMMENT();
            //frm.ShowDialog();
        }

        private void الميزانيةالعموميةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_BALANCE_SHEET frm = new FRM_BALANCE_SHEET();
            //frm.ShowDialog();
        }



        private void الفتراتالمحاسبيةToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //FRM_FISCAL_PERIODS frm = new FRM_FISCAL_PERIODS();
            //frm.ShowDialog();
        }

        private void الفتراتالمحاسبيةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SYSTEM_CONFIG frm = new FRM_SYSTEM_CONFIG();
            //frm.ShowDialog();
        }

        private void شجرةالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_ACCOUNT_TREE frm = new FRM_ACCOUNT_TREE();
            frm.ShowDialog();
        }

        private void كشفحركةصنفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ITEM_TRANSACTION frm = new FRM_ITEM_TRANSACTION();
            //frm.ShowDialog();
        }

        private void شاشةطلبصرفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_ISSUE_REQUEST frm = new FRM_ISSUE_REQUEST();
            frm.ShowDialog();
        }

        private void إدارةطلباتالصرفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_ISSUE_REQUEST_MANAGE frm = new FRM_ISSUE_REQUEST_MANAGE();
            //frm.ShowDialog();
        }

        private void طباعةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void كمياتالمخزنToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_STOCK_BALANCE frm = new FRM_STOCK_BALANCE();
            //frm.ShowDialog();
        }

        private void طلبشراءToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FRM_PURCHASE_REQUEST frm = new FRM_PURCHASE_REQUEST();
            frm.ShowDialog();
        }

        private void إدارةطلباتالشراءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_MANAGE_PURCHASE_REQUESTS frm = new FRM_MANAGE_PURCHASE_REQUESTS();
            //frm.ShowDialog();
        }

        private void شاشةالمبيعاتالدائمةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_INVOIC_SALISEcs frm = new FRM_INVOIC_SALISEcs();
            //frm.ShowDialog();
        }

        private void المبيعاتالسريعةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_POS frm = new FRM_POS();
            //frm.ShowDialog();
        }

        private void ادارةالمرتجعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_PURCHASE_RETURN frm = new FRM_PURCHASE_RETURN();
            //frm.ShowDialog();
        }

        private void شاشهادارهالعملاءToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //FRM_SHOW_CUSTEMERcs frm = new FRM_SHOW_CUSTEMERcs();
            //frm.ShowDialog();
        }

        private void سندقبضToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_PAYMENT_VOUCHER frm = new FRM_PAYMENT_VOUCHER();
            //frm.ShowDialog();
        }

        private void إدارةسنToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ادارةالاصولToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frm_Assets ass = new();
            //ass.Show();
        }

        private void سجلالتدقيقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_AUDIT_LOG fRM = new FRM_AUDIT_LOG();
            fRM.ShowDialog();
        }

        private void وحدةإدارةالاتصالToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FRM_CONFIG fRM = new FRM_CONFIG();
            fRM.ShowDialog();
        }

        private void معالجةوتأسيسشجرةالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_SYSTEM_INITIALIZATION frm = new FRM_SYSTEM_INITIALIZATION();
            //frm.ShowDialog();
        }

        private void حركةالصندوقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_CASH_FLOW frm = new FRM_CASH_FLOW();
            //frm.ShowDialog();
        }

        private void مراكزالتكلفةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FRM_COST_CENTERS frm = new FRM_COST_CENTERS();
            //frm.ShowDialog();
        }

        private void فتحشاشهالتقاريرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            reports1 frm = new reports1();
            frm.ShowDialog();
        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void ادارهالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
 

  

