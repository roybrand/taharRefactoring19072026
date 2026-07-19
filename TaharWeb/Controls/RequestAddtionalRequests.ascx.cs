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
using BLLibrary;

public partial class Controls_RequestAddtionalRequests : System.Web.UI.UserControl
{
    private long _RequestID=0;
    private long _TZNumber;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    public long TZNumber
    {
        get
        { return _TZNumber; }
        set
        { _TZNumber = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        lblSearchRequirements.Text = "";
        if (_TZNumber > 0)
        {
            ViewState["SortOrder"] = "RequestID desc";
            ViewState["RequirementSortOrder"] = "RequirementNumber";
            ViewState["RequestNumber"] = _RequestID;
            ViewState["TZNumber"] = _TZNumber;
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            GetData();
        }
        else
        {
            lblSearchResult.Text = "אין בקשות נוספות";
           
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
    private void GetData()
    {
        blRequests objblRequests = new blRequests();
        DataView vResult = new DataView(objblRequests.GetOtherRequestsForRequest(long.Parse(ViewState["RequestNumber"].ToString()),long.Parse(ViewState["TZNumber"].ToString()),int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("0"))
                myRow.Cells[4].Text = "";
        }
        if (grdResult.Rows.Count > 0)
            lblSearchResult.Text = vResult.Count + " בקשות נוספות ";
        else
        {
            lblSearchResult.Text = "אין בקשות נוספות";
            lblSearchRequirements.Text = "";
        }
    }
    private void GetRequirementData()
    {
        blRequirements objblRequirements = new blRequirements();
        long RequestID = long.Parse(grdResult.DataKeys[grdResult.SelectedIndex].Values[0].ToString());
        DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(RequestID).Tables[0]);
        vResult.Sort = ViewState["RequirementSortOrder"].ToString();
        grdRequirements.DataSource = vResult;
        grdRequirements.DataBind();
      
        if (grdRequirements.Rows.Count > 0)
            lblSearchRequirements.Text = vResult.Count + " דרישות לבקשה ";
        else
            lblSearchRequirements.Text = "אין דרישות לבקשה";
    }
    protected void grdRequirements_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequirements.PageIndex = e.NewPageIndex;
        GetRequirementData();
    }
    protected void grdRequirements_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["RequirementSortOrder"] = BindDataUtils.SetSortString(ViewState["RequirementSortOrder"].ToString(), e.SortExpression);
        GetRequirementData();
    }

    protected void grdResult_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            HyperLink tmpLink = (HyperLink)myRow.FindControl("lnkRequest");
            tmpLink.CssClass = myRow.RowIndex == grdResult.SelectedIndex ? "lnkNewsHeadWhite" : "lnkNewsHead";
            if (grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("0"))
                myRow.Cells[4].Text = "";
        }
        GetRequirementData();
    }
    public void ReloadData()
    {
        if (_TZNumber > 0)
            FormInit();
    }
    public bool isAdditonalRequest()
    { 
        return grdResult.Rows.Count>0;
    }
}
