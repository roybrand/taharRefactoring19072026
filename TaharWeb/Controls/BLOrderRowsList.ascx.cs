using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_BLOrderRowsList : System.Web.UI.UserControl
{
    public static string ScrollPosOrders = String.Empty;
    public event EventHandler OnChangedSelectedIndex;
    protected void Page_Load(object sender, EventArgs e)
    {

        divYesNo.Attributes["style"] = "position:absolute;width:400px;height:110px;display:none; top:100px;left:300px;";

    }
    public void FormInit(int OrderNumber,long RequestID)
    {
        ViewState["OrderNumber"] = OrderNumber;
        ViewState["RequestID"] = RequestID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["BLOrderNumberTmp"] = 0;


        lblOrderIDClalit.Text += OrderNumber;
        GetData();
    }
    private void GetData()
    {
        blBLOrdersManage objOrders = new blBLOrdersManage();
        string queryOrderNumberManage = Request.QueryString["OrderNumberManage"];
        string queryRequestID = Request.QueryString["RequestID"];
        string OrderNumber = ViewState["OrderNumber"].ToString();
        if (!string.IsNullOrEmpty(queryRequestID) && !string.IsNullOrEmpty(queryOrderNumberManage))
        {
            DataSet dsResultonline = objOrders.GetOnlineRowsForManage(int.Parse(ViewState["OrderNumber"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString()), long.Parse(ViewState["RequestID"].ToString()));
            DataView vResultonline = new DataView(dsResultonline.Tables[0]);
            grdOnlineOrders.DataSource = vResultonline;
            grdOnlineOrders.DataBind();


            grdOnlineOrders.Visible = true;
            grdOrderRows.Visible = false;

            //hide bituahleumi
            lblOrderIDClalit.Visible = false;
            lblOrderProps.Visible = false;
            lblOrderNumberOnline.Visible = true;

            lblOrderNumberOnline.Text += queryOrderNumberManage;
        }

        if (!string.IsNullOrEmpty(ViewState["OrderNumber"].ToString()) && string.IsNullOrEmpty(queryOrderNumberManage))
        {
            DataSet dsResult = objOrders.GetBLOrdersRowsForManage(int.Parse(ViewState["OrderNumber"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString()), long.Parse(ViewState["RequestID"].ToString()));
            DataView vResult = new DataView(dsResult.Tables[0]);
            vResult.Sort = "OrderBLNumber,OrderRowNumber";

            grdOrderRows.DataSource = vResult;
            grdOrderRows.DataBind();
            if (grdOrderRows.Rows.Count > 0)
            {

                SetCurrentRowNumber(0);
                if (OnChangedSelectedIndex != null)
                    OnChangedSelectedIndex(this, null);
            }
            SetShareButton();
            lblOrderNumberOnline.Visible = false;
            grdOrderRows.Visible = true;
            grdOnlineOrders.Visible = false;
        }
    }
    private void SetShareButton()
    {
        blBLOrdersManage objOrders = new blBLOrdersManage();
        ViewState["tblShareData"]= objOrders.GetBLOrdersSharedData(int.Parse(ViewState["OrderBLNumber"].ToString())).Tables[0];
        DataTable tblShareData = (DataTable)ViewState["tblShareData"];
        if (tblShareData.Rows.Count > 0)
        {
            int SharedType, MainMosad;
            bool RequestInOtherMosad;
            int.TryParse(tblShareData.Rows[0]["isBetweenMosad"].ToString(), out SharedType);
            
            int.TryParse(tblShareData.Rows[0]["MosadClalit"].ToString(), out MainMosad);
            RequestInOtherMosad = tblShareData.Rows[0]["RequestInOtherMosad"].ToString().Equals("1");
            if (RequestInOtherMosad || SharedType==2)   // cancel by shaerd mosad
            {
                btnShareOrder.Visible = false;
                lblShareMessage.Visible = true;
            }

            switch (SharedType)
            {
                case 0://   ready to share
                    if (MainMosad == int.Parse(ViewState["GeneralMosad"].ToString()))
                    {
                        btnShareOrder.Text = "שיתוף הזמנה";
                        btnShareOrder.ToolTip = "שיתוף הזמנה עם מוסד אחר ";
                        lblSavemessage.Text = "האם ברצונך לשתף הזמנה זו עם מוסד אחר";
                    }
                    else
                    {
                        btnShareOrder.Visible = false;
                        lblShareMessage.Visible = true;
                    }

                    break;
                case 1:  //  shared 
                    if (RequestInOtherMosad)
                        lblShareMessage.Text = "הזמנה בשיתוף עם מוסד אחר";
                    if (MainMosad == int.Parse(ViewState["GeneralMosad"].ToString()))
                    {
                        btnShareOrder.Text = "ביטול שיתוף";
                        btnShareOrder.ToolTip = "ביטול שיתוף עם מוסד אחר";
                        lblSavemessage.Text = "האם ברצונך לבטל שיתוף ";

                    }
                    else
                    {
                        btnShareOrder.Text = "דחיית שיתוף";
                        btnShareOrder.ToolTip = "דחיית שיתוף ממוסד אחר";
                        lblSavemessage.Text = "האם ברצונך לדחות שיתוף ";
                    }
                    break;
                case 2: // canceled by shared mosad
                    lblShareMessage.Text = "שיתוף נדחה ע''י מוסד המשותף";
                    break;
                default:
                    break;
            }
        }
        else
            btnShareOrder.Visible = false;
        if (btnShareOrder.Visible)
        {
            int RequestID = 0;
            int.TryParse(ViewState["RequestID"].ToString(), out RequestID);
            btnShareOrder.Enabled = RequestID == 0;
        }
    }
    protected void btnShareOrder_Click(object sender, EventArgs e)
    {
        divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        DataTable tblShareData = (DataTable)ViewState["tblShareData"];
        blBLOrdersManage objOrder = new blBLOrdersManage();
        int CurrentSharedType,NewSharedType, MainMosad,OrderNumber;
      
        int.TryParse(tblShareData.Rows[0]["isBetweenMosad"].ToString(), out CurrentSharedType);
        int.TryParse(tblShareData.Rows[0]["MosadClalit"].ToString(), out MainMosad);
        int.TryParse(ViewState["OrderBLNumber"].ToString(), out OrderNumber);

        int SharedMosad = MainMosad == 860000 ? 90000 : 860000;   // set shared mosad
        switch (CurrentSharedType)
        {
            case 0:
                NewSharedType = 1;
                objOrder.SetOrderSharingToMosad(SharedMosad, OrderNumber, NewSharedType);
                break;
            case 1:
                NewSharedType = MainMosad == int.Parse(ViewState["GeneralMosad"].ToString()) ? 0 : 2;
                objOrder.SetOrderSharingToMosad(SharedMosad, OrderNumber, NewSharedType);
                break;
           
        }
        GetData();
    }
    protected void lnkSelect_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        SetCurrentRowNumber(tmpRow.RowIndex);
        if (OnChangedSelectedIndex != null)
            OnChangedSelectedIndex(this, e);
    }
    protected void lnkSelectOrder_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        SetCurrentRowNumber(tmpRow.RowIndex);
        if (OnChangedSelectedIndex != null)
            OnChangedSelectedIndex(this, e);
    }
    
    private void SetCurrentRowNumber(int RowIndex)
    {
        grdOrderRows.SelectedIndex = RowIndex;
        lblOrderRowProps.Text = "מספר שורת הזמנה: " + grdOrderRows.DataKeys[RowIndex].Values["OrderRowNumber"].ToString();       
        ViewState["OrderRowID"] = grdOrderRows.DataKeys[RowIndex].Values["OrderRowID"].ToString();
        SetCurrentBLOrderNumber(RowIndex);
        SetShareButton();
    }

    private void SetCurrentBLOrderNumber(int RowIndex)
    {
        lblOrderProps.Text = "מספר הזמנה ביטוח לאומי: " + grdOrderRows.DataKeys[RowIndex].Values["OrderBLNumber"].ToString();
        ViewState["OrderBLNumber"] = grdOrderRows.DataKeys[RowIndex].Values["OrderBLNumber"].ToString();
       
    }
    public long GetCurrentOrderRowID()
    {
        long OrderRowID;
        long.TryParse(ViewState["OrderRowID"].ToString(), out OrderRowID);
        return OrderRowID;
    }
    public void HideShareButton()
    {
        btnShareOrder.Visible = false;
    }


    protected void grdOrderRows_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (ViewState["BLOrderNumberTmp"].ToString().Equals(grdOrderRows.DataKeys[e.Row.RowIndex].Values["OrderBLNumber"].ToString()))
            {
                LinkButton tmpLnk = (LinkButton)e.Row.Cells[0].Controls[1];
                if (tmpLnk != null) tmpLnk.Text = "";
                e.Row.Cells[1].Text = "";
                Label tmpLabel = (Label)e.Row.Cells[2].Controls[1];
                if (tmpLabel != null) tmpLabel.Text = "";
                e.Row.Cells[3].Text = "";
            }
            else
                ViewState["BLOrderNumberTmp"] = grdOrderRows.DataKeys[e.Row.RowIndex].Values["OrderBLNumber"].ToString();

            if (grdOrderRows.DataKeys[e.Row.RowIndex].Values["RowComments"].ToString().Trim().Length > 0)
            {
                e.Row.Cells[0].ToolTip = "הערה לשורה: " + grdOrderRows.DataKeys[e.Row.RowIndex].Values["RowComments"].ToString().Trim();
                e.Row.Cells[4].ToolTip = "הערה לשורה: " + grdOrderRows.DataKeys[e.Row.RowIndex].Values["RowComments"].ToString().Trim();
                e.Row.Cells[10].ToolTip = "הערה לשורה: " + grdOrderRows.DataKeys[e.Row.RowIndex].Values["RowComments"].ToString().Trim();
            }
            else
            {
                Label tmpLabel = (Label)e.Row.Cells[10].Controls[1];
                if (tmpLabel != null) tmpLabel.Text = "";
            }
        }

    }
}