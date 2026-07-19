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
//using ClinicDoctorHistory;
using ClinicDocHistoryProd;
using Tahar.Utilities.LoginManagment;
using System.Diagnostics;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for ClinicHistoryInfoNew
/// </summary>
public class ClinicHistoryInfoNew
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;

    public ClinicHistoryInfoNew(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
    public DataSet GetPatientClinics(long TZNumber, int MosadCode, out int TotalClinics, out int ErrorCode, out string ErrorMessage)
    {
        ErrorMessage = "";
        // for debuging purpose with params 
        Log4.DebugFormat("ClinicHistoryInfoNew/GetPatientClinics calls to WS ClinicAndDoctorHistoryService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode,  _DemoUserName + "/" + _UserDomain);

        ErrorCode = 0;
        dsPatientClinics PatientClinicsDS = new dsPatientClinics();

        ClinicAndDoctorHistoryResponse myResponse = new ClinicAndDoctorHistoryResponse();

        ClinicAndDoctorHistoryRequest PacientRequest = new ClinicAndDoctorHistoryRequest();
        ClinicAndDoctorHistoryService myService = new ClinicAndDoctorHistoryService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;


        PacientRequest.MessageInfo = new ClinicAndDoctorHistoryMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 2;
        PacientRequest.MessageInfo.RequestingSite = (int)MosadCode;
        PacientRequest.MessageInfo.ServingSite = 71;
        PacientRequest.Parameters = new ClinicAndDoctorHistoryParameters();
        PacientRequest.Parameters.PatientId = TZNumber;
        PacientRequest.Parameters.CardType = 0;
        PacientRequest.Parameters.ToDateSpecified = false;
        PacientRequest.Parameters.CardTypeSpecified = true;
        TotalClinics = 0;

        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(ClinicAndDoctorHistoryRequest));
        //xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientHistory21062017.xml", FileMode.CreateNew), PacientRequest);

        // var runit = myService.ClinicAndDoctorHistoryQuery(PacientRequest);
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "ClinicHistoryWSError";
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
            myResponse = myService.ClinicAndDoctorHistoryQuery(PacientRequest);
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
            //ErrorMessage = objMail.SendErrorMail(ex, "ClinicHistoryWSError");
            ErrorCode = 1;
        }


        

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();

        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);

        // Add Old Clinic History from DB  instead of previouse WS 
        #region Old Clinic History

        blRequests objClinic = new blRequests();
        DataTable tblResult = objClinic.GetWSOLDPacientClinicHistory(TZNumber).Tables[0];
        foreach (DataRow ClinicRow in tblResult.Rows)
        {
            int Mosad = 0;
            string MosadName = "אין מידע";
            string UnitName = "לא שייך לכללית";
            int ClinicCode = 0;
            string DoctorName = "לא ידוע";
            int DoctorCode = 0;
            DateTime EntranceDate;
            DateTime.TryParse(ClinicRow["EntranceDate"].ToString(), out EntranceDate);
 

            if (ClinicRow["OldUnitCode"].ToString().Length > 0)
            {
                vClinics.RowFilter = "OldSimul='" + ClinicRow["OldUnitCode"].ToString().Trim()+"'";
                if (vClinics.Count > 0)
                {
                    Mosad = int.Parse(vClinics[0]["Mosad"].ToString());
                    MosadName = vClinics[0]["MosadName"].ToString();
                    UnitName = vClinics[0]["UnitDesc"].ToString();
                    ClinicCode = int.Parse(vClinics[0]["UnitCode"].ToString());
                    int.TryParse(ClinicRow["JobCode"].ToString(), out DoctorCode);
                    DoctorName = ClinicRow["JobName"].ToString();
                    PatientClinicsDS.PatientClinics.AddPatientClinicsRow(ClinicCode, UnitName, EntranceDate, EntranceDate, Mosad, MosadName, DoctorCode, DoctorName);

                }
            }


       
        }

        #endregion 



        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
            ClinicAndDoctorHistoryResults AllVisits = myResponse.Results;
            // TotalClinics = AllVisits.HistoryDetails.Length;



            if (AllVisits.HistoryDetails != null)
            {
                bool WithoutFirstRow = false;
                //  CHECK double clinic history row 
                if (AllVisits.HistoryDetails.Length > 0)
                {
                    ClinicAndDoctorHistoryDetails Switches = AllVisits.HistoryDetails[0];
                    DataRow[] chkRow = PatientClinicsDS.PatientClinics.Select("UnitCode=" + Switches.ClinicCode +
                                                                                " and EnterDate='" + Switches.ClinicStartDate + "' and DoctorCode=" + Switches.DoctorPositionCode);
                    if (chkRow.Length > 0)
                        //PatientClinicsDS.PatientClinics.Rows.Remove(chkRow[0]);
                        WithoutFirstRow = true;
                    else
                    {
                        if (PatientClinicsDS.PatientClinics.Rows.Count > 0)
                        {
                            if (PatientClinicsDS.PatientClinics.Rows[PatientClinicsDS.PatientClinics.Rows.Count - 1]["UnitCode"].ToString().Trim().Equals("0")
                                && Switches.ClinicCode == 0)
                                WithoutFirstRow = true;
                        }
                    }
                }
                for (int i = 0; i < AllVisits.HistoryDetails.Length; i++)
                {
                    if (WithoutFirstRow && i > 0 || !WithoutFirstRow)
                    {
                        ClinicAndDoctorHistoryDetails Switches = AllVisits.HistoryDetails[i];
                        int Mosad = 0;
                        string MosadName = "אין מידע";
                        string UnitName = "לא שייך לכללית";
                        int ClinicCode = 0;
                        string DoctorName = "לא ידוע";
                        int DoctorCode = 0;
                        if (Switches.ClinicCode > 0)
                        {

                            // vClinics.RowFilter = "OldSimul=" + Switches.ClinicCode;
                            vClinics.RowFilter = "UnitCode='" + Switches.ClinicCode.ToString().Trim()+"'";
                            if (vClinics.Count > 0)
                            {
                                Mosad = int.Parse(vClinics[0]["Mosad"].ToString());
                                MosadName = vClinics[0]["MosadName"].ToString();
                                UnitName = vClinics[0]["UnitDesc"].ToString();
                                ClinicCode = int.Parse(vClinics[0]["UnitCode"].ToString());
                                DoctorCode = Switches.DoctorPositionCode;
                                DoctorName = Switches.DoctorPositionName;

                            }
                        }

                        PatientClinicsDS.PatientClinics.AddPatientClinicsRow(ClinicCode, UnitName, Switches.ClinicStartDate, Switches.ClinicEndDate, Mosad, MosadName, DoctorCode, DoctorName);
                        //if (DoctorCode > 0)
                        //    PatientClinicsDS.PatientClinicsDoctors.AddPatientClinicsDoctorsRow(Switches.DoctorStartDate, Switches.DoctorEndDate, DoctorCode, DoctorName);
                    }
                }
            }

            

        }
        else
        {
            if (myResponse.StatusCode > 0)
                ErrorCode = myResponse.StatusCode;
            // for error purpose with params 
            Log4.ErrorFormat("ClinicHistoryInfoNew/GetPatientClinics error on call to WS ClinicAndDoctorHistoryService.asmx TZ:{0},MosadCode:{1},User:{2},Error:{3}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain, ErrorCode);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage  = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);


        }
        TotalClinics = PatientClinicsDS.PatientClinics.Rows.Count;

        return PatientClinicsDS;
    }



}