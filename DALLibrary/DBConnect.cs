using System;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace DALLibrary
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
            DbConn.ConnectionString = ConfigurationManager.AppSettings["SqlServer"];
        }
        /// <summary>
        /// Get connection string for any sub tahar system DB : 
        /// 1- Bug system Tables,  
        /// 2- ATD archive DB 
        /// </summary>
        /// <param name="SubSystemCode"></param>
        public DBConnect(int SubSystemCode)
        {
            DbConn = new SqlConnection();
            switch (SubSystemCode)
            {
                case 1: DbConn.ConnectionString = ConfigurationManager.AppSettings["SqlServerBugs"];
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

        public DataSet GetProps(string SqlComm)
        {
  //          SqlComm = @"select top(1) * from vRequirements where RequirementID=5592749

		//if(select top(1) MahozOrBeitHolimCode from vRequirements where RequirementID=5592749 ) =1
		//begin 
		//	select A.FileType,A.FileTypeDesc,case when B.RequirementID>0 then 1 else 0 end as isExists from Tbl_SugFile  A
		//	left outer join dbo.RequirementRequestedFileTypes B on A.FileType=B.FileType 
		//	and B.RequirementID=5592749
		//	where A.SystemCode=99 
		//	order by ISNULL(B.RequirementID,0) desc ,A.FileTypeDesc
		//end
		//else
		//begin 
		//	select A.FileType,A.FileTypeDesc,case when B.RequirementID>0 then 1 else 0 end as isExists from Tbl_SugFile  A
		//	left outer join dbo.RequirementRequestedFileTypes B on A.FileType=B.FileType 
		//	and B.RequirementID=5592749
		//	where A.SystemCode=98 
		//	order by ISNULL(B.RequirementID,0) desc ,A.FileTypeDesc
	 //   end";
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
        public  int GetIntValueFromQuery(string SqlComm)
        {
            DbConn.Open();
            SqlCommand execute = new SqlCommand(SqlComm, DbConn);
            execute.CommandTimeout = TimeOutInSec;
            object result = execute.ExecuteScalar();
            result = (result == DBNull.Value) ? null : result;
            int i = Convert.ToInt32(result);

           // int i = (int)execute.ExecuteScalar();
            DbConn.Close();
            return i;
        }

        public int GetIntValueFromQuery(SqlCommand cmd)
        {
            DbConn.Open();
            int i = (int)cmd.ExecuteScalar();
            cmd.CommandTimeout = TimeOutInSec;
            DbConn.Close();
            return i;
        }
        public object ExecuteScalar(SqlCommand cmd) { DbConn.Open(); cmd.Connection = DbConn; cmd.CommandTimeout = TimeOutInSec; object result = cmd.ExecuteScalar(); DbConn.Close(); return result; }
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