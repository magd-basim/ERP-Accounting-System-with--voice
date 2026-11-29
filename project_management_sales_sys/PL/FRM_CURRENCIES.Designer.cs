namespace project_management_sales_sys.PL
{
    partial class FRM_CURRENCIES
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
            txtCurrencyName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            chkIsBaseCurrency = new MaterialSkin.Controls.MaterialCheckbox();
            txtExchangeRate = new TextBox();
            dgvCurrencies = new DataGridView();
            btnAdd = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            btnDelete = new FontAwesome.Sharp.IconButton();
            groupBox2 = new GroupBox();
            IbtnExit = new FontAwesome.Sharp.IconButton();
            btnClear = new FontAwesome.Sharp.IconButton();
            txtCurrencySymbol = new TextBox();
            label3 = new Label();
            txtMinorUnit = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtUpdateDate = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvCurrencies).BeginInit();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtCurrencyName
            // 
            txtCurrencyName.Location = new Point(794, 32);
            txtCurrencyName.Margin = new Padding(2);
            txtCurrencyName.Name = "txtCurrencyName";
            txtCurrencyName.Size = new Size(226, 31);
            txtCurrencyName.TabIndex = 15;
            txtCurrencyName.KeyDown += txtCurrencyName_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(1024, 34);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(75, 23);
            label1.TabIndex = 14;
            label1.Text = "اسم العملة:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(644, 40);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(94, 23);
            label2.TabIndex = 16;
            label2.Text = "سعر الصرف:";
            // 
            // chkIsBaseCurrency
            // 
            chkIsBaseCurrency.AutoSize = true;
            chkIsBaseCurrency.Depth = 0;
            chkIsBaseCurrency.Location = new Point(98, 108);
            chkIsBaseCurrency.Margin = new Padding(0);
            chkIsBaseCurrency.MouseLocation = new Point(-1, -1);
            chkIsBaseCurrency.MouseState = MaterialSkin.MouseState.HOVER;
            chkIsBaseCurrency.Name = "chkIsBaseCurrency";
            chkIsBaseCurrency.ReadOnly = false;
            chkIsBaseCurrency.Ripple = true;
            chkIsBaseCurrency.Size = new Size(143, 37);
            chkIsBaseCurrency.TabIndex = 18;
            chkIsBaseCurrency.Text = "أعتماد كعملة أساسية للنظام";
            chkIsBaseCurrency.UseVisualStyleBackColor = true;
            chkIsBaseCurrency.CheckedChanged += chkIsBaseCurrency_CheckedChanged;
            // 
            // txtExchangeRate
            // 
            txtExchangeRate.Location = new Point(389, 34);
            txtExchangeRate.Margin = new Padding(2);
            txtExchangeRate.Name = "txtExchangeRate";
            txtExchangeRate.Size = new Size(251, 31);
            txtExchangeRate.TabIndex = 17;
            txtExchangeRate.KeyDown += txtExchangeRate_KeyDown;
            txtExchangeRate.KeyPress += txtExchangeRate_KeyPress;
            // 
            // dgvCurrencies
            // 
            dgvCurrencies.AllowUserToAddRows = false;
            dgvCurrencies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCurrencies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCurrencies.Dock = DockStyle.Fill;
            dgvCurrencies.Location = new Point(0, 0);
            dgvCurrencies.MultiSelect = false;
            dgvCurrencies.Name = "dgvCurrencies";
            dgvCurrencies.ReadOnly = true;
            dgvCurrencies.RowHeadersWidth = 51;
            dgvCurrencies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCurrencies.Size = new Size(957, 289);
            dgvCurrencies.TabIndex = 19;
            dgvCurrencies.SelectionChanged += dgvCurrencies_SelectionChanged;
            dgvCurrencies.DoubleClick += dgvCurrencies_DoubleClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightBlue;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Times New Roman", 13.8F);
            btnAdd.IconChar = FontAwesome.Sharp.IconChar.Add;
            btnAdd.IconColor = Color.Black;
            btnAdd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAdd.IconSize = 40;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(13, 30);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(173, 49);
            btnAdd.TabIndex = 53;
            btnAdd.Text = "إضافة F1";
            btnAdd.TextAlign = ContentAlignment.MiddleLeft;
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.SteelBlue;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Times New Roman", 13.8F);
            btnEdit.ForeColor = Color.Crimson;
            btnEdit.IconChar = FontAwesome.Sharp.IconChar.MoneyBillWheat;
            btnEdit.IconColor = Color.DarkOliveGreen;
            btnEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEdit.IconSize = 38;
            btnEdit.ImageAlign = ContentAlignment.MiddleLeft;
            btnEdit.Location = new Point(12, 138);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(173, 40);
            btnEdit.TabIndex = 51;
            btnEdit.Text = "تعديل  F3";
            btnEdit.TextAlign = ContentAlignment.MiddleLeft;
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightBlue;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.IconChar = FontAwesome.Sharp.IconChar.DeleteLeft;
            btnDelete.IconColor = Color.DarkOliveGreen;
            btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDelete.IconSize = 38;
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(13, 184);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(174, 48);
            btnDelete.TabIndex = 52;
            btnDelete.Text = "حذف  F6";
            btnDelete.TextAlign = ContentAlignment.MiddleLeft;
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.InactiveCaption;
            groupBox2.Controls.Add(IbtnExit);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Controls.Add(btnEdit);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.ForeColor = Color.Crimson;
            groupBox2.Location = new Point(969, 237);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(203, 289);
            groupBox2.TabIndex = 52;
            groupBox2.TabStop = false;
            groupBox2.Text = "الاجراءات";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // IbtnExit
            // 
            IbtnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            IbtnExit.BackColor = SystemColors.Control;
            IbtnExit.FlatStyle = FlatStyle.Flat;
            IbtnExit.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IbtnExit.IconChar = FontAwesome.Sharp.IconChar.Close;
            IbtnExit.IconColor = Color.Red;
            IbtnExit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnExit.IconSize = 32;
            IbtnExit.Location = new Point(13, 238);
            IbtnExit.Name = "IbtnExit";
            IbtnExit.Size = new Size(173, 39);
            IbtnExit.TabIndex = 55;
            IbtnExit.Text = "خروج  F9";
            IbtnExit.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnExit.UseVisualStyleBackColor = false;
            IbtnExit.Click += IbtnExit_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.ButtonHighlight;
            btnClear.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Crimson;
            btnClear.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnClear.IconColor = Color.RoyalBlue;
            btnClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClear.IconSize = 32;
            btnClear.ImageAlign = ContentAlignment.MiddleLeft;
            btnClear.Location = new Point(13, 84);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(173, 44);
            btnClear.TabIndex = 54;
            btnClear.Text = "جديد  F2";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtCurrencySymbol
            // 
            txtCurrencySymbol.Location = new Point(794, 114);
            txtCurrencySymbol.Margin = new Padding(2);
            txtCurrencySymbol.Name = "txtCurrencySymbol";
            txtCurrencySymbol.Size = new Size(226, 31);
            txtCurrencySymbol.TabIndex = 54;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(1024, 122);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(79, 23);
            label3.TabIndex = 53;
            label3.Text = "رمز العملة:";
            // 
            // txtMinorUnit
            // 
            txtMinorUnit.Location = new Point(24, 36);
            txtMinorUnit.Margin = new Padding(2);
            txtMinorUnit.Name = "txtMinorUnit";
            txtMinorUnit.Size = new Size(254, 31);
            txtMinorUnit.TabIndex = 56;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(282, 40);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(82, 23);
            label4.TabIndex = 55;
            label4.Text = "اصغر جزء:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(644, 122);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(127, 23);
            label5.TabIndex = 57;
            label5.Text = "تاريخ تحديث العملة:";
            // 
            // txtUpdateDate
            // 
            txtUpdateDate.Location = new Point(389, 114);
            txtUpdateDate.Margin = new Padding(2);
            txtUpdateDate.Name = "txtUpdateDate";
            txtUpdateDate.Size = new Size(251, 31);
            txtUpdateDate.TabIndex = 58;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtCurrencyName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtMinorUnit);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtUpdateDate);
            panel1.Controls.Add(txtCurrencySymbol);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(chkIsBaseCurrency);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtExchangeRate);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(6, 67);
            panel1.Name = "panel1";
            panel1.Size = new Size(1157, 164);
            panel1.TabIndex = 59;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvCurrencies);
            panel2.Location = new Point(6, 237);
            panel2.Name = "panel2";
            panel2.Size = new Size(957, 289);
            panel2.TabIndex = 60;
            // 
            // FRM_CURRENCIES
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1169, 535);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FRM_CURRENCIES";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "ادارة العملات واسعار الصرف";
            Load += FRM_CURRENCIES_Load;
            KeyDown += FRM_CURRENCIES_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvCurrencies).EndInit();
            groupBox2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public TextBox txtCurrencyName;
        private Label label1;
        private Label label2;
        private MaterialSkin.Controls.MaterialCheckbox chkIsBaseCurrency;
        public TextBox txtExchangeRate;
        private DataGridView dgvCurrencies;
        private FontAwesome.Sharp.IconButton btnAdd;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnDelete;
        private GroupBox groupBox2;
        private FontAwesome.Sharp.IconButton btnClear;
        public TextBox txtCurrencySymbol;
        private Label label3;
        public TextBox txtMinorUnit;
        private Label label4;
        private Label label5;
        public TextBox txtUpdateDate;
        private Panel panel1;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton IbtnExit;
    }
}