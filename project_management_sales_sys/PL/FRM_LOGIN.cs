using MaterialSkin.Controls;
using System;
using System.Data;
using System.Windows.Forms;

namespace project_management_sales_sys.PL
{
    public partial class FRM_LOGIN : MaterialForm
    {
        private readonly BL.CLS_LOGIN log = new BL.CLS_LOGIN();

        public FRM_LOGIN()
        {
            InitializeComponent();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = log.LOGIN(txtUsername.Text.Trim(), txtPassword.Text);

                if (dt.Rows.Count > 0)
                {
                    CLS_GLOBAL.CurrentUsername = dt.Rows[0]["FullName"]?.ToString() ?? "";
                    CLS_GLOBAL.CurrentRole = dt.Rows[0]["UserRole"]?.ToString() ?? "";
                    CLS_GLOBAL.Current_userID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                    CLS_GLOBAL.LoggedWarehouseID = dt.Rows[0]["DEFAULT_WAREHOUSE_ID"] != DBNull.Value
                        ? Convert.ToInt64(dt.Rows[0]["DEFAULT_WAREHOUSE_ID"])
                        : 0;

                    this.Hide();
                    FRM_MAIN fRM = new FRM_MAIN();
                    fRM.Show();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ في الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FRM_LOGIN_Load(object sender, EventArgs e)
        {
            txtUsername.Text = "Admin";
            txtPassword.Text = "123";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}