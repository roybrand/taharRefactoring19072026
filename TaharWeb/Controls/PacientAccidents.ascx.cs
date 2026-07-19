using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PacientAccidents : System.Web.UI.UserControl
{
    private long _TZNUmber;
    public long TZNumber
    {
        get { return _TZNUmber; }

        set { _TZNUmber = value; }
    }
    private long _RequestID;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    private int _isAccidentWebServiceWorked;

    public int isAccidentWebServiceWorked
    {
        get
        { return _isAccidentWebServiceWorked; }
        set
        { _isAccidentWebServiceWorked = value; }

    }
    private bool _isAllAccidents;
    public bool isAllAccidents
    {
        get
        { return _isAllAccidents; }
        set
        { _isAllAccidents = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
       
    }
    private void GetAccidentInfo()
    {
        lblMessage.Visible = false;
        blRequests objblRequests = new blRequests();
        string ErrorMessage = "";
        if (int.Parse(ViewState["isAccidentWebServiceWorked"].ToString()) == 0)
        {
            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            objDemographyInfo.UpdatePacientAccidents(long.Parse(ViewState["TZNUmber"].ToString()), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
            if (long.Parse(ViewState["RequestID"].ToString()) > 0)
            {
                
                objblRequests.UpdateAccidentWebServiceFlag(long.Parse(ViewState["RequestID"].ToString()));
                ViewState["isAccidentWebServiceWorked"] = 1;
            }
        }
        DataView vResult = new DataView(objblRequests.GetPersonAccidents(long.Parse(ViewState["TZNUmber"].ToString())).Tables[0]);
        if (!_isAllAccidents)
            vResult.RowFilter="AccidentCode<>1";
       
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (ErrorMessage.Length > 0)
        {
            lblMessage.Visible = true;
            lblMessage.Text = ErrorMessage;
        }
        else
            lblMessage.Visible = grdResult.Rows.Count == 0;

    }
    public void ViewAccidents()
    {
        ViewState["isAccidentWebServiceWorked"] = _isAccidentWebServiceWorked;
        ViewState["RequestID"] = _RequestID;
        ViewState["TZNUmber"] = _TZNUmber;
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        if (long.Parse(ViewState["TZNUmber"].ToString()) > 0)
            GetAccidentInfo();
    }
 
}
