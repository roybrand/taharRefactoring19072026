using DALLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Tahar.Utilities.LoginManagment;

namespace BLLibrary
{
   public class blLogUtility
    {
        public DataSet GetvLogServices()
        {
            DataSet vResult = new DataSet();
            vResult = new LogUtility().GetvLogServices();

            return vResult;
        }

        public void UpdateLogService(int id,  string userMessage , string updateUser)
        {
            new LogUtility().UpdateLogService(id ,  userMessage, updateUser);
        }
        public  int InsertLog(LoggerMessage loggerMessage)
        {
            int logIdRow ;

            logIdRow = new LogUtility().InsertLog(loggerMessage);
            
            //  return (new LogUtility().InsertLog(loggerMessage));
            return logIdRow;
        }

        public string InsertErrorLog(ErrorsMessage ex, string serviceCode)
        {
            int logErrorId = 0;
            logErrorId =  new LogUtility().InsertErrorLog(ex, serviceCode);
            new LogUtility().InsertLogLogError(logErrorId, ex.LogId);
            new LogUtility().UpdateLog(ex.LogId, 0, "");
            return  (new LogUtility().getDescriptionError(serviceCode)); //string.Empty; 
        }

        public void UpdateLog(int logId, int isSuccess, string response =  null)
        {
            new LogUtility().UpdateLog(logId, isSuccess, response);
        }

        public DataTable GetvLogServicesByParams(string service, string hebServiceValue, string message, string freeText)
        {
            DataSet vResult = new DataSet();
            vResult = new LogUtility().GetvLogServicesByParams(service, hebServiceValue, message, freeText);

            return vResult.Tables[0];
        }

        public DataTable GetHebServices()
        {
            DataSet vResult = new DataSet();
            vResult = new LogUtility().GetHebServices();
            return vResult.Tables[0];
        }

        public DataTable GetvLog(VLogParams vLogParams)
        {
            DataSet vResult = new LogUtility().GetvLog(vLogParams);
            return vResult.Tables[0];
        }

        public DataRow GetLogDetailsById(int id, bool details) => new LogUtility().GetLogDetails(id, details).Tables[0].Rows[0];

    }
}
