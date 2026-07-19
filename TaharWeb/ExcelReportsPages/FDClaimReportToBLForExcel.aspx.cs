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
using System.IO;
using System.Data;
using System.Configuration;


public partial class ExcelReportsPages_FDClaimReportToBLForExcel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        long ReportID = 0;
        if(Request["ReportID"]!=null)
            long.TryParse(Request["ReportID"], out ReportID);
        string ReportFileName = "", filePath = "";
        blFDClaimsManage objExcel = new blFDClaimsManage();

        if (ReportID == 0)
        {

            dsFDSearchParamas.FDSearchParamsRow SearchRow = (dsFDSearchParamas.FDSearchParamsRow)Session["ClaimSearchParams"];

            ReportFileName = "Clalit_Summary_report_" + SearchRow.FromDate.ToString("ddMMyyyy") + "_" + SearchRow.ToDate.ToString("ddMMyyyy") + "_" + DateTime.Now.ToString("ddMMyyyyTHHmmss") + "_1.xlsx";

            string fileName = "FDClaimReportToBL.xlsx";
            int ReportType = SearchRow.ReportType;

            string  DestinationDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "UsersReports\\" + Session["UserName"].ToString();
            if (!Directory.Exists(DestinationDir))
                Directory.CreateDirectory(DestinationDir);

            filePath = DestinationDir + "\\" + ReportFileName;
            FileInfo repFile = new FileInfo(filePath);

            ReportID = objExcel.BuildGeneralClaimReportForExcel(SearchRow.FromDate, SearchRow.ToDate, SearchRow.MosadCode, SearchRow.ClaimType, ReportFileName, Session["UserName"].ToString(), DestinationDir + "\\");
            Response.Clear();
            Response.Buffer = true;
            //OT save file region
            if (ReportID > 0)
            {
                ExcelReportsOpenXML objExcelXML = new ExcelReportsOpenXML();
                objExcelXML.BuildExcelFileMultipleSheets(fileName, Session["UserName"].ToString(), filePath, ReportType, Session["UserFullName"].ToString(), Session["UserMosadName"] != null ? Session["UserMosadName"].ToString() : "", SearchRow);

            }
            ////////////

            FDClaimsDetails FDParams = new FDClaimsDetails();
            String CyberArcToBTLpath = FDParams.FDCyberArcToBTL;

           // if (File.Exists(filePath))
            //    File.Copy(filePath, CyberArcToBTLpath + ReportFileName, true);
            //File.Delete(filePath);
        }
        else   // existing report 
        {
            DataTable tblResult = objExcel.GetReportPropsByID(ReportID).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                ReportFileName = tblResult.Rows[0]["OTFileName"].ToString();
                filePath= tblResult.Rows[0]["ReportFilePath"].ToString()+ tblResult.Rows[0]["OTFileName"].ToString(); 
            }
        }
        if (ReportFileName.Length > 0)
        {
            Response.AppendHeader("content-disposition", "attachment; filename=" + ReportFileName);
            Response.ContentType = "application/octet-stream";
            Response.WriteFile(filePath);
            Response.End();
        }
    }
}