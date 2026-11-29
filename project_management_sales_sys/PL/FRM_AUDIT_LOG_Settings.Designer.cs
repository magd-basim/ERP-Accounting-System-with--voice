namespace project_management_sales_sys.PL
{
    partial class FRM_AUDIT_LOG_Settings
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
            grpRetentionPolicy = new GroupBox();
            chkAdminOnlyDelete = new CheckBox();
            chkBackupBeforeDelete = new CheckBox();
            numMaxDatabaseSize = new NumericUpDown();
            lblMaxDatabaseSize = new Label();
            lblRetentionNote = new Label();
            lblRetentionDays = new Label();
            numRetentionDays = new NumericUpDown();
            chkEnableAutoCleanup = new CheckBox();
            grpManualDelete = new GroupBox();
            btnDeleteAll = new Button();
            btnDeleteRange = new Button();
            dtpDeleteTo = new DateTimePicker();
            dtpDeleteFrom = new DateTimePicker();
            btnCleanupNow = new Button();
            rbDeleteBetweenDates = new RadioButton();
            btnDeleteBeforeDate = new Button();
            dtpDeleteBefore = new DateTimePicker();
            rbDeleteBeforeDate = new RadioButton();
            grpDisplay = new GroupBox();
            label2 = new Label();
            lblLogSizeValue = new Label();
            lblTodayLogsValue = new Label();
            lblLastCleanupByValue = new Label();
            numRefreshSeconds = new NumericUpDown();
            lblRefreshSeconds = new Label();
            numMaxRows = new NumericUpDown();
            lblMaxRows = new Label();
            chkAutoRefresh = new CheckBox();
            grpLoggingOptions = new GroupBox();
            chkLogPrint = new CheckBox();
            chkLogExport = new CheckBox();
            chkLogSearchOperations = new CheckBox();
            chkLogViewOperations = new CheckBox();
            chkLogLogout = new CheckBox();
            chkLogLogin = new CheckBox();
            grpInformation = new GroupBox();
            lblOldestRecordValue = new Label();
            lblNewestRecordValue = new Label();
            lblLastCleanupValue = new Label();
            lblDatabaseSizeValue = new Label();
            lblCurrentLogCountValue = new Label();
            lblLastCleanup = new Label();
            lblOldestRecord = new Label();
            lblNewestRecord = new Label();
            lblDatabaseSize = new Label();
            lblCurrentLogCount = new Label();
            btnSave = new Button();
            btnRestoreDefaults = new Button();
            btnClose = new Button();
            panel1 = new Panel();
            lblTitle = new Label();
            tmrAutoRefresh = new System.Windows.Forms.Timer(components);
            errorProvider1 = new ErrorProvider(components);
            metroToolTip1 = new ReaLTaiizor.Controls.MetroToolTip();
            toolTip1 = new ToolTip(components);
            grpRetentionPolicy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxDatabaseSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRetentionDays).BeginInit();
            grpManualDelete.SuspendLayout();
            grpDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRefreshSeconds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxRows).BeginInit();
            grpLoggingOptions.SuspendLayout();
            grpInformation.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // grpRetentionPolicy
            // 
            grpRetentionPolicy.Controls.Add(chkAdminOnlyDelete);
            grpRetentionPolicy.Controls.Add(chkBackupBeforeDelete);
            grpRetentionPolicy.Controls.Add(numMaxDatabaseSize);
            grpRetentionPolicy.Controls.Add(lblMaxDatabaseSize);
            grpRetentionPolicy.Controls.Add(lblRetentionNote);
            grpRetentionPolicy.Controls.Add(lblRetentionDays);
            grpRetentionPolicy.Controls.Add(numRetentionDays);
            grpRetentionPolicy.Controls.Add(chkEnableAutoCleanup);
            grpRetentionPolicy.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpRetentionPolicy.ForeColor = SystemColors.MenuHighlight;
            grpRetentionPolicy.Location = new Point(46, 149);
            grpRetentionPolicy.Name = "grpRetentionPolicy";
            grpRetentionPolicy.Size = new Size(756, 447);
            grpRetentionPolicy.TabIndex = 0;
            grpRetentionPolicy.TabStop = false;
            grpRetentionPolicy.Text = "🛡️سياسة الاحتفاظ";
            // 
            // chkAdminOnlyDelete
            // 
            chkAdminOnlyDelete.AutoSize = true;
            chkAdminOnlyDelete.Checked = true;
            chkAdminOnlyDelete.CheckState = CheckState.Checked;
            chkAdminOnlyDelete.ForeColor = SystemColors.InactiveCaptionText;
            chkAdminOnlyDelete.Location = new Point(276, 164);
            chkAdminOnlyDelete.Name = "chkAdminOnlyDelete";
            chkAdminOnlyDelete.Size = new Size(473, 50);
            chkAdminOnlyDelete.TabIndex = 13;
            chkAdminOnlyDelete.Text = "السماح بالحذف للمسؤول فقط";
            chkAdminOnlyDelete.UseVisualStyleBackColor = true;
            // 
            // chkBackupBeforeDelete
            // 
            chkBackupBeforeDelete.AutoSize = true;
            chkBackupBeforeDelete.Checked = true;
            chkBackupBeforeDelete.CheckState = CheckState.Checked;
            chkBackupBeforeDelete.ForeColor = SystemColors.InactiveCaptionText;
            chkBackupBeforeDelete.Location = new Point(250, 108);
            chkBackupBeforeDelete.Name = "chkBackupBeforeDelete";
            chkBackupBeforeDelete.Size = new Size(499, 50);
            chkBackupBeforeDelete.TabIndex = 12;
            chkBackupBeforeDelete.Text = "إنشاء نسخة احتياطية قبل الحذف";
            chkBackupBeforeDelete.UseVisualStyleBackColor = true;
            // 
            // numMaxDatabaseSize
            // 
            numMaxDatabaseSize.Location = new Point(0, 287);
            numMaxDatabaseSize.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            numMaxDatabaseSize.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numMaxDatabaseSize.Name = "numMaxDatabaseSize";
            numMaxDatabaseSize.Size = new Size(137, 51);
            numMaxDatabaseSize.TabIndex = 11;
            numMaxDatabaseSize.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblMaxDatabaseSize
            // 
            lblMaxDatabaseSize.AutoSize = true;
            lblMaxDatabaseSize.ForeColor = SystemColors.InactiveCaptionText;
            lblMaxDatabaseSize.Location = new Point(351, 287);
            lblMaxDatabaseSize.Name = "lblMaxDatabaseSize";
            lblMaxDatabaseSize.Size = new Size(371, 46);
            lblMaxDatabaseSize.TabIndex = 10;
            lblMaxDatabaseSize.Text = "أقصى حجم لسجل التدقيق";
            // 
            // lblRetentionNote
            // 
            lblRetentionNote.ForeColor = Color.Gray;
            lblRetentionNote.Location = new Point(36, 343);
            lblRetentionNote.Name = "lblRetentionNote";
            lblRetentionNote.Size = new Size(676, 102);
            lblRetentionNote.TabIndex = 3;
            lblRetentionNote.Text = "سيتم حذف السجلات الأقدم من المدة المحددة تلقائياً عند فتح شاشة سجل التدقيق.";
            // 
            // lblRetentionDays
            // 
            lblRetentionDays.AutoSize = true;
            lblRetentionDays.ForeColor = SystemColors.InactiveCaptionText;
            lblRetentionDays.Location = new Point(298, 231);
            lblRetentionDays.Name = "lblRetentionDays";
            lblRetentionDays.Size = new Size(451, 46);
            lblRetentionDays.TabIndex = 2;
            lblRetentionDays.Text = "مدة الاحتفاظ بالسجلات (بالأيام)";
            // 
            // numRetentionDays
            // 
            numRetentionDays.Location = new Point(0, 226);
            numRetentionDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            numRetentionDays.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            numRetentionDays.Name = "numRetentionDays";
            numRetentionDays.Size = new Size(137, 51);
            numRetentionDays.TabIndex = 1;
            numRetentionDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // chkEnableAutoCleanup
            // 
            chkEnableAutoCleanup.AutoSize = true;
            chkEnableAutoCleanup.Checked = true;
            chkEnableAutoCleanup.CheckState = CheckState.Checked;
            chkEnableAutoCleanup.ForeColor = SystemColors.InactiveCaptionText;
            chkEnableAutoCleanup.Location = new Point(393, 52);
            chkEnableAutoCleanup.Name = "chkEnableAutoCleanup";
            chkEnableAutoCleanup.Size = new Size(356, 50);
            chkEnableAutoCleanup.TabIndex = 0;
            chkEnableAutoCleanup.Text = "تفعيل الحذف التلقائي";
            chkEnableAutoCleanup.UseVisualStyleBackColor = true;
            // 
            // grpManualDelete
            // 
            grpManualDelete.Controls.Add(btnDeleteAll);
            grpManualDelete.Controls.Add(btnDeleteRange);
            grpManualDelete.Controls.Add(dtpDeleteTo);
            grpManualDelete.Controls.Add(dtpDeleteFrom);
            grpManualDelete.Controls.Add(btnCleanupNow);
            grpManualDelete.Controls.Add(rbDeleteBetweenDates);
            grpManualDelete.Controls.Add(btnDeleteBeforeDate);
            grpManualDelete.Controls.Add(dtpDeleteBefore);
            grpManualDelete.Controls.Add(rbDeleteBeforeDate);
            grpManualDelete.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpManualDelete.ForeColor = SystemColors.HotTrack;
            grpManualDelete.Location = new Point(46, 602);
            grpManualDelete.Name = "grpManualDelete";
            grpManualDelete.Size = new Size(1379, 351);
            grpManualDelete.TabIndex = 4;
            grpManualDelete.TabStop = false;
            grpManualDelete.Text = "🗑️الحذف اليدوي";
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.ForeColor = Color.BlueViolet;
            btnDeleteAll.Location = new Point(6, 216);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new Size(385, 58);
            btnDeleteAll.TabIndex = 12;
            btnDeleteAll.Text = "🗑حذف جميع السجلات";
            btnDeleteAll.UseVisualStyleBackColor = true;
            // 
            // btnDeleteRange
            // 
            btnDeleteRange.ForeColor = Color.LightCoral;
            btnDeleteRange.Location = new Point(1, 139);
            btnDeleteRange.Name = "btnDeleteRange";
            btnDeleteRange.Size = new Size(390, 58);
            btnDeleteRange.TabIndex = 11;
            btnDeleteRange.Text = "🗑حذف النطاق";
            btnDeleteRange.UseVisualStyleBackColor = true;
            // 
            // dtpDeleteTo
            // 
            dtpDeleteTo.Format = DateTimePickerFormat.Custom;
            dtpDeleteTo.Location = new Point(482, 143);
            dtpDeleteTo.Name = "dtpDeleteTo";
            dtpDeleteTo.Size = new Size(238, 51);
            dtpDeleteTo.TabIndex = 10;
            // 
            // dtpDeleteFrom
            // 
            dtpDeleteFrom.Format = DateTimePickerFormat.Custom;
            dtpDeleteFrom.Location = new Point(754, 143);
            dtpDeleteFrom.Name = "dtpDeleteFrom";
            dtpDeleteFrom.Size = new Size(261, 51);
            dtpDeleteFrom.TabIndex = 9;
            dtpDeleteFrom.Tag = "";
            // 
            // btnCleanupNow
            // 
            btnCleanupNow.Location = new Point(9, 287);
            btnCleanupNow.Name = "btnCleanupNow";
            btnCleanupNow.Size = new Size(382, 58);
            btnCleanupNow.TabIndex = 9;
            btnCleanupNow.Text = "\U0001f9f9تنظيف السجلات الآن";
            btnCleanupNow.UseVisualStyleBackColor = true;
            // 
            // rbDeleteBetweenDates
            // 
            rbDeleteBetweenDates.AutoSize = true;
            rbDeleteBetweenDates.ForeColor = SystemColors.ControlText;
            rbDeleteBetweenDates.Location = new Point(1079, 139);
            rbDeleteBetweenDates.Name = "rbDeleteBetweenDates";
            rbDeleteBetweenDates.Size = new Size(293, 50);
            rbDeleteBetweenDates.TabIndex = 8;
            rbDeleteBetweenDates.Text = "حذف بين تاريخين";
            rbDeleteBetweenDates.UseVisualStyleBackColor = true;
            // 
            // btnDeleteBeforeDate
            // 
            btnDeleteBeforeDate.ForeColor = Color.LightCoral;
            btnDeleteBeforeDate.Location = new Point(6, 53);
            btnDeleteBeforeDate.Name = "btnDeleteBeforeDate";
            btnDeleteBeforeDate.Size = new Size(385, 58);
            btnDeleteBeforeDate.TabIndex = 7;
            btnDeleteBeforeDate.Text = "🗑حذف";
            btnDeleteBeforeDate.UseVisualStyleBackColor = true;
            // 
            // dtpDeleteBefore
            // 
            dtpDeleteBefore.Format = DateTimePickerFormat.Custom;
            dtpDeleteBefore.Location = new Point(482, 66);
            dtpDeleteBefore.Name = "dtpDeleteBefore";
            dtpDeleteBefore.Size = new Size(238, 51);
            dtpDeleteBefore.TabIndex = 6;
            // 
            // rbDeleteBeforeDate
            // 
            rbDeleteBeforeDate.AutoSize = true;
            rbDeleteBeforeDate.Checked = true;
            rbDeleteBeforeDate.ForeColor = SystemColors.ControlText;
            rbDeleteBeforeDate.Location = new Point(817, 66);
            rbDeleteBeforeDate.Name = "rbDeleteBeforeDate";
            rbDeleteBeforeDate.Size = new Size(560, 50);
            rbDeleteBeforeDate.TabIndex = 5;
            rbDeleteBeforeDate.TabStop = true;
            rbDeleteBeforeDate.Text = "حذف السجلات الأقدم من تاريخ محدد";
            rbDeleteBeforeDate.UseVisualStyleBackColor = true;
            // 
            // grpDisplay
            // 
            grpDisplay.Controls.Add(label2);
            grpDisplay.Controls.Add(lblLogSizeValue);
            grpDisplay.Controls.Add(lblTodayLogsValue);
            grpDisplay.Controls.Add(lblLastCleanupByValue);
            grpDisplay.Controls.Add(numRefreshSeconds);
            grpDisplay.Controls.Add(lblRefreshSeconds);
            grpDisplay.Controls.Add(numMaxRows);
            grpDisplay.Controls.Add(lblMaxRows);
            grpDisplay.Controls.Add(chkAutoRefresh);
            grpDisplay.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDisplay.ForeColor = SystemColors.HotTrack;
            grpDisplay.Location = new Point(808, 149);
            grpDisplay.Name = "grpDisplay";
            grpDisplay.Size = new Size(608, 447);
            grpDisplay.TabIndex = 5;
            grpDisplay.TabStop = false;
            grpDisplay.Text = "👁️إعدادات العرض";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 301);
            label2.Name = "label2";
            label2.Size = new Size(117, 46);
            label2.TabIndex = 20;
            label2.Text = "label2";
            // 
            // lblLogSizeValue
            // 
            lblLogSizeValue.AutoSize = true;
            lblLogSizeValue.Location = new Point(51, 225);
            lblLogSizeValue.Name = "lblLogSizeValue";
            lblLogSizeValue.Size = new Size(117, 46);
            lblLogSizeValue.TabIndex = 19;
            lblLogSizeValue.Text = "label1";
            // 
            // lblTodayLogsValue
            // 
            lblTodayLogsValue.AutoSize = true;
            lblTodayLogsValue.Location = new Point(250, 274);
            lblTodayLogsValue.Name = "lblTodayLogsValue";
            lblTodayLogsValue.Size = new Size(305, 46);
            lblTodayLogsValue.TabIndex = 18;
            lblTodayLogsValue.Text = "إجمالي عمليات اليوم";
            // 
            // lblLastCleanupByValue
            // 
            lblLastCleanupByValue.AutoSize = true;
            lblLastCleanupByValue.Location = new Point(211, 218);
            lblLastCleanupByValue.Name = "lblLastCleanupByValue";
            lblLastCleanupByValue.Size = new Size(378, 46);
            lblLastCleanupByValue.TabIndex = 17;
            lblLastCleanupByValue.Text = "آخر مستخدم قام بالتنظيف";
            // 
            // numRefreshSeconds
            // 
            numRefreshSeconds.Location = new Point(35, 128);
            numRefreshSeconds.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            numRefreshSeconds.Minimum = new decimal(new int[] { 60, 0, 0, 0 });
            numRefreshSeconds.Name = "numRefreshSeconds";
            numRefreshSeconds.Size = new Size(137, 51);
            numRefreshSeconds.TabIndex = 6;
            numRefreshSeconds.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblRefreshSeconds
            // 
            lblRefreshSeconds.AutoSize = true;
            lblRefreshSeconds.ForeColor = SystemColors.ActiveCaptionText;
            lblRefreshSeconds.Location = new Point(201, 135);
            lblRefreshSeconds.Name = "lblRefreshSeconds";
            lblRefreshSeconds.Size = new Size(154, 46);
            lblRefreshSeconds.TabIndex = 5;
            lblRefreshSeconds.Text = "كل (ثانية)";
            // 
            // numMaxRows
            // 
            numMaxRows.Location = new Point(29, 46);
            numMaxRows.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numMaxRows.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numMaxRows.Name = "numMaxRows";
            numMaxRows.Size = new Size(137, 51);
            numMaxRows.TabIndex = 4;
            numMaxRows.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblMaxRows
            // 
            lblMaxRows.ForeColor = SystemColors.ActiveCaptionText;
            lblMaxRows.Location = new Point(201, 52);
            lblMaxRows.Name = "lblMaxRows";
            lblMaxRows.Size = new Size(401, 73);
            lblMaxRows.TabIndex = 3;
            lblMaxRows.Text = "الحد الأقصى للسجلات المعروضة";
            // 
            // chkAutoRefresh
            // 
            chkAutoRefresh.AutoSize = true;
            chkAutoRefresh.ForeColor = SystemColors.ActiveCaptionText;
            chkAutoRefresh.Location = new Point(352, 135);
            chkAutoRefresh.Name = "chkAutoRefresh";
            chkAutoRefresh.Size = new Size(244, 50);
            chkAutoRefresh.TabIndex = 0;
            chkAutoRefresh.Text = "تحديث تلقائي";
            chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // grpLoggingOptions
            // 
            grpLoggingOptions.Controls.Add(chkLogPrint);
            grpLoggingOptions.Controls.Add(chkLogExport);
            grpLoggingOptions.Controls.Add(chkLogSearchOperations);
            grpLoggingOptions.Controls.Add(chkLogViewOperations);
            grpLoggingOptions.Controls.Add(chkLogLogout);
            grpLoggingOptions.Controls.Add(chkLogLogin);
            grpLoggingOptions.Location = new Point(46, 959);
            grpLoggingOptions.Name = "grpLoggingOptions";
            grpLoggingOptions.Size = new Size(625, 360);
            grpLoggingOptions.TabIndex = 6;
            grpLoggingOptions.TabStop = false;
            grpLoggingOptions.Text = "خيارات التسجيل";
            // 
            // chkLogPrint
            // 
            chkLogPrint.AutoSize = true;
            chkLogPrint.Location = new Point(250, 320);
            chkLogPrint.Name = "chkLogPrint";
            chkLogPrint.Size = new Size(341, 45);
            chkLogPrint.TabIndex = 5;
            chkLogPrint.Text = "تسجيل عمليات الطباعة";
            chkLogPrint.UseVisualStyleBackColor = true;
            // 
            // chkLogExport
            // 
            chkLogExport.AutoSize = true;
            chkLogExport.Location = new Point(248, 269);
            chkLogExport.Name = "chkLogExport";
            chkLogExport.Size = new Size(343, 45);
            chkLogExport.TabIndex = 4;
            chkLogExport.Text = "تسجيل عمليات التصدير";
            chkLogExport.UseVisualStyleBackColor = true;
            // 
            // chkLogSearchOperations
            // 
            chkLogSearchOperations.AutoSize = true;
            chkLogSearchOperations.Location = new Point(274, 218);
            chkLogSearchOperations.Name = "chkLogSearchOperations";
            chkLogSearchOperations.Size = new Size(321, 45);
            chkLogSearchOperations.TabIndex = 3;
            chkLogSearchOperations.Text = "تسجيل عمليات البحث";
            chkLogSearchOperations.UseVisualStyleBackColor = true;
            // 
            // chkLogViewOperations
            // 
            chkLogViewOperations.AutoSize = true;
            chkLogViewOperations.Location = new Point(262, 167);
            chkLogViewOperations.Name = "chkLogViewOperations";
            chkLogViewOperations.Size = new Size(333, 45);
            chkLogViewOperations.TabIndex = 2;
            chkLogViewOperations.Text = "تسجيل عمليات العرض";
            chkLogViewOperations.UseVisualStyleBackColor = true;
            // 
            // chkLogLogout
            // 
            chkLogLogout.AutoSize = true;
            chkLogLogout.Location = new Point(171, 116);
            chkLogLogout.Name = "chkLogLogout";
            chkLogLogout.Size = new Size(420, 45);
            chkLogLogout.TabIndex = 1;
            chkLogLogout.Text = "تسجيل عمليات تسجيل الخروج";
            chkLogLogout.UseVisualStyleBackColor = true;
            // 
            // chkLogLogin
            // 
            chkLogLogin.AutoSize = true;
            chkLogLogin.Location = new Point(171, 65);
            chkLogLogin.Name = "chkLogLogin";
            chkLogLogin.Size = new Size(424, 45);
            chkLogLogin.TabIndex = 0;
            chkLogLogin.Text = "تسجيل عمليات تسجيل الدخول";
            chkLogLogin.UseVisualStyleBackColor = true;
            // 
            // grpInformation
            // 
            grpInformation.Controls.Add(lblOldestRecordValue);
            grpInformation.Controls.Add(lblNewestRecordValue);
            grpInformation.Controls.Add(lblLastCleanupValue);
            grpInformation.Controls.Add(lblDatabaseSizeValue);
            grpInformation.Controls.Add(lblCurrentLogCountValue);
            grpInformation.Controls.Add(lblLastCleanup);
            grpInformation.Controls.Add(lblOldestRecord);
            grpInformation.Controls.Add(lblNewestRecord);
            grpInformation.Controls.Add(lblDatabaseSize);
            grpInformation.Controls.Add(lblCurrentLogCount);
            grpInformation.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpInformation.ForeColor = SystemColors.HotTrack;
            grpInformation.Location = new Point(720, 959);
            grpInformation.Name = "grpInformation";
            grpInformation.Size = new Size(704, 360);
            grpInformation.TabIndex = 7;
            grpInformation.TabStop = false;
            grpInformation.Text = "ℹ️معلومات";
            grpInformation.UseWaitCursor = true;
            // 
            // lblOldestRecordValue
            // 
            lblOldestRecordValue.AutoSize = true;
            lblOldestRecordValue.Location = new Point(107, 191);
            lblOldestRecordValue.Name = "lblOldestRecordValue";
            lblOldestRecordValue.Size = new Size(88, 46);
            lblOldestRecordValue.TabIndex = 16;
            lblOldestRecordValue.Text = "الرقم";
            lblOldestRecordValue.UseWaitCursor = true;
            // 
            // lblNewestRecordValue
            // 
            lblNewestRecordValue.AutoSize = true;
            lblNewestRecordValue.Location = new Point(107, 244);
            lblNewestRecordValue.Name = "lblNewestRecordValue";
            lblNewestRecordValue.Size = new Size(88, 46);
            lblNewestRecordValue.TabIndex = 15;
            lblNewestRecordValue.Text = "الرقم";
            lblNewestRecordValue.UseWaitCursor = true;
            // 
            // lblLastCleanupValue
            // 
            lblLastCleanupValue.AutoSize = true;
            lblLastCleanupValue.Location = new Point(107, 296);
            lblLastCleanupValue.Name = "lblLastCleanupValue";
            lblLastCleanupValue.Size = new Size(88, 46);
            lblLastCleanupValue.TabIndex = 14;
            lblLastCleanupValue.Text = "الرقم";
            lblLastCleanupValue.UseWaitCursor = true;
            // 
            // lblDatabaseSizeValue
            // 
            lblDatabaseSizeValue.AutoSize = true;
            lblDatabaseSizeValue.Location = new Point(107, 123);
            lblDatabaseSizeValue.Name = "lblDatabaseSizeValue";
            lblDatabaseSizeValue.Size = new Size(88, 46);
            lblDatabaseSizeValue.TabIndex = 13;
            lblDatabaseSizeValue.Text = "الرقم";
            lblDatabaseSizeValue.UseWaitCursor = true;
            // 
            // lblCurrentLogCountValue
            // 
            lblCurrentLogCountValue.AutoSize = true;
            lblCurrentLogCountValue.Location = new Point(117, 74);
            lblCurrentLogCountValue.Name = "lblCurrentLogCountValue";
            lblCurrentLogCountValue.Size = new Size(88, 46);
            lblCurrentLogCountValue.TabIndex = 12;
            lblCurrentLogCountValue.Text = "الرقم";
            lblCurrentLogCountValue.UseWaitCursor = true;
            // 
            // lblLastCleanup
            // 
            lblLastCleanup.AutoSize = true;
            lblLastCleanup.ForeColor = SystemColors.ControlText;
            lblLastCleanup.Location = new Point(360, 296);
            lblLastCleanup.Name = "lblLastCleanup";
            lblLastCleanup.Size = new Size(185, 46);
            lblLastCleanup.TabIndex = 11;
            lblLastCleanup.Text = "آخر تنظيف :";
            lblLastCleanup.UseWaitCursor = true;
            // 
            // lblOldestRecord
            // 
            lblOldestRecord.AutoSize = true;
            lblOldestRecord.ForeColor = SystemColors.ControlText;
            lblOldestRecord.Location = new Point(377, 191);
            lblOldestRecord.Name = "lblOldestRecord";
            lblOldestRecord.Size = new Size(181, 46);
            lblOldestRecord.TabIndex = 10;
            lblOldestRecord.Text = "أقدم سجل :";
            lblOldestRecord.UseWaitCursor = true;
            // 
            // lblNewestRecord
            // 
            lblNewestRecord.AutoSize = true;
            lblNewestRecord.ForeColor = SystemColors.ControlText;
            lblNewestRecord.Location = new Point(360, 244);
            lblNewestRecord.Name = "lblNewestRecord";
            lblNewestRecord.Size = new Size(195, 46);
            lblNewestRecord.TabIndex = 9;
            lblNewestRecord.Text = "أحدث سجل :";
            lblNewestRecord.UseWaitCursor = true;
            // 
            // lblDatabaseSize
            // 
            lblDatabaseSize.AutoSize = true;
            lblDatabaseSize.ForeColor = SystemColors.ControlText;
            lblDatabaseSize.Location = new Point(302, 123);
            lblDatabaseSize.Name = "lblDatabaseSize";
            lblDatabaseSize.Size = new Size(289, 46);
            lblDatabaseSize.TabIndex = 8;
            lblDatabaseSize.Text = "حجم سجل التدقيق :";
            lblDatabaseSize.UseWaitCursor = true;
            // 
            // lblCurrentLogCount
            // 
            lblCurrentLogCount.AutoSize = true;
            lblCurrentLogCount.ForeColor = SystemColors.ControlText;
            lblCurrentLogCount.Location = new Point(302, 74);
            lblCurrentLogCount.Name = "lblCurrentLogCount";
            lblCurrentLogCount.Size = new Size(317, 46);
            lblCurrentLogCount.TabIndex = 7;
            lblCurrentLogCount.Text = "عدد السجلات الحالية :";
            lblCurrentLogCount.UseWaitCursor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.RoyalBlue;
            btnSave.Location = new Point(178, 1325);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(188, 58);
            btnSave.TabIndex = 8;
            btnSave.Text = "حفظ💾";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnRestoreDefaults
            // 
            btnRestoreDefaults.Location = new Point(637, 1325);
            btnRestoreDefaults.Name = "btnRestoreDefaults";
            btnRestoreDefaults.Size = new Size(293, 58);
            btnRestoreDefaults.TabIndex = 9;
            btnRestoreDefaults.Text = "استعادة الافتراضي↺";
            btnRestoreDefaults.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(1231, 1325);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(188, 58);
            btnClose.TabIndex = 10;
            btnClose.Text = "إغلاق✖";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(46, 88);
            panel1.Name = "panel1";
            panel1.Size = new Size(1370, 55);
            panel1.TabIndex = 11;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9.900001F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.HotTrack;
            lblTitle.Location = new Point(981, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(389, 46);
            lblTitle.TabIndex = 8;
            lblTitle.Text = " ⚙ إعدادات سجل التدقيق";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // metroToolTip1
            // 
            metroToolTip1.BackColor = Color.White;
            metroToolTip1.BorderColor = Color.FromArgb(204, 204, 204);
            metroToolTip1.ForeColor = Color.FromArgb(170, 170, 170);
            metroToolTip1.IsDerivedStyle = true;
            metroToolTip1.OwnerDraw = true;
            metroToolTip1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroToolTip1.StyleManager = null;
            metroToolTip1.ThemeAuthor = "Taiizor";
            metroToolTip1.ThemeName = "MetroLight";
            // 
            // FRM_AUDIT_LOG_Settings
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1512, 1389);
            Controls.Add(panel1);
            Controls.Add(btnClose);
            Controls.Add(btnRestoreDefaults);
            Controls.Add(btnSave);
            Controls.Add(grpInformation);
            Controls.Add(grpLoggingOptions);
            Controls.Add(grpDisplay);
            Controls.Add(grpManualDelete);
            Controls.Add(grpRetentionPolicy);
            Name = "FRM_AUDIT_LOG_Settings";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = " ⚙ إعدادات سجل التدقيق";
            grpRetentionPolicy.ResumeLayout(false);
            grpRetentionPolicy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxDatabaseSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRetentionDays).EndInit();
            grpManualDelete.ResumeLayout(false);
            grpManualDelete.PerformLayout();
            grpDisplay.ResumeLayout(false);
            grpDisplay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRefreshSeconds).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxRows).EndInit();
            grpLoggingOptions.ResumeLayout(false);
            grpLoggingOptions.PerformLayout();
            grpInformation.ResumeLayout(false);
            grpInformation.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpRetentionPolicy;
        private Label lblRetentionDays;
        private NumericUpDown numRetentionDays;
        private CheckBox chkEnableAutoCleanup;
        private Label lblRetentionNote;
        private GroupBox grpManualDelete;
        private RadioButton rbDeleteBetweenDates;
        private Button btnDeleteBeforeDate;
        private DateTimePicker dtpDeleteBefore;
        private RadioButton rbDeleteBeforeDate;
        private Button btnDeleteAll;
        private Button btnDeleteRange;
        private DateTimePicker dtpDeleteTo;
        private DateTimePicker dtpDeleteFrom;
        private GroupBox grpDisplay;
        private Label lblMaxRows;
        private CheckBox chkAutoRefresh;
        private NumericUpDown numMaxRows;
        private NumericUpDown numRefreshSeconds;
        private Label lblRefreshSeconds;
        private GroupBox grpLoggingOptions;
        private CheckBox chkLogLogin;
        private CheckBox chkLogPrint;
        private CheckBox chkLogExport;
        private CheckBox chkLogSearchOperations;
        private CheckBox chkLogViewOperations;
        private CheckBox chkLogLogout;
        private GroupBox grpInformation;
        private Label lblOldestRecord;
        private Label lblNewestRecord;
        private Label lblDatabaseSize;
        private Label lblCurrentLogCount;
        private Button btnCleanupNow;
        private Label lblLastCleanup;
        private Button btnSave;
        private Button btnRestoreDefaults;
        private Button btnClose;
        private CheckBox chkBackupBeforeDelete;
        private NumericUpDown numMaxDatabaseSize;
        private Label lblMaxDatabaseSize;
        private CheckBox chkAdminOnlyDelete;
        private Panel panel1;
        private Label lblTitle;
        private System.Windows.Forms.Timer tmrAutoRefresh;
        private ErrorProvider errorProvider1;
        private ReaLTaiizor.Controls.MetroToolTip metroToolTip1;
        private ToolTip toolTip1;
        private Label lblOldestRecordValue;
        private Label lblNewestRecordValue;
        private Label lblLastCleanupValue;
        private Label lblDatabaseSizeValue;
        private Label lblCurrentLogCountValue;
        private Label lblTodayLogsValue;
        private Label lblLastCleanupByValue;
        private Label label2;
        private Label lblLogSizeValue;
    }
}