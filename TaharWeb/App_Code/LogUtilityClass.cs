using BLLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Tahar.Utilities.LoginManagment;
using System.Web;
using System.Diagnostics;
using System.Reflection;
using PhysioTherapyNew;
using Newtonsoft.Json;
/// <summary>
/// Summary description for LogUtilityClass
/// </summary>

//public class LogParams
//{
//    public LogParams() { }
//    public string HebService = string.Empty;
//    public string ServiceUrl = string.Empty;
//    public string Sourse = string.Empty;
//    public string Request = string.Empty;
//    public int MosadCode = 0;
//    public long TZNumber = 0;
//    public string Response = string.Empty;
//    //dateTime
//    //ip
//    //currentUser

//}
public class LogUtilityClass
{
   public static  LoggerMessage loggerMessage;
    public LogUtilityClass()
    {
        // _loggerMessage = new LoggerMessage();
        //
        // TODO: Add constructor logic here
        //
        
    }
    public  int InsertLog(LoggerMessage _loggerMessage)
    {

        int logIdRow = 0;
        loggerMessage = new LoggerMessage();
        loggerMessage = _loggerMessage;
        loggerMessage.LogLevel = LogLevelEnum.Information;
        LoggerManagment.Log(loggerMessage);
         logIdRow = new blLogUtility().InsertLog(loggerMessage);


      
        return (logIdRow);
    }


    public void  UpdateLog(int logId, int isSuccess , string response = null)
    {
        new blLogUtility().UpdateLog(logId, isSuccess, response );
    }
    public string InsertErrorLog(ErrorsMessage exMessage,Exception ex,  string serviceCode)
    {

        string userMessage = new blLogUtility().InsertErrorLog(exMessage, serviceCode);

        if (loggerMessage == null) loggerMessage = new LoggerMessage();
        loggerMessage.errorsMessage = new ErrorsMessage();
        loggerMessage.errorsMessage = exMessage;
        loggerMessage.LogLevel = LogLevelEnum.Error;
        LoggerManagment.Log(loggerMessage);
        string ErrorMessage = string.Empty; 
        
        if (ex != null)
        {
            try
            {
                SendMail objMail = new SendMail();
                ErrorMessage = objMail.SendErrorMail(ex, serviceCode);
            }
            catch {}
        }



        if (userMessage.Trim() == string.Empty)
            return ErrorMessage;
        //userMessage = ErrorMessage; 
        else
        {
            return (ErrorMessage + " " + userMessage);
            //userMessage = ErrorMessage + " " + userMessage; //return  ErrorMessage + " " + userMessage;
        }

        //return userMessage;
    }

    //internal LoggerMessage CreatetLog(int serviceId, string serviceUrl, string sourse, long tZNumber, int mosadCode, string request , string currentUser)
    //{
    //    LoggerMessage loggerMessage = new LoggerMessage();
    //    loggerMessage.ServiceId = serviceId;
    //    loggerMessage.ServiceUrl = serviceUrl;
    //    loggerMessage.Sourse = sourse;
    //    loggerMessage.TZNumber = tZNumber;
    //    loggerMessage.MosadCode = mosadCode;
    //    loggerMessage.Request = request;
    //    loggerMessage.CurrentUser = currentUser;//Session["currentUser"].ToString();
    //    loggerMessage.IP = "";//Session["ClientIP"].ToString();//Request.UserHostAddress;
    //    return loggerMessage;
    //}

    //Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
    //LogUtilityClass.LogBeforeWS(new StackTrace().GetFrame(0).GetMethod(), wsCode, wsUrl, tz, mosad, request);
    //LogUtilityClass.LogBeforeWS(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod(), "SendingOTProccess", myClient.Endpoint.ListenUri.ToString(), long.Parse(Request.PatientID), glbMosadCode, Request, glbUserFullName);
    public int LogBeforeWS(MethodBase method, string wsCode, string wsUrl,long tz, int mosad, object request, string user)
    {
        try
        {
            LoggerMessage loggerMessage = new LoggerMessage();
            loggerMessage.ServiceCode = wsCode;
            loggerMessage.ServiceUrl = wsUrl;
            loggerMessage.Sourse = method.DeclaringType.FullName + "." + method.Name;
            loggerMessage.TZNumber = tz;
            loggerMessage.MosadCode = mosad;
            loggerMessage.Request = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request);
            loggerMessage.CurrentUser = user;
            loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            return InsertLog(loggerMessage);

        }
        catch
        {
            return 0;
        }
    }

    public static string LogNoRecords(int logId, MethodBase methodBase, string serviceCode, string serviceName)
    {
        var exMessage = new ErrorsMessage(logId, methodBase, serviceName);
        return new LogUtilityClass().InsertErrorLog(exMessage, null, serviceCode);
    }

}

public static class LoggerHelper
{
    public static string ToJson(object response)
    {
        JsonSerializerSettings jss = new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };
        return JsonConvert.SerializeObject(response, Formatting.Indented, jss);
    }
}