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

public partial class ExcelReportsPages_StatisticReportsForExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string[] ReportHeaderTitles;
        string[] ReportHeaderTypes;
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
       
        if (RequirementsForSearchRow.ViewType == 1)
        {
            ReportHeaderTitles = new string[] { "סטטוס" , "סה''כ בקשות" , "" ,  "קבוצת גורם מבקש" , "סה''כ בקשות"  };
            ReportHeaderTypes = new string[] { "t" ,"n0" ,"t","t" ,"n0"  };
        }
        else if (RequirementsForSearchRow.ViewType == 2)
        {
            ReportHeaderTitles = new string[] { "קבוצת גורם מבקש", "סה''כ תשלומים" };
            ReportHeaderTypes = new string[] { "t" ,"n2" };

        }
        else 
        {
            if(RequirementsForSearchRow.Mosad==860000)
            {
                ReportHeaderTitles = new string[] {  "שם משתמש" , "סה''כ בקשות" , "סה''כ דרישות" , "סה''כ דרישות תשלום" ,"סה''כ תיקים לא קיימים/לא אותרו" ,
                                               "סה''כ שולמו" , "סה''כ נמסרו" , "לפני תיק הגיע מור", "ללא תשלום" ,"תיק מידע הגיע","תיק מידע הגיע PDF","השגת תיקים", "תיק הודפס במור PDF"       };
                ReportHeaderTypes = new string[] { "t" ,"n0" ,"n0" ,"n0" , "n0" ,
                                "n0" , "n0" ,"n0","n0","n0", "n0" ,"n0","n0" };
            }
            else
            {
                ReportHeaderTitles = new string[] {  "שם משתמש" , "סה''כ בקשות" , "סה''כ דרישות" , "סה''כ דרישות תשלום" ,"סה''כ תיקים לא קיימים/לא אותרו" ,
                                               "סה''כ שולמו" , "סה''כ נמסרו"        };
                ReportHeaderTypes = new string[] { "t" ,"n0" ,"n0" ,"n0" , "n0" ,
                                "n0" , "n0"  };
            }

           

        }

        blStatisticReports objExcel = new blStatisticReports();
        objExcel.BuildStatisticsReportForExcel(RequirementsForSearchRow.Mosad, RequirementsForSearchRow.FromDate, RequirementsForSearchRow.ToDate, RequirementsForSearchRow.ViewType, Session["UserName"].ToString());
        Response.Clear();
        Response.Buffer = true;

        string fileName, filePath = "";
        int ReportType;
        if (RequirementsForSearchRow.ViewType == 1)
        {
            ReportType = 11;
            fileName = "StatisticRequestsListReport.xlsx";
        }
        else if (RequirementsForSearchRow.ViewType ==  2)
        {
            ReportType = 12;
            fileName = "StatisticIncomeReport.xlsx";
        }
        else 
        {
            if (RequirementsForSearchRow.Mosad == 860000)
            {
                ReportType = 13;
                fileName = "StatisticUsersWorkReportMor.xlsx";
            }
            else
            {
                ReportType = 14;
                fileName = "StatisticUsersWorkReport.xlsx";
            }
        }

        //ExcelReportsComponent objExcelUtil = new ExcelReportsComponent();
        //filePath = objExcelUtil.CreateExcelReport(fileName, ReportHeaderTitles, ReportHeaderTypes, Session["UserName"].ToString(), out fileName, ReportType);
        ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
        filePath = objExcelXML.BuildExcelFile(fileName, Session["UserName"].ToString(), out fileName, ReportType);
        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/octet-stream";
        Response.WriteFile(filePath);
        Response.End();
    }
}
