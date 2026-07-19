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
using DemographyService;
using Accidents;
using BLLibrary;
using System.Net;
//using HospPatientVisitService;260
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using HospitalsDiagnosesAndSheetStatusService;
using System.Threading.Tasks;
using System.Collections.Generic;
using HospPatientVisitsRouting;
using log4net;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;
using System.Web;


/// <summary>
/// Summary description for HospitalVisits
/// </summary>
public class HospitalVisits : System.Web.UI.Page
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;
    public HospitalVisits(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    public DataTable GetPatientHospitalVisitsMoreData(long TZNumber, int MosadCode, DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsDataTable tblUnits,
                                                                                      DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits, int UnitCode)
    {
        DALLibrary.DataSets.dsHospitalVisits HospitalVisitsDS = new DALLibrary.DataSets.dsHospitalVisits();

        DiagnosesAndSheetStatusResponse myResponse = new DiagnosesAndSheetStatusResponse();
        DiagnosesAndSheetStatusRequest PacientRequest = new DiagnosesAndSheetStatusRequest();


        DiagnosesAndSheetStatusService myService = new DiagnosesAndSheetStatusService();

        if (HttpContext.Current.Cache["wsurls"] == null)
            objCache.GetWSUrls();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='hospitaldiagstatus' and MosadDemogCode=" + MosadCode);
        if (URLRow.Length > 0)
            myService.Url = URLRow[0]["WSURL"].ToString();

        string Location = "TestAdmissionServer";
        DataRow[] LocationRow = ((DataTable)HttpContext.Current.Cache["mosdot"]).Select("MosadDemogCode=" + MosadCode);
        if (LocationRow.Length > 0)
            Location = LocationRow[0]["WSMosadName"].ToString();

        blSysTablesGeneral objStatusTables = new blSysTablesGeneral();
        DataTable tblStatusGilayon = objStatusTables.GetStatusGilayonTypes().Tables[0];
        tblStatusGilayon.PrimaryKey = new DataColumn[] { tblStatusGilayon.Columns["StatusGilaion"] };
        DataTable tblStatusHavhanot = objStatusTables.GetStatusHavhanotTypes().Tables[0];
        tblStatusHavhanot.PrimaryKey = new DataColumn[] { tblStatusHavhanot.Columns["StatusHavhanot"] };
        DataView vPlacement = new DataView(objStatusTables.GetLogicalPlacement(MosadCode).Tables[0]);

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
        { myService.UseDefaultCredentials = true; }

        Parallel.For(0, tblVisits.Rows.Count, i =>
        {

            if (bool.Parse(tblVisits.Rows[i]["isMoreData"].ToString()))
            {
                DiagnosesAndSheetStatusRequest LPacientRequest = new DiagnosesAndSheetStatusRequest();
                LPacientRequest.MessageInfo = new DiagnosesAndSheetStatusMessageInfo();
                LPacientRequest.MessageInfo.RequestDatetime = DateTime.Now;
                LPacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
                LPacientRequest.MessageInfo.RequestingApplication = 424;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //
                LPacientRequest.MessageInfo.ServingApplication = 24; //358;//89
                LPacientRequest.MessageInfo.RequestingSite = MosadCode;// 71; // MosadCode;
                LPacientRequest.MessageInfo.ServingSite = MosadCode;// 71; // MosadCode;
                LPacientRequest.MessageInfo.UnitCode = UnitCode;
                LPacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
                LPacientRequest.Parameters = new DiagnosesAndSheetStatusParameters();
                LPacientRequest.Parameters.PatientID = TZNumber;
                LPacientRequest.Parameters.Location = Location; // "KaplanHospital";// "KaplanHospital";// "TestAdmissionServer";
                LPacientRequest.Parameters.RequiredTransferNoSpecified = false;
                LPacientRequest.Parameters.EncounterNo = long.Parse(tblVisits.Rows[i]["VisitNumber"].ToString());
                LPacientRequest.Parameters.EncounterCategoryCode = 23;

                StackTrace stackTrace = new StackTrace();
                LoggerMessage loggerMessage = new LoggerMessage();
                loggerMessage.ServiceCode = "DiagnosesAndSheetWSError";
                loggerMessage.ServiceUrl = myService.Url;
                loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                loggerMessage.TZNumber = TZNumber;
                loggerMessage.MosadCode = 0;
                int mosadRequest = 0;
                Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
                loggerMessage.MosadCode = mosadRequest;
                loggerMessage.Request = LoggerHelper.ToJson(LPacientRequest);
                loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
                loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
                int logId = new LogUtilityClass().InsertLog(loggerMessage);

                try
                {


                    myResponse = myService.DiagnosesAndSheetStatusQuery(LPacientRequest);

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
                    string ErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);


                }
                //yochevedst להכניס כאן תיעוד של הבקשה לתוך הDB או המייל 
                if (myResponse.Results != null)
                {
                    if (myResponse.Results.Transfers != null)
                    {
                        new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                        DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsRow[] Result = (DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsRow[])tblUnits.Select("VisitNumber='" + tblVisits.Rows[i]["VisitNumber"].ToString() + "'");

                        for (int y = 0; y < Result.Length; y++)
                        {

                            foreach (DiagnosesAndSheetStatusTransfer item in myResponse.Results.Transfers)
                            {
                                if (item.TransferNo == int.Parse(Result[y]["TransferNo"].ToString()))
                                {
                                    Result[y]["StateDate"] = item.SheetStatusDate.Value.ToString("dd/MM/yyyy");
                                    DataRow rowResult = tblStatusGilayon.Rows.Find(item.SheetStatus.Code);
                                    Result[y]["StateStatusCode"] = item.SheetStatus.Code;
                                    if (rowResult != null)
                                        Result[y]["StateStatusName"] = rowResult["StatusGilaionDesc"].ToString();// item.SheetStatus.Name;
                                    Result[y]["IvhunDate"] = item.DiagnosesStatusDate.Value.ToString("dd/MM/yyyy");
                                    DataRow rowResultHavhanot = tblStatusHavhanot.Rows.Find(item.DiagnosesStatus.Code);
                                    Result[y]["IvhunStatusCode"] = item.DiagnosesStatus.Code;
                                    if (rowResultHavhanot != null)
                                        Result[y]["IvhunStatusname"] = rowResultHavhanot["StatusHavhanotDesc"].ToString();// item.DiagnosesStatus.Name;
                                    vPlacement.RowFilter = "StatusGilaion=" + item.SheetStatus.Code + "   and StatusHavhanot=" + item.DiagnosesStatus.Code;
                                    if (vPlacement.Count > 0)
                                    {

                                        Result[y]["PlacementCode"] = vPlacement[0]["PlacementCode"].ToString();
                                        Result[y]["PlacementName"] = vPlacement[0]["PlacementDesc"].ToString();
                                    }
                                    else
                                    {
                                        Result[y]["PlacementCode"] = "2";
                                        Result[y]["PlacementName"] = "רשומות";
                                    }
                                    break;
                                }
                            }



                        }
                    }
                    else
                    {
                        ErrorsMessage exMessage = new ErrorsMessage();
                        exMessage.Message = "No Exeption";
                        exMessage.LogId = logId;
                        exMessage.TechnicalMessage = "Error No records on call to WS";
                        exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                        string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);


                    }

                }
                else
                {
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error No records on call to WS";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                    string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }
            }
        });

        return tblUnits;
    }


    public DataTable GetPatientHospitalVisits(long TZNumber, DateTime FromDate, DateTime ToDate, int MosadCode, int UnitCode, out string ErrorMessage)
    {
        ErrorMessage = "";


        //string sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;

        // for debuging purpose with params 
        Log4.DebugFormat("HospitalVisits/GetPatientHospitalVisits calls to WS HospPatientVisitsRoutingService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},UnitCode:{4},User:{5}", TZNumber, FromDate, ToDate, MosadCode, UnitCode, _DemoUserName + "/" + _UserDomain);
        //   write exception with trace 
        // Log4.InfoFormat()

        // abstract log 
        //Log4.Log (LoggerLevel.Debug)

        DALLibrary.DataSets.dsHospitalVisits HospitalVisitsDS = new DALLibrary.DataSets.dsHospitalVisits();

        HospPatientVisitsResponse myResponse = new HospPatientVisitsResponse();
        HospPatientVisitsRequest PacientRequest = new HospPatientVisitsRequest();
        HospPatientVisitsRoutingService myService = new HospPatientVisitsRoutingService();
        // HospPatientVisitsService myService = new HospPatientVisitsService();  
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;


        PacientRequest.MessageInfo = new HospPatientVisitsMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 71;// 358;
        PacientRequest.MessageInfo.RequestingSite = MosadCode;
        PacientRequest.MessageInfo.ServingSite = MosadCode;
        PacientRequest.Parameters = new HospPatientVisitsParameters();
        PacientRequest.Parameters.PatientId = TZNumber;
        PacientRequest.Parameters.PatientIdSpecified = true;
        // PacientRequest.Parameters.EncounterCategoryCode = 21;
        PacientRequest.Parameters.FromDate = FromDate;
        PacientRequest.Parameters.FromDateSpecified = true;
        PacientRequest.Parameters.ToDate = ToDate;
        PacientRequest.Parameters.ToDateSpecified = true;
        //PacientRequest.Parameters.UnitID = 0;
        //PacientRequest.Parameters.UnitIDSpecified = false;
        PacientRequest.Parameters.InstituteID = MosadCode;
        PacientRequest.Parameters.InstituteIDSpecified = true;
        //PacientRequest.Parameters.DiaryCodeSpecified = false;

        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(HospPatientVisitsRequest));
        //xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\HospPatientVisits"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);
        // xmlSerializer.Serialize(new FileStream(@"C:\inetpub\wwwroot\TaharwebDev\RequestsAttachments\HospPatientVisits290616.xml", FileMode.CreateNew), PacientRequest);


        //loggerMessage.ServiceUrlNew = "http://hospitalonline.clalit.org.il:8337/Clalit.HospPatientVisits/HospPatientVisitsRoutingService.asmx";
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "HospitalVisitsWSError";
        loggerMessage.ServiceUrl = myService.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0; ;//MosadCode;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(PacientRequest);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);

        // run WS  and send error message if service was crashed 
        try
        {
            //int logId1 = new LogUtilityClass().InsertLog(loggerMessage);

            myResponse = myService.HospPatientVisitsRoutingQuery(PacientRequest);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "HospitalVisitsWSError");
        }
        // if( File.Exists(@"C:\inetpub\wwwroot\TaharwebDev\RequestsAttachments\Error.txt"))
        //   File.Delete(@"C:\inetpub\wwwroot\TaharwebDev\RequestsAttachments\Error.txt");
        // File.WriteAllText(@"C:\inetpub\wwwroot\TaharwebDev\RequestsAttachments\Error.txt", myResponse.StatusDescription);

        if (myResponse.Results != null)
        {
            if (myResponse.Results.Visits != null)
            {
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                if (HttpContext.Current.Cache["units"] == null)
                {
                    CacheManage objcache = new CacheManage();
                    objcache.UpdateUnits();
                }

                DataView vUnits = new DataView((DataTable)HttpContext.Current.Cache["units"]);





                HospPatientVisitsVisit[] AllVisits = myResponse.Results.Visits.Visit;
                for (int i = 0; i < AllVisits.Length; i++)
                {
                    string SystemDesc = "";
                    int SystemTaharCode = 0;
                    switch (AllVisits[i].SystemCode)
                    {
                        case 21:
                            SystemDesc = "מיון"; SystemTaharCode = 2;
                            break;
                        case 23:
                            SystemDesc = "אשפוז"; SystemTaharCode = 1;
                            break;
                        case 27:
                            SystemDesc = "מרפאות חוץ"; SystemTaharCode = 3;
                            break;
                        default: break;
                    }
                    //HospitalVisitsDS.HospitalVisits.AddHospitalVisitsRow(AllVisits[i].EncounterNo, AllVisits[i].EncounterDate, AllVisits[i].DischargeDate, 
                    //                            SystemTaharCode, SystemDesc, false, true,0,"",DateTime.MinValue,DateTime.MinValue,0,""
                    //                            ,"",0,"","",0,"",0,0);
                    for (int y = 0; y < AllVisits[i].Units.Length; y++)
                    {
                        DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow = HospitalVisitsDS.HospitalVisits.NewHospitalVisitsRow();
                        myRow.EntranceDate = AllVisits[i].EncounterDate == DateTime.MinValue ? DateTime.Parse("01/01/1900") : AllVisits[i].EncounterDate;
                        myRow.ExitDate = AllVisits[i].DischargeDate == DateTime.MinValue ? DateTime.Parse("01/01/1900") : AllVisits[i].DischargeDate;
                        myRow.SystemCode = SystemTaharCode;
                        myRow.SystemCodeDesc = SystemDesc;
                        myRow.isChoosen = false;
                        myRow.isMoreData = SystemTaharCode == 1;
                        myRow.VisitNumber = AllVisits[i].EncounterNo;
                        myRow.UnitCode = AllVisits[i].Units[y].UnitCode;
                        myRow.UnitDesc = AllVisits[i].Units[y].UnitName;
                        myRow.EntranceDateUnit = AllVisits[i].Units[y].ReceiveDate == DateTime.MinValue ? DateTime.Parse("01/01/1900") : AllVisits[i].Units[y].ReceiveDate;
                        myRow.ExitDateUnit = AllVisits[i].Units[y].UnitDischargeDate == DateTime.MinValue ? DateTime.Parse("01/01/1900") : AllVisits[i].Units[y].UnitDischargeDate;
                        myRow.OldSimul = AllVisits[i].Units[y].UnitID.ToString();
                        myRow.TransferNo = AllVisits[i].Units[y].TransferNo;
                        myRow.DischargeStateCode = AllVisits[i].DischargeStateCode;
                        myRow.DischargeStateDesc = AllVisits[i].DischargeStateDesc;
                        myRow.ConfidentialVisit = AllVisits[i].ConfidentialVisit;
                        myRow.isAppeared = SystemTaharCode == 3 ? AllVisits[i].IsAppeared : 1;

                        vUnits.RowFilter = "UnitCode=" + AllVisits[i].Units[y].UnitCode;
                        myRow.UnitNotExists = vUnits.Count == 0;

                        HospitalVisitsDS.HospitalVisits.AddHospitalVisitsRow(myRow);


                    }
                }
            }
            else
            {
                //ErrorMessage = new LogUtilityClass().InsertErrorLog(ex, logId, "HospitalVisitsWSError");
                Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisits no records on call to WS HospPatientVisitsRoutingService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},UnitCode:{4},User:{5}", TZNumber, FromDate, ToDate, MosadCode, UnitCode, _DemoUserName + "/" + _UserDomain);

                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "No Exeption";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "No records on call to WS";
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                //exMessage.TargetSite = string.Empty;
                //exMessage.StackTrace = string.Empty;
                string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
            }
            // for error purpose with params 

        }
        else
        {
            Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisits error on call to WS HospPatientVisitsRoutingService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},UnitCode:{4},User:{5}", TZNumber, FromDate, ToDate, MosadCode, UnitCode, _DemoUserName + "/" + _UserDomain);
            //ErrorMessage = new LogUtilityClass().InsertErrorLog(ex, logId, "HospitalVisitsWSError");
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS HospPatientVisitsRoutingService.asmx";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage  = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
        }
        // for error purpose with params 




        return ErrorMessage.Length > 0 ? null : GetPatientHospitalVisitsMoreDataOneTable(TZNumber, MosadCode, HospitalVisitsDS.HospitalVisits, UnitCode, out ErrorMessage);
    }



    public DataTable GetPatientHospitalVisitsMoreDataOneTableOld(long TZNumber, int MosadCode, DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits, int UnitCode)
    {
        DALLibrary.DataSets.dsHospitalVisits HospitalVisitsDS = new DALLibrary.DataSets.dsHospitalVisits();

        DiagnosesAndSheetStatusResponse myResponse = new DiagnosesAndSheetStatusResponse();
        DiagnosesAndSheetStatusRequest PacientRequest = new DiagnosesAndSheetStatusRequest();


        DiagnosesAndSheetStatusService myService = new DiagnosesAndSheetStatusService();




        if (HttpContext.Current.Cache["wsurls"] == null)
            objCache.GetWSUrls();

        DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='hospitaldiagstatus' and MosadDemogCode=" + MosadCode);
        if (URLRow.Length > 0)
            myService.Url = URLRow[0]["WSURL"].ToString();

        string Location = "TestAdmissionServer";

        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataRow[] LocationRow = ((DataTable)HttpContext.Current.Cache["mosdot"]).Select("MosadDemogCode=" + MosadCode);
        if (LocationRow.Length > 0)
            Location = LocationRow[0]["WSMosadName"].ToString();

        blSysTablesGeneral objStatusTables = new blSysTablesGeneral();
        DataTable tblStatusGilayon = objStatusTables.GetStatusGilayonTypes().Tables[0];
        tblStatusGilayon.PrimaryKey = new DataColumn[] { tblStatusGilayon.Columns["StatusGilaion"] };
        DataTable tblStatusHavhanot = objStatusTables.GetStatusHavhanotTypes().Tables[0];
        tblStatusHavhanot.PrimaryKey = new DataColumn[] { tblStatusHavhanot.Columns["StatusHavhanot"] };
        DataView vPlacement = new DataView(objStatusTables.GetLogicalPlacement(MosadCode).Tables[0]);

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
        { myService.UseDefaultCredentials = true; }

        foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow MyRow in tblVisits.Rows)
        {
            if (MyRow.isMoreData)
            {
                DiagnosesAndSheetStatusRequest LPacientRequest = new DiagnosesAndSheetStatusRequest();
                LPacientRequest.MessageInfo = new DiagnosesAndSheetStatusMessageInfo();
                LPacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
                LPacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
                LPacientRequest.MessageInfo.RequestingApplication = 424;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //
                LPacientRequest.MessageInfo.ServingApplication = 24; //358;//89
                LPacientRequest.MessageInfo.RequestingSite = MosadCode;// 71; // MosadCode;
                LPacientRequest.MessageInfo.ServingSite = MosadCode;// 71; // MosadCode;
                LPacientRequest.MessageInfo.UnitCode = UnitCode;
                LPacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
                LPacientRequest.Parameters = new DiagnosesAndSheetStatusParameters();
                LPacientRequest.Parameters.PatientID = TZNumber;
                LPacientRequest.Parameters.Location = Location; // "KaplanHospital";// "KaplanHospital";// "TestAdmissionServer";
                LPacientRequest.Parameters.RequiredTransferNoSpecified = false;
                LPacientRequest.Parameters.EncounterNo = long.Parse(MyRow.VisitNumber);
                LPacientRequest.Parameters.EncounterCategoryCode = 23;




                StackTrace stackTrace = new StackTrace();
                LoggerMessage loggerMessage = new LoggerMessage();
                loggerMessage.ServiceCode = "DiagnosesAndSheetWSError";
                loggerMessage.ServiceUrl = myService.Url;
                loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                loggerMessage.TZNumber = TZNumber;
                int mosadRequest = 0;
                Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
                loggerMessage.MosadCode = mosadRequest;
                loggerMessage.Request = LoggerHelper.ToJson(LPacientRequest);
                loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;//"";//Session["currentUser"].ToString();
                loggerMessage.IP = Session["ClientIP"].ToString();//Request.UserHostAddress;
                int logId = new LogUtilityClass().InsertLog(loggerMessage);

                try
                {
                    myResponse = myService.DiagnosesAndSheetStatusQuery(LPacientRequest);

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

                    string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
                }
                if (myResponse.Results != null)
                {
                    if (myResponse.Results.Transfers != null)
                    {
                        new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                        foreach (DiagnosesAndSheetStatusTransfer item in myResponse.Results.Transfers)
                        {
                            if (item.TransferNo == int.Parse(MyRow.TransferNo.ToString()) && item.UnitCode.ToString().Trim().Equals(MyRow.OldSimul.Trim()))
                            {

                                MyRow.StateDate = item.SheetStatusDate != null ? item.SheetStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
                                DataRow rowResult = tblStatusGilayon.Rows.Find(item.SheetStatus.Code);
                                short tmpStateStatusCode = 0;
                                short.TryParse(item.SheetStatus.Code, out tmpStateStatusCode);
                                MyRow.StateStatusCode = tmpStateStatusCode;
                                if (rowResult != null)
                                    MyRow.StateStatusName = rowResult["StatusGilaionDesc"].ToString();// item.SheetStatus.Name;
                                MyRow.IvhunDate = item.DiagnosesStatusDate != null ? item.DiagnosesStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
                                DataRow rowResultHavhanot = tblStatusHavhanot.Rows.Find(item.DiagnosesStatus.Code);

                                short tmpDiagnosesStatus = 0;
                                short.TryParse(item.DiagnosesStatus.Code, out tmpDiagnosesStatus);
                                MyRow.IvhunStatusCode = tmpDiagnosesStatus;
                                if (rowResultHavhanot != null)
                                    MyRow.IvhunStatusname = rowResultHavhanot["StatusHavhanotDesc"].ToString();// item.DiagnosesStatus.Name;
                                vPlacement.RowFilter = "StatusGilaion=" + item.SheetStatus.Code + "   and StatusHavhanot=" + item.DiagnosesStatus.Code;
                                if (vPlacement.Count > 0)
                                {
                                    short tmpPlacementCode = 0;
                                    short.TryParse(vPlacement[0]["PlacementCode"].ToString(), out tmpPlacementCode);
                                    MyRow.PlacementCode = tmpPlacementCode;
                                    MyRow.PlacementName = vPlacement[0]["PlacementDesc"].ToString();
                                }
                                else
                                {
                                    MyRow.PlacementCode = 2;
                                    MyRow.PlacementName = "רשומות";
                                }
                                break;
                            }
                        }


                    }

                    else
                    {
                        // for error purpose with params 
                        Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable no records on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {3}, User:{4}", TZNumber, MosadCode, UnitCode, MyRow.VisitNumber, _DemoUserName + "/" + _UserDomain);
                        ErrorsMessage exMessage = new ErrorsMessage();
                        exMessage.Message = "No Exeption";
                        exMessage.LogId = logId;
                        exMessage.TechnicalMessage = "Error no records on call to WS DiagnosesAndSheetStatusService.asmx";
                        exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                        string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                    }

                }
                else
                {
                    // for error purpose with params 
                    Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable error on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {4}, User:{4}", TZNumber, MosadCode, UnitCode, MyRow.VisitNumber, _DemoUserName + "/" + _UserDomain);
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error on call to WS DiagnosesAndSheetStatusService.asmx";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                    string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }


            }
        }

        //Parallel.For(0, tblVisits.Rows.Count, i =>
        //{

        //    if (bool.Parse(tblVisits.Rows[i]["isMoreData"].ToString()))
        //    {
        //        DiagnosesAndSheetStatusRequest LPacientRequest = new DiagnosesAndSheetStatusRequest();
        //        LPacientRequest.MessageInfo = new DiagnosesAndSheetStatusMessageInfo();
        //        LPacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        //        LPacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        //        LPacientRequest.MessageInfo.RequestingApplication = 424;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //
        //        LPacientRequest.MessageInfo.ServingApplication = 24; //358;//89
        //        LPacientRequest.MessageInfo.RequestingSite = MosadCode;// 71; // MosadCode;
        //        LPacientRequest.MessageInfo.ServingSite = MosadCode;// 71; // MosadCode;
        //        LPacientRequest.MessageInfo.UnitCode = UnitCode;
        //        LPacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
        //        LPacientRequest.Parameters = new DiagnosesAndSheetStatusParameters();
        //        LPacientRequest.Parameters.PatientID = TZNumber;
        //        LPacientRequest.Parameters.Location = Location; // "KaplanHospital";// "KaplanHospital";// "TestAdmissionServer";
        //        LPacientRequest.Parameters.RequiredTransferNoSpecified = false;
        //        LPacientRequest.Parameters.EncounterNo = long.Parse(tblVisits.Rows[i]["VisitNumber"].ToString());
        //        LPacientRequest.Parameters.EncounterCategoryCode = 23;

        //        myResponse = myService.DiagnosesAndSheetStatusQuery(LPacientRequest);
        //        if (myResponse.Results != null)
        //        {
        //            if (myResponse.Results.Transfers != null)
        //            {

        //                foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow MyRow in tblVisits.Rows )
        //                {

        //                    foreach (DiagnosesAndSheetStatusTransfer item in myResponse.Results.Transfers)
        //                    {
        //                        if (item.TransferNo == int.Parse(MyRow.TransferNo.ToString()))
        //                        {
        //                            MyRow.StateDate = item.SheetStatusDate.Value.ToString("dd/MM/yyyy");
        //                            DataRow rowResult = tblStatusGilayon.Rows.Find(item.SheetStatus.Code);
        //                            short tmpStateStatusCode = 0;
        //                            short.TryParse(item.SheetStatus.Code,out tmpStateStatusCode);
        //                            MyRow.StateStatusCode = tmpStateStatusCode;
        //                            if (rowResult != null)
        //                                MyRow.StateStatusName = rowResult["StatusGilaionDesc"].ToString();// item.SheetStatus.Name;
        //                            MyRow.IvhunDate = item.DiagnosesStatusDate.Value.ToString("dd/MM/yyyy");
        //                            DataRow rowResultHavhanot = tblStatusHavhanot.Rows.Find(item.DiagnosesStatus.Code);

        //                            short tmpDiagnosesStatus = 0;
        //                            short.TryParse(item.SheetStatus.Code, out tmpDiagnosesStatus);
        //                            MyRow.IvhunStatusCode = tmpDiagnosesStatus;
        //                            if (rowResultHavhanot != null)
        //                                MyRow.IvhunStatusname = rowResultHavhanot["StatusHavhanotDesc"].ToString();// item.DiagnosesStatus.Name;
        //                            vPlacement.RowFilter = "StatusGilaion=" + item.SheetStatus.Code + "   and StatusHavhanot=" + item.DiagnosesStatus.Code;
        //                            if (vPlacement.Count > 0)
        //                            {
        //                                short tmpPlacementCode = 0;
        //                                short.TryParse(vPlacement[0]["PlacementCode"].ToString(),out tmpPlacementCode);
        //                                MyRow.PlacementCode = tmpPlacementCode;
        //                                MyRow.PlacementName = vPlacement[0]["PlacementDesc"].ToString();
        //                            }
        //                            else
        //                            {
        //                                MyRow.PlacementCode = 2;
        //                                MyRow.PlacementName = "רשומות";
        //                            }
        //                            break;
        //                        }
        //                    }



        //                }
        //            }

        //        }
        //    }
        //});

        return tblVisits;
    }

    public DataTable GetPatientHospitalVisitsMoreDataOneTable(long TZNumber, int MosadCode, DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits, int UnitCode, out string ErrorMessage)
    {
        ErrorMessage = "";
        DALLibrary.DataSets.dsHospitalVisits HospitalVisitsDS = new DALLibrary.DataSets.dsHospitalVisits();

        DiagnosesAndSheetStatusResponse myResponse = new DiagnosesAndSheetStatusResponse();
        DiagnosesAndSheetStatusRequest PacientRequest = new DiagnosesAndSheetStatusRequest();


        DiagnosesAndSheetStatusService myService = new DiagnosesAndSheetStatusService();




        //if (HttpContext.Current.Cache["wsurls"] == null)
        //    objCache.GetWSUrls();

        //DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='hospitaldiagstatus' and MosadDemogCode=" + MosadCode);
        //if (URLRow.Length > 0)
        //    myService.Url = URLRow[0]["WSURL"].ToString();

        // myService.Url = @"http://mktibt004:42120/Processes/Starters/ISHDiagnosesAndSheetStatusHttp" ; 
        // @"http://mktibt004:42121/Processes/Starters/ISHDiagnosesAndSheetStatusHttpIdentity";// @"https://mktibt004:42123/Processes/Starters/ISHDiagnosesAndSheetStatusHttpsIdentity";// // 
        string Location = "TestAdmissionServer";

        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataRow[] LocationRow = ((DataTable)HttpContext.Current.Cache["mosdot"]).Select("MosadDemogCode=" + MosadCode);
        if (LocationRow.Length > 0)
            Location = LocationRow[0]["WSMosadName"].ToString();

        string url = myService.Url;
        //string userName = ConfigurationManager.AppSettings["TibcoUserName"];
        //string password = ConfigurationManager.AppSettings["TibcoUserPwd"];
        //string domain = ConfigurationManager.AppSettings["TibcoUserDomain"];
        //// string value = _DemoUserName;

        //CredentialCache credentialCache = new CredentialCache();
        //NetworkCredential Credentials = new NetworkCredential(userName, password, domain);
        //credentialCache.Add(new Uri(url), "Basic", Credentials);

        //myService.Credentials = Credentials;

        blSysTablesGeneral objStatusTables = new blSysTablesGeneral();
        DataTable tblStatusGilayon = objStatusTables.GetStatusGilayonTypes().Tables[0];
        tblStatusGilayon.PrimaryKey = new DataColumn[] { tblStatusGilayon.Columns["StatusGilaion"] };
        DataTable tblStatusHavhanot = objStatusTables.GetStatusHavhanotTypes().Tables[0];
        tblStatusHavhanot.PrimaryKey = new DataColumn[] { tblStatusHavhanot.Columns["StatusHavhanot"] };
        DataView vPlacement = new DataView(objStatusTables.GetLogicalPlacement(MosadCode).Tables[0]);



        DataView vVisits = new DataView(tblVisits);
        DataTable tbldistinctVisits = new DataTable();
        tbldistinctVisits = vVisits.ToTable(true, "VisitNumber", "isMoreData");
        foreach (DataRow VisitRow in tbldistinctVisits.Rows)
        {
            if ((bool)VisitRow["isMoreData"])
            {
                long CurrentVisitNumber = 0;
                long.TryParse(VisitRow["VisitNumber"].ToString(), out CurrentVisitNumber);

                DiagnosesAndSheetStatusRequest LPacientRequest = new DiagnosesAndSheetStatusRequest();
                LPacientRequest.MessageInfo = new DiagnosesAndSheetStatusMessageInfo();
                LPacientRequest.MessageInfo.RequestDatetime = DateTimeOffset.Parse(DateTime.Now.ToString(), null).DateTime;
                LPacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
                LPacientRequest.MessageInfo.RequestingApplication = 424;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //700;// 424;// //
                LPacientRequest.MessageInfo.ServingApplication = 24; //654;//24; //358;//89
                LPacientRequest.MessageInfo.RequestingSite = MosadCode; // 14;//// 71; // MosadCode;
                LPacientRequest.MessageInfo.ServingSite = MosadCode;// 71; // MosadCode;
                LPacientRequest.MessageInfo.UnitCode = UnitCode;
                LPacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
                LPacientRequest.Parameters = new DiagnosesAndSheetStatusParameters();
                LPacientRequest.Parameters.PatientID = TZNumber; //5000002192;// TZNumber;
                LPacientRequest.Parameters.Location = Location; // "KaplanHospital";// "KaplanHospital";// "TestAdmissionServer";
                LPacientRequest.Parameters.RequiredTransferNoSpecified = false;
                LPacientRequest.Parameters.EncounterNo = CurrentVisitNumber;// long.Parse(MyRow.VisitNumber);//2500002901;// ;
                LPacientRequest.Parameters.EncounterCategoryCode = 23;

                //LPacientRequest.Parameters.CheckDigit = 8;//

                // XmlSerializer xmlSerializer = new XmlSerializer(typeof(DiagnosesAndSheetStatusRequest));
                // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\HospPatientDiagnos" + DateTime.Now.ToString("MMddyyyy_HHmmss_ms") + ".xml", FileMode.CreateNew), LPacientRequest);

                StackTrace stackTrace = new StackTrace();
                LoggerMessage loggerMessage = new LoggerMessage();
                loggerMessage.ServiceCode = "DiagnosesAndSheetWSError";
                loggerMessage.ServiceUrl = myService.Url;
                loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                loggerMessage.TZNumber = TZNumber;
                int mosadRequest = 0;
                Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
                loggerMessage.MosadCode = mosadRequest;
                loggerMessage.Request = LoggerHelper.ToJson(LPacientRequest);
                loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;//"";//Session["currentUser"].ToString();
                loggerMessage.IP = Session["ClientIP"].ToString();//Request.UserHostAddress;
                int logId = new LogUtilityClass().InsertLog(loggerMessage);

                //myService.Url = "s" + myService.Url;/// create bug yochevedst
                // run WS  and send error message if service was crashed 
                try
                {
                    myResponse = myService.DiagnosesAndSheetStatusQuery(LPacientRequest);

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
                    //ErrorMessage = objMail.SendErrorMail(ex, "DiagnosesAndSheetWSError");
                }


                if (myResponse.Results != null)
                {
                    if (myResponse.Results.Transfers != null)
                    {
                        new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                        foreach (DiagnosesAndSheetStatusTransfer item in myResponse.Results.Transfers)
                        {

                            foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow MyRow in tblVisits.Rows)
                            {
                                // same visit
                                if (long.Parse(MyRow.VisitNumber) == CurrentVisitNumber && item.TransferNo == int.Parse(MyRow.TransferNo.ToString()) && item.UnitCode.ToString().Trim().Equals(MyRow.OldSimul.Trim()))
                                {

                                    MyRow.StateDate = item.SheetStatusDate != null ? item.SheetStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
                                    DataRow rowResult = tblStatusGilayon.Rows.Find(item.SheetStatus.Code);
                                    short tmpStateStatusCode = 0;
                                    short.TryParse(item.SheetStatus.Code, out tmpStateStatusCode);
                                    MyRow.StateStatusCode = tmpStateStatusCode;
                                    if (rowResult != null)
                                        MyRow.StateStatusName = rowResult["StatusGilaionDesc"].ToString();// item.SheetStatus.Name;
                                    MyRow.IvhunDate = item.DiagnosesStatusDate != null ? item.DiagnosesStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
                                    DataRow rowResultHavhanot = null;
                                    short tmpDiagnosesStatus = 0;
                                    if (item.DiagnosesStatus != null)
                                    {
                                        rowResultHavhanot = tblStatusHavhanot.Rows.Find(item.DiagnosesStatus.Code);
                                        short.TryParse(item.DiagnosesStatus.Code, out tmpDiagnosesStatus);
                                    }

                                    MyRow.IvhunStatusCode = tmpDiagnosesStatus;
                                    if (rowResultHavhanot != null)
                                        MyRow.IvhunStatusname = rowResultHavhanot["StatusHavhanotDesc"].ToString();// item.DiagnosesStatus.Name;
                                    vPlacement.RowFilter = "StatusGilaion=" + item.SheetStatus.Code + "   and StatusHavhanot=" + tmpDiagnosesStatus;
                                    if (vPlacement.Count > 0)
                                    {
                                        short tmpPlacementCode = 0;
                                        short.TryParse(vPlacement[0]["PlacementCode"].ToString(), out tmpPlacementCode);
                                        MyRow.PlacementCode = tmpPlacementCode;
                                        MyRow.PlacementName = vPlacement[0]["PlacementDesc"].ToString();
                                    }
                                    else
                                    {
                                        MyRow.PlacementCode = 2;
                                        MyRow.PlacementName = "רשומות";
                                    }
                                    break;
                                }
                            }
                        }

                    }

                    else
                    {
                        // for error purpose with params 
                        Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable no records on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {3}, User:{4}", TZNumber, MosadCode, UnitCode, CurrentVisitNumber, _DemoUserName + "/" + _UserDomain);
                        ErrorsMessage exMessage = new ErrorsMessage();
                        exMessage.Message = "No Exeption";
                        exMessage.LogId = logId;
                        exMessage.TechnicalMessage = "Error on call to WS DiagnosesAndSheetStatusService.asmx";
                        exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                        string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                    }

                }
                else
                {
                    // for error purpose with params 
                    Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable error on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {4}, User:{4}", TZNumber, MosadCode, UnitCode, CurrentVisitNumber, _DemoUserName + "/" + _UserDomain);
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error on call to WS DiagnosesAndSheetStatusService.asmx";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                    string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }

            }

        }



        return tblVisits;
    }
}
/// not in use 24.11.20
///  //foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow MyRow in tblVisits.Rows)
//{

//        if (MyRow.isMoreData)
//        {

//            DiagnosesAndSheetStatusRequest LPacientRequest = new DiagnosesAndSheetStatusRequest();
//            LPacientRequest.MessageInfo = new DiagnosesAndSheetStatusMessageInfo();
//            LPacientRequest.MessageInfo.RequestDatetime = DateTimeOffset.Parse(DateTime.Now.ToString(), null).DateTime;
//            LPacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
//            LPacientRequest.MessageInfo.RequestingApplication = 424;//int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]); //700;// 424;// //
//            LPacientRequest.MessageInfo.ServingApplication = 24; //654;//24; //358;//89
//            LPacientRequest.MessageInfo.RequestingSite = MosadCode; // 14;//// 71; // MosadCode;
//            LPacientRequest.MessageInfo.ServingSite = MosadCode;// 71; // MosadCode;
//            LPacientRequest.MessageInfo.UnitCode = UnitCode;
//            LPacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
//            LPacientRequest.Parameters = new DiagnosesAndSheetStatusParameters();
//            LPacientRequest.Parameters.PatientID = TZNumber; //5000002192;// TZNumber;
//            LPacientRequest.Parameters.Location = Location; // "KaplanHospital";// "KaplanHospital";// "TestAdmissionServer";
//            LPacientRequest.Parameters.RequiredTransferNoSpecified = false;
//            LPacientRequest.Parameters.EncounterNo = CurrentVisitNumber;// long.Parse(MyRow.VisitNumber);//2500002901;// ;
//            LPacientRequest.Parameters.EncounterCategoryCode = 23;

//            //LPacientRequest.Parameters.CheckDigit = 8;//

//            //XmlSerializer xmlSerializer = new XmlSerializer(typeof(DiagnosesAndSheetStatusRequest));
//            // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\HospPatientDiagnos" + DateTime.Now.ToString("MMddyyyy_HHmmss_ms") + ".xml", FileMode.CreateNew), LPacientRequest);


//            myResponse = myService.DiagnosesAndSheetStatusQuery(LPacientRequest);

//            if (myResponse.Results != null)
//            {
//                if (myResponse.Results.Transfers != null)
//                {

//                    foreach (DiagnosesAndSheetStatusTransfer item in myResponse.Results.Transfers)
//                    {
//                        if (item.TransferNo == int.Parse(MyRow.TransferNo.ToString()) && item.UnitCode.ToString().Trim().Equals(MyRow.OldSimul.Trim()))
//                        {

//                            MyRow.StateDate = item.SheetStatusDate != null ? item.SheetStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
//                            DataRow rowResult = tblStatusGilayon.Rows.Find(item.SheetStatus.Code);
//                            short tmpStateStatusCode = 0;
//                            short.TryParse(item.SheetStatus.Code, out tmpStateStatusCode);
//                            MyRow.StateStatusCode = tmpStateStatusCode;
//                            if (rowResult != null)
//                                MyRow.StateStatusName = rowResult["StatusGilaionDesc"].ToString();// item.SheetStatus.Name;
//                            MyRow.IvhunDate = item.DiagnosesStatusDate != null ? item.DiagnosesStatusDate.Value.ToString("dd/MM/yyyy") : "01/01/1900";
//                            DataRow rowResultHavhanot = null;
//                            short tmpDiagnosesStatus = 0;
//                            if (item.DiagnosesStatus != null)
//                            {
//                                rowResultHavhanot = tblStatusHavhanot.Rows.Find(item.DiagnosesStatus.Code);
//                                short.TryParse(item.DiagnosesStatus.Code, out tmpDiagnosesStatus);
//                            }

//                            MyRow.IvhunStatusCode = tmpDiagnosesStatus;
//                            if (rowResultHavhanot != null)
//                                MyRow.IvhunStatusname = rowResultHavhanot["StatusHavhanotDesc"].ToString();// item.DiagnosesStatus.Name;
//                            vPlacement.RowFilter = "StatusGilaion=" + item.SheetStatus.Code + "   and StatusHavhanot=" + tmpDiagnosesStatus;
//                            if (vPlacement.Count > 0)
//                            {
//                                short tmpPlacementCode = 0;
//                                short.TryParse(vPlacement[0]["PlacementCode"].ToString(), out tmpPlacementCode);
//                                MyRow.PlacementCode = tmpPlacementCode;
//                                MyRow.PlacementName = vPlacement[0]["PlacementDesc"].ToString();
//                            }
//                            else
//                            {
//                                MyRow.PlacementCode = 2;
//                                MyRow.PlacementName = "רשומות";
//                            }
//                            break;
//                        }
//                    }


//                }

//                else
//                    // for error purpose with params 
//                    Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable no records on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {3}, User:{4}", TZNumber, MosadCode, UnitCode, CurrentVisitNumber, _DemoUserName + "/" + _UserDomain);

//            }
//            else
//                // for error purpose with params 
//                Log4.ErrorFormat("HospitalVisits/GetPatientHospitalVisitsMoreDataOneTable error on call to WS DiagnosesAndSheetStatusService.asmx.asmx TZ:{0},MosadCode:{1},UnitCode:{2},Visit Number: {4}, User:{4}", TZNumber, MosadCode, UnitCode, CurrentVisitNumber, _DemoUserName + "/" + _UserDomain);
//        }

//    }
//}
