using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Net;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using System.Threading.Tasks;
using System.Collections.Generic;
using ADWebService;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;


/// <summary>
/// Summary description for ADService
/// </summary>
public class ADService
{
    public ADService()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public dsUsers.UsersDataDataTable GetUserADProps(string UserName, string DomainName, int Mosad, out string ErrorMessage)
    {

        ErrorMessage = "";
        // for debuging purpose with params 
        Log4.DebugFormat("ADService/GetUserADProps calls to WS LookUpEmployeeService.asmx Username:{0},DomainName:{1},MosadCode:{2},User:{3}", UserName, DomainName, Mosad);

        dsUsers.UsersDataDataTable tblResult = new dsUsers.UsersDataDataTable();
        LookUpEmployeeResponseClalitOnLineResponse myResponse = new LookUpEmployeeResponseClalitOnLineResponse();
        LookUpEmployeeClalitOnLine PacientRequest = new LookUpEmployeeClalitOnLine();
        LookUpEmployeeService myService = new LookUpEmployeeService();

        myService.UseDefaultCredentials = true;

        PacientRequest.MessageInfo = new LookUpEmployeeDataMessageInfo();
        PacientRequest.MessageInfo.DateSent = DateTime.Today;
        PacientRequest.MessageInfo.MessageID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.Application = 430;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //
        PacientRequest.MessageInfo.InstituteCode = Mosad;

        PacientRequest.Parameters = new LookUpEmployeeDataParameters();
        PacientRequest.Parameters.UserName = UserName;
        PacientRequest.Parameters.IDCheckNumberSpecified = false;
        PacientRequest.Parameters.IDNumberSpecified = false;
        PacientRequest.Parameters.FullDomainName = DomainName;


        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "ADInfoWSError";
        loggerMessage.ServiceUrl = myService.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = 0;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(PacientRequest);
        loggerMessage.CurrentUser = DomainName + "/" + UserName;
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);

        try
        {
            myResponse = myService.LookUpEmployee(PacientRequest);
        }
        catch (Exception ex)
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = ex.Message;
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = (ex.InnerException != null) ? ex.InnerException.Message : string.Empty;
            exMessage.Source = ex.Source; //stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            exMessage.TargetSite = (ex.TargetSite != null) ? ex.TargetSite.ToString() : string.Empty;
            exMessage.StackTrace = ex.StackTrace;
            ErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);

            //SendMail objMail = new SendMail();
            //ErrorMessage = objMail.SendErrorMail(ex, "ADInfoWSError");
            // for error purpose with params 
            Log4.ErrorFormat("ADService/GetUserADProps error on calls to WS LookUpEmployeeService.asmx Username:{0},DomainName:{1},MosadCode:{2},User:{3}", UserName, DomainName, Mosad);

        }

        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

            tblResult.AddUsersDataRow(UserName, myResponse.Results.FirstName, myResponse.Results.LastName, myResponse.Results.Email,
                                        myResponse.Results.BusinessTelephone, myResponse.Results.Assignation1.CompanyCode);
        }

        else//myResponse.Results == null
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error No records on call to WS";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
           string  strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

        }
        return tblResult;

    }
}
