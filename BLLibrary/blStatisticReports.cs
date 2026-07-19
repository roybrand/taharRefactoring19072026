using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;

namespace BLLibrary
{
    public class blStatisticReports
    {
        private dlStatisticReports objStatisticReports;
        public blStatisticReports()
        {
            objStatisticReports = new dlStatisticReports();
        }

        public DataSet GetReport(int Mosad, short ReportType, DateTime FromDate, DateTime ToDate)
        {
            return objStatisticReports.GetReport(Mosad, ReportType, FromDate, ToDate);
        }
        
        public void BuildStatisticsReportForExcel(int Mosad,  DateTime FromDate, DateTime ToDate, short ReportType,string UserName)
        {
             objStatisticReports.BuildStatisticsReportForExcel(Mosad,  FromDate, ToDate, ReportType, UserName);
        }

        public DataSet GetDataForExcelReport(string UserName, int ReportType)
        {
            return objStatisticReports.GetDataForExcelReport(UserName,ReportType);

        }
    }
}
