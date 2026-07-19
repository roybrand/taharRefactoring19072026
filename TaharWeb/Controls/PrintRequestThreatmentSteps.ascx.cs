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

public partial class Controls_PrintRequestThreatmentSteps : System.Web.UI.UserControl
{
    private long _RequestID = 0;
   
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
        if (_RequestID > 0)
        {
            ViewState["SortOrder"] = "RequirementNumber,StepID desc";
            ViewState["RequestNumber"] = _RequestID;
            GetData();
        }

    }

    private void GetData()
    {
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsStepsForRequest(long.Parse(ViewState["RequestNumber"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = "";
            long CurrentRequirementID = 0;
            foreach (GridViewRow requestRows in grdResult.Rows)
            {
                if (CurrentRequirementID == long.Parse(grdResult.DataKeys[requestRows.RowIndex].Values[0].ToString()))
                {
                    requestRows.Cells[0].Text = "";
                }
                else
                {
                    CurrentRequirementID = long.Parse(grdResult.DataKeys[requestRows.RowIndex].Values[0].ToString());
                }
            }
        }
        else
        {
            lblSearchResult.Text = "אין רשומות לבקשה";

        }
    }
}
