using System;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace DALLibrary
{
    /// <summary>
    /// Summary description for Class1.
    /// </summary>
    public class DbConnect
    {
        protected SqlConnection DbConn;
        private const int TimeOutInSec = 60;
        private static SqlConnection DBCon => new SqlConnection(ConfigurationManager.AppSettings["SqlServer"]);
        /// <summary>
        /// Get connection string for any sub tahar system DB : 
        /// 1- Bug system Tables,  
        /// 2- ATD archive DB 
        /// </summary>
        /// <param name="SubSystemCode"></param>
        public DbConnect(int SubSystemCode)
        {
            DbConn = new SqlConnection();
            switch (SubSystemCode)
            {
                case 1:
                    DbConn.ConnectionString = ConfigurationManager.AppSettings["SqlServerBugs"];
                    break;
                // case 2: DbConn.ConnectionString = ConfigurationManager.AppSettings["SqlServerATDArchive"];
                //    break;
                default:
                    break;
            }


        }

        public SqlConnection GetConn()
        {
            return DbConn;
        }

        public static DataSet GetProps(string SqlComm)
        {
            DataSet Result = new DataSet();
            using (SqlConnection conn = DBCon)
            {
                using (SqlDataAdapter DataTemp = new SqlDataAdapter(SqlComm, conn))
                {
                    DataTemp.SelectCommand.CommandTimeout = TimeOutInSec;
                    DataTemp.Fill(Result);
                }
            }
            return Result;
        }

        public static int GetIntValueFromQuery(string SqlComm)
        {
            using (var conn = DBCon)
            {
                using (var cmd = new SqlCommand(SqlComm, conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    bool success = int.TryParse(result.ToString(), out int intRes);
                    return intRes;
                }
            }
        }

        public static int GetIntValueFromQuery(SqlCommand cmd)
        {
            using (var conn = DBCon)
            {
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public static void NonQuery(string SqlComm)
        {
            using (var conn = DBCon)
            {
                using (var cmd = new SqlCommand(SqlComm, conn))
                {
                    conn.Open();
                    TimeoutExecute(cmd);
                }
            }
            
        }

        public static void ExecuteNonQuery(SqlCommand cmd)
        {
            using (var conn = DBCon)
            {
                conn.Open();
                TimeoutExecute(cmd);
            }
        }

        private static void TimeoutExecute(SqlCommand cmd)
        {
            cmd.CommandTimeout = TimeOutInSec;
            cmd.ExecuteNonQuery();
        }

        public DataSet Execute(SqlCommand cmd)
        {
            DataSet dsResult = new DataSet();
            DbConn.Open();
            cmd.Connection = DbConn;
            cmd.CommandTimeout = TimeOutInSec;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dsResult);
            DbConn.Close();
            return dsResult;
        }
    }

}