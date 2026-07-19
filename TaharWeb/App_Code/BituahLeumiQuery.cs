using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using System.Data;
using System.Configuration;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using BituahLeumiWS;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for ClinicHistoryInfoNew
/// </summary>
public class BituahLeumiQuery
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;

    public BituahLeumiQuery(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
   

    public DateTime CheckPatientDeathDate(string TZNumber, int MosadCode, out int ErrorCode, out string ErrorMessage)
    {
        ErrorMessage = "";
        // for debuging purpose with params 
        Log4.DebugFormat("BituahLeumiQuery/CheckPatientDeathDate calls to WS NationalInsuranceInstituteService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);

        ErrorCode = 0;
        DateTime DeathDate = DateTime.MinValue;
        string strTZNumber = "000000000";
        strTZNumber = strTZNumber.Substring(0, strTZNumber.Length - TZNumber.Length) + TZNumber;
        NationalInsuranceInstituteResponse myResponse = new NationalInsuranceInstituteResponse();

        NationalInsuranceInstituteRequest PacientRequest = new NationalInsuranceInstituteRequest();
        NationalInsuranceInstituteService myService = new NationalInsuranceInstituteService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;


        PacientRequest.MessageInfo = new NationalInsuranceInstituteMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 453;
        PacientRequest.MessageInfo.RequestingSite = (int)MosadCode;
        PacientRequest.MessageInfo.ServingSite = 71;
        PacientRequest.Parameters = new NationalInsuranceInstituteParameters();
        PacientRequest.Parameters.InputBuffer = "Z14_SKL$M2G*4E#FR9TY01KB1Z00100" + strTZNumber; // "039886270";// + "ירצמ          " + "לאלג    " + "29/04/1983"

        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(NationalInsuranceInstituteRequest));
        //  xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\BituahLeumi200819.xml", FileMode.CreateNew), PacientRequest);

        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "BituahLeumiWSError"; 
        loggerMessage.ServiceUrl = myService.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        int TZNumberRequest = 0;
        Int32.TryParse(strTZNumber, out TZNumberRequest);
        loggerMessage.TZNumber = TZNumberRequest;
        int mosadRequest = 0;
        Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(PacientRequest);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);



        // run WS  and send error message if service was crashed 
        try
        {
            myResponse = myService.NationalInsuranceInstituteQuery(PacientRequest);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "BituahLeumiWSError");
        }



        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

            string[] WSAnswer = myResponse.Results.OutputBuffer;
            if (WSAnswer[0].ToUpper().IndexOf("BZ4") > 0)
            {
                string strDate = WSAnswer[0].Substring(WSAnswer[0].Length - 8);
                DateTime.TryParse(strDate.Substring(0, 2) + "/" + strDate.Substring(2, 2) + "/" + strDate.Substring(4, 4), out DeathDate);
            }

        }
        else
        {
            // for error purpose with params 
            Log4.ErrorFormat("BituahLeumiQuery/CheckPatientDeathDate no records on call to WS NationalInsuranceInstituteService.asmx TZ:{0},MosadCode:{1},User:{2},ErrorCode:{3}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain, myResponse.StatusCode);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error No records on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

            if (myResponse.StatusCode > 0)
                ErrorCode = myResponse.StatusCode;
        }

        return DeathDate;
    }


}