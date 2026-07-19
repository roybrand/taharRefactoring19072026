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

public partial class MainSite_RequestsManagePrint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
        {
            if (Session["RequestSearchParams"] != null)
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 21, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        BuildParams();
        GetData();
    }
    private void BuildParams()
    {
        
        DataRow tmpRow = (DataRow)Session["RequestSearchParams"];
        ViewState["SortOrder"] = tmpRow["OrderByText"].ToString();
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestsManagePrint", true, true, tmpRow);
        inpDateTypeDesc.Text = Session["DateTypeDesc"] == null ? "" : Session["DateTypeDesc"].ToString();
        //if(inpClinic.Text.Trim().Length==0)
        //    inpClinic.Text="הכל";
    }
    private void GetData()
    {
        if (Session["RequestManageResult"] != null)
        {
            DataView vResult = new DataView((DataTable)Session["RequestManageResult"]);
            vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;
            grdResult.DataBind();
            if (grdResult.Rows.Count > 0)
                lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count+" בקשות ";
             else
                 lblSearchResult.Text = "לא נמצאו בקשות בתחום הנבחר";
        
        }
        else
            lblSearchResult.Text = "לא נמצאו בקשות בתחום הנבחר";
       
    }
    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {
        // all logic has been moved to the ExcelRequestsManage.aspx in ExcelReportsPages folder 
       #region not in use 
        //DataView vResult = new DataView((DataTable)Session["RequestManageResult"]);
        //vResult.Sort = ViewState["SortOrder"].ToString();

        //string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
        //                        + " font-style:normal;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
        //                        + " mso-number-format:\"\\@\";	text-align:right; vertical-align:bottom;	border:solid 1px black;	}       "
        //                        + " </style>";
        //string ReportBody = "";
        //string gvTable = "";

        //Response.Clear();
        //Response.Buffer = true;

        //gvTable +=  "<table>" + 
        //            "<tr>" +
        //               "<td>מספר בקשה</td>" +
        //               "<td>תאריך הקלדה</td>" +
        //               "<td>קבוצת גורם מבקש</td>" +
        //               "<td>גורם מבקש</td>" +
        //               "<td>איש קשר בקשה</td>" +
        //               "<td>אסמכתא</td>" +
        //               "<td>תאריך פניה</td>" +
        //               "<td>ת.ז</td>" +
        //               "<td>שם משפחה</td>" +
        //               "<td>שם פרטי</td>" +
        //               "<td>סטטוס בקשה</td>" +
        //               "<td>סיבות לסטטוס בקשה</td>" +
        //               "<td>תאריך סטטוס</td>" +
        //               "<td>סוג טופס</td>" +
        //               "<td>סטטוס טופס</td>" +
        //               "<td>סיבות לסטטוס טופס</td>" +
        //               "<td>דחיפות</td>" +
        //               "<td>סיבת בקשה</td>" +
        //               "<td>תאריך אירוע</td>" +
        //               "<td>תאריך חותמת</td>" +
        //               "<td>תאריך ביטול</td>" +
        //               "<td>הערה</td>" +
        //               "<td>מספר דרישות בבקשה</td>" +
        //               "<td>הוקלד על ידי</td>" +
        //               "</tr>";

        //foreach (DataRowView row in vResult)
        //{
        //    string CancelDate = row["StatusDesc"].ToString() == "פתוח" ? "" : row["StatusDateTime"].ToString();
        //    gvTable += "<tr>" +
        //                "<td>" + row["FullRequestNumber"] + "</td>" +
        //                "<td>" + row["CreateDate"] + "</td>" +
        //                "<td>" + row["GroupDesc"] + "</td>" +
        //                "<td>" + row["RequesterName"] + "</td>" +
        //                "<td>" + row["MainContactPerson"] + "</td>" +
        //                "<td>" + row["RequesterSimuhin"] + "</td>" +
        //                "<td>" + row["ReceiveDate"] + "</td>" +
        //                "<td>" + row["TZNumber"] + "</td>" +
        //                "<td>" + row["LastName"] + "</td>" +
        //                "<td>" + row["FirstName"] + "</td>" +
        //                "<td>" + row["StatusDesc"] + "</td>" +
        //                "<td>" + row["RejectReasons"] + "</td>" +
        //                "<td>" + row["StatusDateTime"] + "</td>" +
        //                "<td>" + row["FormTypeDesc"] + "</td>" +
        //                "<td>" + row["FormStatusDesc"] + "</td>" +
        //                "<td>" + row["VSRReasons"] + "</td>" +
        //                "<td>" + row["UrgentTaarifName"] + "</td>" +
        //                "<td>" + row["RequestReasonDesc"] + "</td>" +
        //                "<td>" + row["EventDate"] + "</td>" +
        //                "<td>" + row["RequestSignDate"] + "</td>" +
        //                "<td>" + CancelDate + "</td>" +
        //                "<td>" + row["Comments"] + "</td>" +
        //                "<td>" + row["RequirementQty"] + "</td>" +
        //                "<td>" + row["UserFullName"] + "</td>" +
        //                "</tr>";
        //}

        //gvTable += "</table>";

        //Response.ContentType = "application/vnd.ms-excel";
        //Response.AppendHeader("Content-Disposition", "filename=RequestReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
        //Response.ContentEncoding = Encoding.UTF8;
        //ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
        //ReportBody += style + "<body>";
        //System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
        //System.IO.StringWriter oStringWriter1 = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter oHtmlTextWriter1 = new System.Web.UI.HtmlTextWriter(oStringWriter1);
        //System.IO.StringWriter oStringWriter2 = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter oHtmlTextWriter2 = new System.Web.UI.HtmlTextWriter(oStringWriter2);
        ////HtmlForm myForm = new HtmlForm();
        ////myForm.Controls.Add(divDoc);
        //PrintReportHeader1.RenderControl(oHtmlTextWriter2);
        //ReportBody += oStringWriter2.ToString();
        //ReportBody += "<table ><tr><td  colspan=10 style=\"text-align:center;font-weight:bold\"></td></tr><tr><td colspan=10 style=\"text-align:center;font-weight:bold\">רשימת בקשות</td></tr></table>";
        ////tblParams.RenderControl(oHtmlTextWriter);        
        //ReportBody += oStringWriter.ToString();
        ////ReportBody += "<table ><tr><td  colspan=10></td></tr><tr><td colspan=10></td></tr></table>";
        //ReportBody += gvTable;
        
        ////grdResult.RenderControl(oHtmlTextWriter1);
        //ReportBody += oStringWriter1.ToString();
        //ReportBody += "<table ><tr><td>סה''כ בקשות</td><td colspan=9 style=\"text-align:right\">" + grdResult.Rows.Count + "</td></tr></table>";

        //ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);

        //ReportBody += "</body></html>";
        //Response.Write(ReportBody);
        //Response.End();
#endregion

    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
    }
}
