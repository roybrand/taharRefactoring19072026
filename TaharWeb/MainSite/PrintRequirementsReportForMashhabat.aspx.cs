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
public partial class MainSite_PrintRequirementManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
        {
            if (Session["RequirementSearchParams"] != null)
            {
                FormInit();                              
            }
        }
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 51, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        BuildParams();
        GetData();
        
    }
    private void BuildParams()
    {
        DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];        
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManagePrint", true, true, tmpRow);
        if (inpFromDate.Text.Equals("01/01/1901"))
            inpFromDate.Text = "";
    }
    private void GetData()
    {
        if (Session["RequirementSearchResult"] != null)
        {
            DataView vResult = new DataView((DataTable)Session["RequirementSearchResult"]);
            //vResult.Sort = ViewState["SortOrder"].ToString();

            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
            
            grdResult.DataSource = vResult;
            grdResult.DataBind();

            if (grdResult.Rows.Count > 0)
            {
                lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count + " דרישות ";                
            }
            else
                lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";
        }               
    }

    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {
        BuildExcelNew();
       // BuildExcelOld();
    }

    private void BuildExcelNew()
    {
      
       string[] ReportHeaderTitles = new string[] {  "מספר דת''מ" ,"מספר דרישה" , "ת.ז" , "שם מטופל" ,
                                                       "תאריך לידה" , "תאריך פנייה" , "מספר פנייה" ,"תאריך חותמת" ,"מרפאה" ,
                                                      "סוג תיק" , "שם רופא" , "סטטוס"  };
        string[] ReportHeaderTypes = new string[] { "n0" ,"t" ,"t" ,"t" ,
                       "d" ,"d" ,"t" , "d" ,"t" ,
                       "t" ,"t" ,"t"  };

        blRequirements objReuirement = new blRequirements();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];

        objReuirement.GetRequirementsForMashhabatExcel(RequirementsForSearchRow, Session["UserName"].ToString());

        Response.Clear();
        Response.Buffer = true;
        string fileName = "RequirementsReportForMashhabat.xlsx", filePath = "";
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFile(fileName, Session["UserName"].ToString(), out fileName, 7);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }
    private void BuildExcelOld()
    {
        //DataTable tblRequirements = (DataTable)Session["RequirementSearchResult"];

        //DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];

        //DataView vResult = new DataView(tblRequirements);
        ////vResult.Sort = ViewState["SortOrder"].ToString();

        //string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
        //                        + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
        //                        + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
        //                        + " </style>";
        //string ReportBody = "";

        //string gvTable = "";

        //Response.Clear();
        //Response.Buffer = true;

        //gvTable += "<table>" +
        //            "<tr>" +
        //            "<td>מספר דת''מ</td>" +
        //            "<td>מספר דרישה</td>" +
        //            "<td>ת.ז</td>" +
        //            "<td>שם מטופל</td>" +
        //            "<td>תאריך לידה</td>" +
        //            "<td>תאריך פנייה</td>" +
        //            "<td>מספר פנייה</td>" +
        //            "<td>תאריך חותמת</td>" +
        //            "<td>מרפאה</td>" +
        //            "<td>סוג תיק</td>" +
        //            "<td>שם רופא</td>" +
        //            "<td>סטטוס</td>" +
        //            "</tr>";

        //foreach (DataRowView row in vResult)
        //{
        //    gvTable += "<tr>" +
        //                "<td>" + row["DTMNumber"] + "</td>" +
        //                "<td>" + row["FullRequirementNumber"] + "</td>" +
        //                "<td>" + row["TZnumber"] + "</td>" +
        //                "<td>" + row["FullPaceintName"] + "</td>" +
        //                "<td>" + row["BirthDate"] + "</td>" +
        //                "<td>" + row["ReceiveDate"] + "</td>" +
        //                "<td>" + row["RequesterSimuhin"] + "</td>" +
        //                "<td>" + row["RequestSignDate"] + "</td>" +
        //                "<td>" + row["ClinicName"] + "</td>" +
        //                "<td>" + row["FileTypeDesc"] + "</td>" +
        //                "<td>" + row["DoctorName"] + "</td>" +
        //                "<td>" + row["StatusInnerDescMashhabat"] + "</td>" +
        //                "</tr>";
        //}

        //gvTable += "</table>";

        //Response.ContentType = "application/vnd.ms-excel";
        //Response.AppendHeader("Content-Disposition", "filename=RequirementsReportForMashhabat" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
        //Response.ContentEncoding = Encoding.UTF8;
        //ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vm\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
        //ReportBody += style + "<body>";
        //ReportBody += "<table><tr><td colspan=9></td></tr><tr><td colspan=9></td></tr></table>";
        //ReportBody += gvTable;
        //ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);
        //ReportBody += "</body></html>";
        //Response.Write(ReportBody);
        //Response.End();
    }
   
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
        PrintReportHeader1.SetIsPDF(true);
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

            // Convert the HTML content to PDF and get the result as a byte array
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


    protected void btnBuidPDF_Click(object sender, EventArgs e)
    {
        PrintPDF(Session["UserMosad"].ToString());
    }
}

