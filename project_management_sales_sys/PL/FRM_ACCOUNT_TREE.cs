using FontAwesome.Sharp;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;

namespace project_management_sales_sys.PL
{
    public partial class FRM_ACCOUNT_TREE : MaterialForm
    {
        public FRM_ACCOUNT_TREE()
        {
            InitializeComponent();
        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void FRM_ACCOUNT_TREE_Load(object sender, EventArgs e)
        {


            LoadAccountsIntoTreeView();
           
            if (tvAccounts.Nodes.Count == 0)
            {
                txtAccountID.ReadOnly = false; // فتح القفل للكتابة
                txtAccountID.Focus();          // نقل المؤشر إليه تلقائياً
                rbMain.Checked = true;         // تحديد حساب رئيسي تلقائياً
                btnSave.Enabled = true;        // تفعيل زر الحفظ
            }
        }


        private void LoadAccountsIntoTreeView()
        {
            try
            {
               

                // 2. جلب جدول البيانات عبر الدالة التي تعتمد على الـ Stored Procedure
                
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dtMax = accBusiness.GetMaxAccountIDForLevelOne();

                int nextID = 1; // القيمة الافتراضية إذا كانت قاعدة البيانات فارغة تماماً من المستوى الأول

                if (dtMax.Rows.Count > 0 && dtMax.Rows[0]["MaxID"] != DBNull.Value)
                {
                    // جلب أكبر رقم وزيادته بمقدار 1
                    int maxID = Convert.ToInt32(dtMax.Rows[0]["MaxID"]);
                    nextID = maxID + 1;
                }

                // 3. وضع الرقم الجديد في التكست بوكس الخاص برقم الحساب
                txtAccountID.Text = nextID.ToString();
                txtAccountID.ReadOnly = true;
               DataTable dt = accBusiness.GetAccountsTree();
                // 3. تنظيف الشجرة من أي عقد قديمة قبل الرسم
                tvAccounts.Nodes.Clear();

                // 4. تصفية الحسابات الجذور الكبرى (التي ليس لها أب في قاعدة البيانات)
                DataRow[] rootRows = dt.Select("ParentID IS NULL OR ParentID = ''");

                foreach (DataRow row in rootRows)
                {
                    TreeNode rootNode = new TreeNode();
                    rootNode.Tag = row["AccountID"].ToString(); // تخزين المعرف الرقمي في الـ Tag للبحث والنقر
                    rootNode.Text = row["AccountID"].ToString() + " - " + row["AccountName"].ToString();

                    // استدعاء الدالة التكرارية المساعدة لصف الفروع والأحفاد تحت هذا الحساب الرئيسي
                    AddChildNodes(dt, rootNode, row["AccountID"].ToString());

                    // إضافة الحساب الكبير إلى جذر الشجرة
                    tvAccounts.Nodes.Add(rootNode);
                }
                // تحديد الخيار الأول كافتراضي (ميزانية عمومية) لكي لا تكون القائمة فارغة
                if (cbFinalAccount.Items.Count > 0)
                {
                    cbFinalAccount.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل دليل الحسابات: " + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // الدالة التكرارية المساعدة (Recursive Function) للغوص في المستويات الأعمق
        private void AddChildNodes(DataTable dt, TreeNode parentNode, string parentID)
        {
            // البحث عن جميع الحسابات التي تملك ParentID يطابق حسابنا الحالي
            DataRow[] childRows = dt.Select($"ParentID = '{parentID}'");

            foreach (DataRow row in childRows)
            {
                TreeNode childNode = new TreeNode();
                childNode.Tag = row["AccountID"].ToString();
                childNode.Text = row["AccountID"].ToString() + " - " + row["AccountName"].ToString();

                // إعادة استدعاء الدالة لنفسها لتبحث عن فروع الفروع صعوداً حتى آخر مستوى
                AddChildNodes(dt, childNode, row["AccountID"].ToString());

                // إضافة الفرع إلى حسابه الأب في الشاشة
                parentNode.Nodes.Add(childNode);
            }
        }

        private void tvAccounts_AfterSelect(object sender, TreeViewEventArgs e)
        {

            // التحقق من أن المستخدم اختار عقدة (Node) حقيقية
            if (e.Node != null && e.Node.Tag != null)
            {
                string selectedAccountID = e.Node.Tag.ToString();

                // جلب البيانات كاملة من طبقة البزنس
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dt = accBusiness.GetAccountsTree();

                // البحث عن السطر الخاص بالحساب المحدد داخل الـ DataTable
                DataRow[] rows = dt.Select($"AccountID = '{selectedAccountID}'");

                if (rows.Length > 0)
                {
                    DataRow row = rows[0];

                    // 1. تعبئة رقم واسم الحساب والحساب الأب
                    txtAccountID.Text = row["AccountID"].ToString();
                    txtAccountName.Text = row["AccountName"].ToString();
                    txtParentID.Text = row["ParentID"].ToString();
                    
                    // 2. تحديد نوع الحساب (رئيسي أم فرعي) وتفعيل الـ RadioButton المناسب
                    int accountType = Convert.ToInt32(row["AccountType"]);
                    if (accountType == 0)
                    {
                        rbMain.Checked = true;
                    }
                    else
                    {
                        rbSub.Checked = true;
                    }

                    // 3. تحديد الحساب الختامي في الـ ComboBox
                    int finalAccount = Convert.ToInt32(row["FinalAccount"]);
                    if (finalAccount == 1)
                    {
                        cbFinalAccount.SelectedIndex = 0; // ميزانية عمومية
                    }
                    else if (finalAccount == 0)
                    {
                        cbFinalAccount.SelectedIndex = 1; // قائمة دخل
                    }
                    cbFinalAccount.Refresh();
                    

                    // 4. تحديد حالة الحساب (نشط أم موقوف)
                    bool isActive = Convert.ToBoolean(row["IsActive"]);
                    chkIsActive.Checked = isActive;
                }
                btnSave.Enabled = false;   // قفل الحفظ لأن الحساب مضاف مسبقاً
                btnUpdate.Enabled = true;  // تفعيل التعديل
                btnDelete.Enabled = true;  // تفعيل الحذف


            }
        }

        private void cmsTreeMenu_Opening(object sender, CancelEventArgs e)
        {

            // 1. التأكد من أن المستخدم يحدد حساباً في الشجرة حالياً
            if (tvAccounts.SelectedNode != null)
            {
                // جلب رقم الحساب الأب من الـ Tag الخاص بالعقدة المحددة
                string parentID = tvAccounts.SelectedNode.Tag.ToString();

                // أخذ نسخة من كلاس البزنس
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();

                // استدعاء الدالة الذكية التي أنشأناها لمعرفة آخر رقم حساب فرعي
                DataTable dtNextID = accBusiness.GET_NEXT_ACCOUNT_ID(parentID);

                string nextAccountID = "";

                // 2. فحص النتيجة القادمة من قاعدة البيانات لتوليد الرقم الجديد
                if (dtNextID.Rows.Count > 0 && dtNextID.Rows[0][0] != DBNull.Value)
                {
                    // إذا وجد حسابات سابقة (مثلاً وجد 432008)
                    long lastID = Convert.ToInt64(dtNextID.Rows[0][0]);
                    nextAccountID = (lastID + 1).ToString(); // زيادة الرقم بمقدار 1
                }
                else
                {
                    // إذا كان هذا أول حساب فرعي يتم إنشاؤه تحت هذا الأب (الأب فارغ تماماً من الأبناء)
                    // نقوم بتركيب الرقم الأول تلقائياً (مثلاً الأب 432 يصبح أول ابن له 432001)
                    nextAccountID = parentID + "001";
                }

                // 3. تجهيز خانات الشاشة لعملية الإدخال الجديدة الفخمة
                txtParentID.Text = parentID;          // تثبيت رقم الحساب الأب
                txtAccountID.Text = nextAccountID;    // وضع رقم الحساب الجديد المقترح وتثبيته
                txtAccountName.Text = "";             // تنظيف خانة الاسم ليتسنى للمستخدم الكتابة
                txtAccountName.Focus();               // نقل مؤشر الكتابة تلقائياً لخانة الاسم لراحة المستخدم (UX)

                // ضبط الخيارات الافتراضية للحساب الجديد
                rbSub.Checked = true;                 // الحساب المضاف فرعي تلقائياً
                chkIsActive.Checked = true;           // الحساب نشط تلقائياً

                // قفل أزرار التعديل والحذف وتفعيل زر الحفظ
                btnSave.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            else
            {
                MessageBox.Show("يرجى تحديد الحساب الرئيسي من الشجرة أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tvAccounts_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            // إذا نقر المستخدم بزر الفأرة الأيمن، نجعل الشجرة تحدد هذا الحساب ميكانيكياً
            if (e.Button == MouseButtons.Right)
            {
                tvAccounts.SelectedNode = e.Node;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                // فحص فخم قبل الحفظ لضمان سلامة الترقيم الشجري
                if (rbSub.Checked)
                {
                    // إذا اختار حساب فرعي، نتأكد برمجياً أن طول الرقم مناسب للحسابات الفرعية في نظامك
                    // مثلاً: الحسابات الفرعية يفضل أن تكون أطول من الحساب الرئيسي التابع لها
                    if (txtAccountID.Text.Trim().Length <= txtParentID.Text.Trim().Length)
                    {
                        MessageBox.Show("تنبيه محاسبي: الحساب الفرعي يجب أن يكون رقمه متفرعاً وطولياً من رقم الحساب الأب لضمان الترتيب الشجري !", "خطأ في هيكلة الرقم", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // 1. التحقق من المدخلات (Validation) لمنع حفظ حساب بدون اسم
                if (string.IsNullOrEmpty(txtAccountName.Text.Trim()))
                {
                    MessageBox.Show("يرجى كتابة اسم الحساب أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAccountName.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtAccountID.Text.Trim()))
                {
                    MessageBox.Show("يرجى كتابة رقم الحساب أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAccountName.Focus();
                    return;
                }

                //  [التحقق من أن رقم الحساب غير مكرر في قاعدة البيانات 
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dtCheck = accBusiness.CHECK_ACCOUNT_EXISTS(txtAccountID.Text.Trim());

                if (dtCheck.Rows.Count > 0)
                {
                    MessageBox.Show("عذراً! رقم الحساب هذا مسجل مسبقاً في النظام.\nيرجى اختيار رقم آخر أو استخدام التوليد التلقائي.", "رقم حساب مكرر", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    txtAccountID.Focus();
                    return; // إيقاف الحفظ فوراً ومنع ظهور الخطأ الإنجليزي
                }

                // 2. جلب بيانات الحساب الأب لمعرفة المستوى والحساب الختامي ماليّاً
                string parentID = txtParentID.Text.Trim();
                int accountLevel = 1;
                int finalAccount = 1;
                // الافتراضي للمستوى الأول إذا لم يكن هناك أب
                if (string.IsNullOrEmpty(parentID))
                {
                    finalAccount =Convert.ToInt32(cbFinalAccount.SelectedValue);      // الافتراضي ميزانية عمومية

                }
                if (!string.IsNullOrEmpty(parentID))
                {
                    // جلب شجرة الحسابات كاملة للبحث عن بيانات الأب
                    DataTable dt = accBusiness.GetAccountsTree();
                    DataRow[] parentRows = dt.Select($"AccountID = '{parentID}'");

                    if (parentRows.Length > 0)
                    {
                        // الحساب الجديد يأخذ مستوى الأب + 1
                        accountLevel = Convert.ToInt32(parentRows[0]["AccountLevel"]) + 1;

                        // الحساب الجديد يرث الحساب الختامي من أبيه تلقائياً
                        finalAccount = Convert.ToInt32(parentRows[0]["FinalAccount"]);
                    }
                }


                // 3. تحديد نوع الحساب (0 لرئيسي، 1 لفرعي) بناءً على الـ RadioButton
                int accountType = rbMain.Checked ? 0 : 1;

                // 4. استدعاء دالة الإضافة الفخمة من طبقة البزنس (BL) التي جهزناها مسبقاً
                accBusiness.ADD_ACCOUNT(
                    txtAccountID.Text.Trim(),
                    txtAccountName.Text.Trim(),
                    parentID,
                    accountType,
                    accountLevel,
                    finalAccount
                );

                // 5. رسالة نجاح مريحة للمستخدم (UX)
                MessageBox.Show("تم حفظ الحساب الجديد بنجاح في النظام .", "تأكيد الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. تحديث الشجرة فوراً ليعرض الحساب الجديد في غصنه الصحيح
                LoadAccountsIntoTreeView();

                // 7. إعادة تهيئة الأزرار والخانات بعد الحفظ الناجح
                txtAccountID.Text = "";
                txtAccountName.Text = "";
                txtParentID.Text = "";
                btnSave.Enabled = false; // قفل زر الحفظ حتى يطلب المستخدم إضافة جديدة
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                txtAccountID.ReadOnly = true; // إعادة قفل الحقل تلقائياً بعد أول حفظ ناجح
                rbMain.Enabled = true;
                rbSub.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء محاولة حفظ الحساب: " + ex.Message, "خطأ مالي", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {    
                // 1. التحقق من وجود رقم حساب محدد للتعديل
                if (string.IsNullOrEmpty(txtAccountID.Text.Trim()))
                {
                    MessageBox.Show("يرجى تحديد الحساب المراد تعديله من الشجرة أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. التحقق من أن خانة الاسم ليست فارغة
                if (string.IsNullOrEmpty(txtAccountName.Text.Trim()))
                {
                    MessageBox.Show("لا يمكن ترك اسم الحساب فارغاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAccountName.Focus();
                    return;
                }

                // 3. جلب حالة الحساب نشط أم لا (True / False) من الـ CheckBox
                bool isActive = chkIsActive.Checked;

                // 4. أخذ نسخة من كلاس البزنس واستدعاء دالة التعديل الذكية
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();

                accBusiness.UPDATE_ACCOUNT(
                    txtAccountID.Text.Trim(),
                    txtAccountName.Text.Trim(),
                    isActive
                );

                // 5. رسالة تأكيد النجاح للمستخدم
                MessageBox.Show("تم تعديل بيانات الحساب بنجاح في النظام .", "تأكيد التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. تحديث الشجرة فوراً ليعكس الاسم الجديد في قائمة الحسابات
                LoadAccountsIntoTreeView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء محاولة تعديل الحساب: " + ex.Message, "خطأ في التعديل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. التحقق من أن المستخدم قام باختيار حساب من الشاشة لحذفه
                if (string.IsNullOrEmpty(txtAccountID.Text.Trim()))
                {
                    MessageBox.Show("يرجى تحديد الحساب المراد حذفه من الشجرة أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. رسالة تأكيد (Confirmation Message) لضمان عدم الحذف بالخطأ (UX احترافي)
                string message = $"هل أنت متأكد من رغبتك في حذف الحساب: ({txtAccountID.Text} - {txtAccountName.Text}) نهائياً من النظام ؟";
                DialogResult result = MessageBox.Show(message, "تأكيد الحذف المالي", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                // 3. إذا وافق المستخدم على الحذف، نقوم بالعملية
                if (result == DialogResult.Yes)
                {
                    // أخذ نسخة من كلاس البزنس واستدعاء دالة الحذف
                    BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                    accBusiness.DELETE_ACCOUNT(txtAccountID.Text.Trim());

                    // 4. رسالة نجاح العملية
                    MessageBox.Show("تم حذف الحساب بنجاح وتطهير الشجرة.", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. تفريغ الخانات بعد الحذف
                    txtAccountID.Text = "";
                    txtAccountName.Text = "";
                    txtParentID.Text = "";


                    // 6. إنعاش وتحديث الشجرة فوراً ليتلاشى الحساب المحذوف أمام أعين المستخدم
                    LoadAccountsIntoTreeView();
                }
            }
            catch (Exception ex)
            {
                // هنا نلتقط رسائل الـ RAISERROR المحمية التي أرسلها الـ SQL Server
                // مثل: (لا يمكن حذف هذا الحساب لأنه يحتوي على حركات مالية!)
                MessageBox.Show("فشلت عملية الحذف بسبب قيود الأمان المالي:\n\n" + ex.Message, "تحذير نظام الأمان المالي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_ACCOUNT_TREE_KeyDown(object sender, KeyEventArgs e)
        {

            // إذا ضغط المستخدم على زر F3 في الكيبورد وكان زر الحفظ مفعلاً
            if (e.KeyCode == Keys.F3 && btnSave.Enabled == true)
            {
                btnSave_Click(sender, e); // استدعاء كود حدث زر الحفظ تلقائياً
            }

            else if (e.KeyCode == Keys.F4 && btnUpdate.Enabled == true)
            {
                btnUpdate_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F2 && btnUpdate.Enabled == true)
            {
                btnNew_Click(sender, e);
            }
            else if (e.KeyCode == Keys.F6 && btnDelete.Enabled == true)
            {
                btnDelete_Click(sender, e);
            }
        }

        private void اضافةحسابرئيسيجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvAccounts.SelectedNode != null)
            {
                string parentID = tvAccounts.SelectedNode.Tag.ToString();

                // 🌟 الفحص المنطقي الصحيح من قاعدة البيانات 🌟
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dtAll = accBusiness.GetAccountsTree();
                DataRow[] selectedRows = dtAll.Select($"AccountID = '{parentID}'");

                if (selectedRows.Length > 0)
                {
                    int accountType = Convert.ToInt32(selectedRows[0]["AccountType"]);

                    // هنا يمنعه فقط وحصرياً إذا كان الحساب المختار من الشجرة فرعياً حقيقياً في الـ SQL
                    if (accountType == 1)
                    {
                        MessageBox.Show("محاسبياً: لا يمكن إضافة حساب رئيسي متفرع من حساب فرعي!", "تنبيه نظام الأمان المالي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // توليد رقم الحساب الرئيسي التالي تلقائياً تحت الأب المختار
                DataTable dtNextID = accBusiness.GET_NEXT_ACCOUNT_ID(parentID);
                string nextAccountID = "";

                if (dtNextID.Rows.Count > 0 && dtNextID.Rows[0][0] != DBNull.Value)
                {
                    long lastID = Convert.ToInt64(dtNextID.Rows[0][0]);
                    nextAccountID = (lastID + 1).ToString();
                }
                else
                {
                    nextAccountID = parentID + "1";
                }

                txtParentID.Text = parentID;
                txtAccountID.Text = nextAccountID;
                txtAccountID.ReadOnly = true;
                txtAccountName.Text = "";
                txtAccountName.Focus();

                // 🌟 فتح التحكم بالخيارات للمستخدم بالكامل 🌟
                rbMain.Enabled = true;
                rbSub.Enabled = true;
                rbMain.Checked = true; // تعيين "رئيسي" كخيار افتراضي ذكي
            }
            else
            {
                // إذا ضغط في مكان فارغ، يضيف جذر جديد بالكامل في المستوى الأول
                txtAccountID.ReadOnly = false;
                txtAccountID.Text = "";
                txtParentID.Text = "";
                txtAccountName.Text = "";
                txtAccountName.Focus();

                rbMain.Enabled = true;
                rbSub.Enabled = true;
                rbMain.Checked = true;
            }

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }



        private void إضافةحسابفرعيToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tvAccounts.SelectedNode != null)
            {
                // 1. جلب رقم الحساب المحدّد حالياً في الشجرة
                string selectedID = tvAccounts.SelectedNode.Tag.ToString();

                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dtAll = accBusiness.GetAccountsTree();
                DataRow[] selectedRows = dtAll.Select($"AccountID = '{selectedID}'");

                if (selectedRows.Length > 0)
                {
                    int accountType = Convert.ToInt32(selectedRows[0]["AccountType"]);

                    // قفل الأمان الحقيقي: يظهر فقط وفقط إذا كان الحساب المختار من الشجرة فرعياً حقيقياً في الـ SQL
                    if (accountType == 1)
                    {
                        MessageBox.Show("محاسبياً: لا يمكن إضافة حساب متفرع من حساب فرعي!\nيرجى اختيار حساب رئيسي للتفريع منه.", "تنبيه نظام الأمان المالي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // 2. قفل حساب الأب وتجهيز البيانات المؤتمتة للواجهة
                txtParentID.Text = selectedID;
                txtParentID.ReadOnly = true; // 🔒 قفل حساب الأب تماماً ومنع التعديل عليه

                // توليد رقم الحساب التسلسلي التلقائي من قاعدة البيانات
                DataTable dtNextID = accBusiness.GET_NEXT_ACCOUNT_ID(selectedID);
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
                    nextAccountID = selectedID + "001";
                }

                txtAccountID.Text = nextAccountID; // وضع الرقم التلقائي في الواجهة
                txtAccountID.ReadOnly = true;       // 🔒 جعل حقل الرقم للقراءة فقط (يمنع كتابته يدوياً)

                txtAccountName.Text = "";
                txtAccountName.Focus(); // تركيز المؤشر على خانة اسم الحساب مباشرة لسرعة الإدخال

                // 3. إلزام النظام بالخيار الفرعي وقفل الأزرار منعاً للعبث
                rbMain.Enabled = false;
                rbSub.Enabled = false;
                rbSub.Checked = true;

                // 4. تفعيل أزرار التحكم القياسية للحفظ
                btnSave.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            else
            {
                MessageBox.Show("يرجى تحديد الحساب الرئيسي من الشجرة أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void ResetFormState()
        {
            // 1. تنظيف جميع خانات النصوص
            txtAccountID.Text = "";
            txtAccountName.Text = "";
            txtParentID.Text = "";

            // 2. تصفير خيارات نوع الحساب
            rbMain.Checked = false;
            rbSub.Checked = false;

            // 4. ضبط حالة أزرار التحكم القياسية
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            // 5. إنعاش الشجرة فوراً لتعكس التغييرات الجديدة
            LoadAccountsIntoTreeView();
        }




        private void حذفالحسابToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }

        private void تعديلالحسابالحاليToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnUpdate_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. تهيئة وتفريغ الحقول الحالية وتفعيلها
                txtAccountID.Text = "";
                txtAccountName.Text = "";
                txtParentID.Text = ""; // حساب رئيسي للمستوى الأول لا يوجد له أب

                // تمكين الحقول وأزرار الحفظ وتمرير التركيز لاسم الحساب
                txtAccountID.ReadOnly = true; // نجعله للقراءة فقط لأن النظام سيولده تلقائياً
                txtAccountName.Enabled = true;

                btnSave.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;

                // 2. استدعاء الدالة لجلب الرقم الجديد
                BL.CLS_ACCOUNTS accBusiness = new BL.CLS_ACCOUNTS();
                DataTable dtMax = accBusiness.GetMaxAccountIDForLevelOne();

                int nextID = 1; // القيمة الافتراضية إذا كانت قاعدة البيانات فارغة تماماً من المستوى الأول

                if (dtMax.Rows.Count > 0 && dtMax.Rows[0]["MaxID"] != DBNull.Value)
                {
                    // جلب أكبر رقم وزيادته بمقدار 1
                    int maxID = Convert.ToInt32(dtMax.Rows[0]["MaxID"]);
                    nextID = maxID +1;
                }

                // 3. وضع الرقم الجديد في التكست بوكس الخاص برقم الحساب
                txtAccountID.Text = nextID.ToString();

                // 4. ضبط الراديو بوتن ليكون "رئيسي" واختيار الحساب الختامي المناسب افتراضياً
                rbMain.Checked = true; // لأن حسابات المستوى الأول دائماً رئيسية
                rbSub.Checked = false;

                // توجيه التركيز مباشرة إلى اسم الحساب ليدخله المستخدم فوراً
                txtAccountName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تهيئة حساب جديد: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}









