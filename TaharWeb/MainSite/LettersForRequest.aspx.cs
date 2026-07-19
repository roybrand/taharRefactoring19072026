using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;

public partial class MainSite_LettersForRequest : System.Web.UI.Page
{
    private long _RequirementID;
    public long RequirementID
    {
        get
        { return _RequirementID; }
        set
        { _RequirementID = value; }

    }
    private void GetLettersHistory()
    {
        blRequests objblRequests = new blRequests();
        var RequestID = HttpContext.Current.Request.QueryString["RequestID"];
        grdLetters.DataSource = objblRequests.GetLettersHistoryForRequirement(long.Parse(ViewState["RequirementID"].ToString())).Tables[0];
        grdLetters.DataBind();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["RequirementID"] != null)
            {
                ViewState["RequirementID"] = Request["RequirementID"];
                GetLettersHistory();
            }
        }
    }
    protected void grdLetters_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        HyperLink lnkForLetter = (HyperLink)e.Row.FindControl("lnkLetter");
        if (lnkForLetter != null)
        {
            if (grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString().Trim().Length > 0)
            {
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromOTService('" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "'," + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString() + ",1);";
            }
            else
            {
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromHistory(" + grdLetters.DataKeys[e.Row.RowIndex].Values["RowID"].ToString() + ")";

            }
        }
    }
}