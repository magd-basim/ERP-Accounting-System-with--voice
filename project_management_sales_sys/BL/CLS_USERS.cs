using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data;
using Microsoft;
using Microsoft.Data.SqlClient ;
using System.Data;

namespace project_management_sales_sys.BL
{
    internal class CLS_USERS
    {
        public DataTable GETAllUsers()
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            return dal.Select_Data("SP_GetAllusers", null);
            
        }

        public void AddUser(string username , string password , string fullname ,string userRoloe , bool isActive,
            long WAREHOUSE_ID)
        {
            
            DAL.DataAccessLayer dal =new DAL.DataAccessLayer();
            dal.Open();
           
            SqlParameter[] param = new SqlParameter[6];

            param[0]= new SqlParameter("@Username",SqlDbType.NVarChar,50);
            param[0].Value = username;

            param[1] = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
            param[1].Value = password;

            param[2] = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
            param[2].Value = fullname;

            param[3] = new SqlParameter("@UserRole", SqlDbType.NVarChar, 20);
            param[3].Value = userRoloe;

            param[4] = new SqlParameter("@IsActive", SqlDbType.Bit);
            param[4].Value = isActive;

            param[5] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt);
            param[5].Value = WAREHOUSE_ID;

            dal.Excute_command("SP_ADD_USER", param);
            
            dal.Close();

        }

        public void UpdateUser(int UserID ,string username, string password, string fullname, string userRoloe, bool isActive
            ,long WAREHOUSE_ID)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@UserID", SqlDbType.Int);
            param[0].Value = UserID;

            param[1] = new SqlParameter("@Username", SqlDbType.NVarChar, 50);
            param[1].Value = username;

            param[2] = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
            param[2].Value = password;

            param[3] = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
            param[3].Value = fullname;

            param[4] = new SqlParameter("@UserRole", SqlDbType.NVarChar, 20);
            param[4].Value = userRoloe;

            param[5] = new SqlParameter("@IsActive", SqlDbType.Bit);
            param[5].Value = isActive;


            param[6] = new SqlParameter("@WAREHOUSE_ID", SqlDbType.BigInt);
            param[6].Value = WAREHOUSE_ID;
            dal.Excute_command("SP_UPDATE_USER", param);

            dal.Close();

        }

        public void DeleteUser(int UserID)
        {
            DAL.DataAccessLayer dal = new DAL.DataAccessLayer();
            dal.Open();

            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@UserID", SqlDbType.Int);
            param[0].Value = UserID;
            dal.Excute_command("SP_DELETE_USER", param);

            dal.Close();

        }
    }
    
}
