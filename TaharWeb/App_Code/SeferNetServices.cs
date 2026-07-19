using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using ClinicOrDoctorSeferNet;
using System.Data;
using System.Configuration;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;
using Tahar.Utilities.LoginManagment;
using System.Diagnostics;
using System.Web.Script.Serialization;
//using ClinicOrDoctorDetails;


/// <summary>
/// Summary description for SeferNetServices
/// </summary>
public class SeferNetServices
{
	private string _DemoUserName ;
    private string _UserDomain;
    private string _UserPass;

    public SeferNetServices(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }

    public DataSet ClinicAndDoctorInfo(int Doctorlicense, int UnitCode,  int MosadCode, out string ErrorMessage)
    {
        // for debuging purpose with params 
        Log4.DebugFormat("SeferNetServices/ClinicAndDoctorInfo calls to WS ClinicOrDoctorDetailsService.asmx DoctorLicense:{0},UnitCode:{1},MosadCode:{2},User:{3}", Doctorlicense, UnitCode, MosadCode, _DemoUserName + "/" + _UserDomain);

        ErrorMessage = "";
        dsClinicsSeferNet ClinicsSeferNetDS = new dsClinicsSeferNet();

        ClinicAndOrDoctorDetailsResponse myResponse = new ClinicAndOrDoctorDetailsResponse();
        ClinicAndOrDoctorDetailsRequest DoctorRequest = new ClinicAndOrDoctorDetailsRequest();

        ClinicOrDoctorDetailsService myService = new ClinicOrDoctorDetailsService();

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;
        

        DoctorRequest.MessageInfo = new ClinicAndOrDoctorDetailsMessageInfo();
        DoctorRequest.MessageInfo.RequestDatetime = DateTime.Today;
        DoctorRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        DoctorRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        DoctorRequest.MessageInfo.ServingApplication = 645;// 358;
        DoctorRequest.MessageInfo.RequestingSite = (int)MosadCode;
        DoctorRequest.MessageInfo.ServingSite = 71;// (int)MosadCode;


        DoctorRequest.Parameters = new ClinicAndOrDoctorDetailsParameters();
        DoctorRequest.Parameters.DoctorIDSpecified = false;
        DoctorRequest.Parameters.OldClinicCodeSpecified=false;
        
        if (UnitCode == 0)
        {
            DoctorRequest.Parameters.DoctorLicenseNo = Doctorlicense;
            DoctorRequest.Parameters.DoctorLicenseNoSpecified = true;
            DoctorRequest.Parameters.ClinicCodeSpecified = false;
        }
        else
        {
            DoctorRequest.Parameters.ClinicCode = UnitCode;
            DoctorRequest.Parameters.DoctorLicenseNoSpecified = false;
            DoctorRequest.Parameters.ClinicCodeSpecified = true;
        }
        const string wsCode = "SeferNetWSError";
        int logId = new LogUtilityClass().LogBeforeWS(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod(), wsCode, myService.Url, 0, MosadCode, DoctorRequest, _DemoUserName + "/" + _UserDomain);
        try
        {
             myResponse = myService.ClinicDoctorDetailsQuery(DoctorRequest);
        }
        catch (Exception ex)
        {
            //SendMail objMail = new SendMail();
            //ErrorMessage = objMail.SendErrorMail(ex, "SeferNetWSError");
            //ErrorMessage = "קיימת בעיה בספר השירות . נא צור קשר עם מנהל המערכת";
            
            //ErrorMessage = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId), ex, wsCode);
        }
        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(ClinicAndOrDoctorDetailsRequest));
        //   xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\ClinicAndOrDoctor07032018.xml", FileMode.CreateNew), DoctorRequest);

        // temporary change becuase of critcial bug  07.03.2018
        if (myResponse.Results != null)
            if (myResponse.Results.Doctor == null)
                myResponse.Results = null;
            else if(myResponse.Results.Doctor.Professions==null)
                     myResponse.Results = null;


        if (myResponse.Results != null)
        {
            ClinicAndOrDoctorDetailsProfession[] AllProfessions = myResponse.Results.Doctor.Professions;


            if (AllProfessions != null)
            {
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));

                CacheManage objCasheManage = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCasheManage.GetUnits();

                DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);

                for (int i = 0; i < AllProfessions.Length; i++)
                {
                    ClinicAndOrDoctorDetailsDoctorProfessionsSite[] AllUnits = AllProfessions[0].Sites;

                    if (AllUnits != null)
                    {

                        for (int y = 0; y < AllUnits.Length; y++)
                        {
                            DataView vResult = new DataView(ClinicsSeferNetDS.Clinics);
                            int Mosad = 0;
                            string MosadName = "אין מידע";
                            string UnitName = "לא שייך לכללית";
                            string Phone = "";
                            int ClinicCode = 0;
                            vClinics.RowFilter = "UnitCode=" + AllUnits[y].ClinicCode;
                            if (vClinics.Count > 0)
                            {
                                Mosad = int.Parse(vClinics[0]["Mosad"].ToString());
                                MosadName = vClinics[0]["MosadName"].ToString();
                                UnitName = vClinics[0]["UnitDesc"].ToString();
                                ClinicCode = int.Parse(vClinics[0]["UnitCode"].ToString());
                                Phone = vClinics[0]["PhonePrefix1"].ToString();
                                Phone = Phone.Length > 0 ? Phone + '-' + vClinics[0]["Phone1"].ToString() : "";

                                vResult.RowFilter = "UnitCode=" + ClinicCode;
                                if (vResult.Count == 0)
                                {
                                    ClinicsSeferNetDS.Clinics.AddClinicsRow(ClinicCode, UnitName, Phone, vClinics[0]["FullFaxNumber"].ToString(), vClinics[0]["CityName"].ToString(), vClinics[0]["Address"].ToString());
                                }

                            }



                        }

                    }


                }


            }
            else
            {
                //ErrorMessage = LogUtilityClass.LogNoRecords(logId, new StackTrace().GetFrame(0).GetMethod(), wsCode, "ClinicOrDoctorDetailsService.asmx");
                Log4.ErrorFormat("SeferNetServices/ClinicAndDoctorInfo no records on call to WS ClinicOrDoctorDetailsService.asmx DoctorLicense:{0},UnitCode:{1},MosadCode:{2},User:{3}", Doctorlicense, UnitCode, MosadCode, _DemoUserName + "/" + _UserDomain);
            }

        }
        else
        {
            //ErrorMessage = LogUtilityClass.LogNoRecords(logId, new StackTrace().GetFrame(0).GetMethod(), wsCode, "ClinicOrDoctorDetailsService.asmx");
            Log4.ErrorFormat("SeferNetServices/ClinicAndDoctorInfo general error on call to WS ClinicOrDoctorDetailsService.asmx DoctorLicense:{0},UnitCode:{1},MosadCode:{2},User:{3}", Doctorlicense, UnitCode, MosadCode, _DemoUserName + "/" + _UserDomain);
        }
        return ClinicsSeferNetDS;
    }
}
