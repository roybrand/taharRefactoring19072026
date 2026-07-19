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

public partial class ExcelReportsPages_DTMsManageForExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        string[] ReportHeaderTitles;
        string[] ReportHeaderTypes;
        dsDTMs.DTMSearchParamsDataTable DTMsTable = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
        dsDTMs.DTMSearchParamsRow DTMSForSearchRow = (dsDTMs.DTMSearchParamsRow)DTMsTable.Rows[0];
        if (DTMSForSearchRow.ReportType==1)
        {
            ReportHeaderTitles = new string[] { "מס' דת''מ" , "סוג" , "קבוצת גורם" ,  "גורם מבקש" , "איש קשר" ,
                     "אסמכתא" ,  "כתובת" ,"טלפון" , "פקס" , "ת. דת''מ" ,
                     "מספר תיקים" ,"סכום דת''מ" , "סכום שולם" , "יתרת חוב" , "סטטוס עדכני",
                     "ת.ז." , "שם", "סיבת ביטול דת''מ", "תאריך ביטול דת''מ", "הערה לביטול דת''מ", "שם משתמש","הערה כללית" };                     
            ReportHeaderTypes = new string[] { "t" ,"t" ,"t" ,"t" ,"t" ,
                       "t" , "t" ,"t" , "t" ,"t" ,
                       "n0" , "n2" , "n2" , "n2" ,"t",
                       "t" , "t", "t", "d", "t", "t","t" };                                   
        }
        else if(DTMSForSearchRow.ReportType==2)
        {
            ReportHeaderTitles = new string[] {  "מס' דת''מ" , "סוג" , "קבוצת גורם" ,  "גורם מבקש" , "איש קשר" ,
                     "אסמכתא" ,  "כתובת" ,"טלפון" , "פקס" , "ת. דת''מ" ,
                     "מספר תיקים" ,"סכום דת''מ" , "סכום שולם" , "יתרת חוב" , "סטטוס עדכני",
                     "ת.ז." , "שם" ,"מחוז" ,"מס' דרישה" ,  "ת.דרישה",
                     "שם מרפאה" , "חוב בדרישה", "סיבת ביטול דת''מ", "תאריך ביטול דת''מ", "הערה לביטול דת''מ", "שם משתמש" };
            ReportHeaderTypes = new string[] { "t" ,"t" ,"t" ,"t" ,"t" ,
                       "t" , "t" ,"t" , "t" ,"t" ,
                       "n0" , "n2" , "n2" , "n2" ,"t",
                       "t" , "t","t" ,"t" , "d"  ,
                       "t" , "n2", "t", "d", "t", "t" };
           
        }
        else 
        {
            

            ReportHeaderTitles = new string[] {  "מס' דת''מ" , "סוג" , "גורם מבקש" , "ת. דת''מ" ,"סכום לתשלום" ,
                                               "סכום שולם" , "יתרת חוב" , "סטטוס עדכני", "הערה כללית"         };
            ReportHeaderTypes = new string[] { "t" ,"t" ,"t" ,"d" , "n2" ,
                                "n2" , "n2" ,"t","t" };
           
        }
       
        blRequirements objExcel = new blRequirements();
        objExcel.GetDTMForRequesterForExcel(DTMSForSearchRow.RequesterRowID,DTMSForSearchRow.Status, DTMSForSearchRow.SearchValue, DTMSForSearchRow.SearchType,
            DTMSForSearchRow.MosadCode, DTMSForSearchRow.DateType, DTMSForSearchRow.FromDate,DTMSForSearchRow.ToDate, DTMSForSearchRow.SumType, DTMSForSearchRow.SumFrom,
            DTMSForSearchRow.SumTo, DTMSForSearchRow.PaymentSug, DTMSForSearchRow.RequesterGroup, DTMSForSearchRow.ReportType, Session["UserName"].ToString());
        Response.Clear();
        Response.Buffer = true;
        
        string fileName,filePath="";
        int ReportType;
        if (DTMSForSearchRow.ReportType == 1)
        {
            ReportType = 2;
            fileName = "DTMsListReport.xlsx";
        }
        else if (DTMSForSearchRow.ReportType == 2)
        {
            ReportType=3;
            fileName = "DTMsListReportPerut.xlsx";
        }
        else
        {
            ReportType = 5;
            fileName = "DTMsListReportGeneral.xlsx";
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