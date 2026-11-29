using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Windows.Media.TextFormatting;
using project_management_sales_sys.BL;

namespace project_management_sales_sys.PL
{
    partial class FRM_SUPPLIERS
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
            btnClear = new FontAwesome.Sharp.IconButton();
            btnSave = new FontAwesome.Sharp.IconButton();
            btnEdit = new FontAwesome.Sharp.IconButton();
            btnCancel = new FontAwesome.Sharp.IconButton();
            btnSearch = new FontAwesome.Sharp.IconButton();
            TxtSearch = new TextBox();
            txtSupplierCode = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtSupplierName = new TextBox();
            label3 = new Label();
            txtTaxNumber = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtContactPerson = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtCreditLimit = new TextBox();
            txtAddress = new TextBox();
            groupBox1 = new GroupBox();
            panel5 = new Panel();
            IbtnExit = new FontAwesome.Sharp.IconButton();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel4 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel2 = new Panel();
            chkToggleDetails = new MaterialCheckbox();
            ChkbxViewActive = new MaterialCheckbox();
            panel3 = new Panel();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            chkIsActive = new MaterialCheckbox();
            Pnl_Dgv = new Panel();
            dgvSuppliers = new DataGridView();
            groupBox1.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            Pnl_Dgv.SuspendLayout();
            ((ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.Window;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderColor = Color.Blue;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Black;
            btnClear.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnClear.IconColor = Color.FromArgb(0, 192, 0);
            btnClear.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnClear.IconSize = 32;
            btnClear.Location = new Point(2, 2);
            btnClear.Margin = new Padding(2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 43);
            btnClear.TabIndex = 12;
            btnClear.Text = "جديد";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.Window;
            btnSave.Dock = DockStyle.Fill;
            btnSave.FlatAppearance.BorderColor = Color.Blue;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Times New Roman", 13.8F);
            btnSave.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnSave.IconColor = SystemColors.Highlight;
            btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSave.IconSize = 32;
            btnSave.Location = new Point(3, 50);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(128, 41);
            btnSave.TabIndex = 9;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.Window;
            btnEdit.Dock = DockStyle.Fill;
            btnEdit.FlatAppearance.BorderColor = Color.Blue;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Times New Roman", 13.8F);
            btnEdit.ForeColor = Color.Black;
            btnEdit.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnEdit.IconColor = Color.Black;
            btnEdit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEdit.IconSize = 32;
            btnEdit.Location = new Point(3, 97);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(128, 41);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "تعديل";
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.Window;
            btnCancel.Dock = DockStyle.Fill;
            btnCancel.FlatAppearance.BorderColor = Color.Blue;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Times New Roman", 13.8F);
            btnCancel.IconChar = FontAwesome.Sharp.IconChar.Cancel;
            btnCancel.IconColor = Color.Red;
            btnCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancel.IconSize = 32;
            btnCancel.Location = new Point(3, 144);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(128, 42);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "الغاء";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DodgerBlue;
            btnSearch.Dock = DockStyle.Right;
            btnSearch.FlatAppearance.BorderColor = Color.Blue;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnSearch.IconColor = Color.White;
            btnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSearch.IconSize = 32;
            btnSearch.ImageAlign = ContentAlignment.MiddleRight;
            btnSearch.Location = new Point(519, 0);
            btnSearch.Margin = new Padding(2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(44, 36);
            btnSearch.TabIndex = 54;
            btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            btnSearch.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // TxtSearch
            // 
            TxtSearch.Dock = DockStyle.Fill;
            TxtSearch.Font = new Font("Segoe UI", 14F);
            TxtSearch.Location = new Point(0, 0);
            TxtSearch.Name = "TxtSearch";
            TxtSearch.PlaceholderText = "   بحث عن مورد  ";
            TxtSearch.Size = new Size(519, 39);
            TxtSearch.TabIndex = 74;
            TxtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // txtSupplierCode
            // 
            txtSupplierCode.Dock = DockStyle.Fill;
            txtSupplierCode.Location = new Point(439, 3);
            txtSupplierCode.Name = "txtSupplierCode";
            txtSupplierCode.PlaceholderText = "SUP-001";
            txtSupplierCode.ReadOnly = true;
            txtSupplierCode.Size = new Size(298, 27);
            txtSupplierCode.TabIndex = 59;
            txtSupplierCode.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(743, 0);
            label1.Name = "label1";
            label1.Size = new Size(124, 34);
            label1.TabIndex = 58;
            label1.Text = "رقم المورد";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(309, 0);
            label2.Name = "label2";
            label2.Size = new Size(124, 34);
            label2.TabIndex = 0;
            label2.Text = "اسم المورد";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSupplierName
            // 
            txtSupplierName.Dock = DockStyle.Fill;
            txtSupplierName.Location = new Point(3, 3);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.PlaceholderText = "شركة الامل للتجارة";
            txtSupplierName.Size = new Size(300, 27);
            txtSupplierName.TabIndex = 60;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(743, 34);
            label3.Name = "label3";
            label3.Size = new Size(124, 34);
            label3.TabIndex = 60;
            label3.Text = "الرقم الضريبي";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTaxNumber
            // 
            txtTaxNumber.Dock = DockStyle.Fill;
            txtTaxNumber.Location = new Point(439, 37);
            txtTaxNumber.Name = "txtTaxNumber";
            txtTaxNumber.PlaceholderText = "312345678901234";
            txtTaxNumber.Size = new Size(298, 27);
            txtTaxNumber.TabIndex = 61;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(309, 34);
            label4.Name = "label4";
            label4.Size = new Size(124, 34);
            label4.TabIndex = 62;
            label4.Text = "المندوب";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(743, 68);
            label5.Name = "label5";
            label5.Size = new Size(124, 34);
            label5.TabIndex = 63;
            label5.Text = "رقم الهاتف";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(309, 68);
            label6.Name = "label6";
            label6.Size = new Size(124, 34);
            label6.TabIndex = 64;
            label6.Text = "البريد الاكتروني";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(309, 102);
            label8.Name = "label8";
            label8.Size = new Size(124, 34);
            label8.TabIndex = 66;
            label8.Text = "حد الائتمان";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Location = new Point(743, 102);
            label9.Name = "label9";
            label9.Size = new Size(124, 34);
            label9.TabIndex = 67;
            label9.Text = "العنوان";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtContactPerson
            // 
            txtContactPerson.Dock = DockStyle.Fill;
            txtContactPerson.Location = new Point(3, 37);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.PlaceholderText = "عبدالله محمود";
            txtContactPerson.Size = new Size(300, 27);
            txtContactPerson.TabIndex = 68;
            // 
            // txtPhone
            // 
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Location = new Point(439, 71);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "+967777777777";
            txtPhone.Size = new Size(298, 27);
            txtPhone.TabIndex = 69;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Location = new Point(3, 71);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "supplier@gmail.com";
            txtEmail.Size = new Size(300, 27);
            txtEmail.TabIndex = 70;
            // 
            // txtCreditLimit
            // 
            txtCreditLimit.Dock = DockStyle.Fill;
            txtCreditLimit.Location = new Point(3, 105);
            txtCreditLimit.Name = "txtCreditLimit";
            txtCreditLimit.PlaceholderText = " 0 ريال يمني";
            txtCreditLimit.Size = new Size(300, 27);
            txtCreditLimit.TabIndex = 72;
            // 
            // txtAddress
            // 
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Location = new Point(439, 105);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "شارع جمال - تعز - اليمن";
            txtAddress.Size = new Size(298, 28);
            txtAddress.TabIndex = 71;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Window;
            groupBox1.Controls.Add(panel5);
            groupBox1.Controls.Add(tableLayoutPanel1);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(873, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(140, 489);
            groupBox1.TabIndex = 58;
            groupBox1.TabStop = false;
            groupBox1.Text = "الاجراءات";
            // 
            // panel5
            // 
            panel5.Controls.Add(IbtnExit);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 212);
            panel5.Name = "panel5";
            panel5.Size = new Size(134, 274);
            panel5.TabIndex = 15;
            // 
            // IbtnExit
            // 
            IbtnExit.BackColor = SystemColors.Window;
            IbtnExit.Dock = DockStyle.Bottom;
            IbtnExit.FlatAppearance.BorderColor = Color.Blue;
            IbtnExit.FlatStyle = FlatStyle.Flat;
            IbtnExit.Font = new Font("Times New Roman", 13.8F);
            IbtnExit.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            IbtnExit.IconColor = Color.Red;
            IbtnExit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            IbtnExit.IconSize = 32;
            IbtnExit.Location = new Point(0, 234);
            IbtnExit.Name = "IbtnExit";
            IbtnExit.Size = new Size(134, 40);
            IbtnExit.TabIndex = 13;
            IbtnExit.Text = "إغلاق";
            IbtnExit.TextImageRelation = TextImageRelation.ImageBeforeText;
            IbtnExit.UseVisualStyleBackColor = false;
            IbtnExit.Click += IbtnExit_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(btnClear, 0, 0);
            tableLayoutPanel1.Controls.Add(btnSave, 0, 1);
            tableLayoutPanel1.Controls.Add(btnCancel, 0, 3);
            tableLayoutPanel1.Controls.Add(btnEdit, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(3, 23);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(134, 189);
            tableLayoutPanel1.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.Controls.Add(tableLayoutPanel3);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(3, 64);
            panel4.Name = "panel4";
            panel4.Size = new Size(870, 42);
            panel4.TabIndex = 59;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65.4023F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.597702F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Controls.Add(panel2, 1, 0);
            tableLayoutPanel3.Controls.Add(panel3, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(870, 42);
            tableLayoutPanel3.TabIndex = 78;
            // 
            // panel2
            // 
            panel2.Controls.Add(chkToggleDetails);
            panel2.Controls.Add(ChkbxViewActive);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(295, 36);
            panel2.TabIndex = 0;
            // 
            // chkToggleDetails
            // 
            chkToggleDetails.AutoSize = true;
            chkToggleDetails.BackColor = SystemColors.Window;
            chkToggleDetails.Depth = 0;
            chkToggleDetails.Dock = DockStyle.Right;
            chkToggleDetails.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkToggleDetails.Location = new Point(164, 0);
            chkToggleDetails.Margin = new Padding(0);
            chkToggleDetails.MouseLocation = new Point(-1, -1);
            chkToggleDetails.MouseState = MouseState.HOVER;
            chkToggleDetails.Name = "chkToggleDetails";
            chkToggleDetails.ReadOnly = false;
            chkToggleDetails.Ripple = true;
            chkToggleDetails.Size = new Size(131, 36);
            chkToggleDetails.TabIndex = 76;
            chkToggleDetails.Text = "عرض تفاصيل الموردين";
            chkToggleDetails.UseVisualStyleBackColor = false;
            chkToggleDetails.CheckedChanged += ChkToggleDetails_CheckedChanged;
            // 
            // ChkbxViewActive
            // 
            ChkbxViewActive.AutoSize = true;
            ChkbxViewActive.BackColor = SystemColors.Window;
            ChkbxViewActive.Depth = 0;
            ChkbxViewActive.Dock = DockStyle.Left;
            ChkbxViewActive.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkbxViewActive.Location = new Point(0, 0);
            ChkbxViewActive.Margin = new Padding(0);
            ChkbxViewActive.MouseLocation = new Point(-1, -1);
            ChkbxViewActive.MouseState = MouseState.HOVER;
            ChkbxViewActive.Name = "ChkbxViewActive";
            ChkbxViewActive.ReadOnly = false;
            ChkbxViewActive.Ripple = true;
            ChkbxViewActive.Size = new Size(113, 36);
            ChkbxViewActive.TabIndex = 75;
            ChkbxViewActive.Text = "عرض النشطين فقط";
            ChkbxViewActive.UseVisualStyleBackColor = false;
            ChkbxViewActive.CheckedChanged += ChkbxViewActive_CheckedChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(TxtSearch);
            panel3.Controls.Add(btnSearch);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(304, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(563, 36);
            panel3.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 106);
            panel1.Name = "panel1";
            panel1.Size = new Size(870, 170);
            panel1.TabIndex = 60;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(txtSupplierCode, 1, 0);
            tableLayoutPanel2.Controls.Add(label5, 0, 2);
            tableLayoutPanel2.Controls.Add(label3, 0, 1);
            tableLayoutPanel2.Controls.Add(label6, 2, 2);
            tableLayoutPanel2.Controls.Add(label8, 2, 3);
            tableLayoutPanel2.Controls.Add(label2, 2, 0);
            tableLayoutPanel2.Controls.Add(label4, 2, 1);
            tableLayoutPanel2.Controls.Add(txtSupplierName, 3, 0);
            tableLayoutPanel2.Controls.Add(txtTaxNumber, 1, 1);
            tableLayoutPanel2.Controls.Add(txtContactPerson, 3, 1);
            tableLayoutPanel2.Controls.Add(txtCreditLimit, 3, 3);
            tableLayoutPanel2.Controls.Add(txtEmail, 3, 2);
            tableLayoutPanel2.Controls.Add(txtPhone, 1, 2);
            tableLayoutPanel2.Controls.Add(label9, 0, 3);
            tableLayoutPanel2.Controls.Add(chkIsActive, 3, 4);
            tableLayoutPanel2.Controls.Add(txtAddress, 1, 3);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 5;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Size = new Size(870, 170);
            tableLayoutPanel2.TabIndex = 75;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Depth = 0;
            chkIsActive.Dock = DockStyle.Left;
            chkIsActive.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkIsActive.Location = new Point(204, 136);
            chkIsActive.Margin = new Padding(0);
            chkIsActive.MouseLocation = new Point(-1, -1);
            chkIsActive.MouseState = MouseState.HOVER;
            chkIsActive.Name = "chkIsActive";
            chkIsActive.ReadOnly = false;
            chkIsActive.RightToLeft = RightToLeft.Yes;
            chkIsActive.Ripple = true;
            chkIsActive.Size = new Size(102, 34);
            chkIsActive.TabIndex = 8;
            chkIsActive.Text = "هل المورد نشط؟";
            chkIsActive.TextImageRelation = TextImageRelation.ImageBeforeText;
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // Pnl_Dgv
            // 
            Pnl_Dgv.Controls.Add(dgvSuppliers);
            Pnl_Dgv.Dock = DockStyle.Fill;
            Pnl_Dgv.Location = new Point(3, 276);
            Pnl_Dgv.Name = "Pnl_Dgv";
            Pnl_Dgv.Size = new Size(870, 277);
            Pnl_Dgv.TabIndex = 61;
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.AllowUserToOrderColumns = true;
            dgvSuppliers.BackgroundColor = Color.Thistle;
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.Location = new Point(0, 0);
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.RowHeadersWidth = 51;
            dgvSuppliers.Size = new Size(870, 277);
            dgvSuppliers.TabIndex = 0;
            // 
            // FRM_SUPPLIERS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 556);
            Controls.Add(Pnl_Dgv);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(groupBox1);
            Name = "FRM_SUPPLIERS";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة الموردين";
            Load += FRM_SUPPLIERS_Load_1;
            groupBox1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            Pnl_Dgv.ResumeLayout(false);
            ((ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private FontAwesome.Sharp.IconButton btnClear;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnEdit;
        private FontAwesome.Sharp.IconButton btnCancel;
        private FontAwesome.Sharp.IconButton btnSearch;
        private Label label1;
        private TextBox txtSupplierCode;
        private Label label3;
        private TextBox txtSupplierName;
        private Label label2;
        private TextBox txtPhone;
        private TextBox txtContactPerson;
        private Label label9;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtTaxNumber;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtCreditLimit;
        private TextBox TxtSearch;
        private GroupBox groupBox1;
        private Panel panel4;
        private Panel panel1;
        private FontAwesome.Sharp.IconButton IbtnExit;
        private Panel Pnl_Dgv;
        private DataGridView dgvSuppliers;
        private MaterialCheckbox ChkbxViewActive;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel5;
        private TableLayoutPanel tableLayoutPanel2;
        private MaterialCheckbox chkIsActive;
        private MaterialCheckbox chkToggleDetails;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel2;
        private Panel panel3;
    }
}