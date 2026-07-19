using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using BLLibrary;
using System.IO;

public partial class Controls_TopMenu : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        try
        {
            lblSviva.Text = ConfigurationManager.AppSettings["TestSite"];
        }
        catch
        {


        }
        lnkHomepage.NavigateUrl = ConfigurationManager.AppSettings["Site"] + "default.aspx";
        if(Session["RightsList"]!=null)
           if (Session["RightsList"].ToString().IndexOf("'none'") < 0 && Session["RightsList"].ToString().Length>0)    // check if user did login and has any rights 
             BuildMenu();
    }
    private void BuildMenu()
    {
        
        SetMahozName();
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["Menu"] == null)
            objCasheManage.GetMenuSite();

        DataSet dsResult = (DataSet)HttpContext.Current.Cache["Menu"];
        DataView vLevel1 = new DataView(dsResult.Tables[0]);
        DataView vLevel2 = new DataView(dsResult.Tables[1]);
        DataView vLevel3 = new DataView(dsResult.Tables[2]);
       
        mainMenu.Items.Clear();
        
        vLevel1.RowFilter = "RightCode in (" + Session["UserRightsList"].ToString().Trim() + ")";
        DataTable dtTable1 = vLevel1.ToTable(true, "MenuKey", "Title", "Description", "Active", "OrderMenu", "Link", "LinkMap", "Upd", "Level1", "Type", "MainPageOnly", "IsPopUp", "Location");

        foreach (DataRow myRow in dtTable1.Rows) //dsResult.Tables[0].Rows)
        {
            MenuItem myItem = new MenuItem(myRow["Title"].ToString(), "", "", myRow["LinkMap"].ToString());
            mainMenu.Items.Add(myItem);
            vLevel2.RowFilter = "Level1=" + myRow["MenuKey"].ToString() + " and (RightCode in (" + Session["UserRightsList"].ToString().Trim() + "))";
            DataTable dtTable2 = vLevel2.ToTable(true, "MenuKey", "Title", "Description", "Active", "OrderMenu", "Link", "LinkMap", "Upd", "Level1", "Type", "MainPageOnly", "IsPopUp", "Location");

            for (int Menucount = 0; Menucount < dtTable2.Rows.Count; Menucount++) //vLevel2.Count; Menucount++)
            {
                MenuItem myItem1 = new MenuItem(dtTable2.Rows[Menucount]["Title"].ToString(), "", "", dtTable2.Rows[Menucount]["LinkMap"].ToString());
                //MenuItem myItem1 = new MenuItem(vLevel2[Menucount]["Title"].ToString(), "", "", vLevel2[Menucount]["LinkMap"].ToString());
                mainMenu.Items[mainMenu.Items.Count - 1].ChildItems.Add(myItem1);

                vLevel3.RowFilter = "Level1=" + dtTable2.Rows[Menucount]["MenuKey"].ToString() + " and (RightCode in (" + Session["UserRightsList"].ToString().Trim() + "))";
                //vLevel3.RowFilter = "Level1=" + vLevel2[Menucount]["MenuKey"].ToString() + " and (RightCode =''  or RightCode in (" + Session["UserRightsList"].ToString().Trim() + "))";
                DataTable dtTable3 = vLevel3.ToTable(true, "MenuKey", "Title", "Description", "Active", "OrderMenu", "Link", "LinkMap", "Upd", "Level1", "Type", "MainPageOnly", "IsPopUp", "Location");

                for (int Menucount1 = 0; Menucount1 < dtTable3.Rows.Count; Menucount1++)
                //for (int Menucount1 = 0; Menucount1 < vLevel3.Count; Menucount1++)
                {
                    MenuItem myItem2 = new MenuItem(dtTable3.Rows[Menucount1]["Title"].ToString(), "", "", dtTable3.Rows[Menucount1]["LinkMap"].ToString());
                    //MenuItem myItem2 = new MenuItem(vLevel3[Menucount1]["Title"].ToString(), "", "", vLevel3[Menucount1]["LinkMap"].ToString());
                    mainMenu.Items[mainMenu.Items.Count - 1].ChildItems[mainMenu.Items[mainMenu.Items.Count - 1].ChildItems.Count - 1].ChildItems.Add(myItem2);
                }
            }
        }
        SetGeneralLink();
    }
    private void SetMahozName()
    {
        try
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblResult = objblSysTablesGeneral.GetUnitProps(int.Parse(Session["UserMosad"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                lblMahoz.Text = tblResult.Rows[0]["UnitDesc"].ToString();
                Session["UserMosadName"] = lblMahoz.Text;
                if (tblResult.Rows[0]["MosadLogo"].ToString().Trim().Length > 0)
                {
                    imgLogo.ImageUrl = "~/SitePics/" + tblResult.Rows[0]["MosadLogo"].ToString().Trim();
                }
            }
        }
        catch 
        {

           
        }
       
    }
    void FindMenuItems(MenuItem mi, List<MenuItem> list)
    {
        foreach (MenuItem child in mi.ChildItems)
        {
            list.Add(child);
        }

        foreach (MenuItem child in mi.ChildItems)
        {
            FindMenuItems(child, list);
        }
    }

    void FindParents(MenuItem mi, List<MenuItem> list)
    {
        if (mi.Parent != null)
        {
            if (mi.Parent != mainMenu.Items[0])
            {
                list.Add(mi.Parent);
                FindParents(mi.Parent, list);
            }
        }
    }

    
    protected void mainMenu_PreRender(object sender, EventArgs e)
    {
        //if (Session["UserName"] != null)
        //    if (Session["UserName"].ToString().Trim().Length > 0)
        //    {
        //        if (!Page.ClientScript.IsStartupScriptRegistered("addClickBehavior"))
        //            Page.ClientScript.RegisterStartupScript(Page.GetType(), "addClickBehavior", "addClickBehavior(document.getElementById('" + mainMenu.ClientID + "'));", true);
        //    }
    }
    private void SetGeneralLink()
    {
        lnkRashunot.Visible = true;
        if (Session["TaharSystemCode"] == null)
            Session["TaharSystemCode"] = 1;
        if (Session["TaharSystemCode"].ToString().Equals("2"))
        {
            lnkRashunot.NavigateUrl = "https://keshev.nioi.gov.il";
            lnkRashunot.ToolTip = "קישור למערכת קש''ב של ביטוח לאומי";

        }
    }
}
