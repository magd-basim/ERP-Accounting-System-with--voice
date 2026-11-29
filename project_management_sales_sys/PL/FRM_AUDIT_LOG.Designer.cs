namespace project_management_sales_sys.PL
{
    partial class FRM_AUDIT_LOG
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            comboBox1 = new ComboBox();
            MAIN = new MaterialSkin.Controls.MaterialExpansionPanel();
            panel1 = new Panel();
            dgvLogs = new DataGridView();
            cmsAudit = new ContextMenuStrip(components);
            mnuView = new ToolStripMenuItem();
            mnuCopy = new ToolStripMenuItem();
            mnuCopyDescription = new ToolStripMenuItem();
            mnuCopyOldValue = new ToolStripMenuItem();
            mnuCopyNewValue = new ToolStripMenuItem();
            mnuExportRow = new ToolStripMenuItem();
            mnuPrintRow = new ToolStripMenuItem();
            ToolStripSeparator = new ToolStripMenuItem();
            mnuRefresh = new ToolStripMenuItem();
            HEADER = new Panel();
            panel7 = new Panel();
            label11 = new Label();
            iconPictureBox14 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox13 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox12 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox11 = new FontAwesome.Sharp.IconPictureBox();
            cmbStatus = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cmbSeverity = new ComboBox();
            txtRecordID = new TextBox();
            label1 = new Label();
            txtQuickSearch = new TextBox();
            panel2 = new Panel();
            btnSettings = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            btnSearch = new Button();
            btnExporthtml = new Button();
            panel6 = new Panel();
            pnlErrors = new Panel();
            lblErrorsCount = new Label();
            lblTitleErrors = new Label();
            iconPictureBox10 = new FontAwesome.Sharp.IconPictureBox();
            pnlUsersCount = new Panel();
            lblUsersCount = new Label();
            lblTitleUsers = new Label();
            iconPictureBox9 = new FontAwesome.Sharp.IconPictureBox();
            pnlTodayLogs = new Panel();
            lblTodayLogs = new Label();
            lblTitleTodayLogs = new Label();
            picTodayLogs = new FontAwesome.Sharp.IconPictureBox();
            pnlTotalLogs = new Panel();
            lblTotalLogs = new Label();
            lblTitleTotalLogs = new Label();
            iconPictureBox8 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox7 = new FontAwesome.Sharp.IconPictureBox();
            labelTitle = new Label();
            panel5 = new Panel();
            label10 = new Label();
            label8 = new Label();
            label9 = new Label();
            label5 = new Label();
            label7 = new Label();
            txtModuleName = new ComboBox();
            label6 = new Label();
            dtpTo = new DateTimePicker();
            iconPictureBox4 = new FontAwesome.Sharp.IconPictureBox();
            txtScreenName = new ComboBox();
            iconPictureBox6 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            dtpFrom = new DateTimePicker();
            iconPictureBox5 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox3 = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            cmbUser = new ComboBox();
            timer1 = new System.Windows.Forms.Timer(components);
            MAIN.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
            cmsAudit.SuspendLayout();
            HEADER.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox14).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox11).BeginInit();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            pnlErrors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox10).BeginInit();
            pnlUsersCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox9).BeginInit();
            pnlTodayLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTodayLogs).BeginInit();
            pnlTotalLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox7).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Times New Roman", 12F);
            comboBox1.ImeMode = ImeMode.Hiragana;
            comboBox1.Location = new Point(3, 2);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(331, 35);
            comboBox1.TabIndex = 3;
            // 
            // MAIN
            // 
            MAIN.BackColor = Color.FromArgb(255, 255, 255);
            MAIN.CancelButtonText = "";
            MAIN.Controls.Add(panel1);
            MAIN.Controls.Add(HEADER);
            MAIN.Depth = 0;
            MAIN.Description = "";
            MAIN.Dock = DockStyle.Fill;
            MAIN.ExpandHeight = 1051;
            MAIN.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            MAIN.ForeColor = Color.FromArgb(222, 0, 0, 0);
            MAIN.Location = new Point(3, 53);
            MAIN.Margin = new Padding(3, 13, 3, 13);
            MAIN.MouseState = MaterialSkin.MouseState.HOVER;
            MAIN.Name = "MAIN";
            MAIN.Padding = new Padding(24, 53, 24, 13);
            MAIN.Size = new Size(1940, 1051);
            MAIN.TabIndex = 10;
            MAIN.Title = "";
            MAIN.ValidationButtonText = "";
            MAIN.Paint += MAIN_Paint;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvLogs);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(24, 808);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1892, 469);
            panel1.TabIndex = 11;
            // 
            // dgvLogs
            // 
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.AllowUserToDeleteRows = false;
            dgvLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLogs.BackgroundColor = SystemColors.ButtonFace;
            dgvLogs.BorderStyle = BorderStyle.None;
            dgvLogs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLogs.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dgvLogs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 14.1F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvLogs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLogs.ContextMenuStrip = cmsAudit;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 14.1F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvLogs.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLogs.Dock = DockStyle.Fill;
            dgvLogs.EditMode = DataGridViewEditMode.EditOnF2;
            dgvLogs.EnableHeadersVisualStyles = false;
            dgvLogs.GridColor = Color.Gainsboro;
            dgvLogs.Location = new Point(0, 0);
            dgvLogs.Margin = new Padding(3, 2, 3, 2);
            dgvLogs.MultiSelect = false;
            dgvLogs.Name = "dgvLogs";
            dgvLogs.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 14F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLogs.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLogs.RowHeadersWidth = 102;
            dgvLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLogs.Size = new Size(1892, 469);
            dgvLogs.TabIndex = 1;
            dgvLogs.CellContentClick += dgvLogs_CellContentClick;
            // 
            // cmsAudit
            // 
            cmsAudit.Font = new Font("Segoe UI", 11.1F);
            cmsAudit.ImageScalingSize = new Size(40, 40);
            cmsAudit.Items.AddRange(new ToolStripItem[] { mnuView, mnuCopy, mnuCopyDescription, mnuCopyOldValue, mnuCopyNewValue, mnuExportRow, mnuPrintRow, ToolStripSeparator, mnuRefresh });
            cmsAudit.Name = "cmsAudit";
            cmsAudit.Size = new Size(277, 346);
            cmsAudit.Text = "عرض التفاصيل";
            // 
            // mnuView
            // 
            mnuView.Name = "mnuView";
            mnuView.Size = new Size(276, 38);
            mnuView.Text = "عرض التفاصيل";
            // 
            // mnuCopy
            // 
            mnuCopy.Name = "mnuCopy";
            mnuCopy.Size = new Size(276, 38);
            mnuCopy.Text = "نسخ";
            // 
            // mnuCopyDescription
            // 
            mnuCopyDescription.Name = "mnuCopyDescription";
            mnuCopyDescription.Size = new Size(276, 38);
            mnuCopyDescription.Text = "نسخ الوصف";
            // 
            // mnuCopyOldValue
            // 
            mnuCopyOldValue.Name = "mnuCopyOldValue";
            mnuCopyOldValue.Size = new Size(276, 38);
            mnuCopyOldValue.Text = "نسخ القيمه القديمه ";
            // 
            // mnuCopyNewValue
            // 
            mnuCopyNewValue.Name = "mnuCopyNewValue";
            mnuCopyNewValue.Size = new Size(276, 38);
            mnuCopyNewValue.Text = "نسخ القيمه الجديدة";
            // 
            // mnuExportRow
            // 
            mnuExportRow.Name = "mnuExportRow";
            mnuExportRow.Size = new Size(276, 38);
            mnuExportRow.Text = "تصدير الصف ";
            mnuExportRow.TextAlign = ContentAlignment.BottomLeft;
            // 
            // mnuPrintRow
            // 
            mnuPrintRow.Name = "mnuPrintRow";
            mnuPrintRow.Size = new Size(276, 38);
            mnuPrintRow.Text = "طباعه الصف ";
            // 
            // ToolStripSeparator
            // 
            ToolStripSeparator.Name = "ToolStripSeparator";
            ToolStripSeparator.Size = new Size(276, 38);
            ToolStripSeparator.Text = "----------";
            // 
            // mnuRefresh
            // 
            mnuRefresh.Name = "mnuRefresh";
            mnuRefresh.Size = new Size(276, 38);
            mnuRefresh.Text = "تحديث";
            // 
            // HEADER
            // 
            HEADER.Controls.Add(panel7);
            HEADER.Controls.Add(panel2);
            HEADER.Controls.Add(panel6);
            HEADER.Controls.Add(panel5);
            HEADER.Dock = DockStyle.Top;
            HEADER.Font = new Font("Microsoft Sans Serif", 14F);
            HEADER.Location = new Point(24, 53);
            HEADER.Margin = new Padding(3, 2, 3, 2);
            HEADER.Name = "HEADER";
            HEADER.Size = new Size(1892, 755);
            HEADER.TabIndex = 10;
            HEADER.Paint += HEADER_Paint;
            // 
            // panel7
            // 
            panel7.Controls.Add(label11);
            panel7.Controls.Add(iconPictureBox14);
            panel7.Controls.Add(iconPictureBox13);
            panel7.Controls.Add(iconPictureBox12);
            panel7.Controls.Add(iconPictureBox11);
            panel7.Controls.Add(cmbStatus);
            panel7.Controls.Add(label4);
            panel7.Controls.Add(label3);
            panel7.Controls.Add(label2);
            panel7.Controls.Add(cmbSeverity);
            panel7.Controls.Add(txtRecordID);
            panel7.Controls.Add(label1);
            panel7.Controls.Add(txtQuickSearch);
            panel7.Location = new Point(10, 233);
            panel7.Name = "panel7";
            panel7.Size = new Size(965, 364);
            panel7.TabIndex = 35;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.DimGray;
            label11.Location = new Point(427, 105);
            label11.Name = "label11";
            label11.Size = new Size(61, 28);
            label11.TabIndex = 47;
            label11.Text = "البحث";
            // 
            // iconPictureBox14
            // 
            iconPictureBox14.BackColor = SystemColors.ControlLightLight;
            iconPictureBox14.ForeColor = Color.RoyalBlue;
            iconPictureBox14.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassArrowRight;
            iconPictureBox14.IconColor = Color.RoyalBlue;
            iconPictureBox14.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox14.IconSize = 66;
            iconPictureBox14.Location = new Point(581, 85);
            iconPictureBox14.Name = "iconPictureBox14";
            iconPictureBox14.Size = new Size(73, 66);
            iconPictureBox14.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox14.TabIndex = 46;
            iconPictureBox14.TabStop = false;
            // 
            // iconPictureBox13
            // 
            iconPictureBox13.BackColor = SystemColors.ControlLightLight;
            iconPictureBox13.ForeColor = Color.RoyalBlue;
            iconPictureBox13.IconChar = FontAwesome.Sharp.IconChar.Hashnode;
            iconPictureBox13.IconColor = Color.RoyalBlue;
            iconPictureBox13.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox13.IconSize = 60;
            iconPictureBox13.Location = new Point(581, 3);
            iconPictureBox13.Name = "iconPictureBox13";
            iconPictureBox13.Size = new Size(73, 60);
            iconPictureBox13.TabIndex = 45;
            iconPictureBox13.TabStop = false;
            // 
            // iconPictureBox12
            // 
            iconPictureBox12.BackColor = SystemColors.ControlLightLight;
            iconPictureBox12.ForeColor = Color.Crimson;
            iconPictureBox12.IconChar = FontAwesome.Sharp.IconChar.Warning;
            iconPictureBox12.IconColor = Color.Crimson;
            iconPictureBox12.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox12.IconSize = 62;
            iconPictureBox12.Location = new Point(581, 244);
            iconPictureBox12.Name = "iconPictureBox12";
            iconPictureBox12.Size = new Size(73, 62);
            iconPictureBox12.TabIndex = 44;
            iconPictureBox12.TabStop = false;
            // 
            // iconPictureBox11
            // 
            iconPictureBox11.BackColor = SystemColors.ControlLightLight;
            iconPictureBox11.ForeColor = Color.Lime;
            iconPictureBox11.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            iconPictureBox11.IconColor = Color.Lime;
            iconPictureBox11.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox11.IconSize = 65;
            iconPictureBox11.Location = new Point(581, 159);
            iconPictureBox11.Name = "iconPictureBox11";
            iconPictureBox11.Size = new Size(73, 65);
            iconPictureBox11.TabIndex = 43;
            iconPictureBox11.TabStop = false;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "الكل", "ناجحة", "فاشلة" });
            cmbStatus.Location = new Point(13, 178);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(302, 40);
            cmbStatus.TabIndex = 42;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(377, 178);
            label4.Name = "label4";
            label4.Size = new Size(112, 28);
            label4.TabIndex = 41;
            label4.Text = "حالة العملية";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(377, 9);
            label3.Name = "label3";
            label3.Size = new Size(100, 28);
            label3.TabIndex = 40;
            label3.Text = "رقم السجل";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(318, 260);
            label2.Name = "label2";
            label2.Size = new Size(146, 28);
            label2.TabIndex = 39;
            label2.Text = "مستوى الخطورة";
            // 
            // cmbSeverity
            // 
            cmbSeverity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeverity.FormattingEnabled = true;
            cmbSeverity.Items.AddRange(new object[] { "الكل", "منخفض", "متوسط", "مرتفع", "حرج" });
            cmbSeverity.Location = new Point(10, 244);
            cmbSeverity.Name = "cmbSeverity";
            cmbSeverity.Size = new Size(302, 40);
            cmbSeverity.TabIndex = 38;
            // 
            // txtRecordID
            // 
            txtRecordID.Location = new Point(13, 21);
            txtRecordID.Name = "txtRecordID";
            txtRecordID.Size = new Size(309, 39);
            txtRecordID.TabIndex = 37;
            txtRecordID.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(703, 6);
            label1.Name = "label1";
            label1.Size = new Size(123, 28);
            label1.TabIndex = 36;
            label1.Text = "البحث السريع";
            // 
            // txtQuickSearch
            // 
            txtQuickSearch.BorderStyle = BorderStyle.FixedSingle;
            txtQuickSearch.Location = new Point(10, 105);
            txtQuickSearch.Name = "txtQuickSearch";
            txtQuickSearch.PlaceholderText = "ابحث باسم المستخدم، الوصف، رقم السجل...";
            txtQuickSearch.Size = new Size(306, 39);
            txtQuickSearch.TabIndex = 35;
            txtQuickSearch.TextAlign = HorizontalAlignment.Right;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(btnSettings);
            panel2.Controls.Add(btnRefresh);
            panel2.Controls.Add(btnClose);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(btnExporthtml);
            panel2.Cursor = Cursors.Hand;
            panel2.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(10, 620);
            panel2.Name = "panel2";
            panel2.Size = new Size(2212, 126);
            panel2.TabIndex = 30;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.Transparent;
            btnSettings.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            btnSettings.ForeColor = Color.Black;
            btnSettings.ImageAlign = ContentAlignment.BottomLeft;
            btnSettings.Location = new Point(709, 0);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(341, 97);
            btnSettings.TabIndex = 18;
            btnSettings.Text = "الإعدادات⚙";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Click += btnSettings_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.Black;
            btnRefresh.Location = new Point(1085, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(382, 97);
            btnRefresh.TabIndex = 15;
            btnRefresh.Text = "تحديث🔄";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(3, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(324, 97);
            btnClose.TabIndex = 17;
            btnClose.Text = "اغلاق ✖";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.BackColor = Color.Transparent;
            btnSearch.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(1529, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(373, 97);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "بحث🔍";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnExporthtml
            // 
            btnExporthtml.BackColor = Color.Transparent;
            btnExporthtml.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold);
            btnExporthtml.ForeColor = Color.Black;
            btnExporthtml.Location = new Point(337, 0);
            btnExporthtml.Name = "btnExporthtml";
            btnExporthtml.Size = new Size(350, 97);
            btnExporthtml.TabIndex = 16;
            btnExporthtml.Text = "طباعه🖨";
            btnExporthtml.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.Controls.Add(pnlErrors);
            panel6.Controls.Add(pnlUsersCount);
            panel6.Controls.Add(pnlTodayLogs);
            panel6.Controls.Add(pnlTotalLogs);
            panel6.Controls.Add(iconPictureBox7);
            panel6.Controls.Add(labelTitle);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(1892, 227);
            panel6.TabIndex = 34;
            panel6.Paint += panel6_Paint;
            // 
            // pnlErrors
            // 
            pnlErrors.Controls.Add(lblErrorsCount);
            pnlErrors.Controls.Add(lblTitleErrors);
            pnlErrors.Controls.Add(iconPictureBox10);
            pnlErrors.Location = new Point(92, 80);
            pnlErrors.Name = "pnlErrors";
            pnlErrors.Size = new Size(508, 125);
            pnlErrors.TabIndex = 40;
            // 
            // lblErrorsCount
            // 
            lblErrorsCount.AutoSize = true;
            lblErrorsCount.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblErrorsCount.ForeColor = Color.Sienna;
            lblErrorsCount.Location = new Point(3, 20);
            lblErrorsCount.Name = "lblErrorsCount";
            lblErrorsCount.Size = new Size(76, 40);
            lblErrorsCount.TabIndex = 3;
            lblErrorsCount.Text = "الرقم";
            // 
            // lblTitleErrors
            // 
            lblTitleErrors.AutoSize = true;
            lblTitleErrors.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleErrors.ForeColor = Color.DimGray;
            lblTitleErrors.Location = new Point(164, 33);
            lblTitleErrors.Name = "lblTitleErrors";
            lblTitleErrors.Size = new Size(109, 28);
            lblTitleErrors.TabIndex = 1;
            lblTitleErrors.Text = "عدد الأخطاء";
            // 
            // iconPictureBox10
            // 
            iconPictureBox10.BackColor = SystemColors.ControlLightLight;
            iconPictureBox10.ForeColor = Color.RoyalBlue;
            iconPictureBox10.IconChar = FontAwesome.Sharp.IconChar.Anchor;
            iconPictureBox10.IconColor = Color.RoyalBlue;
            iconPictureBox10.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox10.IconSize = 98;
            iconPictureBox10.Location = new Point(374, 7);
            iconPictureBox10.Name = "iconPictureBox10";
            iconPictureBox10.Size = new Size(114, 98);
            iconPictureBox10.TabIndex = 0;
            iconPictureBox10.TabStop = false;
            // 
            // pnlUsersCount
            // 
            pnlUsersCount.Controls.Add(lblUsersCount);
            pnlUsersCount.Controls.Add(lblTitleUsers);
            pnlUsersCount.Controls.Add(iconPictureBox9);
            pnlUsersCount.Location = new Point(606, 80);
            pnlUsersCount.Name = "pnlUsersCount";
            pnlUsersCount.Size = new Size(495, 125);
            pnlUsersCount.TabIndex = 42;
            // 
            // lblUsersCount
            // 
            lblUsersCount.AutoSize = true;
            lblUsersCount.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsersCount.ForeColor = Color.DarkOrange;
            lblUsersCount.Location = new Point(16, 23);
            lblUsersCount.Name = "lblUsersCount";
            lblUsersCount.Size = new Size(76, 40);
            lblUsersCount.TabIndex = 3;
            lblUsersCount.Text = "الرقم";
            // 
            // lblTitleUsers
            // 
            lblTitleUsers.AutoSize = true;
            lblTitleUsers.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleUsers.ForeColor = Color.DimGray;
            lblTitleUsers.Location = new Point(128, 33);
            lblTitleUsers.Name = "lblTitleUsers";
            lblTitleUsers.Size = new Size(152, 28);
            lblTitleUsers.TabIndex = 1;
            lblTitleUsers.Text = "عدد المستخدمين";
            // 
            // iconPictureBox9
            // 
            iconPictureBox9.BackColor = SystemColors.ControlLightLight;
            iconPictureBox9.ForeColor = Color.ForestGreen;
            iconPictureBox9.IconChar = FontAwesome.Sharp.IconChar.PieChart;
            iconPictureBox9.IconColor = Color.ForestGreen;
            iconPictureBox9.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox9.IconSize = 98;
            iconPictureBox9.Location = new Point(387, 10);
            iconPictureBox9.Name = "iconPictureBox9";
            iconPictureBox9.Size = new Size(99, 98);
            iconPictureBox9.TabIndex = 0;
            iconPictureBox9.TabStop = false;
            // 
            // pnlTodayLogs
            // 
            pnlTodayLogs.Controls.Add(lblTodayLogs);
            pnlTodayLogs.Controls.Add(lblTitleTodayLogs);
            pnlTodayLogs.Controls.Add(picTodayLogs);
            pnlTodayLogs.Location = new Point(1107, 80);
            pnlTodayLogs.Name = "pnlTodayLogs";
            pnlTodayLogs.Size = new Size(512, 125);
            pnlTodayLogs.TabIndex = 41;
            // 
            // lblTodayLogs
            // 
            lblTodayLogs.AutoSize = true;
            lblTodayLogs.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayLogs.ForeColor = Color.RoyalBlue;
            lblTodayLogs.Location = new Point(48, 19);
            lblTodayLogs.Name = "lblTodayLogs";
            lblTodayLogs.Size = new Size(76, 40);
            lblTodayLogs.TabIndex = 3;
            lblTodayLogs.Text = "الرقم";
            // 
            // lblTitleTodayLogs
            // 
            lblTitleTodayLogs.AutoSize = true;
            lblTitleTodayLogs.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleTodayLogs.ForeColor = Color.DimGray;
            lblTitleTodayLogs.Location = new Point(180, 19);
            lblTitleTodayLogs.Name = "lblTitleTodayLogs";
            lblTitleTodayLogs.Size = new Size(120, 28);
            lblTitleTodayLogs.TabIndex = 1;
            lblTitleTodayLogs.Text = "عمليات اليوم";
            // 
            // picTodayLogs
            // 
            picTodayLogs.BackColor = SystemColors.ControlLightLight;
            picTodayLogs.ForeColor = Color.ForestGreen;
            picTodayLogs.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            picTodayLogs.IconColor = Color.ForestGreen;
            picTodayLogs.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picTodayLogs.IconSize = 98;
            picTodayLogs.Location = new Point(385, 3);
            picTodayLogs.Name = "picTodayLogs";
            picTodayLogs.Size = new Size(114, 98);
            picTodayLogs.TabIndex = 0;
            picTodayLogs.TabStop = false;
            // 
            // pnlTotalLogs
            // 
            pnlTotalLogs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlTotalLogs.Controls.Add(lblTotalLogs);
            pnlTotalLogs.Controls.Add(lblTitleTotalLogs);
            pnlTotalLogs.Controls.Add(iconPictureBox8);
            pnlTotalLogs.Location = new Point(1301, 80);
            pnlTotalLogs.Name = "pnlTotalLogs";
            pnlTotalLogs.Size = new Size(508, 125);
            pnlTotalLogs.TabIndex = 39;
            // 
            // lblTotalLogs
            // 
            lblTotalLogs.AutoSize = true;
            lblTotalLogs.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalLogs.ForeColor = Color.RoyalBlue;
            lblTotalLogs.Location = new Point(3, 20);
            lblTotalLogs.Name = "lblTotalLogs";
            lblTotalLogs.Size = new Size(76, 40);
            lblTotalLogs.TabIndex = 3;
            lblTotalLogs.Text = "الرقم";
            // 
            // lblTitleTotalLogs
            // 
            lblTitleTotalLogs.AutoSize = true;
            lblTitleTotalLogs.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleTotalLogs.ForeColor = Color.DimGray;
            lblTitleTotalLogs.Location = new Point(120, 23);
            lblTitleTotalLogs.Name = "lblTitleTotalLogs";
            lblTitleTotalLogs.Size = new Size(149, 28);
            lblTitleTotalLogs.TabIndex = 1;
            lblTitleTotalLogs.Text = "إجمالي العمليات";
            // 
            // iconPictureBox8
            // 
            iconPictureBox8.BackColor = SystemColors.ControlLightLight;
            iconPictureBox8.ForeColor = Color.RoyalBlue;
            iconPictureBox8.IconChar = FontAwesome.Sharp.IconChar.ClipboardList;
            iconPictureBox8.IconColor = Color.RoyalBlue;
            iconPictureBox8.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox8.IconSize = 98;
            iconPictureBox8.Location = new Point(391, 3);
            iconPictureBox8.Name = "iconPictureBox8";
            iconPictureBox8.Size = new Size(114, 98);
            iconPictureBox8.TabIndex = 0;
            iconPictureBox8.TabStop = false;
            // 
            // iconPictureBox7
            // 
            iconPictureBox7.BackColor = SystemColors.ControlLightLight;
            iconPictureBox7.ForeColor = Color.RoyalBlue;
            iconPictureBox7.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;
            iconPictureBox7.IconColor = Color.RoyalBlue;
            iconPictureBox7.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox7.IconSize = 80;
            iconPictureBox7.Location = new Point(1914, 3);
            iconPictureBox7.Name = "iconPictureBox7";
            iconPictureBox7.Size = new Size(80, 91);
            iconPictureBox7.TabIndex = 6;
            iconPictureBox7.TabStop = false;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = SystemColors.ActiveCaptionText;
            labelTitle.Location = new Point(1489, 3);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(251, 41);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "سجل تدقيق العمليات";
            // 
            // panel5
            // 
            panel5.BackColor = Color.Transparent;
            panel5.Controls.Add(label10);
            panel5.Controls.Add(label8);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(txtModuleName);
            panel5.Controls.Add(label6);
            panel5.Controls.Add(dtpTo);
            panel5.Controls.Add(iconPictureBox4);
            panel5.Controls.Add(txtScreenName);
            panel5.Controls.Add(iconPictureBox6);
            panel5.Controls.Add(iconPictureBox2);
            panel5.Controls.Add(dtpFrom);
            panel5.Controls.Add(comboBox1);
            panel5.Controls.Add(iconPictureBox5);
            panel5.Controls.Add(iconPictureBox3);
            panel5.Controls.Add(iconPictureBox1);
            panel5.Controls.Add(cmbUser);
            panel5.Location = new Point(978, 233);
            panel5.Name = "panel5";
            panel5.Size = new Size(1244, 364);
            panel5.TabIndex = 33;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DimGray;
            label10.Location = new Point(373, 178);
            label10.Name = "label10";
            label10.Size = new Size(72, 28);
            label10.TabIndex = 52;
            label10.Text = " الوحدة";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(340, 0);
            label8.Name = "label8";
            label8.Size = new Size(95, 28);
            label8.TabIndex = 50;
            label8.Text = "نوع الإجراء";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DimGray;
            label9.Location = new Point(355, 84);
            label9.Name = "label9";
            label9.Size = new Size(88, 28);
            label9.TabIndex = 51;
            label9.Text = "إلى تاريخ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(982, 9);
            label5.Name = "label5";
            label5.Size = new Size(94, 28);
            label5.TabIndex = 47;
            label5.Text = "المستخدم";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(1000, 175);
            label7.Name = "label7";
            label7.Size = new Size(73, 28);
            label7.TabIndex = 49;
            label7.Text = "الشاشة";
            // 
            // txtModuleName
            // 
            txtModuleName.Font = new Font("Times New Roman", 12F);
            txtModuleName.FormattingEnabled = true;
            txtModuleName.Location = new Point(3, 189);
            txtModuleName.Margin = new Padding(3, 2, 3, 2);
            txtModuleName.Name = "txtModuleName";
            txtModuleName.Size = new Size(331, 35);
            txtModuleName.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(1000, 92);
            label6.Name = "label6";
            label6.Size = new Size(84, 28);
            label6.TabIndex = 48;
            label6.Text = "من تاريخ";
            // 
            // dtpTo
            // 
            dtpTo.Font = new Font("Times New Roman", 12F);
            dtpTo.Location = new Point(0, 85);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(331, 35);
            dtpTo.TabIndex = 9;
            // 
            // iconPictureBox4
            // 
            iconPictureBox4.BackColor = SystemColors.ControlLightLight;
            iconPictureBox4.ForeColor = Color.Gold;
            iconPictureBox4.IconChar = FontAwesome.Sharp.IconChar.Cube;
            iconPictureBox4.IconColor = Color.Gold;
            iconPictureBox4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox4.IconSize = 65;
            iconPictureBox4.Location = new Point(515, 175);
            iconPictureBox4.Name = "iconPictureBox4";
            iconPictureBox4.Size = new Size(82, 65);
            iconPictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            iconPictureBox4.TabIndex = 27;
            iconPictureBox4.TabStop = false;
            // 
            // txtScreenName
            // 
            txtScreenName.Font = new Font("Times New Roman", 12F);
            txtScreenName.FormattingEnabled = true;
            txtScreenName.Location = new Point(625, 175);
            txtScreenName.Margin = new Padding(3, 2, 3, 2);
            txtScreenName.Name = "txtScreenName";
            txtScreenName.Size = new Size(342, 35);
            txtScreenName.TabIndex = 11;
            // 
            // iconPictureBox6
            // 
            iconPictureBox6.BackColor = SystemColors.ControlLightLight;
            iconPictureBox6.ForeColor = Color.RoyalBlue;
            iconPictureBox6.IconChar = FontAwesome.Sharp.IconChar.DesktopAlt;
            iconPictureBox6.IconColor = Color.RoyalBlue;
            iconPictureBox6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox6.IconSize = 73;
            iconPictureBox6.Location = new Point(1144, 178);
            iconPictureBox6.Name = "iconPictureBox6";
            iconPictureBox6.Size = new Size(80, 73);
            iconPictureBox6.TabIndex = 29;
            iconPictureBox6.TabStop = false;
            iconPictureBox6.Click += iconPictureBox6_Click;
            // 
            // iconPictureBox2
            // 
            iconPictureBox2.BackColor = SystemColors.ControlLightLight;
            iconPictureBox2.ForeColor = Color.RoyalBlue;
            iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.CalendarDays;
            iconPictureBox2.IconColor = Color.RoyalBlue;
            iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox2.IconSize = 68;
            iconPictureBox2.Location = new Point(515, 83);
            iconPictureBox2.Name = "iconPictureBox2";
            iconPictureBox2.Size = new Size(82, 68);
            iconPictureBox2.TabIndex = 26;
            iconPictureBox2.TabStop = false;
            // 
            // dtpFrom
            // 
            dtpFrom.Font = new Font("Times New Roman", 12F);
            dtpFrom.ImeMode = ImeMode.On;
            dtpFrom.Location = new Point(625, 84);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(331, 35);
            dtpFrom.TabIndex = 8;
            dtpFrom.ValueChanged += dateTimePicker2_ValueChanged;
            // 
            // iconPictureBox5
            // 
            iconPictureBox5.BackColor = SystemColors.ControlLightLight;
            iconPictureBox5.ForeColor = Color.RoyalBlue;
            iconPictureBox5.IconChar = FontAwesome.Sharp.IconChar.ClipboardList;
            iconPictureBox5.IconColor = Color.RoyalBlue;
            iconPictureBox5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox5.IconSize = 78;
            iconPictureBox5.Location = new Point(515, -1);
            iconPictureBox5.Name = "iconPictureBox5";
            iconPictureBox5.Size = new Size(82, 78);
            iconPictureBox5.TabIndex = 28;
            iconPictureBox5.TabStop = false;
            // 
            // iconPictureBox3
            // 
            iconPictureBox3.BackColor = SystemColors.ControlLightLight;
            iconPictureBox3.ForeColor = Color.RoyalBlue;
            iconPictureBox3.IconChar = FontAwesome.Sharp.IconChar.CalendarDays;
            iconPictureBox3.IconColor = Color.RoyalBlue;
            iconPictureBox3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox3.IconSize = 77;
            iconPictureBox3.Location = new Point(1144, 88);
            iconPictureBox3.Name = "iconPictureBox3";
            iconPictureBox3.Size = new Size(80, 77);
            iconPictureBox3.TabIndex = 25;
            iconPictureBox3.TabStop = false;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = SystemColors.ControlLightLight;
            iconPictureBox1.ForeColor = Color.SteelBlue;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.PersonBurst;
            iconPictureBox1.IconColor = Color.SteelBlue;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 77;
            iconPictureBox1.Location = new Point(1144, 0);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(80, 77);
            iconPictureBox1.TabIndex = 23;
            iconPictureBox1.TabStop = false;
            // 
            // cmbUser
            // 
            cmbUser.Font = new Font("Times New Roman", 12F);
            cmbUser.FormattingEnabled = true;
            cmbUser.Location = new Point(625, 9);
            cmbUser.Name = "cmbUser";
            cmbUser.Size = new Size(331, 35);
            cmbUser.TabIndex = 10;
            // 
            // FRM_AUDIT_LOG
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1946, 1106);
            Controls.Add(MAIN);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FRM_AUDIT_LOG";
            Padding = new Padding(3, 53, 3, 2);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "FRM_AUDIT_LOG";
            MAIN.ResumeLayout(false);
            MAIN.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            cmsAudit.ResumeLayout(false);
            HEADER.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox14).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox11).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            pnlErrors.ResumeLayout(false);
            pnlErrors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox10).EndInit();
            pnlUsersCount.ResumeLayout(false);
            pnlUsersCount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox9).EndInit();
            pnlTodayLogs.ResumeLayout(false);
            pnlTodayLogs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTodayLogs).EndInit();
            pnlTotalLogs.ResumeLayout(false);
            pnlTotalLogs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox7).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ComboBox comboBox1;
        private MaterialSkin.Controls.MaterialExpansionPanel MAIN;
        private Panel HEADER;
        private Panel panel1;
        private DateTimePicker dtpTo;
        private ComboBox cmbUser;
        protected DateTimePicker dtpFrom;
        private ComboBox txtModuleName;
        private ComboBox txtScreenName;
        private Button btnClose;
        private Button btnExporthtml;
        private Button btnRefresh;
        private Button btnSearch;
        private DataGridView dgvLogs;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox3;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox6;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox5;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox4;
        private Panel panel2;
        private Panel panel5;
        private Panel panel6;
        private Label labelTitle;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox7;
        private Panel panel7;
        private ComboBox cmbSeverity;
        private TextBox txtRecordID;
        private Label label1;
        private TextBox txtQuickSearch;
        private ComboBox cmbStatus;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnSettings;
        private ContextMenuStrip cmsAudit;
        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem mnuCopy;
        private ToolStripMenuItem mnuCopyDescription;
        private ToolStripMenuItem mnuCopyOldValue;
        private ToolStripMenuItem mnuCopyNewValue;
        private ToolStripMenuItem mnuExportRow;
        private ToolStripMenuItem mnuPrintRow;
        private ToolStripMenuItem ToolStripSeparator;
        private ToolStripMenuItem mnuRefresh;
        private Panel pnlErrors;
        private Label lblErrorsCount;
        private Label lblTitleErrors;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox10;
        private Panel pnlUsersCount;
        private Label lblUsersCount;
        private Label lblTitleUsers;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox9;
        private Panel pnlTodayLogs;
        private Label lblTodayLogs;
        private Label lblTitleTodayLogs;
        private FontAwesome.Sharp.IconPictureBox picTodayLogs;
        private Panel pnlTotalLogs;
        private Label lblTotalLogs;
        private Label lblTitleTotalLogs;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox8;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox11;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox14;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox13;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox12;
        private Label label8;
        private Label label7;
        private Label label5;
        private Label label6;
        private Label label10;
        private Label label9;
        private Label label11;
        private System.Windows.Forms.Timer timer1;
    }
}