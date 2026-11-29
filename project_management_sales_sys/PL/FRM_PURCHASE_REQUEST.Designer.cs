namespace project_management_sales_sys.PL
{
    partial class FRM_PURCHASE_REQUEST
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
            IbtnClose = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            statusStrip1 = new StatusStrip();
            lblUser = new ToolStripStatusLabel();
            lblWarehouse = new ToolStripStatusLabel();
            lblDateTime = new ToolStripStatusLabel();
            lblConnection = new ToolStripStatusLabel();
            panel2 = new Panel();
            IbtnRefresh = new FontAwesome.Sharp.IconButton();
            IbtnPrint = new FontAwesome.Sharp.IconButton();
            IbtnSearch = new FontAwesome.Sharp.IconButton();
            IbtnDelete = new FontAwesome.Sharp.IconButton();
            IbtnEdit = new FontAwesome.Sharp.IconButton();
            IbtnSave = new FontAwesome.Sharp.IconButton();
            IbtnNew = new FontAwesome.Sharp.IconButton();
            panel3 = new Panel();
            panel6 = new Panel();
            panel9 = new Panel();
            dgvDetails = new DataGridView();
            panel8 = new Panel();
            lblLineCount = new Label();
            panel7 = new Panel();
            IbtnAddItem = new FontAwesome.Sharp.IconButton();
            IbtnDeleteItem = new FontAwesome.Sharp.IconButton();
            IbtnClearItems = new FontAwesome.Sharp.IconButton();
            panel5 = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            materialLabel21 = new MaterialSkin.Controls.MaterialLabel();
            tableLayoutPanel3 = new TableLayoutPanel();
            txtAttachment = new TextBox();
            IbtnBrowseAttachment = new FontAwesome.Sharp.IconButton();
            tableLayoutPanel5 = new TableLayoutPanel();
            materialLabel18 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel19 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel20 = new MaterialSkin.Controls.MaterialLabel();
            txtTotalQty = new TextBox();
            txtLineCount = new TextBox();
            dtpExpectedDate = new DateTimePicker();
            panel4 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            txtReason = new TextBox();
            materialLabel9 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel8 = new MaterialSkin.Controls.MaterialLabel();
            rtxtNote = new RichTextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel6 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel7 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            dtpRequestDate = new DateTimePicker();
            txtRequestNo = new TextBox();
            cmbRequester = new ComboBox();
            cmbWarehouse = new ComboBox();
            cmbPriority = new ComboBox();
            cmbStatus = new ComboBox();
            timerStatus = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // IbtnClose
            // 
            IbtnClose.BackColor = Color.White;
            IbtnClose.Dock = DockStyle.Bottom;
            IbtnClose.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnClose.FlatAppearance.BorderSize = 0;
            IbtnClose.Font = new Font("Arial", 12F);
            IbtnClose.IconChar = FontAwesome.Sharp.IconChar.Close;
            IbtnClose.IconColor = Color.Red;
            IbtnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnClose.IconSize = 32;
            IbtnClose.Location = new Point(5, 546);
            IbtnClose.Name = "IbtnClose";
            IbtnClose.Size = new Size(127, 40);
            IbtnClose.TabIndex = 7;
            IbtnClose.Text = "إغلاق";
            IbtnClose.TextAlign = ContentAlignment.MiddleLeft;
            IbtnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnClose.UseVisualStyleBackColor = false;
            IbtnClose.Click += IbtnClose_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(statusStrip1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 657);
            panel1.Name = "panel1";
            panel1.Size = new Size(1194, 40);
            panel1.TabIndex = 8;
            // 
            // statusStrip1
            // 
            statusStrip1.AutoSize = false;
            statusStrip1.BackColor = SystemColors.InactiveCaption;
            statusStrip1.Dock = DockStyle.Fill;
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblUser, lblWarehouse, lblDateTime, lblConnection });
            statusStrip1.Location = new Point(0, 0);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1192, 38);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblUser
            // 
            lblUser.BackColor = SystemColors.InactiveCaption;
            lblUser.Name = "lblUser";
            lblUser.Overflow = ToolStripItemOverflow.Never;
            lblUser.Size = new Size(294, 32);
            lblUser.Spring = true;
            lblUser.Text = "toolStripStatusLabel1";
            // 
            // lblWarehouse
            // 
            lblWarehouse.Name = "lblWarehouse";
            lblWarehouse.Overflow = ToolStripItemOverflow.Never;
            lblWarehouse.Size = new Size(294, 32);
            lblWarehouse.Spring = true;
            lblWarehouse.Text = "toolStripStatusLabel2";
            // 
            // lblDateTime
            // 
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Overflow = ToolStripItemOverflow.Never;
            lblDateTime.Size = new Size(294, 32);
            lblDateTime.Spring = true;
            lblDateTime.Text = "toolStripStatusLabel3";
            // 
            // lblConnection
            // 
            lblConnection.Name = "lblConnection";
            lblConnection.Size = new Size(294, 32);
            lblConnection.Spring = true;
            lblConnection.Text = "toolStripStatusLabel4";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Window;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(IbtnRefresh);
            panel2.Controls.Add(IbtnPrint);
            panel2.Controls.Add(IbtnSearch);
            panel2.Controls.Add(IbtnDelete);
            panel2.Controls.Add(IbtnEdit);
            panel2.Controls.Add(IbtnSave);
            panel2.Controls.Add(IbtnClose);
            panel2.Controls.Add(IbtnNew);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(1058, 64);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(139, 593);
            panel2.TabIndex = 9;
            // 
            // IbtnRefresh
            // 
            IbtnRefresh.BackColor = Color.White;
            IbtnRefresh.Dock = DockStyle.Top;
            IbtnRefresh.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnRefresh.FlatAppearance.BorderSize = 0;
            IbtnRefresh.Font = new Font("Arial", 12F);
            IbtnRefresh.IconChar = FontAwesome.Sharp.IconChar.RotateBack;
            IbtnRefresh.IconColor = Color.Black;
            IbtnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnRefresh.IconSize = 32;
            IbtnRefresh.Location = new Point(5, 245);
            IbtnRefresh.Name = "IbtnRefresh";
            IbtnRefresh.Size = new Size(127, 40);
            IbtnRefresh.TabIndex = 13;
            IbtnRefresh.Text = "تحديث";
            IbtnRefresh.TextAlign = ContentAlignment.MiddleLeft;
            IbtnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnRefresh.UseVisualStyleBackColor = false;
            IbtnRefresh.Click += ItnRefresh_Click;
            // 
            // IbtnPrint
            // 
            IbtnPrint.BackColor = Color.White;
            IbtnPrint.Dock = DockStyle.Top;
            IbtnPrint.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnPrint.FlatAppearance.BorderSize = 0;
            IbtnPrint.Font = new Font("Arial", 12F);
            IbtnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            IbtnPrint.IconColor = Color.Black;
            IbtnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnPrint.IconSize = 32;
            IbtnPrint.Location = new Point(5, 205);
            IbtnPrint.Name = "IbtnPrint";
            IbtnPrint.Size = new Size(127, 40);
            IbtnPrint.TabIndex = 12;
            IbtnPrint.Text = "طباعة";
            IbtnPrint.TextAlign = ContentAlignment.MiddleLeft;
            IbtnPrint.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnPrint.UseVisualStyleBackColor = false;
            IbtnPrint.Click += IbtnPrint_Click;
            // 
            // IbtnSearch
            // 
            IbtnSearch.BackColor = Color.White;
            IbtnSearch.Dock = DockStyle.Top;
            IbtnSearch.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnSearch.FlatAppearance.BorderSize = 0;
            IbtnSearch.Font = new Font("Arial", 12F);
            IbtnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            IbtnSearch.IconColor = Color.Black;
            IbtnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnSearch.IconSize = 32;
            IbtnSearch.Location = new Point(5, 165);
            IbtnSearch.Name = "IbtnSearch";
            IbtnSearch.Size = new Size(127, 40);
            IbtnSearch.TabIndex = 11;
            IbtnSearch.Text = "بحث";
            IbtnSearch.TextAlign = ContentAlignment.MiddleLeft;
            IbtnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnSearch.UseVisualStyleBackColor = false;
            IbtnSearch.Click += IbtnSearch_Click;
            // 
            // IbtnDelete
            // 
            IbtnDelete.BackColor = Color.White;
            IbtnDelete.Dock = DockStyle.Top;
            IbtnDelete.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnDelete.FlatAppearance.BorderSize = 0;
            IbtnDelete.Font = new Font("Arial", 12F);
            IbtnDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            IbtnDelete.IconColor = Color.Red;
            IbtnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnDelete.IconSize = 32;
            IbtnDelete.Location = new Point(5, 125);
            IbtnDelete.Name = "IbtnDelete";
            IbtnDelete.Size = new Size(127, 40);
            IbtnDelete.TabIndex = 10;
            IbtnDelete.Text = "حذف";
            IbtnDelete.TextAlign = ContentAlignment.MiddleLeft;
            IbtnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnDelete.UseVisualStyleBackColor = false;
            IbtnDelete.Click += IbtnDelete_Click;
            // 
            // IbtnEdit
            // 
            IbtnEdit.BackColor = Color.White;
            IbtnEdit.Dock = DockStyle.Top;
            IbtnEdit.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnEdit.FlatAppearance.BorderSize = 0;
            IbtnEdit.Font = new Font("Arial", 12F);
            IbtnEdit.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            IbtnEdit.IconColor = Color.Olive;
            IbtnEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnEdit.IconSize = 32;
            IbtnEdit.Location = new Point(5, 85);
            IbtnEdit.Name = "IbtnEdit";
            IbtnEdit.Size = new Size(127, 40);
            IbtnEdit.TabIndex = 9;
            IbtnEdit.Text = "تعديل";
            IbtnEdit.TextAlign = ContentAlignment.MiddleLeft;
            IbtnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnEdit.UseVisualStyleBackColor = false;
            IbtnEdit.Click += IbtnEdit_Click;
            // 
            // IbtnSave
            // 
            IbtnSave.BackColor = Color.White;
            IbtnSave.Dock = DockStyle.Top;
            IbtnSave.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnSave.FlatAppearance.BorderSize = 0;
            IbtnSave.Font = new Font("Arial", 12F);
            IbtnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            IbtnSave.IconColor = Color.Black;
            IbtnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnSave.IconSize = 32;
            IbtnSave.Location = new Point(5, 45);
            IbtnSave.Name = "IbtnSave";
            IbtnSave.Size = new Size(127, 40);
            IbtnSave.TabIndex = 8;
            IbtnSave.Text = "حفظ";
            IbtnSave.TextAlign = ContentAlignment.MiddleLeft;
            IbtnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnSave.UseVisualStyleBackColor = false;
            IbtnSave.Click += IbtnSave_Click;
            // 
            // IbtnNew
            // 
            IbtnNew.BackColor = Color.White;
            IbtnNew.Dock = DockStyle.Top;
            IbtnNew.FlatAppearance.BorderColor = SystemColors.Window;
            IbtnNew.FlatAppearance.BorderSize = 0;
            IbtnNew.Font = new Font("Arial", 12F);
            IbtnNew.IconChar = FontAwesome.Sharp.IconChar.Add;
            IbtnNew.IconColor = Color.Green;
            IbtnNew.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnNew.IconSize = 32;
            IbtnNew.Location = new Point(5, 5);
            IbtnNew.Name = "IbtnNew";
            IbtnNew.Size = new Size(127, 40);
            IbtnNew.TabIndex = 0;
            IbtnNew.Text = "جديد";
            IbtnNew.TextAlign = ContentAlignment.MiddleLeft;
            IbtnNew.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnNew.UseVisualStyleBackColor = false;
            IbtnNew.Click += IbtnNew_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Window;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 64);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(1055, 593);
            panel3.TabIndex = 10;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.Window;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(panel9);
            panel6.Controls.Add(panel8);
            panel6.Controls.Add(panel7);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(10, 142);
            panel6.Name = "panel6";
            panel6.Size = new Size(1033, 351);
            panel6.TabIndex = 14;
            // 
            // panel9
            // 
            panel9.BorderStyle = BorderStyle.FixedSingle;
            panel9.Controls.Add(dgvDetails);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(0, 45);
            panel9.Name = "panel9";
            panel9.Size = new Size(1031, 268);
            panel9.TabIndex = 2;
            // 
            // dgvDetails
            // 
            dgvDetails.BackgroundColor = SystemColors.Window;
            dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetails.Dock = DockStyle.Fill;
            dgvDetails.Location = new Point(0, 0);
            dgvDetails.Name = "dgvDetails";
            dgvDetails.RowHeadersWidth = 51;
            dgvDetails.Size = new Size(1029, 266);
            dgvDetails.TabIndex = 0;
            dgvDetails.CellValueChanged += DgvDetails_CellValueChanged;
            dgvDetails.UserDeletingRow += DgvDetails_UserDeletingRow;
            // 
            // panel8
            // 
            panel8.BorderStyle = BorderStyle.FixedSingle;
            panel8.Controls.Add(lblLineCount);
            panel8.Dock = DockStyle.Bottom;
            panel8.Location = new Point(0, 313);
            panel8.Name = "panel8";
            panel8.Size = new Size(1031, 36);
            panel8.TabIndex = 1;
            // 
            // lblLineCount
            // 
            lblLineCount.Dock = DockStyle.Left;
            lblLineCount.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lblLineCount.ForeColor = Color.Blue;
            lblLineCount.Location = new Point(0, 0);
            lblLineCount.Name = "lblLineCount";
            lblLineCount.Size = new Size(272, 34);
            lblLineCount.TabIndex = 27;
            lblLineCount.Text = "اجمالي عدد الاصناف 0 اصناف";
            lblLineCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel7
            // 
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(IbtnAddItem);
            panel7.Controls.Add(IbtnDeleteItem);
            panel7.Controls.Add(IbtnClearItems);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(1031, 45);
            panel7.TabIndex = 0;
            panel7.Paint += panel7_Paint;
            // 
            // IbtnAddItem
            // 
            IbtnAddItem.BackColor = Color.White;
            IbtnAddItem.Dock = DockStyle.Left;
            IbtnAddItem.FlatAppearance.BorderSize = 0;
            IbtnAddItem.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
            IbtnAddItem.IconChar = FontAwesome.Sharp.IconChar.Add;
            IbtnAddItem.IconColor = Color.Green;
            IbtnAddItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnAddItem.IconSize = 32;
            IbtnAddItem.Location = new Point(272, 0);
            IbtnAddItem.Name = "IbtnAddItem";
            IbtnAddItem.Size = new Size(136, 43);
            IbtnAddItem.TabIndex = 13;
            IbtnAddItem.Text = "إضافة صنف";
            IbtnAddItem.TextAlign = ContentAlignment.MiddleRight;
            IbtnAddItem.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnAddItem.UseVisualStyleBackColor = false;
            IbtnAddItem.Click += IbtnAddItem_Click;
            // 
            // IbtnDeleteItem
            // 
            IbtnDeleteItem.BackColor = Color.White;
            IbtnDeleteItem.Dock = DockStyle.Left;
            IbtnDeleteItem.FlatAppearance.BorderSize = 0;
            IbtnDeleteItem.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
            IbtnDeleteItem.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            IbtnDeleteItem.IconColor = Color.Red;
            IbtnDeleteItem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnDeleteItem.IconSize = 32;
            IbtnDeleteItem.Location = new Point(136, 0);
            IbtnDeleteItem.Name = "IbtnDeleteItem";
            IbtnDeleteItem.Size = new Size(136, 43);
            IbtnDeleteItem.TabIndex = 12;
            IbtnDeleteItem.Text = "مسح صنف";
            IbtnDeleteItem.TextAlign = ContentAlignment.MiddleRight;
            IbtnDeleteItem.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnDeleteItem.UseVisualStyleBackColor = false;
            IbtnDeleteItem.Click += IbtnDeleteItem_Click;
            // 
            // IbtnClearItems
            // 
            IbtnClearItems.BackColor = Color.White;
            IbtnClearItems.Dock = DockStyle.Left;
            IbtnClearItems.FlatAppearance.BorderSize = 0;
            IbtnClearItems.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
            IbtnClearItems.IconChar = FontAwesome.Sharp.IconChar.Eraser;
            IbtnClearItems.IconColor = Color.IndianRed;
            IbtnClearItems.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnClearItems.IconSize = 32;
            IbtnClearItems.Location = new Point(0, 0);
            IbtnClearItems.Name = "IbtnClearItems";
            IbtnClearItems.Size = new Size(136, 43);
            IbtnClearItems.TabIndex = 11;
            IbtnClearItems.Text = "مسح الكل";
            IbtnClearItems.TextAlign = ContentAlignment.MiddleLeft;
            IbtnClearItems.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnClearItems.UseVisualStyleBackColor = false;
            IbtnClearItems.Click += IbtnClearItems_Click;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.Window;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(tableLayoutPanel4);
            panel5.Controls.Add(tableLayoutPanel5);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(10, 493);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(5);
            panel5.Size = new Size(1033, 88);
            panel5.TabIndex = 13;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel4.Controls.Add(materialLabel21, 0, 0);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(5, 5);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(405, 76);
            tableLayoutPanel4.TabIndex = 23;
            // 
            // materialLabel21
            // 
            materialLabel21.AutoSize = true;
            materialLabel21.Depth = 0;
            materialLabel21.Dock = DockStyle.Fill;
            materialLabel21.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel21.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel21.Location = new Point(327, 0);
            materialLabel21.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel21.Name = "materialLabel21";
            materialLabel21.Size = new Size(75, 76);
            materialLabel21.TabIndex = 13;
            materialLabel21.Text = "المرفقات";
            materialLabel21.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel3.Controls.Add(txtAttachment, 0, 0);
            tableLayoutPanel3.Controls.Add(IbtnBrowseAttachment, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(318, 70);
            tableLayoutPanel3.TabIndex = 21;
            // 
            // txtAttachment
            // 
            txtAttachment.BackColor = SystemColors.Menu;
            txtAttachment.Dock = DockStyle.Fill;
            txtAttachment.Location = new Point(38, 3);
            txtAttachment.Multiline = true;
            txtAttachment.Name = "txtAttachment";
            txtAttachment.Size = new Size(277, 64);
            txtAttachment.TabIndex = 21;
            // 
            // IbtnBrowseAttachment
            // 
            IbtnBrowseAttachment.Dock = DockStyle.Top;
            IbtnBrowseAttachment.IconChar = FontAwesome.Sharp.IconChar.File;
            IbtnBrowseAttachment.IconColor = Color.Black;
            IbtnBrowseAttachment.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnBrowseAttachment.IconSize = 18;
            IbtnBrowseAttachment.ImageAlign = ContentAlignment.MiddleLeft;
            IbtnBrowseAttachment.Location = new Point(3, 3);
            IbtnBrowseAttachment.Name = "IbtnBrowseAttachment";
            IbtnBrowseAttachment.Size = new Size(29, 24);
            IbtnBrowseAttachment.TabIndex = 22;
            IbtnBrowseAttachment.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnBrowseAttachment.UseVisualStyleBackColor = true;
            IbtnBrowseAttachment.Click += IbtnBrowseAttachment_Click;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 4;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.0649338F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.3116884F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.33766F));
            tableLayoutPanel5.Controls.Add(materialLabel18, 0, 1);
            tableLayoutPanel5.Controls.Add(materialLabel19, 0, 2);
            tableLayoutPanel5.Controls.Add(materialLabel20, 2, 1);
            tableLayoutPanel5.Controls.Add(txtTotalQty, 1, 1);
            tableLayoutPanel5.Controls.Add(txtLineCount, 1, 2);
            tableLayoutPanel5.Controls.Add(dtpExpectedDate, 3, 1);
            tableLayoutPanel5.Dock = DockStyle.Right;
            tableLayoutPanel5.Location = new Point(410, 5);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle());
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(616, 76);
            tableLayoutPanel5.TabIndex = 22;
            // 
            // materialLabel18
            // 
            materialLabel18.AutoSize = true;
            materialLabel18.Depth = 0;
            materialLabel18.Dock = DockStyle.Fill;
            materialLabel18.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel18.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel18.Location = new Point(531, 0);
            materialLabel18.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel18.Name = "materialLabel18";
            materialLabel18.Size = new Size(82, 38);
            materialLabel18.TabIndex = 11;
            materialLabel18.Text = "إجمالي الكمية";
            materialLabel18.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel19
            // 
            materialLabel19.AutoSize = true;
            materialLabel19.Depth = 0;
            materialLabel19.Dock = DockStyle.Fill;
            materialLabel19.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel19.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel19.Location = new Point(531, 38);
            materialLabel19.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel19.Name = "materialLabel19";
            materialLabel19.Size = new Size(82, 38);
            materialLabel19.TabIndex = 12;
            materialLabel19.Text = "عدد الاصناف";
            materialLabel19.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel20
            // 
            materialLabel20.AutoSize = true;
            materialLabel20.Depth = 0;
            materialLabel20.Dock = DockStyle.Fill;
            materialLabel20.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel20.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel20.Location = new Point(233, 0);
            materialLabel20.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel20.Name = "materialLabel20";
            materialLabel20.Size = new Size(76, 38);
            materialLabel20.TabIndex = 14;
            materialLabel20.Text = "التاريخ المتوقع";
            materialLabel20.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTotalQty
            // 
            txtTotalQty.BackColor = SystemColors.Menu;
            txtTotalQty.Dock = DockStyle.Fill;
            txtTotalQty.Location = new Point(315, 3);
            txtTotalQty.Name = "txtTotalQty";
            txtTotalQty.Size = new Size(210, 27);
            txtTotalQty.TabIndex = 18;
            // 
            // txtLineCount
            // 
            txtLineCount.BackColor = SystemColors.Menu;
            txtLineCount.Dock = DockStyle.Fill;
            txtLineCount.Location = new Point(315, 41);
            txtLineCount.Name = "txtLineCount";
            txtLineCount.Size = new Size(210, 27);
            txtLineCount.TabIndex = 19;
            // 
            // dtpExpectedDate
            // 
            dtpExpectedDate.Dock = DockStyle.Fill;
            dtpExpectedDate.Format = DateTimePickerFormat.Custom;
            dtpExpectedDate.Location = new Point(3, 3);
            dtpExpectedDate.Name = "dtpExpectedDate";
            dtpExpectedDate.Size = new Size(224, 27);
            dtpExpectedDate.TabIndex = 20;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Window;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(tableLayoutPanel2);
            panel4.Controls.Add(tableLayoutPanel1);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(10, 10);
            panel4.Name = "panel4";
            panel4.Size = new Size(1033, 132);
            panel4.TabIndex = 12;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel2.Controls.Add(txtReason, 1, 0);
            tableLayoutPanel2.Controls.Add(materialLabel9, 0, 0);
            tableLayoutPanel2.Controls.Add(materialLabel8, 0, 1);
            tableLayoutPanel2.Controls.Add(rtxtNote, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 39.75904F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 60.240963F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(319, 130);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // txtReason
            // 
            txtReason.Location = new Point(3, 3);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(218, 39);
            txtReason.TabIndex = 19;
            // 
            // materialLabel9
            // 
            materialLabel9.AutoSize = true;
            materialLabel9.Depth = 0;
            materialLabel9.Dock = DockStyle.Fill;
            materialLabel9.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel9.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel9.Location = new Point(227, 0);
            materialLabel9.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel9.Name = "materialLabel9";
            materialLabel9.Size = new Size(89, 51);
            materialLabel9.TabIndex = 8;
            materialLabel9.Text = "سبب الطلب";
            materialLabel9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel8
            // 
            materialLabel8.AutoSize = true;
            materialLabel8.Depth = 0;
            materialLabel8.Dock = DockStyle.Fill;
            materialLabel8.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel8.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel8.Location = new Point(227, 51);
            materialLabel8.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel8.Name = "materialLabel8";
            materialLabel8.Size = new Size(89, 79);
            materialLabel8.TabIndex = 7;
            materialLabel8.Text = "ملاحظات";
            materialLabel8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rtxtNote
            // 
            rtxtNote.Location = new Point(3, 54);
            rtxtNote.Name = "rtxtNote";
            rtxtNote.Size = new Size(218, 73);
            rtxtNote.TabIndex = 20;
            rtxtNote.Text = "";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.Window;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel1.Controls.Add(materialLabel1, 0, 0);
            tableLayoutPanel1.Controls.Add(materialLabel6, 2, 1);
            tableLayoutPanel1.Controls.Add(materialLabel5, 2, 2);
            tableLayoutPanel1.Controls.Add(materialLabel7, 2, 0);
            tableLayoutPanel1.Controls.Add(materialLabel3, 0, 1);
            tableLayoutPanel1.Controls.Add(materialLabel4, 0, 2);
            tableLayoutPanel1.Controls.Add(dtpRequestDate, 1, 1);
            tableLayoutPanel1.Controls.Add(txtRequestNo, 1, 0);
            tableLayoutPanel1.Controls.Add(cmbRequester, 3, 0);
            tableLayoutPanel1.Controls.Add(cmbWarehouse, 3, 1);
            tableLayoutPanel1.Controls.Add(cmbPriority, 3, 2);
            tableLayoutPanel1.Controls.Add(cmbStatus, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Right;
            tableLayoutPanel1.ForeColor = Color.Blue;
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.ImeMode = ImeMode.NoControl;
            tableLayoutPanel1.Location = new Point(319, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(712, 130);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Dock = DockStyle.Fill;
            materialLabel1.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel1.Location = new Point(609, 0);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(100, 43);
            materialLabel1.TabIndex = 0;
            materialLabel1.Text = "رقم الطلب";
            materialLabel1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel6
            // 
            materialLabel6.AutoSize = true;
            materialLabel6.Depth = 0;
            materialLabel6.Dock = DockStyle.Fill;
            materialLabel6.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel6.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel6.Location = new Point(254, 43);
            materialLabel6.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel6.Name = "materialLabel6";
            materialLabel6.Size = new Size(100, 43);
            materialLabel6.TabIndex = 5;
            materialLabel6.Text = "المخزن";
            materialLabel6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel5
            // 
            materialLabel5.AutoSize = true;
            materialLabel5.Depth = 0;
            materialLabel5.Dock = DockStyle.Fill;
            materialLabel5.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel5.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel5.Location = new Point(254, 86);
            materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel5.Name = "materialLabel5";
            materialLabel5.Size = new Size(100, 44);
            materialLabel5.TabIndex = 4;
            materialLabel5.Text = "اولوية الطلب";
            materialLabel5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel7
            // 
            materialLabel7.AutoSize = true;
            materialLabel7.Depth = 0;
            materialLabel7.Dock = DockStyle.Fill;
            materialLabel7.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel7.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel7.Location = new Point(254, 0);
            materialLabel7.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel7.Name = "materialLabel7";
            materialLabel7.Size = new Size(100, 43);
            materialLabel7.TabIndex = 6;
            materialLabel7.Text = "طالب الشراء";
            materialLabel7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Dock = DockStyle.Fill;
            materialLabel3.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel3.Location = new Point(609, 43);
            materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(100, 43);
            materialLabel3.TabIndex = 2;
            materialLabel3.Text = "تاريخ الطلب";
            materialLabel3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Dock = DockStyle.Fill;
            materialLabel4.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            materialLabel4.Location = new Point(609, 86);
            materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(100, 44);
            materialLabel4.TabIndex = 3;
            materialLabel4.Text = "حالة الطلب";
            materialLabel4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpRequestDate
            // 
            dtpRequestDate.Format = DateTimePickerFormat.Custom;
            dtpRequestDate.Location = new Point(360, 46);
            dtpRequestDate.Name = "dtpRequestDate";
            dtpRequestDate.Size = new Size(243, 27);
            dtpRequestDate.TabIndex = 12;
            // 
            // txtRequestNo
            // 
            txtRequestNo.BackColor = SystemColors.Menu;
            txtRequestNo.Location = new Point(360, 3);
            txtRequestNo.Name = "txtRequestNo";
            txtRequestNo.Size = new Size(243, 27);
            txtRequestNo.TabIndex = 17;
            // 
            // cmbRequester
            // 
            cmbRequester.FormattingEnabled = true;
            cmbRequester.Location = new Point(3, 3);
            cmbRequester.Name = "cmbRequester";
            cmbRequester.Size = new Size(245, 27);
            cmbRequester.TabIndex = 20;
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(3, 46);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(245, 27);
            cmbWarehouse.TabIndex = 21;
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(3, 89);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(245, 27);
            cmbPriority.TabIndex = 22;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(360, 89);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(243, 27);
            cmbStatus.TabIndex = 23;
            // 
            // timerStatus
            // 
            timerStatus.Tick += TimerStatus_Tick;
            // 
            // FRM_PURCHASE_REQUEST
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1200, 700);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Arial", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 178);
            ForeColor = Color.FromArgb(33, 33, 33);
            FormBorderStyle = FormBorderStyle.Sizable;
            KeyPreview = true;
            MaximumSize = new Size(1200, 700);
            MinimumSize = new Size(1200, 700);
            Name = "FRM_PURCHASE_REQUEST";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "طلبات الشراء";
            Load += FRM_PURCHASE_REQUEST_Load;
            panel1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit();
            panel8.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel5.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            panel4.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private FontAwesome.Sharp.IconButton materialButton1;
        private FontAwesome.Sharp.IconButton IbtnClose;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialLabel materialLabel9;
        private MaterialSkin.Controls.MaterialLabel materialLabel8;
        private MaterialSkin.Controls.MaterialLabel materialLabel7;
        private MaterialSkin.Controls.MaterialLabel materialLabel6;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private Panel panel5;
        private Panel panel4;
        private Panel panel6;
        private TableLayoutPanel tableLayoutPanel1;
        private DateTimePicker dtpRequestDate;
        private TextBox txtRequestNo;
        private TextBox txtReason;
        private ComboBox cmbRequester;
        private ComboBox cmbWarehouse;
        private ComboBox cmbPriority;
        private ComboBox cmbStatus;
        private Panel panel7;
        private FontAwesome.Sharp.IconButton IbtnClearItems;
        private FontAwesome.Sharp.IconButton IbtnAddItem;
        private FontAwesome.Sharp.IconButton IbtnDeleteItem;
        private Panel panel8;
        private TableLayoutPanel tableLayoutPanel2;
        private RichTextBox rtxtNote;
        private Panel panel9;
        private DataGridView dgvDetails;
        private FontAwesome.Sharp.IconButton IbtnRefresh;
        private FontAwesome.Sharp.IconButton IbtnPrint;
        private FontAwesome.Sharp.IconButton IbtnSearch;
        private FontAwesome.Sharp.IconButton IbtnDelete;
        private FontAwesome.Sharp.IconButton IbtnEdit;
        private TableLayoutPanel tableLayoutPanel5;
        private MaterialSkin.Controls.MaterialLabel materialLabel18;
        private MaterialSkin.Controls.MaterialLabel materialLabel19;
        private MaterialSkin.Controls.MaterialLabel materialLabel20;
        private MaterialSkin.Controls.MaterialLabel materialLabel21;
        private TextBox txtTotalQty;
        private TextBox txtLineCount;
        private DateTimePicker dtpExpectedDate;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblWarehouse;
        private ToolStripStatusLabel lblDateTime;
        private ToolStripStatusLabel lblConnection;
        private FontAwesome.Sharp.IconButton IbtnSave;
        private FontAwesome.Sharp.IconButton IbtnNew;
        private TextBox txtAttachment;
        private System.Windows.Forms.Timer timerStatus;
        private TableLayoutPanel tableLayoutPanel3;
        private FontAwesome.Sharp.IconButton IbtnBrowseAttachment;
        private Label lblLineCount;
        private TableLayoutPanel tableLayoutPanel4;
    }
}