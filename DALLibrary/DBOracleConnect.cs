using System;
using System.Data.OracleClient;
using System.Data;
using System.Configuration;

namespace DALLibrary
{
    /// <summary>
    /// Summary description for Class1.
    /// </summary>
    public class DBOracleConnect
    {
        protected OracleConnection DbConn;

        public DBOracleConnect()
        {
            DbConn = new OracleConnection();

            //DbConn.ConnectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;
            DbConn.ConnectionString = ConfigurationManager.AppSettings["OracleServer"];
        }
       
        public OracleConnection GetConn()
        {
            return DbConn;
        }

        public DataSet GetProps(string SqlComm)
        {
            OracleDataAdapter DataTemp = new OracleDataAdapter(SqlComm, DbConn);
            DataSet Result = new DataSet();
            DataTemp.Fill(Result);
            DataTemp.Dispose();
            return Result;
        }

        public void NonQuery(string SqlComm)
        {

            DbConn.Open();
            OracleCommand execute = new OracleCommand(SqlComm, DbConn);
            execute.ExecuteNonQuery();
            DbConn.Close();
        }
        public int GetIntValueFromQuery(string SqlComm)
        {
            DbConn.Open();
            OracleCommand execute = new OracleCommand(SqlComm, DbConn);
            int i = (int)execute.ExecuteScalar();
            DbConn.Close();
            return i;
        }

        public int GetIntValueFromQuery(OracleCommand cmd)
        {
            DbConn.Open();
            int i = (int)cmd.ExecuteScalar();
            DbConn.Close();
            return i;
        }

        public void ExecuteNonQuery(OracleCommand cmd)
        {
            DbConn.Open();
            cmd.Connection = DbConn;
            cmd.ExecuteNonQuery();
            DbConn.Close();
        }

        public DataSet Execute(OracleCommand cmd)
        {
            DataSet dsResult = new DataSet();
            DbConn.Open();
            cmd.Connection = DbConn;
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            da.Fill(dsResult);
            DbConn.Close();
            return dsResult;
        }
    }

}