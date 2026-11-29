using System;
using System.Collections.Generic;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_management_sales_sys.BL
{
    internal class CLS_LOGIN
    {
        public DataTable LOGIN(string ID, string PWD)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@Username", SqlDbType.VarChar, 50);
            param[0].Value = ID;

            param[1] = new SqlParameter("@Password", SqlDbType.VarChar, 50);
            param[1].Value = PWD;


            DataTable Dt = new DataTable();
            Dt = DAL.Select_Data("SP_LOGIN", param);
            DAL.Close();
            return Dt;
        }


    }
}
