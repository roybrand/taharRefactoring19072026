
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;
using DALLibrary.DataSets;
using System.IO;
using Tahar.Utilities.LoginManagment;
using HandShakeLib_net48;
using System.IO.Ports;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Web.Services.Description;
using System.Windows.Interop;
using System.Web.Helpers;
using Infrastructure.Configuration.Interfaces;
using Infrastructure.Configuration;
using Enums;
using System.Activities.Statements;


public partial class MainSite_PDFRequirementsList : System.Web.UI.Page
{
    int PDFStatus = 0;
    string ApplicationCode = "";
    protected void Page_Load(object sender, EventArgs e)
    {




        SessionCheck();

        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        ltrJavascript.Text = "";
        if (!IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["ApplicationCode"]))
            {
                ApplicationCode = Request.QueryString["ApplicationCode"];
            }
            FormInit();


        }
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 19, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["PDFRowID"] = Request["RowID"];
        ViewState["TZNumber"] = Request["TZNumber"];
        ViewState["RequirementID"] = Request["RequirementID"];
        // ViewState["RequestGroup"] = Request["RequestGroup"];
        GetRequirements();
    }
    private void GetRequirements()
    {
        blPDFFiles objblPDFFiles = new blPDFFiles();
        long RequirementID = 0;
        long.TryParse(ViewState["RequirementID"].ToString(), out RequirementID);
        DataTable tblResult = objblPDFFiles.GetRequirementsForPDFList(long.Parse(ViewState["TZNumber"].ToString()), long.Parse(ViewState["PDFRowID"].ToString()), RequirementID).Tables[0];
        grdResult.DataSource = tblResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count == 1)  // one row 
        {
            grdResult.SelectedIndex = 0;
            divReqInfo.Attributes["style"] = "display:inline";
            GetRequirementData();
        }
    }


    private void RollbackMovePDFFileToBLOrderRowDir()
    {
        try
        {
            blPDFFiles objblPDFFiles = new blPDFFiles();
            long RowID = long.Parse(ViewState["PDFRowID"].ToString());
            long OrderRowID = long.Parse(ViewState["OrderRowID"].ToString());

            // Get the file paths used in the move operation
            DataTable tblResult = objblPDFFiles.BLUpdatePDFSourceDir(RowID, OrderRowID).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                string sourcePath = tblResult.Rows[0]["CurrentPDFPath"].ToString();
                string targetPath = tblResult.Rows[0]["BLPDFTagretPath"].ToString();

                // If the file exists in the target directory, move it back to the source directory
                if (File.Exists(targetPath))
                {
                    File.Copy(targetPath, sourcePath, true);
                    File.Delete(targetPath);
                }
            }
        }
        catch (Exception ex)
        {
            LogUtilityClass log = new LogUtilityClass();
            log.InsertErrorLog(new ErrorsMessage
            {
                Message = "Failed during RollbackMovePDFFileToBLOrderRowDir",
                TechnicalMessage = ex.Message,
                StackTrace = ex.StackTrace
            }, ex, "10003");
        }
    }



    private void RollbackMovePDfFileToOTDir()
    {
        try
        {
            blPDFFiles objblPDFFiles = new blPDFFiles();
            long RowID = long.Parse(ViewState["PDFRowID"].ToString());

            // Get the file paths used in the move operation
            DataTable tblResult = objblPDFFiles.OTUpdatePDFSourceDir(RowID).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                string sourcePath = tblResult.Rows[0]["CurrentPDFPath"].ToString();
                string targetPath = tblResult.Rows[0]["OTPDFTagretPath"].ToString();

                // If the file exists in the target directory, move it back to the source directory
                if (File.Exists(targetPath))
                {
                    File.Copy(targetPath, sourcePath, true);
                    File.Delete(targetPath);
                }
            }
        }
        catch (Exception ex)
        {
            LogUtilityClass log = new LogUtilityClass();
            log.InsertErrorLog(new ErrorsMessage
            {
                Message = "Failed during RollbackMovePDfFileToOTDir",
                TechnicalMessage = ex.Message,
                StackTrace = ex.StackTrace
            }, ex, "10002");
        }
    }


    private void RollbackRunOTProcess(long DocRowID, long RequirementRowID)
    {
        try
        {
            blOTProcess objOT = new blOTProcess();
            DataSet dsResult = objOT.GetMedDocPDFToOT(DocRowID, RequirementRowID);

            if (dsResult.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsResult.Tables[0].Rows)
                {
                    string filePath = row["OTFileName"].ToString();

                    // Delete the file if it exists
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LogUtilityClass log = new LogUtilityClass();
            log.InsertErrorLog(new ErrorsMessage
            {
                Message = "Failed during RollbackRunOTProcess",
                TechnicalMessage = ex.Message,
                StackTrace = ex.StackTrace
            }, ex, "10001");
        }
    }
    private void ReturnToClient(string message)
    {
        lblMessage.Text = message;
        ViewMessage();
    }
    private void LogAndRollbackError(string message, Exception ex, long RowID, long RequirementRowID)
    {
        try
        {
            PDFStatus = 2;
            blPDFFiles objblPDFFiles = new blPDFFiles();
            objblPDFFiles.UpdatePDFRowStatus(RowID, PDFStatus, RequirementRowID);

            ErrorsMessage exMessage = new ErrorsMessage
            {

                Message = message,
                TechnicalMessage = (ex.InnerException != null ? ex.InnerException.Message : ex.Message),
                StackTrace = ex.StackTrace,
                Source = ex.Source,
                LogId = 123456789
            };

            LogUtilityClass log = new LogUtilityClass();
            log.InsertErrorLog(exMessage, ex, "123456789");
        }
        catch
        {
            // Avoid breaking the rollback process due to logging issues
        }

        // Rollback actions
        try
        {
            RollbackRunOTProcess(RowID, RequirementRowID);
            RollbackMovePDfFileToOTDir();
            RollbackMovePDFFileToBLOrderRowDir();
        }
        catch
        {
            // Rollback failures are logged in their respective functions
        }
    }
    


    #region newBtnSave
    protected void newSave_Click(object sender, EventArgs e)
    {
        try
        {
            insertLog("in newSave_Click");

            if (RequirementInfo.CheckisVasarDelete())// Check if the requirement can be processed
                return;

            insertLog("after CheckisVasarDelete");

            dsRequirements.RequirementsRow reqRow = null;

            if (!ValidatePanelFields(out reqRow))
                return;

            insertLog("after ValidatePanelFields", reqRow.RequirementID);

            if (!AssignPdfToRequirement(reqRow.InnerStatus))
                return;

            insertLog("after AssignPdfToRequirement", reqRow.RequirementID);

            if (!UpdateRequirement(reqRow))
                return;
            insertLog("after UpdateRequirement", reqRow.RequirementID);

            ShowSuccessAndClose();

            insertLog("after ShowSuccessAndClose", reqRow.RequirementID);
        }
        catch (Exception ex)
        {
            HandleUnexpectedError(ex);
        }
    }

    private bool ValidatePanelFields(out dsRequirements.RequirementsRow row)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        GetPanelFields(out row);

        string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)row);//בדיקת ערכי השדות
        if (Message.Trim().Length > 0)  // Error in fields
        {
            prvntCloseWin.Value = "1";
            ReturnToClient(Message);
            return false;
        }

        return true;
    }

    private void GetPanelFields(out dsRequirements.RequirementsRow row)
    {        
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();//יצירת אוביקט טבלה במבנה דרישות - ריק
        row = RequirementsTable.NewRequirementsRow();//ערכים שהשתנו בחלון        
    }

    private bool AssignPdfToRequirement(byte innerStatus)
    {
        long requirementId = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
        long pdfId = long.Parse(ViewState["PDFRowID"].ToString());
        insertLog("before GetHandshakeToken");
        string token = "";
        try
        {
            int i = 0;
            do
            {
                token = GetHandshakeToken();
                insertLog("after GetHandshakeToken, token: " + token);
                i++;
            }
            while (string.IsNullOrEmpty(token) && i<2);

            if (string.IsNullOrEmpty(token))
            {
                insertLog("token reterned null at least twice");
                return closeWithMsgErr("לא ניתן להשלים את הפעולה כעת. אנא פנה למנהל המערכת.");                 
            }
        }
        catch(Exception x)
        {
            insertLog("AssignPdfToRequirement, err in in get token for handShake,  ex.msg: " + x.Message);
            insertErrLog(x, "AssignPdfToRequirement");
            return false;
        }        
        insertLog("after GetHandshakeToken", requirementId);


        PdfRqrmntAssgnmntParams payload = new PdfRqrmntAssgnmntParams()
        {
            RequirementId = requirementId,
            PdfId = pdfId,
            Token = token,
            InnerStatus = innerStatus
        };
        insertLog("before SendPdfAssignmentRequest", requirementId);
        return SendPdfAssignmentRequest(payload);
    }

    private string GetHandshakeToken()
    {
        var settings = new HandShakeSettings();
        insertLog("after HandShakeSettings");
        var service = new HandshakeService(settings);
        insertLog("after HandshakeService");
        return service.GetToken();
    }

    #region checkServer
    private string convertToCheckServerUrl(string originalUrl)
    {
        // פירוק הכתובת לאובייקט Uri
        var uri = new Uri(originalUrl);

        // פיצול הנתיב לשלבים
        // לדוגמה: /RequirementPdf/AssignPdfToRequirement
        var segments = uri.AbsolutePath.Trim('/').Split('/');

        // מחליפים רק את שם הפעולה (האיבר האחרון)
        segments[segments.Length - 1] = "CheckServer";

        // בניית נתיב חדש
        string newPath = "/" + string.Join("/", segments);

        // בניית URL מלא חדש
        string newUrl = uri.Scheme + "://" + uri.Host + ":" + uri.Port + newPath;

        insertLog(newUrl);

        return newUrl;
    }

    private void checkAssignServer(string apiUrl)
    {       
        // המרה ל-CheckServer
        apiUrl = convertToCheckServerUrl(apiUrl);

        var http = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(apiUrl);
        http.Method = "GET";
        http.ContentType = "application/json";

        try
        {
            insertLog("checkAssignServer, start try");
            using (var response = (System.Net.HttpWebResponse)http.GetResponse())
            {
                insertLog("checkAssignServer, response: " + response);
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string serverResponse = reader.ReadToEnd();

                    insertLog("Server Response: " + serverResponse);
                }
            }
        }
        catch (WebException ex)
        {
            // במקרה של שגיאה (404/500/timeout וכו')
            using (var errorResponse = (HttpWebResponse)ex.Response)
            {
                if (errorResponse != null)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorText = reader.ReadToEnd();
                        insertLog("Server Error: " + errorText);
                    }
                }
            }
        }
    }
    #endregion checkServer

    

    private bool SendPdfAssignmentRequest(PdfRqrmntAssgnmntParams payload)
    {
        IPdfAutoAttachConfig config = new PdfAutoAttachWebConfigReader();
        string apiUrl = config.GetPdfAssignmentToReqApi();
        checkAssignServer(apiUrl);        

        string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);

        insertLog("SendPdfAssignmentRequest, json: " + json);

        var http = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(apiUrl);
        http.Method = "POST";
        http.ContentType = "application/json";
        insertLog("SendPdfAssignmentRequest, before try", payload.RequirementId);
        insertLog("SendPdfAssignmentRequest, apiUrl: " + apiUrl);
        try
        {
            using (var writer = new StreamWriter(http.GetRequestStream()))
            {
                writer.Write(json);
            }
            var response = (System.Net.HttpWebResponse)http.GetResponse();
            string serverResponse = "";
            insertLog("SendPdfAssignmentRequest, before second using", payload.RequirementId);
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                serverResponse = reader.ReadToEnd();
            }
        }
        catch (WebException ex)
        {
            insertLog("SendPdfAssignmentRequest, in WebException catch", payload.RequirementId);
            insertErrLog(ex, "SendPdfAssignmentRequest(WebException)");
            return webExSendPdfAssignmentReq(ex);
        }
        catch (Exception ex)
        {
            insertLog("SendPdfAssignmentRequest, in second catch", payload.RequirementId);
            hideLoder();
            prvntCloseWin.Value = "1";
            ReturnToClient("הייתה בעיה בשיוך אנא נסה שוב");
            RequirementInfo.RefreshData();
            insertErrLog(ex, "SendPdfAssignmentRequest");
            return false;
        }
        return true;
    }

    private void insertLog(string msg, long ClientId = 0, string response = null)
    {
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = string.Format("MachineName: {0}",  System.Environment.MachineName);//"";
        loggerMessage.ServiceUrl = ConfigurationManager.AppSettings["site"];
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(1).GetMethod().Name;

        loggerMessage.TZNumber = ClientId;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.CurrentUser = Session["UserDomain"].ToString() + @"/" + Session["UserName"].ToString();
        loggerMessage.IP = string.Format("ClientIP: {0}", Session["ClientIP"].ToString());//Request.UserHostAddress;
        loggerMessage.Request = msg;
        loggerMessage.Response = response;
        int logId = new LogUtilityClass().InsertLog(loggerMessage);
    }

    private void insertErrLog(Exception ex, string funcName)
    {
        LogUtilityClass log = new LogUtilityClass();
        log.InsertErrorLog(new ErrorsMessage
        {
            Message = "Failed during " + funcName,
            TechnicalMessage = ex.Message,
            StackTrace = ex.StackTrace
        }, ex, "15");

    }


    private bool webExSendPdfAssignmentReq(WebException ex)
    {
        string errMsg = "";
        if (ex.Response != null)
        {
            string errorText = "";
            using (var errorResponse = (HttpWebResponse)ex.Response)
            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
            {
                errorText = reader.ReadToEnd();
            }
            insertLog(errorText);
            try
            {
                JObject j = JObject.Parse(errorText);

                if (j["message"] != null)
                    errMsg = j["message"].ToString();
                else
                {
                    errMsg = "";  // fallback
                }

            }
            catch
            {
                errMsg = ""; // במקרה שזה לא JSON בכלל
            }
            
            return closeWithMsgErr(!string.IsNullOrEmpty(errMsg) ? errMsg : "הייתה בעיה בשיוך, אנא נסה שוב");           
        }
        else
        {
            return closeWithMsgErr(!string.IsNullOrEmpty(errMsg) ? errMsg : "הייתה בעיה בשיוך, אנא פנה למנהל המערכת");
        }
    }

    private bool closeWithMsgErr(string errMsg)
    {
        hideLoder();
        prvntCloseWin.Value = "1";
        ReturnToClient(errMsg);
        RequirementInfo.RefreshData();

        return false;
    }

    private void hideLoder()
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "hideLoader", "onSubUpdated();", true);
    }


    private void ShowSuccessAndClose()
    {
        hideLoder();
        var x = prvntCloseWin.Value;
        ReturnToClient("PDF שויך לדרישה בהצלחה");
        RequirementInfo.RefreshData();

        //ScriptManager.RegisterClientScriptBlock(this, GetType(), "closewin", "RefreshParent()", true);
    }


    private void HandleUnexpectedError(Exception ex)
    {
        hideLoder();
        prvntCloseWin.Value = "1";
        ReturnToClient("לא ניתן לשייך לדרישה זו.");
        LogAndRollbackError("Unexpected error in btnSave_Click.", ex, 0, 0);
        insertErrLog(ex, "btnSave_Click");
    }


    private bool UpdateRequirement(dsRequirements.RequirementsRow row)
    {
        var reqId = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
        long pdfId = long.Parse(ViewState["PDFRowID"].ToString());
        // Update requirements and rollback on failure
        try
        {
            var username = Session["UserName"].ToString();


            row.RequirementID = reqId;
            row.UpdateUser = username;
            row.CreateUser = username;
            row.Date4PaymentLetter = DateTime.MinValue;
            row.DoctorLicenseNumber = 0;
            row.isAutoLetterDevelope = 0;

            blRequirements bl = new blRequirements();
            bl.UpdateRequirement(row);

            if (row.InnerStatus == 13)
            {
                row.InnerStatus = 100;
                row.UpdateUser = "AutoUpdate";
                bl.UpdateRequirement(row);
            }

            return true;
        }
        catch (Exception ex)
        {
            // כיבוי לואדינג + הודעה
            hideLoder();
            prvntCloseWin.Value = "1";
            ReturnToClient("הייתה בעיה בעדכון סטטוס הדרישה. אנא נסה שוב");
            LogAndRollbackError("UpdateRequirement failed.", ex, pdfId, reqId);
            insertErrLog(ex, "UpdateRequirement");
            return false;
        }
    }

    private ERequestGroup? GetERequestGroup()
    {
        int value;

        if (ViewState["RequestGroup"] != null &&
            int.TryParse(ViewState["RequestGroup"].ToString(), out value) &&
            Enum.IsDefined(typeof(ERequestGroup), value))
        {
            return (ERequestGroup)value;
        }

        return null;
    }

    private string GetERequestGroupName(ERequestGroup? eRequestGroup)
    {
        if (eRequestGroup == null)
            return "unrecognized ERequestGroup name";
        return eRequestGroup.ToString();
    }

    #endregion newBtnSave
    //======================================================================
    //               end newSave       
    //======================================================================
    protected void btnSave_Click(object sender, EventArgs e)
    {
        insertLog("start wrapper btnSave_Click");
        IPdfAutoAttachConfig config = new PdfAutoAttachWebConfigReader();
        ERequestGroup? eRequestGroup = GetERequestGroup();
        if (config.IsPdfAutoAttachEnabled())//האם מפתח שמירה חדשה מאופשר בקונפיג
        {
            insertLog("IsPdfAutoAttachEnabled: " + config.IsPdfAutoAttachEnabled());
            if (eRequestGroup!=null && config.IsPdfAutoAttachEnabledFor(eRequestGroup.Value))
            {
                insertLog("The rq is from group: "+ eRequestGroup+" start new assign");                
                newSave_Click(sender, e);
                return;
            }
        }
        insertLog("The rq is from group: " + GetERequestGroupName(eRequestGroup) + " start old assign");
        oldSave_Click(sender, e);
    }


    protected void oldSave_Click(object sender, EventArgs e)
    {
        try
        {
            // Check if the requirement can be processed
            if (!RequirementInfo.CheckisVasarDelete())
            {
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

                dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
                dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

                string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
                if (Message.Trim().Length > 0)  // Error in fields
                {
                    ViewMessage();
                    lblMessage.Text = Message;
                    return;
                }

                if (RequirementsRow.InnerStatus == 4 || RequirementsRow.InnerStatus == 7 ||
                    RequirementsRow.InnerStatus == 13 || RequirementsRow.InnerStatus == 109 ||
                    RequirementsRow.InnerStatus == 5)
                {
                    string ErrorMessage = "";
                    blPDFFiles objblPDFFiles = new blPDFFiles();
                    long RowID = long.Parse(ViewState["PDFRowID"].ToString());
                    PDFStatus = 1;  // Default PDF status

                    // Determine PDFStatus based on RequestGroup and PrintOptionCode
                    if (int.Parse(ViewState["RequestGroup"].ToString()) == 1 && RequirementsRow.PrintOptionCode == 4)
                    {
                        PDFStatus = 11;
                    }
                    else if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 3)
                    {
                        PDFStatus = 5; // Ready for National Insurance
                    }
                    else if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 4)
                    {
                        PDFStatus = 6; // Ready for Government
                    }
                    else if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 5)
                    {
                        PDFStatus = 7; // Ready for Courts
                    }
                    else if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 9)
                    {
                        PDFStatus = 8; // Ready for Companies
                    }
                    else if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 2)
                    {
                        PDFStatus = 9; // Ready for Lawyers
                    }

                    // Run OT Process and rollback on failure
                    try
                    {

                        RequirementsRow.RequirementID = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
                        OTProcessFunctions objOT = new OTProcessFunctions(
                            Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(),
                            int.Parse(Session["UserMosad"].ToString())
                        );

                        objOT.RunOTProcessPDFMedDoc(RowID, RequirementsRow.RequirementID);


                    }
                    catch (Exception ex)
                    {
                        ReturnToClient("הייתה בעיה בשיוך אנא  שוב");
                        LogAndRollbackError("RunOTProcessPDFMedDoc failed.", ex, RowID, RequirementsRow.RequirementID);
                        RequirementInfo.RefreshData();
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
                        return;
                    }

                    // Move PDF to OT directory and rollback on failure
                    try
                    {
                        if (PDFStatus == 11)
                        {
                            MovePDfFileToOTDir();
                        }
                    }
                    catch (Exception ex)
                    {

                        ReturnToClient("הייתה בעיה בהעברת הקובץ לOT");
                        LogAndRollbackError("MovePDfFileToOTDir failed.", ex, RowID, RequirementsRow.RequirementID);
                        //RequirementInfo.RefreshData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);

                        return;
                    }

                    // Move PDF to BL Order directory and rollback on failure
                    try
                    {

                        if (PDFStatus == 5)
                        {
                            MovePDFFileToBLOrderRowDir();
                        }
                    }
                    catch (Exception ex)
                    {
                        blRequirements objRequirements = new blRequirements();
                        ReturnToClient("הייתה בעיה בהעברת הקובץ. אנא הורד שוב");
                        LogAndRollbackError("MovePDFFileToBLOrderRowDir failed.", ex, RowID, RequirementsRow.RequirementID);
                        //RequirementInfo.RefreshData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);

                        return;
                    }

                    // Update requirements and rollback on failure
                    try
                    {
                        blRequirements objRequirements = new blRequirements();
                        RequirementsRow.UpdateUser = Session["UserName"].ToString();
                        RequirementsRow.CreateUser = Session["UserName"].ToString();
                        RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
                        RequirementsRow.DoctorLicenseNumber = 0;
                        RequirementsRow.isAutoLetterDevelope = 0;
                        objRequirements.UpdateRequirement(RequirementsRow);

                        if (RequirementsRow.InnerStatus == 13)
                        {
                            RequirementsRow.InnerStatus = 100; // Closed without payment
                            RequirementsRow.UpdateUser = "AutoUpdate";
                        }

                        objRequirements.UpdateRequirement(RequirementsRow);
                    }
                    catch (Exception ex)
                    {
                        ReturnToClient("הייתה בעיה בעדכון סטטוס הדרישה. אנא נסה שוב");
                        LogAndRollbackError("UpdateRequirement failed.", ex, RowID, RequirementsRow.RequirementID);
                        //RequirementInfo.RefreshData();
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);

                        return;
                    }

                    // Update PDF row status and rollback on failure
                    try
                    {
                        objblPDFFiles.UpdatePDFRowStatus(RowID, PDFStatus, RequirementsRow.RequirementID);
                    }
                    catch (Exception ex)
                    {
                        ReturnToClient("הייתה בעיה בעדכון סטטוס המסמך");
                        LogAndRollbackError("UpdatePDFRowStatus failed.", ex, RowID, RequirementsRow.RequirementID);

                        return;
                    }

                    // Refresh and close
                    RequirementInfo.RefreshData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
                }
                else
                {
                    RequirementInfo.RefreshData();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
                }
            }
        }
        catch (Exception ex)
        {
            ReturnToClient("לא ניתן לשייך לדרישה זו.");
            LogAndRollbackError("Unexpected error in btnSave_Click.", ex, 0, 0);
        }
    }

    //======================================================================
    //               end btnSave rollback  03/05/2026         
    //======================================================================

    #region
    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (!RequirementInfo.CheckisVasarDelete())
    //        {
    //            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

    //            dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
    //            dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();


    //            string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
    //            if (Message.Trim().Length > 0)  //error
    //            {
    //                ViewMessage();
    //                lblMessage.Text = Message;
    //            }
    //            else
    //            {
    //                if (RequirementsRow.InnerStatus == 4 || RequirementsRow.InnerStatus == 7 || RequirementsRow.InnerStatus == 13 ||
    //                    RequirementsRow.InnerStatus == 109 || RequirementsRow.InnerStatus == 5)
    //                {
    //                    string ErrorMessage = "";
    //                    blPDFFiles objblPDFFiles = new blPDFFiles();
    //                    long RowID = long.Parse(ViewState["PDFRowID"].ToString());
    //                    int PDFStatus = 1;   // butuah leumi default value 
    //                                         // for private requester to OL
    //                    if (int.Parse(ViewState["RequestGroup"].ToString()) == 1 && RequirementsRow.PrintOptionCode == 4) //no change in logic
    //                    {
    //                        PDFStatus = 11;
    //                    }
    //                    else
    //                     // PDF bituah leumi 
    //                     //if (long.Parse(ViewState["OrderRowID"].ToString()) > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 3) //שינוי לוגי  בהתאם לערכים החדשים שהוספתי בטבלת  Tbl_PDFstatus  בהתאם לבחירה של הקומבו גורם  מבקש
    //                     if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 3) //שינוי לוגי  בהתאם לערכים החדשים שהוספתי בטבלת  Tbl_PDFstatus  בהתאם לבחירה של הקומבו גורם  מבקש
    //                    {
    //                        PDFStatus = 5;//מוכן לשליחה לביטוח לאומי
    //                    }
    //                    else
    //                    //if (long.Parse(ViewState["OrderRowID"].ToString()) > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 4)//משרדי ממשלה
    //                    if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 4)//משרדי ממשלה
    //                    {
    //                        PDFStatus = 6;//מוכן לשליחה למור ממשלה
    //                    }
    //                    else

    //                    //if (long.Parse(ViewState["OrderRowID"].ToString()) > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 5)//בתי משפט 

    //                    if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 5)//בתי משפט 
    //                    {
    //                        PDFStatus = 7;//מוכן לשליחה למור משפט
    //                    }

    //                    //added eyal
    //                    if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 9) //שינוי לוגי  בהתאם לערכים החדשים שהוספתי בטבלת  Tbl_PDFstatus  בהתאם לבחירה של הקומבו גורם  מבקש
    //                    {
    //                        PDFStatus = 8;//מוכן לשליחה חברות
    //                    }


    //                    if (RowID > 0 && int.Parse(ViewState["RequestGroup"].ToString()) == 2)//עורכי דין
    //                    {
    //                        PDFStatus = 9;//עורכי דין
    //                    }
    //                    //end added eyal

    //                    if (PDFStatus != 11)//מוכן לשליחה ל OT
    //                    {
    //                        // send pdf file to OT
    //                        try
    //                        {
    //                            RequirementsRow.RequirementID = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
    //                            OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
    //                            objOT.RunOTProcessPDFMedDoc(RowID, RequirementsRow.RequirementID);

    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            SendMail objMail = new SendMail();
    //                            ErrorMessage = objMail.SendErrorMail(ex, "AddPDFToOTError");
    //                        }


    //                    }
    //                    if (ErrorMessage.Length == 0)
    //                    {
    //                        if (PDFStatus == 11)//מוכן לשליחה ל OT
    //                            MovePDfFileToOTDir(); //move files to this path  \\clalit\dfs$\TaharFiles\Prod\PDF4OTSourceDir\

    //                        else if (PDFStatus == 5) //מוכן לשליחה לביטוח לאומי  
    //                            MovePDFFileToBLOrderRowDir();//הלוגיקה בהקשר הזה עבור ביטוח לאומי נישארת כמו   שהיא
    //                        ///new logic wil be added to 6 or 7 to a batch job exe
    //                        ///


    //                        blRequirements objRequirements = new blRequirements();
    //                        RequirementsRow.UpdateUser = Session["UserName"].ToString();
    //                        RequirementsRow.CreateUser = Session["UserName"].ToString();
    //                        RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
    //                        //blRequirements.RequirementsRow.PaymentType = 1;
    //                        RequirementsRow.DoctorLicenseNumber = 0;
    //                        RequirementsRow.isAutoLetterDevelope = 0;
    //                        RequirementsRow.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
    //                        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
    //                        CacheManage objCasheManage = new CacheManage();
    //                        if (HttpContext.Current.Cache["units"] == null)
    //                            objCasheManage.GetUnits();
    //                        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
    //                        vClinics.RowFilter = "UnitCode=" + RequirementsRow.UnitCode;
    //                        if (vClinics.Count > 0)
    //                        {
    //                            RequirementsRow.MosadCode = int.Parse(vClinics[0]["Mosad"].ToString());
    //                        }


    //                        objRequirements.UpdateRequirement(RequirementsRow);

    //                        objblPDFFiles.UpdatePDFRowStatus(RowID, PDFStatus, RequirementsRow.RequirementID);
    //                        if (RequirementsRow.InnerStatus == 13)  // closed without payment 
    //                        {
    //                            RequirementsRow.InnerStatus = 100;//
    //                            RequirementsRow.UpdateUser = "AutoUpdate";
    //                            objRequirements.UpdateRequirement(RequirementsRow);


    //                        }
    //                        RequirementInfo.RefreshData();
    //                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
    //                    }
    //                    else
    //                    {
    //                        ViewMessage();
    //                        lblMessage.Text = ErrorMessage;
    //                    }
    //                }
    //                else
    //                {
    //                    RequirementInfo.RefreshData();
    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
    //                }

    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorsMessage exMessage = new ErrorsMessage();

    //        exMessage.Message = exMessage.Message.ToString()
    //                            + ex.Message.ToString()
    //                            + "specificException"
    //                            + (RequirementInfo != null
    //                                ? "ClientID: " + RequirementInfo.ClientID + " RequirementID: " + RequirementInfo.RequirementID
    //                                : "");
    //        exMessage.LogId = 10000;
    //        exMessage.TechnicalMessage = ex.InnerException != null ? ex.InnerException.Message : string.Empty;
    //        exMessage.Source = ex.Source;
    //        exMessage.TargetSite = ex.TargetSite != null ? ex.TargetSite.ToString() : string.Empty;
    //        exMessage.StackTrace = ex.StackTrace;

    //        LogUtilityClass Log = new LogUtilityClass();
    //        Log.InsertErrorLog(exMessage, ex, "10000");
    //    }


    //}
    #endregion

    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    protected void lnkSelect_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        divReqInfo.Attributes["style"] = "display:inline";
        insertLog("PdfRowID: "+ViewState["PDFRowID"].ToString(),0, ViewState["PDFRowID"].ToString());
        GetRequirementData();
    }
    private void GetRequirementData()
    {

        foreach (GridViewRow myRow in grdResult.Rows)
        {

            for (int i = 0; i < grdResult.Columns.Count; i++)
            {
                myRow.Cells[i].CssClass = myRow.RowIndex == grdResult.SelectedIndex ? "MapFatherWhite" : "MapFather";
                if (i == 1)
                {
                    LinkButton lnkBut = (LinkButton)myRow.FindControl("lnkSelect");
                    lnkBut.CssClass = myRow.RowIndex == grdResult.SelectedIndex ? "lnkNewsHeadWhite" : "lnkNewsHead";
                }
            }


        }

        RequirementInfo.RequirementID = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
        RequirementInfo.RequestSignDate = grdResult.DataKeys[grdResult.SelectedIndex].Values[3].ToString();
        ViewState["CurrentRequirementID"] = RequirementInfo.RequirementID;
        ViewState["OrderRowID"] = grdResult.DataKeys[grdResult.SelectedIndex].Values["OrderRowID"].ToString();
        ViewState["RequestGroup"] = grdResult.DataKeys[grdResult.SelectedIndex].Values["RequesterGroup"].ToString();
        btnSave.Visible = true;
        RequirementInfo.SetRequrementDataPDf();
        RequirementInfo.RefreshData();
    }
    private void MovePDfFileToOTDir()
    {
        blPDFFiles objblPDFFiles = new blPDFFiles();
        long RowID = long.Parse(ViewState["PDFRowID"].ToString());
        DataTable tblResult = objblPDFFiles.OTUpdatePDFSourceDir(RowID).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            //if (File.Exists(tblResult.Rows[0]["CurrentPDFPath"].ToString()))
            //{
            File.Copy(tblResult.Rows[0]["CurrentPDFPath"].ToString(), tblResult.Rows[0]["OTPDFTagretPath"].ToString());
            File.Delete(tblResult.Rows[0]["CurrentPDFPath"].ToString());
            //}
        }

    }
    private void MovePDFFileToBLOrderRowDir()
    {
        blPDFFiles objblPDFFiles = new blPDFFiles();
        long RowID = long.Parse(ViewState["PDFRowID"].ToString());
        long OrderRowID = long.Parse(ViewState["OrderRowID"].ToString());
        // add new code 
        DataTable tblResult = objblPDFFiles.BLUpdatePDFSourceDir(RowID, OrderRowID).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            //if (File.Exists(tblResult.Rows[0]["CurrentPDFPath"].ToString()))
            //{
            FileInfo pdf = new FileInfo(tblResult.Rows[0]["BLPDFTagretPath"].ToString());
            if (!pdf.Directory.Exists)
                Directory.CreateDirectory(pdf.DirectoryName);

            File.Copy(tblResult.Rows[0]["CurrentPDFPath"].ToString(), tblResult.Rows[0]["BLPDFTagretPath"].ToString());
            File.Delete(tblResult.Rows[0]["CurrentPDFPath"].ToString());
            //}
        }

    }
}