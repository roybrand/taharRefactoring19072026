using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BLLibrary;
using System.Data;
using System.Drawing;

public partial class Controls_RequirementListForDiscount : System.Web.UI.UserControl
{
    private long _RequestID;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    public static string ScrollPos = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();
        divYesNo.Attributes["style"] = "display:none;";
        if (!IsPostBack)
            ViewState["isWinOpen"] = 0;
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none;height:70px";
    }
    public void BildRequiremntsList( int PaymentTypeAccordingTo, long CurrentRequirementID,int RequesterGroup)
    {
        if (_RequestID > 0)
        {
            ViewState["RequestID"] = _RequestID;
            ViewState["SortOrder"] = "RequirementID desc";
            ViewState["RequirementQty"] = 0;
            ViewState["ChangedRequirementQty"] = 0;
            ViewState["isWinOpen"] = 1;
            ViewState["CurrentRequirementID"] = CurrentRequirementID;
            ViewState["ReqInPayQty"] = 0;
            ViewState["ReqInPayQtyTemp"] = 0;
            ViewState["ReqCheckedQty"] = 0;
            ViewState["isCheckReqForPay"]= false;
            if (int.Parse(Session["UserMosad"].ToString()) == 90000 || int.Parse(Session["UserMosad"].ToString()) == 860000)
                if (RequesterGroup == 1 || RequesterGroup == 2 || RequesterGroup == 20)
                    ViewState["isCheckReqForPay"] = true;
       
            
            if (PaymentTypeAccordingTo != 2)
            {
                btnPayRequest.Visible = true;
                lblComments.Visible = true;
                inpComments.Visible = true;
                btnMerukazPayRequest.Visible = false;
            }
            else
            {
                btnPayRequest.Visible = false;
                lblComments.Visible = false;
                inpComments.Visible = false;
                btnMerukazPayRequest.Visible=true;
            }
            GetData(true);
        }
      
    }
  
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData(false);
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData(false);
    }
    private void GetData(bool isFirstTime)
    {
        blRequirements objblRequirements = new blRequirements();
        int isChangeCheckedRequirements = isFirstTime ? 0 : 1;
        DataSet dsResult = objblRequirements.GetRequirementsListForDiscount(long.Parse(ViewState["RequestID"].ToString()), isChangeCheckedRequirements);
        DataView vResult = new DataView(dsResult.Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count > 0)
        {
            lblSearchResult.Text = "קיימות " + vResult.Count + " דרישות ";
           
        }
        decimal TotalToPay = 0;
        int RequirementQty = int.Parse(ViewState["RequirementQty"].ToString());
        int ChangedRequirementQty = 0;
        int totalCheckedRows = 0;
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (grdResult.DataKeys[myRow.RowIndex].Values[0].ToString().Equals(ViewState["CurrentRequirementID"].ToString()))
                myRow.BackColor = Color.Yellow;

            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            if (chkTemp.Checked)
            {
                TotalToPay += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
                totalCheckedRows++;
                if (isFirstTime)
                    RequirementQty++;
                else
                    ChangedRequirementQty++;
            }
            //else
            //    myRow.Cells[7].Text = "0.00";
            chkTemp.Enabled=int.Parse(vResult[0]["isRunDiscountProccess"].ToString())==0;
            
        }

        if (totalCheckedRows == grdResult.Rows.Count)
        {
            CheckBox chkTempHeader = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
            chkTempHeader.Checked = true;
        }


        if (int.Parse(Session["MosadType"].ToString()) == 2)
        {
            if (vResult.Count > 0 )//&& TotalToPay > 0)
            {
                inpTotalPagesCost.Text = vResult[0]["TotalPagesCost"].ToString();
                TotalToPay += decimal.Parse(vResult[0]["TotalPagesCost"].ToString());
              
            }
            trTotalpagesCost.Visible = true;

        }
        else
            trTotalpagesCost.Visible = false;
        if (isFirstTime)
        {
            ViewState["ReqCheckedQty"] = RequirementQty;
            ViewState["RequirementQty"] = RequirementQty;
            ViewState["ChangedRequirementQty"] = ViewState["RequirementQty"];
            SetRequestData(dsResult.Tables[1]);
           
        }
        else
            ViewState["ChangedRequirementQty"] = ChangedRequirementQty;
        if ((bool)ViewState["isCheckReqForPay"])
            SetInPayRequrementData(dsResult.Tables[2]);
        inpForPayment.Text = TotalToPay.ToString("N");
       
       // btnPayRequest.Visible = int.Parse(vResult[0]["isRunDiscountProccess"].ToString()) == 0;
       // btnMerukazPayRequest.Visible = int.Parse(vResult[0]["isRunDiscountProccess"].ToString()) == 0 && int.Parse(dsResult.Tables[1].Rows[0]["isPrivateRequesterGroup"].ToString()) == 0;
    }
    private void SetRequestData(DataTable tblResult)
    {
        if (tblResult.Rows.Count > 0)
        {
            inpName.Text = tblResult.Rows[0]["FullPaceintName"].ToString();
            inpAge.Text = tblResult.Rows[0]["AgeAtRequest"].ToString();
            inpRequester.Text = tblResult.Rows[0]["RequesterName"].ToString();
            inpRequirementQty.Text = tblResult.Rows[0]["RequirementQty"].ToString();

        }
    }
  
    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        

        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        blRequirements objblRequirements = new blRequirements();
        int isChecked=tmpCheck.Checked?1:0;
        objblRequirements.SetRequirementDiscountPayment(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), isChecked);
        int ReqCheckedQty = int.Parse(ViewState["ReqCheckedQty"].ToString());

            if (tmpCheck.Checked)
                ReqCheckedQty++;
            else
                ReqCheckedQty--;
            ViewState["ReqCheckedQty"] = ReqCheckedQty;
        if (grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString().Equals("51005"))
        {
            int CheckedReqsForPay = int.Parse(ViewState["ReqInPayQtyTemp"].ToString());

            if (tmpCheck.Checked)
                CheckedReqsForPay++;
            else
                CheckedReqsForPay--;
            ViewState["ReqInPayQtyTemp"] = CheckedReqsForPay;
        }
        GetData(false);
    }
    protected bool SaveData()
    {
        Session["DTMComments"] = inpComments.Text;

        //if (int.Parse(ViewState["RequirementQty"].ToString()) >= int.Parse(ViewState["ChangedRequirementQty"].ToString()))
        //{
        //    blRequirements objblRequirements = new blRequirements();
        //    objblRequirements.UpdateRequirementsTaarifForRequest(long.Parse(ViewState["RequestID"].ToString()));
        //    return true;
        //}
        //else 
        //{

        //    divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:70px";
        //    lblMessage.Text = "יש לסמן " + ViewState["RequirementQty"] + " דרישות בלבד ";
        //    return false;
        //}
        return true;
    }
    protected void btnMerukazPayRequest_Click(object sender, EventArgs e)
    {
        if(SaveData())
        {
            ViewState["isWinOpen"] = 0;
            blRequirements objRequirements = new blRequirements();
            grdResult.Sort("CostAfterDiscount ",SortDirection.Ascending);
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                CheckBox tmpCheck = (CheckBox)myRow.FindControl("chkisChecked");
                if(tmpCheck.Checked)
                  objRequirements.UpdateRequirementInnerStatus(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), 93, Session["UserName"].ToString());
            }
            
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "payclick", "btnPayDTMClick();", true);
            btnPayRequest.Visible = false;
            btnMerukazPayRequest.Visible = false;
            lblComments.Visible = false;
            inpComments.Visible = false;
            GetData(false);
        }
    }
    protected void btnPayRequest_Click(object sender, EventArgs e)
    {
        if(CheckIfAllowPayment())
             CreatePayment();
    }
    private void CreatePayment()
    {

        if (SaveData())
        {
            ViewState["isWinOpen"] = 0;

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "payclick", "btnPayrequestClick();", true);
            btnPayRequest.Visible = false;
            btnMerukazPayRequest.Visible = false;
            lblComments.Visible = false;
            inpComments.Visible = false;
            GetData(false);
        }
    }
    public bool isWinOpen()
    {

        return ViewState["isWinOpen"].ToString().Equals("1");
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        ViewState["isWinOpen"] = 0;
         ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closediv", "CloseDiv();", true);
    }

    private void CheckAllRows(object sender)
    {

        decimal TotalToPay = 0;
        CheckBox chkAllChecked = (CheckBox)sender;
        blRequirements objblRequirements = new blRequirements();
        int CheckedReqsForPay = int.Parse(ViewState["ReqInPayQtyTemp"].ToString());
        
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = chkAllChecked.Checked;
            int isChecked = chkTemp.Checked ? 1 : 0;
            objblRequirements.SetRequirementDiscountPayment(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), isChecked);

            if (chkTemp.Checked)
            {
                TotalToPay += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
                //chkisAllChecked.Checked;
                if (grdResult.DataKeys[myRow.RowIndex].Values[4].ToString().Equals("51005"))
                {
                    CheckedReqsForPay++;
                }
            }
        }
        ViewState["ReqInPayQtyTemp"] = CheckedReqsForPay;
        inpForPayment.Text = TotalToPay.ToString("N");

        if (chkAllChecked.Checked)
        {
            ViewState["ReqCheckedQty"] = grdResult.Rows.Count;
        }
        else
        {
            ViewState["ReqInPayQtyTemp"] = 0;
            ViewState["ReqCheckedQty"] = 0;
        }
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckAllRows(sender);       
    }
    private void SetInPayRequrementData(DataTable tblResult)
    {
        ViewState["ReqInPayQty"] = 0;
        if (tblResult.Rows.Count > 0)
            ViewState["ReqInPayQty"] = tblResult.Rows[0]["TotalReqsInDTM"];
        if (int.Parse(ViewState["ReqInPayQty"].ToString()) > 0)
        {
            lblSearchResult.Text = "קיימות " + ViewState["ReqInPayQty"].ToString() + " דרישות שיש להן דרישת תשלום ";
            lblSearchResult.CssClass = "MapFatherRed";
        }
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        CreatePayment();
    }
    private bool CheckIfAllowPayment()
    {
        if (int.Parse(ViewState["ReqCheckedQty"].ToString()) == 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:20%;left:30%;display:inline;height:70px";
            lblMessage.Text = " יש לסמן דרישה אחת לפחות";
            return false;
        }
        if ((bool)ViewState["isCheckReqForPay"])
        {
            if (int.Parse(ViewState["ReqInPayQtyTemp"].ToString()) + int.Parse(ViewState["ReqInPayQty"].ToString()) > 3)
            {
                divYesNo.Attributes["style"] = "position:absolute;top:20%;left:26%;display:inline;height:200px;width:400px;";
                return false;
            }
            else
                return true;
        }
        else
            return true;
    }
}