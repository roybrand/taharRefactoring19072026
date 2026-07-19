using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Net;
using System.Web.Security;
using RentgenService;
using System.Data;
using System.Configuration;
using System.Xml.Serialization;
using System.IO;
using DALLibrary.DataSets;



/// <summary>
/// Summary description for RentgenVisitsInfo
/// </summary>
public class RentgenVisitsInfo
{
	
    private string _DemoUserName ;
    private string _UserDomain;
    private string _UserPass;

    public RentgenVisitsInfo(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
    }
    public DataSet GetPatientVisits(long TZNumber, int MosadCode, DateTime FromDate, out string OtherMosdotList, out string OtherUnits, bool isLogical, DataView vMosdotLogic, int GeneralMosad)
    {
        dsPatientRentgenInstitutes PatientRentgenInstituteDS = new dsPatientRentgenInstitutes();                

        ClalitOnLineResponse myResponse = new ClalitOnLineResponse();

        ClalitOnLine1 PatientRequest = new ClalitOnLine1();
        RentgenService.RentgenService myService = new RentgenService.RentgenService();
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;



        PatientRequest.Main = new RentgenMain1();
        PatientRequest.Main.Sub = new RentgenSub1();
        PatientRequest.Main.Sub.MessageInfo = new RentgenMessageInfo1();        
        PatientRequest.Main.Sub.MessageInfo.MessageId = Guid.NewGuid().ToString();
        PatientRequest.Main.Sub.MessageInfo.DateSent = DateTime.Today;
        PatientRequest.Main.Sub.MessageInfo.Application = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        //PatientRequest.Main.Sub.MessageInfo.ApplicationDestinationSpecified = false;
        PatientRequest.Main.Sub.MessageInfo.InstituteCode = MosadCode;
        //PatientRequest.Main.Sub.MessageInfo.InstituteCodeDestinationSpecified = false; 
        PatientRequest.Main.Parameters = new RentgenParameters1();
        PatientRequest.Main.Parameters.FromProcedureDate = FromDate == DateTime.MinValue ? DateTime.Today.AddYears(-5) : FromDate;
        PatientRequest.Main.Parameters.FromProcedureDateSpecified = true;        
        PatientRequest.Main.Parameters.PatientId = TZNumber;
        PatientRequest.Main.Parameters.PatientIdSpecified = true;
        PatientRequest.Main.Parameters.PatientIdTypeId = 1;
        PatientRequest.Main.Parameters.PatientIdTypeIdSpecified = true;
        //PatientRequest.Main.Parameters.SenderInstituteCode = MosadCode.ToString();        
        //PatientRequest.Main.Parameters.SenderUnitCode = "100001";        
        PatientRequest.Main.Parameters.MaxElements = 200;
        PatientRequest.Main.Parameters.MaxElementsSpecified = true;


        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(ClalitOnLine1));
        //xmlSerializer.Serialize(new FileStream(@"C:\VSProjects2010\TiudRafuiNew\TaharWeb\RequestsAttachments\Rentgen20140811.xml", FileMode.CreateNew), PatientRequest);

        myResponse = myService.RentgenList(PatientRequest);
        OtherMosdotList = "";
        OtherUnits = "";

        if (myResponse.Main.Results != null)
        {
            dsPatientRentgenInstitutes.PatientRentgenInstitutesDataTable tblTemp = new dsPatientRentgenInstitutes.PatientRentgenInstitutesDataTable();                        
            RentgenResult[] PatientVisits = myResponse.Main.Results;
            if (PatientVisits != null)
            {
                CacheManage objCasheManage = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCasheManage.GetUnits();


                DataView vRentgenInstitutes = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                if (HttpContext.Current.Cache["mosdot"] == null)
                    objCasheManage.GetMosdot();
                DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
                blSysTablesGeneral objGeneral = new blSysTablesGeneral();                
                int RowID = -1;

                for (int i = 0; i < PatientVisits.Length; i++)
                {
                    long ProcedureID = PatientVisits[i].ProcedureID;
                    DateTime VisitDate = PatientVisits[i].ProcedureDate;
                    int Unit = int.Parse(PatientVisits[i].PerformsUnit.Code == "" ? "0" : PatientVisits[i].PerformsUnit.Code);
                    string UnitName = PatientVisits[i].PerformsUnit.Name;
                    vRentgenInstitutes.RowFilter = "UnitCode=" + Unit;
                    int Mosad = vRentgenInstitutes.Count > 0 ? int.Parse(vRentgenInstitutes[0]["Mosad"].ToString()) : 0;
                    string MosadName = vRentgenInstitutes.Count > 0 ? vRentgenInstitutes[0]["MosadName"].ToString() : "";
                    int IsDeleted = PatientVisits[i].IsDeleted;
                    int ReliabilityTypeID = PatientVisits[i].ReliabilityTypeID;

                    RentgenEvent[] PatientVisitEvents = PatientVisits[i].Events;

                    if (IsDeleted != 1 && (ReliabilityTypeID == 1 || ReliabilityTypeID == 2))
                    {
                        DataRow[] Result = tblTemp.Select("UnitCode=" + Unit);
                                            
                        if (Result.Length == 0)
                        {
                            RowID++;
                            tblTemp.AddPatientRentgenInstitutesRow(RowID,Unit,UnitName,Mosad,MosadName);                                                            
                        }

                        if (Mosad == MosadCode || isLogical)
                        {
                            int CurrentRow = Result.Length == 0 ? RowID : int.Parse(Result[0]["RowNumber"].ToString());
                            PatientRentgenInstituteDS.RentgenInstituteVisits.AddRentgenInstituteVisitsRow(CurrentRow, ProcedureID, VisitDate, 0, 0);

                            if(PatientVisitEvents.Length > 0)
                            {
                                for (int j = 0; j < PatientVisitEvents.Length; j++)
                                {
                                    int EventTypeCode = PatientVisitEvents[j].EventTypeCode;
                                    string EventTypeName = PatientVisitEvents[j].EventTypeName;
                                    PatientRentgenInstituteDS.RentgenVisitEvents.AddRentgenVisitEventsRow(ProcedureID, EventTypeCode, EventTypeName);
                                }
                            }                                                        
                        }                    
                    }
                }

                vRentgenInstitutes.RowFilter = "";
                RowID = -1;
                foreach (dsPatientRentgenInstitutes.PatientRentgenInstitutesRow myRow in tblTemp.Rows)
                {
                    int Mosad = 0;
                    string MosadName = "אין מידע";
                    string UnitName = "יחידה לא ידועה";                    
                    //if (myRow.Mosad == 0) // error in WS  with unit code
                        vRentgenInstitutes.RowFilter = "UnitCode=" + myRow.UnitCode;
                    //else
                       // vRentgenInstitutes.RowFilter = "OldSimul=" + myRow.UnitCode;
                    int RentgenInstituteCode = 0;                    

                    if (vRentgenInstitutes.Count > 0)
                    {

                        Mosad = int.Parse(vRentgenInstitutes[0]["Mosad"].ToString());

                        vMosdot.RowFilter = "Mosad=" + Mosad;     // error in WS    with unit code
                        if (vRentgenInstitutes.Count > 0)
                        {
                            myRow.Mosad = int.Parse(vMosdot[0]["Mosad"].ToString());
                        }

                        MosadName = vRentgenInstitutes[0]["MosadName"].ToString();
                        UnitName = vRentgenInstitutes[0]["UnitDesc"].ToString();
                        RentgenInstituteCode = int.Parse(vRentgenInstitutes[0]["UnitCode"].ToString());                                                
                        

                        if (myRow.Mosad == MosadCode && !isLogical)
                        {                            
                            PatientRentgenInstituteDS.PatientRentgenInstitutes.AddPatientRentgenInstitutesRow(myRow.RowNumber, RentgenInstituteCode, UnitName, Mosad, MosadName);                                                        
                        }
                        else if (isLogical)
                        {
                            //vMosdotLogic.RowFilter = "LogicalMosad=" + GeneralMosad + " and Mosad=" + Mosad;
                            if (vMosdotLogic.Count > 0)
                            {                            
                                PatientRentgenInstituteDS.PatientRentgenInstitutes.AddPatientRentgenInstitutesRow(myRow.RowNumber, RentgenInstituteCode, UnitName, Mosad, MosadName);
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
        }

        return PatientRentgenInstituteDS;        
    }
}
