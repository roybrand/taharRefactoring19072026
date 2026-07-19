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

public partial class Controls_PrintRequestAddtionalRequests : System.Web.UI.UserControl
{
    private long _RequestID = 0;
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
        if (_TZNumber > 0)
        {
            ViewState["SortOrder"] = "RequestID desc,RequirementNumber";
            ViewState["RequestNumber"] = _RequestID;
            ViewState["TZNumber"] = _TZNumber;
            GetData();
        }
        
    }
  
    private void GetData()
    {
        blRequests objblRequests = new blRequests();
        DataView vResult = new DataView(objblRequests.GetOtherRequestsWithRequirementsForRequest(long.Parse(ViewState["RequestNumber"].ToString()), long.Parse(ViewState["TZNumber"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = grdResult.Rows.Count + " בקשות נוספות ";
            long CurrentRequestID = 0;
            foreach (GridViewRow requestRows in grdResult.Rows)
            {
                if (CurrentRequestID == long.Parse(grdResult.DataKeys[requestRows.RowIndex].Values[0].ToString()))
                {
                    requestRows.Cells[0].Text = "";
                    requestRows.Cells[1].Text = "";
                    requestRows.Cells[2].Text = "";
                    requestRows.Cells[3].Text = "";
                }
                else
                { 
                    CurrentRequestID=long.Parse(grdResult.DataKeys[requestRows.RowIndex].Values[0].ToString());
                }
            }
        }
        else
        {
            lblSearchResult.Text = "אין בקשות נוספות";

        }
    }
}
