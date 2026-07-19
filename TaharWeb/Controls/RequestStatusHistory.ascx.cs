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

public partial class Controls_RequestStatusHistory : System.Web.UI.UserControl
{
    private long _RequestID;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        btnViewREquestStatus.Visible = false;
        if (_RequestID > 0)
        {
            ViewState["SortOrder"] = "HistoryRowID desc";
            ViewState["RequestID"] = _RequestID;
            ViewState["RequirementSortOrder"] = "StatusDateTime desc";
            ViewState["RequirementSonsSortOrder"] = "StatusDateTime desc";
            GetData();
            GetRequirementsData();
        }
        else
        {
            lblSearchResult.Text = "אין היסטורית סטטוסים לבקשה";
            lblSearchRequirements.Text = "אין היסטורית סטטוסים לדרישות";
           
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
        DataSet dsResult = objblRequests.GetRequestStatusHistory(long.Parse(ViewState["RequestID"].ToString()));
        DataView vResult = new DataView(dsResult.Tables[0]);
        DataView vResultResons = new DataView(dsResult.Tables[1]);

        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = "";
            foreach (GridViewRow myRow in grdResult.Rows)
            {
		        vResultResons.RowFilter="HistoryRowID="+grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                if(vResultResons.Count==1)
                    myRow.Cells[2].Text=vResultResons[0]["ReasonDesc"].ToString();
                else if (vResultResons.Count > 1)
                {
                    DropDownList lstTemp = new DropDownList();
                    lstTemp.Width = (Unit)150;
                    lstTemp.DataTextField = "ReasonDesc";
                    lstTemp.DataValueField = "ReasonCode";
                    lstTemp.DataSource = vResultResons;
                    lstTemp.DataBind();
                    myRow.Cells[2].Controls.Add(lstTemp);
                }
            }
        }
        else
            lblSearchResult.Text = "אין היסטורית סטטוסים לבקשה";
    }
    private void GetRequirementsData()
    {
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsStatusHistoryForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
        //ViewState["RequirementsStatusHistoryForRequest"] = vResult;
        vResult.Sort = ViewState["RequirementSortOrder"].ToString();        
        grdRequirements.DataSource = vResult;
        grdRequirements.DataBind();

        grdRequirementsZoom.DataSource = vResult;
        grdRequirementsZoom.DataBind();

        if (grdRequirements.Rows.Count > 0)
        {
            lblSearchRequirements.Text = "";
            foreach (GridViewRow myRow in grdRequirements.Rows)
            {
                LinkButton btnTemp = (LinkButton)myRow.FindControl("lnkRequirementSons");
                btnTemp.Visible = grdRequirements.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1");
            }
        }
        else
            lblSearchRequirements.Text = "אין היסטורית סטטוסים לדרישות";
    }
    protected void grdRequirements_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequirements.PageIndex = e.NewPageIndex;
        GetRequirementsData();
    }
    protected void grdRequirements_Sorting(object sender, GridViewSortEventArgs e)
    {
       
        ViewState["RequirementSortOrder"] = BindDataUtils.SetSortString(ViewState["RequirementSortOrder"].ToString(), e.SortExpression);
        GetRequirementsData();
    }

    protected void grdRequirementsZoom_Sorting(object sender, GridViewSortEventArgs e)
    {

        ViewState["RequirementSortOrder"] = BindDataUtils.SetSortString(ViewState["RequirementSortOrder"].ToString(), e.SortExpression);
        GetRequirementsData();
        mpeStatusHistoryZoom.Show();
    }

    public void RefreshData()
    {
        GetData();
        GetRequirementsData();
    }
    public void SetNewRequestID()
    {
        ViewState["SortOrder"] = "HistoryRowID desc";
        ViewState["RequestID"] = _RequestID;
        ViewState["RequirementSortOrder"] = "StatusDateTime desc";
        ViewState["RequirementSonsSortOrder"]="StatusDateTime desc";
        GetData();
        GetRequirementsData();
    }
    protected void btnViewREquestStatus_Click(object sender, EventArgs e)
    {
        ViewSons(false);
    }
    protected void grdRequirementsSons_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequirementsSons.PageIndex = e.NewPageIndex;
        GetRequirementsSonsData();
    }
    protected void grdRequirementsSons_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["RequirementSonsSortOrder"] = BindDataUtils.SetSortString(ViewState["RequirementSonsSortOrder"].ToString(), e.SortExpression);
        GetRequirementsSonsData();
    }
    private void ViewSons(bool isVisible)
    {
        grdRequirementsSons.Visible = isVisible;
        grdResult.Visible = !isVisible;
        btnViewREquestStatus.Visible = isVisible;
    }
    protected void lnkRequirementSons_Click(object sender, EventArgs e)
    {
        LinkButton btnTmp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTmp.Parent.Parent;
        ViewState["CurrentRequirementFatherID"] = grdRequirements.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        ViewState["CurrentRequirementRowIndex"] = tmpRow.RowIndex;
        GetRequirementsSonsData();
        ViewSons(true);
    }
    private void GetRequirementsSonsData()
    {
      
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsSonsStatusHistory(long.Parse(ViewState["CurrentRequirementFatherID"].ToString())).Tables[0]);
        vResult.Sort = ViewState["RequirementSonsSortOrder"].ToString();
        grdRequirementsSons.DataSource = vResult;
        grdRequirementsSons.DataBind();
        if (grdRequirementsSons.Rows.Count > 0)
            lblSearchResult.Text = "היסטורית סטטוסים לתתים לדרישה מס' " + grdRequirements.DataKeys[int.Parse(ViewState["CurrentRequirementRowIndex"].ToString())].Values[2].ToString();
        else
            lblSearchResult.Text = "אין היסטורית סטטוסים לתתים לדרישה מס' " + grdRequirements.DataKeys[int.Parse(ViewState["CurrentRequirementRowIndex"].ToString())].Values[2].ToString();
    }
    protected void btnZoom_Click(object sender, ImageClickEventArgs e)
    {
        GetRequirementsData();
        mpeStatusHistoryZoom.Show();
    }
    
    protected void btnClose_Click(object sender, EventArgs e)
    {
        mpeStatusHistoryZoom.Hide();
    }
}
