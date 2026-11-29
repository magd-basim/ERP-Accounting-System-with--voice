using MaterialSkin.Controls;
using project_management_sales_sys.BL;
using project_management_sales_sys.PL.Speech;
using System.Data;

namespace project_management_sales_sys.PL
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public partial class FRM_SUPPLIERS : MaterialForm
    {

        private SpeechController speech;
        private TextBox currentTextBox;
        private Control currentControl;

        public string state = "add";
        private readonly CLS_SUPPLIERS cls_sup = new();
        private long? currentSupplierCode = null;   // متغير برمجي (غير مرئي)

        public FRM_SUPPLIERS()
        {
            InitializeComponent();

            this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetAllSuppliersFull());    // تحديث الداتاجريدفيو لاظهار الموردين
        }

        private void FRM_SUPPLIERS_Load(object? sender, EventArgs e)
        {
            try
            {
                txtSupplierCode.ReadOnly = true;
                //LoadSuppliers();
                ClearFields();
                LoadNextSupplierCode(); // تحميل الرمز التالي

                TxtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التحميل: " + ex.Message);
            }
        }

        private void LoadSuppliers()
        {
            this.dgvSuppliers.DataSource = cls_sup.GetAllSuppliersFull();
        }
        public DataTable GetSuppliersBasicColumns(DataTable dataSource)
        {
            DataTable fulldata = dataSource;
            DataTable basicdata = new DataTable("SuppliersBasic");

            basicdata.Columns.Add("رقم المورد", typeof(string));
            basicdata.Columns.Add("اسم المورد", typeof(string));
            basicdata.Columns.Add("حساب المورد", typeof(string));
            basicdata.Columns.Add("الرصيد الحالي", typeof(decimal));
            basicdata.Columns.Add("رقم الهاتف", typeof(string));
            basicdata.Columns.Add("نشط", typeof(bool));
            foreach (DataRow row in fulldata.Rows)
            {
                DataRow dataRow = basicdata.NewRow();
                dataRow["رقم المورد"] = row["رقم المورد"];
                dataRow["اسم المورد"] = row["اسم المورد"];
                dataRow["حساب المورد"] = row["حساب المورد"];
                dataRow["الرصيد الحالي"] = row["الرصيد الحالي"];
                dataRow["رقم الهاتف"] = row["رقم الهاتف"];
                dataRow["نشط"] = row["نشط"];
                basicdata.Rows.Add(dataRow);
            }
            return basicdata;
        }

        // تعديل الدالة بحيث يتم اخفاء كود المورد عن المستخدم
        //private void FormatGrid()
        //{
        //    dgvSuppliers.Columns["SUPPLYER_CODE"].Visible = false;
        //    dgvSuppliers.Columns["رقم المورد"].HeaderText = "رقم المورد";
        //    dgvSuppliers.Columns["رقم المورد"].Width = 30;
        //    dgvSuppliers.Columns["اسم المورد"].HeaderText = "الاسم";
        //    dgvSuppliers.Columns["رقم الهاتف"].HeaderText = "الهاتف";
        //    //dgvSuppliers.Columns["SUPPLIER_EMAIL"].HeaderText = "البريد";
        //    dgvSuppliers.Columns["الرصيد الحالي"].HeaderText = "الرصيد";
        //    dgvSuppliers.Columns["الرصيد الحالي"].DefaultCellStyle.Format = "N2";
        //    dgvSuppliers.Columns["نشط"].HeaderText = "نشط";
        //    dgvSuppliers.Columns["نشط"].Visible = true;
        //    dgvSuppliers.Columns["نشط"].Width = 30;
        //    dgvSuppliers.Columns["حساب المورد"].HeaderText = "رقم الحساب";
        //    dgvSuppliers.Columns["حساب المورد"].Width = 100;

        //    ViewHiddenDSupplierColomn(false);
        //    chkToggleDetails.Checked = true;
        //    dgvSuppliers.ClearSelection();
        //}

        private void LoadNextSupplierCode()
        {
            // ✅ إصلاح: استخدام string الآن
            txtSupplierCode.Text = cls_sup.GetLastSupplierID();
        }

        private void DgvSuppliers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null) return;
            DataRowView? drv = dgvSuppliers.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            currentSupplierCode = Convert.ToInt64(drv["SUPPLYER_CODE"]);
            txtSupplierCode.Text = drv["رقم المورد"]?.ToString() ?? currentSupplierCode.ToString();
            txtSupplierName.Text = drv["اسم المورد"]?.ToString();
            txtTaxNumber.Text = drv["الرقم الضريبي"]?.ToString();
            txtContactPerson.Text = drv["المندوب"]?.ToString();
            txtPhone.Text = drv["رقم الهاتف"]?.ToString();
            txtEmail.Text = drv["البريد الالكتروني"]?.ToString();
            txtAddress.Text = drv["العنوان"]?.ToString();

            // ✅ إصلاح: عرض الرصيد بشكل صحيح
            if (drv["الحد الضريبي"] != DBNull.Value)
                txtCreditLimit.Text = Convert.ToDecimal(drv["الحد الضريبي"]).ToString("N2");
            else
                txtCreditLimit.Text = "";

            chkIsActive.Checked = Convert.ToBoolean(drv["نشط"]);
            state = "edit";
        }

        private void ClearFields()
        {
            currentSupplierCode = null;
            txtSupplierName.Clear();
            txtTaxNumber.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtCreditLimit.Clear();
            //txtCurrentBalance.Clear();
            chkIsActive.Checked = true;
            ChkbxViewActive.Checked = false;
            chkToggleDetails.Checked = false;
            dgvSuppliers.ClearSelection();
        }

        public string AddAccount()
        {
            CLS_ACCOUNTS acount = new();
            CLS_SYSTEM_CONFIG system = new();
            DataTable dt = system.GET_SYSTEM_CONFIG();

            int accuntlevel = 1;
            int accuntetyp = 1;
            int finalaccunte = 1;
            string parentid;

            parentid = dt.Rows[0]["SuppliersAccount"].ToString();

            DataTable dtNextID = acount.GET_NEXT_ACCOUNT_ID(parentid);
            string nextAccountID = "";

            if (dtNextID.Rows.Count > 0 && dtNextID.Rows[0][0] != DBNull.Value)
            {
                // إذا كان هناك حسابات فرعية سابقة تحت هذا الأب، نزيد 1 تسلسلياً
                long lastID = Convert.ToInt64(dtNextID.Rows[0][0]);
                nextAccountID = (lastID + 1).ToString();
            }
            else
            {
                // إذا كان أول حساب فرعي ينشأ تحت هذا الأب (ينتهي بـ 001)
                nextAccountID = parentid + "001";
            }

            if (!string.IsNullOrEmpty(parentid))
            {
                // جلب شجرة الحسابات كاملة للبحث عن بيانات الأب
                DataTable dt_tree = acount.GetAccountsTree();
                DataRow[] parentRows = dt_tree.Select($"AccountID = '{parentid}'");

                if (parentRows.Length > 0)
                {
                    // الحساب الجديد يأخذ مستوى الأب + 1
                    accuntlevel = Convert.ToInt32(parentRows[0]["AccountLevel"]) + 1;

                    // الحساب الجديد يرث الحساب الختامي من أبيه تلقائياً
                    finalaccunte = Convert.ToInt32(parentRows[0]["FinalAccount"]);
                }
            }
            acount.ADD_ACCOUNT(nextAccountID, txtSupplierName.Text, parentid, accuntetyp, accuntlevel, finalaccunte);
            return nextAccountID;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return;
            }
            try
            {

                decimal? creditLimit = null;
                if (!string.IsNullOrWhiteSpace(txtCreditLimit.Text)
                    && decimal.TryParse(txtCreditLimit.Text, out decimal cl))
                    creditLimit = cl;
                if (state == "add")
                {
                    long newCode = cls_sup.InsertSupplier(
                        txtSupplierName.Text.Trim(),
                        txtTaxNumber.Text.Trim(),
                        txtContactPerson.Text.Trim(),
                        txtPhone.Text.Trim(),
                        txtEmail.Text.Trim(),
                        txtAddress.Text.Trim(),
                        creditLimit,
                        chkIsActive.Checked,
                        AddAccount() // ✅ تمرير الحساب
                    );
                    MessageBox.Show($"تمت إضافة المورد برقم: {newCode}");
                }
                else
                {
                    if (MessageBox.Show("هل تريد التعديل البيانات ؟ ", "التعديل", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
                    {
                        long supplierCode = Convert.ToInt64(this.txtSupplierCode.Text);
                        cls_sup.EditSupplier(
                            supplierCode,
                            txtSupplierName.Text.Trim(),
                            txtTaxNumber.Text.Trim(),
                            txtContactPerson.Text.Trim(),
                            txtPhone.Text.Trim(),
                            txtEmail.Text.Trim(),
                            txtAddress.Text.Trim(),
                            creditLimit,
                            chkIsActive.Checked
                        );
                        MessageBox.Show("تم التعديل بنجاح", "عملية التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("تم الغاء التعديل  ", "التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                ClearFields();                 // تفريغ الحقول
                this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetAllSuppliersFull());    // تحديث الداتاجريدفيو لاظهار الموردين
                LoadNextSupplierCode();        // عرض الرقم التالي الجديد
                this.dgvSuppliers.DataSource = cls_sup.GetAllSuppliersFull();    // تحديث الداتاجريدفيو لاظهار الموردين
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ : " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
            LoadNextSupplierCode();
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            //string search = TxtSearch.Text.Trim();
            //DataTable dt = cls_sup.SearchSupplier(search);
            //this.dgvSuppliers.DataSource = dt;
            //FormatGrid();
            //if (dgvSuppliers.Rows.Count > 0) dgvSuppliers.Rows[0].Selected = false;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            //  التأكد من وجود صف محدد في DataGridView
            if (this.dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("الرجاء تحديد مورد أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int supCode = Convert.ToInt32(this.dgvSuppliers.CurrentRow.Cells[0].Value.ToString());
            // التحقق من حالة النشاط
            bool? isActive = cls_sup.IsSupplierActive(Convert.ToInt64(supCode));
            if (isActive == false)  // المورد بالفعل غير نشط
            {
                MessageBox.Show("المورد المحدد غير نشط بالفعل.", "حالة المورد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("هل تريد الغاء تنشيط العنصر المحدد ؟ ", "الغاء تنشيط مورد", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                try
                {
                    cls_sup.CancelSupplier(supCode);
                    MessageBox.Show("تمت العملية بنجاح ", "الغاء تنشيط مورد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dgvSuppliers.DataSource = cls_sup.GetAllSuppliersFull();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("تم الغاء العملية  ", "الغاء تنشيط مورد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (this.dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار مورد");
                return;
            }
            this.txtSupplierCode.Text = this.dgvSuppliers.CurrentRow.Cells[0].Value.ToString();
            this.txtSupplierName.Text = this.dgvSuppliers.CurrentRow.Cells[1].Value.ToString();
            this.txtTaxNumber.Text = this.dgvSuppliers.CurrentRow.Cells[2].Value.ToString();
            this.txtContactPerson.Text = this.dgvSuppliers.CurrentRow.Cells[3].Value.ToString();
            this.txtPhone.Text = this.dgvSuppliers.CurrentRow.Cells[4].Value.ToString();
            this.txtEmail.Text = this.dgvSuppliers.CurrentRow.Cells[5].Value.ToString();
            this.txtAddress.Text = this.dgvSuppliers.CurrentRow.Cells[6].Value.ToString();
            this.txtCreditLimit.Text = this.dgvSuppliers.CurrentRow.Cells[7].Value.ToString();
            //this.txtCurrentBalance.Text = this.dgvSuppliers.CurrentRow.Cells[8].Value.ToString();

            //int supCode = Convert.ToInt32(this.dgvSuppliers.CurrentRow.Cells[0].Value.ToString());
            int supCode = Convert.ToInt32(this.txtSupplierCode.Text);
            // التحقق من حالة النشاط
            bool? isActive = cls_sup.IsSupplierActive(Convert.ToInt64(supCode));
            if (isActive == false) this.chkIsActive.Checked = false;
            else this.chkIsActive.Checked = true;

            this.state = "edit";
        }

        private void DgvSuppliers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSuppliers.Columns[e.ColumnIndex].Name == "نشط")
            {
                object? cellValue = dgvSuppliers.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                if (cellValue != DBNull.Value && cellValue != null)
                {
                    bool isActive = Convert.ToBoolean(cellValue);
                    dgvSuppliers.Rows[e.RowIndex].DefaultCellStyle.BackColor = isActive ? Color.White : Color.LightGray;
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = TxtSearch.Text.Trim();
            DataTable dt = cls_sup.SearchSupplier(search);
            this.dgvSuppliers.DataSource = dt;
        }

        private void IbtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد المغادرة؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void DgvSuppliers_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            //MessageBox.Show(
            //    $"Column = {dgvSuppliers.Columns[e.ColumnIndex].Name}\n" +
            //    $"Row = {e.RowIndex}\n" +
            //    $"{e.Exception.Message}");
        }

        private void ChkbxViewActive_CheckedChanged(object? sender, EventArgs e)
        {
            if (ChkbxViewActive.Checked)
            {
                if (chkToggleDetails.Checked)
                {
                    this.dgvSuppliers.DataSource = cls_sup.GetActiveSuppliersFull();
                }
                else
                {
                    this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetActiveSuppliersFull());
                }
            }
            else
            {
                if (chkToggleDetails.Checked)
                {
                    this.dgvSuppliers.DataSource = cls_sup.GetAllSuppliersFull();
                }
                else
                {
                    this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetAllSuppliersFull());
                }
            }
            // يمكنك إعادة تنسيق الأعمدة إذا لزم الأمر
        }

        private void ChkToggleDetails_CheckedChanged(object sender, EventArgs e)
        {
            if (chkToggleDetails.Checked)
            {
                if (ChkbxViewActive.Checked)
                {
                    this.dgvSuppliers.DataSource = cls_sup.GetActiveSuppliersFull();
                }
                else
                {
                    this.dgvSuppliers.DataSource = cls_sup.GetAllSuppliersFull();
                }
            }
            else
            {
                if (ChkbxViewActive.Checked)
                {
                    this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetActiveSuppliersFull());
                }
                else
                {
                    this.dgvSuppliers.DataSource = GetSuppliersBasicColumns(cls_sup.GetAllSuppliersFull());
                }
            }
            // يمكنك إعادة تنسيق الأعمدة إذا لزم الأمر
        }

        private void FRM_SUPPLIERS_Load_1(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            speech = new SpeechController();
            speech.Initialize(this);
        }
    }
}
