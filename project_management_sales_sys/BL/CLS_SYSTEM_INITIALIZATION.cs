using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace project_management_sales_sys.BL
{
    public class CLS_SYSTEM_INITIALIZATION
    {
        /// <summary>
        /// دالة تأسيس النظام وشجرة الحسابات والعملة الأساسية بناءً على دولة النشاط
        /// </summary>
        /// <param name="countryName">اسم الدولة المختارة (مثل: اليمن، السعودية، الإمارات...)</param>
        public void INITIALIZE_COUNTRY_SYSTEM(string countryName)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();

            try
            {
                DAL.Open();

                // تجهيز البرامترات الخاصة بالإجراء المخزن
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@CountryName", SqlDbType.NVarChar, 50)
                {
                    Value = countryName
                };

                // تنفيذ الإجراء المخزن للتأسيس
                DAL.Excute_command("SP_INITIALIZE_COUNTRY_SYSTEM", param);
            }
            catch (Exception ex)
            {
                // إعادة رمي الاستثناء ليلتقطه كود الشاشة ويعرضه للمحاسب
                throw new Exception(ex.Message);
            }
            finally
            {
                DAL.Close();
            }
        }
    }
}
