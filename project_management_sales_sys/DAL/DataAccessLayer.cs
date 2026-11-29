//using System.Data.SqlClient;
//using System.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using project_management_sales_sys.BL;
using project_management_sales_sys.Properties;



namespace project_management_sales_sys.DAL
{
    internal class DataAccessLayer
    {
        SqlConnection sqlconnection;

        //this constructor initailize the connection object 
        public DataAccessLayer()
        {
           sqlconnection = new SqlConnection(BuildConnectionString());
           // sqlconnection = new SqlConnection(@"server=DESKTOP-MAGD;Database=SALES_DB; Integrated Security=true;TrustServerCertificate=true");
        }

        //method to open the connection 
        public void Open()
        {
            if (sqlconnection.State != ConnectionState.Open)
            {
                sqlconnection.Open();
            }
        }

        //method to close the connection

        public void Close()
        {
            if (sqlconnection.State == ConnectionState.Open)
            {
                sqlconnection.Close();
            }
        }

        //method to read data from database
        public DataTable Select_Data(string stored_porcedure, SqlParameter[]? param)
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = stored_porcedure;
            sqlcmd.Connection = sqlconnection;

            if (param != null)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    sqlcmd.Parameters.Add(param[i]);
                }
            }
            Open();
            //مكلف بتنفيذ الاجراء المخزن المخزن في اس كيو م سي ام دي 
            SqlDataAdapter da = new SqlDataAdapter(sqlcmd);

            // سيضع النتيجة في داتا تيبل 
            DataTable dt = new DataTable();
            da.Fill(dt);
            Close();
            return dt;
        }

        public DataSet ExecuteDataSet(string storedProcedure, SqlParameter[]? param)
        {
            DataSet ds = new DataSet();
            using (SqlCommand cmd = new SqlCommand(storedProcedure, sqlconnection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (param != null)
                    cmd.Parameters.AddRange(param);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    Open();
                    da.Fill(ds);
                    Close();
                }
            }
            return ds;
        }

        //method to insert update and delet from data base
        public void Excute_command(string stored_porcedure, SqlParameter[] param)
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = stored_porcedure;
            sqlcmd.Connection = sqlconnection;
            if (param != null)
            {
                sqlcmd.Parameters.AddRange(param);
            }
            Open();
            sqlcmd.ExecuteNonQuery();
            Close();
        }

        public object ExecuteScalar(string stored_procedure, SqlParameter[] param)
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = stored_procedure;
            sqlcmd.Connection = sqlconnection;

            if (param != null)
            {
                sqlcmd.Parameters.AddRange(param);
            }

            Open();
            object result = sqlcmd.ExecuteScalar();
            Close();

            return result;
        }

        // دالة جديدة بداخل كلاس DAL لجلب الـ DataSet (الاستعلامات المتعددة) بأمان
        public DataSet Select_Data_Set(string stored_procedure, SqlParameter[] param)
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = stored_procedure;
            sqlcmd.Connection = sqlconnection; // هنا نستخدم المتغير الداخلي للاتصال بحرية

            if (param != null)
            {
                sqlcmd.Parameters.AddRange(param);
            }

            SqlDataAdapter da = new SqlDataAdapter(sqlcmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void RestoreDatabase(string filePath)
        {
            // 1. إنشاء نص اتصال يتصل بقاعدة master بدلاً من SALES_DB
            // نفترض أن كائن الاتصال لديك اسمه sqlconnection
            string masterConnectionString = sqlconnection.ConnectionString.Replace("SALES_DB", "master");

            using (SqlConnection masterConn = new SqlConnection(masterConnectionString))
            {
                // 2. كتابة استعلام الاستعادة الشامل
                string query = $@"
    -- أ. تحويل القاعدة لوضع المستخدم الواحد لطرد أي اتصال نشط وإلغاء العمليات المعلقة
    ALTER DATABASE [SALES_DB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    
    -- ب. تنفيذ عملية الاستعادة واستبدال البيانات الحالية
    RESTORE DATABASE [SALES_DB] FROM DISK = '{filePath}' WITH REPLACE;
    
    -- ج. إعادة القاعدة لوضع المستخدمين المتعددين لتعود للعمل بشكل طبيعي
    ALTER DATABASE [SALES_DB] SET MULTI_USER;
";

                SqlCommand cmd = new SqlCommand(query, masterConn);

                // 3. فتح الاتصال بقاعدة master وتنفيذ الاستعلام
                masterConn.Open();
                cmd.ExecuteNonQuery();
                masterConn.Close();
            }





           
        }

        public void BackupDatabase(string folderPath)
        {
            // توليد اسم الملف مع التاريخ والوقت
            string fileName = folderPath + "\\AHM_Backup_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".bak";

            // أمر النسخ الاحتياطي في SQL
            string query = $"BACKUP DATABASE [SALES_DB] TO DISK = '{fileName}'";

            SqlCommand cmd = new SqlCommand(query, sqlconnection);

            Open();
            cmd.ExecuteNonQuery();
            Close();
        }


        public static string BuildConnectionString()
        {
            string dataSource;

            if (Settings.Default.ConnectionType == 1)
            {
                // اتصال عن بعد (Tailscale أو أي شبكة خارجية) - نستخدم عنوان الـ IP مباشرة
                dataSource = Settings.Default.ServerName;
            }
            else
            {
                // اتصال محلي/مباشر - اسم الخادم + المثيل إن وُجد
                dataSource = Settings.Default.ServerName;

                if (!string.IsNullOrWhiteSpace(Settings.Default.Instance))
                {
                    dataSource += "\\" + Settings.Default.Instance;
                }
            }

            int port = Settings.Default.Port > 0 ? Settings.Default.Port : 1433;
            dataSource += "," + port.ToString(CultureInfo.InvariantCulture);

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = dataSource,
                InitialCatalog = Settings.Default.Database,
                ConnectTimeout = 15
            };

            if (Settings.Default.Mode == "SQL")
            {
                builder.IntegratedSecurity = false;
                builder.UserID = Settings.Default.ID;
                builder.Password = DecryptSavedPassword(Settings.Default.SetupPassword);
            }
            else
            {
                builder.IntegratedSecurity = true;
            }

            builder.Encrypt = Settings.Default.EncryptConnection;
            builder.TrustServerCertificate = Settings.Default.TrustServerCertificate;

            return builder.ConnectionString;
        }

        private static string DecryptSavedPassword(string savedPassword)
        {
            if (string.IsNullOrEmpty(savedPassword))
                return "";

            try
            {
                return SecureStorage.Decrypt(savedPassword);
            }
            catch
            {
                // لو كانت محفوظة كنص عادي (بدون تشفير)، نستخدمها كما هي
                return savedPassword;
            }
        }






    }





}
