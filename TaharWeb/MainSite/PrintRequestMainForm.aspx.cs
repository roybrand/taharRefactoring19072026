using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using System.Text;
using System.Text.RegularExpressions;
using EasyPDFConverter;
using EasyPDFLoader;
using EasyPDFPrinter;
using System.IO;
using System.Collections;
using DALLibrary.DataSets;
using SelectPdf;
using ExpertPdf.HtmlToPdf;
public partial class MainSite_PrintRequestMainForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
            FormInit();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 20, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
       if (Request["RequestID"] != null)
        {
            ViewState["CurrentRequestID"] = Request["RequestID"];
            SetDataOnPage(true);

        }
        else
            Response.Write("<script>window.close()</script>");

    }
    private void SetDataOnPage(bool isRowExist)
    {
        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        int RequesterGroup = 0;
      //  trPayRequester.Visible = false;
        if (isRowExist)
        {
            dsResult = objRequest.GetRequestGeneralProperites(long.Parse(ViewState["CurrentRequestID"].ToString()));
            RequesterGroup = int.Parse(dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString());
            PrintRequestRequirementsList.RequestID = int.Parse(ViewState["CurrentRequestID"].ToString());
            //PrintRequestDeptsInfo.RequesterCode = int.Parse(dsResult.Tables[0].Rows[0]["RequesterCode"].ToString());
            //PrintRequestAttachments.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            //PrintRequestAddtionalRequests.TZNumber = long.Parse(dsResult.Tables[0].Rows[0]["TZNumber"].ToString());
            //PrintRequestAddtionalRequests.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            PrintRequestRequirementsList.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
           // PrintRequestThreatmentSteps.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
           // PrintRequestGeneralInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
           // PrintRequestAttachments.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());

        }

        DataSet dsDPTables = objRequest.GetRequestGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterGroup, long.Parse(ViewState["CurrentRequestID"].ToString()));
        //PageBuilding.BindCombosAndListsToPage(this, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(this, "PrintRequestMainForm", isRowExist, true, isRowExist ? dsResult.Tables[0].Rows[0] : null);
        //if (Utils.isInteger(inpTZNumber.Text))
        //    PrintRequestDemographyInfo.TZNumber = long.Parse(inpTZNumber.Text);
        //else
        //    PrintRequestDemographyInfo.TZNumber = 0;

        //if (isRowExist)
        //{
        //    trPayRequester.Visible = dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString().Equals("5");
        //}
    }
    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {


        BuildExcelNew();
        //BuildExcelOld();

    }
    private void BuildExcelNew()
    {
        string[] ReportHeaderTitles = new string[] {  "דרישה" ,"יחידה" , "סוג תיק" , "מתאריך" ,
                                                        "עד תאריך" , "סטטוס פנימי"  };
        string[] ReportHeaderTypes = new string[] { "n0" ,"t" ,"t" ,"d"  ,
                                                     "d" ,"t" };
        

        blRequirements objReuirement = new blRequirements();
        dsRequestsForSearch.RequestForSearchParamsDataTable tblTemp = new dsRequestsForSearch.RequestForSearchParamsDataTable ();
        dsRequestsForSearch.RequestForSearchParamsRow ReqSearchRow = tblTemp.NewRequestForSearchParamsRow();
        ReqSearchRow.RequestNumber = inpRequestNumber.Text;
        ReqSearchRow.RequesterGroupDesc = inpRequesterGroup.Text;
        ReqSearchRow.RequesterDesc = inpRequester.Text;
        ReqSearchRow.FirstName= inpFirstName.Text;
        ReqSearchRow.LastName = inpLastName.Text;
        ReqSearchRow.TZNumber = long.Parse(inpTZNumber.Text);
        ReqSearchRow.CheckDigit = int.Parse(inpCheckNumber.Text);
        ReqSearchRow.RequesterSimuhin = inpSimuhin.Text;

        blRequirements objblRequirements = new blRequirements();
        objblRequirements.BuildRequirementsListForRequestExcel(long.Parse(ViewState["CurrentRequestID"].ToString()), Session["UserName"].ToString());

        Response.Clear();
        Response.Buffer = true;
        string fileName = "RequestReport.xlsx", filePath = "";
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFileMoreData(fileName, Session["UserName"].ToString(), out fileName, 10, Session["UserFullName"].ToString(), Session["UserMosadName"] != null ? Session["UserMosadName"].ToString() : "", ReqSearchRow);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }

    private void BuildExcelOld()
    {
    //    string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
    //                            + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
    //                            + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
    //                            + " </style>";
    //    string ReportBody = "";

    //    Response.Clear();
    //    Response.Buffer = true;

    //    Response.ContentType = "application/vnd.ms-excel";
    //    Response.AppendHeader("Content-Disposition", "filename=RequestReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
    //    Response.ContentEncoding = Encoding.UTF8;
    //    ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
    //    ReportBody += style + "<body>";
    //    System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
    //    System.IO.StringWriter oStringWriter1 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter1 = new System.Web.UI.HtmlTextWriter(oStringWriter1);
    //    System.IO.StringWriter oStringWriter2 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter2 = new System.Web.UI.HtmlTextWriter(oStringWriter2);

    //    System.IO.StringWriter oStringWriter3 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter3 = new System.Web.UI.HtmlTextWriter(oStringWriter3);

    //    System.IO.StringWriter oStringWriter4 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter4 = new System.Web.UI.HtmlTextWriter(oStringWriter4);

    //    System.IO.StringWriter oStringWriter5 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter5 = new System.Web.UI.HtmlTextWriter(oStringWriter5);
    //    //HtmlForm myForm = new HtmlForm();
    //    //myForm.Controls.Add(divDoc);
    //    PrintReportHeader1.RenderControl(oHtmlTextWriter2);
    //    ReportBody += oStringWriter2.ToString();
    //    // ReportBody += "<table ><tr><td  colspan=9 style=\"text-align:center;font-weight:bold\"></td></tr><tr><td colspan=9 style=\"text-align:center;font-weight:bold\">רשימת בקשות</td></tr></table>";
    //    tblParams.RenderControl(oHtmlTextWriter);
    //    ReportBody += oStringWriter.ToString();
    //    ReportBody += "<table ><tr><td  colspan=9></td></tr><tr><td colspan=9></td></tr></table>";
    //    //  PrintRequestGeneralInfo.RenderControl(oHtmlTextWriter1);
    //    ReportBody += oStringWriter1.ToString();

    //    PrintRequestRequirementsList.RenderControl(oHtmlTextWriter3);
    //    ReportBody += oStringWriter3.ToString();

    //    //PrintRequestThreatmentSteps.RenderControl(oHtmlTextWriter4);
    //    ReportBody += oStringWriter4.ToString();

    //    //  PrintRequestDemographyInfo.RenderControl(oHtmlTextWriter5);
    //    ReportBody += oStringWriter5.ToString();
    //    // ReportBody += "<table ><tr><td>סה''כ בקשות</td><td colspan=8 style=\"text-align:right\">" + grdResult.Rows.Count + "</td></tr></table>";

    //    ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);

    //    ReportBody += "</body></html>";
    //    Response.Write(ReportBody);
    //    Response.End();


    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
        PrintReportHeader1.SetIsPDF(true);
    }
     protected void btnBuidPDF_Click(object sender, EventArgs e)
    {
        PrintPDF(Session["UserMosad"].ToString());
    }
    private void PrintPDF(string Usermosad)
    {
        try
        {
            // Generate the HTML content from the DivMain control
            StringBuilder sb = new StringBuilder();
            using (StringWriter tw = new StringWriter(sb))
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(tw))
                {
                    DivMain.RenderControl(hw);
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

            // Convert the HTML content to a PDF and get the result as a byte array
            byte[] pdfBytes = pdfConverter.GetPdfBytesFromHtmlString(htmlContent);

            // Save the PDF to the specified directory
            string FileNamePDF = "PdfPrintDTMsManage_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";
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



}
