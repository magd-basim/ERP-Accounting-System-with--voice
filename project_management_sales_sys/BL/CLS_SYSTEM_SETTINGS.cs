using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Data;
using Microsoft;

namespace project_management_sales_sys.BL
{
    internal class CLS_SYSTEM_SETTINGS
    {

        public DataTable GetSettings()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

            return dal.Select_Data("SP_GET_SYSTEM_SETTINGS", null);
        }

        //دالة تحديث  الاعدادات
        public void UpdateSettings(string companyName, decimal taxRate, bool allowNegativeStock, string phone, string address, string defaultCurrncy, string receiptPrinter, string reportPrinter, bool autoPrint, byte[] logo ,decimal stockShorrages ,string NoteInvoice, string BackupPath , string Gemail ,string AppPass , string SMTP_Server)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();
            SqlParameter[] param = new SqlParameter[16];

            param[0] = new SqlParameter("@CompanyName", SqlDbType.NVarChar, 100);
            param[0].Value = companyName;

            param[1] = new SqlParameter("@TaxRate", SqlDbType.Decimal);
            param[1].Value = taxRate;

            param[2] = new SqlParameter("@AllowNegativeStock", SqlDbType.Bit);
            param[2].Value = allowNegativeStock;


            param[3] = new SqlParameter("@Phone", SqlDbType.NVarChar, 50);
            param[3].Value = phone;

            param[4] = new SqlParameter("@Address", SqlDbType.NVarChar, 250);
            param[4].Value = address;

            param[5] = new SqlParameter("@DefaultCurrency", SqlDbType.NVarChar, 50);
            param[5].Value = defaultCurrncy;

            param[6] = new SqlParameter("@ReceiptPrinter", SqlDbType.NVarChar, 50);
            param[6].Value = receiptPrinter;

            param[7] = new SqlParameter("@ReportPrinter", SqlDbType.NVarChar, 50);
            param[7].Value = reportPrinter;

            param[8] = new SqlParameter("@AutoPrint", SqlDbType.Bit);
            param[8].Value = autoPrint;
           
            param[10] = new SqlParameter("@StockShortages", SqlDbType.Decimal);
            param[10].Value = stockShorrages;

            param[11] = new SqlParameter("@NoteInvoice", SqlDbType.NVarChar, 100);
            param[11].Value = NoteInvoice;

            param[12] = new SqlParameter("@BackupPath", SqlDbType.NVarChar, 50);
            param[12].Value = BackupPath;

            param[13] = new SqlParameter("@Gemail", SqlDbType.NVarChar, 50);
            param[13].Value = Gemail;

            param[14] = new SqlParameter("@AppValidationPass", SqlDbType.NVarChar, 50);
            param[14].Value = AppPass;

            param[15] = new SqlParameter("@SMTP_Server", SqlDbType.NVarChar, 50);
            param[15].Value = SMTP_Server;

            param[9] = new SqlParameter("@Logo", SqlDbType.VarBinary);
            if (logo == null || logo.Length == 0)
            {
                param[9].Value = DBNull.Value;
            }
            else
                param[9].Value = logo;
            
            dal.Excute_command("SP_UPDATE_SYSTEM_SETTINGS", param);
            dal.Close();


         

        }
    }

}

    

