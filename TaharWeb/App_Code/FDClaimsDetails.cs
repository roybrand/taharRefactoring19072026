using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DALLibrary.DataSets;

/// <summary>dsFDClaims
/// Summary description for FDClaimsDetails
/// </summary>
public class FDClaimsDetails
{
    //public dsFDClaims.FD_ClaimsToBLRow FDClaimsToBLRow;
    //
    static string _FDTempPDFFiles;  // קבצי משתמש לפני העברה לבט"ל  \\clalit\dfs$\TaharFiles\Dev\FirstDepartment\PDFFiledDirectories\TempFilesBeforeSending\
    //public static string FDPDFFilesToBTL;  //  
    static string _FDCyberArcToBTL;  // כספת קבצים ממחלקה ראשונה לביטוח לאומי   \\clalit\dfs$\TaharFiles\Dev\FirstDepartment\PDFFiledDirectories\CyberArcToBituahLeumi\
    static string _FDCyberArcFromBTL;  // כספת משוב לקבצים מביטוח לאומי למחלקה ראשונה   \\clalit\dfs$\TaharFiles\Dev\FirstDepartment\PDFFiledDirectories\CyberArcFromBituahLeumi\
    public string FDTempPDFFiles { get { return _FDTempPDFFiles; }}
    public string FDCyberArcToBTL { get { return _FDCyberArcToBTL; }}
    public string FDCyberArcFromBTL { get { return _FDCyberArcFromBTL; }}

    public FDClaimsDetails()
    {
        if (HttpContext.Current.Cache["global"] == null)
        {
            new CacheManage().GetGlobalParams();
        }

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);

        vGlobals.RowFilter = "ParamCode='FDTempPDFFiles'";
        if (vGlobals.Count > 0)
        {
            _FDTempPDFFiles = vGlobals[0]["ParamValue"].ToString();

        }
        //vGlobals.RowFilter = "ParamCode='FDPDFFilesToBTL' ";
        //if (vGlobals.Count > 0)
        //{
        //    FDPDFFilesToBTL = vGlobals[0]["ParamValue"].ToString();
        //}

        vGlobals.RowFilter = "ParamCode='FDCyberArcToBTL' ";
        if (vGlobals.Count > 0)
        {
            _FDCyberArcToBTL = vGlobals[0]["ParamValue"].ToString();
        }

        vGlobals.RowFilter = "ParamCode='FDCyberArcFromBTL' ";
        if (vGlobals.Count > 0)
        {
            _FDCyberArcFromBTL = vGlobals[0]["ParamValue"].ToString();
        }
    }
}