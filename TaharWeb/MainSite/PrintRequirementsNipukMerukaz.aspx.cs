using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using BLLibrary;
using System.Text;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data;
using DALLibrary.DataSets;

public partial class MainSite_PrintRequirementsNipukMerukaz : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
        {
                FormInit();
           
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 55, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        ViewState["SortOrder"] = "RequirementID desc";
        WriteToLog();
        BuildParams();
        GetData();
    }
    private void BuildParams()
    {
        inpUnit.Text = Session["UNitPropsForPrint"] != null ? Session["UNitPropsForPrint"].ToString() : "";

        
    }
    private void GetData()
    {
        DataView vResult = new DataView((DataTable)Session["RequestManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
            if (grdResult.Rows.Count > 0)
            {
                lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count + " דרישות ";

            }
            else
                lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";


    }

    
    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {


        BuildExcelNew();
        //BuildExcelOld();

    }
    private void BuildExcelNew()
    {
        string[] ReportHeaderTitles = new string[] {  "ת. הזנה" ,"ת. הקלדה" , "דרישה" , "מס' בקשה" ,
                                                        "ת.ז." , "שם מטופל" ,"סוג תיק" ,"הערות" };
        string[] ReportHeaderTypes = new string[] { "d" ,"d" ,"n0" ,"t"  ,
                                                     "t" ,"t" , "t" ,"t" };

        blRequirements objReuirement = new blRequirements();
        dsPatientClinics.PatientClinicsDataTable tblTemp = new dsPatientClinics.PatientClinicsDataTable();
        dsPatientClinics.PatientClinicsRow ClinicSearchRow = tblTemp.NewPatientClinicsRow();
        ClinicSearchRow.UnitDesc = inpUnit.Text;

        int ClinicCode = 0;
        int.TryParse(Session["UNitCodeForPrint"].ToString(),out ClinicCode);

        objReuirement.BuildRequirementsForNipukMerukazExcel(ClinicCode, 90, Session["UserName"].ToString());

        Response.Clear();
        Response.Buffer = true;
        string fileName = "RequirementForOrderReport.xlsx", filePath = "";
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFileMoreData(fileName, Session["UserName"].ToString(), out fileName, 9, Session["UserFullName"].ToString(), Session["UserMosadName"] != null ? Session["UserMosadName"].ToString() : "", ClinicSearchRow);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }
    private void BuildExcelOld()

    {
        //string style = " <style>td  {mso-style-parent:style0;	padding:0px;	mso-ignore:padding;	color:windowtext;	font-size:10.0pt;	font-weight:400; "
        //                        + " font-style:normal;	text-decoration:none;	font-family:Arial;	mso-generic-font-family:auto;	mso-font-charset:177; "
        //                        + " mso-number-format:\"\\@\";	text-align:right;	vertical-align:bottom;	border:solid 1px black;	}       "
        //                        + " </style>";
        //string ReportBody = "";

        //Response.Clear();
        //Response.Buffer = true;

        //Response.ContentType = "application/vnd.ms-excel";
        //Response.AppendHeader("Content-Disposition", "filename=RequirementForOrderReport" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
        //Response.ContentEncoding = Encoding.UTF8;
        //ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
        //ReportBody += style + "<body >";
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
        //ReportBody += "<table ><tr><td  colspan=9 style=\"text-align:center;font-weight:bold\"></td></tr><tr><td colspan=9 style=\"text-align:center;font-weight:bold\">הדפסת דרישות להזמנה מרוכזת</td></tr></table>";
        //tblParams.RenderControl(oHtmlTextWriter);
        //ReportBody += oStringWriter.ToString();
        //ReportBody += "<table ><tr><td  colspan=9></td></tr><tr><td colspan=9>רשימת דרישות</td></tr></table>";
        //grdResult.RenderControl(oHtmlTextWriter1);
        //ReportBody += oStringWriter1.ToString();
        //ReportBody += "<table ><tr><td>סה''כ דרישות</td><td colspan=8 style=\"text-align:right\">" + grdResult.Rows.Count + "</td></tr></table>";

        //ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);

        //ReportBody += "</body></html>";
        //Response.Write(ReportBody);
        //Response.End();

    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
    }
}