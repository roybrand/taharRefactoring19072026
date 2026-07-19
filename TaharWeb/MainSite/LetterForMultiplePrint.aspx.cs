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
using EasyPDFProcessor;
using SelectPdf;
using ExpertPdf.HtmlToPdf;
public partial class MainSite_LetterForMultiplePrint : System.Web.UI.Page
{
   
    private void Page_PreRender(object sender, System.EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
            FormInit();

    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
           server control at run time. */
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 65, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["LetterID"] = Request["LetterID"];
        ViewState["ItemType"] = Request["ItemType"];   //  1- RequestID  ,2- requirementid ,3- RequirementMerukazID , 4- DTMID , 5-PayReminderMerukazID ,6 -WorkerID ,7 -ReminderPackNumber
        int ItemType=0;
        int.TryParse(ViewState["ItemType"].ToString(),out ItemType);
        ViewState["Mosad"] = Session["UserMosad"].ToString();
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        ViewState["PDFTempFilesList"]=null;
        DataTable tblItemsList = (DataTable)Session["LetterItemIDs"];
        DataSet dsResult = objblSysTablesGeneral.GetLetterPropsWithTemplate(int.Parse(ViewState["LetterID"].ToString()), false, int.Parse(ViewState["Mosad"].ToString()));
        if (tblItemsList != null)
        {
            string[] PDFTempFilesList = new string[tblItemsList.Rows.Count];
            ViewState["PDFTempFilesList"] = PDFTempFilesList;
            int RowIndex = 0;
            foreach (DataRow ItemRow in tblItemsList.Rows)
            {
                string LetterBody = "";

                switch (ItemType)
                {
                    case 1: Session["ParamsListMulti"] = "RequestID=" + ItemRow["ItemID"].ToString();
                        break;
                    case 2: Session["ParamsListMulti"] = "requirementid=" + ItemRow["ItemID"].ToString();
                        break;
                    case 3: Session["ParamsListMulti"] = "RequirementMerukazID=" + ItemRow["ItemID"].ToString();
                        break;
                    case 4: Session["ParamsListMulti"] = "DTMID=" + ItemRow["ItemID"].ToString();
                        break;
                    case 5: Session["ParamsListMulti"] = "PayReminderMerukazID=" + ItemRow["ItemID"].ToString();
                        break;
                    case 6: Session["ParamsListMulti"] = "WorkerID=" + ItemRow["ItemID"].ToString();
                        break;
                    case 7: Session["ParamsListMulti"] = "ReminderPackNumber=" + ItemRow["ItemID"].ToString();
                        break;
                    default:
                        break;
                }


                LetterBody = BuilDLetter(dsResult);
                ltrLetterBody.Text = BuildGeneralData(LetterBody, dsResult.Tables[2]);
                if (ltrLetterBody.Text.Length > 0)
                {
                    WriteLetterToHistory(ltrLetterBody.Text, long.Parse(ItemRow["ItemID"].ToString()), ItemType);

                }
                PrintPDF(RowIndex, Session["UserMosad"].ToString());
                ltrLetterBody.Text="";
                RowIndex++;
            }
          
            string FileNamePDF = "PdfFinalLetter_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";
            SendMultiplePDF(FileNamePDF);
        }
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

            string LogoURL = ""; // ConfigurationManager.AppSettings["Site"];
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
                ResultBody += "<div style=\"width:660px;text-align:right;margin-top:50px\">" + tblHeaderFooter.Rows[0]["LetterFooter"].ToString() + "</div>";
        }

        return ResultBody;
    }
   
    private string BuilDLetter(DataSet dsResult)
    {
        ViewState["LetterName"] = dsResult.Tables[0].Rows[0]["LetterName"].ToString();
        string LetterBody = "";
        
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

                        LetterBody = LetterBody.Replace(ParamName, FieldOnLetterValue);
                        Page.Controls.Remove(tmpControl);
                    }
                }

                DataTable tblResult = new DataTable();
                if (Viewname.Length > 0)
                {
                    char[] delimiter = new char[1] { ';' };
                    string[] ParamsArray = Session["ParamsListMulti"].ToString().Split(delimiter);
                    tblResult = objblSysTablesGeneral.GetParamValuesForLetter(Viewname, ParamsArray).Tables[0];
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
                            if (tblResult.Rows.Count > 0)
                            {
                                if (tblResult.Columns.Contains(ParamRow["RealDBFieldName"].ToString().Trim()))
                                {
                                    string Data = tblResult.Rows[0][ParamRow["RealDBFieldName"].ToString().Trim()].ToString();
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
      
        return LetterBody;
    }
    private void WriteLetterToHistory(string HTMLBody,long ItemID,int ItemType)
    {
        
        long RequestID = 0, RequirementID = 0, RequirementMerukazID = 0, DTMID = 0, PayReminderMerukazID = 0;
        int ReminderPackNumber = 0, WorkerID = 0;
        dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable Tbl_SugLettersRequestHistoryTable = new dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable();
        dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow Tbl_SugLettersRequestHistoryRow = Tbl_SugLettersRequestHistoryTable.NewTbl_SugLettersRequestHistoryRow();
        Tbl_SugLettersRequestHistoryRow.WorkerID = 0;

        switch (ItemType)
        {
            case 1: RequestID = ItemID;
                break;
            case 2: RequirementID = ItemID;
                    ViewState["RequirementID"] = RequirementID;
                break;
            case 3: RequirementMerukazID = ItemID;
                break;
            case 4: DTMID = ItemID;
                if (Session["CurrentDTMCode"] != null && DTMID == 0)
                {
                    long.TryParse(Session["CurrentDTMCode"].ToString(), out DTMID);
                    Session["CurrentDTMCode"] = 0;
                }
                break;
            case 5:  PayReminderMerukazID = ItemID;
                break;
            case 6: WorkerID = (int)ItemID;
                break;
            case 7:  ReminderPackNumber = (int)ItemID;
                    if (ReminderPackNumber > 0)
                    {
                        blRequests objblRequests = new blRequests();

                        Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
                        Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
                        Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
                        objblRequests.AddUnitReminderLtterToHistory(ReminderPackNumber, Tbl_SugLettersRequestHistoryRow);
                    }
                break;
            default:
                break;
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
                objblRequests.AddLetterToHistory(Tbl_SugLettersRequestHistoryRow);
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
            objblRequests.AddLetterToHistory(Tbl_SugLettersRequestHistoryRow);
        }

        else if (RequirementMerukazID > 0)
        {
            Tbl_SugLettersRequestHistoryRow.RequestID = RequirementMerukazID;
            Tbl_SugLettersRequestHistoryRow.RequirementID = 0;
            Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
            Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
            Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
            blRequests objblRequests = new blRequests();
            objblRequests.AddMerukazLetterToHistory(Tbl_SugLettersRequestHistoryRow, 1);
        }
        if (DTMID > 0)
        {
            Tbl_SugLettersRequestHistoryRow.RequestID = DTMID;
            Tbl_SugLettersRequestHistoryRow.RequirementID = 0;
            Tbl_SugLettersRequestHistoryRow.LetterCode = int.Parse(ViewState["LetterID"].ToString());
            Tbl_SugLettersRequestHistoryRow.HTMLBODY = HTMLBody;
            Tbl_SugLettersRequestHistoryRow.UserName = Session["UserName"].ToString();
            blRequests objblRequests = new blRequests();
            objblRequests.AddMerukazLetterToHistory(Tbl_SugLettersRequestHistoryRow, 2);
        }
    }


    private void PrintPDF(int RowIndex, string Usermosad)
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

            // Convert the HTML content to a PDF using ExpertPdf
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

            // Generate the PDF bytes from the HTML string
            byte[] pdfBytes = pdfConverter.GetPdfBytesFromHtmlString(htmlContent);

            // Save the PDF to the specified directory
            string FileNamePDF = "PdfMulLetter_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";
            string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];
            string FullFilePath = Path.Combine(FilePath, FileNamePDF);

            // Write the PDF bytes to file
            File.WriteAllBytes(FullFilePath, pdfBytes);

            // Update the ViewState with the PDF file path
            string[] PDFTempFilesList = (string[])ViewState["PDFTempFilesList"];
            PDFTempFilesList[RowIndex] = FullFilePath;
            ViewState["PDFTempFilesList"] = PDFTempFilesList;
        }
        catch (Exception ex)
        {
            // Error handling
            Response.Write("<B>Failed!</B> " + ex.Message + "<BR>");
        }
    }






    private void PrintPDFTest(int RowIndex)
    {
       

        try
        {
         
            StringBuilder sb = new StringBuilder();
            StringWriter tw = new StringWriter(sb);
            HtmlTextWriter hw = new HtmlTextWriter(tw);
            contentarea.RenderControl(hw);
            string FileNameHTML = "PdfMulLetter_" + DateTime.Now.ToString("ddMMyyyy_HHmmss");        
            FileNameHTML += ".htm";

            string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];

            File.WriteAllText(FilePath + FileNameHTML, sb.ToString(), Encoding.UTF8);


            string[] PDFTempFilesList = (string[])ViewState["PDFTempFilesList"];
            PDFTempFilesList[RowIndex] = FilePath + FileNameHTML;
            ViewState["PDFTempFilesList"] = PDFTempFilesList;
            Response.Clear();
            Response.Buffer = true;


            // Response.Write("<B>Success!</B>");
        }
        catch 
        {
            
        }

    }

    private void SendMultiplePDF(string FinalPDFFile)
    {
        string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];
        string[] PDFTempFilesList = (string[])ViewState["PDFTempFilesList"];
        PDFProcessor processor = new PDFProcessor();
        processor.MergeBatch(PDFTempFilesList, FilePath + FinalPDFFile);
       
        for (int i = 0; i < PDFTempFilesList.Length; i++)
		{
            File.Delete(PDFTempFilesList[i]);
		}

        Response.AppendHeader("content-disposition", "attachment; filename=" + FinalPDFFile);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(FilePath + FinalPDFFile);
        Response.End();
    }
   
}