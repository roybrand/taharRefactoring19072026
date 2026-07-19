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
/// Summary description for RequestersAutoComplete
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class RequestersAutoComplete : System.Web.Services.WebService {

    public RequestersAutoComplete () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public IList<string[]> GetRequestersSearch(string prefixText, int count, string contextKey)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();

        if (HttpContext.Current.Cache["requesters"] == null)
            objCasheManage.GetRequesters();                

        string[] ContextKeys = contextKey.Split(':');
        int MosadCode = int.Parse(ContextKeys[0]);
        byte IsLogicalMosad = byte.Parse(ContextKeys[1]);
        byte RequesterGroup = byte.Parse(ContextKeys[2]);
       // int RequestID = int.Parse(ContextKeys[2]);

        if (MosadCode > 0)
        {
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();
            DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);

            if(IsLogicalMosad > 0)
                vMosdot.RowFilter = "Mosad=" + MosadCode;                
            else
                vMosdot.RowFilter = "Mosad IN (0," + MosadCode + ")";            
        }

        DataView vRequesters = new DataView((DataTable)HttpContext.Current.Cache["requesters"]);
      
        DataView vResult = objblSysTablesGeneral.GetAllRequestersPerMosadAndGroupForSearch(vRequesters, contextKey, prefixText);
        //DataTable tblClinics = objblSysTablesGeneral.GetAllUnitsPerMosadForSearch(int.Parse(contextKey), prefixText, count).Tables[0];
        IList<string[]> items = new List<string[]>(vResult.Count);
        if (count > vResult.Count)
            count = vResult.Count;
        for (int RowCount = 0; RowCount < count; RowCount++)
        {

            items.Add(new string[] 
                    { 
                        vResult[RowCount]["RequesterCode"].ToString()+" : "+ vResult[RowCount]["FullRequesterName"].ToString()                      
                     });
        }
        return items;
    }    
    
}
