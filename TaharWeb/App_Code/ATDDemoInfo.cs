using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using ATDDemoServices;
using BLLibrary;
using System.Net;
using System.Data;
using DALLibrary.DataSets;
using System.Configuration;
using System.Xml;
// add for new changes for WS
using System.Text;
//using CAWS_HospPatientInfoById.HospOnline;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Net.Sockets;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for ATDDemoInfo
/// </summary>
//eyal comment dev
public class ATDDemoInfo
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;

    public ATDDemoInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    public DataRow GetPacientInformationold(long TZNumber, int MosadCode, string UserName)
    {

        ClalitOnLine myResponse = new ClalitOnLine();
        string Location = "TestAdmissionServer";
        string Mosad = "";

        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);


        vMosdot.RowFilter = "MosadDemogCode=" + MosadCode;

        if (vMosdot.Count > 0)
        {
            if (vMosdot[0]["WSMosadName"].ToString().Trim().Length > 0)
            {
                Location = vMosdot[0]["WSMosadName"].ToString().Trim();
                Mosad = vMosdot[0]["Mosad"].ToString().Trim();
                myResponse.Url = vMosdot[0]["WSDemoPath"].ToString().Trim();

            }
        }
        string RequestString = "<ClalitOnLine><Main><Service>HospPatientInfoById</Service><Sub>" +
                             "<Priority>3</Priority><MessageInfo>" +
                            "<ApplicationAccessCode>ntst1</ApplicationAccessCode>" +
                            "<UnitCode>59100</UnitCode>" +
                            "<Application>28</Application>" +
                            //"<Application>"+ConfigurationManager.AppSettings["DemographyAppCode"]+"</Application>"+

                            "</MessageInfo></Sub><Parameters>" +
                            "<Location>" + Location + "</Location>" +
                            "<PatientId>" + TZNumber + "</PatientId>" +

                            "</Parameters></Main></ClalitOnLine>";


        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myResponse.Credentials = credentials;
        }
        else
            myResponse.UseDefaultCredentials = true;

        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "ClalitRun"; //yochevedst need to check it 
        loggerMessage.ServiceUrl = myResponse.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(RequestString);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);

        string strResult = "";
        try
        {
            strResult = myResponse.ClalitRun(RequestString);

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

        XmlDocument objDoc = new XmlDocument();
        objDoc.LoadXml(strResult);
        XmlNodeReader xmlReader = new XmlNodeReader(objDoc);
        DataSet dsResult = new DataSet();
        dsResult.ReadXml(xmlReader);

        new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(strResult));





        if (dsResult.Tables.IndexOf("Results") > 0)
        {
            if (dsResult.Tables[4].Rows.Count > 0)
            {

                DataRow finalResult = dsResult.Tables[4].Rows[0];
                dsDemographyData.DemographyDataDataTable tblTemp = new dsDemographyData.DemographyDataDataTable();
                dsDemographyData.DemographyDataRow DemographyDataRow = tblTemp.NewDemographyDataRow();



                DateTime BirthDate;
                DateTime.TryParse(finalResult["BirthDate"].ToString(), out BirthDate);
                DemographyDataRow.BirthDate = BirthDate;
                int CityCode;
                int.TryParse(finalResult["TownCode"].ToString(), out CityCode);
                DemographyDataRow.CityCode = CityCode;
                DateTime DeathDate;
                DateTime.TryParse(finalResult["DeathDate"].ToString(), out DeathDate);
                DemographyDataRow.DeathDate = DeathDate;
                DemographyDataRow.EMail = "";// finalResult["BirthDate"].ToString();
                DemographyDataRow.FatherName = finalResult["FatherName"].ToString();
                DemographyDataRow.Fax = ""; //finalResult["Fax"].ToString();
                DemographyDataRow.FaxArea = "";// finalResult["BirthDate"].ToString();
                DemographyDataRow.FirstName = finalResult["FirstName"].ToString();
                DateTime LastAccidentDate;
                DateTime.TryParse(finalResult["AccidentDate"].ToString(), out LastAccidentDate);
                DemographyDataRow.LastAccidentDate = LastAccidentDate;
                DemographyDataRow.LastName = finalResult["LastName"].ToString();
                string ClinicCodestring = finalResult["DistrictCode"].ToString() + finalResult["ClinicCode"].ToString();
                int MainClinicCode;
                int.TryParse(ClinicCodestring, out MainClinicCode);
                DemographyDataRow.MainClinicCode = MainClinicCode;
                DemographyDataRow.Phone1 = finalResult["TelephoneNo"].ToString();
                if (finalResult["AreaCodeTelephone"].ToString().Trim().Length > 0)
                    DemographyDataRow.PhoneArea1 = finalResult["AreaCodeTelephone"].ToString().Trim().Length < 3 && !finalResult["AreaCodeTelephone"].ToString().Trim().Substring(0, 1).Equals("0") ? "0" + finalResult["AreaCodeTelephone"].ToString().Trim() : finalResult["AreaCodeTelephone"].ToString().Trim();
                else
                    DemographyDataRow.PhoneArea1 = "";
                DemographyDataRow.House = finalResult["HouseNo"].ToString();
                switch (finalResult["Sex"].ToString())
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
                DemographyDataRow.Street = finalResult["Street"] == null ? "" : finalResult["Street"].ToString();
                int ZipCode;
                //int.TryParse(finalResult["PostCode"].ToString(), out ZipCode); not exists in new WS 
                DemographyDataRow.ZipCode = 0;// ZipCode;
                long TZNumberNum;
                long.TryParse(finalResult["PatientId"].ToString(), out TZNumberNum);
                DemographyDataRow.TZNumber = TZNumberNum;
                DemographyDataRow.SifratBikoret = GetTZCheck(TZNumberNum);// 0;//(byte)finalResult["BirthDate"].ToString();
                DemographyDataRow.DoctorLicenseNumber = 0;//finalResult["DoctorCode"].ToString();
                byte ZakautCode;
                byte.TryParse(finalResult["EligibilityCode"].ToString(), out ZakautCode);
                DemographyDataRow.ZakautCode = ZakautCode;
                DemographyDataRow.ZakautSince = DateTime.MinValue;
                int BirthCountry;
                int.TryParse(finalResult["BirthCountryCode"].ToString(), out BirthCountry);
                DemographyDataRow.BirthCountry = BirthCountry;
                DateTime ImmigrationDate;
                DateTime.TryParse(finalResult["ImmigrationDate"].ToString(), out ImmigrationDate);
                DemographyDataRow.ImmigrationDate = ImmigrationDate;
                int MahozCode;
                int.TryParse(finalResult["DistrictCode"].ToString(), out MahozCode);
                DemographyDataRow.MahozCode = MahozCode;
                DemographyDataRow.ClinicExemption = 0;// (byte)finalResult["BirthDate"].ToString();
                DemographyDataRow.DiscountPercent = 0;// finalResult.ClinicExemption > 0 ? 100 : 0;
                DemographyDataRow.JobDoctor = 0;// finalResult["BirthDate"].ToString();
                DemographyDataRow.PersonalType = 0;// (short)finalResult["BirthDate"].ToString();
                DemographyDataRow.MainTZNumber = 0;// finalResult["BirthDate"].ToString();
                DemographyDataRow.MotherName = finalResult["MotherName"].ToString();
                DemographyDataRow.FatherID = 0;// finalResult["BirthDate"].ToString();
                DemographyDataRow.MotherID = 0;// finalResult["BirthDate"].ToString();
                DemographyDataRow.MobilePhone = finalResult["TelephoneNo2"].ToString().Trim().Length > 0 ? finalResult["AreaCodeTelephone2"].ToString().Trim() + "-" + finalResult["TelephoneNo2"].ToString() : "";


                //                <Results>
                //            <PatientId>0000000707</PatientId>
                //            <LastName>כהן                </LastName>
                //            <FirstName>אילנה לאה      </FirstName>
                //            <FatherName>ויקטור         </FatherName>
                //            <MotherName>שרה            </MotherName>
                //            <LastNamePrevious>הדידה פנר          </LastNamePrevious>
                //            <PatientIdPrevious/>
                //            <Sex>2</Sex>
                //            <BirthDate>1945-02-05</BirthDate>
                //            <DeathDate/>
                //            <FamilyStatus/>
                //            <NationalCode/>
                //            <PersonalNo/>
                //            <BirthCountryCode>240</BirthCountryCode>
                //            <ImmigrationDate>1948</ImmigrationDate>
                //            <FatherBirthCountry>240</FatherBirthCountry>
                //            <MotherBirthCountry/>
                //            <TownCode>8700</TownCode>
                //            <Street>התחיה            </Street>
                //            <HouseNo>   3</HouseNo>
                //            <Entrance/>
                //            <EntranceLetter/>
                //            <AreaCodeTelephone> 09</AreaCodeTelephone>
                //            <TelephoneNo>7485196</TelephoneNo>
                //            <PostCode>43519</PostCode>
                //            <InsuranceCode>0112</InsuranceCode>
                //            <Eligible>כ</Eligible>
                //            <EligibilityCode>01</EligibilityCode>
                //            <DistrictCode>12</DistrictCode>
                //            <ClinicCode>8915</ClinicCode>
                //            <DoctorCode>001</DoctorCode>
                //            <RecordVerificationCode>0</RecordVerificationCode>
                //            <AccidentDate>2002-06-02</AccidentDate>
                //            <AccidentCaseStatus>01</AccidentCaseStatus>
                //            <ApartmentNo> 1</ApartmentNo>
                //            <AreaCodeTelephone2>050</AreaCodeTelephone2>
                //            <TelephoneNo2>6411040</TelephoneNo2>
                //            <AreaCodeTelephone3/>
                //            <TelephoneNo3/>
                //</Results>


                blRequests objblRequests = new blRequests();
                objblRequests.AddPersonToDemographyData(DemographyDataRow);


                return (DataRow)DemographyDataRow;
            }
            else
            {
                // for error purpose with params 
                Log4.ErrorFormat("ATDDemoInfo/GetPacientInformation no records on call to WS HospPatientInfoByIdService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);
                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "No Exeption";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "Error no records on call to WS ";
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                return null;
            }
        }
        else
        {
            // for error purpose with params 
            Log4.ErrorFormat("ATDDemoInfo/GetPacientInformation no records on call to WS HospPatientInfoByIdService.asmx TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = "No Exeption";
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = "Error no records on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);


            return null;
        }
    }
    public DataRow GetPacientInformation(long TZNumber, int MosadCode, string UserName, out string ErrorMessage)
    {
        ErrorMessage = "";
        // for debuging purpose with params 
        //Log4.DebugFormat("ATDDemoInfo/GetPacientInformation calls to WS HospPatientInfoByIdService TIBCO WSDL  TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode,  _DemoUserName + "/" + _UserDomain);


        ClalitOnLine myResponse = new ClalitOnLine();
        // for debuging purpose with params 
        Log4.DebugFormat("ATDDemoInfo/GetPacientInformation calls to WS HospPatientInfoByIdService TIBCO WSDL  TZ:{0},MosadCode:{1},User:{2},URL:{3}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain, myResponse.Url);

        string url = myResponse.Url;
        // string userName = ConfigurationManager.AppSettings["TibcoUserName"];
        // string password = ConfigurationManager.AppSettings["TibcoUserPwd"];
        // string domain = ConfigurationManager.AppSettings["TibcoUserDomain"];
        //// string value = _DemoUserName;

        // CredentialCache credentialCache = new CredentialCache();
        // NetworkCredential Credentials = new NetworkCredential(userName, password, domain);
        // credentialCache.Add(new Uri(url), "Basic", Credentials);

        // myResponse.Credentials = Credentials;

        string NewGUID = Guid.NewGuid().ToString();
        string SendDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string TaharCode = ConfigurationManager.AppSettings["DemographyAppCode"];
        string Location = "";
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);


        vMosdot.RowFilter = "MosadDemogCode=" + MosadCode;

        if (vMosdot.Count > 0)
        {
            if (vMosdot[0]["WSMosadName"].ToString().Trim().Length > 0)
            {
                Location = vMosdot[0]["WSMosadName"].ToString().Trim();
            }
        }
        string RequestString = @"<ClalitOnLine>" +
                             " <Main>" +
                                             "<Service>HospPatientInfoById</Service>" +
                                             "<Sub>" +
                                                           "<MessageInfo>" +
                                                                          "<RequestID>" + NewGUID + "</RequestID>" +
                                "<RequestDatetime>" + SendDate + "</RequestDatetime>" +
                                "<RequestingApplication>" + TaharCode + "</RequestingApplication>" +
                                                                          "<ServingApplication>24</ServingApplication>" +
                                                                          "<RequestingSite>" + MosadCode + "</RequestingSite>" +
                                "<ServingSite>" + MosadCode + "</ServingSite>" +
                               "<ApplicationAccessCode>ntst1</ApplicationAccessCode>" +
                                "<UnitCode>59100</UnitCode >" +
                                "<Application>28</Application>" +
                                                           "</MessageInfo>" +
                                             "</Sub>" +
                                             "<Parameters>" +
                                                           "<PatientId>" + TZNumber + "</PatientId>" +
                             "<Location>" + Location + "</Location>" +
                        "</Parameters>" +
                              "</Main>" +
                "</ClalitOnLine>";


        Log4.DebugFormat("ATDDemoInfo/GetPacientInformation XMLRequest:{0}", RequestString);

        // GetPacientAdditionalInfo(TZNumber, MosadCode, UserName);



        //string Location="TestAdmissionServer";
        //string Mosad = "";

        //if (HttpContext.Current.Cache["mosdot"] == null)
        //    objCache.GetMosdot();

        //DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);            


        //vMosdot.RowFilter = "MosadDemogCode=" + MosadCode;

        //if (vMosdot.Count > 0)
        //{
        //    if (vMosdot[0]["WSMosadName"].ToString().Trim().Length > 0)
        //    {
        //        Location = vMosdot[0]["WSMosadName"].ToString().Trim();
        //        Mosad = vMosdot[0]["Mosad"].ToString().Trim();
        //        myResponse.Url = vMosdot[0]["WSDemoPath"].ToString().Trim();

        //    }
        //}
        //string RequestString="<ClalitOnLine><Main><Service>HospPatientInfoById</Service><Sub>"+
        //                     "<Priority>3</Priority><MessageInfo>"+
        //                    "<ApplicationAccessCode>ntst1</ApplicationAccessCode>" +
        //                    "<UnitCode>59100</UnitCode>" +
        //                    "<Application>28</Application>" +
        //                    //"<Application>"+ConfigurationManager.AppSettings["DemographyAppCode"]+"</Application>"+

        //                    "</MessageInfo></Sub><Parameters>"+
        //                    "<Location>" + Location + "</Location>" +
        //                    "<PatientId>"+TZNumber+"</PatientId>"+

        //                    "</Parameters></Main></ClalitOnLine>";


        //if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        //{
        //    ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
        //    myResponse.Credentials = credentials;
        //}
        //else
        //    myResponse.UseDefaultCredentials = true; 

        string strResult = "";
        // run WS  and send error message if service was crashed

        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "ATDDemogWSError";
        loggerMessage.ServiceUrl = myResponse.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(RequestString);
        loggerMessage.CurrentUser = _DemoUserName + "/" + _UserDomain;// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);


        try
        {
            strResult = myResponse.ClalitRun(RequestString);
        }
        catch (Exception ex)
        {
            strResult = "";
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = ex.Message;
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = (ex.InnerException != null) ? ex.InnerException.Message : string.Empty;
            exMessage.Source = ex.Source; //stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            exMessage.TargetSite = (ex.TargetSite != null) ? ex.TargetSite.ToString() : string.Empty;
            exMessage.StackTrace = ex.StackTrace;
            ErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);

            //SendMail objMail = new SendMail();
            //ErrorMessage = objMail.SendErrorMail(ex, "ATDDemogWSError");
        }

        if (ErrorMessage.Length == 0)
        {
            try
            {

                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));


                XmlDocument objDoc = new XmlDocument();
                objDoc.LoadXml(strResult);
                XmlNodeReader xmlReader = new XmlNodeReader(objDoc);
                DataSet dsResult = new DataSet();
                dsResult.ReadXml(xmlReader);




                if (dsResult.Tables.IndexOf("Results") > 0)
                {
                    if (dsResult.Tables["Results"].Rows.Count > 0)
                    {

                        DataRow finalResult = dsResult.Tables["Results"].Rows[0];
                        dsDemographyData.DemographyDataDataTable tblTemp = new dsDemographyData.DemographyDataDataTable();
                        dsDemographyData.DemographyDataRow DemographyDataRow = tblTemp.NewDemographyDataRow();



                        DateTime BirthDate;
                        DateTime.TryParse(finalResult["BirthDate"].ToString(), out BirthDate);
                        DemographyDataRow.BirthDate = BirthDate;
                        int CityCode;
                        int.TryParse(finalResult["TownCode"].ToString(), out CityCode);
                        DemographyDataRow.CityCode = CityCode;
                        DateTime DeathDate;
                        DateTime.TryParse(finalResult["DeathDate"].ToString(), out DeathDate);
                        DemographyDataRow.DeathDate = DeathDate;
                        DemographyDataRow.EMail = "";// finalResult["BirthDate"].ToString();
                        DemographyDataRow.FatherName = finalResult["FatherName"].ToString();
                        DemographyDataRow.Fax = ""; //finalResult["Fax"].ToString();
                        DemographyDataRow.FaxArea = "";// finalResult["BirthDate"].ToString();

                        DemographyDataRow.FirstName = finalResult["FirstName"].ToString().Trim().Length > 0 ? finalResult["FirstName"].ToString() : "לא ידוע";
                        DateTime LastAccidentDate;
                        DateTime.TryParse(finalResult["AccidentDate"].ToString(), out LastAccidentDate);
                        DemographyDataRow.LastAccidentDate = LastAccidentDate;
                        DemographyDataRow.LastName = finalResult["LastName"].ToString();
                        string ClinicCodestring = finalResult["DistrictCode"].ToString() + finalResult["ClinicCode"].ToString();
                        int MainClinicCode;
                        int.TryParse(ClinicCodestring, out MainClinicCode);
                        DemographyDataRow.MainClinicCode = MainClinicCode;
                        DemographyDataRow.Phone1 = finalResult["TelephoneNo"].ToString();
                        if (finalResult["AreaCodeTelephone"].ToString().Trim().Length > 0)
                            DemographyDataRow.PhoneArea1 = finalResult["AreaCodeTelephone"].ToString().Trim().Length < 3 && !finalResult["AreaCodeTelephone"].ToString().Trim().Substring(0, 1).Equals("0") ? "0" + finalResult["AreaCodeTelephone"].ToString().Trim() : finalResult["AreaCodeTelephone"].ToString().Trim();
                        else
                            DemographyDataRow.PhoneArea1 = "";
                        DemographyDataRow.House = finalResult["HouseNo"].ToString();
                        switch (finalResult["Sex"].ToString())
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
                        DemographyDataRow.Street = finalResult["Street"] == null ? "" : finalResult["Street"].ToString();
                        int ZipCode;
                        //int.TryParse(finalResult["PostCode"].ToString(), out ZipCode); not exists in new WS 
                        DemographyDataRow.ZipCode = 0;// ZipCode;
                        long TZNumberNum;
                        long.TryParse(finalResult["PatientId"].ToString(), out TZNumberNum);
                        DemographyDataRow.TZNumber = TZNumberNum;
                        DemographyDataRow.SifratBikoret = GetTZCheck(TZNumberNum);// 0;//(byte)finalResult["BirthDate"].ToString();

                        DemographyDataRow.DoctorLicenseNumber = 0;//finalResult["DoctorCode"].ToString();
                        byte ZakautCode;
                        byte.TryParse(finalResult["EligibilityCode"].ToString(), out ZakautCode);
                        DemographyDataRow.ZakautCode = ZakautCode;
                        DemographyDataRow.ZakautSince = DateTime.MinValue;
                        int BirthCountry;
                        int.TryParse(finalResult["BirthCountryCode"].ToString(), out BirthCountry);
                        DemographyDataRow.BirthCountry = BirthCountry;
                        DateTime ImmigrationDate;
                        DateTime.TryParse(finalResult["ImmigrationDate"].ToString(), out ImmigrationDate);
                        DemographyDataRow.ImmigrationDate = ImmigrationDate;
                        int MahozCode;
                        int.TryParse(finalResult["DistrictCode"].ToString(), out MahozCode);
                        DemographyDataRow.MahozCode = MahozCode;
                        DemographyDataRow.ClinicExemption = 0;// (byte)finalResult["BirthDate"].ToString();
                        DemographyDataRow.DiscountPercent = 0;// finalResult.ClinicExemption > 0 ? 100 : 0;
                        DemographyDataRow.JobDoctor = 0;// finalResult["BirthDate"].ToString();
                        DemographyDataRow.PersonalType = 0;// (short)finalResult["BirthDate"].ToString();
                        DemographyDataRow.MainTZNumber = 0;// finalResult["BirthDate"].ToString();
                        DemographyDataRow.MotherName = finalResult["MotherName"].ToString();
                        DemographyDataRow.FatherID = 0;// finalResult["BirthDate"].ToString();
                        DemographyDataRow.MotherID = 0;// finalResult["BirthDate"].ToString();
                        DemographyDataRow.MobilePhone = finalResult["TelephoneNo2"].ToString().Trim().Length > 0 ? finalResult["AreaCodeTelephone2"].ToString().Trim() + "-" + finalResult["TelephoneNo2"].ToString() : "";
                        //finalResult["ClalitJoiningDate"].ToString() == "01/01/0001 00:00:00" ? Convert.ToDateTime("01/01/1800") : finalResult.ClalitJoiningDate;
                        try
                        {
                            DemographyDataRow.ClalitJoiningDate = finalResult["ClalitJoiningDate"] == null ? Convert.ToDateTime("01/01/1800") : Convert.ToDateTime(finalResult["ClalitJoiningDate"].ToString());
                        }
                        catch (Exception ex)
                        {
                            DemographyDataRow.ClalitJoiningDate = Convert.ToDateTime("01/01/1800");
                        }


                        try
                        {
                            DemographyDataRow.LastNamePrevious = finalResult["LastNamePrevious"] == null ? "" : finalResult["LastNamePrevious"].ToString();
                        }
                        catch (Exception ex)
                        {
                            DemographyDataRow.LastNamePrevious = "";
                        }

                        try
                        {
                            DemographyDataRow.PassportNo = finalResult["PassportNo"] == null ? "" : finalResult["PassportNo"].ToString();
                        }
                        catch (Exception ex)
                        {
                            DemographyDataRow.PassportNo = "";
                        }

                        try
                        {
                            DemographyDataRow.OfekConfident= finalResult["OfekConfident"] == null? 0 :Convert.ToInt32(finalResult["OfekConfident"].ToString());
                        }
                        catch (Exception ex)
                        {
                                DemographyDataRow.OfekConfident = 0;
                        }

                        #region Not In Use

                        //                <Results>
                        //            <PatientId>0000000707</PatientId>
                        //            <LastName>כהן                </LastName>
                        //            <FirstName>אילנה לאה      </FirstName>
                        //            <FatherName>ויקטור         </FatherName>
                        //            <MotherName>שרה            </MotherName>
                        //            <LastNamePrevious>הדידה פנר          </LastNamePrevious>
                        //            <PatientIdPrevious/>
                        //            <Sex>2</Sex>
                        //            <BirthDate>1945-02-05</BirthDate>
                        //            <DeathDate/>
                        //            <FamilyStatus/>
                        //            <NationalCode/>
                        //            <PersonalNo/>
                        //            <BirthCountryCode>240</BirthCountryCode>
                        //            <ImmigrationDate>1948</ImmigrationDate>
                        //            <FatherBirthCountry>240</FatherBirthCountry>
                        //            <MotherBirthCountry/>
                        //            <TownCode>8700</TownCode>
                        //            <Street>התחיה            </Street>
                        //            <HouseNo>   3</HouseNo>
                        //            <Entrance/>
                        //            <EntranceLetter/>
                        //            <AreaCodeTelephone> 09</AreaCodeTelephone>
                        //            <TelephoneNo>7485196</TelephoneNo>
                        //            <PostCode>43519</PostCode>
                        //            <InsuranceCode>0112</InsuranceCode>
                        //            <Eligible>כ</Eligible>
                        //            <EligibilityCode>01</EligibilityCode>
                        //            <DistrictCode>12</DistrictCode>
                        //            <ClinicCode>8915</ClinicCode>
                        //            <DoctorCode>001</DoctorCode>
                        //            <RecordVerificationCode>0</RecordVerificationCode>
                        //            <AccidentDate>2002-06-02</AccidentDate>
                        //            <AccidentCaseStatus>01</AccidentCaseStatus>
                        //            <ApartmentNo> 1</ApartmentNo>
                        //            <AreaCodeTelephone2>050</AreaCodeTelephone2>
                        //            <TelephoneNo2>6411040</TelephoneNo2>
                        //            <AreaCodeTelephone3/>
                        //            <TelephoneNo3/>
                        //</Results>
                        #endregion



                        // add ATD Demography Request to the log 06/04/2022
                        CacheManage objCasheManage = new CacheManage();
                        if (HttpContext.Current.Cache["global"] == null)
                            objCasheManage.GetGlobalParams();

                        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
                        vGlobals.RowFilter = "ParamCode='AllowDemogLog' and ParamValue='1'";
                        if (vGlobals.Count > 0)
                        {
                            try
                            {
                                blSysTablesGeneral objLog = new blSysTablesGeneral();
                                objLog.AddDemogRequestToLog(_UserDomain, _DemoUserName, 2, TZNumber, (int)DemographyDataRow.SifratBikoret);
                            }
                            catch
                            {


                            }
                        }

                        blRequests objblRequests = new blRequests();
                        objblRequests.AddPersonToDemographyData(DemographyDataRow);


                        return (DataRow)DemographyDataRow;
                    }
                    else
                    {
                        ErrorsMessage exMessage = new ErrorsMessage();
                        exMessage.Message = "No Exeption";
                        exMessage.LogId = logId;
                        exMessage.TechnicalMessage = "Error No records on call to WS ";
                        exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                        string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                        if (dsResult.Tables.IndexOf("Exception") > 0)
                            if (dsResult.Tables["Exception"].Rows.Count > 0)
                                // for error purpose with params 
                                Log4.ErrorFormat("ATDDemoInfo/GetPacientInformation no records on call to WS HospPatientInfoByIdService.asmx TZ:{0},MosadCode:{1},User:{2},ErrorCode:{3},ErrorDesc:{4}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain, dsResult.Tables["Exception"].Rows[0]["Code"].ToString(), dsResult.Tables["Exception"].Rows[0]["Description"].ToString());

                        return null;
                    }
                }
                else
                {
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error No records on call to WS ";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                    string strErrorMessage  = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                    if (dsResult.Tables.IndexOf("Exception") > 0)
                        if (dsResult.Tables["Exception"].Rows.Count > 0)
                            // for error purpose with params 
                            Log4.ErrorFormat("ATDDemoInfo/GetPacientInformation no records on call to WS HospPatientInfoByIdService.asmx TZ:{0},MosadCode:{1},User:{2},ErrorCode:{3},ErrorDesc:{4}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain, dsResult.Tables["Exception"].Rows[0]["Code"].ToString(), dsResult.Tables["Exception"].Rows[0]["Description"].ToString());


                    return null;
                }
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

                return null;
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

            return null;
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
        loggerMessage.ServiceCode = "";//yochevedst need to find it
        loggerMessage.ServiceUrl = PacientInfos.Url;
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
            exMessage.TechnicalMessage = "Error NO records on call to WS ";
            exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

        }

    }
    public byte GetTZCheck(long TZNumber)
    {

        long mishkal = 2, sum = 0, sumAll = 0, sumTotal;
        string TZstr = TZNumber.ToString();


        for (var i = TZstr.Length - 1; i >= 0; i--)
        {
            sum = int.Parse(TZstr.Substring(i, 1)) * mishkal;
            if (sum > 9)
                sum = 1 + (sum % 10);
            sumAll += sum;
            if (mishkal == 1)
                mishkal = 2;
            else
                mishkal = 1;
        }
        sumTotal = 10 - (sumAll % 10);
        if (sumTotal <= 9)
            return (byte)sumTotal;
        else
            return (byte)0;
    }

}

