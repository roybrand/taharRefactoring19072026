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

public partial class Controls_PrintRequestRequirementsList : System.Web.UI.UserControl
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
        if (_RequestID > 0)
        {
            ViewState["SortOrder"] = "RequirementNumber";
            ViewState["RequestNumber"] = _RequestID;
            GetData();
        }

    }

    private void GetData()
    {
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestNumber"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

       
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = grdResult.Rows.Count + " דרישות לבקשה ";
          
        }
        else
        {
            lblSearchResult.Text = "אין דרישות לבקשה";

        }
    }
}
