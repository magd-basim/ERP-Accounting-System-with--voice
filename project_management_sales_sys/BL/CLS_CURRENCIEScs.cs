using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data;
using Microsoft;
using Microsoft.Data.SqlClient;

namespace project_management_sales_sys.BL
{
    internal class CLS_CURRENCIEScs
    {
        public DataTable GETAllCurrenciesWithNameArbic()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            dt = dal.Select_Data("SP_GetAllCUrrecies", null);
            dal.Close();
            return dt;
        }

        public DataTable GET_ALL_CURRENCIES()
        {
            // تهيئة كلاس الاتصال بقاعدة البيانات
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();

            // استدعاء الإجراء المخزن
            Dt = DAL.Select_Data("SP_GET_ALL_CURRENCIES_TO", null);
            DAL.Close();

            return Dt;
        }

        public void AddCurrencies(string currencyname, string currencySymbol, string minorUnit, decimal exchangerate, bool isActive, DateTime updateDate)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            // عدد البارامترات أصبح 6 لتشمل الحقول الجديدة
            SqlParameter[] param = new SqlParameter[6];

            param[0] = new SqlParameter("@CurrencyName", SqlDbType.NVarChar, 50);
            param[0].Value = currencyname;

            param[1] = new SqlParameter("@CurrencySymbol", SqlDbType.NVarChar, 20);
            param[1].Value = currencySymbol;

            param[2] = new SqlParameter("@MinorUnit", SqlDbType.NVarChar, 50);
            param[2].Value = minorUnit;

            param[3] = new SqlParameter("@ExchangeRate", SqlDbType.Decimal);
            param[3].Value = exchangerate;

            param[4] = new SqlParameter("@IsBaseCurrency", SqlDbType.Bit);
            param[4].Value = isActive;

            param[5] = new SqlParameter("@UpdateDate", SqlDbType.Date);
            param[5].Value = updateDate;

            dal.Excute_command("SP_ADD_CURRENCIES", param);
            dal.Close();
        }

        public DataTable GetAllCurrencies()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            dt = dal.Select_Data("SP_GetAllCUrrecies", null);
            dal.Close();
            return dt;
        }
        public void SP_UPDATE_DEFAULT_CURRENCY(int currencyID)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            
            // 2. تعيين العملة المحددة فقط كعملة أساسية افتراضية
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CurrencyID", SqlDbType.Int);
            param[0].Value = currencyID;

            dal.Excute_command("SP_UPDATE_DEFAULT_CURRENCY", param);
            dal.Close();
        }


        public void UpdateCurrency(int currencyID, string currencyname, string currencySymbol, string minorUnit, decimal exchangerate, bool isActive, DateTime updateDate)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            // عدد البارامترات أصبح 7 لتشمل معرف العملة والحقول الجديدة
            SqlParameter[] param = new SqlParameter[7];

            param[0] = new SqlParameter("@CurrencyID", SqlDbType.Int);
            param[0].Value = currencyID;

            param[1] = new SqlParameter("@CurrencyName", SqlDbType.NVarChar, 50);
            param[1].Value = currencyname;

            param[2] = new SqlParameter("@CurrencySymbol", SqlDbType.NVarChar, 20);
            param[2].Value = currencySymbol;

            param[3] = new SqlParameter("@MinorUnit", SqlDbType.NVarChar, 50);
            param[3].Value = minorUnit;

            param[4] = new SqlParameter("@ExchangeRate", SqlDbType.Decimal);
            param[4].Value = exchangerate;

            param[5] = new SqlParameter("@IsBaseCurrency", SqlDbType.Bit);
            param[5].Value = isActive;

            param[6] = new SqlParameter("@UpdateDate", SqlDbType.Date);
            param[6].Value = updateDate;

            dal.Excute_command("SP_APDATE_Currency", param);
            dal.Close();
        }

        public void DeleteCurrency(int currencyID)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CurrencyID", SqlDbType.Int);
            param[0].Value = currencyID;

            dal.Excute_command("SP_DELETE_CURRENCIES", param);
            dal.Close();
        }
    }
}
