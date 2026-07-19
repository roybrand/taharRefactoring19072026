using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Diagnostics;
using System.Configuration;
using BLLibrary;
using DALLibrary.DataSets;

/// <summary>
/// Summary description for ExcelReportsOpenXML
/// </summary>
public class ExcelReportsOpenXML
{
    public string SourceDir;
    public string DestinationDir;
    public ExcelReportsOpenXML()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    private void CheckUserDir()
    {
        if (!Directory.Exists(DestinationDir))
            Directory.CreateDirectory(DestinationDir);
    }
    public string BuildExcelFile(string FileName, string UserName, out string DestFileName, int ReportType)
    {
        SourceDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "\\Templates";
        string SourceFileTemplate = SourceDir + "\\" + FileName;
        DestFileName = "";
        DestinationDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "UsersReports\\" + UserName;
        CheckUserDir();

        blStatisticReports objReport = new blStatisticReports();

        DataTable tblResult = objReport.GetDataForExcelReport(UserName, ReportType).Tables[0];

        DestFileName = FileName.Replace(" ", "_").Replace(".xlsx", "") + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";
        string UserFile = DestinationDir + "\\" + DestFileName;


        using (var in2 = new FileStream(SourceFileTemplate, FileMode.Open, FileAccess.Read))
        using (var out2 = new FileStream(UserFile, FileMode.Create))
        using (var doc = NGS.Templater.Configuration.Factory.Open(in2, out2, "xlsx"))
        {

            doc.Process(tblResult);
        }

        using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(UserFile, true))
        {
            WorkbookPart wbPart = spreadsheet.WorkbookPart;
            // Remove the sheet reference from the workbook.
            Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().First();
            theSheet.Remove();
            spreadsheet.Close();
        }
        return UserFile;
    }
    public string BuildExcelFileMoreData(string FileName, string UserName, out string DestFileName, int ReportType, string FullUserName, string MosadName, DataRow rowParams)
    {
        SourceDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "Templates\\";
        string SourceFileTemplate = SourceDir + "\\" + FileName;
        DestFileName = "";
        DestinationDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "UsersReports\\" + UserName;
        CheckUserDir();

        blStatisticReports objReport = new blStatisticReports();

        DataTable tblResult = objReport.GetDataForExcelReport(UserName, ReportType).Tables[0];

        DestFileName = FileName.Replace(" ", "_").Replace(".xlsx", "") + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";
        string UserFile = DestinationDir + "\\" + DestFileName;




        using (var in2 = new FileStream(SourceFileTemplate, FileMode.Open, FileAccess.Read))
        using (var out2 = new FileStream(UserFile, FileMode.Create))
        using (var doc = NGS.Templater.Configuration.Factory.Open(in2, out2, "xlsx"))
        {

            switch (ReportType)
            {
                case 8: // PrintRequirementSonsManage
                    var SheetHeader = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, mosad = MosadName };
                    doc.Process(SheetHeader);
                    DateTime tFromDate, tToDate;
                    DateTime.TryParse(rowParams["FromDate"].ToString(), out tFromDate);
                    DateTime.TryParse(rowParams["ToDate"].ToString(), out tToDate);
                    var paramList = new
                    {
                        RequesterGroupDesc = rowParams["RequesterGroupDesc"].ToString(),
                        RequesterDesc = rowParams["RequesterDesc"].ToString(),
                        NohalDesc = rowParams["MinheletDesc"].ToString(),
                        ClinicDesc = rowParams["UnitDesc"].ToString(),
                        DateTypeDesc = rowParams["DateTypeDesc"].ToString(),
                        FromDateDesc = tFromDate.ToString("dd/MM/yyyy"),
                        ToDateDesc = tToDate.ToString("dd/MM/yyyy"),
                        StatusDesc = rowParams["StatusDesc"].ToString(),
                        StatusInnerDesc = rowParams["StatusInnerDesc"].ToString(),
                        SortTypeDesc = rowParams["OrderByTextDesc"].ToString(),
                        TotalRows = tblResult.Rows.Count.ToString()
                    };
                    doc.Process(paramList);
                    break;
                case 9: // PrintRequirementSonsManage
                    var SheetHeader9 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, mosad = MosadName };
                    doc.Process(SheetHeader9);

                    var paramList9 = new
                    {
                        ClinicDesc = rowParams["UnitDesc"].ToString(),
                        TotalRows = tblResult.Rows.Count.ToString()
                    };
                    doc.Process(paramList9);
                    break;
                case 10: // PrintRequestMainForm
                    var SheetHeader10 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, mosad = MosadName };
                    doc.Process(SheetHeader10);

                    var paramList10 = new
                    {
                        RequesterGroupDesc = rowParams["RequesterGroupDesc"].ToString(),
                        RequesterDesc = rowParams["RequesterDesc"].ToString(),
                        RequestNumber = rowParams["RequestNumber"].ToString(),
                        TZFullNumber = rowParams["TZNumber"].ToString() + '/' + rowParams["CheckDigit"].ToString(),
                        PatientName = rowParams["LastName"].ToString() + ' ' + rowParams["FirstName"].ToString(),
                        Hasmachta = rowParams["RequesterSimuhin"].ToString(),

                        TotalRows = tblResult.Rows.Count.ToString()
                    };
                    doc.Process(paramList10);
                    break;
                case 101:
                    string[] MonthArray = { "ינואר", "פברואר", "מרץ", "אפריל", "מאי", "יוני", "יולי", "אוגוסט", "ספטמבר", "אוקטובר", "נובמבר", "דצמבר" };
                    // FirstDep GEneral Report
                    dsFDSearchParamas.FDSearchParamsRow SearchRow = (dsFDSearchParamas.FDSearchParamsRow)rowParams;


                    DataView view = new DataView(tblResult);
                    DataView viewResult = new DataView(tblResult);
                    DataTable MosadotList = view.ToTable(true, "Field8");

                    for (int i = 0; i < MosadotList.Rows.Count; i++)
                    {
                        //if (i < MosadotList.Rows.Count - 1)
                        //    doc.Templater.Clone(1);
                        var SheetHeader101 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, month = MonthArray[SearchRow.FromDate.Month - 1] };
                        doc.Process(SheetHeader101);
                        viewResult.RowFilter = "Field8='" + MosadotList.Rows[i][0].ToString() + "'";
                        DataTable tblMosadClaims = viewResult.ToTable();

                        var paramList101 = new
                        {
                            TotalRows = tblMosadClaims.Rows.Count.ToString(),
                            mosadname = MosadotList.Rows[i][0].ToString()
                        };

                        doc.Process(paramList101);
                        doc.Process(tblMosadClaims);

                    }

                    break;

                default:

                    break;
            }

            if (ReportType < 100)
                doc.Process(tblResult);

        }

        using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(UserFile, true))
        {
            WorkbookPart wbPart = spreadsheet.WorkbookPart;
            // Remove the sheet reference from the workbook.
            Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().First();
            theSheet.Remove();
            spreadsheet.Close();
        }
        return UserFile;
    }
    public List<string> BuildparamList(DataRow ParamRow)
    {
        // get DataTable dt from somewhere.
        List<string> sList = new List<string>();
        string Result = "";
        foreach (DataColumn Col in ParamRow.Table.Columns)
        {
            Result += Result.Length > 0 ? "," + Col.ColumnName + "=" + ParamRow[Col.ColumnName].ToString() : Col.ColumnName + "=" + ParamRow[Col.ColumnName].ToString();
        }
        sList.Add(Result);
        return sList; // Ultimately to get a string list.
    }

   

   
    public void BuildExcelFileMultipleSheets(string FileName, string UserName,  string DestFileName, int ReportType, string FullUserName, string MosadName, DataRow rowParams)
    {
        SourceDir = ConfigurationManager.AppSettings["SourceExcelDirectory"].ToString() + "Templates\\";
        string SourceFileTemplate = SourceDir + "\\" + FileName;
       
        blStatisticReports objReport = new blStatisticReports();

        DataTable tblResult = objReport.GetDataForExcelReport(UserName, ReportType).Tables[0];
       
        string FinalUserFile =  DestFileName;
      
        switch (ReportType)
        {
            case 101:
                string[] MonthArray = { "ינואר", "פברואר", "מרץ", "אפריל", "מאי", "יוני", "יולי", "אוגוסט", "ספטמבר", "אוקטובר", "נובמבר", "דצמבר" };
                // FirstDep GEneral Report
                dsFDSearchParamas.FDSearchParamsRow SearchRow = (dsFDSearchParamas.FDSearchParamsRow)rowParams;

                string DateInterval = SearchRow.FromDate.ToString("dd/MM/yyyy") + " - " + SearchRow.ToDate.ToString("dd/MM/yyyy");

                using (var in2 = new FileStream(SourceFileTemplate, FileMode.Open, FileAccess.Read))
                using (var out2 = new FileStream(FinalUserFile, FileMode.Create))
                using (var doc = NGS.Templater.Configuration.Factory.Open(in2, out2, "xlsx"))
                {


                    var SheetHeader101 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, month = DateInterval  };   //MonthArray[SearchRow.FromDate.Month - 1]
                    doc.Process(SheetHeader101);
                   
                    var paramList101 = new
                    {
                        TotalRows = tblResult.Rows.Count.ToString(),
                      
                    };

                    doc.Process(paramList101);

                    // total for all mosads
                    blFDClaimsManage objExcel = new blFDClaimsManage();
                    objExcel.BuildTotalClaimReportForExcel(SearchRow.FromDate, SearchRow.ToDate, SearchRow.MosadCode, SearchRow.ClaimType, UserName);

                    DataTable tblTotalResult = objReport.GetDataForExcelReport(UserName, 102).Tables[0];
                    DataView HospitalTotalview = new DataView(tblTotalResult);
                    HospitalTotalview.RowFilter = "Field11>''";
                    DataView MahozotTotalview = new DataView(tblTotalResult);
                    MahozotTotalview.RowFilter = "Field15>''";

                    DataTable HospitalTotalResult = HospitalTotalview.ToTable(false, "Field11", "Field12", "Field13", "Field14", "Field20", "Field21", "Field22", "Field23", "Field24", "Field25");
                    DataTable MahozotTotalResult = MahozotTotalview.ToTable(false, "Field15", "Field16", "Field17", "Field18", "Field26", "Field27", "Field28", "Field29", "Field30", "Field31");

                    doc.Process(HospitalTotalResult);
                    doc.Process(MahozotTotalResult);



                    doc.Process(tblResult);



                }

                using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(FinalUserFile, true))
                {
                    WorkbookPart wbPart = spreadsheet.WorkbookPart;

                    Sheets sheets = wbPart.Workbook.GetFirstChild<Sheets>();


                    // 🎯 Find "Unlicensed" sheet
                    Sheet unlicensedSheet = sheets.Elements<Sheet>()
                        .FirstOrDefault(s =>
                            s.Name != null &&
                            s.Name.Value.IndexOf("Unlicensed", StringComparison.OrdinalIgnoreCase) >= 0);

                    if (unlicensedSheet != null)
                    {
                        System.Diagnostics.Debug.WriteLine("Removing sheet: " + unlicensedSheet.Name);

                        string relId = unlicensedSheet.Id.Value;

                        WorksheetPart worksheetPart =
                            (WorksheetPart)wbPart.GetPartById(relId);

                        unlicensedSheet.Remove();
                        wbPart.DeletePart(worksheetPart);
                    }

                    // Fix active tab
                    WorkbookView workbookView = wbPart.Workbook.BookViews
                        .Elements<WorkbookView>()
                        .FirstOrDefault();

                    if (workbookView != null)
                    {
                        workbookView.ActiveTab = 0;
                    }

                    wbPart.Workbook.Save();
                }



                break;
            #region Mosad Separated Version
            //case 10111:
            //    string[] MonthArray = { "ינואר", "פברואר", "מרץ", "אפריל", "מאי", "יוני", "יולי", "אוגוסט", "ספטמבר", "אוקטובר", "נובמבר", "דצמבר" };
            //    // FirstDep GEneral Report
            //    dsFDSearchParamas.FDSearchParamsRow SearchRow = (dsFDSearchParamas.FDSearchParamsRow)rowParams;


            //    DataView view = new DataView(tblResult);
            //    DataView viewResult = new DataView(tblResult);
            //    DataTable MosadotList = view.ToTable(true, "Field8");

            //    // each mosad report

            //    for (int i = 0; i < MosadotList.Rows.Count; i++)
            //    {


            //        string TempFileName =  i.ToString() + "_" + FileName.Replace(" ", "_").Replace(".xlsx", "") + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";
            //        string UserFile = DestinationDir + "\\" + TempFileName;


            //        using (var in2 = new FileStream(SourceFileTemplate, FileMode.Open, FileAccess.Read))
            //        using (var out2 = new FileStream(UserFile, FileMode.Create))
            //        using (var doc = NGS.Templater.Configuration.Factory.Open(in2, out2, "xlsx"))
            //        {


            //            var SheetHeader101 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, month = MonthArray[SearchRow.FromDate.Month - 1] };
            //            doc.Process(SheetHeader101);
            //            viewResult.RowFilter = "Field8='" + MosadotList.Rows[i][0].ToString() + "'";
            //            DataTable tblMosadClaims = viewResult.ToTable();

            //            var paramList101 = new
            //            {
            //                TotalRows = tblMosadClaims.Rows.Count.ToString(),
            //                mosadname = MosadotList.Rows[i][0].ToString()
            //            };

            //            doc.Process(paramList101);
            //            doc.Process(tblMosadClaims);
            //        }

            //        using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(UserFile, true))
            //        {
            //            WorkbookPart wbPart = spreadsheet.WorkbookPart;
            //            // Remove the sheet reference from the workbook.
            //            Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().First();
            //            theSheet.Remove();
            //            spreadsheet.Close();
            //        }

            //        //using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(UserFile, true))
            //        //{
            //        //    using (SpreadsheetDocument document = SpreadsheetDocument.Open(FinalUserFile, true))
            //        //    {

            //        //      // CloneSheet(spreadsheet, "Sheet1", MosadotList.Rows[i][0].ToString(), document);
            //        //        document.Close();
            //        //    }

            //        //    spreadsheet.Close();

            //        //}

            //        //using (var document = SpreadsheetDocument.Open(FinalUserFile, true))
            //        //{
            //        //    WorkbookPart wbPart = document.WorkbookPart;

            //        //    Sheets sheets = wbPart.Workbook.GetFirstChild<Sheets>();

            //        //    using (var sourceDocument = SpreadsheetDocument.Open(UserFile, true))
            //        //    {
            //        //        WorkbookPart workbookPart = sourceDocument.WorkbookPart;
            //        //        WorksheetPart sourceSheetPart = GetWorkSheetPart(workbookPart, "Sheet1");
            //        //        Sheets sourcesheets = workbookPart.Workbook.GetFirstChild<Sheets>();

            //        //        SpreadsheetDocument tempSheet = SpreadsheetDocument.Create(new MemoryStream(), sourceDocument.DocumentType);
            //        //        WorkbookPart tempWorkbookPart = tempSheet.AddWorkbookPart();
            //        //        WorksheetPart tempWorksheetPart = tempWorkbookPart.AddPart(sourceSheetPart);
            //        //        WorksheetPart clonedSheet = workbookPart.AddPart(tempWorksheetPart);

            //        //        Sheet copiedSheet = new Sheet();
            //        //        copiedSheet.Name = MosadotList.Rows[i][0].ToString(); 
            //        //        copiedSheet.Id = workbookPart.GetIdOfPart(clonedSheet);
            //        //        copiedSheet.SheetId = (uint)sheets.ChildElements.Count + 1;

            //        //        sheets.Append(copiedSheet);
            //        //        //wbPart.Workbook.Append(new Worksheet(theSheet.CloneNode(true)));
            //        //        sourceDocument.Close();
            //        //    }
            //        //    document.Close();
            //        //}


            //    }

            //    //using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(FinalUserFile, true))
            //    //{
            //    //    WorkbookPart wbPart = spreadsheet.WorkbookPart;
            //    //    // Remove the sheet reference from the workbook.
            //    //    Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().First();
            //    //    theSheet.Remove();
            //    //    spreadsheet.Close();
            //    //}

            //    // total for all mosads
            //    blFDClaimsManage objExcel = new blFDClaimsManage();
            //    objExcel.BuildTotalClaimReportForExcel(SearchRow.FromDate, SearchRow.ToDate, SearchRow.MosadCode, SearchRow.ClaimType, UserName);

            //    DataTable tblTotalResult = objReport.GetDataForExcelReport(UserName, 102).Tables[0];
            //    DataView HospitalTotalview = new DataView(tblTotalResult);
            //    HospitalTotalview.RowFilter = "Field1>''";
            //    DataView MahozotTotalview = new DataView(tblTotalResult);
            //    MahozotTotalview.RowFilter = "Field5>''";

            //    DataTable HospitalTotalResult = HospitalTotalview.ToTable(false, "Field1", "Field2", "Field3", "Field4");
            //    DataTable MahozotTotalResult = MahozotTotalview.ToTable(false, "Field5", "Field6", "Field7", "Field8");


            //    string SourceFileTemplateTotal = SourceDir + "\\FDClaimTotalReportToBL.xlsx" ;

            //    string TempFileNameTotal = 99 + "_" + FileName.Replace(" ", "_").Replace(".xlsx", "") + "_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";
            //    string UserFileTotal = DestinationDir + "\\" + TempFileNameTotal;


            //    using (var in2 = new FileStream(SourceFileTemplateTotal, FileMode.Open, FileAccess.Read))
            //    using (var out2 = new FileStream(UserFileTotal, FileMode.Create))
            //    using (var doc = NGS.Templater.Configuration.Factory.Open(in2, out2, "xlsx"))
            //    {
            //        var SheetHeader101 = new { currentdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), username = FullUserName, month = MonthArray[SearchRow.FromDate.Month - 1] };
            //        doc.Process(SheetHeader101);

            //        doc.Process(HospitalTotalResult);
            //        doc.Process(MahozotTotalResult);
            //    }
            //    using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Open(UserFileTotal, true))
            //    {
            //        WorkbookPart wbPart = spreadsheet.WorkbookPart;
            //        // Remove the sheet reference from the workbook.
            //        Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().First();
            //        theSheet.Remove();
            //        spreadsheet.Close();
            //    }


            //    break;
            #endregion
            default:
                break;
        }
       // return FinalUserFile;
    }

 
}