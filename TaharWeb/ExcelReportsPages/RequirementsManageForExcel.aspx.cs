using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using DALLibrary.DataSets;
using System.Text;
using System.Text.RegularExpressions;
using DALLibrary;

public partial class ExcelReportsPages_RequirementsManageForExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {


            string[] ReportHeaderTitles = new string[] { "מוסד" ,"מינהלת" ,"יחידה" ,"קוד יחידה קליקס" ,"מספר טלפון מרפאה" ,
                       "מספר פקס מרפאה" , "הערה ליחידה" ,"קבוצת גורם מבקש" , "גורם מבקש" ,"הערה לגורם מבקש" ,
                       "אסמכתא" ,"דחיפות" ,"תאריך הגעה" , "ת.ז" ,"שם מטופל" ,
                       "תאריך לידה" ,"חבר בכללית" ,"סוג תיק" , "מערכת לתיעוד" , "סטטוס בקשה" ,
                       "סטטוס דרישה" ,"סטטוס דרישה פנימי" ,"תאריך סטטוס דרישה פנימי" , "סוג תעריף" , "תאור סוג תעריף" ,
                       "חודש תשלום" ,"מספר דרישת תשלום" , "תאריך דרישת תשלום" , "כתובת למשלוח" , "שם רופא" ,
                       "תאריך הקלדת בקשה" , "תאריך בקשה" , "תאריך הזנת דרישה" , "תאריך אירוע" ,  "תאריך חותמת" ,
                       "סיבת בקשה" , "סיבת הנחה" , "סכום הנחה" , "סכום לתשלום" , "סכום ששולם" ,
                       "תאריך תשלום" ,"יתרת חוב" , "מספר קבלה" , "תאריך ביטול" ,  "סיבת ביטול" ,
                       "שם מקליד הדרישה" , "מספר בקשה" , "מספר דרישה","מזהה דרישה" , "הערה","קוד יחידה",
                        "מידע מתאריך","עד תאריך","מהיכן התקבלה הבקשה" };
            string[] ReportHeaderTypes = new string[] { "t" ,"t" ,"t" ,"t" ,"t" ,
                       "t" , "t" ,"t" , "t" ,"t" ,
                       "t" ,"t" ,"d" , "t" ,"t" ,
                       "d" ,"t" ,"t" , "t" , "t" ,
                       "t" ,"t" ,"d" , "t" , "t" ,
                       "t" ,"n0" , "d" , "t" , "t" ,
                       "d" , "d" , "d" , "d" ,  "d" ,
                       "t" , "t" , "n2" , "n2" , "n2" ,
                       "d" ,"n2" , "t" , "d" ,  "t" ,
                       "t" , "t" , "t" , "t", "t","t"
                       ,"d","d","t" };
            dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
            blRequirements objExcel = new blRequirements();

            int rowCount = objExcel.GetRequirementListExcel(RequirementsForSearchRow, int.Parse(Session["UserMosad"].ToString()), int.Parse(Session["isLogicalMosad"].ToString()), Session["UserName"].ToString());

            if (rowCount > 100000)
            {
                lblMessage.Text = " נמצאו מספר גדול מידי של רשומות, הגדל מספר מסננים או קבע טווח תאריכים קצר יותר ונסה שוב";
                lblMessage.Visible = true;
                return;
            }

            //   Response.Buffer = true;
            string fileName = "RequirementsListReport.xlsx", filePath = "";
            //ExcelReportsComponent objExcelUtil = new ExcelReportsComponent();
            // filePath = objExcelUtil.CreateExcelReport(fileName, ReportHeaderTitles, ReportHeaderTypes, Session["UserName"].ToString(), out fileName, 1);
            ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
            filePath = objExcelXML.BuildExcelFile(fileName, Session["UserName"].ToString(), out fileName, 1);
            if (filePath.Length > 0)
            {
                lnkAttachment.NavigateUrl = filePath;
                lnkAttachment.Visible = true;
            }
            // Response.Clear();
            // Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
            // Response.ContentType = "application/octet-stream";

            // Response.WriteFile(filePath);
            // Response.Flush();
            //Response.End();
        }
    }
}