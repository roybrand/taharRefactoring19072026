using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using System.Data;
using System.Configuration;
using DALLibrary;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using CamilionMedDocLetter;
using FDChameleonLettersList;
using System.Text;
using Tahar.Utilities.LoginManagment;
using System.Diagnostics;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for CamilionWebServices
/// </summary>
public class CamilionWebServices
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;

    public CamilionWebServices(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    /// <summary>
    /// Get specific summary letter (bioPsychoSosial ) by hospital code  and patient ID 
    /// </summary>
    /// <param name="TZNumber">without check digit</param>
    /// <param name="MosadDemogCode"> Mosad code by demography</param>
    /// <param name="FromDate"> Get Letters List from any date to today</param>
    /// <param name="DocType">default type code - 59 </param>
    /// <param name="ErrorMessage">error message  </param>
    /// <returns></returns>
    public byte [] GetCamilionPatientSummaryLetter(long TZNumber, int MosadDemogCode,DateTime FromDate, int DocType, out string ErrorMessage)
    {

        int LetterID = 0;
        ErrorMessage = "";
        byte [] LetterSream = null;

        LetterID = GetCamilionPatientSummaryLettersList(TZNumber, MosadDemogCode, FromDate, DocType, out ErrorMessage);
        if (LetterID > 0)
        {
            // for debuging purpose with params 
            Log4.DebugFormat("CamilionWebServices/GetCamilionPatientSummaryLetter calls to WS SummaryLetterService.asmx TZ:{0},LetterCode:{1},MosadCode:{2},User:{3}", TZNumber, LetterID, MosadDemogCode, _DemoUserName + "/" + _UserDomain);


            SummaryLetterResponse myResponse = new SummaryLetterResponse();

            SummaryLetterRequest PacientRequest = new SummaryLetterRequest();
            SummaryLetterService myService = new SummaryLetterService();

            if (HttpContext.Current.Cache["wsurls"] == null)
                objCache.GetWSUrls();
          
            DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='camilsummaryletter' and MosadDemogCode=" + MosadDemogCode);
            if (URLRow.Length > 0)
                myService.Url = URLRow[0]["WSURL"].ToString();


            if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
            {
                ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
                myService.Credentials = credentials;
            }
            else
                myService.UseDefaultCredentials = true;

            PacientRequest.MessageInfo = new SummaryLetterMessageInfo();
            PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
            PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
            PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
            PacientRequest.MessageInfo.ServingApplication = 358; //  int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); 
            PacientRequest.MessageInfo.RequestingSite = MosadDemogCode;// 71;// (int)MosadCode;  
            PacientRequest.MessageInfo.ServingSite = MosadDemogCode;  //71;// (int)MosadCode; 126 -emek
            PacientRequest.Parameters = new SummaryLetterParameters();



            PacientRequest.Parameters.PatientID = TZNumber;
            PacientRequest.Parameters.DocumentID = LetterID;    //  for test code 554083 

            // XmlSerializer xmlSerializer = new XmlSerializer(typeof(SummaryLetterRequest));
            // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientSummaryLetter" + DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);
            StackTrace stackTrace = new StackTrace();
            LoggerMessage loggerMessage = new LoggerMessage();
            loggerMessage.ServiceCode = "CamilionSummaryLetterWSError"; 
            loggerMessage.ServiceUrl = myService.Url;
            loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            loggerMessage.TZNumber = TZNumber;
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
                myResponse = myService.SummaryLetterQuery(PacientRequest);

             //   XmlSerializer xmlSerializer1 = new XmlSerializer(typeof(SummaryLetterResponse));
              //  xmlSerializer1.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientSummaryLetterResponse" + DateTime.Now.ToString("ddmmyyyy_HHmmss") + ".xml", FileMode.CreateNew), myResponse);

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
                //ErrorMessage = objMail.SendErrorMail(ex, "CamilionSummaryLetterWSError");
                // for error purpose with params 
                Log4.ErrorFormat("CamilionWebServices/GetCamilionPatientSummaryLetter  general error on call to WS SummaryLetterService.asmx TZ:{0},LetterCode:{1},MosadCode:{2},User:{3}", TZNumber, LetterID, MosadDemogCode, _DemoUserName + "/" + _UserDomain);
                return null;
            }

            if (myResponse.Results != null)
            {
                if (myResponse.Results.Stream != null)
                {
                    new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                    LetterSream = Convert.FromBase64String(myResponse.Results.Stream);
                    //SaveStreamAsFile(LetterSream);   // for testing only !!!
                }
                else
                {
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error on call to WS ";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                  string   strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }

            }
            else
            {
                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "No Exeption";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "Error on call to WS ";
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                string strErrorMessage  = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
                // for error purpose with params 
                Log4.ErrorFormat("CamilionWebServices/GetCamilionPatientSummaryLetter  general error on call to WS SummaryLetterService.asmx TZ:{0},LetterCode:{1},MosadCode:{2},User:{3}", TZNumber, LetterID, MosadDemogCode, _DemoUserName + "/" + _UserDomain);
            }
           
        }
        return LetterSream;
    }

    private int GetCamilionPatientSummaryLettersList(long TZNumber, int MosadDemogCode,DateTime FromDate,int DocType, out string ErrorMessage)
    {
        ErrorMessage = "";
        
        // for debuging purpose with params 
        Log4.DebugFormat("CamilionWebServices/GetCamilionPatientSummaryLettersList calls to WS SummaryLettersListService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadDemogCode, _DemoUserName + "/" + _UserDomain);


        DataSet dsPatientLetters = new DataSet();   


        SummaryLettersListResponse myResponse = new SummaryLettersListResponse();

        SummaryLettersListRequest PacientRequest = new SummaryLettersListRequest();
        SummaryLettersListService myService = new SummaryLettersListService();

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;

        PacientRequest.MessageInfo = new SummaryLettersListMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 358; //  int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); 
        PacientRequest.MessageInfo.RequestingSite = MosadDemogCode; // 71 //;// (int)MosadCode;  
        PacientRequest.MessageInfo.ServingSite = MosadDemogCode;  //71;// (int)MosadCode; 126 -emek
        PacientRequest.Parameters = new SummaryLettersListParameters();


        SummaryLettersListPatient [] myPatient = new SummaryLettersListPatient[1];
        myPatient[0] = new SummaryLettersListPatient();
        myPatient[0].PatientID = TZNumber;
        myPatient[0].FromDate = DateTime.Parse(FromDate.ToLongDateString());
        myPatient[0].ToDate = DateTime.Parse(DateTime.Today.ToLongDateString());
        myPatient[0].FilteringType = 1;

        int[] myDocTypes = new int[1];
        myDocTypes[0] = DocType;

        PacientRequest.Parameters.Patients = myPatient;
        PacientRequest.Parameters.DocumentTypes = myDocTypes;



        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(SummaryLettersListRequest));
        //xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientSummaryLettersListRequest" + DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "CamilionSummaryLettersListWSError";
        loggerMessage.ServiceUrl = myService.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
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
            myResponse = myService.SummaryLettersListQuery(PacientRequest);

            //XmlSerializer xmlSerializer1 = new XmlSerializer(typeof(SummaryLettersListResponse));
            //xmlSerializer1.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientSummaryLettersListResponse" + DateTime.Now.ToString("ddmmyyyy_HHmmss") + ".xml", FileMode.CreateNew), myResponse);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "CamilionSummaryLettersListWSError");
            // for error purpose with params 
            Log4.ErrorFormat("CamilionWebServices/GetCamilionPatientSummaryLettersList  general error on call to WS SummaryLettersListService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadDemogCode, _DemoUserName + "/" + _UserDomain);
            return 0;
        }


        bool isError = false;
        int letterID = 0;
        DateTime CurrentDocDate=DateTime.MinValue;

        if (myResponse.Results != null)
        {
            if (myResponse.Results.Patients != null)
            {
                if (myResponse.Results.Patients[0].Units != null)
                {
                    new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
                    for (int UnitID = 0; UnitID < myResponse.Results.Patients[0].Units.Length; UnitID++)
                    {
                        var docList = myResponse.Results.Patients[0].Units[UnitID].Documents.ToList();
                        var MaxRow = docList.FirstOrDefault(x=> x.EventDate == docList.Max(y => y.EventDate));
                        try
                        {
                            if (CurrentDocDate < MaxRow.EventDate)
                            {
                                letterID = MaxRow.DocumentID;
                                CurrentDocDate = MaxRow.EventDate;
                            }
                        }
                        catch 
                        {

                        }
                       
                    }
                }
                else
                {
                  
                    ErrorMessage = myResponse.StatusDescription;
                    isError = true;
                }

            }
            else
            {
              
                ErrorMessage = myResponse.StatusDescription;
                isError = true;
            }
        }
        else
        {
           
            ErrorMessage = myResponse.StatusDescription;
            isError = true;
        }

        if (isError)
       
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error No records on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
            // for error purpose with params 
            Log4.ErrorFormat("CamilionWebServices/GetCamilionPatientSummaryLettersList  general error on call to WS SummaryLettersListService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadDemogCode, _DemoUserName + "/" + _UserDomain);
        }
        return letterID;
    }

    //for testing only !!!
    private void SaveStreamAsFile(byte[] FileStream)
    {
       File.WriteAllBytes(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientSummaryLetter" + DateTime.Now.ToString("ddmmyyyy_HHmmss") + ".pdf", FileStream);
    }

}