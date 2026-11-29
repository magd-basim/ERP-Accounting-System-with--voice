using MaterialSkin;
using MaterialSkin.Controls;
using project_management_sales_sys.BL;
using project_management_sales_sys.PL.Speech;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.TextFormatting;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace project_management_sales_sys.PL
{
    public partial class FRM_CATAGORIES_MANAGE : MaterialForm
    {

        private SpeechController speech;
        private static FRM_CATAGORIES_MANAGE? frm;
        private TextBox currentTextBox;
        private Control currentControl;

        
        /// //////////////
      
        public string Edit_Unit1 = "";
        public string Edit_Unit2 = "";
        public string Edit_Unit3 = "";
        public int Edit_CategoryCode = 0; // يضاف مع المتغيرات العامة الأخرى




        //هذه الدوال الى حد بابلك الفورم مين من اجل اعمل كائن واد من الفورم للبرنامج كامل 
        static void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            frm = null;
        }



        public static FRM_CATAGORIES_MANAGE getMainForm
        {
            get
            {
                if (frm == null)
                {
                    frm = new FRM_CATAGORIES_MANAGE();
                    frm.FormClosed += new FormClosedEventHandler(frm_FormClosed);
                }

                return frm;
            }
        }

      //  BL.CLS_ITEMS item = new BL.CLS_ITEMS();
        //BL.CLS_ITEMS unit = new BL.CLS_ITEMS();
        BL.CLS_CATEGORIES cat = new BL.CLS_CATEGORIES();
        //BL.CLS_ITEMS price = new BL.CLS_ITEMS();
        BL.CLS_CURRENCIEScs currenceis=new BL.CLS_CURRENCIEScs();

        public FRM_CATAGORIES_MANAGE()
        {
            InitializeComponent();
            if (frm == null)
            {
                frm = this;
            }
            foreach (Control c in this.Controls)
            {
                RegisterFocus(c);
            }
            materialTabControl1.Parent.Controls.SetChildIndex(materialTabControl1, 0);
            RD_ACTIVE1.Visible = false;
            RD_INACTIVE1.Visible = false;


          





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

        private void btn_openFRM_ADD_CAT_Click(object sender, EventArgs e)
        {
            //FRM_CATEGOREIS frm = new FRM_CATEGOREIS();

            //frm.ShowDialog();
        }



        private void FRM_CATAGORIES_MANAGE_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            speech = new SpeechController();
            speech.Initialize(this);

            try
            {
                //// 1. عرض التصنيفات داخل الكومبو بوكس الخاص بالأصناف (كودك القديم)
                RefreshCategoriesComboBox();

                // 2. تعبئة الكومبو بوكس الثلاثة بالوحدات من الكلاس الجديد (CLS_UNITS)
             //   BL.CLS_UNITS dbUnits = new BL.CLS_UNITS();

                // المجموعة الأولى (كبرى = 1)
             //   txt_FirstGroup.DataSource = dbUnits.GetUnitsByGroup(1);
                txt_FirstGroup.DisplayMember = "UNIT_NAME";
                txt_FirstGroup.ValueMember = "UNIT_NAME";
                txt_FirstGroup.SelectedIndex = -1; // لتبدأ الخانة فارغة بدون اختيار تلقائي

                // المجموعة الثانية (متوسطة = 2)
              //  txt_SecondGroup.DataSource = dbUnits.GetUnitsByGroup(2);
                txt_SecondGroup.DisplayMember = "UNIT_NAME";
                txt_SecondGroup.ValueMember = "UNIT_NAME";
                txt_SecondGroup.SelectedIndex = -1;

                // المجموعة الثالثة (صغرى = 3)
                //txt_Third_Group.DataSource = dbUnits.GetUnitsByGroup(3);
                txt_Third_Group.DisplayMember = "UNIT_NAME";
                txt_Third_Group.ValueMember = "UNIT_NAME";
                txt_Third_Group.SelectedIndex = -1;


                cmb_CurrencyType.DataSource=currenceis.GET_ALL_CURRENCIES();
                cmb_CurrencyType.DisplayMember = "CurrencyName";
                cmb_CurrencyType.ValueMember = "CurrencyID";

                // فحص حالة زر الحفظ: إذا كان النص "تعديل" تظهر الحقول، وإذا كان "حفظ" تختفي تلقائياً
                if (btn_save.Text == "تعديل")
                {
                    txt_CODE_ITEM.Visible = true;
                    CODE_ITEM_LABEL.Visible = true;
                    btnClear.Visible = false;

                    txt_PurchasePrice1.Visible = true;
                    lbl_PurchasePrice1.Visible = true; // غير الاسم حسب الـ Label الموجود لديك

                    txt_PurchasePrice2.Visible = true;
                    lbl_PurchasePrice2.Visible = true;

                    txt_PurchasePrice3.Visible = true;
                    lbl_PurchasePrice3.Visible = true;
                }
                else
                {
                    txt_CODE_ITEM.Visible = false;
                    CODE_ITEM_LABEL.Visible = false;
                    btnClear.Visible = true;
                    // ✅ إخفاء حقول سعر الشراء نهائياً في وضع الإضافة
                    txt_PurchasePrice1.Visible = false;
                    lbl_PurchasePrice1.Visible = false;

                    txt_PurchasePrice2.Visible = false;
                    lbl_PurchasePrice2.Visible = false;

                    txt_PurchasePrice3.Visible = false;
                    lbl_PurchasePrice3.Visible = false;
                }



                //////////////////////////////////////
                ///



            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل القوائم والوحدات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadNextIDItem();
        }





        //دالة لجلب التصنيفات لداخل الكومبو بوكس حق التصنيفات
        public void RefreshCategoriesComboBox()
        {
            try
            {
                // جلب البيانات المحدثة للتصنيفات من قاعدة البيانات
                DataTable dt = cat.GET_ALL_CATEGORIES();

                // ربط البيانات بالكومبو بوكس الخاص بالتصنيفات
                CatgoriesCombobox.DataSource = dt;
                CatgoriesCombobox.DisplayMember = "NAME_CAT";
                CatgoriesCombobox.ValueMember = "CODE_CAT";

                // تصفير الاختيار التلقائي لتظهر الخانة فارغة عند فتح الشاشة
                CatgoriesCombobox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحديث قائمة التصنيفات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







        //دالة لتحميل الرقم التالي للITM
        private void LoadNextIDItem()
        {
            //DataTable dt = item.GetLastIDItems();
            //if (dt.Rows.Count > 0)
            //{
            //    txt_ID_ITEM.Text = dt.Rows[0][0].ToString();
            //}
        }


        //دالة لاظهار محتويات الكزمبو بوكس في شاشة التعديل عند اختيار صنف من شاشة FRM_ITEMS
       
     
        ///دالة لتنظيف الحقول
        public void Clear_fields()
        {
            // 1️⃣ تنظيف حقول المنتج الأساسية
            txt_NAME_ITEM.Text = "";
            txt_SOURCE.Text = "";
            txt_MANUFACTURER.Text = "";
            txt_LOCATION.Text = "";
            txt_QUALITY.Text = "";
            txt_DATE_PRODUCTION.Text = "";
            txt_DATE_EXPIRE.Text = "";
            LoadNextIDItem();
            txt_NAME_ITEM.Focus();

            // 2️⃣ تنظيف حقول المجموعة/الوحدة الأولى
            txt_FirstGroup.SelectedIndex = -1; // 🌟 تم التعديل إلى كومبو بوكس وإلغاء التحديد
            txt_BarcodeGroup1.Text = "";
            MinLimit_Frist_Unit.Text = "";
            MaxLimit_Frist_Unit.Text = "";
            OrderLimit_Frist_Unit.Text = "";

            // 3️⃣ تنظيف حقول المجموعة/الوحدة الثانية
            txt_SecondGroup.SelectedIndex = -1; // 🌟 تم التعديل إلى كومبو بوكس وإلغاء التحديد
            txt_BarcodeGroup2.Text = "";
            txt_Conversion_Factor2.Text = "";
            MinLimit_Second_Unit.Text = "";
            MaxLimit_Second_Unit.Text = "";
            OrderLimit_Second_Unit.Text = "";

            // 4️⃣ تنظيف حقول المجموعة/الوحدة الثالثة
            txt_Third_Group.SelectedIndex = -1; // 🌟 تم التعديل إلى كومبو بوكس وإلغاء التحديد
            txt_BarcodeGroup3.Text = "";
            txt_Conversion_Factor3.Text = "";
            MinLimit_Third_Unit.Text = "";
            MaxLimit_Third_Unit.Text = "";
            OrderLimit_Third_Unit.Text = "";


            // 5️⃣ تنظيف حقول أسعار المجموعة الأولى 
            WholeSalePrice_FristGroup.Text = "";
            SemiWholesalePrice_FristGrou.Text = "";
            DistributionPrice_FristGrou.Text = "";
            ConsumerPrice_FristGrou.Text = "";
            ExportPrice_FristGrou.Text = "";

            // 6️⃣ تنظيف حقول أسعار المجموعة الثانية 
            WholeSalePrice_SecondGroup.Text = "";
            SemiWholesalePrice_SecondGrou.Text = "";
            DistributionPrice_SecondGrou.Text = "";
            ConsumerPrice_SecondGrou.Text = "";
            ExportPrice_SecondGrou.Text = "";

            // 7️⃣ تنظيف حقول أسعار المجموعة الثالثة 
            WholeSalePrice_ThirdGroup.Text = "";
            SemiWholesalePrice_ThirdGrou.Text = "";
            DistributionPrice_ThirdGrou.Text = "";
            ConsumerPrice_ThirdGrou.Text = "";
            ExportPrice_ThirdGrou.Text = "";

        }

        private void materialTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            materialTabControl1.SelectedTab.Hide();
            materialTabControl1.SelectedTab.Show();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear_fields();
        }
    }
}
