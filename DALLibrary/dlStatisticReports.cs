using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary.DataSets;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlStatisticReports
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";

        public dlStatisticReports()
        {
            objConnect = new DBConnect();
        }

        public DataSet GetReport(int Mosad, short ReportType, DateTime FromDate, DateTime ToDate)
        {
            string procedureName = "";                
            switch(ReportType)
            {
                case 1:
                    procedureName = "spRequestsStatisticReport";
                    break;
                case 2:
                    procedureName = "spIncomeStatisticReport";
                    break;
                case 3:
                    procedureName = Mosad == 860000 ? "spUsersStatisticReportMor" : "spUsersStatisticReport";
                    break;
                case 4:
                    procedureName = "spRequirementsStatisticReport";
                    break;
            }


            SqlCommand cmd = new SqlCommand(procedureName, objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("FromDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("ToDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;            
            return objConnect.Execute(cmd);
        }
        public void BuildStatisticsReportForExcel(int MosadCode,DateTime FromDate, DateTime ToDate, int ReportType, string UserName)
        {

            SqlCommand cmd = new SqlCommand("spBuildStatisticsReportForExcel", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = MosadCode;
            cmd.Parameters.Add("@FromDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
            cmd.Parameters.Add("@Username", SqlDbType.VarChar,30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("@ReportType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportType;
            objConnect.ExecuteNonQuery(cmd);


        }

        public DataSet GetDataForExcelReport(string UserName, int ReportType)
        {
            SqlCommand cmd = new SqlCommand("spGetDataForExcelReport", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("ReportType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportType;
            return objConnect.Execute(cmd);

        }
    }

     
}
