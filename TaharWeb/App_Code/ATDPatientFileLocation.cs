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
using ATDPatientFileLocationService;
using System.Xml.Serialization;
using System.IO;

/// <summary>
/// Summary description for ATDPatientFileLocation
/// </summary>
public class ATDPatientFileLocation
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;
    public ATDPatientFileLocation(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    public DataTable GetPatientFileLocation(DataRow rowPatient, int MosadCode,int FileType,int ArchiveCode,out string OtherArchives,int SiteFileType,out string WrongAnswer)
    {
        WrongAnswer = "";
        dsPatientFileLocation.FileLocationsDataTable tblTemp = new dsPatientFileLocation.FileLocationsDataTable();
        ATDPatientFileLocationResponse myResponse = new ATDPatientFileLocationResponse();
        ATDPatientFileLocationRequest PacientRequest = new ATDPatientFileLocationRequest();
        ATDPatientFileLocationService.ATDPatientFileLocationService myService = new ATDPatientFileLocationService.ATDPatientFileLocationService();

        if (HttpContext.Current.Cache["wsurls"] == null)
            new CacheManage().GetWSUrls();

        DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='atdlocation' and MosadDemogCode="+MosadCode);
        if (URLRow.Length > 0)
            myService.Url = URLRow[0]["WSURL"].ToString();

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true; 
      

        PacientRequest.MessageInfo = new ATDPatientFileLocationMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestingApplication = uint.Parse(ConfigurationManager.AppSettings["FileLocationAppCode"]);
        PacientRequest.MessageInfo.ServingApplication = 358;
        PacientRequest.MessageInfo.RequestingSite = (uint)MosadCode;
        PacientRequest.MessageInfo.UserCode = "tahar"; // ConfigurationManager.AppSettings["ATDUser"];
        PacientRequest.MessageInfo.UnitCode = int.Parse(ConfigurationManager.AppSettings["UnitATCCode"]);
        
        PacientRequest.Parameters = new ATDPatientFileLocationParameters();
        PacientRequest.Parameters.PatientId = long.Parse(rowPatient["TZNumber"].ToString());
        PacientRequest.Parameters.LastName = rowPatient["LastName"].ToString();
        PacientRequest.Parameters.FirstName = rowPatient["FirstName"].ToString();
        PacientRequest.Parameters.FatherName = rowPatient["FatherName"].ToString();
        PacientRequest.Parameters.BirthDate = DateTime.Parse(rowPatient["BirthDate"].ToString()) == DateTime.Parse("01/01/1900") ? DateTime.MinValue : DateTime.Parse(rowPatient["BirthDate"].ToString());
        PacientRequest.Parameters.Sex = rowPatient["Sex"].ToString();
        PacientRequest.Parameters.ArchiveCode = ArchiveCode;
        PacientRequest.Parameters.FileType = FileType;

        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(ATDPatientFileLocationRequest));
        //xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\ATDPatientFileLocation.xml", FileMode.CreateNew), PacientRequest);
        if (HttpContext.Current.Cache["hosparchives"] == null)
            objCache.UpdateHospArchives();

        DataTable tblArchives = (DataTable)HttpContext.Current.Cache["hosparchives"];
        OtherArchives = "";

        myResponse = myService.ATDPatientFileLocationQuery(PacientRequest);
        if (myResponse.Results != null)
        {
            ATDPatientFileLocationResult[] AllResults = myResponse.Results.Result;
            if (AllResults != null)
            {

                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataView vFileTypes = new DataView(objblSysTablesGeneral.GetFileTypesForArchive().Tables[0]);
                for (int i = 0; i < AllResults.Length; i++)
                {
                    DataRow[] tmpRows = tblArchives.Select("ArchiveCode=" + AllResults[i].ArchiveCode); // + " and SiteCode=" + AllResults[i].SiteCode);
                    if (tmpRows.Length > 0)
                    {
                        if (int.Parse(tmpRows[0]["FileType"].ToString()) == SiteFileType)
                        {
                            vFileTypes.RowFilter = "FileType=" + AllResults[i].FileType;
                            string FileTypeDesc = vFileTypes.Count > 0 ? vFileTypes[0]["FileTypeDesc"].ToString() : "לא ידוע";
                            tblTemp.AddFileLocationsRow(AllResults[i].ArchiveCode, AllResults[i].ArchiveDesc, AllResults[i].FileType, FileTypeDesc,
                                                            AllResults[i].LocationCode, AllResults[i].LocationDesc, AllResults[i].ReasonFileNotInPlaceCode,
                                                            AllResults[i].ReasonFileNotInPlaceDesc, AllResults[i].SiteCode, AllResults[i].SiteDesc, false);
                        }
                        else
                            OtherArchives += OtherArchives.Length > 0 ? ", " + AllResults[i].ArchiveCode.ToString().Trim() + " " + AllResults[i].ArchiveDesc.ToString().Trim() : AllResults[i].ArchiveCode.ToString().Trim() + " " + AllResults[i].ArchiveDesc.ToString().Trim();
                    }
                    else
                    {
                        OtherArchives += OtherArchives.Length > 0 ? ", " + AllResults[i].ArchiveCode.ToString().Trim() + " " + AllResults[i].ArchiveDesc.ToString().Trim() : AllResults[i].ArchiveCode.ToString().Trim() + " " + AllResults[i].ArchiveDesc.ToString().Trim();
                    }
                }

            }
        }
        else
        {
            if (myResponse.StatusCode == 3)
            {
                WrongAnswer = "קיימת בעיה באימות נתונים. יש לפנות לצוות הפיתוח";
            }
        }
        return tblTemp;
    }
}
