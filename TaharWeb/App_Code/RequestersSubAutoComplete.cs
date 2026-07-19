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
/// Summary description for RequestersSubAutoComplete
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class RequestersSubAutoComplete : System.Web.Services.WebService {

    public RequestersSubAutoComplete () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public IList<string[]> GetRequestersSubSearch(string prefixText, int count, string contextKey)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();

        if (HttpContext.Current.Cache["requesterssub"] == null)
            objCasheManage.GetRequestersSub();                

        string[] ContextKeys = contextKey.Split(':');
        int RequesterRowID = int.Parse(ContextKeys[0]);
        //byte IsLogicalMosad = byte.Parse(ContextKeys[1]);
        //byte RequesterGroup = byte.Parse(ContextKeys[2]);
       // int RequestID = int.Parse(ContextKeys[2]);

        if (RequesterRowID > 0)
        {
            if (HttpContext.Current.Cache["requesters"] == null)
                objCasheManage.GetRequesters();
            DataView vRequesters = new DataView((DataTable)HttpContext.Current.Cache["requesters"]);           
            vRequesters.RowFilter = "RequesterRowID=" + RequesterRowID;                
        }

        DataView vRequestersSub = new DataView((DataTable)HttpContext.Current.Cache["requesterssub"]);
        DataView vResult = objblSysTablesGeneral.GetAllRequestersSubPerRequesterForSearch(vRequestersSub, contextKey, prefixText);
        //DataTable tblClinics = objblSysTablesGeneral.GetAllUnitsPerMosadForSearch(int.Parse(contextKey), prefixText, count).Tables[0];
        IList<string[]> items = new List<string[]>(vResult.Count);
        if (count > vResult.Count)
            count = vResult.Count;
        for (int RowCount = 0; RowCount < count; RowCount++)
        {

            items.Add(new string[] 
                    { 
                        vResult[RowCount]["RequesterSubRowID"].ToString()+" : "+ vResult[RowCount]["RequesterSubName"].ToString()                      
                     });
        }
        return items;
    }    
    
}
