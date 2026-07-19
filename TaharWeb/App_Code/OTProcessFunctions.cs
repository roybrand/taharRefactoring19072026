using BLLibrary;
using EasyPDFLoader;
using EasyPDFPrinter;
using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Tahar.Utilities.LoginManagment;
//using OTWebService = wsOTFilesUploadProd;
using OTWebService = wsOTFilesUpload;

/// <summary>
/// Summary description for OTProcessFunctions
/// </summary>
public class OTProcessFunctions
{
    static int CurrentLogID, glbMosadCode;
    static string FilePath, OTUploadTargetPath, SystemName, glbDocTableName,glbUserFullName,ApplicationUserName;
    public OTProcessFunctions(string UserFullName,int MosadCode)
    {

        glbUserFullName = UserFullName;
        glbMosadCode = MosadCode;

        FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];
        OTUploadTargetPath = "";
        if (HttpContext.Current.Cache["global"] == null)
        {
            CacheManage objCasheManage = new CacheManage();
            objCasheManage.GetGlobalParams();
        }

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='SourcePDFDirectory'";

        if (vGlobals.Count > 0)
        {
           // FilePath = vGlobals[0]["ParamValue"].ToString(); 

        }
        vGlobals.RowFilter = "ParamCode='OTDocsTargetDirPath' ";

        if (vGlobals.Count > 0)
        {
            OTUploadTargetPath = vGlobals[0]["ParamValue"].ToString();
        }

        vGlobals.RowFilter = "ParamCode='SystemName' ";

        if (vGlobals.Count > 0)
        {
            SystemName = vGlobals[0]["ParamValue"].ToString();
        }

        vGlobals.RowFilter = "ParamCode='ApplicationUser' ";

        if (vGlobals.Count > 0)
        {
            ApplicationUserName = vGlobals[0]["ParamValue"].ToString();
        }
    }

    public void RunOTProcess(long DocRowID,string DocTableName)
    {

       
        blOTProcess objOT = new blOTProcess();
        DataSet dsResult = objOT.GetDocDataForPDFConverting(DocRowID, DocTableName);
        glbDocTableName = DocTableName;

        if (dsResult.Tables[0].Rows.Count > 0)
        {
            if (dsResult.Tables[0].Rows[0]["isHTMLConvert"].ToString().Equals("0"))
            {
                switch (DocTableName.ToLower())
                {
                    case "tbl_pdflist":
                        SendMedDocToOT(dsResult.Tables[0]);
                        break;
                    case "tbl_requestattachments":
                        SendAttachmentsToOT(dsResult.Tables[0]);
                        break;
                    case "fd_claimstoblattachments":
                        SendFDAttachmentsToOT(dsResult.Tables[0]);
                        break;
                    case "tbl_reportsendinglog":
                        SendFDAttachmentsToOT(dsResult.Tables[0]);
                        break;
                    default:
                        break;
                }
            }
                
            else
                CreatePDFFromHTMLandSendToOT(dsResult.Tables[0]);

        }
    }
    public void RunOTProcessPDFMedDoc(long DocRowID, long RequirementRowID)
    {

        blOTProcess objOT = new blOTProcess();
        DataSet dsResult = objOT.GetMedDocPDFToOT(DocRowID, RequirementRowID);

        if (dsResult.Tables[0].Rows.Count > 0)
        {
            SendMedDocToOT(dsResult.Tables[0]);
        }
    }
    private  void CreatePDFFromHTMLandSendToOT(DataTable tblDocsList)
    {
        string HTMLHeader = "<html><head>" +
                             "<link re =\"stylesheet\" href =\"StyleSheet.css\" type =\"text/css\" media =\"print\" />" +
                             "</head ><body style=\"margin:0px\"><br/>";
        string HTMLFooter = "<br/></body></html>";


        Loader oLoader = null;
        Printer oPrinter = null;
        PrintJob oPrintJob = null;

        try
        {
            // For ASP.NET, instead of getting the Printer object directly,
            // get it through the easyPDF SDK Loader object.
            Type type = Type.GetTypeFromProgID("easyPDF.Loader.7");
            oLoader = (Loader)Activator.CreateInstance(type);

            oPrinter = (Printer)oLoader.LoadObject("easyPDF.Printer.7");
            oPrintJob = oPrinter.PrintJob;
            oPrintJob.WebBrowserPreference = prnWebBrowserPreference.PRN_IE_EXTENDED_PRINT;

            PDFSetting oPDFSetting = oPrintJob.PDFSetting;

            oPDFSetting.ViewerPageLayout = prnViewerPageLayout.PRN_VIEWER_PAGE_LAYOUT_DEFAULT;
            oPDFSetting.ViewerPanel = prnViewerPanel.PRN_VIEWER_PANEL_NONE;
            oPDFSetting.ViewerPrintScaling = prnViewerPrintScaling.PRN_VIEWER_PRINT_SCALING_NONE;
            oPDFSetting.Security = false;


            foreach (DataRow DocRow in tblDocsList.Rows)
            {

                try
                {
                    StringBuilder sb = new StringBuilder();
                    StringWriter tw = new StringWriter(sb);

                    HtmlTextWriter hw = new HtmlTextWriter(tw);
                    string HTMLBODYwithoutURL = DocRow["HTMLBODY"].ToString().Replace("https://appcross.clalit.org.il/taharweb/SitePics/", "").Replace("../SitePics/", "").Trim();

                    hw.Write(HTMLHeader + HTMLBODYwithoutURL + HTMLFooter);

                    string FileNameHTML = DocRow["OTPDFFileName"].ToString().Trim();
                    string FileNamePDF = FileNameHTML + ".pdf";
                    FileNameHTML += ".htm";



                    File.WriteAllText(FilePath + FileNameHTML, sb.ToString(), Encoding.UTF8);

                    if (File.Exists(FilePath + FileNameHTML))
                    {                 // Convert to PDF.
                        oPrintJob.PrintOut(FilePath + FileNameHTML, FilePath + FileNamePDF);
                        File.Delete(FilePath + FileNameHTML);
                        File.Move(FilePath + FileNamePDF, OTUploadTargetPath + FileNamePDF);
                    }
                    SendingProccess(DocRow, OTUploadTargetPath, FileNamePDF);

                }
                catch (System.Runtime.InteropServices.COMException err)
                {

                }

            }
        }
        catch (System.Runtime.InteropServices.COMException err)
        {

        }

    }
    private static bool SendingProccess(DataRow CurrentDocRow, string FilePathToSend, string FileName)
    {
        // for debuging purpose with params 
        //  Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString()   ,  Session["UserMosad"].ToString()
        string ErrorMessage; //insert out param?

        Log4.DebugFormat("OTProcessFunctions/SendingProccess calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc Doc Table Name:{0},File Name:{1},UserName:{2},MosadCode:{3}", glbDocTableName, FilePathToSend + FileName,glbUserFullName , glbMosadCode);

        bool isSuccess = false;
        const string wsCode = "SendingOTProccess";
        var method = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod();

        long NewOTGUID = 0;
        //send to OT WService
        //if (File.Exists(FilePathToSend + FileName))
        //{ // todo  add log4net log 

            //System.ServiceModel.EndpointAddress wsAddress = new System.ServiceModel.EndpointAddress(ConfigurationManager.AppSettings["WSURL"]);
            //System.ServiceModel.BasicHttpsBinding Bind = new System.ServiceModel.BasicHttpsBinding(System.ServiceModel.BasicHttpsSecurityMode.Transport);
            //Bind.Security.Transport.ClientCredentialType = System.ServiceModel.HttpClientCredentialType.Certificate;

            OTWebService.HandleCsFilesClient myClient = new OTWebService.HandleCsFilesClient("BasicHttpBinding_IHandleCsFiles");  //new OTWebService.HandleCsFilesClient(Bind, wsAddress);   //

            OTWebService.UploadResponse Response = new OTWebService.UploadResponse();
            OTWebService.ClalitCategoryAttrs Request = new OTWebService.ClalitCategoryAttrs();

            Request.PatientID = CurrentDocRow["TZnumber"].ToString();
            Request.CheckDigit = int.Parse(CurrentDocRow["SifratBikoret"].ToString());
            Request.PatientFirstName = CurrentDocRow["FirstName"].ToString();
            Request.PatientLastName = CurrentDocRow["LastName"].ToString();
            Request.Discipline = CurrentDocRow["Discipline"].ToString();

            Request.ProfsnCode = CurrentDocRow["MedProfession"].ToString();
            Request.ClinicCode = int.Parse(CurrentDocRow["ClinicCode"].ToString());
            Request.ClinicName = CurrentDocRow["ClinicName"].ToString();

            Request.SystemName = SystemName;
            Request.SystemCode = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
            Request.DocTypeCode = CurrentDocRow["LetterTypeGroup"].ToString();

            Request.FileExGuid = CurrentDocRow["RequestNumber"].ToString();


            Request.RamatHisayonCode = CurrentDocRow["isProtected"].ToString();
            Request.DocCreateDate = DateTime.Parse(CurrentDocRow["FileCreateDate"].ToString());
            Request.TXT4 = "";
            int logId = new LogUtilityClass().LogBeforeWS(method, wsCode, myClient.Endpoint.ListenUri.ToString(), long.Parse(Request.PatientID), glbMosadCode, Request, glbUserFullName);

            try
            {
                string FilePathOTFormat = FilePathToSend;
              //  XmlSerializer xmlSerializer = new XmlSerializer(typeof(OTWebService.ClalitCategoryAttrs));
                // xmlSerializer.Serialize(new FileStream(FilePathOTFormat+"RequestOT"+DateTime.Now.ToString("ddmmyyyy_HHmmss")+".xml", FileMode.CreateNew), Request);

                
               Response = myClient.UploadFile(Request, FilePathOTFormat, FileName, ApplicationUserName);
                myClient.Close();

                if (Response.StatusCode == 0)  // success 
                {
                    NewOTGUID = Response.OpenTextID;
                    new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(Response));
                    // for get fiel from OT  -  use in TaharWEB 
                    //OTWebService.DownloadResponse ResponseDown = new OTWebService.DownloadResponse();
                    //  ResponseDown = myClient.DownloadFileByOTNodeID(NewOTGUID);
                    //  byte [] FileResult= ResponseDown.FileStream;
                    //  context.Response.OutputStream.Write(FileResult, 0, FileResult.Length);
                }
                else
                {
                    ErrorMessage = LogUtilityClass.LogNoRecords(logId, new StackTrace().GetFrame(0).GetMethod(), wsCode, "ClalitIntegrationWS/HandleCsFiles.svc");
                    Log4.ErrorFormat("OTProcessFunctions/SendingProccess calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc Doc Table Name:{0},File Name:{1},UserName:{2},MosadCode:{3},OT Error:{4}", glbDocTableName, FilePathToSend + FileName, glbUserFullName, glbMosadCode, Response.StatusCode.ToString()+" "+ Response.StatusMessage);

                }
            }
            catch (Exception ex)
            {
                NewOTGUID = 0;
                Log4.ErrorFormat("OTProcessFunctions/SendingProccess calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc Doc Table Name:{0},File Name:{1},UserName:{2},MosadCode:{3},Error:{4}", glbDocTableName, FilePathToSend + FileName, glbUserFullName, glbMosadCode,ex.Message);
                ErrorMessage = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId+555), ex, wsCode);
            }
        //}



        //check if proccess was success 
        if (NewOTGUID > 0)
        { // write to doc table 
            blOTProcess objOT = new blOTProcess();
            try
            {
                objOT.UpdateDocsPropsinDB(CurrentDocRow, FileName, NewOTGUID);
            }
            catch(Exception ex)
            {
                ErrorsMessage exMessage = new ErrorsMessage();

                exMessage.Message = exMessage.Message.ToString() + ex.Message.ToString();            
                exMessage.LogId = 20000;
                exMessage.TechnicalMessage = ex.InnerException != null ? ex.InnerException.Message : string.Empty;
                exMessage.Source = ex.Source;
                exMessage.TargetSite = ex.TargetSite != null ? ex.TargetSite.ToString() : string.Empty;
                exMessage.StackTrace = ex.StackTrace;

                LogUtilityClass Log = new LogUtilityClass();
                Log.InsertErrorLog(exMessage, ex, "20000");
            }
            if (File.Exists(FilePathToSend + FileName))
                File.Delete(FilePathToSend + FileName);
            isSuccess = true;
        }
        return isSuccess;
    }
    private static void SendAttachmentsToOT(DataTable tblDocsList)
    {
        string DirPath = ConfigurationManager.AppSettings["RequestAttachmentsDir"];
        foreach (DataRow DocRow in tblDocsList.Rows)
        {
            CurrentFileName = "";
            if (File.Exists(DirPath + DocRow["OTFileName"].ToString()))
            {
                FileInfo srcFile = new FileInfo(DirPath + DocRow["OTFileName"].ToString());
                // string OTFileName = Path.GetFileNameWithoutExtension(srcFile.FullName)+"_"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+ Path.GetExtension(srcFile.FullName);
                string OTFileName = DocRow["RequestID"].ToString() +"_"+DocRow["LetterTypeGroup"].ToString() +"_" + DocRow["RowID"].ToString() + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + Path.GetExtension(srcFile.FullName);
                File.Copy(srcFile.FullName, OTUploadTargetPath + OTFileName);
                bool isSuccess= SendingProccess(DocRow, OTUploadTargetPath, OTFileName);
                if (isSuccess)
                {
                    if (File.Exists(srcFile.FullName))
                        File.Delete(srcFile.FullName);
                }

            }
        }
    }
    private static void SendFDAttachmentsToOT(DataTable tblDocsList)
    {
        
        foreach (DataRow DocRow in tblDocsList.Rows)
        {
            CurrentFileName = "";
            if (File.Exists(DocRow["OTFileName"].ToString()))
            {
                FileInfo srcFile = new FileInfo(DocRow["OTFileName"].ToString());
                string OTFileName = DocRow["RequestID"].ToString() + "_" + DocRow["LetterTypeGroup"].ToString() + "_" + DocRow["RowID"].ToString() + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + Path.GetExtension(srcFile.FullName);
                File.Copy(srcFile.FullName, OTUploadTargetPath + OTFileName);
                bool isSuccess = SendingProccess(DocRow, OTUploadTargetPath, OTFileName);
                if (isSuccess)
                {
                    if (File.Exists(srcFile.FullName))
                        File.Delete(srcFile.FullName);
                }

            }
        }
    }
    static string CurrentFileName = "";
    static DataRow CurrentRow ;
    private static void SendMedDocToOT(DataTable tblDocsList)
    {
        
        foreach (DataRow DocRow in tblDocsList.Rows)
        {
            CurrentFileName = "";
            if (File.Exists(DocRow["OTFileName"].ToString()))
            {
                FileInfo srcFile= new FileInfo(DocRow["OTFileName"].ToString());
                File.Copy(srcFile.FullName, OTUploadTargetPath + srcFile.Name);
                CurrentFileName = srcFile.Name;
                CurrentRow = DocRow;
                ThreadPool.QueueUserWorkItem(new WaitCallback(SendingProccessAsync));
               
                
            }
        }
    }
    private static void SendingProccessAsync(object state)
    {
        if(CurrentFileName.Length>0)
            SendingProccess(CurrentRow, OTUploadTargetPath, CurrentFileName);

    }
    public byte[] GetFileBinaryFromOT(int TableCode,DataRow CurrentDocRow, string FileName, long OT_GUID)
    {
        byte[] FileContent = null;

        Log4.DebugFormat("OTProcessFunctions/GetFileBinaryFromOT calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc Doc Table Name:{0},File Name:{1},UserName:{2},MosadCode:{3}", CurrentDocRow["SourceTableName"].ToString(), FileName, glbUserFullName, glbMosadCode);


        OTWebService.HandleCsFilesClient myClient = new OTWebService.HandleCsFilesClient("BasicHttpBinding_IHandleCsFiles");  

        OTWebService.DownloadResponse Response = new OTWebService.DownloadResponse();
        OTWebService.ClalitCategoryAttrs Request = new OTWebService.ClalitCategoryAttrs();
        if (OT_GUID > 0)
        {
            //check if file name belong to OT ID 
            if (isFileNameBelongsToOT_GUID(TableCode, FileName, OT_GUID))

                try
                {
                    Response = myClient.DownloadFileByOTNodeID(OT_GUID, ApplicationUserName);
                    FileContent = Response.FileStream;
                    // write to doc table 
                    blOTProcess objOT = new blOTProcess();
                    objOT.UpdateDocsPropsinDB(CurrentDocRow, FileName, OT_GUID);



                }
                catch (Exception ex)
                {
                    // for error purpose with params 
                    Log4.ErrorFormat("OTProcessFunctions/GetFileBinaryFromOT calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1},UserName:{2},MosadCode:{3},ErrorMesage:{4}", OT_GUID, FileName, glbUserFullName, glbMosadCode, ex.Message);

                }
            else
            {
                // for error purpose with params 
                Log4.ErrorFormat("OTProcessFunctions/GetFileBinaryFromOT  illegal call to filename vs OT_GUID Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1}", OT_GUID, FileName);

            }

        }

        return FileContent;
    }
    private bool isFileNameBelongsToOT_GUID(int TableCode, string FileName, long OT_GUID)
    {
        blOTProcess objOT = new blOTProcess();
        return objOT.isFileNameBelongsToOT_GUID(TableCode, FileName, OT_GUID);
    }
}