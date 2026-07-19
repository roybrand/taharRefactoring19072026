using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Collections.Generic;
using BLLibrary;
using DALLibrary.DataSets;
using System.Data;

public partial class SysTablesManage_SysTablesGeneral_MorService4RequesterManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        blRequests objRequest = new blRequests();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        DataSet dsDPTables = objRequest.GetRequestGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0, 0);
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);

    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (inpRequester.SelectedIndex > 0)
            MorServicesRequester1.SetParams(long.Parse(inpRequester.SelectedValue));
    }
    protected void inpRequesterGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        MorServicesRequester1.SetParams(0);
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue),0);
        
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);
      
        if (inpRequester.Items.Count > 2)
        {
            inpRequester.SelectedIndex = 0;
            inpRequester.Focus();
            inpRequester.Enabled = true;
        }
        inpRequesterGroup.SelectedIndex = -1;
        try
        {
            inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;
        }
        catch 
        {
            
           
        }
        
       
    }

    protected void inpRequester_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnAdd.Enabled = inpRequester.SelectedIndex > 0;
    }
}