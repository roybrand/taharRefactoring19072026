using DALLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tahar.Utilities.LoginManagment;


namespace HandShakeLib_net48
{
    public static class HandShakeLogService
    {

        private static void insertLog(string msg)
        {
            StackTrace stackTrace = new StackTrace();
            LoggerMessage loggerMessage = new LoggerMessage();
            loggerMessage.ServiceCode = "";
            loggerMessage.ServiceUrl = "HandShakeLib_net48";
            loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(1).GetMethod().Name;
            loggerMessage.TZNumber = 0;
            loggerMessage.Request = msg;
            int logId = new LogUtility().InsertLog(loggerMessage);            
        }

        public static void Log(string msg)
        {
            insertLog(msg);
        }
    }
}
