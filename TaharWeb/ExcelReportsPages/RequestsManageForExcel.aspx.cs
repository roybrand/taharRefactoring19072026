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

public partial class ExcelReportsPages_RequestsManageForExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string[] ReportHeaderTitles = new string[] { "מספר בקשה" , "תאריך הקלדה" ,"קבוצת גורם מבקש" , "גורם מבקש" , "איש קשר בקשה" ,
                                                       "אסמכתא" , "תאריך פניה" , "ת.ז" ,"שם משפחה" ,"שם פרטי" ,
                                                      "סטטוס בקשה" , "סיבות לסטטוס בקשה" , "תאריך סטטוס" , "סוג טופס" , "סטטוס טופס" ,
                                                       "סיבות לסטטוס טופס" ,"דחיפות" ,"סיבת בקשה" , "תאריך אירוע" , "תאריך חותמת" ,
                                                       "תאריך ביטול" , "הערה" ,"מספר דרישות בבקשה" , "הוקלד על ידי" };
        string[] ReportHeaderTypes = new string[] { "t" ,"d" ,"t" ,"t" ,"t" ,
                       "t" ,"d" ,"t" , "t" ,"t" ,
                       "t" ,"t" ,"d" , "t" , "t" ,
                       "t" ,"t" ,"t" , "d" , "d" ,
                       "d" ,"t" , "n0" , "t"  };
        dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = (dsRequestsForSearch.RequestForSearchParamsRow)Session["RequestSearchParams"];
        blRequests objExcel = new blRequests();
        objExcel.GetRequestsListExcel(RequestsForSearchRow, Session["UserName"].ToString());

        Response.Clear();
        Response.Buffer = true;
        string fileName = "RequestsListReport.xlsx", filePath = "";
        //ExcelReportsComponent objExcelUtil = new ExcelReportsComponent();
       // filePath = objExcelUtil.CreateExcelReport(fileName, ReportHeaderTitles, ReportHeaderTypes, Session["UserName"].ToString(), out fileName, 4);
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFile(fileName, Session["UserName"].ToString(), out fileName, 4);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }
}