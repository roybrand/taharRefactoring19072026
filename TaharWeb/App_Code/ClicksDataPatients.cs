using System;
using System.Configuration;
using Clicks = NituvClicksProd;
using System.Xml;
using System.Linq;
using System.IO;
using System.Xml.Serialization;
using System.Web.Security;
using System.Net;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for SetRightsToClicksDataPatients
/// </summary>
public class ClicksDataPatients
{
    public ClicksDataPatients()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public string SetPatientTZToClicks(long TZnumber, int Mosad, string FullUserName)
    {
        
        // for debuging purpose with params 
        Log4.DebugFormat("ClicksDataPatients/SetPatientTZToClicks calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2}", TZnumber, Mosad, FullUserName);

        string strError = "";
        if (true)    //  swtich for running service 
        {
            long[] patientsList = { TZnumber };
            Mosad = 71;

            Clicks.NituvAddClient service = new Clicks.NituvAddClient("SecuredAuthenticationEndpoint");

            Clicks.MessageHeader msg = new Clicks.MessageHeader();
            msg.SourceApplicationCode = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
            msg.SourceMessageId = Guid.NewGuid().ToString();
            msg.SourceSIteId = Mosad;


            Clicks.AddPatientRelationServiceParameters param = new Clicks.AddPatientRelationServiceParameters();
            param.PatientsIds = patientsList;
            param.SysUserId = 13;
            param.UserDomainName = "clalit.org.il";
            param.UserGroup = 13;
            param.UserId = 13;

            int Days = int.Parse(ConfigurationManager.AppSettings["ClicksDataDaysAllow"]);
            param.ValidDate = DateTime.Now.AddDays(Days);

            // XmlSerializer xmlSerializer = new XmlSerializer(typeof(Clicks.AddPatientRelationServiceParameters));
           //  xmlSerializer.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvRequest250121.xml", FileMode.CreateNew), param);

            //XmlSerializer xmlSerializer1 = new XmlSerializer(typeof(Clicks.ClalitOnlineResponse));
            //xmlSerializer1.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvResponsetest250121.xml", FileMode.CreateNew), myResponse);

            Clicks.AddPatientRelationAddPatientRelationResponse myResponse = new Clicks.AddPatientRelationAddPatientRelationResponse();
            // run WS  and send error message if service was crashed 
            StackTrace stackTrace = new StackTrace();
            LoggerMessage loggerMessage = new LoggerMessage();
            loggerMessage.ServiceCode = "ClicksNituvWSError";
            loggerMessage.ServiceUrl = service.Endpoint.Address.ToString(); 
            loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            loggerMessage.TZNumber = TZnumber;
            loggerMessage.MosadCode = 0;
            int mosadRequest = 0;
            Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
            loggerMessage.MosadCode = mosadRequest;
            loggerMessage.Request = LoggerHelper.ToJson( param);
            loggerMessage.CurrentUser = System.Web.HttpContext.Current.Session["UserDomain"].ToString() + "/" + System.Web.HttpContext.Current.Session["UserName"].ToString();
            loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            int logId = new LogUtilityClass().InsertLog(loggerMessage);


            try
            {
                 myResponse = service.AddPatientRelation(msg, param);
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
                strError = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);

                //SendMail objMail = new SendMail();
                //strError = objMail.SendErrorMail(ex, "ClicksNituvWSError");
            }
            finally
            {
                service.Close();
            }


            if (myResponse != null)
            {
                int StatusCode = myResponse.nituvOutput.PatientCollection[0].StatusCode;
                strError = StatusCode == 0 ? "" : myResponse.nituvOutput.PatientCollection[0].StatusDescription;
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));


                // for error purpose with params 
                if (strError.Length>0)
                {
                    Log4.ErrorFormat("ClicksDataPatients/SetPatientTZToClicks  error on calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2},Error:{3}", TZnumber, Mosad, FullUserName, strError);
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error on call to WS ";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                   string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }

            }
            else
            {
                strError = "שגיאה כללית בפניה לשירות";
                // for error purpose with params 
                Log4.ErrorFormat("ClicksDataPatients/SetPatientTZToClicks general error on calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2}", TZnumber, Mosad, FullUserName);
                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "No Exeption";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "Error on call to WS ";
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
              string  strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

            }


        }

        return strError;

    }
    #region Not in Use
    //public string SetPatientTZToClicksOld(long TZnumber,int Mosad,string FullUserName)
    //{
    //    string strError = "";
    //    if (true)    //  swtich for running service 
    //    {
    //        long[] patientsList = { TZnumber };
    //        Mosad = 71;

    //        Clicks.ClalitOnlineGatewayRequest myRequest = new Clicks.ClalitOnlineGatewayRequest();

    //        myRequest.HeaderInfo = new Clicks.RequestHeaderInfo();
    //        myRequest.HeaderInfo.DateSent = DateTime.Today;
    //        myRequest.HeaderInfo.RequestId = Guid.NewGuid().ToString();
    //        myRequest.HeaderInfo.RootApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);



    //        Clicks.RequestService PacientRequest = new Clicks.RequestService();
    //        myRequest.Services = new Clicks.RequestService[] { PacientRequest };




    //        PacientRequest.ServiceInfo = new Clicks.RequestServiceInfo();
    //        PacientRequest.ServiceInfo.ResultFormat = "xml";
    //        PacientRequest.ServiceInfo.ServiceId = 161;
    //        PacientRequest.ServiceInfo.ServiceIdSpecified = true;


    //        PacientRequest.ServiceInfo.Sites = new Clicks.SiteInfo[] 
    //        { 
    //            new Clicks.SiteInfo()
    //            {
    //                SiteId = Mosad,
    //            }
    //        };

    //        PacientRequest.ServiceInfo.Sites[0].SiteIdSpecified = true;

    //        XmlDocument xml = GetXMLDocumentNewFormat(patientsList, FullUserName);

    //        XmlDocument doc = new XmlDocument();
    //        doc.LoadXml(xml.OuterXml);
    //        PacientRequest.Sub = doc.DocumentElement;

    //        Clicks.GatewayRequestClient myService = new Clicks.GatewayRequestClient();

    //        Clicks.ClalitOnlineResponse myResponse = myService.OnlineQuery(myRequest);

    //        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(Clicks.ClalitOnlineGatewayRequest));
    //        // xmlSerializer.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvRequest030517.xml", FileMode.CreateNew), myRequest);

    //        //XmlSerializer xmlSerializer1 = new XmlSerializer(typeof(Clicks.ClalitOnlineResponse));
    //        //xmlSerializer1.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvResponsetest050317.xml", FileMode.CreateNew), myResponse);

    //        if (myResponse != null)
    //        {
    //            int StatusCode = myResponse.Services[0].StatusCode;
    //            strError = StatusCode == 0 ? "" : myResponse.Services[0].StatusDescription;
    //        }
    //        else
    //            strError = "שגיאה כללית בפניה לשירות";


    //    }

    //    return strError;

    //}
    //private static XmlDocument GetXMLDocumentNewFormat(long[] patientsList, string FullUserName)
    //{
    //    XmlDocument xml = new XmlDocument();

    //    XmlElement parameters = xml.CreateElement("parameters");

    //    string serviceSchemaUrl = "http://schemas.datacontract.org/2004/07/Zihui.ServiceModules.Server.SI";
    //    string xmlArraySchema = "http://schemas.microsoft.com/2003/10/Serialization/Arrays";

    //    parameters.SetAttribute("xmlns:a", serviceSchemaUrl);
    //    parameters.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
    //    parameters.SetAttribute("xmlns", "http://tempuri.org/");

    //    xml.AppendChild(parameters);

    //    XmlElement element;

    //    element = xml.CreateElement("a", "Notes", serviceSchemaUrl);
    //    element.InnerText = FullUserName;
    //    parameters.AppendChild(element);

    //    XmlElement patients = xml.CreateElement("a", "PatientsIds", serviceSchemaUrl);
    //    patients.SetAttribute("xmlns:b", xmlArraySchema);

    //    foreach (long item in patientsList)
    //    {
    //        XmlElement patient = xml.CreateElement("b", "long", xmlArraySchema);
    //        patient.InnerText = item.ToString();
    //        patients.AppendChild(patient);
    //    }

    //    parameters.AppendChild(patients);

    //    element = xml.CreateElement("a", "SysUserId", serviceSchemaUrl);
    //    element.InnerText = "13";
    //    parameters.AppendChild(element);


    //    element = xml.CreateElement("a", "UserDomainName", serviceSchemaUrl);
    //    parameters.AppendChild(element);



    //    element = xml.CreateElement("a", "UserGroup", serviceSchemaUrl);
    //    element.InnerText = "13";
    //    parameters.AppendChild(element);

    //    element = xml.CreateElement("a", "UserId", serviceSchemaUrl);
    //    element.SetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
    //    parameters.AppendChild(element);



    //    element = xml.CreateElement("a", "ValidDate", serviceSchemaUrl);
    //    int Days = int.Parse(ConfigurationManager.AppSettings["ClicksDataDaysAllow"]);
    //    element.InnerText = DateTime.Now.AddDays(Days).ToString("yyyy-MM-ddTHH:mm:ss");
    //    parameters.AppendChild(element);



    //    return xml;
    //}
    #endregion

}