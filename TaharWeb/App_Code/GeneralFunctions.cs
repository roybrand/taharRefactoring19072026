using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;


/// <summary>
/// Summary description for GeneralFunctions
/// </summary>
public class GeneralFunctions
{
	public GeneralFunctions()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void SetUrgenMekademToTarif(int UrgencyType,out DateTime ReceiveDate,out decimal UrgenTaarifPref,out int DaysToRecive,int Mosad,DateTime RequirementCreateDate)
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        vTarifs.RowFilter = "taariftype=" + UrgencyType;
        if (vTarifs.Count > 0)
        {
            UrgenTaarifPref = decimal.Parse(vTarifs[0]["MekademTaarif"].ToString());
            DaysToRecive = int.Parse(vTarifs[0]["DayNumbers"].ToString());
        }
        else
        {
            UrgenTaarifPref = 1;
            DaysToRecive=0;
        }
        SetRecieveDaysTimes(DaysToRecive, out ReceiveDate, Mosad, RequirementCreateDate);
    }

    private void SetRecieveDaysTimes(int DaysToReciev, out DateTime ReceiveDate,int Mosad,DateTime RequirementCreateDate)
    {
        if (DaysToReciev > 0)
        {
            XDateTime sDate = new XDateTime(RequirementCreateDate == DateTime.MinValue ? DateTime.Today.ToString() : RequirementCreateDate.ToString(), XDateTimeType.Business);
            sDate.AddBusinessDays((short)DaysToReciev);
            ReceiveDate = sDate.Date;
           
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();

            DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
            vMosdot.RowFilter = "Mosad=" + Mosad;

            int ClinicDays = Convert.ToInt32(DaysToReciev * decimal.Parse(vMosdot[0]["UrgenDaysMekadem"].ToString()) / 100);
            XDateTime sDate1 = new XDateTime(DateTime.Today.ToString(), XDateTimeType.Business);
            sDate1.AddBusinessDays((short)ClinicDays);
            ReceiveDate = sDate1.Date;

        }
        else
        {
            ReceiveDate = DateTime.MinValue;
        }
    }

    [DllImport("user32.dll")]
    static extern int GetWindowThreadProcessId(int hWnd, out int lpdwProcessId);
    //public int GetExcelProcessId(Microsoft.Office.Interop.Excel.Application excelApp)
    //{
    //    int id;
    //    GetWindowThreadProcessId(excelApp.Hwnd, out id);
    //    return id;
    //}
    public static bool isTaarifTypeExistsForDate(DateTime RequestDate, int TaarifType)
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        vTarifs.RowFilter = "Taariftype="+ TaarifType + " and ValidSince<='" + RequestDate.ToString("dd/MM/yyyy") + "'";
        return vTarifs.Count > 0;
    }

    public static string GetResponseContentTypeByFileType(string FileName)
    {
        string ContentType="application/pdf";
        //int l = FileName.Split('.').Last().Length;
        //string FileExtension = FileName.Substring(FileName.Length - l, l).Replace(".", "");
        string FileExtension = FileName.Substring(FileName.Length - 4, 4).Replace(".", "");
        switch (FileExtension.ToLower())
        {
            case "pdf":
                ContentType = "application/pdf";
                break;
            case "doc":
                ContentType = "application/msword";
                break;
            case "docx":
                ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                break;
            case "xls": ContentType = "application/vnd.ms-excel";
                break;
            case "xlsx":
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                break;
            case "jpg": 
            case "jpeg":
                ContentType = "image/jpeg";
                break;
            case "mht":
                ContentType = "multipart/mixed";
                break;
            case "txt":
                ContentType = "text/plain";
                break;
            case "msg":
                ContentType = "application/vnd.ms-outlook";
                break;
            case "tiff":
            case "tif":
                ContentType = "image/tiff";
                break;
            case "rtf":
                ContentType = "application/rtf";
                break;
            case "png":
                ContentType = "image/png";
                break;
            default:
                
                break;
        }
        return ContentType;
    }
}