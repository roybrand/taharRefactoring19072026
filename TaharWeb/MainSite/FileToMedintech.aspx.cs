using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Data.OleDb;
using BLLibrary;
using System.Text;
using System.Text.RegularExpressions;

public partial class MainSite_FileToMedintech : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 3, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
       // GetData();
    }

    //private void GetData()
    //{
    //    if (Session["DTMRequirementsResult"] != null)
    //    {
    //        DataView vResult = new DataView((DataTable)Session["DTMRequirementsResult"]);
    //        vResult.Sort = ViewState["SortOrder"].ToString();
    //        grdResult.DataSource = vResult;
    //        grdResult.DataBind();
    //        if (grdResult.Rows.Count > 0)
    //            lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count + " דרישות ";
    //        else
    //            lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";

    //    }
    //    else
    //        lblSearchResult.Text = "לא נמצאו דרישות בתחום הנבחר";

    //}


    protected void btnBuildExcel_Click(object sender, EventArgs e)
    {
        CreateExcelNew();
       // CreateExcelOld();
    }
    private void CreateExcelNew()
    {
       
        string[] ReportHeaderTitles = new string[] {  "מוסד מטפל" ,"קוד מבטח-גורם ממן" , "סיבת בקשה/סוג גימלה" , "מספר חשבון" ,
                                                       "תאריך חשבון" , "סה''כ חשבון" , "מסגרת חשבון" ,"סוג זיהוי" ,"מספר זיהוי" ,
                                                      "שם פרטי" , "שם משפחה" , "ישוב" , "מין" , "תאריך טיפול מ-" ,
                                                       "מחיר ליחידה" ,"סה''כ מחיר לשורה" ,"קוד טיפול"  };
        string[] ReportHeaderTypes = new string[] { "t" ,"t" ,"t" ,"n0" ,
                       "d" ,"n2" ,"t" , "t" ,"n0" ,
                       "t" ,"t" ,"t" , "t" , "d" ,
                       "n2" ,"n2" ,"t"  };

        DateTime FromDate = inpFromDate.Text == "" ? (DateTime.MinValue).AddYears(1900) : DateTime.Parse(inpFromDate.Text);
        DateTime ToDate = inpToDate.Text == "" ? (DateTime.MaxValue) : DateTime.Parse(inpToDate.Text);
        short PopulationType = short.Parse(inpPopulationType.SelectedValue);


        blRequirements objblRequirements = new blRequirements();
        objblRequirements.CreateMedintechFile(FromDate, ToDate, PopulationType, int.Parse(ViewState["GeneralMosad"].ToString()), Session["UserName"].ToString());

       
        Response.Clear();
        Response.Buffer = true;
        string fileName = "MedintechFile.xlsx", filePath = "";
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFile(fileName, Session["UserName"].ToString(), out fileName, 6);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }
    private void CreateExcelOld()
    {
        //DateTime FromDate = inpFromDate.Text == "" ? (DateTime.MinValue).AddYears(1900) : DateTime.Parse(inpFromDate.Text);
        //DateTime ToDate = inpToDate.Text == "" ? (DateTime.MaxValue) : DateTime.Parse(inpToDate.Text);
        //short PopulationType = short.Parse(inpPopulationType.SelectedValue);

        //DataTable tblDTMRequirements = new DataTable();

        //blRequirements objblRequirements = new blRequirements();

        //tblDTMRequirements = objblRequirements.CreateMedintechFile(FromDate, ToDate, PopulationType, int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];

        //DataView vResult = new DataView(tblDTMRequirements);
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
        //               "<td>מוסד גובה</td>" +
        //               "<td>מוסד מטפל</td>" +
        //               "<td>קוד מבטח-גורם ממן</td>" +
        //               "<td>סיבת בקשה/סוג גימלה</td>" +
        //               "<td>מספר חשבון</td>" +
        //               "<td>תאריך חשבון</td>" +
        //               "<td>סה''כ חשבון</td>" +
        //               "<td>מסגרת חשבון</td>" +
        //               "<td>סוג זיהוי</td>" +
        //               "<td>מספר זיהוי</td>" +
        //               "<td>שם פרטי</td>" +
        //               "<td>שם משפחה</td>" +
        //               "<td>ישוב</td>" +
        //               "<td>מין</td>" +
        //               "<td>תאריך טיפול מ-</td>" +
        //               "<td>מחיר ליחידה</td>" +
        //               "<td>סה''כ מחיר לשורה</td>" +
        //               "<td>קוד טיפול</td>" +
        //               "</tr>";

        //foreach (DataRowView row in vResult)
        //{
        //    gvTable += "<tr>" +
        //                "<td>" + row["CollectingInstitute"] + "</td>" +
        //                "<td>" + row["TreatingInstitute"] + "</td>" +
        //                "<td>" + row["InsuringCode"] + "</td>" +
        //                "<td>" + row["RequirementReason"] + "</td>" +
        //                "<td>" + row["DTMCode"] + "</td>";

        //    if (DateTime.Parse(row["StatusDateTime"].ToString()).Date.ToString("dd/MM/yyyy").Equals("01/01/1900") ||
        //        row["StatusDateTime"].ToString().Equals(""))
        //    {
        //        gvTable += "<td>" + DateTime.Parse(row["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy") + "</td>";
        //    }
        //    else
        //    {
        //        gvTable += "<td>" + DateTime.Parse(row["StatusDateTime"].ToString()).ToString("dd/MM/yyyy") + "</td>";
        //    }
        //    gvTable += "<td>" + row["TotalSumToPayWithVAT"] + "</td>" +
        //                "<td>" + row["AccountFrame"] + "</td>" +
        //                "<td>" + row["IdentificationType"] + "</td>" +
        //                "<td>" + row["TZnumber"] + "</td>" +
        //                "<td>" + row["FirstName"] + "</td>" +
        //                "<td>" + row["LastName"] + "</td>" +
        //                "<td>" + row["CityName"] + "</td>";
        //    //gvTable += PopulationType == 1 ? "<td>" + row["MosadName"] + "</td>" : "<td>" + row["CityName"] + "</td>";
        //    gvTable += "<td>" + row["Sex"] + "</td>";

        //    if (DateTime.Parse(row["StatusDateTime"].ToString()).Date.ToString("dd/MM/yyyy").Equals("01/01/1900") ||
        //        row["StatusDateTime"].ToString().Equals(""))
        //    {
        //        gvTable += "<td></td>";
        //    }
        //    else
        //    {
        //        gvTable += "<td>" + DateTime.Parse(row["StatusDateTime"].ToString()).Date.ToString("dd/MM/yyyy") + "</td>";
        //    }

        //    gvTable += "<td>" + row["CostAfterDiscount"] + "</td>" +
        //    "<td>" + row["CostAfterDiscount"] + "</td>" +
        //    "<td>" + row["PaymentType"] + "</td>" +
        //    "</tr>";
        //}

        //gvTable += "</table>";

        //Response.ContentType = "application/vnd.ms-excel";
        //Response.AppendHeader("Content-Disposition", "filename=MedintechFile" + DateTime.Today.ToString("dd_MM_yyyy") + ".xls");
        //Response.ContentEncoding = Encoding.UTF8;
        //ReportBody = "<html xmlns:v=\"urn:schemas-microsoft-com:vm\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\"><META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">";
        //ReportBody += style + "<body>";
        ////ReportBody += "<table><tr><td colspan=9></td></tr><tr><td colspan=9></td></tr></table>";
        //ReportBody += gvTable;
        //ReportBody = Regex.Replace(ReportBody, @"<img\s[^>]*>(?:\s*?</img>)?", "", RegexOptions.IgnoreCase);
        //ReportBody += "</body></html>";
        //Response.Write(ReportBody);
        //Response.End();
    }
}