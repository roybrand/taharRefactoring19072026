using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class SysTablesManage_SysTablesGeneral_GloobalParamsManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {        
    }
    protected void btnRefreshCache_Click(object sender, EventArgs e)
    {
        CacheManage obj = new CacheManage();
        obj.RefreshCache();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            ClicksDataPatients obj = new ClicksDataPatients();
            string ErrorMessage = obj.SetPatientTZToClicks(long.Parse("5339259"), 1000, User.Identity.Name);
        }
        catch (Exception ex)
        {

            lblerror.Text = ex.Message;
        }
       
    }
}