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

namespace project_management_sales_sys.PL
{
    public partial class FRM_ISSUE_REQUEST : MaterialForm
    {

        bool isBinding;
        // تعريف كائنات طبقة العمليات (Business Logic)
       // BL.CLS_ITEMS ITEMS = new BL.CLS_ITEMS();
        BL.CLS_ISSUE ISSUE = new BL.CLS_ISSUE(); // كلاس الصرف الذي أنشأناه
        BL.CLS_WAREHOUSE STOCK = new BL.CLS_WAREHOUSE();
       // BL.CLS_ITEMS UNIT = new BL.CLS_ITEMS();
        // افترضنا وجود هذه الكلاسات لجلب العملاء والمخازن
       // BL.CLS_CUSTEMERcs CUSTOMERS = new BL.CLS_CUSTEMERcs();
        BL.CLS_WAREHOUSE WAREHOUSE = new BL.CLS_WAREHOUSE();


        public DataTable DT_ISSUE = new DataTable();
        public FRM_ISSUE_REQUEST()
        {
            InitializeComponent();
            CREATE_COLUMN();
        }

        private void FRM_ISSUE_REQUEST_Load(object sender, EventArgs e)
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

        
            // 4. جلب الرمز الجديد لداخل حقل رقم السند
            DataTable DT = ISSUE.GetLastIssueRequestID();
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
            dgVeiwIsuues.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 220); // أزرق فاتح راقي
            dgVeiwIsuues.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;                   // نص غامق للوضوح

            dgVeiwIsuues.ColumnHeadersHeight = 35; // ارتفاع مناسب
            dgVeiwIsuues.EnableHeadersVisualStyles = false; // 🔥 مهم جداً: يلغي تأثير نظام ويندوز ويطبق ألوانك

            // 🔵 لون الصفوف الفردية (الأول، الثالث، الخامس...) = أزرق ملكي فاتح جداً
            dgVeiwIsuues.RowsDefaultCellStyle.BackColor = Color.Ivory; // أزرق ثلجي فاتح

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

        private void ItemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
                       
               
        }




        private void txt_Barcode_Search_KeyDown(object sender, KeyEventArgs e)
        {
             
        }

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

        private void btn_Add_toDataGrid_Click(object sender, EventArgs e)
        {






            if (string.IsNullOrEmpty(txt_Barcode_Search.Text) || string.IsNullOrEmpty(txt_Quintity.Text))
            {
                MessageBox.Show("يرجى إكمال بيانات الصنف", "تنبيه");
                return;
            }

            decimal qty = Convert.ToDecimal(txt_Quintity.Text);
            bool isExist = false;


            // 🔥 Stock check - using the same 'qty' variable
            // ============================================================
            if (ItemComboBox.SelectedValue != null && Unit_ItemComboBox.SelectedValue != null)
            {
                try
                {
                    long SELECTED_CODE_ITEM = Convert.ToInt64(ItemComboBox.SelectedValue);
                    long SELECTED_UNIT_ITEM = Convert.ToInt64(Unit_ItemComboBox.SelectedValue);
                    long sourceWarehouseID = CLS_GLOBAL.LoggedWarehouseID;

                    // Get current stock quantity
                    DataTable dtStock = STOCK.CHECK_QUANTITY(SELECTED_CODE_ITEM, SELECTED_UNIT_ITEM, sourceWarehouseID);
                    decimal currentQty = 0;
                    if (dtStock.Rows.Count > 0 && dtStock.Rows[0][0] != DBNull.Value)
                        currentQty = Convert.ToDecimal(dtStock.Rows[0][0]);

                    // ⚠️ Warning if quantity exceeds available stock
                    if (qty > currentQty)
                    {
                        DialogResult result = MessageBox.Show(
                            $"الكمية المطلوبة ({qty}) تتجاوز الرصيد المتوفر ({currentQty}).\n\nهل تريد المتابعة؟",
                            "تحذير - رصيد غير كافٍ",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );
                        if (result == DialogResult.No)
                            return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء التحقق من الرصيد: " + ex.Message);
                    return;
                }
            }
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

        private void DestenationIsuueComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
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

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                // ============================================================
                // 1. التحقق من اختيار نوع الصرف
                // ============================================================
                if (IssueTypeCombobox.SelectedValue == null || IssueTypeCombobox.SelectedValue.ToString() == "System.Data.DataRowView")
                {
                    MessageBox.Show("يرجى اختيار نوع الصرف (عميل أو مخزن).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    IssueTypeCombobox.Focus();
                    return;
                }

                int issueType = Convert.ToInt32(IssueTypeCombobox.SelectedValue);

                // ============================================================
                // 2. التحقق من اختيار الجهة المستلمة
                // ============================================================
                if (DestenationIsuueComboBox.SelectedValue == null || DestenationIsuueComboBox.SelectedValue.ToString() == "System.Data.DataRowView")
                {
                    MessageBox.Show("يرجى اختيار الجهة المستلمة (عميل أو مخزن).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DestenationIsuueComboBox.Focus();
                    return;
                }

                // ============================================================
                // 3. التحقق من وجود أصناف في الطلب
                // ============================================================
                if (DT_ISSUE.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد أصناف في الطلب. يرجى إضافة صنف واحد على الأقل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ============================================================
                // 4. تحديد قيم الرأس بناءً على نوع الصرف
                // ============================================================
                long? destWarehouseId = null;
                long? customerId = null;
                string destinationName = "";

                if (issueType == 1) // صرف لعميل
                {
                    customerId = Convert.ToInt64(DestenationIsuueComboBox.SelectedValue);
                    DataRowView drv = (DataRowView)DestenationIsuueComboBox.SelectedItem;
                    destinationName = drv["Name_cust"].ToString();
                }
                else if (issueType == 2) // تحويل لمخزن
                {
                    destWarehouseId = Convert.ToInt64(DestenationIsuueComboBox.SelectedValue);
                    DataRowView drv = (DataRowView)DestenationIsuueComboBox.SelectedItem;
                    destinationName = drv["WAREHOUSE_NAME"].ToString();
                }
                else
                {
                    MessageBox.Show("نوع الصرف غير معروف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ============================================================
                // 5. التحقق من الكميات + جلب الحدود من GET_ITEM_UNITS
                // ============================================================
                StringBuilder warningMessages = new StringBuilder();
                bool hasWarning = false;

                foreach (DataRow row in DT_ISSUE.Rows)
                {
                    decimal quantity = Convert.ToDecimal(row["الكمية"]);
                    long codeItem = Convert.ToInt64(row["ID_الصنف"]);

                    // التحقق الأساسي: الكمية > 0
                    if (quantity <= 0)
                    {
                        MessageBox.Show($"الكمية للصنف '{row["الصنف"]}' غير صحيحة (يجب أن تكون أكبر من صفر).",
                                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // جلب بيانات الوحدة (بما فيها الحدود) باستخدام GET_ITEM_UNITS
                  
                    // البحث عن الوحدة المطابقة لـ UNIT_ID المختار في الطلب
                    long unitId = Convert.ToInt64(row["ID_الوحدة"]);
                    

                         
                    
                }

                // ============================================================
                // 6. عرض تحذيرات إن وجدت (مع إمكانية المتابعة أو الإلغاء)
                // ============================================================
                if (hasWarning)
                {
                    string warningText = "⚠️ توجد تحذيرات في الكميات المطلوبة:\n\n" + warningMessages.ToString() +
                                         "\n\nهل تريد متابعة الحفظ رغم هذه التحذيرات؟";

                    DialogResult result = MessageBox.Show(warningText, "تحذير - تجاوز الحدود",
                                                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // ============================================================
                // 7. حفظ رأس الطلب
                // ============================================================
                DataTable dtHeader = ISSUE.AddIssueRequest(
                    DateTime.Now,
                    destWarehouseId,
                    customerId,
                    CLS_GLOBAL.Current_userID,   // معرف المستخدم الحالي
                    txt_Notes.Text,
                    issueType,
                    1
                );

                if (dtHeader.Rows.Count == 0)
                {
                    MessageBox.Show("فشل حفظ رأس الطلب. تأكد من صحة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                long newRequestId = Convert.ToInt64(dtHeader.Rows[0]["REQUEST_ID"]);
                string requestNo = dtHeader.Rows[0]["REQUEST_NO"].ToString();

                // ============================================================
                // 8. حفظ تفاصيل الطلب
                // ============================================================
                long sourceWarehouseId = CLS_GLOBAL.LoggedWarehouseID; // المخزن المصدر

                foreach (DataRow row in DT_ISSUE.Rows)
                {
                    long codeItem = Convert.ToInt64(row["ID_الصنف"]);
                    long unitId = Convert.ToInt64(row["ID_الوحدة"]);
                    decimal quantity = Convert.ToDecimal(row["الكمية"]);

                    ISSUE.AddIssueRequestDetails(
                        newRequestId,
                        codeItem,
                        unitId,
                        quantity,
                        sourceWarehouseId
                    );
                }

                // ============================================================
                // 9. إظهار رسالة نجاح وتنظيف الشاشة
                // ============================================================
                string typeText = (issueType == 1) ? "صرف لعميل" : "تحويل لمخزن";

                string successMessage = $"تم حفظ طلب {typeText} بنجاح.\nرقم الطلب: {requestNo}\nالجهة: {destinationName}";
                if (hasWarning)
                {
                    successMessage += "\n\n⚠️ تم الحفظ مع تجاوز الحدود (تم التحذير مسبقاً).";
                }

                MessageBox.Show(successMessage, "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();

                // تحديث رقم الطلب الجديد
                DataTable dtNew = ISSUE.GetLastIssueID();
                if (dtNew.Rows.Count > 0)
                {
                    txt_ISSUE_ID.Text = dtNew.Rows[0]["NEXT_ID"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الطلب:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ClearForm()
        {
            // تفريغ جدول التفاصيل
            DT_ISSUE.Clear();

            // تفريغ الحقول الأساسية
            txt_Notes.Clear();
            IssueTypeCombobox.SelectedIndex = -1;
            DestenationIsuueComboBox.DataSource = null;
            DestenationIsuueComboBox.SelectedIndex = -1;
            ClearProductFeilds(); // الدالة الموجودة لتفريغ حقول المنتج
        }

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearPFeilds();
        }

        public void ClearPFeilds()
        {
            txt_Barcode_Search.Clear();
            txt_Quintity.Text = "1";
            ItemComboBox.SelectedIndex = -1;
            Unit_ItemComboBox.DataSource = null;
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
