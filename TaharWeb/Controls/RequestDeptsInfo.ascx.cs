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

public partial class Controls_RequestDeptsInfo : System.Web.UI.UserControl
{

    private int _RequesterCode;
  

    public int RequesterCode
    {
        get
        { return _RequesterCode; }
        set
        { _RequesterCode = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        if (_RequesterCode > 0)
        {
            ViewState["SortOrder"] = "TizkoretDate desc";
            ViewState["TZNumber"] = 0;
            ViewState["RequesterRowID"] = _RequesterCode;
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["HasDebt"] = 0;
            GetData();
        }
        else
        {
            lblSearchResult.Text = "אין חובות לגורם המבקש";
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
        blSysTablesRequests objblRequests = new blSysTablesRequests();
        DataView vResult;
        if (long.Parse(ViewState["TZNumber"].ToString()) == 0)
            vResult = new DataView(objblRequests.GetRequesterDebts(int.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0]);
        else
            vResult = new DataView(objblRequests.GetRequesterDebtsForPerson(long.Parse(ViewState["TZNumber"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = vResult.Count + " דרישות תשלום ";
            ViewState["HasDebt"] = 1;
        }
        else
        {
            lblSearchResult.Text = "אין חובות לגורם המבקש";
            ViewState["HasDebt"] = 0;
        }
    }
   
   
    public string ReloadData(long TZNumber)
    {
        if (TZNumber > 0)
        {
            ViewState["TZNumber"] = TZNumber;
            ViewState["SortOrder"] = "TizkoretDate desc";
            ViewState["HasDebt"] = 0;
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            GetData();
            if (ViewState["HasDebt"].ToString().Equals("1"))
                return "קיים חוב לגורם המבקש הנבחר";
            else
                return "";
        }

        if (_RequesterCode > 0)
        {
            FormInit();
            if (ViewState["HasDebt"].ToString().Equals("1"))
                return "קיים חוב לגורם המבקש הנבחר";
            else
                return "";
        }
        return "";
    }
    public bool isHasDebt()
    {
        return grdResult.Rows.Count > 0;
    }
   
}
