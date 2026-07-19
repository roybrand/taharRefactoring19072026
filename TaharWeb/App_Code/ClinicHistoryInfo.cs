using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using PatientClinicHistory;
using System.Data;
using System.Configuration;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;


/// <summary>
/// Summary description for ClinicHistoryInfo
/// </summary>
public class ClinicHistoryInfo
{
	private string _DemoUserName ;
    private string _UserDomain;
    private string _UserPass;

    public ClinicHistoryInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
    public DataSet GetPatientClinics(long TZNumber, int MosadCode,out int TotalClinics,out int ErrorCode)
    {
        ErrorCode = 0;
        dsPatientClinics PatientClinicsDS = new dsPatientClinics();
        
        PatientHistoryClinicsResponse myResponse = new PatientHistoryClinicsResponse();

        PatientHistoryClinicsRequest PacientRequest = new PatientHistoryClinicsRequest();
        PatientHistoryClinicsService myService = new PatientHistoryClinicsService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true; 
      

        PacientRequest.MessageInfo = new PatientHistoryClinicsMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 358;
        PacientRequest.MessageInfo.RequestingSite =  (int)MosadCode;
        PacientRequest.MessageInfo.ServingSite = (int)MosadCode;
        PacientRequest.Parameters = new PatientHistoryClinicsParameters();
        PacientRequest.Parameters.PatientID = TZNumber;
        PacientRequest.Parameters.CardType = 0;
        TotalClinics = 0;
        myResponse = myService.PatientHistoryClinicsQuery(PacientRequest);
        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(PatientHistoryClinicsRequest));
       // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientHistory19112015.xml", FileMode.CreateNew), PacientRequest);


        if (myResponse.Results != null)
        {

            PatientHistoryClinicsResults AllVisits = myResponse.Results;
            TotalClinics = AllVisits.Switches.SwitchesAmount;
            PatientHistoryClinicsSwitches Switches = AllVisits.Switches;

            if (Switches.Switche != null)
            {

                CacheManage objCasheManage = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCasheManage.GetUnits();

                DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);


                for (int i = 0; i < Switches.Switche.Length; i++)
                {

                    int Mosad = 0;
                    string MosadName = "אין מידע";
                    string UnitName = "לא שייך לכללית";
                    int ClinicCode = 0;
                    string DoctorName = "לא ידוע";
                    int DoctorCode = 0;
                    if (Switches.Switche[i].ClinicCode > 0)
                    {

                        vClinics.RowFilter = "OldSimul=" + Switches.Switche[i].ClinicCode;
                        if (vClinics.Count > 0)
                        {
                            Mosad = int.Parse(vClinics[0]["Mosad"].ToString());
                            MosadName = vClinics[0]["MosadName"].ToString();
                            UnitName = vClinics[0]["UnitDesc"].ToString();
                            ClinicCode = int.Parse(vClinics[0]["UnitCode"].ToString());
                            DoctorCode = Switches.Switche[i].JobCode;
                            DoctorName = Switches.Switche[i].JobName;

                        }
                    }


                    PatientClinicsDS.PatientClinics.AddPatientClinicsRow(ClinicCode, UnitName, Switches.Switche[i].ClinicJoinDate, Switches.Switche[i].ClinicJoinDate, Mosad, MosadName, DoctorCode, DoctorName);
                }
            }

        }
        else
        {
            if (myResponse.StatusCode > 0)
                ErrorCode = myResponse.StatusCode;
        }
        return PatientClinicsDS;
    }

  
  
}