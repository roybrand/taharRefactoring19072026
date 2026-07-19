<%@ WebHandler Language="C#" Class="OpenTextHandler" %>

using System;
using System.Web;
using System.Net;
using System.Configuration;
using System.Collections.Specialized;
using Infrastructure.Configuration;
using Infrastructure.Configuration.Interfaces;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;

public class OpenTextHandler : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    private string domain = string.Empty;
    private string userName = string.Empty;
    private string otGuid = string.Empty;

    public void ProcessRequest(HttpContext context)
    {
        insertLog("start OpenTextHandler.ProcessRequest");
        domain = context.Session["UserDomain"] as string;
        userName = context.Session["UserName"] as string;
        otGuid = context.Request.QueryString["OT_GUID"];

        try
        {

            // 🔹 קבלת OT_GUID

            context.Response.TrySkipIisCustomErrors = true;

            if (string.IsNullOrEmpty(otGuid))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("חסר מידע לאיחזור הקובץ");
                insertLog("missing required information to retrieve the file");
                return;
            }

            //בדיקת הרשאה


            if (string.IsNullOrEmpty(userName))
            {
                context.Response.StatusCode = 401; // לא מחובר
                context.Response.Write("המשתמש אינו מחובר");
                insertLog("01 - Unauthorized access attempt: user is not authenticated");
                return;
            } 



            insertLog(string.Format("{0}\\{1} is trying to watch file {2} in OpenText", domain, userName, otGuid));
            // 🔹 קריאת URL בסיס מהקונפיג
            IPdfAutoAttachConfig config = new PdfAutoAttachWebConfigReader();
            string baseUrl = config.GetReadOpenTextFile();

            if (string.IsNullOrEmpty(baseUrl))
            {
                context.Response.StatusCode = 500;
                context.Response.Write("Missing OpenText base URL");
                return;
            }

            string url = baseUrl + otGuid;

            using (WebClient client = new WebClient())
            {
                client.UseDefaultCredentials = true;

                byte[] data = client.DownloadData(url);

                string contentType = client.ResponseHeaders["Content-Type"];

                context.Response.Clear();

                if (!string.IsNullOrEmpty(contentType))
                    context.Response.ContentType = contentType;
                else
                    context.Response.ContentType = "application/pdf";

                context.Response.AddHeader("Content-Disposition", "inline");

                context.Response.BinaryWrite(data);
                context.Response.Flush();
            }
            insertLog(string.Format("{0}\\{1} successfully watched file {2} in OpenText", domain, userName, otGuid));
        }
        catch (WebException ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("שגיאה באיחזור הקובץ");
            insertLog(string.Format("{0}\\{1} failed to watch file {2} in OpenText", domain, userName, otGuid));

        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("שגיאה - פנה למנהל המערכת");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }

    #region log
    private void insertLog(string msg, long ClientId = 0)
    {
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "";
        loggerMessage.ServiceUrl = ConfigurationManager.AppSettings["site"];
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(1).GetMethod().Name;

        loggerMessage.TZNumber = ClientId;
        int mosadRequest = 0;
        Int32.TryParse(HttpContext.Current.Session["UserMosad"] as string, out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.CurrentUser = domain + @"/" + userName;
        loggerMessage.IP = HttpContext.Current.Session["ClientIP"] as string;//Request.UserHostAddress;
        loggerMessage.Request = msg;
        int logId = new LogUtilityClass().InsertLog(loggerMessage);
    }

    private void insertErrLog(Exception ex, string funcName)
    {
        LogUtilityClass log = new LogUtilityClass();
        log.InsertErrorLog(new ErrorsMessage
        {
            Message = "Failed during " + funcName,
            TechnicalMessage = ex.Message,
            StackTrace = ex.StackTrace
        }, ex, "15");

    }
    #endregion log
}
