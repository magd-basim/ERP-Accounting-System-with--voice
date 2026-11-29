using Microsoft.Data.SqlClient;
using System.Data;

namespace project_management_sales_sys.BL
{
    internal class CLS_CATEGORIES
    {

        DAL.DataAccessLayer dal = new DAL.DataAccessLayer();

        //جلب الرقم التالي



        public DataTable GetLastIDCat()
        {
            DataTable dt = new DataTable();
            dt = dal.Select_Data("SP_GetLastIDCat", null);
            dal.Close();
            return dt;
        }


        //لادخال صنف داخل جدول الاصناف
        public DataTable InsertCategory_Auto(string NAME_CAT, string NOTE)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("NAME_CAT", SqlDbType.VarChar, 30);
            param[0].Value = NAME_CAT;


            param[1] = new SqlParameter("NOTE", SqlDbType.VarChar, 200);
            param[1].Value = NOTE;

            DataTable dt = new DataTable();
            dt = dal.Select_Data("SP_InsertCategory_Auto", param);
            dal.Close();
            return dt;  


        }

        //ترجع جميع الاصناف لداخل داتا جريد فيو
        public DataTable GET_ALL_CATEGORIES()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();


            DataTable Dt = new DataTable();
            Dt = DAL.Select_Data("GET_ALL_CATEGORIES", null);
            DAL.Close();
            return Dt;
        }

        //حذف الصنف المحدد
        public void DeleteCategory(int CODE_CAT)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@CODE_CAT", SqlDbType.Int);
            param[0].Value = CODE_CAT;

            DAL.Excute_command("DeleteCategory", param);

            DAL.Close();

        }

        //البحث عن صنف
        public DataTable SearchCategory(string NAME_CAT)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();


            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@NAME_CAT", SqlDbType.VarChar, 30);
            param[0].Value = NAME_CAT;

            Dt = DAL.Select_Data("SP_searchCategory", param);
            DAL.Close();
            return Dt;
        }

        //التعديل على صنف محدد
        public void UPDATE_CATEGORIES(int CodeCat, string NAME_CAT, string NOTE)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DAL.Open();
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@CODE_CAT", SqlDbType.Int);
            param[0].Value = CodeCat;

            param[1] = new SqlParameter("@NAME_CAT", SqlDbType.VarChar, 30);
            param[1].Value = NAME_CAT;

            param[2] = new SqlParameter("@NOTE", SqlDbType.VarChar, 200);
            param[2].Value = NOTE;

            DAL.Excute_command("UPDATE_CATEGORIES", param);

            DAL.Close();
        }
    }
}
