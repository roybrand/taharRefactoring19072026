using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using BLLibrary;
using System.Data;

/// <summary>
/// Summary description for DoctorsAutoComlete
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class DoctorsAutoComlete : System.Web.Services.WebService {

    public DoctorsAutoComlete () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public IList<string[]> GetDoctorsSearch(string prefixText, int count)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["doctors"] == null)
            objCasheManage.GetUnits();

        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["doctors"]);
        DataView vResult = objblSysTablesGeneral.GetAllDoctorsForSearch(vClinics, prefixText);
        
        IList<string[]> items = new List<string[]>(vResult.Count);
        if (count > vResult.Count)
            count = vResult.Count;
        for (int RowCount = 0; RowCount < count; RowCount++)
        {

            items.Add(new string[] 
                    { 
                        vResult[RowCount]["Doctorname"].ToString()
                     
                     });
        }
        return items;
    }

    
}
