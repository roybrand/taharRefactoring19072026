using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Data.OleDb;
using BLLibrary;


public partial class MainSite_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
    }


    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }

    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 3, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        Session["isViewAsWindow"] = "0";
        WriteToLog();
        //GetData();
    }

    private void GetData()
    {       
        DataSet dsResult = new DataSet();
        dsResult.ReadXml(@"C:\Projects\TiudRafui\Documents\HR-02-01-124.071.2011080906235.xml");
        for (int i = 0; i < dsResult.Tables.Count; i++)
        {
            if (i == 10)
            {
                SqlBulkCopy sbc = new SqlBulkCopy(ConfigurationManager.AppSettings["SqlServer"]);
                sbc.DestinationTableName = dsResult.Tables[i].TableName;
                try
                {
                    sbc.WriteToServer(dsResult.Tables[i]);
                }
                catch
                { }
            }

            ListItem tmpItem = new ListItem(dsResult.Tables[i].TableName, i.ToString());
            sltTables.Items.Add(tmpItem);
           
        }
        
    }
    protected void sltTables_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet dsResult = new DataSet();
        dsResult.ReadXml(@"C:\Projects\TiudRafui\Documents\HR-02-01-124.071.2011080906235.xml");
        grdResult.DataSource = dsResult.Tables[int.Parse(sltTables.SelectedValue)];
        grdResult.DataBind();

    }
}