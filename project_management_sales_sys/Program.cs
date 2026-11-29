using project_management_sales_sys.PL;
using project_management_sales_sys.Properties;

namespace project_management_sales_sys
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetCompatibleTextRenderingDefault(false);

            
            // 1. فحص التشغيل الأول قبل أي اتصال بقاعدة البيانات
            if (Settings.Default.IsFirstRun || string.IsNullOrWhiteSpace(Settings.Default.ServerName))
            {
                using (var configForm = new FRM_CONFIG())
                {
                    if (configForm.ShowDialog() != DialogResult.OK)
                    {
                        return; // المستخدم أغلق الشاشة دون حفظ
                    }
                }
            }

            // 2. تهيئة البيانات الافتراضية بعد ضمان وجود إعدادات الاتصال
            try
            {
                CLS_GLOBAL.InitializeDefaultData();
            }
            catch (Exception ex)
            {
                string errorMessage = "حدث خطأ في تهيئة البيانات الافتراضية:\n\n" + ex.Message;
                MessageBox.Show(errorMessage, "تنبيه خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Application.Run(new FRM_LOGIN());
        }
    }
}