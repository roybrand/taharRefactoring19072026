using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data;
using BLLibrary;
using System.Collections.Generic;

/// <summary>
/// Summary description for ClinicsAutoComplite
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class ClinicsAutoComplite : System.Web.Services.WebService
{

    public ClinicsAutoComplite()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public IList<string[]> GetClinicsSearch(string prefixText, int count, string contextKey)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();

        string[] ContextKeys = contextKey.Split(':');
        int MosadCode = int.Parse(ContextKeys[0]);
        
        if (MosadCode == -2 || (MosadCode == -3 && ContextKeys.Length>1)) // for search 
            MosadCode = int.Parse(ContextKeys[1]);        

        bool isLogical = false;
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);
        if (MosadCode > 0)
        {
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();
            DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
            
            vMosdot.RowFilter = "Mosad=" + MosadCode;
            if (vMosdot.Count > 0)
                isLogical = vMosdot[0]["isLogicalMosad"].ToString().Equals("1");

        }

        

        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
        DataView vResult = objblSysTablesGeneral.GetAllUnitsPerMosadForSearch(vClinics, contextKey, prefixText, isLogical, vMosdotLogic);
        //DataTable tblClinics = objblSysTablesGeneral.GetAllUnitsPerMosadForSearch(int.Parse(contextKey), prefixText, count).Tables[0];       

        IList<string[]> items = new List<string[]>(vResult.Count);
        if (count > vResult.Count)
            count = vResult.Count;
        for (int RowCount = 0; RowCount < count; RowCount++)
            {
                
                items.Add(new string[] 
                    { 
                        vResult[RowCount]["UnitCode"].ToString()+" : "+ vResult[RowCount]["UnitDesc"].ToString() 
                     
                     });
            }
            return items;
    }



}

