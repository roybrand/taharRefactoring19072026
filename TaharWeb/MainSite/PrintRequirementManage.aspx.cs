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
using DALLibrary.DataSets;
using EasyPDFConverter;
using EasyPDFLoader;
using EasyPDFPrinter;
using System.IO;
using SelectPdf;
//using SelectPdf;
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

        tmpRow["FileTypeDesc"] = tmpRow["FileTypeDesc"].ToString().Replace(",", ",<br/>");
        tmpRow["StatusInnerDesc"] = tmpRow["StatusInnerDesc"].ToString().Replace(",", ",<br/>");


        string AdditionalSort = "";
        if (tmpRow["OrderByText"].ToString().Length > 0 && tmpRow["ViewType"].ToString() == "0")
            AdditionalSort = tmpRow["OrderByText"].ToString();

        if (tmpRow["ViewType"].ToString() == "2")
        {
            ((BoundField)grdMerukaz.Columns[1]).DataField = "UnitDesc";
            grdMerukaz.Columns[1].HeaderText = "מרפאה/יחידה";
            ViewState["SortOrder"] = "UnitDesc";
        }
        else
            if (tmpRow["ViewType"].ToString() == "3")
            {
                ((BoundField)grdMerukaz.Columns[1]).DataField = "RequesterName";
                grdMerukaz.Columns[1].HeaderText = "גורם מבקש";
                ViewState["SortOrder"] = "RequesterName";
            }
            else
            {
                ViewState["SortOrder"] = "UnitDesc";
            }
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManagePrint", true, true, tmpRow);

        tmpRow["FileTypeDesc"] = tmpRow["FileTypeDesc"].ToString().Replace(",<br/>", ",");
        tmpRow["StatusInnerDesc"] = tmpRow["StatusInnerDesc"].ToString().Replace(",<br/>", ",");        
    }
    private void GetData()
    {
        if (Session["RequirementSearchResult"] != null)
        {
            DataView vResult = new DataView((DataTable)Session["RequirementSearchResult"]);
            vResult.Sort = ViewState["SortOrder"].ToString();

            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];

            if (tmpRow["ViewType"].ToString().Equals("1"))
            {
                grdResult.DataSource = vResult;
                grdResult.DataBind();
                grdMerukaz.Visible = false;
                grdResult.Visible = true;
                //string FirstColumnValue = "";
                if (grdResult.Rows.Count > 0)
                {
                    lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count + " דרישות ";
                    //foreach (GridViewRow myRow in grdResult.Rows)
                    //{
                    //    if (FirstColumnValue.Equals(myRow.Cells[8].Text))
                    //        myRow.Cells[8].Text = "";
                    //    else
                    //        FirstColumnValue = myRow.Cells[8].Text;
                    //}
                }
                else
                    lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";
            }
            else
            {
                grdMerukaz.DataSource = vResult;
                grdMerukaz.DataBind();
                grdMerukaz.Visible = true;
                grdResult.Visible = false;
                if (grdMerukaz.Rows.Count > 0)
                {
                    //int TotalRequirements = 0;
                    DataTable dtResult = vResult.ToTable();
                    var TotalRequirements = dtResult.AsEnumerable().Sum(x => x.Field<int>("RowQty"));
                    lblSearchResult.Text = "נמצאו " + vResult.Count + " רשומות (" + TotalRequirements + " דרישות)";
                    
                    /*foreach (GridViewRow myRow in grdMerukaz.Rows)
                    {
                        TotalRequirements += int.Parse(grdMerukaz.DataKeys[myRow.RowIndex].Values[0].ToString());
                    }
                    lblSearchResult.Text = "נמצאו " + TotalRequirements + " רשומות ";*/
                }
                else
                    lblSearchResult.Text = "לא נמצא מידע בתחום הנבחר";
            }
            
            
        
        }
        else
            lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";
       
    }
    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {
        // all logic has been moved to the ExcelRequirementsManage.aspx in ExcelReportsPages folder 

      
    }
    //protected void btnBuildExcel_Click(object sender, EventArgs e)
    //{   
        
     
    //    DataTable tblRequirements = (DataTable)Session["RequirementSearchResult"];

    //    DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];

    //    DataView vResult = new DataView(tblRequirements);
    //    //vResult.Sort = ViewState["SortOrder"].ToString();

    //    string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
    //                            + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
    //                            + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
    //                            + " td.numstyle  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
    //                            + " font-style:bold;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
    //                            + " mso-number-format:\"#,##0.00\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
    //                            + " </style>";
    //    string ReportBody = "";

    //    string gvTable = "";

    //    Response.Clear();
    //    Response.Buffer = true;

    //    gvTable += "<table>" +
    //                "<tr>";

    //    if (tmpRow["ViewType"].ToString() == "1")
    //    {
    //        gvTable += "<td>מוסד</td>" +
    //                   "<td>מינהלת</td>" +
    //                   "<td>יחידה</td>" +
    //                   "<td>קוד יחידה קליקס</td>" +
    //                   "<td>מספר טלפון מרפאה</td>" +
    //                   "<td>מספר פקס מרפאה</td>" +
    //                   "<td>הערה ליחידה</td>" +
    //                   "<td>קבוצת גורם מבקש</td>" +
    //                   "<td>גורם מבקש</td>" +
    //                   "<td>הערה לגורם מבקש</td>" +
    //                   "<td>אסמכתא</td>" +
    //                   "<td>דחיפות</td>" +
    //                   "<td>תאריך הגעה</td>" +
    //                   "<td>ת.ז</td>" +
    //                   "<td>שם מטופל</td>" +
    //                   "<td>תאריך לידה</td>" +
    //                   "<td>חבר בכללית</td>" +
    //                   "<td>סוג תיק</td>" +
    //                   "<td>מערכת לתיעוד</td>" +
    //                   "<td>סטטוס בקשה</td>" +
    //                   "<td>סטטוס דרישה</td>" +
    //                   "<td>סטטוס דרישה פנימי</td>" +
    //                   "<td>תאריך סטטוס דרישה פנימי</td>" +
    //                   "<td>סוג תעריף</td>" +
    //                   "<td>תאור סוג תעריף</td>" +
    //                   "<td>חודש תשלום</td>" +
    //                   "<td>מספר דרישת תשלום</td>" +
    //                   "<td>תאריך דרישת תשלום</td>" +
    //                   "<td>כתובת למשלוח</td>" +
    //                   "<td>שם רופא</td>" +
    //                   "<td>תאריך הקלדת בקשה</td>" +
    //                   "<td>תאריך בקשה</td>" +
    //                   "<td>תאריך הזנת דרישה</td>" +
    //                   "<td>תאריך אירוע</td>" +
    //                   "<td>תאריך חותמת</td>" +
    //                   "<td>סיבת בקשה</td>" +
    //                   "<td>סיבת הנחה</td>" +
    //                   "<td>סכום הנחה</td>" +
    //                   "<td>סכום לתשלום</td>" +
    //                   "<td>סכום ששולם</td>" +
    //                   "<td>תאריך תשלום</td>" +
    //                   "<td>יתרת חוב</td>" +
    //                   "<td>מספר קבלה</td>" +
    //                   "<td>תאריך ביטול</td>" +
    //                   "<td>סיבת ביטול</td>" +
    //                   "<td>שם מקליד הדרישה</td>" +
    //                   "<td>מספר בקשה</td>" +
    //                   "<td>מספר דרישה</td>" +
    //                   "<td>הערה</td>";                                        
    //    }

    //    if (tmpRow["ViewType"].ToString() == "2")
    //    {
    //        gvTable += "<td>מספר דרישות</td>" +
    //                   "<td>מרפאה/יחידה</td>";
    //    }

    //    if (tmpRow["ViewType"].ToString() == "3")
    //    {
    //        gvTable += "<td>מספר דרישות</td>" +
    //                   "<td>גורם מבקש</td>";
    //    }

    //    gvTable += "</tr>";

    //    foreach (DataRowView row in vResult)
    //    {
    //        gvTable += "<tr>";

    //        if (tmpRow["ViewType"].ToString() == "1")
    //        {
    //            gvTable += "<td>" + row["RequirementMosadName"] + "</td>" +
    //                    "<td>" + row["ShemMinhelet"] + "</td>" +
    //                    "<td>" + row["UnitDesc"] + "</td>" +
    //                    "<td>" + row["UnitCodeClicks"] + "</td>" +
    //                    "<td>" + row["PhoneNo"] + "</td>" +
    //                    "<td>" + row["FaxNo"] + "</td>" +
    //                    "<td>" + row["CommentToUnit"] + "</td>" +
    //                    "<td>" + row["GroupDesc"] + "</td>" +
    //                    "<td>" + row["RequesterName"] + "</td>" +
    //                    "<td>" + row["CommentToRequester"] + "</td>" +
    //                    "<td>" + row["RequesterSimuhin"] + "</td>" +
    //                    "<td>" + row["PaymentDesc"] + "</td>";
                        
    //                    if (row["ClientRecievingDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["ClientRecievingDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    gvTable += "<td>" + row["FullTZNumber"] + "</td>" +
    //                               "<td>" + row["FullPaceintName"] + "</td>";
                        
    //                    if (row["BirthDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["BirthDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }                        
                        
    //                    if(row["ZakautCode"].ToString() == "1")
    //                    {
    //                        gvTable += "<td>כן</td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>לא</td>";
    //                    }

    //                    gvTable +=  "<td>" + row["FileTypeDesc"] + "</td>" +
    //                                "<td>" + row["SugMirpaaMikumFileGroupDesc"] + "</td>" +
    //                                "<td>" + row["RequestStatusDesc"] + "</td>" +
    //                                "<td>" + row["StatusDesc"] + "</td>" +
    //                                "<td>" + row["InnerStatusDesc"] + "</td>";

    //                    if (row["StatusDateTime"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["StatusDateTime"].ToString()).Date.ToString("dd/MM/yyyy") + "</td>";                            
    //                    }

    //                    gvTable +=  "<td>" + row["PaymentType"] + "</td>" +
    //                                "<td>" + row["TaarifTypeName"] + "</td>" +
    //                                "<td>" + row["PaymentMonth"] + "</td>" +
    //                                "<td>" + row["DTMNumber"] + "</td>";

    //                    if (row["DTMDevelopeDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    gvTable += "<td>" + row["PatientAddress"] + "</td>" +
    //                               "<td>" + row["DoctorDetails"] + "</td>";

    //                    if (row["RequestCreateDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["RequestCreateDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    if (row["ReceiveDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["ReceiveDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    if (row["CreateDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["CreateDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    if (row["EventDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["EventDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    if (row["RequestSignDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["RequestSignDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    gvTable += "<td>" + row["RequestReasonDesc"] + "</td>" +
    //                                "<td>" + row["DiscountReason"] + "</td>" +
    //                                "<td class=\"numstyle\">" + row["TotalDiscount"] + "</td>" +
    //                                "<td class=\"numstyle\">" + row["TotalPayment"] + "</td>" +
    //                                "<td class=\"numstyle\">" + row["Payed"] + "</td>";

    //                    if (row["PaymentDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["PaymentDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    gvTable += "<td class=\"numstyle\">" + row["RemainToPay"] + "</td>" +
    //                                "<td>" + row["ReceiptNo"] + "</td>";

    //                    if (row["DeleteDate"].ToString().Equals(""))
    //                    {
    //                        gvTable += "<td></td>";
    //                    }
    //                    else
    //                    {
    //                        gvTable += "<td>" + DateTime.Parse(row["DeleteDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
    //                    }

    //                    gvTable += "<td>" + row["DeleteReasonDesc"] + "</td>" +
    //                                "<td>" + row["UpdateUserName"] + "</td>" +
    //                                "<td>" + row["FullRequestNumber"] + "</td>" +
    //                                "<td>" + row["RequirementNumber"] + "</td>" +
    //                                "<td>" + row["Comments"] + "</td>";                                    
    //        }

    //        if (tmpRow["ViewType"].ToString() == "2")
    //        {
    //            gvTable += "<td>" + row["UnitDesc"] + "</td>" +
    //                    "<td>" + row["RowQty"] + "</td>";
    //        }

    //        if (tmpRow["ViewType"].ToString() == "3")
    //        {
    //            gvTable += "<td>" + row["RequesterName"] + "</td>" +
    //                    "<td>" + row["RowQty"] + "</td>";
    //        }

    //        gvTable += "</tr>";
    //    }

    //    gvTable += "</table>";

    //    //Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
    //    //Response.ContentType = "application/octet-stream";
    //    //Response.WriteFile(filePath);


    //    Response.ContentType = "application/vnd.ms-excel";
    //    Response.AppendHeader("Content-Disposition", "filename=RequirementsReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
    //    Response.ContentEncoding = Encoding.UTF8;
    //    ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vm\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
    //    ReportBody += style + "<body>";
    //    //ReportBody += "<table><tr><td colspan=9></td></tr><tr><td colspan=9></td></tr></table>";
    //    ReportBody += gvTable;
    //    ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);
    //    ReportBody += "</body></html>";
    //    Response.Write(ReportBody);
    //    Response.End();
    //}

    //protected void btnBuildExcel2_Click(object sender, EventArgs e)
    //{
    //    string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
    //                            + " font-style:normal;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
    //                            + " mso-number-format:\"\\@\";	text-align:right;	vertical-align:bottom;	border:solid 1px black;	}       "
    //                            + " </style>";
    //    string ReportBody = "";

    //    Response.Clear();
    //    Response.Buffer = true;

    //    Response.ContentType = "application/vnd.ms-excel";
    //    Response.AppendHeader("Content-Disposition", "filename=RequirementReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
    //    Response.ContentEncoding = Encoding.UTF8;
    //    ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
    //    ReportBody += style + "<body>";
    //    System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
    //    System.IO.StringWriter oStringWriter1 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter1 = new System.Web.UI.HtmlTextWriter(oStringWriter1);
    //    System.IO.StringWriter oStringWriter2 = new System.IO.StringWriter();
    //    System.Web.UI.HtmlTextWriter oHtmlTextWriter2 = new System.Web.UI.HtmlTextWriter(oStringWriter2);
    //    //HtmlForm myForm = new HtmlForm();
    //    //myForm.Controls.Add(divDoc);
    //    PrintReportHeader1.RenderControl(oHtmlTextWriter2);
    //    ReportBody += oStringWriter2.ToString();
    //    ReportBody += "<table ><tr><td  colspan=9 style=\"text-align:center;font-weight:bold\"></td></tr><tr><td colspan=9 style=\"text-align:center;font-weight:bold\">דוח מעקב דרישות</td></tr></table>";
    //    tblParams.RenderControl(oHtmlTextWriter);
    //    ReportBody += oStringWriter.ToString();
    //    ReportBody += "<table ><tr><td  colspan=9></td></tr><tr><td colspan=9>רשימת דרישות</td></tr></table>";
    //    grdResult.RenderControl(oHtmlTextWriter1);
    //    ReportBody += oStringWriter1.ToString();
    //    ReportBody += "<table ><tr><td>סה''כ בקשות</td><td colspan=8 style=\"text-align:right\">" + grdResult.Rows.Count + "</td></tr></table>";

    //    ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);

    //    ReportBody += "</body></html>";
    //    Response.Write(ReportBody);
    //    Response.End();

    //}
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
        PrintReportHeader1.SetIsPDF(true);
    }
    protected void btnBuidPDF_Click(object sender, EventArgs e)
    {
        PrintPDF(Session["UserMosad"].ToString());
    }


    private string RenderControlToHtml(Control control)
    {
        if (control == null)
            return string.Empty;

        StringBuilder sb = new StringBuilder();
        using (StringWriter sw = new StringWriter(sb))
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                control.RenderControl(hw);
            }
        }
        return sb.ToString();
    }

    protected void PrintPDF(string Usermosad)
    {
        try
        {
            // Retrieve the license key from web.config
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



            // Initialize the PdfConverter object
            //PdfConverter pdfConverter = new PdfConverter
            //{
            //    LicenseKey = licenseKey,
            //    PdfDocumentOptions =
            //    {
            //        PdfPageSize = ExpertPdf.HtmlToPdf.PdfPageSize.A4,
            //        PdfCompressionLevel = ExpertPdf.HtmlToPdf.PdfCompressionLevel.Normal,
            //        LeftMargin = 20,
            //        RightMargin = 20,
            //        TopMargin = 15,
            //        BottomMargin = 5,
            //        GenerateSelectablePdf = true
            //    },
            //    PdfHeaderOptions =
            //    {
            //        DrawHeaderLine = false
            //    },
            //    PdfFooterOptions =
            //    {
            //        DrawFooterLine = true,
            //        ShowPageNumber = false
            //    },
            //    PdfSecurityOptions =
            //    {
            //        CanCopyContent = false,
            //        CanEditContent = false,
            //        CanPrint = true
            //    },
            //    PdfDocumentInfo =
            //    {
            //        CreatedDate = DateTime.Now
            //    }
            //};

            if (Session["RequirementSearchResult"] != null)
            {
                grdResult.DataSource = Session["RequirementSearchResult"];
                grdResult.DataBind(); // Force databind before rendering
            }
            // Render the main content to HTML
            string htmlContent = RenderControlToHtml(DivMain);

            // Convert the HTML string to a PDF byte array
            byte[] pdfBytes = pdfConverter.GetPdfBytesFromHtmlString(htmlContent);

            // Define the PDF file name
            string fileName = "PdfPrintDTMsManage_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";

            // Send the PDF as a response to the client
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.BinaryWrite(pdfBytes);
            Response.End();
        }
        catch (Exception ex)
        {
            Response.Write("<b>Failed!</b> " + ex.Message);
        }
    }


    //private void PrintPDF()
    //{
    //    Loader oLoader = null;
    //    Printer oPrinter = null;
    //    IEExtendedPrintJob oPrintJob = null;

    //    try
    //    {
    //        GetData();
    //        // For ASP.NET, instead of getting the Printer object directly,
    //        // get it through the easyPDF SDK Loader object.
    //        Type type = Type.GetTypeFromProgID("easyPDF.Loader.7");
    //        oLoader = (Loader)Activator.CreateInstance(type);

    //        oPrinter = (Printer)oLoader.LoadObject("easyPDF.Printer.7");
    //        oPrintJob = oPrinter.IEExtendedPrintJob;
    //        oPrintJob.WebBrowserPreference = prnWebBrowserPreference.PRN_IE_EXTENDED_PRINT;
    //        oPrintJob.ContentOrientation = prnContentOrientation.PRN_CONTENT_ORIENT_VERTICAL;

    //        PDFSetting oPDFSetting = oPrintJob.PDFSetting;

    //        oPDFSetting.ViewerPageLayout = prnViewerPageLayout.PRN_VIEWER_PAGE_LAYOUT_DEFAULT;
    //        oPDFSetting.ViewerPanel = prnViewerPanel.PRN_VIEWER_PANEL_NONE;
    //        oPDFSetting.ViewerPrintScaling = prnViewerPrintScaling.PRN_VIEWER_PRINT_SCALING_NONE;

    //        oPDFSetting.Security = false;




    //        oPDFSetting.SecurityOwnerPassword = "1234";
    //        oPDFSetting.SecurityUserPassword = "igor";

    //        StringBuilder sb = new StringBuilder();
    //        StringWriter tw = new StringWriter(sb);
    //        HtmlTextWriter hw = new HtmlTextWriter(tw);
    //        DivMain.RenderControl(hw);
    //        string FileNameHTML = "PdfPrintRequiremntsManage_" + DateTime.Now.ToString("ddMMyyyy_HHmmss");
    //        string FileNamePDF = FileNameHTML + ".pdf";
    //        FileNameHTML += ".htm";

    //        string FilePath = ConfigurationManager.AppSettings["SourcePDFDirectory"];

    //        File.WriteAllText(FilePath + FileNameHTML, sb.ToString(), Encoding.UTF8);


    //        // Convert to PDF.
    //        oPrintJob.PrintOut(FilePath + FileNameHTML, FilePath + FileNamePDF);
    //        File.Delete(FilePath + FileNameHTML);
    //        Response.Clear();
    //        Response.Buffer = true;

    //        Response.AppendHeader("content-disposition", "attachment; filename=" + FileNamePDF);
    //        Response.ContentType = "application/octet-stream";
    //        Response.WriteFile(FilePath + FileNamePDF);
    //        Response.End();
    //        // Response.Write("<B>Success!</B>");
    //    }
    //    catch (System.Runtime.InteropServices.COMException err)
    //    {
    //        // Error handling code.

    //        Response.Write("<B>Failed!</B> " + err.Message + "<BR>");

    //        if (err.ErrorCode == (int)prnResult.PRN_R_CONVERSION_FAILED
    //        && oPrintJob != null)
    //        {
    //            Response.Write("Conversion Result: " + oPrintJob.ConversionResultMessage);

    //            prnConversionResult result = oPrintJob.ConversionResult;

    //            if (result == prnConversionResult.PRN_CR_CONVERSION
    //            || result == prnConversionResult.PRN_CR_CONVERSION_INIT
    //            || result == prnConversionResult.PRN_CR_CONVERSION_PRINT)
    //            {
    //                Response.Write("Printer Result: " + oPrintJob.PrinterResultMessage);
    //            }
    //        }
    //    }

    //}







    //private void PrintPDF()
    //{
    //    try
    //    {
    //        // Generate the HTML content from the DivMain control
    //        StringBuilder sb = new StringBuilder();
    //        using (StringWriter sw = new StringWriter(sb))
    //        {
    //            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
    //            {
    //                DivMain.RenderControl(hw);
    //            }
    //        }

    //        // Convert the HTML content to PDF
    //        string htmlContent = sb.ToString();
    //        HtmlToPdf converter = new HtmlToPdf();
    //        PdfDocument pdfDoc = converter.ConvertHtmlString(htmlContent);

    //        // Serve the PDF to the client
    //        Response.Clear();
    //        Response.ContentType = "application/pdf";
    //        Response.AddHeader("Content-Disposition", "inline; filename=GeneratedReport.pdf");
    //        pdfDoc.Save(Response.OutputStream);
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //        // Handle errors
    //        Response.Write("<B>Failed!</B> " + ex.Message + "<BR>");
    //    }
    //}
}











