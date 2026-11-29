namespace project_management_sales_sys.PL
{
    partial class FRM_ISSUE_MAIN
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
            groupBox1 = new GroupBox();
            DestenationIsuueComboBox = new ComboBox();
            label7 = new Label();
            IssueTypeCombobox = new ComboBox();
            btn_Add_toDataGrid = new FontAwesome.Sharp.IconButton();
            txt_ISSUE_ID = new TextBox();
            label1 = new Label();
            label4 = new Label();
            Date_Of_Issue = new DateTimePicker();
            txt_Notes = new TextBox();
            label2 = new Label();
            label3 = new Label();
            groupBox2 = new GroupBox();
            label10 = new Label();
            CURRENT_IN_STOCK = new TextBox();
            txt_Barcode_Search = new TextBox();
            label9 = new Label();
            txt_Quintity = new TextBox();
            dgVeiwIsuues = new DataGridView();
            label6 = new Label();
            label8 = new Label();
            Unit_ItemComboBox = new ComboBox();
            label5 = new Label();
            ItemComboBox = new ComboBox();
            btn_close = new FontAwesome.Sharp.IconButton();
            btnClear = new FontAwesome.Sharp.IconButton();
            btn_instructions = new FontAwesome.Sharp.IconButton();
            btn_search = new FontAwesome.Sharp.IconButton();
            btn_save = new FontAwesome.Sharp.IconButton();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgVeiwIsuues).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(DestenationIsuueComboBox);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(IssueTypeCombobox);
            groupBox1.Controls.Add(btn_Add_toDataGrid);
            groupBox1.Controls.Add(txt_ISSUE_ID);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Date_Of_Issue);
            groupBox1.Controls.Add(txt_Notes);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(15, 91);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 180);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "بيانات اساسية";
            // 
            // DestenationIsuueComboBox
            // 
            DestenationIsuueComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DestenationIsuueComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DestenationIsuueComboBox.FormattingEnabled = true;
            DestenationIsuueComboBox.Location = new Point(73, 80);
            DestenationIsuueComboBox.Name = "DestenationIsuueComboBox";
            DestenationIsuueComboBox.Size = new Size(190, 33);
            DestenationIsuueComboBox.TabIndex = 11;
            DestenationIsuueComboBox.SelectedIndexChanged += DestenationIsuueComboBox_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(269, 83);
            label7.Name = "label7";
            label7.Size = new Size(103, 25);
            label7.TabIndex = 10;
            label7.Text = "جهة الصرف:";
            // 
            // IssueTypeCombobox
            // 
            IssueTypeCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IssueTypeCombobox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            IssueTypeCombobox.AutoCompleteSource = AutoCompleteSource.ListItems;
            IssueTypeCombobox.FormattingEnabled = true;
            IssueTypeCombobox.Location = new Point(378, 80);
            IssueTypeCombobox.Name = "IssueTypeCombobox";
            IssueTypeCombobox.Size = new Size(150, 33);
            IssueTypeCombobox.TabIndex = 9;
            IssueTypeCombobox.SelectedIndexChanged += IssueTypeCombobox_SelectedIndexChanged;
            // 
            // btn_Add_toDataGrid
            // 
            btn_Add_toDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_Add_toDataGrid.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btn_Add_toDataGrid.IconColor = Color.RoyalBlue;
            btn_Add_toDataGrid.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Add_toDataGrid.IconSize = 35;
            btn_Add_toDataGrid.ImageAlign = ContentAlignment.TopCenter;
            btn_Add_toDataGrid.Location = new Point(17, 74);
            btn_Add_toDataGrid.Name = "btn_Add_toDataGrid";
            btn_Add_toDataGrid.Size = new Size(36, 36);
            btn_Add_toDataGrid.TabIndex = 8;
            btn_Add_toDataGrid.UseVisualStyleBackColor = true;
            btn_Add_toDataGrid.Click += btn_Add_toDataGrid_Click;
            // 
            // txt_ISSUE_ID
            // 
            txt_ISSUE_ID.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txt_ISSUE_ID.Location = new Point(654, 39);
            txt_ISSUE_ID.Name = "txt_ISSUE_ID";
            txt_ISSUE_ID.ReadOnly = true;
            txt_ISSUE_ID.Size = new Size(150, 31);
            txt_ISSUE_ID.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(820, 39);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 1;
            label1.Text = "رقـــــم السند:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(534, 85);
            label4.Name = "label4";
            label4.Size = new Size(100, 25);
            label4.TabIndex = 6;
            label4.Text = "نوع الصرف:";
            // 
            // Date_Of_Issue
            // 
            Date_Of_Issue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Date_Of_Issue.Format = DateTimePickerFormat.Short;
            Date_Of_Issue.Location = new Point(654, 85);
            Date_Of_Issue.Name = "Date_Of_Issue";
            Date_Of_Issue.Size = new Size(150, 31);
            Date_Of_Issue.TabIndex = 2;
            // 
            // txt_Notes
            // 
            txt_Notes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txt_Notes.Location = new Point(17, 127);
            txt_Notes.MaxLength = 120;
            txt_Notes.Name = "txt_Notes";
            txt_Notes.Size = new Size(787, 31);
            txt_Notes.TabIndex = 5;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(823, 80);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 3;
            label2.Text = "تاريخ السند:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(829, 130);
            label3.Name = "label3";
            label3.Size = new Size(95, 25);
            label3.TabIndex = 4;
            label3.Text = "ملاحـــظــــة:";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(CURRENT_IN_STOCK);
            groupBox2.Controls.Add(txt_Barcode_Search);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txt_Quintity);
            groupBox2.Controls.Add(dgVeiwIsuues);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(Unit_ItemComboBox);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(ItemComboBox);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(15, 277);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(953, 416);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "بيانات الاصناف";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Location = new Point(411, 90);
            label10.Name = "label10";
            label10.Size = new Size(213, 25);
            label10.TabIndex = 52;
            label10.Text = "الكمية المتاحة في المخزن: ";
            // 
            // CURRENT_IN_STOCK
            // 
            CURRENT_IN_STOCK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CURRENT_IN_STOCK.Location = new Point(255, 90);
            CURRENT_IN_STOCK.Name = "CURRENT_IN_STOCK";
            CURRENT_IN_STOCK.ReadOnly = true;
            CURRENT_IN_STOCK.Size = new Size(150, 31);
            CURRENT_IN_STOCK.TabIndex = 51;
            // 
            // txt_Barcode_Search
            // 
            txt_Barcode_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txt_Barcode_Search.Location = new Point(665, 40);
            txt_Barcode_Search.Name = "txt_Barcode_Search";
            txt_Barcode_Search.Size = new Size(150, 31);
            txt_Barcode_Search.TabIndex = 50;
            txt_Barcode_Search.KeyDown += txt_Barcode_Search_KeyDown;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(835, 46);
            label9.Name = "label9";
            label9.Size = new Size(82, 25);
            label9.TabIndex = 49;
            label9.Text = "باركـــــــود:";
            // 
            // txt_Quintity
            // 
            txt_Quintity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txt_Quintity.Location = new Point(665, 87);
            txt_Quintity.Name = "txt_Quintity";
            txt_Quintity.Size = new Size(150, 31);
            txt_Quintity.TabIndex = 48;
            // 
            // dgVeiwIsuues
            // 
            dgVeiwIsuues.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgVeiwIsuues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgVeiwIsuues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgVeiwIsuues.Location = new Point(6, 133);
            dgVeiwIsuues.Name = "dgVeiwIsuues";
            dgVeiwIsuues.RowHeadersWidth = 62;
            dgVeiwIsuues.Size = new Size(930, 265);
            dgVeiwIsuues.TabIndex = 0;
            dgVeiwIsuues.CellContentClick += dgVeiwIsuues_CellContentClick;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(235, 43);
            label6.Name = "label6";
            label6.Size = new Size(66, 25);
            label6.TabIndex = 44;
            label6.Text = "الوحدة:";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(829, 96);
            label8.Name = "label8";
            label8.Size = new Size(96, 25);
            label8.TabIndex = 47;
            label8.Text = "الكميـــــــــــة:";
            // 
            // Unit_ItemComboBox
            // 
            Unit_ItemComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Unit_ItemComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            Unit_ItemComboBox.FormattingEnabled = true;
            Unit_ItemComboBox.Location = new Point(59, 40);
            Unit_ItemComboBox.Name = "Unit_ItemComboBox";
            Unit_ItemComboBox.Size = new Size(150, 33);
            Unit_ItemComboBox.TabIndex = 43;
            Unit_ItemComboBox.SelectedIndexChanged += Unit_ItemComboBox_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(525, 46);
            label5.Name = "label5";
            label5.Size = new Size(109, 25);
            label5.TabIndex = 42;
            label5.Text = "الصـــــــــنــــف:";
            // 
            // ItemComboBox
            // 
            ItemComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ItemComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            ItemComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            ItemComboBox.FormattingEnabled = true;
            ItemComboBox.IntegralHeight = false;
            ItemComboBox.Location = new Point(359, 40);
            ItemComboBox.Name = "ItemComboBox";
            ItemComboBox.Size = new Size(150, 33);
            ItemComboBox.TabIndex = 41;
            ItemComboBox.SelectedIndexChanged += ItemComboBox_SelectedIndexChanged;
            // 
            // btn_close
            // 
            btn_close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_close.BackColor = SystemColors.Control;
            btn_close.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            btn_close.IconColor = Color.Crimson;
            btn_close.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_close.IconSize = 32;
            btn_close.ImageAlign = ContentAlignment.BottomRight;
            btn_close.Location = new Point(973, 498);
            btn_close.Margin = new Padding(2);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(112, 49);
            btn_close.TabIndex = 45;
            btn_close.Text = "إغلاق";
            btn_close.UseVisualStyleBackColor = false;
            btn_close.Click += btn_close_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = SystemColors.Control;
            btnClear.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnClear.IconColor = Color.FromArgb(255, 128, 0);
            btnClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClear.IconSize = 32;
            btnClear.ImageAlign = ContentAlignment.BottomRight;
            btnClear.Location = new Point(973, 112);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 49);
            btnClear.TabIndex = 44;
            btnClear.Text = "جديد";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btn_instructions
            // 
            btn_instructions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_instructions.BackColor = SystemColors.Control;
            btn_instructions.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            btn_instructions.IconColor = Color.RoyalBlue;
            btn_instructions.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_instructions.IconSize = 32;
            btn_instructions.ImageAlign = ContentAlignment.BottomRight;
            btn_instructions.Location = new Point(973, 306);
            btn_instructions.Margin = new Padding(2);
            btn_instructions.Name = "btn_instructions";
            btn_instructions.Size = new Size(112, 49);
            btn_instructions.TabIndex = 43;
            btn_instructions.Text = "تعليمات";
            btn_instructions.UseVisualStyleBackColor = false;
            // 
            // btn_search
            // 
            btn_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_search.BackColor = SystemColors.Control;
            btn_search.IconChar = FontAwesome.Sharp.IconChar.Search;
            btn_search.IconColor = Color.LimeGreen;
            btn_search.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_search.IconSize = 32;
            btn_search.ImageAlign = ContentAlignment.BottomRight;
            btn_search.Location = new Point(973, 233);
            btn_search.Margin = new Padding(2);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(112, 49);
            btn_search.TabIndex = 42;
            btn_search.Text = "بحث";
            btn_search.UseVisualStyleBackColor = false;
            btn_search.Click += btn_search_Click;
            // 
            // btn_save
            // 
            btn_save.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_save.BackColor = SystemColors.Control;
            btn_save.IconChar = FontAwesome.Sharp.IconChar.Save;
            btn_save.IconColor = Color.RoyalBlue;
            btn_save.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_save.IconSize = 32;
            btn_save.ImageAlign = ContentAlignment.BottomRight;
            btn_save.Location = new Point(973, 170);
            btn_save.Margin = new Padding(2);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(112, 49);
            btn_save.TabIndex = 41;
            btn_save.Text = "حفظ";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // FRM_ISSUE_MAIN
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 237, 249);
            ClientSize = new Size(1103, 695);
            Controls.Add(btn_close);
            Controls.Add(btnClear);
            Controls.Add(btn_instructions);
            Controls.Add(btn_search);
            Controls.Add(btn_save);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FRM_ISSUE_MAIN";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "شاشة سند صرف من المخزن";
            Load += FRM_ISSUE_MAIN_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgVeiwIsuues).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private FontAwesome.Sharp.IconButton btn_Add_toDataGrid;
        private TextBox txt_ISSUE_ID;
        private Label label1;
        private Label label4;
        private DateTimePicker Date_Of_Issue;
        private TextBox txt_Notes;
        private Label label2;
        private Label label3;
        private GroupBox groupBox2;
        private TextBox txt_Barcode_Search;
        private Label label9;
        private TextBox txt_Quintity;
        private DataGridView dgVeiwIsuues;
        private Label label6;
        private Label label8;
        private ComboBox Unit_ItemComboBox;
        private Label label5;
        private ComboBox ItemComboBox;
        private FontAwesome.Sharp.IconButton btn_close;
        public FontAwesome.Sharp.IconButton btnClear;
        private FontAwesome.Sharp.IconButton btn_instructions;
        private FontAwesome.Sharp.IconButton btn_search;
        public FontAwesome.Sharp.IconButton btn_save;
        private ComboBox DestenationIsuueComboBox;
        private Label label7;
        private ComboBox IssueTypeCombobox;
        private Label label10;
        private TextBox CURRENT_IN_STOCK;
    }
}