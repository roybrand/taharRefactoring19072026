using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequestAttachments : System.Web.UI.UserControl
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
        {
            FormInit();
        }
    }
   
    private void FormInit()
    {
        if (_RequestID > 0)
        {
            ViewState["RequestID"] = _RequestID;
            ViewState["SortOrder"] = "CreateDate desc";
            GetData();
        }
    }
    private void GetData()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataView vResult = new DataView(objblSysTablesRequests.GetAttachmentsForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdAttachments.DataSource = vResult;
        grdAttachments.DataBind();
        lblSearchResult.Visible = grdAttachments.Rows.Count == 0;
    }
   

  
   
}
