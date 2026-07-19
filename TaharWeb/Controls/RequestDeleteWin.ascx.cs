using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;

public partial class Controls_RequestDeleteWin : System.Web.UI.UserControl
{    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["RequestID"] != null)
            {
                ViewState["CurrentRequestID"] = Request["RequestID"];
            }
            BuildCombo();
        }
    }
    protected void BuildCombo()
    {
        blSysTablesGeneral objSys = new blSysTablesGeneral();
        sltReasons.DataTextField = "ReasonDesc";
        sltReasons.DataValueField = "ReasonCode";
        sltReasons.DataSource = objSys.GetAllDataFromSingleTable("Tbl_RequestDeleteReasons");
        sltReasons.DataBind();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        blRequests objblRequests = new blRequests();
        objblRequests.DeleteRequest(long.Parse(ViewState["CurrentRequestID"].ToString()), int.Parse(sltReasons.SelectedValue), Session["UserName"].ToString());
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Refresh", "RefreshRequest()", true);
    }
    public void UpdateRequestID(long RequestID)
    {
        ViewState["CurrentRequestID"] = RequestID;
    }
}