namespace project_management_sales_sys.PL
{
    partial class FRM_CONFIG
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
            panel1 = new Panel();
            panel3 = new Panel();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            lblViewsCountValue = new Label();
            lblDbSizeValue = new Label();
            lblProceduresCountValue = new Label();
            lblTablesCountValue = new Label();
            lblDbNameValue = new Label();
            label16 = new Label();
            panel7 = new Panel();
            btnTestConnection = new Button();
            btnExit = new Button();
            btnSave = new Button();
            panel2 = new Panel();
            chkTestConnectionOnStartup = new CheckBox();
            chkAutoReconnect = new CheckBox();
            chkRememberCredentials = new CheckBox();
            chkEncryptConnectionString = new CheckBox();
            chkTrustServerCertificate = new CheckBox();
            chkEncryptConnection = new CheckBox();
            label6 = new Label();
            panel5 = new Panel();
            btnTogglePwd = new Label();
            label7 = new Label();
            label4 = new Label();
            rbSQL = new RadioButton();
            txtPWD = new TextBox();
            rbWindows = new RadioButton();
            txtID = new TextBox();
            label5 = new Label();
            label3 = new Label();
            Server = new Panel();
            cmdDatabaseLast = new ComboBox();
            label22 = new Label();
            label15 = new Label();
            cmbSecurityProtocol = new ComboBox();
            label11 = new Label();
            label14 = new Label();
            label13 = new Label();
            lblStatusText = new Label();
            pictureBox1 = new PictureBox();
            cmbConnectionType = new ComboBox();
            Server1 = new Panel();
            cmbDatabase = new ComboBox();
            label12 = new Label();
            label10 = new Label();
            numport = new NumericUpDown();
            label2 = new Label();
            label9 = new Label();
            label8 = new Label();
            txtServerIp = new TextBox();
            combintance = new ComboBox();
            txtServer = new TextBox();
            ServerInformation = new Label();
            panel4 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel7.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            Server.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            Server1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numport).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(Server);
            panel1.Controls.Add(Server1);
            panel1.Location = new Point(4, 78);
            panel1.Name = "panel1";
            panel1.Size = new Size(1627, 918);
            panel1.TabIndex = 17;
            panel1.Paint += panel1_Paint;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label21);
            panel3.Controls.Add(label20);
            panel3.Controls.Add(label19);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(lblViewsCountValue);
            panel3.Controls.Add(lblDbSizeValue);
            panel3.Controls.Add(lblProceduresCountValue);
            panel3.Controls.Add(lblTablesCountValue);
            panel3.Controls.Add(lblDbNameValue);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(panel7);
            panel3.Location = new Point(299, 613);
            panel3.Name = "panel3";
            panel3.Size = new Size(1324, 302);
            panel3.TabIndex = 26;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(425, 110);
            label21.Margin = new Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new Size(228, 25);
            label21.TabIndex = 41;
            label21.Text = "👁️عدد المشاهدات (Views)";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(455, 63);
            label20.Margin = new Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new Size(198, 25);
            label20.TabIndex = 40;
            label20.Text = "⚙️عدد الإجراءات المخزنة";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(505, 13);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(126, 25);
            label19.TabIndex = 39;
            label19.Text = "📋عدد الجداول";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(1008, 110);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(178, 25);
            label18.TabIndex = 38;
            label18.Text = "💾حجم قاعدة البيانات";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(1014, 63);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(172, 25);
            label17.TabIndex = 37;
            label17.Text = "🗄️اسم قاعدة البيانات";
            // 
            // lblViewsCountValue
            // 
            lblViewsCountValue.AutoSize = true;
            lblViewsCountValue.Location = new Point(200, 110);
            lblViewsCountValue.Margin = new Padding(4, 0, 4, 0);
            lblViewsCountValue.Name = "lblViewsCountValue";
            lblViewsCountValue.Size = new Size(108, 25);
            lblViewsCountValue.TabIndex = 36;
            lblViewsCountValue.Text = "حاله الاتصال";
            // 
            // lblDbSizeValue
            // 
            lblDbSizeValue.AutoSize = true;
            lblDbSizeValue.Location = new Point(832, 110);
            lblDbSizeValue.Margin = new Padding(4, 0, 4, 0);
            lblDbSizeValue.Name = "lblDbSizeValue";
            lblDbSizeValue.Size = new Size(108, 25);
            lblDbSizeValue.TabIndex = 35;
            lblDbSizeValue.Text = "حاله الاتصال";
            // 
            // lblProceduresCountValue
            // 
            lblProceduresCountValue.AutoSize = true;
            lblProceduresCountValue.Location = new Point(200, 63);
            lblProceduresCountValue.Margin = new Padding(4, 0, 4, 0);
            lblProceduresCountValue.Name = "lblProceduresCountValue";
            lblProceduresCountValue.Size = new Size(108, 25);
            lblProceduresCountValue.TabIndex = 34;
            lblProceduresCountValue.Text = "حاله الاتصال";
            // 
            // lblTablesCountValue
            // 
            lblTablesCountValue.AutoSize = true;
            lblTablesCountValue.Location = new Point(200, 13);
            lblTablesCountValue.Margin = new Padding(4, 0, 4, 0);
            lblTablesCountValue.Name = "lblTablesCountValue";
            lblTablesCountValue.Size = new Size(108, 25);
            lblTablesCountValue.TabIndex = 33;
            lblTablesCountValue.Text = "حاله الاتصال";
            // 
            // lblDbNameValue
            // 
            lblDbNameValue.AutoSize = true;
            lblDbNameValue.Location = new Point(829, 63);
            lblDbNameValue.Margin = new Padding(4, 0, 4, 0);
            lblDbNameValue.Name = "lblDbNameValue";
            lblDbNameValue.Size = new Size(111, 25);
            lblDbNameValue.TabIndex = 32;
            lblDbNameValue.Text = "اسم القاعده ";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = SystemColors.MenuHighlight;
            label16.Location = new Point(968, 13);
            label16.Name = "label16";
            label16.Size = new Size(216, 25);
            label16.TabIndex = 28;
            label16.Text = "📊معلومات قاعدة البيانات";
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlLightLight;
            panel7.Controls.Add(btnTestConnection);
            panel7.Controls.Add(btnExit);
            panel7.Controls.Add(btnSave);
            panel7.Location = new Point(0, 212);
            panel7.Name = "panel7";
            panel7.Size = new Size(1854, 88);
            panel7.TabIndex = 21;
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = SystemColors.ControlLightLight;
            btnTestConnection.ForeColor = SystemColors.ActiveCaptionText;
            btnTestConnection.Location = new Point(980, 21);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(258, 61);
            btnTestConnection.TabIndex = 21;
            btnTestConnection.Text = "فحص الاتصال🔄";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.ControlLightLight;
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(319, 19);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(273, 55);
            btnExit.TabIndex = 15;
            btnExit.Text = "خروج❌";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ControlLightLight;
            btnSave.ForeColor = SystemColors.ActiveCaptionText;
            btnSave.Location = new Point(642, 21);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(256, 53);
            btnSave.TabIndex = 14;
            btnSave.Text = "حفظ الإعدادات💾";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FloralWhite;
            panel2.Controls.Add(chkTestConnectionOnStartup);
            panel2.Controls.Add(chkAutoReconnect);
            panel2.Controls.Add(chkRememberCredentials);
            panel2.Controls.Add(chkEncryptConnectionString);
            panel2.Controls.Add(chkTrustServerCertificate);
            panel2.Controls.Add(chkEncryptConnection);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(299, 328);
            panel2.Name = "panel2";
            panel2.Size = new Size(643, 279);
            panel2.TabIndex = 24;
            // 
            // chkTestConnectionOnStartup
            // 
            chkTestConnectionOnStartup.AutoSize = true;
            chkTestConnectionOnStartup.Location = new Point(278, 232);
            chkTestConnectionOnStartup.Name = "chkTestConnectionOnStartup";
            chkTestConnectionOnStartup.Size = new Size(318, 29);
            chkTestConnectionOnStartup.TabIndex = 37;
            chkTestConnectionOnStartup.Text = "✔لتحقق من الاتصال عند بدء البرنامج";
            chkTestConnectionOnStartup.UseVisualStyleBackColor = true;
            // 
            // chkAutoReconnect
            // 
            chkAutoReconnect.AutoSize = true;
            chkAutoReconnect.Location = new Point(386, 197);
            chkAutoReconnect.Name = "chkAutoReconnect";
            chkAutoReconnect.Size = new Size(210, 29);
            chkAutoReconnect.TabIndex = 36;
            chkAutoReconnect.Text = "🔄إعادة الاتصال تلقائياً";
            chkAutoReconnect.UseVisualStyleBackColor = true;
            // 
            // chkRememberCredentials
            // 
            chkRememberCredentials.AutoSize = true;
            chkRememberCredentials.Checked = true;
            chkRememberCredentials.CheckState = CheckState.Checked;
            chkRememberCredentials.Location = new Point(396, 162);
            chkRememberCredentials.Name = "chkRememberCredentials";
            chkRememberCredentials.Size = new Size(200, 29);
            chkRememberCredentials.TabIndex = 35;
            chkRememberCredentials.Text = "👤تذكر بيانات الاعتماد";
            chkRememberCredentials.UseVisualStyleBackColor = true;
            // 
            // chkEncryptConnectionString
            // 
            chkEncryptConnectionString.AutoSize = true;
            chkEncryptConnectionString.Checked = true;
            chkEncryptConnectionString.CheckState = CheckState.Checked;
            chkEncryptConnectionString.Location = new Point(211, 127);
            chkEncryptConnectionString.Name = "chkEncryptConnectionString";
            chkEncryptConnectionString.Size = new Size(385, 29);
            chkEncryptConnectionString.TabIndex = 34;
            chkEncryptConnectionString.Text = "🔐تشفير سلسلة الاتصال عند الحفظ (DPAPI)";
            chkEncryptConnectionString.UseVisualStyleBackColor = true;
            // 
            // chkTrustServerCertificate
            // 
            chkTrustServerCertificate.AutoSize = true;
            chkTrustServerCertificate.Checked = true;
            chkTrustServerCertificate.CheckState = CheckState.Checked;
            chkTrustServerCertificate.Location = new Point(170, 92);
            chkTrustServerCertificate.Name = "chkTrustServerCertificate";
            chkTrustServerCertificate.Size = new Size(426, 29);
            chkTrustServerCertificate.TabIndex = 33;
            chkTrustServerCertificate.Text = "🛡الثقة بشهادة الخادم (Trust Server Certificate)";
            chkTrustServerCertificate.UseVisualStyleBackColor = true;
            // 
            // chkEncryptConnection
            // 
            chkEncryptConnection.AutoSize = true;
            chkEncryptConnection.Checked = true;
            chkEncryptConnection.CheckState = CheckState.Checked;
            chkEncryptConnection.Location = new Point(346, 57);
            chkEncryptConnection.Name = "chkEncryptConnection";
            chkEncryptConnection.Size = new Size(250, 29);
            chkEncryptConnection.TabIndex = 32;
            chkEncryptConnection.Text = "🔒تشفير الاتصال (Encrypt)";
            chkEncryptConnection.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Highlight;
            label6.Location = new Point(456, 10);
            label6.Name = "label6";
            label6.Size = new Size(175, 32);
            label6.TabIndex = 1;
            label6.Text = "🛡 خيارات الأمان";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FloralWhite;
            panel5.Controls.Add(btnTogglePwd);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(rbSQL);
            panel5.Controls.Add(txtPWD);
            panel5.Controls.Add(rbWindows);
            panel5.Controls.Add(txtID);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(298, 8);
            panel5.Name = "panel5";
            panel5.Size = new Size(644, 308);
            panel5.TabIndex = 15;
            // 
            // btnTogglePwd
            // 
            btnTogglePwd.AutoSize = true;
            btnTogglePwd.Location = new Point(7, 368);
            btnTogglePwd.Name = "btnTogglePwd";
            btnTogglePwd.Size = new Size(34, 25);
            btnTogglePwd.TabIndex = 22;
            btnTogglePwd.Text = "👁";
            btnTogglePwd.Click += btnTogglePwd_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.MenuHighlight;
            label7.Location = new Point(524, 8);
            label7.Name = "label7";
            label7.Size = new Size(108, 32);
            label7.TabIndex = 25;
            label7.Text = "المصادقة";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(495, 56);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(124, 25);
            label4.TabIndex = 3;
            label4.Text = "طريقة الولوج:";
            // 
            // rbSQL
            // 
            rbSQL.AutoSize = true;
            rbSQL.Location = new Point(244, 84);
            rbSQL.Name = "rbSQL";
            rbSQL.Size = new Size(268, 29);
            rbSQL.TabIndex = 7;
            rbSQL.TabStop = true;
            rbSQL.Text = "SQL Server Authentication";
            rbSQL.UseVisualStyleBackColor = true;
            rbSQL.CheckedChanged += rbSQL_CheckedChanged;
            // 
            // txtPWD
            // 
            txtPWD.Location = new Point(29, 197);
            txtPWD.Name = "txtPWD";
            txtPWD.ReadOnly = true;
            txtPWD.Size = new Size(413, 32);
            txtPWD.TabIndex = 12;
            txtPWD.TextChanged += txtPWD_TextChanged;
            // 
            // rbWindows
            // 
            rbWindows.AutoSize = true;
            rbWindows.Location = new Point(259, 119);
            rbWindows.Name = "rbWindows";
            rbWindows.Size = new Size(253, 29);
            rbWindows.TabIndex = 6;
            rbWindows.TabStop = true;
            rbWindows.Text = "Windows Authentication";
            rbWindows.UseVisualStyleBackColor = true;
            rbWindows.CheckedChanged += rbWindows_CheckedChanged;
            // 
            // txtID
            // 
            txtID.Location = new Point(29, 162);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(413, 32);
            txtID.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(484, 207);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(118, 25);
            label5.TabIndex = 9;
            label5.Text = "🔒كلمة المرور";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(462, 162);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 8;
            label3.Text = "👤اسم المستخدم";
            // 
            // Server
            // 
            Server.BackColor = Color.FloralWhite;
            Server.Controls.Add(cmdDatabaseLast);
            Server.Controls.Add(label22);
            Server.Controls.Add(label15);
            Server.Controls.Add(cmbSecurityProtocol);
            Server.Controls.Add(label11);
            Server.Controls.Add(label14);
            Server.Controls.Add(label13);
            Server.Controls.Add(lblStatusText);
            Server.Controls.Add(pictureBox1);
            Server.Controls.Add(cmbConnectionType);
            Server.Location = new Point(948, 328);
            Server.Name = "Server";
            Server.Size = new Size(675, 284);
            Server.TabIndex = 22;
            // 
            // cmdDatabaseLast
            // 
            cmdDatabaseLast.FormattingEnabled = true;
            cmdDatabaseLast.Location = new Point(31, 98);
            cmdDatabaseLast.Name = "cmdDatabaseLast";
            cmdDatabaseLast.Size = new Size(496, 33);
            cmdDatabaseLast.TabIndex = 36;
            cmdDatabaseLast.SelectedIndexChanged += cmdDatabaseLast_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(534, 101);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(135, 25);
            label22.TabIndex = 32;
            label22.Text = "🗄️قواعد البيانات";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(639, 374);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(108, 25);
            label15.TabIndex = 31;
            label15.Text = "حاله الاتصال";
            // 
            // cmbSecurityProtocol
            // 
            cmbSecurityProtocol.FormattingEnabled = true;
            cmbSecurityProtocol.Items.AddRange(new object[] { "None (Standard)", "SSL/TLS Encrypted" });
            cmbSecurityProtocol.Location = new Point(31, 147);
            cmbSecurityProtocol.Name = "cmbSecurityProtocol";
            cmbSecurityProtocol.Size = new Size(496, 33);
            cmbSecurityProtocol.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(556, 141);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(100, 50);
            label11.TabIndex = 31;
            label11.Text = "🛡️بروتوكول\r\n الأمان";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(559, 57);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(104, 25);
            label14.TabIndex = 30;
            label14.Text = "نوع الاتصال";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.MenuHighlight;
            label13.Location = new Point(540, 0);
            label13.Name = "label13";
            label13.Size = new Size(129, 32);
            label13.TabIndex = 27;
            label13.Text = "نوع الاتصال";
            // 
            // lblStatusText
            // 
            lblStatusText.AutoSize = true;
            lblStatusText.Location = new Point(290, 374);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(65, 25);
            lblStatusText.TabIndex = 26;
            lblStatusText.Text = "label7";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(62, 374);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 85);
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // cmbConnectionType
            // 
            cmbConnectionType.FormattingEnabled = true;
            cmbConnectionType.Items.AddRange(new object[] { "Direct Connection (Local)", "Remote Connection (Tailscale VPN)" });
            cmbConnectionType.Location = new Point(29, 50);
            cmbConnectionType.Name = "cmbConnectionType";
            cmbConnectionType.Size = new Size(498, 33);
            cmbConnectionType.TabIndex = 8;
            cmbConnectionType.SelectedIndexChanged += cmbConnectionType_SelectedIndexChanged;
            // 
            // Server1
            // 
            Server1.BackColor = Color.FloralWhite;
            Server1.Controls.Add(cmbDatabase);
            Server1.Controls.Add(label12);
            Server1.Controls.Add(label10);
            Server1.Controls.Add(numport);
            Server1.Controls.Add(label2);
            Server1.Controls.Add(label9);
            Server1.Controls.Add(label8);
            Server1.Controls.Add(txtServerIp);
            Server1.Controls.Add(combintance);
            Server1.Controls.Add(txtServer);
            Server1.Controls.Add(ServerInformation);
            Server1.ForeColor = SystemColors.ActiveCaptionText;
            Server1.Location = new Point(948, 8);
            Server1.Name = "Server1";
            Server1.Size = new Size(676, 308);
            Server1.TabIndex = 14;
            // 
            // cmbDatabase
            // 
            cmbDatabase.FormattingEnabled = true;
            cmbDatabase.Location = new Point(31, 191);
            cmbDatabase.Name = "cmbDatabase";
            cmbDatabase.Size = new Size(498, 33);
            cmbDatabase.TabIndex = 35;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(557, 240);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(114, 25);
            label12.TabIndex = 32;
            label12.Text = "🔌رقم البورت";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(540, 149);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(131, 25);
            label10.TabIndex = 30;
            label10.Text = "🌐عنوان الخادم";
            // 
            // numport
            // 
            numport.Location = new Point(29, 238);
            numport.Margin = new Padding(1);
            numport.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numport.Name = "numport";
            numport.Size = new Size(500, 32);
            numport.TabIndex = 7;
            numport.Value = new decimal(new int[] { 1433, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(536, 191);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(135, 25);
            label2.TabIndex = 1;
            label2.Text = "🗄️قاعدة البيانات";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(553, 107);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(118, 25);
            label9.TabIndex = 29;
            label9.Text = "💻اسم المثيل";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(552, 46);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(119, 25);
            label8.TabIndex = 28;
            label8.Text = "🖥️اسم الخادم";
            // 
            // txtServerIp
            // 
            txtServerIp.Location = new Point(29, 146);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(498, 32);
            txtServerIp.TabIndex = 12;
            // 
            // combintance
            // 
            combintance.FormattingEnabled = true;
            combintance.Location = new Point(29, 104);
            combintance.Name = "combintance";
            combintance.Size = new Size(498, 33);
            combintance.TabIndex = 10;
            // 
            // txtServer
            // 
            txtServer.Location = new Point(29, 51);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(498, 32);
            txtServer.TabIndex = 4;
            // 
            // ServerInformation
            // 
            ServerInformation.AutoSize = true;
            ServerInformation.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ServerInformation.ForeColor = SystemColors.MenuHighlight;
            ServerInformation.Location = new Point(536, -2);
            ServerInformation.Name = "ServerInformation";
            ServerInformation.Size = new Size(139, 32);
            ServerInformation.TabIndex = 12;
            ServerInformation.Text = "بيانات الخادم";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label1);
            panel4.Location = new Point(4, 911);
            panel4.Name = "panel4";
            panel4.Size = new Size(1581, 62);
            panel4.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Right;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(1459, 0);
            label1.Name = "label1";
            label1.Size = new Size(122, 25);
            label1.TabIndex = 2;
            label1.Text = "بيانات الحساب";
            // 
            // FRM_CONFIG
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1343, 1008);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Font = new Font("Segoe UI", 11.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FRM_CONFIG";
            Padding = new Padding(4, 78, 4, 4);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Sizable = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "اعدادات اتصال الخادم";
            Load += FRM_CONFIG_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel7.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            Server.ResumeLayout(false);
            Server.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            Server1.ResumeLayout(false);
            Server1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numport).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label ServerInformation;
        private Panel Server1;
        private GroupBox groupSERVERSITING;
        private Panel Server;
        private TextBox txtServer;
        private TextBox txtServerIp;
        private ComboBox combintance;
        private NumericUpDown numport;
        private Panel panel5;
        private Label lblServerIp;
        private Label lblPort;
        private Panel panel3;
        private Panel panel7;
        private Button btnExit;
        private TextBox txtID;
        private TextBox txtPWD;
        private Button btnSave;
        private Label label5;
        private Label label3;
        private Panel panel4;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private Label label4;
        private RadioButton rbWindows;
        private RadioButton rbSQL;
        private Label label6;
        private Button btnTestConnection;
        private ComboBox cmbConnectionType;
        private ComboBox cmbSecurityProtocol;
        private Label lblStatusText;
        private PictureBox pictureBox1;
        private Label label7;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label12;
        private Label label11;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label btnTogglePwd;
        private CheckBox chkTrustServerCertificate;
        private CheckBox chkEncryptConnection;
        private CheckBox chkTestConnectionOnStartup;
        private CheckBox chkAutoReconnect;
        private CheckBox chkRememberCredentials;
        private CheckBox chkEncryptConnectionString;
        private ComboBox cmbDatabase;
        private Label lblViewsCountValue;
        private Label lblDbSizeValue;
        private Label lblProceduresCountValue;
        private Label lblTablesCountValue;
        private Label lblDbNameValue;
        private Label label16;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label22;
        private ComboBox cmdDatabaseLast;
        //  private Label lblStatusText;
        //  private Label lblStatusText;
        //  private Button lblPort;
        //  private Button lblServerIp;
    }
}