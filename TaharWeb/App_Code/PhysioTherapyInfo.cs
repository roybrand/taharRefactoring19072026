using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PhysioTherapyNew;
using System.Data;
using System.Net;
using System.Configuration;
using BLLibrary;
using DALLibrary.DataSets;
using System.Xml.Serialization;
using System.IO;
using Tahar.Utilities.LoginManagment;
using System.Diagnostics;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for PhysioTherapyInfo
/// </summary>
public class PhysioTherapyInfo
{
	private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    public PhysioTherapyInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
    public DataSet GetPatientPhysioTherapyInfo(long TZNumber, DateTime FromDate, DateTime ToDate, int MosadCode, out string OtherMosdotList, int MosadSAP, bool isLogical , DataView vMosdotLogic, out string ErrorMessage)
    {
         ErrorMessage = "";
        const string wsCode = "PhysioVisitsWSError";

        Log4.DebugFormat("PhysioTherapyInfo/GetPatientPhysioTherapyInfo calls to WS PhysiotherapyService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},User:{4}", TZNumber, FromDate, ToDate, MosadCode, _DemoUserName + "/" + _UserDomain);


        dsPhysioTherapy PhysioTherapyDS = new dsPhysioTherapy();
      
        PhysiotherapyQueryResponsePhysioTherapyResponse myResponse = new PhysiotherapyQueryResponsePhysioTherapyResponse();
   
        PhysiotherapyQueryPhysioTherapyRequest PacientRequest = new PhysiotherapyQueryPhysioTherapyRequest();
        PhysiotherapyService myService = new PhysiotherapyService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true; 
      
        PacientRequest.MessageInfo = new PhysioTherapyMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = uint.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 52; // 358;
        PacientRequest.MessageInfo.RequestingSite = (uint)71; //(uint)MosadCode;
        PacientRequest.MessageInfo.ServingSite = (uint)71;  //(uint)MosadCode;
        PacientRequest.Parameters = new PhysioTherapyParameters();
        PacientRequest.Parameters.CustomerId = TZNumber;
        // PacientRequest.Parameters.EncounterCategoryCode = 21;
        PacientRequest.Parameters.StartDate = FromDate;
        PacientRequest.Parameters.EndDate = ToDate;
        PacientRequest.Parameters.EndDateSpecified = true;
        PacientRequest.Parameters.ProfessionCodeSpecified = false;

        PacientRequest.Parameters.ServiceList = new PhysioTherapyService[1];
        PacientRequest.Parameters.ServiceList[0] = new PhysioTherapyService();


        // PhysioTherapyService myServiceItem =new PhysioTherapyService();
        // myServiceItem.ServiceCode = 80072;


        // PacientRequest.Parameters.ServiceList[0] = myServiceItem;   //for example only 
        // XmlSerializer xmlSerializer = new XmlSerializer(typeof(PhysiotherapyQueryPhysioTherapyRequest));
        //xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientFilePhizio"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);

        // run WS  and send error message if service was crashed
        // 
        int logId = new LogUtilityClass().LogBeforeWS(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod(), wsCode, myService.Url, 0, MosadCode, PacientRequest, _DemoUserName + "/" + _UserDomain);

        try
        {
            myResponse = myService.PhysiotherapyQuery(PacientRequest);
        }
        catch (Exception ex)
        {
            ErrorMessage = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId), ex, wsCode);
            //SendMail objMail = new SendMail();
            //ErrorMessage = objMail.SendErrorMail(ex, "PhysioVisitsWSError");
        }

        
        
        OtherMosdotList = "";
        if (myResponse.Results != null)
        {
            new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["units"] == null)
                objCasheManage.GetUnits();

            DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);

            PhysioTherapyResult[] AllVisits = myResponse.Results;
            int Mosad = 0;
            string MosadName = "אין מידע";
            string SugMirpaaMikumFileGroup = "";

            for (int i = 0; i < AllVisits.Length; i++)
            {
                if (AllVisits[i].InstituteCode == 52650)
                { }
                DataView vResult = new DataView(PhysioTherapyDS.PhysioTherapy);
                vResult.RowFilter = "UnitCode=" + AllVisits[i].InstituteCode;
                
                    if (vResult.Count == 0)
                    {
                        
                        vClinics.RowFilter = "UnitCode=" + AllVisits[i].InstituteCode;
                        if (vClinics.Count > 0)
                        {
                            Mosad = int.Parse(vClinics[0]["Mosad"].ToString());
                            MosadName = vClinics[0]["MosadName"].ToString();
                            SugMirpaaMikumFileGroup = vClinics[0]["MikumFileGroupDesc"].ToString();
                        }
                        else
                        {
                            Mosad = 0;
                            MosadName = "אין מידע";
                            SugMirpaaMikumFileGroup = "";
                        }
                        if (Mosad == MosadSAP && !isLogical)
                        {
                            string UnitName = AllVisits[i].InstituteName.Trim().Length > 0 ? AllVisits[i].InstituteName : "יחידה לא ידועה";
                            PhysioTherapyDS.PhysioTherapy.AddPhysioTherapyRow(PhysioTherapyDS.PhysioTherapy.Rows.Count + 1, AllVisits[i].InstituteCode, UnitName, AllVisits[i].VisitDate, Mosad, MosadName, false, SugMirpaaMikumFileGroup);
                        }
                        else if (isLogical)
                        {
                            vMosdotLogic.RowFilter = "LogicalMosad=" + MosadSAP + " and Mosad=" + Mosad;
                            if (vMosdotLogic.Count > 0)
                            {
                                string UnitName = AllVisits[i].InstituteName.Trim().Length > 0 ? AllVisits[i].InstituteName : "יחידה לא ידועה";
                                PhysioTherapyDS.PhysioTherapy.AddPhysioTherapyRow(PhysioTherapyDS.PhysioTherapy.Rows.Count + 1, AllVisits[i].InstituteCode, UnitName, AllVisits[i].VisitDate, Mosad, MosadName, false, SugMirpaaMikumFileGroup);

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

                    DataView vResultVisits = new DataView(PhysioTherapyDS.PhysioVisits);
                    vResultVisits.RowFilter = "UnitCode=" + AllVisits[i].InstituteCode + " and EntranceDate='" + AllVisits[i].VisitDate.ToString("dd/MM/yyyy") + "'";
                    if (vResultVisits.Count == 0 && (Mosad == MosadSAP || isLogical))
                    {
                        if (vResult.Count > 0)
                            PhysioTherapyDS.PhysioVisits.AddPhysioVisitsRow(int.Parse(vResult[0]["VisitNumber"].ToString()), AllVisits[i].InstituteCode, AllVisits[i].VisitDate);
                    }
            }
          
        }
        else
        {
            Log4.ErrorFormat("PhysioTherapyInfo/GetPatientPhysioTherapyInfo general error on call to WS PatientCommunityVisitsService.asmx TZ:{0},FromDate:{1},ToDate:{2},MosadCode:{3},User:{4}", TZNumber, FromDate, ToDate, MosadCode, _DemoUserName + "/" + _UserDomain);
            ErrorMessage = LogUtilityClass.LogNoRecords(logId, new StackTrace().GetFrame(0).GetMethod(), wsCode, "ClinicOrDoctorDetailsService");
        }
            
        return PhysioTherapyDS;
    }
}