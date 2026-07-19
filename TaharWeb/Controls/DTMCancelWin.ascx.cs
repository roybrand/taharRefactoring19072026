using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;

public partial class Controls_DTMCancelWin : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["DTMCode"] != null)
            {
                ViewState["DTMCode"] = Request["DTMCode"];
            }
            BuildCombo();
        }
    }
    protected void BuildCombo()
    {
        blSysTablesGeneral objSys = new blSysTablesGeneral();
        sltReasons.DataValueField = "CancelReason";
        sltReasons.DataTextField = "ReasonDesc";
        sltReasons.DataSource = objSys.GetAllDataFromSingleTable("Tbl_DTMCancelReasons");
        sltReasons.DataBind();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        blRequirements objblrequirements = new blRequirements();
        objblrequirements.DTMCancelingWithReason(int.Parse(ViewState["DTMCode"].ToString()), short.Parse(sltReasons.SelectedValue), inpCancelComments.Text, Session["UserName"].ToString());
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Refresh", "RefreshPage()", true);
    }
   
}