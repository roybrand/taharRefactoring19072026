//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Web.Script.Serialization;
//using System.Web;

//using System.Data;
//using DALLibrary.DataSets;
//using System.Data.SqlClient;



using System;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Tahar.Utilities.LoginManagment;
//using BLLibrary;

namespace DALLibrary
{
    
    public class LogUtility 
    {
        private string SQLComm;
        //public Message message;
        public LogUtility()
        {
            //objConnect = new DbConnect();
        }

        public DataSet GetvLogServices() => DbConnect.GetProps(@"SELECT [RowID],[ErrorCode],[ErrorDesc],[Service],[HebService],[UserMessage] FROM [dbo].[Tbl_SystemErrorsMessages];");


        public void UpdateLogService(int id,  string userMessage, string updateUser)
        {
            //SQLComm = @"UPDATE ServiceLog SET 
            //            Service = '" + service 
            //      + "', HebService= '"+ hebService 
            //      + "', ErrorDesc= '" + errorDesc 
            //      +"', UserMessage= '" + userMessage 
            //+ "' where Id=" + id + ";";

            SQLComm = @"UPDATE Tbl_SystemErrorsMessages SET 
                        UserMessage= '" + userMessage.Replace("'","`")
                  + "', UpdateUser= '" + updateUser
           + "' where RowID=" + id + ";";
            DbConnect.NonQuery(SQLComm);

           
        }

        public DataSet GetvLogServicesByParams(string service, string hebServiceValue, string message, string freeText)
        {
            SQLComm = @"Select [RowID],[Service],[HebService],[ErrorCode],[ErrorDesc],[UserMessage],[UpdateUser] FROM [Tbl_SystemErrorsMessages] ";
            string SQLWhere = "";

           if (service.Trim().Length > 0) 
                SQLWhere += @"[Service]  LIKE '%" + service + "%' ";
           
           
           if (hebServiceValue.Trim().Length > 0)
            {
                SQLWhere += SQLWhere != string.Empty ? "AND " : String.Empty;
                SQLWhere += " [HebService]  LIKE '%" + hebServiceValue + "%' ";
            }
               
           

            if (message.Trim().Length > 0)
            {
                SQLWhere += SQLWhere != string.Empty ? "AND " : String.Empty;
                SQLWhere += "AND [UserMessage]  LIKE '%" + message + "%' ";
            }
               
           

            if (freeText.Trim().Length > 0)
            {
                SQLWhere += SQLWhere != string.Empty ? "AND " : String.Empty;
                SQLWhere += "[Service]  LIKE '%" + freeText + "%' OR [HebService]  LIKE '%" + freeText + "%' OR [UserMessage]  LIKE '%" + freeText + "%' ;";
            }
            if (SQLWhere.Trim().Length > 0)
                SQLWhere = "WHERE " + SQLWhere;
            SQLComm += SQLWhere;

            return DbConnect.GetProps(SQLComm );
        }

        public DataSet GetvLog(VLogParams v)
        {
            SQLComm = $@"SELECT TOP(2000) Id, HebService, shortService, CurrentUser, Date, IP, IsSuccess, ErrorDesc,UserMessage,TZnumber, MosadCode
                        FROM vLog where 1=1 
                        {(v.tz.Trim()==""?"":$"and TZnumber='{v.tz}'")}
                        {(v.mosad=="0"?"":$"and MosadCode={v.mosad}")}
                        {(v.HebService.Trim()==""?"":$"and HebService='{v.HebService}'")}
                        {(v.dateFrom.Trim()==""?"":$"and Date >= CONVERT(DATETIME,'{v.dateFrom}',103)")}
                        {(v.dateTo.Trim()==""?"":$"and Date <= DATEADD(day, 1, CONVERT(DATETIME,'{v.dateTo}',103))")}
                        order by id desc;";
            return DbConnect.GetProps(SQLComm);

        }

        public DataSet GetLogDetails(int id, bool details)
        {
            //get details or additional information
            var fields = details ? "Source, ErrorCode, Message,TechnicalMessage, TargetSite, StackTrace" : "Service, Request, Response";
            SQLComm = $@"SELECT {fields} FROM vLog where Id = {id}";
            
            return DbConnect.GetProps(SQLComm);

        }

        public DataSet GetHebServices()
        {
            DataSet vResult = new DataSet();
            SQLComm = @"select	'' as RowId,
			'הכל' as HebService
	union
	select	distinct RowId,
			HebService			
	from	Tbl_SystemErrorsMessages 
            where HebService IS NOT NULL 
            and HebService <> '';	";

            vResult = DbConnect.GetProps(SQLComm);
            return vResult;
        }

        public int InsertErrorLog(ErrorsMessage ex,  string serviceCode)
        {
            int logErrorId = 0;
            SQLComm = @"INSERT INTO [dbo].[LogError]
            ([Message],[TechnicalMessage],[LogId],[Date])
              VALUES ('" + ex.Message.Replace("'", "''") + "' , '" //msg.ToString()
                        + ex.TechnicalMessage.Replace("'", "''") + "', '"//msg.TechnicalMessage
                        + ex.LogId.ToString() + "', "//LogId
                               //+ "" + "," //cuurentUser
                        + "GETDATE()  ); "
                        + "SELECT @@IDENTITY AS 'Id';";
            logErrorId = DbConnect.GetIntValueFromQuery(SQLComm);

            //InsertLogLogError(logErrorId, logId);
            return (logErrorId);
            //objConnect.NonQuery(SQLComm);
           
        }

        public string getDescriptionError(string serviceCode)
        {
            //string userMessage = "בעיה באיתור השגיאה";
            ////,[UserMessage]
            //SQLComm = @"
            //select [ErrorDesc]
            //from Tbl_SystemErrorsMessages
            //where ErrorCode = '" + serviceCode + "'";
            //DataSet vResult = new DataSet();
            //vResult = objConnect.GetProps(SQLComm);
            //if (vResult != null && vResult.Tables[0] != null && vResult.Tables[0].Rows[0] != null && vResult.Tables[0].Rows[0]["ErrorDesc"] != null)
            //        userMessage = vResult.Tables[0].Rows[0]["ErrorDesc"].ToString(); 

            //return userMessage; 
            return string.Empty;

        }


        // פונקציה static
        //  public int InsertErrLog(Message msg, string userNT = null)
        //public int InsertErrLog(string msg, string technicalMessage, string msgSource,   string cuurentUser = null)
        //{
        //    int errorId = 0;
        //    SQLComm = @"INSERT INTO [dbo].[LogError]
        //    ([Message],[TechnicalMessage],[Source],[CuurentUser],[Date])
        //      VALUES (" + msg+ " , " //msg.ToString()
        //                + technicalMessage + ","//msg.TechnicalMessage
        //                + msgSource + ","//msg.Source
        //                + cuurentUser + ","//cuurentUser
        //                + "GETDATE()); ";
        //    //    return logRow.Id;
        //    objConnect.NonQuery(SQLComm);
        //    return (objConnect.GetIntValueFromQuery(SQLComm));
        //    //errorId = objConnect.GetIntValueFromQuery(SQLComm);
        //    //return errorId;

        //    }


        // public static void InsertLogLogError(List<Message> Messages, int logId)
        public  void InsertLogLogError(int msgId , int logId)
        {
            //foreach (Message msg in Messages)
            //{
            SQLComm = @"INSERT INTO [dbo].[LogLogError]
            ([LogId],[LogErrorId])
              VALUES (" + logId + " , "
                   + msgId + ");";
            //    return logRow.Id;
            DbConnect.NonQuery(SQLComm);
            //}


           
        }
        //static
        public  int InsertLog(LoggerMessage loggerMessage)
        {

            string response = string.IsNullOrEmpty(loggerMessage.Response)
                ? "null"
                : loggerMessage.Response.Replace("'", "`");

            int logRowId = 0;
            SQLComm = @"INSERT INTO [dbo].[Log]
            ([Source],[ServiceCode],[Service],[Request]  , [Date]  ,[CurrentUser] ,[IP] , [TZNumber] ,[MosadCode] ,[Response])
              VALUES ('" + loggerMessage.Sourse + "' , '"
                              + loggerMessage.ServiceCode + "', '"
                            + loggerMessage.ServiceUrl + "', '"
                            + loggerMessage.Request.Replace("'","`") + "', "
                            + "GETDATE(), '"//+ DateTime.Now.ToString() + ","
                            + loggerMessage.CurrentUser + "', '" //User.Identity.Name 
                            + loggerMessage.IP + "', "
                            + loggerMessage.TZNumber + ", "
                            + loggerMessage.MosadCode + ", "
                            + response + 
                            ");  " +//Request.UserHostAddress
                            " SELECT @@IDENTITY AS 'Id';";



                logRowId = DbConnect.GetIntValueFromQuery(SQLComm);
            
           
            return (logRowId);
            //return logRowId;
        }


        //static
        public void UpdateLog(int id, int isSuccess ,  string response)
        {
            //if (response.Length > 8000)
            //    response = response.Substring(0, 7999);
            //Update isSuccess also
            try
            {
                SQLComm = "UPDATE Log set Response = '" + response.Replace("'", "`") + "', IsSuccess= "+ isSuccess + " WHERE Id = " + id+";";

                DbConnect.NonQuery(SQLComm);
            }
            catch (Exception)
            {
                try
                {
                    SQLComm = "UPDATE Log set Response = 'to long response - huge data', IsSuccess= " + isSuccess + " WHERE Id = " + id + ";";

                    DbConnect.NonQuery(SQLComm);
                }
                catch {}
                
            }
            
            
        }

        //static
      

    }
    public class VLogParams
    {
        public string tz = ""; public string mosad = ""; public string HebService = ""; public string dateFrom = ""; public string dateTo = "";
    }

}
