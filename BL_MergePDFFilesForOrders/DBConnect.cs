using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace BL_MergePDFFilesForOrders
{
    /// <summary>
    /// Summary description for Class1.
    /// </summary>
    public class DBConnect
    {
        protected SqlConnection DbConn;
        private int TimeOutInSec;

        public DBConnect()
        {
            DbConn = new SqlConnection();
            TimeOutInSec = 60;
            DbConn.ConnectionString = ConfigurationManager.ConnectionStrings["TaharConnectionString"].ToString();
        }
    
        public SqlConnection GetConn()
        {
            return DbConn;
        }

        public DataSet GetProps(string SqlComm)
        {
            SqlDataAdapter DataTemp = new SqlDataAdapter(SqlComm, DbConn);
            DataTemp.SelectCommand.CommandTimeout = TimeOutInSec;
            DataSet Result = new DataSet();
            DataTemp.Fill(Result);
            DataTemp.Dispose();
            return Result;
        }

        public void NonQuery(string SqlComm)
        {

            DbConn.Open();
            SqlCommand execute = new SqlCommand(SqlComm, DbConn);
            execute.CommandTimeout = TimeOutInSec;
            execute.ExecuteNonQuery();
            DbConn.Close();
        }
        public int GetIntValueFromQuery(string SqlComm)
        {
            DbConn.Open();
            SqlCommand execute = new SqlCommand(SqlComm, DbConn);
            execute.CommandTimeout = TimeOutInSec;
            int i = (int)execute.ExecuteScalar();
            DbConn.Close();
            return i;
        }

        public int GetIntValueFromQuery(SqlCommand cmd)
        {
            DbConn.Open();
            cmd.CommandTimeout = TimeOutInSec;
            int i = (int)cmd.ExecuteScalar();
            DbConn.Close();
            return i;
        }

        public void ExecuteNonQuery(SqlCommand cmd)
        {
            DbConn.Open();
            cmd.Connection = DbConn;
            cmd.CommandTimeout = TimeOutInSec;
            cmd.ExecuteNonQuery();
            DbConn.Close();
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
