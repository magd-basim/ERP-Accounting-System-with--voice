using MaterialSkin;
using MaterialSkin.Controls;
using project_management_sales_sys.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_management_sales_sys.PL
{
    public partial class FRM_CURRENCIES : MaterialForm
    {
        public FRM_CURRENCIES()
        {
            InitializeComponent();
        }

        private void RefreshGrid()
        {
            try
            {
                BL.CLS_CURRENCIEScs curr = new BL.CLS_CURRENCIEScs();
                dgvCurrencies.DataSource = curr.GETAllCurrenciesWithNameArbic();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ اثناء جلب البيانات:" + ex.Message);
            }
        }

        private void SetInitialDate()
        {
            // 1. جعل تاريخ اليوم يظهر في الحقل تلقائياً
            txtUpdateDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            // 2. قفل حقل التاريخ تماماً لكي يراه المستخدم ولا يستطيع تعديله
            txtUpdateDate.ReadOnly = true;
            txtUpdateDate.BackColor = Color.LightGray; // لون تمييزي ليدل على أنه غير قابل للتعديل
        }

        private void txtExchangeRate_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. التحقق من الحقول الأساسية الفارغة (شملنا الاسم، الرمز، أصغر جزء، وسعر الصرف)
            if (txtCurrencyName.Text == string.Empty || txtCurrencySymbol.Text == string.Empty ||
                txtMinorUnit.Text == string.Empty || txtExchangeRate.Text == string.Empty)
            {
                MessageBox.Show("الرجاء تعبئة جميع الحقول المطلوبة (الاسم، الرمز، أصغر جزء، وسعر الصرف)!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. التحقق من أن سعر الصرف رقم فعلي وليس حروفاً
            decimal rate;
            if (!decimal.TryParse(txtExchangeRate.Text, out rate))
            {
                MessageBox.Show("الرجاء إدخال رقم صحيح لسعر الصرف!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 3. استدعاء طبقة العمليات للإضافة (مع إرسال الرمز، أصغر جزء، والتاريخ الحالي)
                BL.CLS_CURRENCIEScs curr = new BL.CLS_CURRENCIEScs();
                curr.AddCurrencies(txtCurrencyName.Text, txtCurrencySymbol.Text, txtMinorUnit.Text, rate, chkIsBaseCurrency.Checked, Convert.ToDateTime(txtUpdateDate.Text));

                MessageBox.Show("تمت إضافة العملة بنجاح", "إضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. تحديث الشبكة وتفریغ الحقول
                RefreshGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void chkIsBaseCurrency_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsBaseCurrency.Checked == true)
            {
                txtExchangeRate.Text = "1";
                txtExchangeRate.ReadOnly = true; // نقفل الحقل لمنع التعديل الخطأ
                txtExchangeRate.BackColor = Color.LightGray;
            }
            else
            {
                txtExchangeRate.Clear();
                txtExchangeRate.ReadOnly = false; // نفتحه مجدداً
                txtExchangeRate.BackColor = Color.White;
                txtExchangeRate.Focus();
            }
        }

        private void dgvCurrencies_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCurrencies.SelectedRows.Count > 0 && dgvCurrencies.CurrentRow != null && !dgvCurrencies.CurrentRow.IsNewRow)
            {
                try
                {
                    // ترتيب الأعمدة يفترض أن يكون حسب تصميم الجدول لديك:
                    // [0]: ID | [1]: Name | [2]: Symbol | [3]: Minor Unit | [4]: Exchange Rate | [5]: Is Base | [6]: Update Date
                    txtCurrencyName.Text = dgvCurrencies.CurrentRow.Cells[1].Value.ToString();
                    txtCurrencySymbol.Text = dgvCurrencies.CurrentRow.Cells[2].Value.ToString();
                    txtMinorUnit.Text = dgvCurrencies.CurrentRow.Cells[3].Value.ToString();
                    txtExchangeRate.Text = dgvCurrencies.CurrentRow.Cells[4].Value.ToString();

                    object isBaseValue = dgvCurrencies.CurrentRow.Cells[5].Value;
                    if (isBaseValue != DBNull.Value && isBaseValue != null)
                    {
                        chkIsBaseCurrency.Checked = Convert.ToBoolean(isBaseValue);
                    }

                    object dateValue = dgvCurrencies.CurrentRow.Cells[6].Value;
                    if (dateValue != DBNull.Value && dateValue != null)
                    {
                        txtUpdateDate.Text = Convert.ToDateTime(dateValue).ToString("yyyy-MM-dd");
                    }
                }
                catch
                {
                    // تجاهل الأخطاء البسيطة أثناء اختيار السطر لتجنب التوقف المفاجئ
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtCurrencyName.Text == string.Empty || txtCurrencySymbol.Text == string.Empty || txtExchangeRate.Text == string.Empty)
            {
                MessageBox.Show("الرجاء تحديد العملة وتعبئة الحقول الأساسية!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal rate;
            if (!decimal.TryParse(txtExchangeRate.Text, out rate)) return;

            try
            {
                // سحب رقم العملة من السطر المحدد
                int currId = Convert.ToInt32(dgvCurrencies.CurrentRow.Cells[0].Value);

                BL.CLS_CURRENCIEScs curr = new BL.CLS_CURRENCIEScs();
                // تحديث البيانات مع تمرير الرمز، أصغر جزء، والتاريخ الحالي
                curr.UpdateCurrency(currId, txtCurrencyName.Text, txtCurrencySymbol.Text, txtMinorUnit.Text, rate, chkIsBaseCurrency.Checked, Convert.ToDateTime(txtUpdateDate.Text));

                MessageBox.Show("تم تعديل بيانات العملة بنجاح", "تعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCurrencies.CurrentRow == null || dgvCurrencies.CurrentRow.IsNewRow)
            {
                MessageBox.Show("الرجاء تحديد عملة صالحة للحذف", "تنبية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذه العملة؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int currId = Convert.ToInt32(dgvCurrencies.CurrentRow.Cells[0].Value);

                    BL.CLS_CURRENCIEScs curr = new BL.CLS_CURRENCIEScs();
                    curr.DeleteCurrency(currId);

                    MessageBox.Show("تم الحذف بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("عذراً: " + ex.Message, "منع الحذف", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // دالة مساعدة لتنظيف الحقول لتجنب تكرار الكود
        private void ClearFields()
        {
            txtCurrencyName.Clear();
            txtCurrencySymbol.Clear();
            txtMinorUnit.Clear();
            txtExchangeRate.Clear();
            chkIsBaseCurrency.Checked = false;
            txtExchangeRate.ReadOnly = false;
            txtExchangeRate.BackColor = Color.White;

            // إعادة ضبط التاريخ لحفظ تاريخ اليوم الجديد عند التنظيف
            SetInitialDate();

            dgvCurrencies.ClearSelection();
            txtCurrencyName.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtCurrencyName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtCurrencySymbol.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtCurrencySymbol_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtMinorUnit.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtMinorUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtExchangeRate.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtExchangeRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                chkIsBaseCurrency.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void dgvCurrencies_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCurrencies.Rows.Count > 0 && dgvCurrencies.CurrentRow != null)
            {
                txtCurrencyName.Text = dgvCurrencies.CurrentRow.Cells[1].Value.ToString();
                txtCurrencySymbol.Text = dgvCurrencies.CurrentRow.Cells[2].Value.ToString();
                txtMinorUnit.Text = dgvCurrencies.CurrentRow.Cells[3].Value.ToString();
            }
        }

        private void FRM_CURRENCIES_Load(object sender, EventArgs e)
        {
            SetInitialDate();
            
                GridStyleHelper.ApplyShamalGridStyle(dgvCurrencies, 15);

            RefreshGrid();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void IbtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_CURRENCIES_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    btnClear.PerformClick(); // زر جديد
                    break;

                case Keys.F6:
                    btnDelete.PerformClick(); // زر حفظ
                    break;

                case Keys.F3:
                    btnEdit.PerformClick(); // زر تعديل
                    break;

                case Keys.F1:
                    btnAdd.PerformClick(); // زر بحث
                    break;

                case Keys.F9:
                    this.Close(); // إغلاق الشاشة
                    break;
            }
        }

    }
    }

