using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using PatientCommunityVisits;
using System.Data;
using System.Configuration;
using DALLibrary;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for CommunityVisitsInfo
/// </summary>
public class CommunityVisitsInfo
{
	
    private string _DemoUserName ;
    private string _UserDomain;
    private string _UserPass;

    public CommunityVisitsInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }

    //public void LogPatientCommunityVisitsResponse(PatientCommunityVisitsQueryResult myResponse, string serviceCode, long TZNumber)
    //{
    //    try
    //    {
            

    //        // Convert myResponse to JSON using JavaScriptSerializer with increased maxJsonLength
    //        JavaScriptSerializer serializer = new JavaScriptSerializer
    //        {
    //            MaxJsonLength = int.MaxValue // Set to maximum possible value
    //        };

    //        string jsonResponse = serializer.Serialize(myResponse);



    //        // Create an ErrorsMessage object
    //        ErrorsMessage errorLog = new ErrorsMessage
    //        {
    //            Message = "PatientCommunityVisitsQuery API response",
    //            TechnicalMessage = jsonResponse, // Store JSON in TechnicalMessage field
    //            LogId = Convert.ToInt32(TZNumber)
    //        };

    //        // Call InsertErrorLog to store JSON response in LogError table
    //        try
    //        {
    //            new LogUtilityClass().InsertErrorLog(errorLog, null, serviceCode);
    //        }
    //        catch (Exception ex)
    //        {
    //            ErrorsMessage logError = new ErrorsMessage
    //            {
    //                Message = "Failed to log PatientCommunityVisitsQuery API response",
    //                TechnicalMessage = ex.ToString() + ex.InnerException + ex.Message,
    //                LogId = new Random().Next(1000, 9999)
    //            };
    //            new LogUtilityClass().InsertErrorLog(logError, null, serviceCode);
    //        }

            
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log any failure in logging the response itself
    //        ErrorsMessage logError = new ErrorsMessage
    //        {
    //            Message = "Failed to log PatientCommunityVisitsQuery API response",
    //            TechnicalMessage = ex.ToString(),
    //            LogId = new Random().Next(1000, 9999)
    //        };

    //        new LogUtilityClass().InsertErrorLog(logError, ex, serviceCode);
    //    }
    //}



    public DataSet GetPatientVisits(long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, out string OtherMosdotList, out string OtherUnits, bool isLogical, DataView vMosdotLogic, int GeneralMosad, int ClinicCodeParam, out string ErrorMessage)
    {
        ErrorMessage = "";
        // for debuging purpose with params 
        Log4.DebugFormat("CommunityVisitsInfo/GetPatientVisits calls to WS PatientCommunityVisitsService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},User:{4}", TZNumber, FromDate, ToDate, MosadCode, _DemoUserName + "/" + _UserDomain);


        dsPatientClinicsCommunity PatientClinicsCommunityDS = new dsPatientClinicsCommunity();


        PatientCommunityVisitsQueryResult myResponse = new PatientCommunityVisitsQueryResult();

        PatientCommunityVisitsRequest PacientRequest = new PatientCommunityVisitsRequest();
        PatientCommunityVisitsService myService = new PatientCommunityVisitsService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;

        PacientRequest.MessageInfo = new PatientCommunityVisitsMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 368;// int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.RequestingSite = 71;// (int)MosadCode;
        PacientRequest.MessageInfo.ServingSite = 71;// (int)MosadCode;
        PacientRequest.Parameters = new PatientCommunityVisitsParameters();

        PatientCommunityVisitsPatientInput[] myPatient = new PatientCommunityVisitsPatientInput[1];
        myPatient[0] = new PatientCommunityVisitsPatientInput();
        myPatient[0].PatientID = TZNumber;
        if (FromDate == DateTime.MinValue)
        {
            myPatient[0].FromDateSpecified = false;
        }
        else
        {
            myPatient[0].FromDate = DateTime.Parse(FromDate.ToLongDateString());
            myPatient[0].FromDateSpecified = true;
        }
        myPatient[0].ToDate = DateTime.Parse(ToDate.ToLongDateString());
        myPatient[0].ToDateSpecified = true;
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();
        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
        if (ClinicCodeParam > 0)
        {
            vClinics.RowFilter = "UnitCode=" + ClinicCodeParam;
            if (vClinics.Count > 0 && vClinics[0]["OldSimul"].ToString().Length > 1)  // Utils.isInteger(vClinics[0]["OldSimul"].ToString()
            {
                if (Utils.isInteger(vClinics[0]["OldSimul"].ToString()))
                {
                    myPatient[0].ClinicCode = int.Parse(vClinics[0]["OldSimul"].ToString())
                        ; // int.Parse(vClinics[0]["OldSimul"].ToString());
                    myPatient[0].ClinicCodeSpecified = true;
                }
            }
        }
       
        
        PacientRequest.Parameters.Patients = myPatient;


        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(PatientCommunityVisitsRequest));
        //     xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientFileCommunity"+DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);


        // run WS  and send error message if service was crashed
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "CommunityVisitsWSError";
        loggerMessage.ServiceUrl = myService.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(PacientRequest);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);


        try
        {
            
            myResponse = myService.PatientCommunityVisitsQuery(PacientRequest);
           
            
            //LogPatientCommunityVisitsResponse(myResponse, "PatientCommunityVisitsService", TZNumber);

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
            //ErrorMessage = objMail.SendErrorMail(ex, "CommunityVisitsWSError");
        }



        OtherMosdotList = "";
        OtherUnits = "";
        if (myResponse.Results != null)
        {
            dsPatientClinicsCommunity.PatientClinicsCommunityDataTable tblTemp = new dsPatientClinicsCommunity.PatientClinicsCommunityDataTable();

            PatientCommunityVisitsResults AllVisits = myResponse.Results;
            PatientCommunityVisitsVisit[] PatientVisits = AllVisits.Patients[0].Visits;
            if (PatientVisits != null)             
            {

                
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
                if (HttpContext.Current.Cache["mosdot"] == null)
                    objCasheManage.GetMosdot();
                DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
                blSysTablesGeneral objGeneral = new blSysTablesGeneral();
                DataView vAccidentTypes = new DataView(objGeneral.GetAccidentTypes().Tables[0]);
                int RowID = -1;

                for (int i = 0; i < PatientVisits.Length; i++)
                {
                    int Mosad = (int)PatientVisits[i].DistrictCode;
                    string MosadName = "אין מידע";
                    string UnitName = "יחידה לא ידועה";
                    string DoctorName = "";
                    string DoctorProfessionDesc = "";
                    int DoctorProfessionCode = 0;

                    int ClinicCode = (int)PatientVisits[i].ClinicCode;
                    int DoctorLicense = (int)PatientVisits[i].DoctorLicense;

                    DoctorName = PatientVisits[i].DoctorFullName;
                    // PatientVisits[i].
                    DoctorProfessionDesc = PatientVisits[i].DoctorProfessionDesc;
                    DoctorProfessionCode = (int)PatientVisits[i].DoctorProfessionCode;

                    DataRow[] Result = tblTemp.Select("UnitCode=" + ClinicCode + " and DoctorFullName='" + PatientVisits[i].DoctorFullName.Replace("'", "''") + "'");


                    if (Result.Length == 0)
                    {
                        RowID++;
                        tblTemp.AddPatientClinicsCommunityRow(RowID, ClinicCode, UnitName, Mosad, MosadName, DoctorName, DoctorProfessionDesc, false, DoctorLicense, DoctorProfessionCode, "");

                    }
                    if (PatientVisits[i].DistrictCode == MosadCode || isLogical)
                    {

                        int CurrentRow = Result.Length == 0 ? RowID : int.Parse(Result[0]["RowNumber"].ToString());
                        PatientClinicsCommunityDS.PatientClinicsVisits.AddPatientClinicsVisitsRow(CurrentRow, (DateTime)PatientVisits[i].VisitDateTime, PatientVisits[i].PatientAbsent, (int)PatientVisits[i].VisitTypeCode, "", DoctorProfessionCode);
                    }


                }
                RowID = -1;
                foreach (dsPatientClinicsCommunity.PatientClinicsCommunityRow myRow in tblTemp.Rows)
                {
                    if (myRow.UnitCode == 8849)  // for test 
                    { }
                    int Mosad = 0;
                    string MosadName = "אין מידע";
                    string UnitName = "יחידה לא ידועה";
                    string DoctorName = "";
                    string DoctorProfessionDesc = "";
                    int DoctorProfessionCode = 0;
                    if (myRow.Mosad == 0) // error in WS  with unit code
                        vClinics.RowFilter = "UnitCode=" + myRow.UnitCode;
                    else
                        vClinics.RowFilter = "OldSimul=" + myRow.UnitCode;
                    int ClinicCode = 0;
                    string SugMirpaaMikumFileGroup = "";

                    if (vClinics.Count > 0)
                    {

                        Mosad = int.Parse(vClinics[0]["Mosad"].ToString());

                        vMosdot.RowFilter = "Mosad=" + Mosad;     // error in WS    with unit code
                        if (vClinics.Count > 0)
                        {
                            myRow.Mosad = int.Parse(vMosdot[0]["MosadDemogCode"].ToString());
                        }


                        MosadName = vClinics[0]["MosadName"].ToString();
                        UnitName = vClinics[0]["UnitDesc"].ToString();
                        ClinicCode = int.Parse(vClinics[0]["UnitCode"].ToString());
                        SugMirpaaMikumFileGroup = vClinics[0]["MikumFileGroupDesc"].ToString();

                        DoctorName = myRow.DoctorFullName;
                        DoctorProfessionDesc = myRow.DoctorProfessionDesc;
                        DoctorProfessionCode = myRow.DoctorProfessionCode;

                        //  DataRow[] Result = PatientClinicsCommunityDS.PatientClinicsCommunity.Select("UnitCode=" + ClinicCode + " and DoctorFullName='" + myRow.DoctorFullName.Replace("'", "''") + "'");

                        if (myRow.Mosad == MosadCode && !isLogical)
                        {
                            // if (Result.Length == 0)
                            // {
                            //RowID++;
                            PatientClinicsCommunityDS.PatientClinicsCommunity.AddPatientClinicsCommunityRow(myRow.RowNumber, ClinicCode, UnitName, Mosad, MosadName, DoctorName, DoctorProfessionDesc, false, myRow.DoctorLicense, DoctorProfessionCode, SugMirpaaMikumFileGroup);

                            // }
                        }
                        else if (isLogical)
                        {
                            vMosdotLogic.RowFilter = "LogicalMosad=" + GeneralMosad + " and Mosad=" + Mosad;
                            if (vMosdotLogic.Count > 0)
                            {

                                //  if (Result.Length == 0)
                                //  {
                                //RowID++;
                                PatientClinicsCommunityDS.PatientClinicsCommunity.AddPatientClinicsCommunityRow(myRow.RowNumber, ClinicCode, UnitName, Mosad, MosadName, DoctorName, DoctorProfessionDesc, false, myRow.DoctorLicense, DoctorProfessionCode, SugMirpaaMikumFileGroup);

                                //   }
                            }
                            else
                            {

                                if (OtherMosdotList.IndexOf(MosadName) == -1 && Mosad > 0)  // not exists 
                                {
                                    OtherMosdotList += OtherMosdotList.Length > 0 ? ", " + MosadName : MosadName;
                                }
                            }
                        }
                        else
                        {
                            if (OtherMosdotList.IndexOf(MosadName) == -1 && Mosad > 0)  // not exists 
                            {
                                OtherMosdotList += OtherMosdotList.Length > 0 ? ", " + MosadName : MosadName;
                            }
                        }
                    }
                    else
                    {
                        if (OtherUnits.IndexOf(myRow.UnitCode.ToString()) == -1)
                        {
                            OtherUnits += OtherUnits.Length > 0 ? ", " + myRow.UnitCode.ToString() : myRow.UnitCode.ToString();
                        }
                    }





                }



            }
            else
            {
                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "Community Visits ds has returned NULL - no visits found";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "No visits were returned "+ myResponse.StatusCode.ToString() + " " + myResponse.StatusDescription.ToString();
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                Log4.ErrorFormat("CommunityVisitsInfo/GetPatientVisits no records on call to WS PatientCommunityVisitsService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},User:{4}", TZNumber, FromDate, ToDate, MosadCode, _DemoUserName + "/" + _UserDomain);
                // for error purpose with params 
            }


        }
        else
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "Community Visits service's results returned NULL";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to Community VIsits Info service" ;
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

            // for error purpose with params 
            Log4.ErrorFormat("CommunityVisitsInfo/GetPatientVisits general error on call to WS PatientCommunityVisitsService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},User:{4}", TZNumber, FromDate, ToDate, MosadCode, _DemoUserName + "/" + _UserDomain);
        }
        return PatientClinicsCommunityDS;
    }
}
