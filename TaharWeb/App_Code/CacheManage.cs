using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLLibrary;
using System.Data;

/// <summary>
/// Summary description for CasheManage
/// </summary>
public class CacheManage
{
	public CacheManage()
	{
		
	}
    public void BuildCashe()
    {
        GetUnits();
        GetTarifs();
        GetGlobalParams();
        GetMosdot();
        GetDoctors();
        GetMenuSite();
        GetGroups();
        GetWSUrls();
        GetHospArchives();
        GetHollidays();
        GetMosdotLogical();
        GetRequesters();
        GetRequestersSub();
        GetErrorMessages();
    }
    public void RefreshCache()
    {
        HttpContext.Current.Cache.Remove("units");
        HttpContext.Current.Cache.Remove("cities");
        HttpContext.Current.Cache.Remove("tarifs");
        HttpContext.Current.Cache.Remove("global");
        HttpContext.Current.Cache.Remove("mosdot");
        HttpContext.Current.Cache.Remove("doctors");
        HttpContext.Current.Cache.Remove("Menu");
        HttpContext.Current.Cache.Remove("rightgroups");
        HttpContext.Current.Cache.Remove("wsurls");
        HttpContext.Current.Cache.Remove("hosparchives");
        HttpContext.Current.Cache.Remove("Hollidays");
        HttpContext.Current.Cache.Remove("mosdottoLogical");
        HttpContext.Current.Cache.Remove("requesters");
        HttpContext.Current.Cache.Remove("requesterssub");
        BuildCashe();
    }
    #region Cache Units
    public void GetUnits()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
       
        if (HttpContext.Current.Cache["units"] == null)
        {
            HttpContext.Current.Cache.Insert("units", objblSysTablesGeneral.GetAllUnits().Tables[0]);
        }

    }
    public void UpdateUnits()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["units"] == null)
        {
            HttpContext.Current.Cache.Insert("units", objblSysTablesGeneral.GetAllUnits().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("units");
            HttpContext.Current.Cache.Insert("units", objblSysTablesGeneral.GetAllUnits().Tables[0]);
        }
    }
    #endregion
    #region Cache Cities
    public void GetCities()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["cities"] == null)
        {
            HttpContext.Current.Cache.Insert("cities", objblSysTablesGeneral.GetCities().Tables[0]);
        }

    }
    public void UpdateCities()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["cities"] == null)
        {
            HttpContext.Current.Cache.Insert("cities", objblSysTablesGeneral.GetCities().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("cities");
            HttpContext.Current.Cache.Insert("cities", objblSysTablesGeneral.GetCities().Tables[0]);
        }
    }
    #endregion
    #region Cache Tarifs
    public void GetTarifs()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["tarifs"] == null)
        {
            DataSet dsResult= objblSysTablesGeneral.GetAllTaarifs();
            HttpContext.Current.Cache.Insert("tarifs", dsResult.Tables[0]);
            HttpContext.Current.Cache.Insert("tarifsExceptions", dsResult.Tables[1]);
        }

    }
    public void UpdateTarifs()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["tarifs"] == null)
        {
            DataSet dsResult = objblSysTablesGeneral.GetAllTaarifs();
            HttpContext.Current.Cache.Insert("tarifs", dsResult.Tables[0]);
            HttpContext.Current.Cache.Insert("tarifsExceptions", dsResult.Tables[1]);
        }
        else
        {
            DataSet dsResult = objblSysTablesGeneral.GetAllTaarifs();
            HttpContext.Current.Cache.Remove("tarifs");
            HttpContext.Current.Cache.Remove("tarifsExceptions");
            HttpContext.Current.Cache.Insert("tarifs", dsResult.Tables[0]);
            HttpContext.Current.Cache.Insert("tarifsExceptions", dsResult.Tables[1]);
        }
    }
    #endregion
    #region Cache Global
    public void GetGlobalParams()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["global"] == null)
        {
            HttpContext.Current.Cache.Insert("global", objblSysTablesGeneral.GetAllParams().Tables[0]);
        }

    }
    public void UpdatetGlobalParams()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["global"] == null)
        {
            HttpContext.Current.Cache.Insert("global", objblSysTablesGeneral.GetAllParams().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("global");
            HttpContext.Current.Cache.Insert("global", objblSysTablesGeneral.GetAllParams().Tables[0]);
        }
    }
    #endregion
    #region Cache Mosadot
    public void GetMosdot()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["mosdot"] == null)
        {
            HttpContext.Current.Cache.Insert("mosdot", objblSysTablesGeneral.GetAllMosadot().Tables[0]);
        }
    }
    public void UpdateMosdot()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["mosdot"] == null)
        {
            HttpContext.Current.Cache.Insert("mosdot", objblSysTablesGeneral.GetAllMosadot().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("mosdot");
            HttpContext.Current.Cache.Insert("mosdot", objblSysTablesGeneral.GetAllMosadot().Tables[0]);
        }
    }
    public void GetMosdotLogical()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
        {
            HttpContext.Current.Cache.Insert("mosdottoLogical", objblSysTablesGeneral.GetAllMosadotLogical().Tables[0]);
        }
    }
    public void UpdateMosdotLogical()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
        {
            HttpContext.Current.Cache.Insert("mosdottoLogical", objblSysTablesGeneral.GetAllMosadotLogical().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("mosdottoLogical");
            HttpContext.Current.Cache.Insert("mosdottoLogical", objblSysTablesGeneral.GetAllMosadotLogical().Tables[0]);
        }
    }
    #endregion
    #region Cache Doctors
    public void GetDoctors()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["doctors"] == null)
        {
            HttpContext.Current.Cache.Insert("doctors", objblSysTablesGeneral.GetAllDoctors().Tables[0]);
        }

    }
    public void UpdateDoctors()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["doctors"] == null)
        {
            HttpContext.Current.Cache.Insert("doctors", objblSysTablesGeneral.GetAllDoctors().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("doctors");
            HttpContext.Current.Cache.Insert("doctors", objblSysTablesGeneral.GetAllDoctors().Tables[0]);
        }
    }
    #endregion
    #region Cache Menu
    public void GetMenuSite()
    {
        blSecurity objblSecurity = new blSecurity();

        //if (HttpContext.Current.Cache["Menu"] == null)
        //{
            HttpContext.Current.Cache.Insert("Menu", objblSecurity.BuildSiteMenu("''",1));
        //}

    }
    public void UpdateMenuSite()
    {
        blSecurity objblSecurity = new blSecurity();
        if (HttpContext.Current.Cache["Menu"] == null)
        {
            HttpContext.Current.Cache.Insert("Menu", objblSecurity.BuildSiteMenu("''", 1));
        }
        else
        {
            HttpContext.Current.Cache.Remove("Menu");
            HttpContext.Current.Cache.Insert("Menu", objblSecurity.BuildSiteMenu("''", 1));
        }
    }
    #endregion
    #region Cache Group Rights
    public void GetGroups()
    {
        blSecurity objblSysTablesGeneral = new blSecurity();

        if (HttpContext.Current.Cache["rightgroups"] == null)
        {
            HttpContext.Current.Cache.Insert("rightgroups", objblSysTablesGeneral.GetPermissionTypes().Tables[0]);
        }

    }
    public void UpdateGroups()
    {
        blSecurity objblSysTablesGeneral = new blSecurity();
        if (HttpContext.Current.Cache["rightgroups"] == null)
        {
            HttpContext.Current.Cache.Insert("rightgroups", objblSysTablesGeneral.GetPermissionTypes().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("rightgroups");
            HttpContext.Current.Cache.Insert("rightgroups", objblSysTablesGeneral.GetPermissionTypes().Tables[0]);
        }
    }
    #endregion
    #region Cache WS Urls for mosadot
    public void GetWSUrls()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["wsurls"] == null)
        {
            HttpContext.Current.Cache.Insert("wsurls", objblSysTablesGeneral.GetAllWsUrls().Tables[0]);
        }
    }
    public void UpdateWSUrls()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["wsurls"] == null)
        {
            HttpContext.Current.Cache.Insert("wsurls", objblSysTablesGeneral.GetAllWsUrls().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("wsurls");
            HttpContext.Current.Cache.Insert("wsurls", objblSysTablesGeneral.GetAllWsUrls().Tables[0]);
        }
    }
    #endregion

    #region Cache WS Urls for mosadot
    public void GetHollidays()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["Hollidays"] == null)
        {
            HttpContext.Current.Cache.Insert("Hollidays", objblSysTablesGeneral.GetHolidays().Tables[0]);
        }
    }
    public void UpdateHollidays()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["Hollidays"] == null)
        {
            HttpContext.Current.Cache.Insert("Hollidays", objblSysTablesGeneral.GetHolidays().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("Hollidays");
            HttpContext.Current.Cache.Insert("Hollidays", objblSysTablesGeneral.GetHolidays().Tables[0]);
        }
    }
    #endregion
    #region Cache Hospital Archives
    public void GetHospArchives()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["hosparchives"] == null)
        {
            HttpContext.Current.Cache.Insert("hosparchives", objblSysTablesGeneral.GetAllHospArchives().Tables[0]);
        }
    }
    public void UpdateHospArchives()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["hosparchives"] == null)
        {
            HttpContext.Current.Cache.Insert("hosparchives", objblSysTablesGeneral.GetAllHospArchives().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("hosparchives");
            HttpContext.Current.Cache.Insert("hosparchives", objblSysTablesGeneral.GetAllHospArchives().Tables[0]);
        }
    }
    #endregion
    #region Cache Requesters
    public void GetRequesters()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["requesters"] == null)
        {
            HttpContext.Current.Cache.Insert("requesters", objblSysTablesGeneral.GetAllRequesters().Tables[0]);
        }

    }

    public void UpdateRequesters()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["requesters"] == null)
        {
            HttpContext.Current.Cache.Insert("requesters", objblSysTablesGeneral.GetAllRequesters().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("requesters");
            HttpContext.Current.Cache.Insert("requesters", objblSysTablesGeneral.GetAllRequesters().Tables[0]);
        }
    }
    #endregion

    #region Cache RequestersSub
    public void GetRequestersSub()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["requesterssub"] == null)
        {
            HttpContext.Current.Cache.Insert("requesterssub", objblSysTablesGeneral.GetAllRequestersSub().Tables[0]);
        }

    }

    public void UpdateRequestersSub()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["requesterssub"] == null)
        {
            HttpContext.Current.Cache.Insert("requesterssub", objblSysTablesGeneral.GetAllRequestersSub().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("requesterssub");
            HttpContext.Current.Cache.Insert("requesterssub", objblSysTablesGeneral.GetAllRequestersSub().Tables[0]);
        }
    }
    #endregion

    #region Cache System Error Messages
    public void GetErrorMessages()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        if (HttpContext.Current.Cache["errormessages"] == null)
        {
            HttpContext.Current.Cache.Insert("errormessages", objblSysTablesGeneral.GetAllSystemErrorMessages().Tables[0]);
        }
    }
    public void UpdateErrorMessages()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        if (HttpContext.Current.Cache["errormessages"] == null)
        {
            HttpContext.Current.Cache.Insert("errormessages", objblSysTablesGeneral.GetAllSystemErrorMessages().Tables[0]);
        }
        else
        {
            HttpContext.Current.Cache.Remove("errormessages");
            HttpContext.Current.Cache.Insert("errormessages", objblSysTablesGeneral.GetAllSystemErrorMessages().Tables[0]);
        }
    }
   
    #endregion
}