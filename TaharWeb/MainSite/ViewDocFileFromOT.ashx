<%@ WebHandler Language="C#" Class="ViewDocFileFromOT" %>

using System;
using System.Web;
//using OTWebService=wsOTFilesUploadProd;
using OTWebService = wsOTFilesUpload;
using BLLibrary;
using System.Data;
using Tahar.Utilities.LoginManagment;

public class ViewDocFileFromOT : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{

    public void ProcessRequest(HttpContext context)
    {
        bool isSuccess = false;
        const string wsCode = "ViewDocFileFromOT";
        var method = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod();
        int logId = 0;
        if (isSessionValid(context))
        {

            if (HttpContext.Current.Cache["global"] == null)
            {
                CacheManage objCasheManage = new CacheManage();
                objCasheManage.GetGlobalParams();
            }

            DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
            vGlobals.RowFilter = "ParamCode='ApplicationUser' ";
            string ApplicationUserName = "";
            if (vGlobals.Count > 0)
            {
                ApplicationUserName = vGlobals[0]["ParamValue"].ToString();
            }
            // for debuging purpose with params 
            Log4.DebugFormat("ViewDocFileFromOT/ProcessRequest calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1},UserName:{2},MosadCode:{3}", context.Request["OT_GUID"], context.Request["FileName"], context.Session["UserDomain"].ToString() + "/" + context.Session["UserName"].ToString(), context.Session["UserMosad"].ToString());

            context.Response.ContentType = GeneralFunctions.GetResponseContentTypeByFileType(context.Request["FileName"]);

            context.Response.AppendHeader("Content-Disposition", "inline; filename=" + context.Request["FileName"]);
            OTWebService.HandleCsFilesClient myClient = new OTWebService.HandleCsFilesClient("BasicHttpBinding_IHandleCsFiles");  //new OTWebService.HandleCsFilesClient(Bind, wsAddress);   //

            OTWebService.DownloadResponse Response = new OTWebService.DownloadResponse();
            OTWebService.ClalitCategoryAttrs Request = new OTWebService.ClalitCategoryAttrs();
           
            long OT_GUIDID = 0;
            long.TryParse(context.Request["OT_GUID"], out OT_GUIDID);
            int TableCode = 0;
            int.TryParse(context.Request["Table"], out TableCode);
            int mosadRequest = 0;
            int.TryParse(context.Session["UserMosad"].ToString(), out mosadRequest);
            logId = new LogUtilityClass().LogBeforeWS(method, wsCode, myClient.Endpoint.ListenUri.ToString(), long.Parse("0"), mosadRequest, Request, context.Session["UserDomain"].ToString() + "/" + context.Session["UserName"].ToString());
            if (OT_GUIDID > 0){
                //check if file name belong to OT ID 
                if (isFileNameBelongsToOT_GUID(TableCode, context.Request["FileName"], OT_GUIDID))

                    try
                    {

                        Response = myClient.DownloadFileByOTNodeID(OT_GUIDID, ApplicationUserName);
                        //  Response = myClient.DownloadFileByOTNodeID(234400); for check only 
                        context.Response.BinaryWrite(Response.FileStream);  //context.Response.TransmitFile(@"C:\Projects\HTMLToPDFConvertAndSendToOT\OpenTextPDFFilesImport\LETTER_999999113_853_10000_6_2020-05-26T18.13.19.083.pdf");
                        isSuccess = true;
                        //new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
                    }
                    catch (Exception ex)
                    {
                        isSuccess = false;
                        var errorMessage = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId), ex, wsCode);
                        // for error purpose with params 
                        Log4.ErrorFormat("ViewDocFileFromOT/ProcessRequest calls to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1},UserName:{2},MosadCode:{3},ErrorMesage:{4}", context.Request["OT_GUID"], context.Request["FileName"], context.Session["UserDomain"].ToString() + "/" + context.Session["UserName"].ToString(), context.Session["UserMosad"].ToString(), ex.Message);

                    }
                else
                {
                    // for error purpose with params 
                    Log4.ErrorFormat("ViewDocFileFromOT/ProcessRequest  illegal call to filename vs OT_GUID Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1}", context.Request["OT_GUID"], context.Request["FileName"]);
                    var ErrorMessage = LogUtilityClass.LogNoRecords(logId, method, wsCode, "ClalitIntegrationWS/HandleCsFiles.svc");
                }

            }
        }
        else
        {
            var ErrorMessage = LogUtilityClass.LogNoRecords(logId, method, wsCode, "ClalitIntegrationWS/HandleCsFiles.svc");
            Log4.ErrorFormat("ViewDocFileFromOT/ProcessRequest  illegal call to Open Text WS ClalitIntegrationWS/HandleCsFiles.svc OT_GUIDID:{0},FileName:{1}", context.Request["OT_GUID"], context.Request["FileName"]);

        }
        if (!isSuccess)
        {

            context.Response.Write("שגיאה בהצגת קובץ מ OT/נסיון לא חוקי לשליפת הקובץ");
        }
        context.Response.End();
    }
    private bool isFileNameBelongsToOT_GUID(int TableCode, string FileName, long OT_GUID)
    {
        blOTProcess objOT = new blOTProcess();
        return objOT.isFileNameBelongsToOT_GUID(TableCode, FileName, OT_GUID);
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
    private bool isSessionValid(HttpContext context)
    {
        if (context.Session["UserFullName"] == null)
            return false;
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(context.Session.SessionID.ToString(), context.Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            return false;
        }
        return true;
    }

}