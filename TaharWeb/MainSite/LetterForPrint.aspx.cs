using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Collections;
using System.Text;
using iTextSharp.text.xml;
using iTextSharp.text.html;
using BLLibrary;
using System.Data;
using System.Xml;
using System.Drawing;
using System.Configuration;
using DALLibrary.DataSets;
using EasyPDFConverter;
using EasyPDFLoader;
using EasyPDFPrinter;
using SelectPdf;
using ExpertPdf.HtmlToPdf;

public partial class MainSite_LetterForPrint : System.Web.UI.Page
{
    private void Page_PreRender(object sender, System.EventArgs e)
    {
        SessionCheck();

        ltrPrintScript.Text = "";
        if (!IsPostBack)
            FormInit();

    }

    protected void Page_Load(object sender, EventArgs e)
    {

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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 9, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["LetterID"] = Request["LetterID"];
        ViewState["UnitMail"] = Request["Unitmail"] == null ? "" : Request["Unitmail"];
        ViewState["UnitFaxMail"] = Request["UnitFaxMail"] == null ? "" : Request["UnitFaxMail"];
        ViewState["Mosad"] = Session["UserMosad"].ToString();
        ViewState["PrintType"] = 0;

        bool isPreview = Request["isTest"] != null ? true : false;
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataSet dsResult = objblSysTablesGeneral.GetLetterPropsWithTemplate(int.Parse(ViewState["LetterID"].ToString()), isPreview, int.Parse(ViewState["Mosad"].ToString()));
        string LetterBody = "";
        int letterID = int.Parse(ViewState["LetterID"].ToString());
        if (isPreview)   //for preview
        { LetterBody = BuildPreview(dsResult); }
        else
        { LetterBody = BuilDLetter(dsResult); }

        string html = BuildGeneralData(LetterBody, dsResult.Tables[2]);
        if(letterID==29)
        {
            while (html.Contains("<br><br><br>"))
                html = html.Replace("<br><br><br>", "<br><br>");

            html = html.Replace("<p>&nbsp;</p>", "")
                       .Replace("<p> </p>", "")
                       .Replace("margin-top:50px", "margin-top:10px")
                       .Replace("margin-top: 50px", "margin-top:10px")
                       .Replace("width:660px", "width:100%");

            bodyTag.Attributes["class"] = "letter29-print-fix";
        }
        

        ltrLetterBody.Text = html;
        if (ltrLetterBody.Text.Length > 0 && !isPreview)
        {
            WriteLetterToHistory(ltrLetterBody.Text);
            if (int.Parse(ViewState["LetterID"].ToString()) == 14 && ViewState["RequirementID"] != null && int.Parse(ViewState["PrintType"].ToString()) == 4) // reject letter for requirement  for online   for May version 
                CheckAndCreatePDFLetter();

        }
        ltrPrintScript.Text = "<script> RefreshParent(); </script>";
        // BuildPDF();

    }
    private string BuildGeneralData(string LetterBody, DataTable tblHeaderFooter)
    {

        string ResultBody = LetterBody.Replace("paramPrintDate", DateTime.Today.ToString("dd/MM/yyyy"));  // print date ;
        if (tblHeaderFooter.Rows.Count == 0) //no data
        {
            ResultBody = ResultBody.Replace("paramHeader", "").Replace("paramFooter", "");  // empty header and footer;
        }
        else
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblResult = objblSysTablesGeneral.GetUnitProps(int.Parse(Session["UserMosad"].ToString())).Tables[0];
            DataView vGlobal = new DataView(objblSysTablesGeneral.GetAllParams().Tables[0]);
            vGlobal.RowFilter = "ParamCode='NotReplayMail'";
            string NotReplay = "";
            if (vGlobal.Count > 0)
            {
                NotReplay = vGlobal[0]["ParamValue"].ToString();
            }

            string LogoURL = "";// ConfigurationManager.AppSettings["Site"];
            if (tblResult.Rows.Count > 0)
            {

                if (tblResult.Rows[0]["MosadLogo"].ToString().Trim().Length > 0)
                {
                    LogoURL += "../SitePics/" + tblResult.Rows[0]["MosadLogo"].ToString().Trim();
                }
                else
                    LogoURL += "../SitePics/nClalit.jpg";
            }
            ResultBody = ResultBody.Replace("paramHeader", tblHeaderFooter.Rows[0]["LetterHeader"].ToString());
            ResultBody = ResultBody.Replace("paramLogo", "<img src=\"" + LogoURL + "\"/>");    // header and footer and logo;
            if (ResultBody.ToLower().IndexOf("paramfooter") > 0)
                ResultBody = ResultBody.Replace("paramFooter", tblHeaderFooter.Rows[0]["LetterFooter"].ToString());
            else
                ResultBody += "<div style=\"width:100%;text-align:right;margin-top:10px;page-break-inside:avoid;\">"+ tblHeaderFooter.Rows[0]["LetterFooter"].ToString() + "</div>";
        }

        return ResultBody;
    }
    private string BuildPreview(DataSet dsResult)
    {
        btnSend.Visible = false;
        btnFaxSend.Visible = false;
        string LetterBody = "";
        if (dsResult.Tables[0].Rows.Count > 0)
        {
            LetterBody = dsResult.Tables[0].Rows[0]["LetterBody"].ToString();
            foreach (DataRow ParamRow in dsResult.Tables[1].Rows)
            {
                string ParamName = ParamRow["ParamName"].ToString();
                string FieldOnLetterValue = "";
                if (ParamRow["isGridView"].ToString().Equals("1"))
                {
                    Control tmpControl = LoadControl("../Controls/" + ParamRow["GridControlName"].ToString());
                    tmpControl.ID = ParamName;
                    Page.Controls.Add(tmpControl);
                    StringBuilder sb = new StringBuilder();
                    StringWriter sw = new StringWriter(sb);
                    HtmlTextWriter writer = new HtmlTextWriter(sw);
                    Control tmpFromPage = Page.FindControl(ParamName);
                    tmpFromPage.RenderControl(writer);
                    FieldOnLetterValue = sb.ToString();
                    tmpControl.Visible = false;
                }
                else
                    FieldOnLetterValue = ParamRow["FieldHeader"].ToString() + " " + ParamRow["TestValues"].ToString();
                LetterBody = LetterBody.Replace(ParamName, FieldOnLetterValue);
            }


        }
        return LetterBody;
    }

    private string BuilDLetter(DataSet dsResult)
    {
        btnSend.Visible = ViewState["UnitMail"].ToString().Length > 0;
        btnFaxSend.Visible = ViewState["UnitFaxMail"].ToString().Length > 10;
        ViewState["LetterName"] = dsResult.Tables[0].Rows[0]["LetterName"].ToString();
        string LetterBody = "";
        if (Request["ParamsList"] != null)
        {
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                LetterBody = dsResult.Tables[0].Rows[0]["LetterBody"].ToString();
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                string Viewname = dsResult.Tables[1].Rows[0]["RealDBTableName"].ToString();


                foreach (DataRow ParamRow in dsResult.Tables[1].Rows)
                {
                    string ParamName = ParamRow["ParamName"].ToString();

                    string FieldOnLetterValue = "";
                    if (ParamRow["isGridView"].ToString().Equals("1"))
                    {
                        Control tmpControl = LoadControl("../Controls/" + ParamRow["GridControlName"].ToString());
                        tmpControl.ID = ParamName;
                        Page.Controls.Add(tmpControl);
                        StringBuilder sb = new StringBuilder();
                        StringWriter sw = new StringWriter(sb);
                        HtmlTextWriter writer = new HtmlTextWriter(sw);
                        Control tmpFromPage = Page.FindControl(ParamName);
                        tmpFromPage.RenderControl(writer);
                        FieldOnLetterValue = sb.ToString();
                        tmpControl.Visible = false;
                        LetterBody = LetterBody.Replace(ParamName, FieldOnLetterValue);
                    }

                }

                DataTable tblResult = new DataTable();
                if (Viewname.Length > 0)
                {
                    char[] delimiter = new char[1] { ';' };
                    string[] ParamsArray = Request["ParamsList"].Split(delimiter);
                    tblResult = objblSysTablesGeneral.GetParamValuesForLetter(Viewname, ParamsArray).Tables[0];
                }

                DataTable dt = tblResult;
                dt.Columns.Add("Isclassified", typeof(string));
                dt.Columns.Add("fatherId", typeof(Int32));
                dt.Columns.Add("passportId", typeof(string));
                dt.Columns.Add("ClalitJoiningDate", typeof(DateTime));
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    row["Isclassified"] = Session["Isclassified"] == null ? "" : Session["Isclassified"].ToString();
                    row["fatherId"] = Session["fatherId"] == null ? 0 : Convert.ToInt32(Session["fatherId"]);
                    row["passportId"] = Session["passportId"] == null ? "" : Session["passportId"];
                    if (Session["ClalitJoiningDate"] != null)
                    {
                        DateTime clalitJoiningDate;
                        if (DateTime.TryParse(Session["ClalitJoiningDate"].ToString(), out clalitJoiningDate))
                        {
                            row["ClalitJoiningDate"] = clalitJoiningDate;//Session["ClalitJoiningDate"] == null ? "" : Convert.ToString(Session["ClalitJoiningDate"]);
                        }
                        else
                        {
                            row["ClalitJoiningDate"] = DateTime.Now;
                        }

                    }
                    else
                    {
                        row["ClalitJoiningDate"] = DateTime.Now;

                    }

                }

                foreach (DataRow ParamRow in dsResult.Tables[1].Rows)
                {
                    string ParamName = ParamRow["ParamName"].ToString();
                    string FieldOnLetterValue = "";
                    if (ParamRow["isGridView"].ToString().Equals("0"))
                    {

                        if (ParamRow["ManualValue"].ToString().Trim().Length > 0)
                        {
                            FieldOnLetterValue = ParamRow["FieldHeader"].ToString() + " " + ParamRow["ManualValue"].ToString();
                        }
                        else //from DB 
                        {
                            if (dt.Rows.Count > 0)
                            {
                                if (dt.Columns.Contains(ParamRow["RealDBFieldName"].ToString().Trim()))
                                {
                                    string Data = dt.Rows[0][ParamRow["RealDBFieldName"].ToString().Trim()].ToString();
                                    DateTime myDate = DateTime.MinValue;
                                    DateTime.TryParse(Data, out myDate);
                                    if (myDate > DateTime.MinValue && Data.Length >= 10)
                                        FieldOnLetterValue = ParamRow["FieldHeader"].ToString() + " " + myDate.ToString("dd/MM/yyyy");
                                    else
                                        FieldOnLetterValue = ParamRow["FieldHeader"].ToString() + " " + Data;
                                }

                            }
                        }

                    }
                    if (ParamName.ToLower().IndexOf("officer") > 0)
                    {
                        LetterBody = LetterBody.Replace(ParamName, Session["UserLetterName"].ToString());
                    }
                    else
                        LetterBody = LetterBody.Replace(ParamName, FieldOnLetterValue);
                }
            }
        }
        return LetterBody;
    }
    private void WriteLetterToHistory(string HTMLBody)
    {
        HTMLBody = HTMLBody.Replace("opener.RefreshParent();", "//opener.RefreshParent();");
        char[] delimiter = new char[1] { ';' };
        char[] delimiter1 = new char[1] { '=' };
        string[] ParamsArray = Request["ParamsList"].Split(delimiter);
        long RequestID = 0, RequirementID = 0, RequirementMerukazID = 0, DTMID = 0, PayReminderMerukazID = 0;
        int ReminderPackNumber = 0, WorkerID = 0;
        dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable Tbl_SugLettersRequestHistoryTable = new dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable();
        dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow Tbl_SugLettersRequestHistoryRow = Tbl_SugLettersRequestHistoryTable.NewTbl_SugLettersRequestHistoryRow();
        Tbl_SugLettersRequestHistoryRow.WorkerID = 0;
        for (int i = 0; i < ParamsArray.Length; i++)
        {
            if (ParamsArray[i].ToLower().IndexOf("requestid") > -1)
            {
                RequestID = long.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }
            if (ParamsArray[i].ToLower().IndexOf("requirementid") > -1 || ParamsArray[i].ToLower().IndexOf("requirementparentid") > -1)
            {

                RequirementID = long.Parse(ParamsArray[i].Split(delimiter1)[1]);
                ViewState["RequirementID"] = RequirementID;
            }
            if (ParamsArray[i].ToLower().IndexOf("requirementmerukazid") > -1)
            {
                RequirementMerukazID = long.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }
            if (ParamsArray[i].ToLower().IndexOf("dtmcode") > -1)
            {
                DTMID = long.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }
            else if (Session["CurrentDTMCode"] != null && DTMID == 0)
            {
                long.TryParse(Session["CurrentDTMCode"].ToString(), out DTMID);
                Session["CurrentDTMCode"] = 0;
            }

            if (ParamsArray[i].ToLower().IndexOf("payremindermerukazid") > -1)
            {
                PayReminderMerukazID = long.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }

            if (ParamsArray[i].ToLower().IndexOf("goremcode") > -1)
            {
                WorkerID = int.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }


            if (ParamsArray[i].ToLower().IndexOf("reminderpacknumber") > -1)
            {
                ReminderPackNumber = int.Parse(ParamsArray[i].Split(delimiter1)[1]);
                if (ReminderPackNumber > 0)
                {
                    blRequests objblRequests = new blRequests();

                    Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
                    Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
                    Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
                    DataTable tblResult = objblRequests.AddUnitReminderLtterToHistory(ReminderPackNumber, Tbl_SugLettersRequestHistoryRow).Tables[0];
                    SendFileToOT(tblResult);

                }
            }
            if (ParamsArray[i].ToLower().IndexOf("printtype") > -1)
            {
                ViewState["PrintType"] = int.Parse(ParamsArray[i].Split(delimiter1)[1]);
            }


        }
        if (PayReminderMerukazID > 0)
        {
            blRequirements objList = new blRequirements();
            DataTable tblRows = objList.GetRequirementsForPayReminderMerukaz(PayReminderMerukazID).Tables[0];

            foreach (DataRow myRow in tblRows.Rows)
            {
                Tbl_SugLettersRequestHistoryRow.RequestID = 0;
                Tbl_SugLettersRequestHistoryRow.RequirementID = long.Parse(myRow["RequirementID"].ToString());

                Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
                Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
                Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
                blRequests objblRequests = new blRequests();
                DataTable tblResult = objblRequests.AddLetterToHistory(Tbl_SugLettersRequestHistoryRow).Tables[0];
                SendFileToOT(tblResult);
            }
        }
        if ((RequestID > 0 || RequirementID > 0) && DTMID == 0)
        {
            Tbl_SugLettersRequestHistoryRow.RequestID = RequestID;
            if (RequirementID > 0)
                Tbl_SugLettersRequestHistoryRow.RequirementID = RequirementID;
            else if (Session["RequirmentLetterLevelID"] != null)
            {
                Tbl_SugLettersRequestHistoryRow.RequirementID = long.Parse(Session["RequirmentLetterLevelID"].ToString());
                Session["RequirmentLetterLevelID"] = 0;
            }

            Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
            Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
            Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
            Tbl_SugLettersRequestHistoryRow.WorkerID = WorkerID;
            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.AddLetterToHistory(Tbl_SugLettersRequestHistoryRow).Tables[0];
            SendFileToOT(tblResult);
        }

        else if (RequirementMerukazID > 0)
        {
            Tbl_SugLettersRequestHistoryRow.RequestID = RequirementMerukazID;
            Tbl_SugLettersRequestHistoryRow.RequirementID = 0;
            Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
            Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
            Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
            blRequests objblRequests = new blRequests();
            DataSet dsResult = objblRequests.AddMerukazLetterToHistory(Tbl_SugLettersRequestHistoryRow, 1);
            SendFileToOT(dsResult.Tables[0]);
            //if (dsResult.Tables.Count > 1)
            //    SendFileToOT(dsResult.Tables[1]);
        }
        if (DTMID > 0)
        {
            Tbl_SugLettersRequestHistoryRow.RequestID = DTMID;
            Tbl_SugLettersRequestHistoryRow.RequirementID = 0;
            Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
            Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
            Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
            blRequests objblRequests = new blRequests();
            DataSet dsResult = objblRequests.AddMerukazLetterToHistory(Tbl_SugLettersRequestHistoryRow, 2);
            SendFileToOT(dsResult.Tables[0]);
            //if(dsResult.Tables.Count>1)
            //    SendFileToOT(dsResult.Tables[1]);
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {

    }
    private void BuildPDF()
    {
        //create document
        Document document = new Document(PageSize.A4, 80, 50, 30, 65);
        try
        {
            //writer - have our own path!!! and see you have write permissions...
            PdfWriter.GetInstance(document, new FileStream(Server.MapPath("../PDFFolder") + "\\parsetest.pdf", FileMode.Create));
            document.Open();
            //html -text - kan be from database or editor too
            HtmlParser.Parse(document, Server.MapPath("../PDFFolder") + "\\parsetest1.htm");
            document.Close();
        }
        catch (Exception ex)
        {

        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string MailFrom = ConfigurationManager.AppSettings["FromMail"];
        //   if ((int.Parse(ViewState["LetterID"].ToString()) == 6 || int.Parse(ViewState["LetterID"].ToString()) == 7 || int.Parse(ViewState["LetterID"].ToString()) == 8 || int.Parse(ViewState["LetterID"].ToString()) == 15) && Session["UserMail"] != null)
        if (Session["UserMail"] != null)
            MailFrom = Session["UserMail"].ToString();
        SendMail objSendMail = new SendMail(ViewState["UnitMail"].ToString(), MailFrom);
        string BodyTemp = objSendMail.AddHTMLHeader() + ltrLetterBody.Text + objSendMail.AddHTMLFooter();
        objSendMail.Sending(BodyTemp, ViewState["LetterName"].ToString());
    }

    private string AddNonReplayMessage()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataView vGlobal = new DataView(objblSysTablesGeneral.GetAllParams().Tables[0]);
        vGlobal.RowFilter = "ParamCode='NotReplayMail'";
        string NotReplay = "";
        if (vGlobal.Count > 0)
        {
            NotReplay = vGlobal[0]["ParamValue"].ToString();
        }
        return "<div style=\"width:660px;text-align:center;margin-top:10px;color:red\">*****************************************************<br><strong>  "
                                + NotReplay + "     </strong><br>*****************************************************</div>";
    }
    private void PrintPDF(string Usermosad)
    {
        try
        {
            // Generate the HTML content from the contentarea control
            StringBuilder sb = new StringBuilder();
            using (StringWriter tw = new StringWriter(sb))
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(tw))
                {
                    contentarea.RenderControl(hw);
                }
            }

            // Get the top-right logo URL based on Usermosad
            string topRightLogoUrl = LogoManager.GetLogoUrl(Usermosad);

            // Static top-left logo URL
            string topLeftLogoUrl = "https://appcross.clalit.org.il/taharweb/SitePics/nClalitold.jpg";

            // Add the logos to the HTML content
            string htmlContent = "<div style='position: relative; height: 100px;'>"
                               + "<img src='" + topLeftLogoUrl + "' alt='Top Left Logo' style='position: absolute; top: 0; left: 0; width: 150px; height: auto;' />"
                               + "<img src='" + topRightLogoUrl + "' alt='Top Right Logo' style='position: absolute; top: 0; right: 0; width: 150px; height: auto;' />"
                               + "</div>"
                               + sb.ToString();

            // Initialize and configure the ExpertPdf PdfConverter
            string licenseKey = System.Configuration.ConfigurationManager.AppSettings["HtmlToPDFLicenseKey"];
            PdfConverter pdfConverter = new PdfConverter();
            pdfConverter.LicenseKey = licenseKey;
            pdfConverter.PdfDocumentOptions.PdfPageSize = ExpertPdf.HtmlToPdf.PdfPageSize.A4;
            pdfConverter.PdfDocumentOptions.PdfCompressionLevel = ExpertPdf.HtmlToPdf.PdfCompressionLevel.Normal;
            pdfConverter.PdfDocumentOptions.LeftMargin = 20;
            pdfConverter.PdfDocumentOptions.RightMargin = 20;
            pdfConverter.PdfDocumentOptions.TopMargin = 15;
            pdfConverter.PdfDocumentOptions.BottomMargin = 5;
            pdfConverter.PdfDocumentOptions.GenerateSelectablePdf = true;
            pdfConverter.PdfHeaderOptions.DrawHeaderLine = false;
            pdfConverter.PdfFooterOptions.DrawFooterLine = true;
            pdfConverter.PdfFooterOptions.ShowPageNumber = false;
            pdfConverter.PdfSecurityOptions.CanCopyContent = false;
            pdfConverter.PdfSecurityOptions.CanEditContent = false;
            pdfConverter.PdfSecurityOptions.CanPrint = true;
            pdfConverter.PdfDocumentInfo.CreatedDate = DateTime.Now;

            // Convert the HTML to PDF and get the result as a byte array
            byte[] pdfBytes = pdfConverter.GetPdfBytesFromHtmlString(htmlContent);

            // Save the PDF to the specified directory
            string FileNamePDF = "PdfPrintDoc_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";
            string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];
            string FullFilePath = Path.Combine(FilePath, FileNamePDF);

            File.WriteAllBytes(FullFilePath, pdfBytes);

            // Serve the PDF to the client as a downloadable file
            Response.Clear();
            Response.Buffer = true;
            Response.AppendHeader("content-disposition", "attachment; filename=" + FileNamePDF);
            Response.ContentType = "application/pdf";
            Response.WriteFile(FullFilePath);
            Response.End();
        }
        catch (Exception ex)
        {
            // Error handling
            Response.Write("<B>Failed!</B> " + ex.Message + "<BR>");
        }
    }












    //private void PrintPDFdocCreator()
    //{

    //    //try
    //    //{

    //        StringBuilder sb = new StringBuilder();
    //        StringWriter tw = new StringWriter(sb);
    //        HtmlTextWriter hw = new HtmlTextWriter(tw);
    //        contentarea.RenderControl(hw);
    //        string FileNameHTML = "PdfPrintDoc_" + DateTime.Now.ToString("ddMMyyyy_HHmmss");
    //        string FileNamePDF = FileNameHTML;// + ".pdf";
    //        FileNameHTML += ".htm";

    //        string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];

    //        File.WriteAllText(FilePath + FileNameHTML, sb.ToString(), Encoding.UTF8);

    //        SHDocVw.InternetExplorer IE = new SHDocVw.InternetExplorer();
    //        IE.Visible = false;

    //        object RN = System.Reflection.Missing.Value;
    //        object URL = FilePath + FileNameHTML;
    //        IE.Navigate2(ref URL, ref RN, ref RN, ref RN, ref RN);


    //        Neevia.docCreator DC = new Neevia.docCreator();

    //        DC.doSleep(100);

    //        while ((IE.ReadyState != SHDocVw.tagREADYSTATE.READYSTATE_COMPLETE)
    //                 || (IE.Busy == true))
    //        {
    //            DC.doSleep(100);
    //        }

    //        DC.setParameter("DocumentOutputFormat", "PDF");
    //        DC.setParameter("DocumentOutputName", FileNamePDF);
    //        DC.setParameter("DocumentOutputFolder", FilePath);
    //        DC.setParameter("PDFAutoRotatePage", "All");



    //        int RVal = DC.startPrinting();
    //        string defPrinter = DC.getDefaultPrinter();
    //        DC.setDefaultPrinter(DC.newPrinterName());

    //        IE.ExecWB(SHDocVw.OLECMDID.OLECMDID_PRINT,
    //                  SHDocVw.OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER,
    //                  ref RN, ref RN);

    //        RVal = DC.create();

    //        IE.Quit();

    //        DC.setDefaultPrinter(defPrinter);
    //        RVal = DC.stopPrinting();

    //        IE = null;
    //        DC = null;


    //        File.Delete(FilePath + FileNameHTML);
    //        Response.Clear();
    //        Response.Buffer = true;

    //        FileNamePDF += ".pdf";

    //        Response.AppendHeader("content-disposition", "attachment; filename=" + FileNamePDF);
    //        Response.ContentType = "application/octet-stream";
    //        Response.WriteFile(FilePath + FileNamePDF);
    //        Response.End();
    //        // Response.Write("<B>Success!</B>");
    //    //}
    //    //catch (System.Runtime.InteropServices.COMException err)
    //    //{
    //    //    // Error handling code.

    //    //    Response.Write("<B>Failed!</B> " + err.Message + "<BR>");


    //    //}

    //}
    protected void btnSend0_Click(object sender, ImageClickEventArgs e)
    {
        PrintPDF(Session["UserMosad"].ToString());
        //PrintPDFdocCreator();
    }
    protected void btnFaxSend_Click(object sender, EventArgs e)
    {
        long RequirementID = 0;
        if (ViewState["UnitFaxMail"].ToString().IndexOf("+") < 0)
            ViewState["UnitFaxMail"] = "+" + ViewState["UnitFaxMail"].ToString().Trim();
        if (ViewState["RequirementID"] != null)
            RequirementID = long.Parse(ViewState["RequirementID"].ToString());
        SendMSMQ objMSMQ = new SendMSMQ();
        objMSMQ.SendMessage(ltrLetterBody.Text, int.Parse(Session["UserMosad"].ToString()), RequirementID, ViewState["UnitFaxMail"].ToString(), ViewState["LetterName"].ToString(), Session["UserName"].ToString(), int.Parse(ViewState["LetterID"].ToString()));
    }

    private void CheckAndCreatePDFLetter()
    {
        long RequirementID = 0;
        long.TryParse(ViewState["RequirementID"].ToString(), out RequirementID);
        if (RequirementID > 0)
        {

            string FileNameHTML = "PdfRejectLetterDoc_" + DateTime.Now.ToString("ddMMyyyy_HHmmss");
            string FileNamePDF = FileNameHTML + ".pdf";
            FileNameHTML += ".htm";

            blPDFFiles objblPDFFiles = new blPDFFiles();
            DataTable tblResult = objblPDFFiles.OTCreatePDFRejectLetter(RequirementID, FileNamePDF).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                if (int.Parse(tblResult.Rows[0]["isCreatePDF"].ToString()) == 1)
                {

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

                        StringBuilder sb = new StringBuilder();
                        StringWriter tw = new StringWriter(sb);
                        HtmlTextWriter hw = new HtmlTextWriter(tw);
                        contentarea.RenderControl(hw);

                        string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];

                        File.WriteAllText(FilePath + FileNameHTML, sb.ToString(), Encoding.UTF8);

                        // Convert to PDF.
                        oPrintJob.PrintOut(FilePath + FileNameHTML, FilePath + FileNamePDF);
                        File.Delete(FilePath + FileNameHTML);
                        File.Move(FilePath + FileNamePDF, tblResult.Rows[0]["PDFTargetPath"].ToString() + FileNamePDF);

                    }
                    catch (System.Runtime.InteropServices.COMException err)
                    {
                        // for error purpose with params 
                        Log4.ErrorFormat(" Error on create PDF File from HTML File by easyPDF RequirementID:{0},User:{1},ErrorDesc:{2}", RequirementID, Session["UserFullName"].ToString(), err.Message);

                    }
                }
            }

        }
    }



    private void SendFileToOT(DataTable tblResult)
    {
        if (tblResult.Rows.Count > 0)
        {
            OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
            string TableName = tblResult.Rows[0]["DocTableName"].ToString();
            foreach (DataRow LetterRow in tblResult.Rows)
            {
                long CurrentRow = 0;
                long.TryParse(LetterRow["NewDocID"].ToString(), out CurrentRow);
                objOT.RunOTProcess(CurrentRow, TableName);
                break;
            }
        }


    }

}
//"><img src="../SitePics/LogoMOR.jpg" /></span></p>
