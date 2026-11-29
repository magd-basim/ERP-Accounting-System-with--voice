namespace project_management_sales_sys.PL
{
    partial class FOM_SYSTEM_SETTINGS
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
            materialTabControl1 = new MaterialSkin.Controls.MaterialTabControl();
            tabPage1 = new TabPage();
            piclogo = new PictureBox();
            btnChooseLogo = new FontAwesome.Sharp.IconButton();
            txtAddtess = new TextBox();
            txtPhone = new TextBox();
            txtCompanyName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            chkAllowNegativeStock = new CheckBox();
            CmdCurrency = new ComboBox();
            label5 = new Label();
            NumericUpDown = new NumericUpDown();
            label4 = new Label();
            tabPage3 = new TabPage();
            numLowStock = new NumericUpDown();
            label10 = new Label();
            txtInvoiceFooter = new RichTextBox();
            label9 = new Label();
            tabPage4 = new TabPage();
            ChkAutoPrint = new CheckBox();
            cmdReportPrinter = new ComboBox();
            label7 = new Label();
            cmdReceiptPrinter = new ComboBox();
            label6 = new Label();
            tabPage5 = new TabPage();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            btnSelectRestorePath = new FontAwesome.Sharp.IconButton();
            txtRestorePath = new TextBox();
            label11 = new Label();
            btn_BackupDatabace = new FontAwesome.Sharp.IconButton();
            btnBrowse = new FontAwesome.Sharp.IconButton();
            txtBackupPath = new TextBox();
            label8 = new Label();
            tabPage6 = new TabPage();
            txtPort = new TextBox();
            label16 = new Label();
            txtSMTP_Server = new TextBox();
            label17 = new Label();
            txtAppPass = new TextBox();
            label14 = new Label();
            txtGemail = new TextBox();
            label15 = new Label();
            materialTabSelector1 = new MaterialSkin.Controls.MaterialTabSelector();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            materialTabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)piclogo).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumericUpDown).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLowStock).BeginInit();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            SuspendLayout();
            // 
            // materialTabControl1
            // 
            materialTabControl1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            materialTabControl1.Controls.Add(tabPage1);
            materialTabControl1.Controls.Add(tabPage2);
            materialTabControl1.Controls.Add(tabPage3);
            materialTabControl1.Controls.Add(tabPage4);
            materialTabControl1.Controls.Add(tabPage5);
            materialTabControl1.Controls.Add(tabPage6);
            materialTabControl1.Depth = 0;
            materialTabControl1.Location = new Point(1, 118);
            materialTabControl1.MouseState = MaterialSkin.MouseState.HOVER;
            materialTabControl1.Multiline = true;
            materialTabControl1.Name = "materialTabControl1";
            materialTabControl1.RightToLeft = RightToLeft.Yes;
            materialTabControl1.RightToLeftLayout = true;
            materialTabControl1.SelectedIndex = 0;
            materialTabControl1.Size = new Size(919, 300);
            materialTabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(piclogo);
            tabPage1.Controls.Add(btnChooseLogo);
            tabPage1.Controls.Add(txtAddtess);
            tabPage1.Controls.Add(txtPhone);
            tabPage1.Controls.Add(txtCompanyName);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.Location = new Point(4, 31);
            tabPage1.Margin = new Padding(3, 2, 3, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(911, 265);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "اعدادات الشريكة";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // piclogo
            // 
            piclogo.Location = new Point(38, 21);
            piclogo.Margin = new Padding(3, 2, 3, 2);
            piclogo.Name = "piclogo";
            piclogo.Size = new Size(321, 144);
            piclogo.SizeMode = PictureBoxSizeMode.Zoom;
            piclogo.TabIndex = 40;
            piclogo.TabStop = false;
            // 
            // btnChooseLogo
            // 
            btnChooseLogo.IconChar = FontAwesome.Sharp.IconChar.None;
            btnChooseLogo.IconColor = Color.Black;
            btnChooseLogo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnChooseLogo.Location = new Point(93, 182);
            btnChooseLogo.Margin = new Padding(3, 2, 3, 2);
            btnChooseLogo.Name = "btnChooseLogo";
            btnChooseLogo.Size = new Size(190, 44);
            btnChooseLogo.TabIndex = 39;
            btnChooseLogo.Text = "إختيار الشعار ";
            btnChooseLogo.UseVisualStyleBackColor = true;
            btnChooseLogo.Click += btnChooseLogo_Click;
            // 
            // txtAddtess
            // 
            txtAddtess.Location = new Point(432, 126);
            txtAddtess.Margin = new Padding(2);
            txtAddtess.Name = "txtAddtess";
            txtAddtess.Size = new Size(254, 39);
            txtAddtess.TabIndex = 37;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(432, 71);
            txtPhone.Margin = new Padding(2);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(254, 39);
            txtPhone.TabIndex = 36;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(432, 21);
            txtCompanyName.Margin = new Padding(2);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(254, 39);
            txtCompanyName.TabIndex = 33;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label3.Location = new Point(726, 137);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(76, 24);
            label3.TabIndex = 32;
            label3.Text = "العنوان : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label2.Location = new Point(726, 82);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 24);
            label2.TabIndex = 31;
            label2.Text = "رقم الهاتف :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label1.Location = new Point(710, 32);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(163, 24);
            label1.TabIndex = 30;
            label1.Text = "اسم الشريكة / المحل :";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(chkAllowNegativeStock);
            tabPage2.Controls.Add(CmdCurrency);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(NumericUpDown);
            tabPage2.Controls.Add(label4);
            tabPage2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage2.Location = new Point(4, 31);
            tabPage2.Margin = new Padding(3, 2, 3, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(911, 265);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "اعدادات البيع والضرائب";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // chkAllowNegativeStock
            // 
            chkAllowNegativeStock.AutoSize = true;
            chkAllowNegativeStock.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            chkAllowNegativeStock.Location = new Point(406, 142);
            chkAllowNegativeStock.Margin = new Padding(3, 2, 3, 2);
            chkAllowNegativeStock.Name = "chkAllowNegativeStock";
            chkAllowNegativeStock.Size = new Size(466, 30);
            chkAllowNegativeStock.TabIndex = 9;
            chkAllowNegativeStock.Text = "السماح بالبيع بالسالب في حال نفاد الكمية من المخزون";
            chkAllowNegativeStock.UseVisualStyleBackColor = true;
            // 
            // CmdCurrency
            // 
            CmdCurrency.FormattingEnabled = true;
            CmdCurrency.Location = new Point(406, 84);
            CmdCurrency.Margin = new Padding(3, 2, 3, 2);
            CmdCurrency.Name = "CmdCurrency";
            CmdCurrency.Size = new Size(222, 40);
            CmdCurrency.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(708, 84);
            label5.Name = "label5";
            label5.Size = new Size(154, 26);
            label5.TabIndex = 7;
            label5.Text = "العملة الافتراضية:";
            // 
            // NumericUpDown
            // 
            NumericUpDown.Location = new Point(407, 31);
            NumericUpDown.Name = "NumericUpDown";
            NumericUpDown.Size = new Size(221, 39);
            NumericUpDown.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(651, 31);
            label4.Name = "label4";
            label4.Size = new Size(229, 26);
            label4.TabIndex = 5;
            label4.Text = "نسبة الضريبة المضافة %:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(numLowStock);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(txtInvoiceFooter);
            tabPage3.Controls.Add(label9);
            tabPage3.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage3.Location = new Point(4, 31);
            tabPage3.Margin = new Padding(3, 2, 3, 2);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(911, 265);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "الفواتير والتنبيهات";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // numLowStock
            // 
            numLowStock.Location = new Point(365, 8);
            numLowStock.Name = "numLowStock";
            numLowStock.Size = new Size(263, 39);
            numLowStock.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(655, 15);
            label10.Name = "label10";
            label10.Size = new Size(179, 26);
            label10.TabIndex = 6;
            label10.Text = "تنبية نقص المخزون:";
            // 
            // txtInvoiceFooter
            // 
            txtInvoiceFooter.Location = new Point(71, 63);
            txtInvoiceFooter.Margin = new Padding(3, 2, 3, 2);
            txtInvoiceFooter.Name = "txtInvoiceFooter";
            txtInvoiceFooter.Size = new Size(557, 114);
            txtInvoiceFooter.TabIndex = 5;
            txtInvoiceFooter.Text = "";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.Location = new Point(646, 63);
            label9.Name = "label9";
            label9.Size = new Size(209, 26);
            label9.TabIndex = 4;
            label9.Text = "ملاحظات اسفل الفاتورة: ";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(ChkAutoPrint);
            tabPage4.Controls.Add(cmdReportPrinter);
            tabPage4.Controls.Add(label7);
            tabPage4.Controls.Add(cmdReceiptPrinter);
            tabPage4.Controls.Add(label6);
            tabPage4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            tabPage4.Location = new Point(4, 31);
            tabPage4.Margin = new Padding(3, 2, 3, 2);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(911, 265);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "اعدادات الطباعة";
            tabPage4.UseVisualStyleBackColor = true;
            tabPage4.Click += tabPage4_Click;
            // 
            // ChkAutoPrint
            // 
            ChkAutoPrint.AutoSize = true;
            ChkAutoPrint.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            ChkAutoPrint.Location = new Point(403, 138);
            ChkAutoPrint.Margin = new Padding(3, 2, 3, 2);
            ChkAutoPrint.Name = "ChkAutoPrint";
            ChkAutoPrint.Size = new Size(471, 30);
            ChkAutoPrint.TabIndex = 9;
            ChkAutoPrint.Text = "طباعة الفاتورة تلقائيا عند الحفظ (بدون عرض الشاشة)";
            ChkAutoPrint.UseVisualStyleBackColor = true;
            // 
            // cmdReportPrinter
            // 
            cmdReportPrinter.AutoCompleteSource = AutoCompleteSource.RecentlyUsedList;
            cmdReportPrinter.FormattingEnabled = true;
            cmdReportPrinter.Location = new Point(416, 78);
            cmdReportPrinter.Margin = new Padding(3, 2, 3, 2);
            cmdReportPrinter.Name = "cmdReportPrinter";
            cmdReportPrinter.Size = new Size(196, 34);
            cmdReportPrinter.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.Location = new Point(686, 78);
            label7.Name = "label7";
            label7.Size = new Size(181, 26);
            label7.TabIndex = 7;
            label7.Text = " طابعة التقارير(A4):";
            // 
            // cmdReceiptPrinter
            // 
            cmdReceiptPrinter.AutoCompleteSource = AutoCompleteSource.RecentlyUsedList;
            cmdReceiptPrinter.FormattingEnabled = true;
            cmdReceiptPrinter.Location = new Point(416, 38);
            cmdReceiptPrinter.Margin = new Padding(3, 2, 3, 2);
            cmdReceiptPrinter.Name = "cmdReceiptPrinter";
            cmdReceiptPrinter.Size = new Size(196, 34);
            cmdReceiptPrinter.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(672, 38);
            label6.Name = "label6";
            label6.Size = new Size(202, 26);
            label6.TabIndex = 5;
            label6.Text = "طابعة الفواتير الاضافية:";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(iconButton2);
            tabPage5.Controls.Add(btnSelectRestorePath);
            tabPage5.Controls.Add(txtRestorePath);
            tabPage5.Controls.Add(label11);
            tabPage5.Controls.Add(btn_BackupDatabace);
            tabPage5.Controls.Add(btnBrowse);
            tabPage5.Controls.Add(txtBackupPath);
            tabPage5.Controls.Add(label8);
            tabPage5.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage5.Location = new Point(4, 31);
            tabPage5.Margin = new Padding(3, 2, 3, 2);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(911, 265);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "النسخ الاحتياطي";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // iconButton2
            // 
            iconButton2.BackColor = SystemColors.ButtonHighlight;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Save;
            iconButton2.IconColor = Color.RoyalBlue;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 32;
            iconButton2.ImageAlign = ContentAlignment.BottomLeft;
            iconButton2.Location = new Point(187, 166);
            iconButton2.Margin = new Padding(2);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(168, 39);
            iconButton2.TabIndex = 10;
            iconButton2.Text = "جلب القاعدة";
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            // 
            // btnSelectRestorePath
            // 
            btnSelectRestorePath.IconChar = FontAwesome.Sharp.IconChar.None;
            btnSelectRestorePath.IconColor = Color.Black;
            btnSelectRestorePath.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSelectRestorePath.Location = new Point(25, 127);
            btnSelectRestorePath.Name = "btnSelectRestorePath";
            btnSelectRestorePath.Size = new Size(156, 39);
            btnSelectRestorePath.TabIndex = 9;
            btnSelectRestorePath.Text = "تحديد المسار ";
            btnSelectRestorePath.UseVisualStyleBackColor = true;
            btnSelectRestorePath.Click += btnSelectRestorePath_Click;
            // 
            // txtRestorePath
            // 
            txtRestorePath.Location = new Point(187, 127);
            txtRestorePath.Name = "txtRestorePath";
            txtRestorePath.Size = new Size(415, 39);
            txtRestorePath.TabIndex = 8;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(608, 130);
            label11.Name = "label11";
            label11.Size = new Size(355, 32);
            label11.TabIndex = 7;
            label11.Text = "مسار جلب قاعدة البيانات الاحتياطي :";
            // 
            // btn_BackupDatabace
            // 
            btn_BackupDatabace.BackColor = SystemColors.ButtonHighlight;
            btn_BackupDatabace.IconChar = FontAwesome.Sharp.IconChar.Save;
            btn_BackupDatabace.IconColor = Color.RoyalBlue;
            btn_BackupDatabace.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_BackupDatabace.IconSize = 32;
            btn_BackupDatabace.ImageAlign = ContentAlignment.BottomLeft;
            btn_BackupDatabace.Location = new Point(187, 66);
            btn_BackupDatabace.Margin = new Padding(2);
            btn_BackupDatabace.Name = "btn_BackupDatabace";
            btn_BackupDatabace.Size = new Size(168, 39);
            btn_BackupDatabace.TabIndex = 6;
            btn_BackupDatabace.Text = "نسخ القاعدة";
            btn_BackupDatabace.UseVisualStyleBackColor = false;
            btn_BackupDatabace.Click += btn_BackupDatabace_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.IconChar = FontAwesome.Sharp.IconChar.None;
            btnBrowse.IconColor = Color.Black;
            btnBrowse.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBrowse.Location = new Point(25, 26);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(156, 39);
            btnBrowse.TabIndex = 4;
            btnBrowse.Text = "تحديد المسار ";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtBackupPath
            // 
            txtBackupPath.Location = new Point(187, 27);
            txtBackupPath.Name = "txtBackupPath";
            txtBackupPath.Size = new Size(415, 39);
            txtBackupPath.TabIndex = 3;
            txtBackupPath.TextChanged += txtBackupPath_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(607, 30);
            label8.Name = "label8";
            label8.Size = new Size(356, 32);
            label8.TabIndex = 2;
            label8.Text = "مسار نسخ قاعدة البيانات الاحتياطي :";
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(txtPort);
            tabPage6.Controls.Add(label16);
            tabPage6.Controls.Add(txtSMTP_Server);
            tabPage6.Controls.Add(label17);
            tabPage6.Controls.Add(txtAppPass);
            tabPage6.Controls.Add(label14);
            tabPage6.Controls.Add(txtGemail);
            tabPage6.Controls.Add(label15);
            tabPage6.Location = new Point(4, 31);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(911, 265);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "إعدادات البريد ";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(436, 180);
            txtPort.Margin = new Padding(2);
            txtPort.Name = "txtPort";
            txtPort.ReadOnly = true;
            txtPort.Size = new Size(254, 31);
            txtPort.TabIndex = 52;
            txtPort.Text = "465";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label16.Location = new Point(737, 187);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(61, 24);
            label16.TabIndex = 51;
            label16.Text = "المنفذ: ";
            // 
            // txtSMTP_Server
            // 
            txtSMTP_Server.Location = new Point(436, 133);
            txtSMTP_Server.Margin = new Padding(2);
            txtSMTP_Server.Name = "txtSMTP_Server";
            txtSMTP_Server.Size = new Size(254, 31);
            txtSMTP_Server.TabIndex = 50;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label17.Location = new Point(729, 144);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(101, 24);
            label17.TabIndex = 49;
            label17.Text = "خادم البريد : ";
            // 
            // txtAppPass
            // 
            txtAppPass.Location = new Point(434, 88);
            txtAppPass.Margin = new Padding(2);
            txtAppPass.Name = "txtAppPass";
            txtAppPass.Size = new Size(254, 31);
            txtAppPass.TabIndex = 48;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label14.Location = new Point(711, 97);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(174, 24);
            label14.TabIndex = 47;
            label14.Text = " رمز المصادقة الثنائية: ";
            // 
            // txtGemail
            // 
            txtGemail.Location = new Point(434, 41);
            txtGemail.Margin = new Padding(2);
            txtGemail.Name = "txtGemail";
            txtGemail.Size = new Size(254, 31);
            txtGemail.TabIndex = 46;
            txtGemail.Leave += txtGemail_Leave;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold);
            label15.Location = new Point(727, 52);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(72, 24);
            label15.TabIndex = 45;
            label15.Text = "الإيميل : ";
            // 
            // materialTabSelector1
            // 
            materialTabSelector1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            materialTabSelector1.BaseTabControl = materialTabControl1;
            materialTabSelector1.CausesValidation = false;
            materialTabSelector1.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            materialTabSelector1.Depth = 0;
            materialTabSelector1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialTabSelector1.Location = new Point(7, 64);
            materialTabSelector1.Margin = new Padding(3, 2, 3, 2);
            materialTabSelector1.MouseState = MaterialSkin.MouseState.HOVER;
            materialTabSelector1.Name = "materialTabSelector1";
            materialTabSelector1.RightToLeft = RightToLeft.Yes;
            materialTabSelector1.Size = new Size(914, 50);
            materialTabSelector1.TabIndex = 0;
            materialTabSelector1.Text = "materialTabSelector1";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ButtonHighlight;
            btnSave.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = Color.RoyalBlue;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 32;
            btnSave.ImageAlign = ContentAlignment.BottomLeft;
            btnSave.Location = new Point(118, 454);
            btnSave.Margin = new Padding(2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 37);
            btnSave.TabIndex = 5;
            btnSave.Text = "حفظ الاعدادات";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.ButtonHighlight;
            btnCancel.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            btnCancel.IconColor = Color.RoyalBlue;
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 32;
            btnCancel.ImageAlign = ContentAlignment.BottomRight;
            btnCancel.Location = new Point(581, 454);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(210, 37);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FOM_SYSTEM_SETTINGS
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 563);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(materialTabControl1);
            Controls.Add(materialTabSelector1);
            Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FOM_SYSTEM_SETTINGS";
            Padding = new Padding(3, 61, 3, 2);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "اعدادات النظام";
            Load += FOM_SystemSettins_Load;
            materialTabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)piclogo).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumericUpDown).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLowStock).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin.Controls.MaterialTabControl materialTabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        public TextBox txtCompanyName;
        private Label label3;
        private Label label2;
        private Label label1;
        public TextBox txtAddtess;
        public TextBox txtPhone;
        public FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnChooseLogo;
        private Label label5;
        private Label label4;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label10;
        private Label label9;
        private Label label7;
        private Label label6;
        private TabPage tabPage5;
        private Label label8;
        public MaterialSkin.Controls.MaterialTabSelector materialTabSelector1;
        public CheckBox chkAllowNegativeStock;
        public ComboBox CmdCurrency;
        public NumericUpDown NumericUpDown;
        public NumericUpDown numLowStock;
        public RichTextBox txtInvoiceFooter;
        public CheckBox ChkAutoPrint;
        public ComboBox cmdReportPrinter;
        public ComboBox cmdReceiptPrinter;
        public FontAwesome.Sharp.IconButton btnBrowse;
        public TextBox txtBackupPath;
        private PictureBox piclogo;
        public FontAwesome.Sharp.IconButton btn_BackupDatabace;
        private Label label11;
        public FontAwesome.Sharp.IconButton iconButton2;
        public FontAwesome.Sharp.IconButton btnSelectRestorePath;
        public TextBox txtRestorePath;
        private TabPage tabPage6;
        public TextBox txtPort;
        private Label label16;
        public TextBox txtSMTP_Server;
        private Label label17;
        public TextBox txtAppPass;
        private Label label14;
        public TextBox txtGemail;
        private Label label15;
    }
}