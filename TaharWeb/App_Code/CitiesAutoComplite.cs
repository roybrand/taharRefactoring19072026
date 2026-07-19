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
/// Summary description for CitiesAutoComplite
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class CitiesAutoComplite : System.Web.Services.WebService
{

    public CitiesAutoComplite()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public IList<string[]> GetCitiesSearch(string prefixText, int count)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCacheManage = new CacheManage();
        if (HttpContext.Current.Cache["cities"] == null)
            objCacheManage.GetCities();

        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["cities"]);
        DataView vResult = objblSysTablesGeneral.GetCitiesForSearch(vClinics,prefixText);
        IList<string[]> items = new List<string[]>(vResult.Count);
        if (count > vResult.Count)
            count = vResult.Count;
        for (int RowCount = 0; RowCount < count; RowCount++)
        {

            items.Add(new string[] 
                    { 
                        vResult[RowCount]["CityName"].ToString() 
                     
                     });
        }
        return items;
    }

}

