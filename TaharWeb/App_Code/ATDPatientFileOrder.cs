using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using OrderPatientFilesFromArchive;
using System.Data;
using System.Configuration;
using BLLibrary;
using System.Net;
using System.Xml.Serialization;
using System.IO;
using System.Threading.Tasks;


/// <summary>
/// Summary description for ATDPatientFileOrder
/// </summary>
public class ATDPatientFileOrder
{

    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;

    public ATDPatientFileOrder(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    public string SendPatientFilesOrder(DataRow rowPatient, int MosadCode, DataTable FilesList, string[] UnitsList, string Sender)
    {


        PatientFileFromArchiveResponse myResponse = new PatientFileFromArchiveResponse();

        PatientFileFromArchiveRequest PacientRequest = new PatientFileFromArchiveRequest();
        PatientFileFromArchiveService myService = new PatientFileFromArchiveService();

        if (HttpContext.Current.Cache["wsurls"] == null)
            objCache.GetWSUrls();

        DataRow[] URLRow = ((DataTable)HttpContext.Current.Cache["wsurls"]).Select("WSType='atdorder' and MosadDemogCode=" + MosadCode);
        if (URLRow.Length > 0)
            myService.Url = URLRow[0]["WSURL"].ToString();

        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(_DemoUserName, _UserPass, _UserDomain);
            myService.Credentials = credentials;
        }
        else
            myService.UseDefaultCredentials = true;


        PacientRequest.MessageInfo = new PatientFileFromArchiveMessageInfo();
        PacientRequest.MessageInfo.RequestDatetime = DateTime.Today;
        PacientRequest.MessageInfo.RequestID = Guid.NewGuid().ToString();
        PacientRequest.MessageInfo.RequestingApplication = 424; // int.Parse(ConfigurationManager.AppSettings["FileLocationAppCode"]);    ?   
        PacientRequest.MessageInfo.ServingApplication = 24;
        PacientRequest.MessageInfo.RequestingSite = (int)MosadCode;
        PacientRequest.MessageInfo.ServingSite = (int)MosadCode;
        PacientRequest.MessageInfo.UnitCode = int.Parse(ConfigurationManager.AppSettings["UnitATCCode"]);
        PacientRequest.MessageInfo.ApplicationAccessCode = "tahar";
        PacientRequest.Parameters = new PatientFileFromArchiveParameters();
        PacientRequest.Parameters.PatientID = long.Parse(rowPatient["TZNumber"].ToString());
        PacientRequest.Parameters.LastName = rowPatient["LastName"].ToString();
        PacientRequest.Parameters.FirstName = rowPatient["FirstName"].ToString();
        PacientRequest.Parameters.FatherName = rowPatient["FatherName"].ToString();
        PacientRequest.Parameters.BirthDate = DateTime.Parse(rowPatient["BirthDate"].ToString());
        PacientRequest.Parameters.Gender = rowPatient["Sex"].ToString();
        PacientRequest.Parameters.FreeText = Sender;
        PacientRequest.Parameters.ReasonCode = 20;
        PacientRequest.Parameters.MessageSerialNo = DateTime.Today.ToString("yyyyMMdd") + "T" + DateTime.Now.ToString("HHmmss");
        // add mosad virtual name to location here 
        //
        //
        PacientRequest.Parameters.Location = "TestAdmissionServer";

        if (HttpContext.Current.Cache["mosdot"] == null)
            objCache.GetMosdot();

        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
        vMosdot.RowFilter = "MosadDemogCode=" + MosadCode;
        if (vMosdot.Count > 0)
        {
            if (vMosdot[0]["WSMosadName"].ToString().Trim().Length > 0)
            {
                PacientRequest.Parameters.Location = vMosdot[0]["WSMosadName"].ToString().Trim();
            }
            if (UnitsList.Length > 0)
            {
                //DataView vUnits = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                //vUnits.RowFilter = "UnitCode=71500"; // +UnitsList[0];
                //if(vUnits.Count>0)
                PacientRequest.Parameters.RequestingUnitCode = 71500;// int.Parse(vUnits[0]["OldSimul"].ToString());
            }
            else
                PacientRequest.Parameters.RequestingUnitCode = 71500;    // default value

        }
        else
        {

            PacientRequest.Parameters.RequestingUnitCode = 71500;    // default value
        }


        PatientFileFromArchivePortfolios objFiles = new PatientFileFromArchivePortfolios();
        objFiles.Portfolio = new PatientFileFromArchivePortfolio[FilesList.Rows.Count];

        for (int i = 0; i < objFiles.Portfolio.Length; i++)
        {
            objFiles.Portfolio[i] = new PatientFileFromArchivePortfolio();
            objFiles.Portfolio[i].ArchiveCode = int.Parse(FilesList.Rows[i]["ArchiveCode"].ToString());
            objFiles.Portfolio[i].ArchiveSiteCode = int.Parse(FilesList.Rows[i]["SiteCode"].ToString());
            objFiles.Portfolio[i].ArchiveSiteCodeSpecified = true;
            objFiles.Portfolio[i].LineID = i + 1;
            objFiles.Portfolio[i].PortfolioRequestID = i.ToString();
            objFiles.Portfolio[i].PortfolioType = int.Parse(FilesList.Rows[i]["FileType"].ToString());
        }

        objFiles.LinesAmount = FilesList.Rows.Count;
        PacientRequest.Parameters.Portfolios = objFiles;

        //   XmlSerializer xmlSerializer = new XmlSerializer(typeof(PatientFileFromArchiveRequest));
        // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PatientFileFromArchiveRequest270813.xml", FileMode.CreateNew), PacientRequest);



        //PacientRequest.Parameters.Portfolios = objFiles;
        myResponse = myService.PatientFileFromArchiveQuery(PacientRequest);
        if (myResponse.Results == null)
        {
            return myResponse.StatusDescription;
        }

        return "";
    }

}
