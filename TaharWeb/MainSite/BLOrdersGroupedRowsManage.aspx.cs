using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;
using BLLibrary;
using System.Data;

public partial class MainSite_BLOrdersGroupedRowsManage : System.Web.UI.Page
{ 
    public static string ScrollPos = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        divYesNoClose.Attributes["style"] = "position:absolute;width:400px;height:110px;display:none; top:100px;left:300px;";
        BLOrderRowsListPanel.OnChangedSelectedIndex += new EventHandler(SetOrderRowFilter);
        SessionCheck();
        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();
        if (!IsPostBack)
            FormInit();


    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 67, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {

        WriteToLog();
        ViewState["OrderNumber"] = Request["OrderNumber"];
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["OrderRowID"] = 0;
        ViewState["SortOrder"] = "RequirementID desc";
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        SetRequirementPanelForBLOrders();
        GetData();


    }
    private void GetData()
    {
        btnCloseOrderRow.Visible = true;
        lblCloseMessage.Visible = false;
        blBLOrdersManage objOrders = new blBLOrdersManage();
        DataSet dsResult = objOrders.GetRequirementsListForOrderRowMosad(int.Parse(ViewState["GeneralMosad"].ToString()), long.Parse(ViewState["OrderRowID"].ToString()));
        ViewState["TZNumber"] = 0;
        DateTime DeathDateUpdated = DateTime.MinValue;
        if (dsResult.Tables[0].Rows.Count > 0)
            btnCloseOrderRow.Enabled = dsResult.Tables[0].Rows[0]["AllowCloseOrderRow"].ToString().Equals("1");

        if (dsResult.Tables[1].Rows.Count > 0)
        {
            ViewState["TZNumber"] = dsResult.Tables[1].Rows[0]["TZnumber"].ToString();
            DateTime.TryParse(dsResult.Tables[1].Rows[0]["DeathDateClalit"].ToString(), out DeathDateUpdated);
        }

        if (dsResult.Tables[2].Rows.Count > 0)
        {
            if (int.Parse(dsResult.Tables[2].Rows[0]["LastRowStatusMosad"].ToString()) >= 4)//  row closed for this mosad
            {
                btnCloseOrderRow.Visible = false;
                lblCloseMessage.Text = "טיפול בשורה הסתיים";
                lblCloseMessage.Visible = true;
            }
        }
        else if (DeathDateUpdated > DateTime.MinValue)
        {
            btnCloseOrderRow.Visible = false;
            lblCloseMessage.Text = "מטופל נפטר במהלך טיפול בהזמנה";
            lblCloseMessage.Visible = true;
        }

        DataView vResult = new DataView(dsResult.Tables[1]);
        if (vResult.Count > 0)
            lblRequirements.Text = " קיימות " + vResult.Count + " דרישות לשורת ההזמנה ";
        else
            lblRequirements.Text = "אין דרישות לשורת ההזמנה";
        vResult.Sort = ViewState["SortOrder"].ToString();

        grdResult.DataSource = vResult;
        grdResult.DataBind();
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


    protected void btnExit_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral obj = new blSysTablesGeneral();
        obj.UnlockEntity(Session["UserName"].ToString());
    }
    private void SetRequirementPanelForBLOrders()
    {
        BLOrderRowsListPanel.FormInit(int.Parse(ViewState["OrderNumber"].ToString()), 0);

    }
    protected void SetOrderRowFilter(object sender, EventArgs e)
    {
        ViewState["OrderRowID"] = BLOrderRowsListPanel.GetCurrentOrderRowID();

        GetData();
    }

    protected void btnCloseOrderRow_Click(object sender, EventArgs e)
    {

        if (!isPatientDead())
            divYesNoClose.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        else
        {
            GetData();
        }
    }
    private bool isPatientDead()
    {
        DataRow tmpRow = null;
        string DeathMessage= "מטופל נפטר במהלך טיפול בבקשה. נא לא לשלוח חומר", ErrorMessage = "";
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(ViewState["TZNumber"].ToString()), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
        bool isDead = false;
        lblMessage.Text = "";
      
        DateTime DeathDate = DateTime.MinValue;
        if (tmpRow != null)
        {
            DateTime.TryParse(tmpRow["DeathDate"].ToString(), out DeathDate);
            if (DeathDate > DateTime.MinValue)
            {

                lblMessage.Text = DeathMessage;
                ViewMessage();
            }
            else
            {
                int ErrorCode = 0;
                if (tmpRow["TZNumber"].ToString().Trim().Length + tmpRow["SifratBikoret"].ToString().Trim().Length <= 9)
                {
                    // check BituahLeumi service
                    BituahLeumiQuery objBLCheckDeath = new BituahLeumiQuery(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                    DeathDate = objBLCheckDeath.CheckPatientDeathDate(tmpRow["TZNumber"].ToString() + tmpRow["SifratBikoret"].ToString(), int.Parse(ViewState["Mosad"].ToString()), out ErrorCode, out ErrorMessage);
                    if (DeathDate > DateTime.MinValue)
                    {
                        tmpRow["DeathDate"] = DeathDate;
                        lblMessage.Text = DeathMessage;
                        ViewMessage();
                    }
                    else
                        if (ErrorMessage.Length > 0)
                    {
                        lblMessage.Text = ErrorMessage;
                        ViewMessage();
                    }
                }
            }
            if (lblMessage.Text.Length > 0)
            {
                blBLOrdersManage objblOrders = new blBLOrdersManage();
                objblOrders.BLUpdateDeathDate(int.Parse(ViewState["OrderNumber"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.Parse(tmpRow["DeathDate"].ToString()), Session["UserName"].ToString());
            }

        }
        else
        if (ErrorMessage.Length > 0)
        {
            lblMessage.Text = ErrorMessage;
            ViewMessage();
        }
        return isDead;
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        blBLOrdersManage objOrder = new blBLOrdersManage();
        objOrder.CloseBLOrderRow(long.Parse(ViewState["OrderRowID"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString()));
        GetData();
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (lblCloseMessage.Visible)
                BLOrderRowsListPanel.HideShareButton();
        }
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline;text-align:center";
    }
}