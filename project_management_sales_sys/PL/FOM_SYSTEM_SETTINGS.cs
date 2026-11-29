using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using project_management_sales_sys.BL;
using project_management_sales_sys.PL.Speech;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace project_management_sales_sys.PL
{
    public partial class FOM_SYSTEM_SETTINGS : MaterialForm
    {

        private SpeechController speech;
        private TextBox currentTextBox;
        private Control currentControl;

        public FOM_SYSTEM_SETTINGS()
        {
            InitializeComponent();



        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnChooseLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "اختر شعار الشركة";
            ofd.Filter = "Image Files (*.jpg; *.jpeg ; *.png ; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                piclogo.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //كود تحويل الصوره 
                Byte[] logoImage = null;
                if (piclogo.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        piclogo.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);//تحديد صيغة 
                        logoImage = ms.ToArray();
                    }
                }
                if (CmdCurrency.SelectedValue != null)
                {
                    int currencyid = Convert.ToInt32(CmdCurrency.SelectedValue);
                    string currencyName = CmdCurrency.Text;


                    CLS_CURRENCIEScs cls_currency = new CLS_CURRENCIEScs();

                    cls_currency.SP_UPDATE_DEFAULT_CURRENCY(currencyid);
                }
                String companyName = txtCompanyName.Text;
                decimal taxRate = NumericUpDown.Value;
                bool allowNegativeStock = chkAllowNegativeStock.Checked;
                string phone = txtPhone.Text;
                string address = txtAddtess.Text;
                string defaultCurrncy = CmdCurrency.Text;
                string receiptPrinter = cmdReceiptPrinter.Text;
                string reportPrinter = cmdReportPrinter.Text;
                bool autoPrint = ChkAutoPrint.Checked;
                decimal stockShorrages = numLowStock.Value;
                String NoteInvoice = txtInvoiceFooter.Text;
                string BackupPath = txtBackupPath.Text;
                string Gemail = txtGemail.Text;
                string AppPass = txtAppPass.Text;
                string SMTP_Server = txtSMTP_Server.Text;

                CLS_SYSTEM_SETTINGS settings = new CLS_SYSTEM_SETTINGS();

                settings.UpdateSettings(companyName, taxRate, allowNegativeStock, phone, address, defaultCurrncy, receiptPrinter, reportPrinter, autoPrint, logoImage, stockShorrages, NoteInvoice, BackupPath, Gemail, AppPass, SMTP_Server);

                MessageBox.Show("تم حفظ اعدادات النظام بنجاح ", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطا اثنا الحفظ  " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void LoadCurrencies()
        {
            CLS_CURRENCIEScs cls_currency = new CLS_CURRENCIEScs();
            DataTable dtCurrencies = new DataTable();
            // جلب البيانات من الدالة التي أنشأناها
            dtCurrencies = cls_currency.GET_ALL_CURRENCIES();

            // ربط البيانات بالقائمة المنسدلة
            CmdCurrency.DataSource = dtCurrencies;
            CmdCurrency.DisplayMember = "CurrencyName"; // الاسم الذي سيظهر للمستخدم
            CmdCurrency.ValueMember = "CurrencyID";     // القيمة المخفية رقم العملة)

        }

        private void FOM_SystemSettins_Load(object sender, EventArgs e)
        {

            this.KeyPreview = true;
            speech = new SpeechController();
            speech.Initialize(this);

            try
            {
                LoadCurrencies();
                // كود جلب الطابعات المتصلة بنظام الوندوز 
                cmdReceiptPrinter.Items.Clear();
                cmdReportPrinter.Items.Clear();
                //حلقة تمر على جميع الطابعات  المتصلة 
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    cmdReceiptPrinter.Items.Add(printer);
                    cmdReportPrinter.Items.Add(printer);
                }
                //جلب البيانات من قاعدة البيانات
                CLS_SYSTEM_SETTINGS settings = new CLS_SYSTEM_SETTINGS();
                DataTable dt = settings.GetSettings();

                if (dt != null && dt.Rows.Count > 0)
                {
                    txtCompanyName.Text = dt.Rows[0]["CompanyName"].ToString();
                    NumericUpDown.Value = Convert.ToDecimal(dt.Rows[0]["TaxRate"]);
                    chkAllowNegativeStock.Checked = Convert.ToBoolean(dt.Rows[0]["AllowNegativeStock"]);
                    txtPhone.Text = dt.Rows[0]["Phone"].ToString();
                    txtAddtess.Text = dt.Rows[0]["Address"].ToString();
                    CmdCurrency.Text = dt.Rows[0]["DefaultCurrency"].ToString();
                    cmdReceiptPrinter.Text = dt.Rows[0]["ReceiptPrinter"].ToString();
                    cmdReportPrinter.Text = dt.Rows[0]["ReportPrinter"].ToString();
                    ChkAutoPrint.Checked = Convert.ToBoolean(dt.Rows[0]["AllowNegativeStock"]);
                    numLowStock.Value = Convert.ToDecimal(dt.Rows[0]["StockShortages"]);
                    txtInvoiceFooter.Text = dt.Rows[0]["NoteInvoice"].ToString();
                    txtGemail.Text = dt.Rows[0]["Gemail"].ToString();
                    txtAppPass.Text = dt.Rows[0]["AppValidationPass"].ToString();
                    txtSMTP_Server.Text = dt.Rows[0]["SMTP_Server"].ToString();
                    txtBackupPath.Text = dt.Rows[0]["BackupPath"].ToString(); ;
                    if (dt.Rows[0]["Logo"] != DBNull.Value)
                    {
                        byte[] byteLogo = (byte[])dt.Rows[0]["Logo"];
                        if (byteLogo.Length > 0)
                        {

                            MemoryStream ms = new MemoryStream(byteLogo);
                            piclogo.Image = Image.FromStream(ms);
                        }
                        else
                        {
                            piclogo.Image = null;
                        }
                    }
                }
                else
                {
                    txtCompanyName.Clear();
                    txtPhone.Clear();
                    txtAddtess.Clear();
                    piclogo.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطا اثنا جلب الاعدادات  " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "   الرجاء تحديد المجلد الذي سيتم حفظ النسخ الاحتياطي فية يوميا";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtBackupPath.Text = fbd.SelectedPath;
                }

            }
        }

        private void txtBackupPath_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_BackupDatabace_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtBackupPath.Text))
            {
                MessageBox.Show("الرجاء تحديد مسار الحفظ أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // تهيئة كائن من طبقة الاتصال
                DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

                // استدعاء دالة النسخ
                dal.BackupDatabase(txtBackupPath.Text);

                MessageBox.Show("تم أخذ النسخة الاحتياطية لقاعدة البيانات بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // رسالة مخصصة تشرح مشكلة الصلاحيات
                MessageBox.Show("فشلت عملية النسخ الاحتياطي. يرجى التأكد من أن المسار المختار لا يقع داخل مجلدات النظام المحمية (مثل سطح المكتب أو المستندات). \n\nتفاصيل الخطأ: " + ex.Message, "خطأ في الصلاحيات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectRestorePath_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // الفلتر السحري: يظهر فقط الملفات التي تنتهي بـ .bak
                ofd.Filter = "ملفات النسخ الاحتياطي (*.bak)|*.bak";
                ofd.Title = "اختر ملف النسخة الاحتياطية لاستعادته";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // نفترض أنك أسميت مربع النص txtRestorePath
                    txtRestorePath.Text = ofd.FileName;
                }
            }
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {


            // 1. التحقق من أن المستخدم اختار ملفاً بالفعل
            if (string.IsNullOrWhiteSpace(txtRestorePath.Text))
            {
                MessageBox.Show("الرجاء تحديد مسار ملف النسخة الاحتياطية أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. رسالة تحذيرية شديدة اللهجة للمستخدم
            DialogResult result = MessageBox.Show("تنبيه خطير: استعادة النسخة الاحتياطية ستؤدي إلى مسح جميع البيانات الحالية واستبدالها بالبيانات الموجودة في الملف المرفق.\n\nهل أنت متأكد تماماً من رغبتك في الاستمرار؟", "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // تغيير شكل الماوس إلى وضع التحميل لأن العملية قد تستغرق ثواني
                    Cursor.Current = Cursors.WaitCursor;

                    // 3. استدعاء دالة الاستعادة من طبقة DAL
                    DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
                    dal.RestoreDatabase(txtRestorePath.Text);

                    // إعادة الماوس لشكله الطبيعي
                    Cursor.Current = Cursors.Default;

                    // 4. رسالة النجاح وإعادة التشغيل الإجبارية
                    MessageBox.Show("تمت استعادة قاعدة البيانات بنجاح. سيتم الآن إعادة تشغيل النظام لتطبيق التغييرات وتجديد الاتصالات.", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Application.Restart();
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    MessageBox.Show("حدث خطأ أثناء محاولة استعادة قاعدة البيانات:\n\n" + ex.Message, "فشل الاستعادة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void txtGemail_Leave(object sender, EventArgs e)
        {
            string emailInput = txtGemail.Text.Trim();

            // نمرر الإدخال إذا كان فارغاً (يمكنك تغيير هذا الإجراء إن كان الحقل إجبارياً)
            if (string.IsNullOrEmpty(emailInput)) return;

            try
            {
                var addr = new System.Net.Mail.MailAddress(emailInput);
                if (addr.Address != emailInput)
                {
                    throw new Exception();
                }
            }
            catch
            {
                MessageBox.Show("الرجاء إدخال بريد إلكتروني صحيح!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGemail.Focus();
                txtGemail.SelectAll();
            }
        }

    }
}
