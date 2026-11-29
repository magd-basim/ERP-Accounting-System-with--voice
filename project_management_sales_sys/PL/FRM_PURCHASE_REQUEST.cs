using MaterialSkin.Controls;
using project_management_sales_sys.BL;
using System.Data;

namespace project_management_sales_sys.PL
{
    public partial class FRM_PURCHASE_REQUEST : MaterialForm
    {
        // ===================== المتغيرات العامة =====================
        private readonly CLS_PURCHASE_REQUEST clsRequest = new();
        private DataTable dtDetails;
        private long? currentRequestId = null;
        private string currentState = "add";

        /// <summary>
        /// خاصية لاستقبال صنف من نافذة اختيار الأصناف
        /// </summary>
        public DataRow SelectedItemToAdd { get; set; } = null;

        // ===================== المنشئ =====================
        public FRM_PURCHASE_REQUEST()
        {
            InitializeComponent();
        }

        // ===================== التهيئة الأساسية =====================

        /// <summary>
        /// تهيئة جدول التفاصيل المؤقت
        /// </summary>
        private void InitializeDataTable()
        {
            dtDetails = new DataTable();
            dtDetails.Columns.Add("CODE_ITEM", typeof(long));
            dtDetails.Columns.Add("ITEM_NAME", typeof(string));
            dtDetails.Columns.Add("ITEM_CODE", typeof(string));
            dtDetails.Columns.Add("UNIT_ID", typeof(long));
            dtDetails.Columns.Add("UNIT_NAME", typeof(string));
            dtDetails.Columns.Add("QUANTITY", typeof(decimal));
            dtDetails.Columns.Add("SPECIFICATION", typeof(string));
            dtDetails.Columns.Add("NOTES", typeof(string));

            dgvDetails.DataSource = dtDetails;
            ConfigureDataGridView();
        }

        /// <summary>
        /// تنسيق أعمدة DataGridView
        /// </summary>
        private void ConfigureDataGridView()
        {
            if (dgvDetails.Columns["CODE_ITEM"] != null)
                dgvDetails.Columns["CODE_ITEM"].Visible = false;

            if (dgvDetails.Columns["UNIT_ID"] != null)
                dgvDetails.Columns["UNIT_ID"].Visible = false;

            if (dgvDetails.Columns["ITEM_NAME"] != null)
                dgvDetails.Columns["ITEM_NAME"].HeaderText = "اسم الصنف";

            if (dgvDetails.Columns["ITEM_CODE"] != null)
                dgvDetails.Columns["ITEM_CODE"].HeaderText = "كود الصنف";

            if (dgvDetails.Columns["UNIT_NAME"] != null)
                dgvDetails.Columns["UNIT_NAME"].HeaderText = "الوحدة";

            if (dgvDetails.Columns["QUANTITY"] != null)
            {
                dgvDetails.Columns["QUANTITY"].HeaderText = "الكمية المطلوبة";
                dgvDetails.Columns["QUANTITY"].DefaultCellStyle.Format = "N2";
                dgvDetails.Columns["QUANTITY"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvDetails.Columns["SPECIFICATION"] != null)
                dgvDetails.Columns["SPECIFICATION"].HeaderText = "المواصفات";

            if (dgvDetails.Columns["NOTES"] != null)
                dgvDetails.Columns["NOTES"].HeaderText = "ملاحظات";

            dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetails.AllowUserToAddRows = true;
            dgvDetails.AllowUserToDeleteRows = true;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ربط الأحداث
            dgvDetails.CellValueChanged += DgvDetails_CellValueChanged;
            dgvDetails.UserDeletingRow += DgvDetails_UserDeletingRow;
        }

        /// <summary>
        /// تعبئة الـ ComboBoxes
        /// </summary>
        private void LoadCombos()
        {
            // ============================================================
            // 1. تعبئة قائمة المستخدمين (طالب الشراء)
            // ============================================================
            DataTable dtUsers = clsRequest.GetActiveUsers();
            cmbRequester.DataSource = dtUsers;
            cmbRequester.DisplayMember = "FullName";
            cmbRequester.ValueMember = "UserID";
            cmbRequester.SelectedIndex = -1;

            // ============================================================
            // 2. تعبئة المخازن
            // ============================================================
            DataTable dtWarehouses = clsRequest.GetAllWarehouses();
            cmbWarehouse.DataSource = dtWarehouses;
            cmbWarehouse.DisplayMember = "WAREHOUSE_NAME";
            cmbWarehouse.ValueMember = "WAREHOUSE_ID";
            cmbWarehouse.SelectedIndex = -1;


            if (CLS_GLOBAL.LoggedWarehouseID > 0)
            {
                try
                {
                    cmbWarehouse.SelectedValue = CLS_GLOBAL.LoggedWarehouseID;
                }
                catch
                {
                    // إذا لم يتم العثور على المخزن الافتراضي في القائمة
                    cmbWarehouse.SelectedIndex = 0;
                }
            }

            // ============================================================
            // 3. حالات الطلب (مع تصفية حسب الدور)
            // ============================================================
            cmbStatus.Items.Clear();

            if (CLS_GLOBAL.CurrentRole == "Admin")
            {
                //cmbStatus.Enabled=true;
                cmbStatus.Items.AddRange(new string[] { "مسودة", "قيد الانتظار", "معتمد", "مرفوض", "ملغي" });
            }
            else
            {
                cmbStatus.Items.AddRange(new string[] { "مسودة", "قيد الانتظار" });
            }
            cmbStatus.SelectedIndex = 0;

            // ============================================================
            // 4. الأولوية
            // ============================================================
            cmbPriority.Items.Clear();
            cmbPriority.Items.AddRange(new string[] { "أولوية منخفضة", "أولوية متوسطة", "أولوية عالية", "أولوية عاجلة" });
            cmbPriority.SelectedIndex = 0;

        }

        /// <summary>
        /// تعيين القيم الافتراضية (المستخدم، المخزن، الصلاحيات)
        /// </summary>
        private void LoadDefaultValues()
        {
            // ============================================================
            // 1. تعيين المستخدم الحالي
            // ============================================================
            try
            {
                if (cmbRequester.Items.Count > 0 && CLS_GLOBAL.Current_userID > 0)
                {
                    cmbRequester.SelectedValue = CLS_GLOBAL.Current_userID;
                }
            }
            catch
            {
                if (cmbRequester.Items.Count > 0)
                    cmbRequester.SelectedIndex = 0;
            }

            // ============================================================
            // 2. تعيين المخزن الافتراضي
            // ============================================================
            try
            {
                if (cmbWarehouse.Items.Count > 0 && CLS_GLOBAL.LoggedWarehouseID > 0)
                {
                    cmbWarehouse.SelectedValue = CLS_GLOBAL.LoggedWarehouseID;
                }
            }
            catch
            {
                if (cmbWarehouse.Items.Count > 0)
                    cmbWarehouse.SelectedIndex = 0;
            }

            // ============================================================
            // 3. قفل/فتح الكومبوبوكسات حسب الصلاحية
            // ============================================================
            bool isAdmin = CLS_GLOBAL.CurrentRole == "Admin";
            cmbRequester.Enabled = isAdmin;
            cmbWarehouse.Enabled = isAdmin;
        }

        /// <summary>
        /// توليد رقم طلب جديد
        /// </summary>
        private void GenerateNewRequestNo()
        {
            txtRequestNo.Text = clsRequest.GetNextRequestNo();
        }

        /// <summary>
        /// تفريغ جميع الحقول
        /// </summary>
        private void ClearAllFields()
        {
            currentRequestId = null;
            txtRequestNo.Text = "";
            dtpRequestDate.Value = DateTime.Now;
            //cmbWarehouse.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 0;
            txtReason.Clear();
            rtxtNote.Clear();
            dtDetails.Clear();
            txtTotalQty.Text = "0";
            txtLineCount.Text = "0";
            lblLineCount.Text = "اجمالي عدد الاصناف: 0 اصناف";
            dtpExpectedDate.Value = DateTime.Now.AddDays(7);
            dtpExpectedDate.Checked = true;
            txtAttachment.Clear();
            //txtGeneralNotes.Clear();

            // ✅ إعادة تعيين المستخدم الحالي
            try
            {
                if (cmbRequester.Items.Count > 0 && CLS_GLOBAL.Current_userID > 0)
                {
                    cmbRequester.SelectedValue = CLS_GLOBAL.Current_userID;
                }
            }
            catch
            {
                if (cmbRequester.Items.Count > 0)
                    cmbRequester.SelectedIndex = 0;
            }

            UpdateSummary();
            UpdateStatusStrip();
        }

        /// <summary>
        /// تعيين حالة الواجهة (إضافة / تعديل / عرض)
        /// </summary>
        private void SetState(string state)
        {
            currentState = state;
            bool isView = state == "view";
            bool isEdit = state == "edit";

            txtRequestNo.ReadOnly = true;
            dtpRequestDate.Enabled = !isView;
            cmbWarehouse.Enabled = !isView && CLS_GLOBAL.CurrentRole == "Admin";
            cmbRequester.Enabled = !isView && CLS_GLOBAL.CurrentRole == "Admin";
            cmbStatus.Enabled = !isView && state != "add";
            cmbPriority.Enabled = !isView;
            txtReason.Enabled = !isView;
            rtxtNote.Enabled = !isView;
            dgvDetails.Enabled = !isView;
            IbtnAddItem.Enabled = !isView;
            IbtnDeleteItem.Enabled = !isView;
            IbtnClearItems.Enabled = !isView;
            dtpExpectedDate.Enabled = !isView;
            txtAttachment.Enabled = !isView;
            IbtnBrowseAttachment.Enabled = !isView;
            //txtGeneralNotes.Enabled = !isView;

            IbtnNew.Enabled = true;
            IbtnSave.Enabled = !isView && state != "view";
            IbtnEdit.Enabled = state == "view" || state == "add";
            IbtnDelete.Enabled = state == "edit" || state == "view" && CLS_GLOBAL.CurrentRole == "Admin";
            IbtnSearch.Enabled = true;
            IbtnPrint.Enabled = state == "edit" || state == "view";
            IbtnRefresh.Enabled = true;
            IbtnClose.Enabled = true;
        }

        // ===================== دوال تحميل البيانات =====================
        ///


        //private void LoadRequest(long requestId)
        //{
        //    try
        //    {

        //        // 1️⃣ جلب بيانات الرأس كـ DataTable (بدلاً من DataSet)
        //        DataTable dtHeader = clsRequest.GetPurchaseRequest(requestId);
        //        // تأكد من تعديل اسم الدالة في الكلاس أو إعادة تسميتها حسب تعديلك

        //        if (dtHeader == null || dtHeader.Rows.Count == 0)
        //        {
        //            MessageBox.Show("الطلب غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        DataRow header = dtHeader.DataSet.Tables[0].Rows[0];
        //        currentRequestId = requestId;

        //        // تعبئة الحقول الأساسية
        //        txtRequestNo.Text = header["REQUEST_NO"]?.ToString() ?? "";

        //        // تاريخ الطلب (تحويل آمن)
        //        if (header["REQUEST_DATE"] != DBNull.Value && DateTime.TryParse(header["REQUEST_DATE"].ToString(), out DateTime reqDate))
        //            dtpRequestDate.Value = reqDate;
        //        else
        //            dtpRequestDate.Value = DateTime.Now;

        //        // المستودع (تأكد من تحميل cmbWarehouse مسبقاً)
        //        if (header["WAREHOUSE_ID"] != DBNull.Value && cmbWarehouse.DataSource != null)
        //        {
        //            long warehouseId = Convert.ToInt64(header["WAREHOUSE_ID"]);
        //            // محاولة التعيين المباشر، أو البحث يدوياً إذا فشل
        //            try { cmbWarehouse.SelectedValue = warehouseId; }
        //            catch { cmbWarehouse.SelectedIndex = 0; }
        //        }

        //        // الحالة
        //        string status = header["STATUS"]?.ToString() ?? "";
        //        if (!string.IsNullOrEmpty(status) && cmbStatus.Items.Contains(status))
        //            cmbStatus.SelectedItem = status;
        //        else
        //            cmbStatus.SelectedIndex = 0;

        //        // الأولوية
        //        string priority = header["PRIORITY"]?.ToString() ?? "أولوية منخفضة";
        //        if (cmbPriority.Items.Contains(priority))
        //            cmbPriority.SelectedItem = priority;
        //        else
        //            cmbPriority.SelectedIndex = 0;

        //        // الأسباب والملاحظات
        //        txtReason.Text = header["REASON"]?.ToString() ?? "";
        //        rtxtNote.Text = header["NOTES"]?.ToString() ?? ""; // ✅ تم التصحيح من REASON إلى NOTES

        //        // طالب الشراء (المستخدم)
        //        if (header["UserID"] != DBNull.Value && cmbRequester.DataSource != null)
        //        {
        //            try { cmbRequester.SelectedValue = Convert.ToInt32(header["UserID"]); }
        //            catch { cmbRequester.SelectedValue = CLS_GLOBAL.Current_userID; }
        //        }
        //        else
        //        {
        //            cmbRequester.SelectedValue = CLS_GLOBAL.Current_userID;
        //        }

        //        // التاريخ المتوقع
        //        if (header["EXPECTED_DATE"] != DBNull.Value && DateTime.TryParse(header["EXPECTED_DATE"].ToString(), out DateTime expDate))
        //        {
        //            dtpExpectedDate.Value = expDate;
        //            dtpExpectedDate.Checked = true; // تأكد من أن ShowCheckBox = true
        //        }
        //        else
        //        {
        //            dtpExpectedDate.Checked = false;
        //        }

        //        // 2️⃣ جلب تفاصيل الطلب كـ DataTable منفصلة (يفضل فصلها بهذه الطريقة)
        //        LoadRequestDetails(requestId);

        //        // تحديث الملخص
        //        UpdateSummary();

        //        // تحديد حالة الواجهة
        //        if (status == "معتمد" || status == "ملغي" || status == "مرفوض")
        //            SetState("view");
        //        else
        //            SetState("edit");

        //        UpdateStatusStrip();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"حدث خطأ أثناء تحميل الطلب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}


        //// دالة مساعدة لجلب التفاصيل (لتكون مستقلة وتستخدم DataTable أيضاً)
        ///
        //private void LoadRequestDetails(long requestId)
        //{
        //    try
        //    {
        //        // افترض أن لديك دالة جديدة تعيد DataTable للتفاصيل
        //        DataTable dtDetailsFromDB = clsRequest.GetPurchaseRequest(requestId);

        //        // مسح الجدول المحلي القديم
        //        dtDetails.Clear();

        //        if (dtDetailsFromDB != null && dtDetailsFromDB.Rows.Count > 0)
        //        {
        //            dtDetails = dtDetailsFromDB.DataSet.Tables[1];
        //            InitializeDataTable();
        //            //foreach (DataRow row in dtDetailsFromDB.Rows)
        //            //{
        //            //    // استخدام أسماء الأعمدة لضمان الترتيب الصحيح وتجنب الأخطاء
        //            //    DataRow newRow = dtDetails.NewRow();
        //            //    newRow["CODE_ITEM"] = row["CODE_ITEM"]?.ToString() ?? "";
        //            //    newRow["NAME_ITEM"] = row["NAME_ITEM"]?.ToString() ?? "";
        //            //    newRow["ITEM_CODE"] = row["ITEM_CODE"]?.ToString() ?? "";
        //            //    newRow["UNIT_ID"] = row["UNIT_ID"]?.ToString() ?? "";
        //            //    newRow["UNIT_NAME"] = row["UNIT_NAME"]?.ToString() ?? "";
        //            //    newRow["QUANTITY"] = row["QUANTITY"]?.ToString() ?? "0";
        //            //    newRow["SPECIFICATION"] = row["SPECIFICATION"]?.ToString() ?? "";
        //            //    newRow["NOTES"] = row["NOTES"]?.ToString() ?? "";
        //            //    dtDetails.Rows.Add(newRow);
        //            //}
        //            dtDetails.Clear();

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"خطأ في تحميل التفاصيل: {ex.Message}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}

        ///
        private void LoadRequest(long requestId)
        {
            DataSet ds = clsRequest.GetPurchaseRequestById(requestId);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("الطلب غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow header = ds.Tables[0].Rows[0];
            currentRequestId = requestId;

            txtRequestNo.Text = header["REQUEST_NO"].ToString();
            dtpRequestDate.Value = Convert.ToDateTime(header["REQUEST_DATE"]);

            // ✅ تعيين المخزن
            //if (header["WAREHOUSE_ID"] != DBNull.Value)
            //{
            //    try
            //    {
            //        cmbWarehouse.SelectedValue = Convert.ToInt64(header["WAREHOUSE_ID"]);
            //    }
            //    catch
            //    {
            //        if (cmbWarehouse.Items.Count > 0)
            //            cmbWarehouse.SelectedIndex = 0;
            //    }
            //}

            // ✅ تعيين الحالة
            string statusValue = header["STATUS"].ToString();
            if (cmbStatus.Items.Contains(statusValue))
                cmbStatus.SelectedItem = statusValue;
            else
                cmbStatus.SelectedIndex = 0;

            // ✅ تعيين الأولوية
            string priorityValue = header["PRIORITY"]?.ToString() ?? "أولوية منخفضة";
            if (cmbPriority.Items.Contains(priorityValue))
                cmbPriority.SelectedItem = priorityValue;
            else
                cmbPriority.SelectedIndex = 0;

            txtReason.Text = header["REASON"]?.ToString();
            rtxtNote.Text = header["NOTES"]?.ToString();
            ///
            // ✅ تعيين المستخدم (طالب الشراء)
            //if (header["UserID"] != DBNull.Value)
            //{
            //    int userId = Convert.ToInt32(header["UserID"]);
            //    try
            //    {
            //        cmbRequester.SelectedValue = userId;
            //    }
            //    catch
            //    {
            //        // إذا لم يتم العثور على المستخدم، اختر العنصر الأول
            //        if (cmbRequester.Items.Count > 0)
            //            cmbRequester.SelectedIndex = 0;
            //    }
            //}

            // ✅ تعيين التاريخ المتوقع
            if (header["EXPECTED_DATE"] != DBNull.Value)
                dtpExpectedDate.Value = Convert.ToDateTime(header["EXPECTED_DATE"]);
            else
                dtpExpectedDate.Checked = false;

            // ✅ تعبئة التفاصيل
            dtDetails.Clear();
            // التحقق من وجود جدول الأصناف
            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
            {
                try
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        // استخدام Convert لضمان عدم حدوث خطأ صامت في التحويل
                        dtDetails.Rows.Add(
                            Convert.ToInt64(row["CODE_ITEM"]),
                            row["NAME_ITEM"]?.ToString() ?? "",
                            row["ITEM_CODE"]?.ToString() ?? "",
                            Convert.ToInt64(row["UNIT_ID"]),
                            row["UNIT_NAME"]?.ToString() ?? "",
                            Convert.ToDecimal(row["QUANTITY"]),
                            row["SPECIFICATION"]?.ToString() ?? "",
                            row["NOTES"]?.ToString() ?? ""
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء تحميل الأصناف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // رسالة توضيحية في حال أن قاعدة البيانات لم ترجع أصناف
                MessageBox.Show("تم جلب بيانات الطلب بنجاح، ولكن لا توجد أصناف مرتبطة بهذا الطلب في قاعدة البيانات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // ==== إجبار DataGridView على التحديث ====
            dgvDetails.DataSource = null;
            dgvDetails.DataSource = dtDetails;
            ConfigureDataGridView(); // إعادة تطبيق تنسيق الأعمدة

            UpdateSummary();

            // تحديد حالة الواجهة
            String status = header["STATUS"].ToString();
            if (status == "معتمد" || status == "ملغي" || status == "مرفوض")
                SetState("view");
            else
                SetState("edit");

            UpdateStatusStrip();
        }

        ///
        // ===================== دوال مساعدة للعدادات =====================

        private void UpdateSummary()
        {
            if (dtDetails.Rows.Count == 0)
            {
                txtTotalQty.Text = "0";
                txtLineCount.Text = "0"; 
                lblLineCount.Text = "اجمالي عدد الاصناف: 0 اصناف";

                return;
            }

            try
            {
                decimal totalQty = dtDetails.AsEnumerable().Sum(r => r.Field<decimal>("QUANTITY"));
                int lineCount = dtDetails.Rows.Count;
                txtTotalQty.Text = totalQty.ToString("N2");
                txtLineCount.Text = lineCount.ToString();
                lblLineCount.Text = "اجمالي عدد الاصناف:" + lineCount.ToString() + "اصناف";

            }
            catch
            {
                txtTotalQty.Text = "0";
                txtLineCount.Text = "0";
                lblLineCount.Text = "اجمالي عدد الاصناف: 0 اصناف";
            }
        }

        private void UpdateStatusStrip()
        {
            //String currentWarehouse =
            //cmbWarehouse.SelectedValue = CLS_GLOBAL.LoggedWarehouseID;
            lblUser.Text = "المستخدم: " + CLS_GLOBAL.CurrentUsername;
            lblWarehouse.Text = "المخزن: " + cmbWarehouse.Text?? "غير محدد";
            lblDateTime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            lblConnection.Text = "قاعدة البيانات: متصلة";
        }

        // ===================== إدارة الأصناف =====================

        public void AddItemFromDataRow(DataRow row)
        {
            if (row == null) return;

            long codeItem = Convert.ToInt64(row["CODE_ITEM"]);
            string itemName = row["NAME_ITEM"].ToString();
            string itemCode = row["ITEM_CODE"].ToString();

            // ✅ التحقق من تكرار الصنف
            if (dtDetails.AsEnumerable().Any(r => r.Field<long>("CODE_ITEM") == codeItem))
            {
                MessageBox.Show("هذا الصنف مضاف مسبقاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ جلب الوحدة الافتراضية
            DataTable dtUnits = clsRequest.GetItemUnits(codeItem);
            long defaultUnitId = 0;
            string defaultUnitName = "";

            if (dtUnits.Rows.Count > 0)
            {
                foreach (DataRow unitRow in dtUnits.Rows)
                {
                    if (Convert.ToBoolean(unitRow["IS_DEFAULT"]))
                    {
                        defaultUnitId = Convert.ToInt64(unitRow["UNIT_ID"]);
                        defaultUnitName = unitRow["UNIT_NAME"].ToString();
                        break;
                    }
                }
                if (defaultUnitId == 0)
                {
                    defaultUnitId = Convert.ToInt64(dtUnits.Rows[0]["UNIT_ID"]);
                    defaultUnitName = dtUnits.Rows[0]["UNIT_NAME"].ToString();
                }
            }

            dtDetails.Rows.Add(
                codeItem,
                itemName,
                itemCode,
                defaultUnitId,
                defaultUnitName,
                1,
                "",
                ""
            );

            UpdateSummary();
        }

        private void DeleteSelectedItem()
        {
            if (dgvDetails.CurrentRow == null || dgvDetails.CurrentRow.IsNewRow)
            {
                MessageBox.Show("الرجاء تحديد صنف للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل تريد حذف هذا الصنف؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dtDetails.Rows.RemoveAt(dgvDetails.CurrentRow.Index);
                UpdateSummary();
            }
        }

        private void ClearAllItems()
        {
            if (dtDetails.Rows.Count == 0) return;

            if (MessageBox.Show("هل تريد مسح جميع الأصناف؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dtDetails.Clear();
                UpdateSummary();
            }
        }

        // ===================== التحقق من صحة البيانات =====================

        private bool ValidateData()
        {
            if (cmbWarehouse.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار المخزن.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbWarehouse.Focus();
                return false;
            }

            if (dtDetails.Rows.Count == 0)
            {
                MessageBox.Show("الرجاء إضافة صنف واحد على الأقل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (DataRow row in dtDetails.Rows)
            {
                decimal qty = Convert.ToDecimal(row["QUANTITY"]);
                if (qty <= 0)
                {
                    MessageBox.Show("الكمية يجب أن تكون أكبر من صفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // ✅ منع المستخدم العادي من تعيين حالات غير مسموحة
            bool isAdmin = CLS_GLOBAL.CurrentRole == "Admin";
            string status = cmbStatus.SelectedItem?.ToString();
            if (!isAdmin && (status == "معتمد" || status == "مرفوض" || status == "ملغي"))
            {
                MessageBox.Show("ليس لديك صلاحية لتعيين هذه الحالة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (status == "معتمد" && currentState == "add")
            {
                MessageBox.Show("لا يمكن إنشاء طلب بحالة معتمدة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ===================== حفظ البيانات =====================

        private void SaveRequest()
        {
            if (!ValidateData()) return;

            try
            {
                DataTable dtDetailsTVP = new DataTable();
                dtDetailsTVP.Columns.Add("CODE_ITEM", typeof(long));
                dtDetailsTVP.Columns.Add("UNIT_ID", typeof(long));
                dtDetailsTVP.Columns.Add("QUANTITY", typeof(decimal));
                dtDetailsTVP.Columns.Add("SPECIFICATION", typeof(string));
                dtDetailsTVP.Columns.Add("NOTES", typeof(string));

                foreach (DataRow row in dtDetails.Rows)
                {
                    dtDetailsTVP.Rows.Add(
                        row["CODE_ITEM"],
                        row["UNIT_ID"],
                        row["QUANTITY"],
                        row["SPECIFICATION"] ?? "",
                        row["NOTES"] ?? ""
                    );
                }

                long newId = 0;
                string notes = rtxtNote.Text.Trim();
                string reson = txtReason.Text.Trim();

                if (currentState == "add")
                {
                    newId = clsRequest.InsertPurchaseRequest(
                        txtRequestNo.Text,
                        dtpRequestDate.Value,
                        Convert.ToInt64(cmbWarehouse.SelectedValue),
                        CLS_GLOBAL.Current_userID,
                        reson,
                        notes,
                        cmbStatus.SelectedItem?.ToString() ?? "مسودة",
                        cmbPriority.SelectedItem?.ToString() ?? "أولوية منخفضة",
                        dtpExpectedDate.Checked ? (DateTime?)dtpExpectedDate.Value : null,
                        dtDetailsTVP
                    );
                }
                else
                {
                    newId = clsRequest.UpdatePurchaseRequest(
                        currentRequestId.Value,
                        txtRequestNo.Text,
                        dtpRequestDate.Value,
                        Convert.ToInt64(cmbWarehouse.SelectedValue),
                        CLS_GLOBAL.Current_userID,
                        reson,
                        notes,
                        cmbStatus.SelectedItem?.ToString() ?? "مسودة",
                        cmbPriority.SelectedItem?.ToString() ?? "أولوية منخفضة",
                        dtpExpectedDate.Checked ? (DateTime?)dtpExpectedDate.Value : null,
                        dtDetailsTVP
                    );
                }

                if (newId > 0)
                {
                    MessageBox.Show("تم حفظ طلب الشراء بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRequest(newId);
                    SetState("view");
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء الحفظ.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== أحداث الأزرار =====================

        private void IbtnNew_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            GenerateNewRequestNo();
            SetState("add");
            cmbStatus.SelectedIndex = 0;
            cmbPriority.SelectedIndex = 0;
            dtpRequestDate.Value = DateTime.Now;
            dtpExpectedDate.Value = DateTime.Now.AddDays(7);
            LoadDefaultValues(); // ✅ إعادة تعيين القيم الافتراضية
            txtRequestNo.Enabled = true;
        }

        private void IbtnEdit_Click(object sender, EventArgs e)
        {
            if (currentRequestId == null)
            {
                MessageBox.Show("لا يوجد طلب محدد للتعديل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ التحقق من الصلاحية
            if (CLS_GLOBAL.CurrentRole != "Admin")
            {
                // جلب بيانات الطلب للتحقق من أنه يخص هذا المستخدم
                DataSet ds = clsRequest.GetPurchaseRequestById(currentRequestId.Value);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int creatorId = Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"]);
                    if (creatorId != CLS_GLOBAL.Current_userID)
                    {
                        MessageBox.Show("لا يمكنك تعديل طلب ليس من إنشائك.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            string status = cmbStatus.SelectedItem?.ToString();
            if (status == "معتمد" || status == "ملغي" || status == "مرفوض")
            {
                MessageBox.Show("لا يمكن تعديل طلب معتمد أو ملغي أو مرفوض.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetState("edit");
            IbtnSave.Enabled = true;
        }

        private void IbtnDelete_Click(object sender, EventArgs e)
        {
            if (currentRequestId == null)
            {
                MessageBox.Show("لا يوجد طلب محدد للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ التحقق من الصلاحية (المدير فقط يمكنه الحذف)
            if (CLS_GLOBAL.CurrentRole != "Admin")
            {
                MessageBox.Show("ليس لديك صلاحية لحذف الطلبات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = cmbStatus.SelectedItem?.ToString();
            if (status == "معتمد")
            {
                MessageBox.Show("لا يمكن حذف طلب معتمد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل تريد حذف هذا الطلب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsRequest.DeletePurchaseRequest(currentRequestId.Value))
                {
                    MessageBox.Show("تم حذف الطلب بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IbtnNew_Click(null, null);
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء الحذف.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void IbtnSearch_Click(object sender, EventArgs e)
        {
            //using (FRM_MANAGE_PURCHASE_REQUESTS frm = new FRM_MANAGE_PURCHASE_REQUESTS(true))
            //{
            //    if (frm.ShowDialog() == DialogResult.OK && frm.SelectedRequestId != null)
            //    {
            //        LoadRequest(frm.SelectedRequestId.Value);
            //    }
            //}
        }

        private void IbtnPrint_Click(object sender, EventArgs e)
        {
            if (currentRequestId == null)
            {
                MessageBox.Show("لا يوجد طلب للطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("سيتم تنفيذ الطباعة باستخدام FastReport.", "طباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ItnRefresh_Click(object sender, EventArgs e)
        {
            if (currentRequestId != null)
                LoadRequest(currentRequestId.Value);
            else
                IbtnNew_Click(null, null);

            UpdateStatusStrip();
        }

        private void IbtnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد إغلاق النافذة؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        // ===================== أحداث إدارة الأصناف =====================

        private void IbtnAddItem_Click(object sender, EventArgs e)
        {
            //using (FRM_SELECT_ITEMS_FOR_REQUEST frm = new())
            //{
            //    if (frm.ShowDialog() == DialogResult.OK && frm.SelectedItem != null)
            //    {
            //        AddItemFromDataRow(frm.SelectedItem);
            //    }
            //}
        }

        private void IbtnDeleteItem_Click(object sender, EventArgs e)
        {
            DeleteSelectedItem();
        }

        private void IbtnClearItems_Click(object sender, EventArgs e)
        {
            ClearAllItems();
        }

        private void IbtnBrowseAttachment_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملفاً";
                ofd.Filter = "جميع الملفات (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAttachment.Text = ofd.FileName;
                }
            }
        }

        // ===================== أحداث DataGridView =====================

        private void DgvDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvDetails.Columns["QUANTITY"].Index)
            {
                UpdateSummary();
            }
        }

        private void DgvDetails_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (e.Row != null && !e.Row.IsNewRow)
            {
                UpdateSummary();
            }
        }

        // ===================== أحداث Timer =====================

        private void TimerStatus_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        }

        // ===================== تحميل النافذة =====================

        private void FRM_PURCHASE_REQUEST_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. تهيئة جدول التفاصيل
                InitializeDataTable();

                // 2. تعبئة الكومبوبوكسات
                LoadCombos();

                // 3. تعيين القيم الافتراضية
                LoadDefaultValues();

                // 4. تفريغ الحقول
                ClearAllFields();

                // 5. توليد رقم طلب جديد
                GenerateNewRequestNo();

                // 6. تعيين الحالة
                SetState("add");

                // 7. بدء التايمر
                timerStatus.Start();

                // 8. تحديث شريط الحالة
                UpdateStatusStrip();

                // 9. إذا كان هناك صنف محدد من قبل، أضفه
                if (SelectedItemToAdd != null)
                {
                    AddItemFromDataRow(SelectedItemToAdd);
                    SelectedItemToAdd = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل النافذة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== حفظ =====================

        private void IbtnSave_Click(object sender, EventArgs e)
        {
            SaveRequest();
            IbtnNew_Click(null, null);
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            // يمكن استخدامه للتخصيصات البصرية
        }
    }
}