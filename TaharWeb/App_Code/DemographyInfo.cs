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
using DALLibrary.DataSets;
using CustomerDescService;
using System.Xml.Serialization;
using System.IO;
using Tahar.Utilities.LoginManagment;
using System.Diagnostics;
using System.Web.Script.Serialization;
using System.Globalization;

/// <summary>
/// Summary description for DemographyInfo
/// </summary>
public class DemographyInfo : System.Web.UI.Page
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;

    public DemographyInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
    public DataRow GetPacientInformation(long TZNumber, int MosadCode, string UserName, out string ErrorMessage)
    {
        ErrorMessage = "";
        //GetPacientAdditionalInfo(TZNumber, MosadCode, UserName);
        // for debuging purpose with params 
        Log4.DebugFormat("DemographyInfo/GetPacientInformation calls to WS ClalitCustomersDescriptionService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);


        DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse myResponse = new DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse();
        DemographyService.ClalitCustomersDescriptionService PacientRequest = new DemographyService.ClalitCustomersDescriptionService();

        //DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
        //vMosdot.RowFilter = "MosadDemogCode=" + MosadCode;
        //if (vMosdot.Count > 0)
        //{
        //    if (vMosdot[0]["WSDemoPath"].ToString().Trim().Length > 0)
        //    {
        //        PacientRequest.Url = vMosdot[0]["WSDemoPath"].ToString();
        //    }
        //}

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            PacientRequest.Credentials = credentials;
        }
        else
            PacientRequest.UseDefaultCredentials = true;




        PacientRequest.UseDefaultCredentials = true;
        DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest myRequest = new DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest();
        myRequest.Parameters = new DemographyService.DemogParameters();
        myRequest.Parameters.PatientId = TZNumber;
        myRequest.Parameters.PatientIdSpecified = true;
        myRequest.MessageInfo = new DemographyService.DemogMessageInfo();
        myRequest.MessageInfo.Application = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        myRequest.MessageInfo.DateSent = DateTime.Now;
        myRequest.Parameters.Decentralization = 2;
        myRequest.Parameters.UserName = UserName;
        myRequest.MessageInfo.MessageID = Guid.NewGuid().ToString();
        myRequest.MessageInfo.InstituteCode = MosadCode;


        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest));
        // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\Demog"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+".xml", FileMode.CreateNew), myRequest);
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "DemogWSError"; //"CustomersDescriptionWSError";// yochevedst need to add service to table 
        loggerMessage.ServiceUrl = PacientRequest.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(myRequest);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);

        try
        {
            myResponse = PacientRequest.ClalitCustomersDescriptionQuery(myRequest);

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

        }



        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

            DemographyService.DemogResults finalResult = myResponse.Results;

            dsDemographyData.DemographyDataDataTable tblTemp = new dsDemographyData.DemographyDataDataTable();
            dsDemographyData.DemographyDataRow DemographyDataRow = tblTemp.NewDemographyDataRow();

            // add ATD Demography Request to the log 06/04/2022
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["global"] == null)
                objCasheManage.GetGlobalParams();

            DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
            vGlobals.RowFilter = "ParamCode='AllowDemogLog' and ParamValue='1'";
            if (vGlobals.Count > 0)
            {
                // add Request to the log
                try
                {
                    blSysTablesGeneral objLog = new blSysTablesGeneral();
                    objLog.AddDemogRequestToLog(_UserDomain, _DemoUserName, 1, TZNumber, finalResult.CheckNumber);
                }
                catch
                {


                }
            }


            DemographyDataRow.BirthDate = finalResult.BirthDate;
            DemographyDataRow.CityCode = finalResult.TownCode;
            DemographyDataRow.DeathDate = finalResult.DeathDate;
            DemographyDataRow.EMail = finalResult.EmailAddress == null ? "" : finalResult.EmailAddress;
            DemographyDataRow.FatherName = finalResult.FatherName;
            DemographyDataRow.Fax = finalResult.FaxNo.ToString();
            DemographyDataRow.FaxArea = finalResult.AreaCodeFax.ToString();
            DemographyDataRow.FirstName = finalResult.FirstName.Trim().Length > 0 ? finalResult.FirstName : "לא ידוע";
            DemographyDataRow.LastAccidentDate = finalResult.AccidentDate;
            DemographyDataRow.LastName = finalResult.LastName;
            string ClinicCodestring = finalResult.ClinicCodeNew.ToString();//finalResult.DistrictCode.ToString() + finalResult.ClinicCode.ToString();
            DemographyDataRow.MainClinicCode = int.Parse(ClinicCodestring);
            DemographyDataRow.Phone1 = finalResult.TelephoneNo.ToString();
            DemographyDataRow.PhoneArea1 = finalResult.AreaCodeTelephone.ToString().Trim().Length < 3 && !finalResult.AreaCodeTelephone.ToString().Substring(0, 1).Equals("0") ? "0" + finalResult.AreaCodeTelephone.ToString() : finalResult.AreaCodeTelephone.ToString();
            DemographyDataRow.House = finalResult.HouseNo.ToString();
           
            switch (finalResult.Sex.ToString())
            {
                case "0":
                    DemographyDataRow.Sex = "ל";
                    break;
                case "1":
                    DemographyDataRow.Sex = "ז";
                    break;
                case "2":
                    DemographyDataRow.Sex = "נ";
                    break;

                default:
                    DemographyDataRow.Sex = "ל";
                    break;
            }


            DemographyDataRow.Street = finalResult.Street == null ? "" : finalResult.Street;
            DemographyDataRow.ZipCode = finalResult.PostCode;
            DemographyDataRow.TZNumber = finalResult.PatientId;
            DemographyDataRow.SifratBikoret = (byte)finalResult.CheckNumber;
            DemographyDataRow.DoctorLicenseNumber = finalResult.LicenseNo;
            DemographyDataRow.LastAccidentDate = finalResult.AccidentDate;
            DemographyDataRow.ZakautCode = (byte)finalResult.EligibilityCode;
            DemographyDataRow.ZakautSince = finalResult.EligibilityUpdate;
            DemographyDataRow.BirthCountry = finalResult.BirthCountry == null ? 0 : finalResult.BirthCountry;
            DemographyDataRow.ImmigrationDate = finalResult.DateImmigration;
            DemographyDataRow.MahozCode = finalResult.DistrictCode;
            DemographyDataRow.ClinicExemption = (byte)finalResult.ClinicExemption;
            DemographyDataRow.DiscountPercent = 0;// finalResult.ClinicExemption > 0 ? 100 : 0;
            DemographyDataRow.JobDoctor = finalResult.JobDoctor;
            DemographyDataRow.PersonalType = (short)finalResult.PersonalType;
            DemographyDataRow.MainTZNumber = finalResult.IdChiefFamily;
            DemographyDataRow.MotherName = finalResult.MotherName;
            DemographyDataRow.FatherID = finalResult.FatherID;
            DemographyDataRow.MotherID = finalResult.MotherID;
            DemographyDataRow.LastNamePrevious = finalResult.LastNamePrevious;
            DemographyDataRow.MobilePhone = finalResult.AddAreaCodeTelephone > 0 ? "0" + finalResult.AddAreaCodeTelephone.ToString() + "-" + finalResult.AddTelephoneNo.ToString() : "";
            //DemographyDataRow.ClalitJoiningDate = finalResult.ClalitJoiningDate.ToString() == "01/01/0001 00:00:00" ? Convert.ToDateTime("01/01/1800") : Convert.ToDateTime(finalResult.ClalitJoiningDate.ToString("yyyy/MM/DD"));
            DemographyDataRow.ClalitJoiningDate = finalResult.ClalitJoiningDate.ToString() == "01/01/0001 00:00:00" ? Convert.ToDateTime("01/01/1800") : finalResult.ClalitJoiningDate;

            DemographyDataRow.PassportNo = (finalResult.PassportNo==null || finalResult.PassportNo=="")?"": finalResult.PassportNo;
            DemographyDataRow.OfekConfident = (finalResult.OfekConfident == null || finalResult.OfekConfident == "")?0: Convert.ToInt32(finalResult.OfekConfident);            


            if (DemographyDataRow.ZakautCode != 1 && finalResult.Identification == 1)
            {
                int ErrorCode = 0;
                // check BituahLeumi service
                if (DemographyDataRow.TZNumber.ToString().Trim().Length + DemographyDataRow.SifratBikoret.ToString().Trim().Length <= 9)
                {
                    BituahLeumiQuery objBLCheckDeath = new BituahLeumiQuery(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                    DateTime DeathDate = objBLCheckDeath.CheckPatientDeathDate(DemographyDataRow.TZNumber.ToString() + DemographyDataRow.SifratBikoret.ToString(), MosadCode, out ErrorCode, out ErrorMessage);
                    if (DeathDate > DateTime.MinValue)
                        DemographyDataRow.DeathDate = DeathDate;
                }
            }

            blRequests objblRequests = new blRequests();
            objblRequests.AddPersonToDemographyData(DemographyDataRow);


            //string LastName = finalResult.LastName == null ? "" : finalResult.LastName;
            //string FirstName = finalResult.FirstName == null ? "" : finalResult.FirstName;
            //string CheckNumber = finalResult.CheckNumber.ToString();

            //string FatherName = finalResult.FatherName == null ? "" : finalResult.FatherName;
            //string BirthDate = finalResult.BirthDate.ToString("dd/MM/yyyy");
            //string Sex = finalResult.Sex.ToString();
            //string Street = finalResult.Street == null ? "" : finalResult.Street;
            //string HouseNo = finalResult.HouseNo.ToString();
            //string PostCode = finalResult.PostCode.ToString();
            //string OrganizationCode = finalResult.OrganizationCode.ToString();
            //string PassportNo = finalResult.PassportNo == null ? "" : finalResult.PassportNo;
            //string DeathDate = finalResult.DeathDate.ToString("dd/MM/yyyy");
            //string TownDescription = finalResult.TownDescription == null ? "" : finalResult.TownDescription;
            //string EligibilityCode = finalResult.EligibilityCode.ToString();
            //string AccidentDate = finalResult.AccidentDate.ToString("dd/MM/yyyy");
            //string AccidentType = finalResult.AccidentType.ToString();
            //string DoctorSelfEmployed = finalResult.DoctorSelfEmployed;
            //string IdChiefFamily = finalResult.IdChiefFamily.ToString();
            //string PoliceCertificateExist = finalResult.PoliceCertificateExist == null ? "" : finalResult.PoliceCertificateExist;
            //string TownCode = finalResult.TownCode.ToString();
            //string CaseCloseDate = finalResult.CaseCloseDate.ToString("dd/MM/yyyy");

            //string Result = "";
            //Result = LastName + ";" + FirstName + ";" + CheckNumber +
            //        ";" + FatherName + ";" + BirthDate + ";" + Sex +
            //        ";" + Street + ";" + HouseNo + ";" + PostCode +
            //        ";" + TownCode + ";" + OrganizationCode + ";" + PassportNo +
            //        ";" + DeathDate + ";" + TownDescription;
            ////if (ArrayParams.Length > 4) // if has accident date
            ////{
            //Result += ";" + EligibilityCode;
            ////}
            //Result += ";" + AccidentDate + ";" + AccidentType + ";" + CaseCloseDate +
            //       ";" + DoctorSelfEmployed + ";" + IdChiefFamily + ";" + PoliceCertificateExist;




            return (DataRow)DemographyDataRow;
        }
        else
        {
            // for error purpose with params 
            Log4.ErrorFormat("DemographyInfo/GetPacientInformation norecords or general error on call to WS ClalitCustomersDescriptionService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);
            ErrorMessage = myResponse.StatusDescription;
            return null;
        }
    }



    public void UpdatePacientAccidents(long TZNumber, int MosadCode, string UserName, out string ErrorMessage)
    {
        ErrorMessage = "";
        // for debuging purpose with params 
        Log4.DebugFormat("DemographyInfo/UpdatePacientAccidents calls to WS ClalitAccidentsService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);

        AccidentsResponse myResponse = new AccidentsResponse();
        AccidentsRequest PacientRequest = new AccidentsRequest();
        PacientRequest.Parameters = new AccidentsParameters();
        PacientRequest.MessageInfo = new AccidentsMessageInfo();
        AccidentsResults Accident = new AccidentsResults();
        ClalitAccidentsService PatientAccidents = new ClalitAccidentsService();
        ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
        PatientAccidents.Credentials = credentials;
        PacientRequest.Parameters.PatientID = TZNumber;
        PacientRequest.Parameters.PatientIDTypeID = 1;
        PacientRequest.MessageInfo.MessageID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.DateSent = DateTime.Today;
        PacientRequest.MessageInfo.InstituteCode = MosadCode;
        PacientRequest.MessageInfo.Application = int.Parse(ConfigurationManager.AppSettings["AccidentAppCode"]);





        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "AccidentWSError";
        loggerMessage.ServiceUrl = PatientAccidents.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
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
            myResponse = PatientAccidents.ClalitAccidentsQuery(PacientRequest);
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
            //ErrorMessage = objMail.SendErrorMail(ex, "AccidentWSError");
        }



        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));


            AccidentsResults finalResult = myResponse.Results;

            blRequests objblRequests = new blRequests();
            dsAccidents.AccidentsDataTable AccidentsTable = new dsAccidents.AccidentsDataTable();

            for (int RowCount = 0; RowCount < finalResult.Accidents.Length; RowCount++)
            {
                byte BituahLeumiConfirm, PoliceConfirm, BituahLeumiForm;
                BituahLeumiConfirm = finalResult.Accidents[RowCount].SocialSecurityRecognition.Equals("כ") ? (byte)1 : (byte)0;
                PoliceConfirm = finalResult.Accidents[RowCount].PoliceConfirmation.Equals("כ") ? (byte)1 : (byte)0;
                BituahLeumiForm = finalResult.Accidents[RowCount].SocialSecurityForm250.Equals("כ") ? (byte)1 : (byte)0;
                AccidentsTable.AddAccidentsRow(TZNumber, (byte)finalResult.ChkDigit, finalResult.Accidents[RowCount].AccidentType,
                    finalResult.Accidents[RowCount].AccidentDate, (byte)finalResult.Accidents[RowCount].RecordStatus, PoliceConfirm, BituahLeumiForm, BituahLeumiConfirm);


            }
            if (AccidentsTable.Rows.Count > 0)
                objblRequests.ResetPersonAccidents(AccidentsTable, TZNumber);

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
            Log4.ErrorFormat("DemographyInfo/UpdatePacientAccidents norecords or general error on call to WS ClalitCustomersDescriptionService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);

        }


    }

    public void GetPacientAdditionalInfo(long TZNumber, int MosadCode, string UserName)
    {
        CustomerDescService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse myResponse = new CustomerDescService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse();
        CustomerDescService.ClalitCustomersDescriptionQueryClalitCustomersRequest PacientRequest = new CustomerDescService.ClalitCustomersDescriptionQueryClalitCustomersRequest();
        PacientRequest.Parameters = new CustomerDescService.DemogParameters();
        PacientRequest.MessageInfo = new CustomerDescService.DemogMessageInfo();
        CustomerDescService.DemogResults PacientInfo = new CustomerDescService.DemogResults();
        CustomerDescService.ClalitCustomersDescriptionService PacientInfos = new CustomerDescService.ClalitCustomersDescriptionService();
        ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
        PacientInfos.Credentials = credentials;
        PacientRequest.Parameters.PatientId = TZNumber;
        PacientRequest.Parameters.PatientIdSpecified = true;
        PacientRequest.Parameters.CheckNumberSpecified = false;
        PacientRequest.Parameters.DateEligibilitySpecified = false;
        PacientRequest.Parameters.TemporaryCardNoSpecified = false;
        PacientRequest.Parameters.TranslationSpecified = false;
        PacientRequest.Parameters.UserName = UserName;
        PacientRequest.MessageInfo.MessageID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.DateSent = DateTime.Today;
        PacientRequest.MessageInfo.InstituteCode = MosadCode;
        PacientRequest.MessageInfo.Application = int.Parse(ConfigurationManager.AppSettings["AccidentAppCode"]);


        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "DemogWSError"; //"CustomersDescriptionWSError";  // yochevedst need to add it to table
        loggerMessage.ServiceUrl = PacientInfos.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(PacientRequest);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);


        try
        {
            myResponse = PacientInfos.ClalitCustomersDescriptionQuery(PacientRequest);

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

        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

        }
        else
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
           string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

        }

    }
}
