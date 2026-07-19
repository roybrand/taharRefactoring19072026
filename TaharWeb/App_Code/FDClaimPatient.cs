using System;
using System.Web;
using System.Data;
//using FDChameleonServices;
using FDDepart = FDGetCamilionDepart;
using FDPatients = FDGetCamilionPatients;
using System.Configuration;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for FDClaimPatient
/// </summary>
public class FDClaimPatient
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;
    public static string ClaimFormUrl;
    public FDClaimPatient()
    {
        ClaimFormUrl = "";
        if (HttpContext.Current.Cache["global"] == null)
        {
            CacheManage objCasheManage = new CacheManage();
            objCasheManage.GetGlobalParams();
        }

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='ClaimFormsMainURL'";
        if (vGlobals.Count > 0)
        {
            ClaimFormUrl = vGlobals[0]["ParamValue"].ToString();
        }
    }



    public string TZSB(long lTZ)
    {
        int tmp, i = 11, n0, n = 0, sb;
        while (lTZ > 0)
        {
            tmp = (int)lTZ % 10;
            lTZ = lTZ / 10;       // remove last digit
            n0 = tmp * (i % 2 + 1);  //  2,1,2,1,2,1,....
            n0 = n0 > 9 ? (n0 / 10) + (n0 % 10) : n0;
            n += n0;
            i--;
        }
        sb = (10 - (n % 10)) % 10;// ((n / 10) +  - n;(n +) / 10

        return sb.ToString();
    }


    public DataSet GetDepartsListByHosp(int HospDemogCode, out string ErrorMessage, string FullUserName)
    {
        DataSet ds1 = new DataSet();

        ErrorMessage = "";

        // for debuging purpose with params 
        Log4.DebugFormat("FDClaimPatient/GetDepartsListByHosp calls to WS SumHospitalizedDepartments/QuerySumByDep.svc HospBLCode:{0},User:{1}", HospDemogCode, FullUserName);


        FDDepart.ServiceResponse myResponse = new FDDepart.ServiceResponse();

        FDDepart.ServiceRequest PacientRequest = new FDDepart.ServiceRequest();
        FDDepart.QuerySumByDepClient myService = new FDDepart.QuerySumByDepClient("BasicHttpEndpointQuerySumByDep");

        PacientRequest.MessageHeader = new FDDepart.MessageHeader();
        PacientRequest.MessageHeader.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageHeader.RequestDatetime = DateTime.Now;
        PacientRequest.MessageHeader.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageHeader.ServingApplication = 202;
        PacientRequest.MessageHeader.RequestingSite = 71;
        PacientRequest.MessageHeader.ServingSite = HospDemogCode;


        PacientRequest.Parameters = new FDDepart.Parameters();
        //PacientRequest.Parameters.Hospital = int.Parse(HospDemogCode.ToString().Substring(1));
        PacientRequest.Parameters.Hospital = int.Parse(HospDemogCode.ToString());


        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(FDDepart.ServiceRequest));
        // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\SumHospitalizedDepartments" + DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);



        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "SumHospitalizedDepartmentsWSError";
        loggerMessage.ServiceUrl = myService.Endpoint.Address.ToString();
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = 0;  // yochevedst check it 
        loggerMessage.MosadCode = 0;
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
            myResponse = myService.GetSumHospitalizedInByDepartments(PacientRequest);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "SumHospitalizedDepartmentsWSError");
            // for error purpose with params 
            Log4.ErrorFormat("FDClaimPatient/GetDepartsListByHosp  general error on call to WS SumHospitalizedDepartments/QuerySumByDep.svc HospBLCode:{0},User:{1}", HospDemogCode, FullUserName);
            return null;
        }

        if (myResponse.Results != null)
        {
            if (myResponse.Results.InternalStatus == 0) // success
            {
                if (myResponse.Results.UnitsDS != null)
                    ds1 = myResponse.Results.UnitsDS;
                //var response = LoggerHelper.ToJson(myResponse);
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

            }
        }
        else
        {
            // for error purpose with params 
            Log4.ErrorFormat("FDClaimPatient/GetDepartsListByHosp  general error on call to WS SumHospitalizedDepartments/QuerySumByDep.svc HospBLCode:{0},User:{1}", HospDemogCode, FullUserName);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

        }


        return ds1;
    }



    
    public DataSet GetPatientsByDepart(int DepartCode, long TZnoCheckDigit, int HospDemogCode, out string ErrorMessage, string FullUserName)
    {
        DataSet ds1 = new DataSet();

        ErrorMessage = "";

        // for debuging purpose with params 
        Log4.DebugFormat("FDClaimPatient/GetPatientsByDepart calls to WS HospitalizedDemogAndDiagnosis/HospitalizedDiagnosisQuery.svc  HospBLCode:{0},DepartCode:{1},TzNoCheckDigit:{2},User:{3}", HospDemogCode, DepartCode, TZnoCheckDigit, FullUserName);


        FDPatients.ServiceResponse myResponse = new FDPatients.ServiceResponse();

        FDPatients.ServiceRequest PacientRequest = new FDPatients.ServiceRequest();
        FDPatients.HospitalizedDiagnosisQueryClient myService = new FDPatients.HospitalizedDiagnosisQueryClient("BasicHttpEndpointHospitalizedDiagnosisQuery");

        PacientRequest.MessageHeader = new FDPatients.MessageHeader();
        PacientRequest.MessageHeader.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageHeader.RequestDatetime = DateTime.Now;
        PacientRequest.MessageHeader.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageHeader.ServingApplication = 202;
        PacientRequest.MessageHeader.RequestingSite = 71;
        PacientRequest.MessageHeader.ServingSite = HospDemogCode;


        PacientRequest.Parameters = new FDPatients.Parameters();
        if (HospDemogCode.ToString().Length > 1)
        {
            PacientRequest.Parameters.Hospital = int.Parse(HospDemogCode.ToString().Substring(1));
        }
        else
        {
            PacientRequest.Parameters.Hospital = int.Parse(HospDemogCode.ToString());
        }
        if (TZnoCheckDigit > 0) //if search by TZ of particular patient
            PacientRequest.Parameters.Id_Num = TZnoCheckDigit;
        else   //if search by Deparetment 
            PacientRequest.Parameters.Unit = DepartCode;


        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(FDPatients.ServiceRequest));
        //  xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\HospitalizedDemogAndDiagnosis" + DateTime.Now.ToString("ddmmyyyy_HHmmss") + ".xml", FileMode.CreateNew), PacientRequest);


        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "HospitalizedDemogAndDiagnosisWSError";
        loggerMessage.ServiceUrl = myService.Endpoint.Address.ToString();
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = 0;// yochevedst check it 
        loggerMessage.MosadCode = 0;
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
            myResponse = myService.GetHospitalizedDetails(PacientRequest);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "HospitalizedDemogAndDiagnosisWSError");
            // for error purpose with params 
            Log4.ErrorFormat("FDClaimPatient/GetPatientsByDepart  general error on call to WS HospitalizedDemogAndDiagnosis/HospitalizedDiagnosisQuery.svc  HospBLCode:{0},DepartCode:{1},TzNoCheckDigit:{2},User:{3}", HospDemogCode, DepartCode, TZnoCheckDigit, FullUserName);
            return null;
        }

        if (myResponse.Results != null)
        {
            if (myResponse.Results.InternalStatus == 0) // success
            {
                ds1 = myResponse.Results.PatientsDS;
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));



            }
        }
        else
        {
            // for error purpose with params 
            Log4.ErrorFormat("FDClaimPatient/GetPatientsByDepart  general error on call to WS HospitalizedDemogAndDiagnosis/HospitalizedDiagnosisQuery.svc  HospBLCode:{0},DepartCode:{1},TzNoCheckDigit:{2},User:{3}", HospDemogCode, DepartCode, TZnoCheckDigit, FullUserName);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage  = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

        }


        return ds1;
    }


    #region Not In use after new WS 
    //public DataSet getPatientByUnitName(string sUnit, string HospBLCode)
    //{
    //    WSForFdInTahar ws = new WSForFdInTahar();
    //    DataSet ds1 = new DataSet();
    //    //table1 = ws.GetPatientInUnit(int.Parse(HospBLCode), int.Parse(sUnit));
    //    ds1 = ws.FDGetPatientsInUnit(int.Parse(HospBLCode), int.Parse(sUnit));
    //    return ds1;
    //}

    //public DataTable getUnitsList( string HospBLCode)
    //{
    //    WSForFdInTahar ws = new WSForFdInTahar();
    //    DataTable table1 = new DataTable();
    //    //table1 = ws.GetUnitSForHosp(int.Parse(HospBLCode));
    //    table1 = ws.FDGetUnitsForHosp(int.Parse(HospBLCode));

    //    return table1;
    //}

    //public DataSet getPatientInHospByIDCard(string sTZ, string HospBLCode)
    //{
    //    WSForFdInTahar ws = new WSForFdInTahar();
    //    DataSet ds1;// = new DataTable();
    //    //table1 = ws.getPatientByIDCard(int.Parse(HospBLCode), sTZ);
    //    ds1 = ws.FDGetPatientByIDCard(int.Parse(HospBLCode), long.Parse(sTZ));
    //    return ds1;
    //}

    //public DataTable GetPatientsInUnit(string sUnit, string HospBLCode)
    //{
    //    WSForFdInTahar ws = new WSForFdInTahar();
    //    DataSet ds = new DataSet();
    //    DataTable tPatients = new DataTable(), tDiags = new DataTable();
    //    ds = ws.FDGetPatientsInUnit(int.Parse(HospBLCode), int.Parse(sUnit));

    //    if(ds.Tables.Count==2)
    //    {
    //        tPatients = ds.Tables[0].Clone();
    //        tDiags = ds.Tables[1].Clone();
    //        HttpContext.Current.Session["PatientsDiagsInUnit"] = tDiags;





    //        var Tresults = from R1 in tPatients.AsEnumerable()
    //                       join R2 in tDiags.AsEnumerable() on R1["Patient"]  equals R2["Patient"] into rn2
    //                       from subR2 in rn2.DefaultIfEmpty()
    //                       select R1.ItemArray.Concat((subR2 == null) ? (tDiags.NewRow().ItemArray) : subR2.ItemArray).ToList();



    //    }
    //    return tPatients;
    //}

    #endregion
}
