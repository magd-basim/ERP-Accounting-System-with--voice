using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Data.SqlClient;

namespace project_management_sales_sys.PL
{
    public partial class FRM_ISSUE_MAIN : MaterialForm
    {

        // تعريف كائنات طبقة العمليات (Business Logic)
      //  BL.CLS_ITEMS ITEMS = new BL.CLS_ITEMS();
        BL.CLS_ISSUE ISSUE = new BL.CLS_ISSUE(); // كلاس الصرف الذي أنشأناه
        BL.CLS_WAREHOUSE STOCK = new BL.CLS_WAREHOUSE();
     //   BL.CLS_ITEMS UNIT = new BL.CLS_ITEMS();
        // افترضنا وجود هذه الكلاسات لجلب العملاء والمخازن
      //  BL.CLS_CUSTEMERcs CUSTOMERS = new BL.CLS_CUSTEMERcs();
        BL.CLS_WAREHOUSE WAREHOUSE = new BL.CLS_WAREHOUSE();

        bool isBinding = false;
        public DataTable DT_ISSUE = new DataTable(); // جدول بيانات الصرف
        public FRM_ISSUE_MAIN()
        {
            InitializeComponent();
            // استدعاء دالة بناء الأعمدة هنا
            CREATE_COLUMN();
           
        }

        private void FRM_ISSUE_MAIN_Load(object sender, EventArgs e)
        {
            // 1. تعبئة كومبوبوكس "نوع الصرف" يدوياً (1 = عميل، 2 = مخزن)
            DataTable dtType = new DataTable();
            dtType.Columns.Add("ID", typeof(int));
            dtType.Columns.Add("Name", typeof(string));
            dtType.Rows.Add(1, "صرف لعميل");
            dtType.Rows.Add(2, "تحويل لمخزن");

            IssueTypeCombobox.DataSource = dtType;
            IssueTypeCombobox.DisplayMember = "Name";
            IssueTypeCombobox.ValueMember = "ID";
            IssueTypeCombobox.SelectedIndex = -1; // جعله فارغاً في البداية

            // 2. جلب الأصناف لداخل الكومبو بوكس
           

            // 3. بناء أعمدة الداتا جريد فيو
            //CREATE_COLUMN();

            // 4. جلب الرمز الجديد لداخل حقل رقم السند
            DataTable DT = ISSUE.GetLastIssueID();
            if (DT.Rows.Count > 0)
            {
                txt_ISSUE_ID.Text = DT.Rows[0]["NEXT_ID"].ToString();
            }
        }




        private void ApplyAlternatingRowColors()
        {
            // 1. تنسيق رؤوس الأعمدة (Column Headers)
            // ===================================================
            // اللون الأزرق الفاتح لرأس العمود (نفس لون الصفوف أو أغمق قليلاً)
            dgVeiwIsuues.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(207, 212, 224); // أزرق فاتح راقي
            dgVeiwIsuues.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;                   // نص غامق للوضوح

            dgVeiwIsuues.ColumnHeadersHeight = 35; // ارتفاع مناسب
            dgVeiwIsuues.EnableHeadersVisualStyles = false; // 🔥 مهم جداً: يلغي تأثير نظام ويندوز ويطبق ألوانك

            // 🔵 لون الصفوف الفردية (الأول، الثالث، الخامس...) = أزرق ملكي فاتح جداً
            dgVeiwIsuues.RowsDefaultCellStyle.BackColor = Color.FromArgb(232, 237, 249); // أزرق ثلجي فاتح

            // ⚪ لون الصفوف الزوجية (الثاني، الرابع، السادس...) = أبيض
            dgVeiwIsuues.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            // (اختياري) لجعل النصوص واضحة
            dgVeiwIsuues.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgVeiwIsuues.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            // (اختياري) لون التحديد عند النقر على صف
            dgVeiwIsuues.RowsDefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dgVeiwIsuues.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.LightBlue;
        }










        private void IssueTypeCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IssueTypeCombobox.SelectedValue != null && IssueTypeCombobox.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                try
                {
                    isBinding = true;
                    int issueType = Convert.ToInt32(IssueTypeCombobox.SelectedValue);

                    // 🌟 السطر السحري: تصفير مصدر البيانات القديم لمنع تداخل الأعمدة
                    DestenationIsuueComboBox.DataSource = null;

                    if (issueType == 1) // صرف لعميل
                    {
                        DataTable dtCustomers = ISSUE.GET_ACTIVE_CUSTOMER();

                        // تم تعديل أسماء الأعمدة لتطابق جدول Tb_Custemers الخاص بك
                        DestenationIsuueComboBox.DisplayMember = "Name_cust";
                        DestenationIsuueComboBox.ValueMember = "ID_CUSTEMER";
                        DestenationIsuueComboBox.DataSource = dtCustomers;
                    }
                    else if (issueType == 2) // تحويل لمخزن
                    {
                        DataTable dtWarehouses = WAREHOUSE.GET_ACTIVE_WAREHOUSES_EXCLUDE(CLS_GLOBAL.LoggedWarehouseID);

                        // أسماء الأعمدة مطابقة لإجراء SP_GET_ACTIVE_WAREHOUSES
                        DestenationIsuueComboBox.DisplayMember = "WAREHOUSE_NAME";
                        DestenationIsuueComboBox.ValueMember = "WAREHOUSE_ID";
                        DestenationIsuueComboBox.DataSource = dtWarehouses;
                    }

                    DestenationIsuueComboBox.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    isBinding = false;
                }
            }
        }


        // حدث لربط الأصناف تلقائياً بالوحدات عند اختيار صنف معين
        private void ItemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
               


        // حدث قارئ الباركود
        private void txt_Barcode_Search_KeyDown(object sender, KeyEventArgs e)
        {
        
        }

        // دالة عرض الأعمدة داخل الداتا جريد فيو قبل الحفظ
        public void CREATE_COLUMN()
        {
            DT_ISSUE.Columns.Add("باركود");
            DT_ISSUE.Columns.Add("الصنف");
            DT_ISSUE.Columns.Add("الوحدة");
            DT_ISSUE.Columns.Add("الكمية");

            DT_ISSUE.Columns.Add("ID_الصنف"); // مخفي
            DT_ISSUE.Columns.Add("ID_الوحدة"); // مخفي

            DataGridViewButtonColumn btn_Delete = new DataGridViewButtonColumn();
            btn_Delete.Name = "btn_Delete";
            btn_Delete.HeaderText = "إجراء";
            btn_Delete.Text = "حـــــذف";
            btn_Delete.UseColumnTextForButtonValue = true;
            btn_Delete.DefaultCellStyle.ForeColor = Color.White;

            dgVeiwIsuues.DataSource = DT_ISSUE; // تم تغيير اسم الجريد فيو إلى dgVeiwIssues
            dgVeiwIsuues.Columns.Add(btn_Delete);

            // إخفاء أعمدة الـ ID
            dgVeiwIsuues.Columns["ID_الصنف"].Visible = false;
            dgVeiwIsuues.Columns["ID_الوحدة"].Visible = false;

            ApplyAlternatingRowColors();
        }

        // دالة تنظيف حقول المنتجات
        public void ClearProductFeilds()
        {
            txt_Barcode_Search.Clear();
            txt_Quintity.Text = "1";
            ItemComboBox.SelectedIndex = -1;
            Unit_ItemComboBox.DataSource = null;
        }


        // حدث اضافة البيانات لداخل الداتا جريد فيو
        private void btn_Add_toDataGrid_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Barcode_Search.Text) || string.IsNullOrEmpty(txt_Quintity.Text))
            {
                MessageBox.Show("يرجى إكمال بيانات الصنف", "تنبيه");
                return;
            }

            decimal qty = Convert.ToDecimal(txt_Quintity.Text);
            bool isExist = false;

            // فحص التكرار لزيادة الكمية
            DataRow[] dataRow = DT_ISSUE.Select("باركود='" + txt_Barcode_Search.Text + "'");

            if (dataRow.Length > 0)
            {
                decimal OldQty = Convert.ToDecimal(dataRow[0]["الكمية"]);
                dataRow[0]["الكمية"] = OldQty + qty;
                isExist = true;
            }

            // إضافة صنف جديد إذا لم يتكرر
            if (!isExist)
            {
                DataRow r = DT_ISSUE.NewRow();
                r["ID_الصنف"] = ItemComboBox.SelectedValue;
                r["ID_الوحدة"] = Unit_ItemComboBox.SelectedValue;
                r["باركود"] = txt_Barcode_Search.Text;
                r["الصنف"] = ItemComboBox.Text;
                r["الوحدة"] = Unit_ItemComboBox.Text;
                r["الكمية"] = txt_Quintity.Text;

                DT_ISSUE.Rows.Add(r);
            }
            ClearProductFeilds();
        }


        // حدث تغير الوحدة لجلب الباركود
        private void Unit_ItemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBinding) return;

            var itemVal = ItemComboBox.SelectedValue;
            var unitVal = Unit_ItemComboBox.SelectedValue;

            if (itemVal != null && unitVal != null)
            {
                try
                {
                    long SELECTED_CODE_ITEM = Convert.ToInt64(itemVal);
                    long SELECTED_UNIT_ITEM = Convert.ToInt64(unitVal);
                    long sourceWarehouseID = CLS_GLOBAL.LoggedWarehouseID; // جلب رقم المخزن الحالي للمستخدم اللحظي

                   

                   

                    // 2️⃣ ثانياً: الإضافة الذكية لجلب الرصيد الحالي وعرضه في CURRENT_IN_STOCK
                    DataTable dtStock = STOCK.CHECK_QUANTITY(SELECTED_CODE_ITEM, SELECTED_UNIT_ITEM, sourceWarehouseID);

                    if (dtStock != null && dtStock.Rows.Count > 0)
                    {
                        // عرض الرصيد بتنسيق رقمي عشري أنيق (مثال: 100.00)
                        CURRENT_IN_STOCK.Text = Convert.ToDecimal(dtStock.Rows[0]["CURRENT_QTY"]).ToString("N2");
                    }
                    else
                    {
                        // إذا لم يكن للصنف أي سجل رصيد سابق في هذا المخزن بالتحديد
                        CURRENT_IN_STOCK.Text = "0.00";
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                    CURRENT_IN_STOCK.Text = "0.00";
                }
            }
            else
            {
                // في حال كانت الاختيارات فارغة (تم تفريغ الكومبو بوكس) نقوم بتصفية الحقول آلياً
                txt_Barcode_Search.Clear();
                CURRENT_IN_STOCK.Text = "0.00";
            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {

            // 1. التحقق من البيانات الأساسية
            // =================================================================
            if (IssueTypeCombobox.SelectedValue == null)
            {
                MessageBox.Show("يرجى تحديد نوع الحركة المخزنية (صرف لعميل أو تحويل لمخزن).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int typeOfIssue = Convert.ToInt32(IssueTypeCombobox.SelectedValue);

            if (DestenationIsuueComboBox.SelectedValue == null)
            {
                MessageBox.Show(typeOfIssue == 1 ? "يرجى تحديد العميل المستلم." : "يرجى تحديد المخزن المستلم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DT_ISSUE.Rows.Count == 0)
            {
                MessageBox.Show("لا يمكن حفظ سند فارغ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // =================================================================
            // 2. تحديد المخازن
            // =================================================================
            // 🔥 المخزن المصدر = المخزن المرتبط بالمستخدم الحالي (يُستخدم للكسر والخصم)
            long sourceWarehouseID = CLS_GLOBAL.LoggedWarehouseID;
            if (sourceWarehouseID <= 0)
            {
                MessageBox.Show("خطأ: لم يتم العثور على مخزن افتراضي مرتبط بحسابك الحالي.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // المخزن الهدف (يُستخدم فقط في التحويلات ويُخزن في رأس السند)
            long targetWarehouseID = 0;
            if (typeOfIssue == 2) // تحويل لمخزن
            {
                targetWarehouseID = Convert.ToInt64(DestenationIsuueComboBox.SelectedValue);
            }

            // =================================================================
            // 3. استخدام SqlTransaction للتحكم الكامل بالحفظ
            // =================================================================
            string connectionString = @"server=DESKTOP-AM7AFJ1;Database=SALES_DB; Integrated Security=true;TrustServerCertificate=true";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ============================================================
                    // 3.1 حفظ رأس السند
                    // ============================================================
                    object idCustomer = (typeOfIssue == 1) ? DestenationIsuueComboBox.SelectedValue : (object)DBNull.Value;

                    // 🔥 رأس السند: في التحويل يخزن المخزن الهدف، وفي الصرف للعميل يكون NULL
                    object warehouseIDForHeader = (typeOfIssue == 2) ? (object)targetWarehouseID : (object)DBNull.Value;

                    DataTable dtHeader = ISSUE.ADD_ISSUE_WITH_TRANS(
                        Date_Of_Issue.Value,           // تاريخ السند
                        typeOfIssue,                   // نوع الحركة (1: صرف عميل، 2: تحويل)
                        idCustomer,                    // العميل (في حالة الصرف)
                        warehouseIDForHeader,          // المخزن المستلم (في التحويلات فقط)
                        DBNull.Value,                  // DOC_ID (للاتلاف، غير مستخدم هنا)
                        txt_Notes.Text,                // الملاحظات
                        CLS_GLOBAL.Current_userID,     // معرف المستخدم
                        transaction                    // الترانزاكشن
                    );

                    long ISSUE_CODE = Convert.ToInt64(dtHeader.Rows[0]["ISSUE_CODE"]);

                    // ============================================================
                    // 3.2 حفظ تفاصيل السند (مع الكسر والخصم من المخزن المصدر)
                    // ============================================================
                    bool hasWarning = false;
                    StringBuilder warningMessages = new StringBuilder();

                    foreach (DataRow row in DT_ISSUE.Rows)
                    {
                        long itemID = Convert.ToInt64(row["ID_الصنف"]);
                        long unitID = Convert.ToInt64(row["ID_الوحدة"]);
                        decimal qty = Convert.ToDecimal(row["الكمية"]);
                        string itemName = row["الصنف"].ToString();

                        int isBelowMin = 0;

                        // 🔥 نمرر المخزن المصدر (sourceWarehouseID) دائماً للكسر والخصم
                        ISSUE.ADD_ISSUE_DETAILS_WITH_TRANS(
                            ISSUE_CODE,
                            itemID,
                            unitID,
                            qty,
                            sourceWarehouseID,   // المخزن المصدر (مخزن المستخدم)
                            transaction,
                            out isBelowMin
                        );

                        if (isBelowMin == 1)
                        {
                            hasWarning = true;
                            warningMessages.AppendLine($"- {itemName}: ستصبح الكمية أقل من الحد الأدنى المسموح به.");
                        }
                    }

                    // ============================================================
                    // 3.3 إذا كان هناك تحذير، نعرضه ونطلب تأكيد المستخدم
                    // ============================================================
                    if (hasWarning)
                    {
                        DialogResult dr = MessageBox.Show(
                            $"تحذير: بعض الأصناف ستصل إلى كميات أقل من الحد الأدنى المسموح به.\n\n{warningMessages}\n\nهل تريد الاستمرار في حفظ السند؟",
                            "تأكيد تجاوز الحد الأدنى",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (dr == DialogResult.No)
                        {
                            transaction.Rollback();
                            return;
                        }
                    }

                    // ============================================================
                    // 3.4 إذا كان نوع الحركة تحويل لمخزن (2)، نضيف الكمية للمخزن الهدف
                    // ============================================================
                    if (typeOfIssue == 2)
                    {
                        foreach (DataRow row in DT_ISSUE.Rows)
                        {
                            long itemID = Convert.ToInt64(row["ID_الصنف"]);
                            long unitID = Convert.ToInt64(row["ID_الوحدة"]);
                            decimal qty = Convert.ToDecimal(row["الكمية"]);

                            // 🔥 نضيف الكمية للمخزن المستلم (الهدف)
                            ISSUE.ADD_STOCK_QUANTITY_WITH_TRANS(
                                  itemID,
                                  unitID,
                                  qty,
                                  targetWarehouseID,
                                  transaction,
                                  "ISSUE",                       // DOC_TYPE
                                  ISSUE_CODE,                    // DOC_ID
                                  CLS_GLOBAL.Current_userID,     // USER_ID
                                  null                           // NOTES
                            );
                        }
                    }

                    // ============================================================
                    // 3.5 التزام الترانزاكشن (حفظ كل شيء نهائياً)
                    // ============================================================
                    transaction.Commit();

                    MessageBox.Show("تم حفظ السند بنجاح، وتحديث أرصدة المخازن.", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ============================================================
                    // 3.6 تنظيف الشاشة لإدخال سند جديد
                    // ============================================================
                    DT_ISSUE.Rows.Clear();
                    ClearProductFeilds();
                    txt_Notes.Clear();
                    DestenationIsuueComboBox.SelectedIndex = -1;
                    IssueTypeCombobox.SelectedIndex = -1;

                    DataTable DT_New = ISSUE.GetLastIssueID();
                    if (DT_New.Rows.Count > 0)
                        txt_ISSUE_ID.Text = DT_New.Rows[0][0].ToString();
                }
                catch (Exception ex)
                {
                    // ============================================================
                    // 3.7 في حال حدوث أي خطأ، التراجع عن كل شيء
                    // ============================================================
                    transaction.Rollback();
                    MessageBox.Show("حدث خطأ أثناء معالجة وحفظ السند: " + ex.Message, "خطأ قاطع", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductFeilds();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DestenationIsuueComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // الخروج فوراً إذا كنا في مرحلة تعبئة البيانات من الكومبوبوكس الأب
            if (isBinding) return;

            if (DestenationIsuueComboBox.SelectedValue != null && DestenationIsuueComboBox.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                try
                {
                    // كود جلب بيانات العميل أو المخزن المحدد يكتب هنا...
                    // مثلاً: long selectedID = Convert.ToInt64(DestenationIsuueComboBox.SelectedValue);
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                }
            }
        }

        //حدث زر الحذف في الداتا جريد فيو
        private void dgVeiwIsuues_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. التحقق من أن الضغطة ليست على رأس الجدول (Header)
            // 2. التحقق من أن العمود الذي تم الضغط عليه هو عمود الحذف (تأكد من اسم العمود btn_Delete)
            if (e.RowIndex >= 0 && dgVeiwIsuues.Columns[e.ColumnIndex].Name == "btn_Delete")
            {

                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الصنف من القائمة؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        // 4. حذف السطر من مصدر البيانات (DataTable)
                        // هذا السطر سيقوم بتحديث الجدول تلقائياً بفضل الـ Binding
                        DT_ISSUE.Rows.RemoveAt(e.RowIndex);




                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            //FRM_ISSUE_MANAGE frm = new FRM_ISSUE_MANAGE();
            //frm.ShowDialog();
        }

  
    }



}
