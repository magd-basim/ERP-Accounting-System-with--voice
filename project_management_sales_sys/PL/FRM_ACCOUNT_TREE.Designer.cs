namespace project_management_sales_sys.PL
{
    partial class FRM_ACCOUNT_TREE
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            tvAccounts = new TreeView();
            cmsTreeMenu = new ContextMenuStrip(components);
            إضافةحسابفرعيToolStripMenuItem = new ToolStripMenuItem();
            تعديلالحسابالحاليToolStripMenuItem = new ToolStripMenuItem();
            حذفالحسابToolStripMenuItem = new ToolStripMenuItem();
            اضافةحسابرئيسيجديدToolStripMenuItem = new ToolStripMenuItem();
            btnNew = new FontAwesome.Sharp.IconButton();
            btnClose = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            btnUpdate = new FontAwesome.Sharp.IconButton();
            btnSave = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            chkIsActive = new MaterialSkin.Controls.MaterialCheckbox();
            cbFinalAccount = new MaterialSkin.Controls.MaterialComboBox();
            rbSub = new MaterialSkin.Controls.MaterialRadioButton();
            rbMain = new MaterialSkin.Controls.MaterialRadioButton();
            txtParentID = new MaterialSkin.Controls.MaterialTextBox();
            materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            txtAccountName = new MaterialSkin.Controls.MaterialTextBox();
            materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            txtAccountID = new MaterialSkin.Controls.MaterialTextBox();
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            cmsTreeMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(4, 80);
            splitContainer1.Margin = new Padding(4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tvAccounts);
            splitContainer1.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnNew);
            splitContainer1.Panel2.Controls.Add(btnClose);
            splitContainer1.Panel2.Controls.Add(btnDelete);
            splitContainer1.Panel2.Controls.Add(btnUpdate);
            splitContainer1.Panel2.Controls.Add(btnSave);
            splitContainer1.Panel2.Controls.Add(panel1);
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer1.Size = new Size(1304, 728);
            splitContainer1.SplitterDistance = 436;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // tvAccounts
            // 
            tvAccounts.ContextMenuStrip = cmsTreeMenu;
            tvAccounts.Dock = DockStyle.Fill;
            tvAccounts.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tvAccounts.HotTracking = true;
            tvAccounts.Location = new Point(0, 0);
            tvAccounts.Margin = new Padding(4);
            tvAccounts.Name = "tvAccounts";
            tvAccounts.RightToLeftLayout = true;
            tvAccounts.Size = new Size(436, 728);
            tvAccounts.TabIndex = 0;
            tvAccounts.AfterSelect += tvAccounts_AfterSelect;
            tvAccounts.NodeMouseClick += tvAccounts_NodeMouseClick;
            // 
            // cmsTreeMenu
            // 
            cmsTreeMenu.ImageScalingSize = new Size(20, 20);
            cmsTreeMenu.Items.AddRange(new ToolStripItem[] { إضافةحسابفرعيToolStripMenuItem, تعديلالحسابالحاليToolStripMenuItem, حذفالحسابToolStripMenuItem, اضافةحسابرئيسيجديدToolStripMenuItem });
            cmsTreeMenu.Name = "cmsTreeMenu";
            cmsTreeMenu.RightToLeft = RightToLeft.Yes;
            cmsTreeMenu.Size = new Size(273, 132);
            cmsTreeMenu.Opening += cmsTreeMenu_Opening;
            // 
            // إضافةحسابفرعيToolStripMenuItem
            // 
            إضافةحسابفرعيToolStripMenuItem.Name = "إضافةحسابفرعيToolStripMenuItem";
            إضافةحسابفرعيToolStripMenuItem.Size = new Size(272, 32);
            إضافةحسابفرعيToolStripMenuItem.Text = "إضافة حساب فرعي";
            إضافةحسابفرعيToolStripMenuItem.Click += إضافةحسابفرعيToolStripMenuItem_Click;
            // 
            // تعديلالحسابالحاليToolStripMenuItem
            // 
            تعديلالحسابالحاليToolStripMenuItem.Name = "تعديلالحسابالحاليToolStripMenuItem";
            تعديلالحسابالحاليToolStripMenuItem.Size = new Size(272, 32);
            تعديلالحسابالحاليToolStripMenuItem.Text = "تعديل الحساب الحالي";
            تعديلالحسابالحاليToolStripMenuItem.Click += تعديلالحسابالحاليToolStripMenuItem_Click;
            // 
            // حذفالحسابToolStripMenuItem
            // 
            حذفالحسابToolStripMenuItem.Name = "حذفالحسابToolStripMenuItem";
            حذفالحسابToolStripMenuItem.Size = new Size(272, 32);
            حذفالحسابToolStripMenuItem.Text = "حذف الحساب";
            حذفالحسابToolStripMenuItem.Click += حذفالحسابToolStripMenuItem_Click;
            // 
            // اضافةحسابرئيسيجديدToolStripMenuItem
            // 
            اضافةحسابرئيسيجديدToolStripMenuItem.Name = "اضافةحسابرئيسيجديدToolStripMenuItem";
            اضافةحسابرئيسيجديدToolStripMenuItem.Size = new Size(272, 32);
            اضافةحسابرئيسيجديدToolStripMenuItem.Text = "اضافة حساب رئيسي جديد";
            اضافةحسابرئيسيجديدToolStripMenuItem.Click += اضافةحسابرئيسيجديدToolStripMenuItem_Click;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNew.BackColor = SystemColors.Control;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 9F);
            btnNew.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnNew.IconColor = Color.FromArgb(0, 192, 0);
            btnNew.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnNew.IconSize = 32;
            btnNew.Location = new Point(694, 538);
            btnNew.Margin = new Padding(4);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(152, 41);
            btnNew.TabIndex = 33;
            btnNew.Text = "جديد  F2";
            btnNew.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.Control;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnClose.IconColor = Color.Red;
            btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClose.IconSize = 32;
            btnClose.Location = new Point(18, 539);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(156, 41);
            btnClose.TabIndex = 32;
            btnClose.Text = "خروج";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.Control;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F);
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            btnDelete.IconColor = Color.Blue;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 28;
            btnDelete.Location = new Point(188, 539);
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 41);
            btnDelete.TabIndex = 31;
            btnDelete.Text = "حذف    F6";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F);
            btnUpdate.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnUpdate.IconColor = Color.Blue;
            btnUpdate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnUpdate.IconSize = 32;
            btnUpdate.Location = new Point(364, 539);
            btnUpdate.Margin = new Padding(4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(154, 41);
            btnUpdate.TabIndex = 29;
            btnUpdate.Text = "تعديل    F4";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.Control;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F);
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = Color.Blue;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 32;
            btnSave.Location = new Point(525, 539);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 41);
            btnSave.TabIndex = 21;
            btnSave.Text = "حفظ   F3 ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 640);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(863, 88);
            panel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkIsActive);
            groupBox1.Controls.Add(cbFinalAccount);
            groupBox1.Controls.Add(rbSub);
            groupBox1.Controls.Add(rbMain);
            groupBox1.Controls.Add(txtParentID);
            groupBox1.Controls.Add(materialLabel6);
            groupBox1.Controls.Add(materialLabel5);
            groupBox1.Controls.Add(materialLabel4);
            groupBox1.Controls.Add(txtAccountName);
            groupBox1.Controls.Add(materialLabel2);
            groupBox1.Controls.Add(txtAccountID);
            groupBox1.Controls.Add(materialLabel1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(863, 500);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "بيانات وتفاصيل الحسابات";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Depth = 0;
            chkIsActive.Location = new Point(609, 426);
            chkIsActive.Margin = new Padding(0);
            chkIsActive.MouseLocation = new Point(-1, -1);
            chkIsActive.MouseState = MaterialSkin.MouseState.HOVER;
            chkIsActive.Name = "chkIsActive";
            chkIsActive.ReadOnly = false;
            chkIsActive.Ripple = true;
            chkIsActive.Size = new Size(152, 37);
            chkIsActive.TabIndex = 15;
            chkIsActive.Text = ":الحساب نشط ويقبل العمليات";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // cbFinalAccount
            // 
            cbFinalAccount.AutoResize = false;
            cbFinalAccount.BackColor = Color.FromArgb(255, 255, 255);
            cbFinalAccount.Depth = 0;
            cbFinalAccount.DrawMode = DrawMode.OwnerDrawVariable;
            cbFinalAccount.DropDownHeight = 174;
            cbFinalAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFinalAccount.DropDownWidth = 121;
            cbFinalAccount.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbFinalAccount.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbFinalAccount.FormattingEnabled = true;
            cbFinalAccount.IntegralHeight = false;
            cbFinalAccount.ItemHeight = 43;
            cbFinalAccount.Items.AddRange(new object[] { "ميزانية عمومية", "قائمة دخل (ارباح وخسائر)" });
            cbFinalAccount.Location = new Point(370, 345);
            cbFinalAccount.Margin = new Padding(4);
            cbFinalAccount.MaxDropDownItems = 4;
            cbFinalAccount.MouseState = MaterialSkin.MouseState.OUT;
            cbFinalAccount.Name = "cbFinalAccount";
            cbFinalAccount.Size = new Size(332, 49);
            cbFinalAccount.StartIndex = 0;
            cbFinalAccount.TabIndex = 14;
            // 
            // rbSub
            // 
            rbSub.AutoSize = true;
            rbSub.Depth = 0;
            rbSub.Location = new Point(392, 269);
            rbSub.Margin = new Padding(0);
            rbSub.MouseLocation = new Point(-1, -1);
            rbSub.MouseState = MaterialSkin.MouseState.HOVER;
            rbSub.Name = "rbSub";
            rbSub.Ripple = true;
            rbSub.Size = new Size(58, 37);
            rbSub.TabIndex = 13;
            rbSub.TabStop = true;
            rbSub.Text = "فرعي";
            rbSub.UseVisualStyleBackColor = true;
            // 
            // rbMain
            // 
            rbMain.AutoSize = true;
            rbMain.Depth = 0;
            rbMain.Location = new Point(586, 269);
            rbMain.Margin = new Padding(0);
            rbMain.MouseLocation = new Point(-1, -1);
            rbMain.MouseState = MaterialSkin.MouseState.HOVER;
            rbMain.Name = "rbMain";
            rbMain.Ripple = true;
            rbMain.Size = new Size(61, 37);
            rbMain.TabIndex = 12;
            rbMain.TabStop = true;
            rbMain.Text = "رئيسي";
            rbMain.UseVisualStyleBackColor = true;
            // 
            // txtParentID
            // 
            txtParentID.AnimateReadOnly = false;
            txtParentID.BorderStyle = BorderStyle.None;
            txtParentID.Depth = 0;
            txtParentID.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtParentID.LeadingIcon = null;
            txtParentID.Location = new Point(370, 182);
            txtParentID.Margin = new Padding(4);
            txtParentID.MaxLength = 50;
            txtParentID.MouseState = MaterialSkin.MouseState.OUT;
            txtParentID.Multiline = false;
            txtParentID.Name = "txtParentID";
            txtParentID.ReadOnly = true;
            txtParentID.Size = new Size(332, 50);
            txtParentID.TabIndex = 8;
            txtParentID.Text = "";
            txtParentID.TrailingIcon = null;
            // 
            // materialLabel6
            // 
            materialLabel6.AutoSize = true;
            materialLabel6.Depth = 0;
            materialLabel6.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel6.Location = new Point(710, 221);
            materialLabel6.Margin = new Padding(4, 0, 4, 0);
            materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel6.Name = "materialLabel6";
            materialLabel6.Size = new Size(99, 19);
            materialLabel6.TabIndex = 7;
            materialLabel6.Text = ":الحساب الرئيسي(الأب)";
            // 
            // materialLabel5
            // 
            materialLabel5.AutoSize = true;
            materialLabel5.Depth = 0;
            materialLabel5.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel5.Location = new Point(710, 282);
            materialLabel5.Margin = new Padding(4, 0, 4, 0);
            materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel5.Name = "materialLabel5";
            materialLabel5.Size = new Size(55, 19);
            materialLabel5.TabIndex = 6;
            materialLabel5.Text = ":نوع الحساب";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(710, 361);
            materialLabel4.Margin = new Padding(4, 0, 4, 0);
            materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(71, 19);
            materialLabel4.TabIndex = 5;
            materialLabel4.Text = ":الحساب الختامي";
            // 
            // txtAccountName
            // 
            txtAccountName.AnimateReadOnly = false;
            txtAccountName.BorderStyle = BorderStyle.None;
            txtAccountName.Depth = 0;
            txtAccountName.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtAccountName.LeadingIcon = null;
            txtAccountName.Location = new Point(370, 111);
            txtAccountName.Margin = new Padding(4);
            txtAccountName.MaxLength = 50;
            txtAccountName.MouseState = MaterialSkin.MouseState.OUT;
            txtAccountName.Multiline = false;
            txtAccountName.Name = "txtAccountName";
            txtAccountName.Size = new Size(332, 50);
            txtAccountName.TabIndex = 3;
            txtAccountName.Text = "";
            txtAccountName.TrailingIcon = null;
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(710, 150);
            materialLabel2.Margin = new Padding(4, 0, 4, 0);
            materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(54, 19);
            materialLabel2.TabIndex = 2;
            materialLabel2.Text = ":اسم الحساب";
            // 
            // txtAccountID
            // 
            txtAccountID.AnimateReadOnly = false;
            txtAccountID.BorderStyle = BorderStyle.None;
            txtAccountID.Depth = 0;
            txtAccountID.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtAccountID.LeadingIcon = null;
            txtAccountID.Location = new Point(370, 41);
            txtAccountID.Margin = new Padding(4);
            txtAccountID.MaxLength = 50;
            txtAccountID.MouseState = MaterialSkin.MouseState.OUT;
            txtAccountID.Multiline = false;
            txtAccountID.Name = "txtAccountID";
            txtAccountID.ReadOnly = true;
            txtAccountID.Size = new Size(332, 50);
            txtAccountID.TabIndex = 1;
            txtAccountID.Text = "";
            txtAccountID.TrailingIcon = null;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(710, 80);
            materialLabel1.Margin = new Padding(4, 0, 4, 0);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(53, 19);
            materialLabel1.TabIndex = 0;
            materialLabel1.Text = ":رقم الحساب";
            materialLabel1.Click += materialLabel1_Click;
            // 
            // FRM_ACCOUNT_TREE
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1312, 812);
            Controls.Add(splitContainer1);
            KeyPreview = true;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FRM_ACCOUNT_TREE";
            Padding = new Padding(4, 80, 4, 4);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "دليل الحسابات الشجري";
            Load += FRM_ACCOUNT_TREE_Load;
            KeyDown += FRM_ACCOUNT_TREE_KeyDown;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            cmsTreeMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView tvAccounts;
        private ContextMenuStrip cmsTreeMenu;
        private ToolStripMenuItem إضافةحسابفرعيToolStripMenuItem;
        private ToolStripMenuItem تعديلالحسابالحاليToolStripMenuItem;
        private ToolStripMenuItem حذفالحسابToolStripMenuItem;
        private GroupBox groupBox1;
        private MaterialSkin.Controls.MaterialTextBox txtAccountID;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialTextBox txtAccountName;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialTextBox txtParentID;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialRadioButton rbMain;
        private MaterialSkin.Controls.MaterialCheckbox chkIsActive;
        private MaterialSkin.Controls.MaterialComboBox cbFinalAccount;
        private MaterialSkin.Controls.MaterialRadioButton rbSub;
        private Panel panel1;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnUpdate;
        private FontAwesome.Sharp.IconButton btnDelete;
        private FontAwesome.Sharp.IconButton btnClose;
        private ToolStripMenuItem اضافةحسابرئيسيجديدToolStripMenuItem;
        private FontAwesome.Sharp.IconButton btnNew;
    }
}