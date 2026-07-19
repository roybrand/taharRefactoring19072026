using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using EasyPDFConverter;
using EasyPDFLoader;
using EasyPDFPrinter;
using System.IO;
using System.Collections;
using SelectPdf;
using ExpertPdf.HtmlToPdf;
public partial class MainSite_PrintDTmListForRequester : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 49, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["PrintMode"] = Request["PrintMode"];
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        GetData();
    }

    private void GetData()
    {

        dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
        dsDTMs.DTMSearchParamsRow myRow = (dsDTMs.DTMSearchParamsRow)dtmTableParams.Rows[0];
        ViewState["SortOrder"] = "DTMCode desc";
      
        inpDateType.Text = myRow.DateTypeDesc;
        inpDTmStatus.Text = myRow.StatusDesc;
        inpFromDate.Text = myRow.FromDate.ToString("dd/MM/yyyy");
        inpToDate.Text = myRow.ToDate.ToString("dd/MM/yyyy");
        inpPaymentSug.Text = myRow.PaymentSugDesc;
        inpReportType.Text = myRow.ReportTypeDesc;
        inpRequesterDesc.Text = myRow.RequesterName;
        inpRequesterGroup.Text = myRow.RequesterGroupDesc;
        inpSearchBy.Text = myRow.SearchTypeDesc;
        inpSearchValue.Text = myRow.SearchValue;
        inpSumFrom.Text = myRow.SumFrom.ToString("N2");
        inpSumTo.Text = myRow.SumTo.ToString("N2");
        inpSumType.Text = myRow.SumTypeDesc;

        switch (myRow.ReportType)
        {
            case 1: if (ViewState["PrintMode"].ToString().Equals("1"))
                    ViewState["TDQty"] = 8;
                else
                {
                    ViewState["TDQty"] = 17;
                }
                break;
            case 2: ViewState["TDQty"] = 22;
                break;
            default: ViewState["TDQty"] = 8;
                break;
        }
        

        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetDTMForRequester(myRow.RequesterRowID, myRow.Status, myRow.SearchValue, myRow.SearchType, myRow.MosadCode, myRow.DateType, myRow.FromDate, myRow.ToDate, myRow.SumType, myRow.SumFrom, myRow.SumTo, myRow.PaymentSug, myRow.RequesterGroup,0).Tables[0];
        ViewState["tblResult"]= tblResult;
        SetDataOnGrid();

      
        
    }
    private void SetDataOnGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["tblResult"]);
        if (ViewState["PrintMode"].ToString().Equals("1"))  // choosen dtms filter 
        { 
            string DTMList=Session["DTMList"].ToString();
            if(DTMList.Length>0)
                vResult.RowFilter = " DTMCode in (" + DTMList + ")";
        }
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = "מוצגים " + vResult.Count + " דרישות תשלום ";
            decimal TotalSum = 0;
            decimal RowSum = 0;
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                decimal.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString(), out RowSum);
                TotalSum +=RowSum ;
            }
            inpTotalPay.Text = TotalSum.ToString("N");
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות תשלום בתחום המבוקש";
        }



    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
        PrintReportHeader1.SetIsPDF(true);
    }

    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {
        dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
        dsDTMs.DTMSearchParamsRow myRow = (dsDTMs.DTMSearchParamsRow)dtmTableParams.Rows[0];
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetDTMForRequester(myRow.RequesterRowID, myRow.Status, myRow.SearchValue, myRow.SearchType, myRow.MosadCode, myRow.DateType, myRow.FromDate, myRow.ToDate, myRow.SumType, myRow.SumFrom, myRow.SumTo, myRow.PaymentSug, myRow.RequesterGroup, myRow.ReportType).Tables[0];
        DataView vResult = new DataView(tblResult);
        if (ViewState["PrintMode"].ToString().Equals("1"))  // choosen dtms filter 
        {
            string DTMList = Session["DTMList"].ToString();
            if (DTMList.Length > 0)
                vResult.RowFilter = " DTMCode in (" + DTMList + ")";
        }
        vResult.Sort = ViewState["SortOrder"].ToString();

        string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
                       + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
                       + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
                       + " td.numstyle  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
                       + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
                       + " mso-number-format:\"#,##0.00\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
                       + " </style>";
            //" <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
            //                    + " font-style:normal;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
            //                    + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
            //                    + " </style>";

             
        string ReportBody = "";
        string gvTable = "";

        Response.Clear();
        Response.Buffer = true;



        gvTable += "<table>" ;
        switch (int.Parse(ViewState["TDQty"].ToString()))
        {
            case 8:
                   gvTable +="<tr><td>מס' דת''מ</td>" +
                       "<td>סוג</td>" +
                       "<td>גורם מבקש</td>" +
                       "<td>ת. דת''מ</td>" +
                       "<td>סכום לתשלום</td>" +
                       "<td>סכום שולם</td>" +
                       "<td>יתרת חוב</td>" +
                       "<td>סטטוס עדכני</td></tr>";
                   foreach (DataRowView row in vResult)
                   {

                       gvTable += "<tr>" +
                       "<td>" + row["DTMNumberMosad"] + "</td>" +
                       "<td>" + row["PaymentSug"] + "</td>" +
                       "<td>" + row["RequesterName"] + "</td>" +
                       "<td>" + DateTime.Parse(row["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy") + "</td>" +
                       "<td class=\"numstyle\">" + row["TotalSumToPay"] + "</td>" +
                       "<td class=\"numstyle\">" + row["TotalSumPayed"] + "</td>" +
                       "<td class=\"numstyle\">" + row["TotalSumDebt"] + "</td>" +
                       "<td>" + row["DTMStatusDesc"] + "</td>" +
                        "</tr>";
                   }

                break;
            case 17: gvTable += "<tr><td>מס' דת''מ</td>" +
                     "<td>סוג</td>" +
                     "<td>קבוצת גורם</td>" +
                     "<td>גורם מבקש</td>" +
                     "<td>איש קשר</td>" +
                     "<td>אסמכתא</td>" +
                     "<td>כתובת</td>" +
                     "<td>טלפון</td>" +
                     "<td>פקס</td>" +
                     "<td>ת. דת''מ</td>" +
                     "<td>מספר תיקים</td>" +
                     "<td>סכום דת''מ</td>" +
                     "<td>סכום שולם</td>" +
                     "<td>יתרת חוב</td>" +
                     "<td>סטטוס עדכני</td>"+
                     "<td>ת.ז.</td>" +
                     "<td>שם</td>" +
                     "</tr>";
                foreach (DataRowView row in vResult)
                {

                    gvTable += "<tr>" +
                    "<td>" + row["DTMNumberMosad"] + "</td>" +
                    "<td>" + row["PaymentSug"] + "</td>" +
                    "<td>" + row["GroupDesc"] + "</td>" +
                    "<td>" + row["RequesterName"] + "</td>" +
                    "<td>" + row["ContactPersonName"] + "</td>" +
                     "<td>" + row["RequesterSimuhin"] + "</td>" +
                    "<td>" + row["RequesterAddress"] + "</td>" +
                    "<td>" + row["RequesterPhone"] + "</td>" +
                    "<td>" + row["RequesterFax"] + "</td>" +
                    "<td>" + DateTime.Parse(row["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy") + "</td>" +
                    "<td>" + row["RequestedFilesQty"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumToPay"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumPayed"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumDebt"] + "</td>" +
                    "<td>" + row["DTMStatusDesc"] + "</td>" +
                    "<td>" + row["TZNumber"] + "</td>" +
                    "<td>" + row["FullName"] + "</td>" +
                     "</tr>";
                }

                break;
            case 22:
                gvTable += "<tr><td>מס' דת''מ</td>" +
                     "<td>סוג</td>" +
                     "<td>קבוצת גורם</td>" +
                     "<td>גורם מבקש</td>" +
                     "<td>איש קשר</td>" +
                     "<td>אסמכתא</td>" +
                     "<td>כתובת</td>" +
                     "<td>טלפון</td>" +
                     "<td>פקס</td>" +
                     "<td>ת. דת''מ</td>" +
                     "<td>מספר תיקים</td>" +
                     "<td>סכום דת''מ</td>" +
                     "<td>סכום שולם</td>" +
                     "<td>יתרת חוב</td>" +
                     "<td>סטטוס עדכני</td>"+
                     "<td>ת.ז.</td>" +
                     "<td>שם</td>" +
                     "<td>מחוז</td>" +
                     "<td>מס' דרישה</td>" +
                     "<td>ת.דרישה</td>" +
                     "<td>שם מרפראה</td>" +
                     "<td>חוב בדרישה</td>" +
                     "</tr>";
                foreach (DataRowView row in vResult)
                {

                    gvTable += "<tr>" +
                    "<td>" + row["DTMNumberMosad"] + "</td>" +
                    "<td>" + row["PaymentSug"] + "</td>" +
                    "<td>" + row["GroupDesc"] + "</td>" +
                    "<td>" + row["RequesterName"] + "</td>" +
                    "<td>" + row["ContactPersonName"] + "</td>" +
                    "<td>" + row["RequesterSimuhin"] + "</td>" +
                    "<td>" + row["RequesterAddress"] + "</td>" +
                    "<td>" + row["RequesterPhone"] + "</td>" +
                    "<td>" + row["RequesterFax"] + "</td>" +
                    "<td>" + DateTime.Parse(row["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy") + "</td>" +
                    "<td>" + row["RequestedFilesQty"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumToPay"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumPayed"] + "</td>" +
                    "<td class=\"numstyle\">" + row["TotalSumDebt"] + "</td>" +
                    "<td>" + row["DTMStatusDesc"] + "</td>" +
                    "<td>" + row["TZNumber"] + "</td>" +
                    "<td>" + row["FullName"] + "</td>" +
                     "<td>" + row["MosadName"] + "</td>" +
                     "<td>" + row["FullRequirementNumber"] + " </td>" +
                     "<td>" + DateTime.Parse(row["RequirementDate"].ToString()).ToString("dd/MM/yyyy")  + "</td>" +
                     "<td> " + row["UnitDesc"] + "</td>" +
                     "<td class=\"numstyle\">" + row["RemainToPay"] + " </td>" +
                     "</tr>";
                }
                break;
            default:
                break;
        }
                      
           
        gvTable += "</table>";

        Response.ContentType = "application/vnd.ms-excel";
        Response.AppendHeader("Content-Disposition", "filename=DTMReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
        Response.ContentEncoding = Encoding.UTF8;
        ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
        ReportBody += style + "<body>";
        System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
        System.IO.StringWriter oStringWriter1 = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter oHtmlTextWriter1 = new System.Web.UI.HtmlTextWriter(oStringWriter1);
        //System.IO.StringWriter oStringWriter2 = new System.IO.StringWriter();
       // System.Web.UI.HtmlTextWriter oHtmlTextWriter2 = new System.Web.UI.HtmlTextWriter(oStringWriter2);
        //HtmlForm myForm = new HtmlForm();
        //myForm.Controls.Add(divDoc);
        //PrintReportHeader1.RenderControl(oHtmlTextWriter2);
       // ReportBody += oStringWriter2.ToString();
        ReportBody += "<table ><tr><td  colspan=" + ViewState["TDQty"].ToString() + " style=\"text-align:center;font-weight:bold\"></td></tr><tr><td colspan=" + ViewState["TDQty"].ToString() + " style=\"text-align:center;font-weight:bold\">רשימת דרישות תשלום</td></tr></table>";
        //tblParams.RenderControl(oHtmlTextWriter);        
        ReportBody += oStringWriter.ToString();
        //ReportBody += "<table ><tr><td  colspan=10></td></tr><tr><td colspan=10></td></tr></table>";
        ReportBody += gvTable;

        //grdResult.RenderControl(oHtmlTextWriter1);
        ReportBody += oStringWriter1.ToString();
        ReportBody += "<table ><tr><td >סה''כ לתשלום</td><td colspan="+(int.Parse(ViewState["TDQty"].ToString())-1).ToString() + " style=\"text-align:right\">" + inpTotalPay.Text + "</td></tr></table>";

        ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);

        ReportBody += "</body></html>";
        Response.Write(ReportBody);
        Response.End();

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





}