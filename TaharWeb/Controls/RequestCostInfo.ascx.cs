using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using DALLibrary.DataSets;

public partial class Controls_RequestCostInfo : System.Web.UI.UserControl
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
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "div", "FreezeGridViewHeader('"+grdShippings.ClientID+"', 'WrapperDiv1');  FreezeGridViewHeader('"+grdResult.ClientID+"', 'WrapperDiv');FreezeGridViewHeader('"+grdRequirementsCost.ClientID +"', 'WrapperDiv');", true);
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        ViewState["RequestID"] = _RequestID;
        ViewState["AddTarifTotal"] = 0;
        ViewState["RequestTarifTotal"] = 0;
        ViewState["ShippingTotal"] = 0;
        ViewState["isEditable"] = 1;
        GetShippingTypes();
        GetShippings();
        GetTarifs();
        GetRequirementsCost();
        getShippingCost();
        CalculateGrandTotal();
        GetRequestStatus();
        CheckIfEditiable();
        
      
    }
    private void GetRequestStatus()
    {
        blRequests objRequest = new blRequests();
        DataTable tblResult = objRequest.GetRequestGeneralProperites(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            ViewState["isEditable"] = int.Parse(tblResult.Rows[0]["RequestStatusCode"].ToString()) == 1 ? 1 : 0;
        }
    }
    private void CheckIfEditiable()
    {
        if (ViewState["isEditable"].ToString().Equals("1"))
        {
            tblShippings.Visible = false;
            grdShippings.Columns[2].Visible = true;
            grdResult.Columns[0].Visible = true;
        }
        else
        {
            tblShippings.Visible = false;
            grdShippings.Columns[2].Visible = false;
            grdResult.Columns[0].Visible = false;
        }
    }
    private void GetShippingTypes()
    { 
        blSysTablesRequests objblSysTablesRequests=new blSysTablesRequests();
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesRequests.GetShippingTypes().Tables[0], inpShippingTypes, "TarifCode", "TarifName", "TarifName", "", "בחר סוג");
    }
    private void GetShippings()
    {
       blRequests objblRequests = new blRequests();
        grdShippings.DataSource = objblRequests.GetRequestShippingTarifs(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        grdShippings.DataBind();
        decimal Total = 0;
        foreach (GridViewRow myRow in grdShippings.Rows)
        {
            if (decimal.Parse(grdShippings.DataKeys[myRow.RowIndex].Values[0].ToString()) > (decimal)0)
            {
                Total += decimal.Parse(grdShippings.DataKeys[myRow.RowIndex].Values[0].ToString());
            }
        }
        ViewState["ShippingTotal"] = Total;
    }
    private void GetTarifs()
    {
        blRequests objblRequests = new blRequests();
        grdResult.DataSource = objblRequests.GetRequestAdditionalTarifs(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        grdResult.DataBind();
        decimal Total = 0;
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString()) > (decimal)0)
            {
                CheckBox tmpChk = (CheckBox)myRow.FindControl("chkExist");
                tmpChk.Checked = true;
                Total += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
            }
        }
        ViewState["AddTarifTotal"] = Total;
        CalculateGrandTotal();

    }
    private void CalculateGrandTotal()
    {
        inpRequestTarifsTotal.Text = decimal.Parse(ViewState["AddTarifTotal"].ToString()).ToString("#0.00");
        inpShippingTotal.Text = decimal.Parse(ViewState["ShippingTotal"].ToString()).ToString("#0.00");
        inpRequirementsTotals.Text = decimal.Parse(ViewState["RequestTarifTotal"].ToString()).ToString("#0.00");

        decimal GrandTotal = decimal.Parse(ViewState["ShippingTotal"].ToString()) + decimal.Parse(ViewState["AddTarifTotal"].ToString()) + decimal.Parse(ViewState["RequestTarifTotal"].ToString());
        inpRequestGrandTotal.Text = GrandTotal.ToString("#0.00");
    }
    protected void chkExist_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkTarif = (CheckBox)sender;
        SetTarifsCost(chkTarif);
       
    }
    private void SetTarifsCost(CheckBox chkTarif)
    {
        GridViewRow tmpRow = (GridViewRow)chkTarif.Parent.Parent;
        decimal Total = decimal.Parse(ViewState["AddTarifTotal"].ToString());
        blRequests objblRequests = new blRequests();
        if (chkTarif.Checked)
        {
            tmpRow.Cells[2].Text = grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString();
            Total += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
            objblRequests.SetRequestAdditionalTarifs(long.Parse(ViewState["RequestID"].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()));
        }
        else
        {
            tmpRow.Cells[2].Text = "0.00";
            Total -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
            objblRequests.DeleteRequestAdditionalTarifs(long.Parse(ViewState["RequestID"].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()));
        }
        ViewState["AddTarifTotal"] = Total;
        CalculateGrandTotal();
    }
    public void UpdateAdditionalTarif(int TarifCode)
    {
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString())==TarifCode)
            {
                CheckBox chkTarif = (CheckBox)myRow.FindControl("chkExist");
                chkTarif.Checked = true;
                SetTarifsCost(chkTarif);
                break;
            }
        }
    }
    private void GetRequirementsCost()
    {
       
        blRequests objblRequests = new blRequests();
        grdRequirementsCost.DataSource = objblRequests.GetRequirementTotalCostsForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        grdRequirementsCost.DataBind();
        decimal Total = 0;
        decimal RowCost = 0;
        foreach (GridViewRow myRow in grdRequirementsCost.Rows)
        {
            decimal.TryParse(grdRequirementsCost.DataKeys[myRow.RowIndex].Values[0].ToString(), out RowCost);
            if (RowCost > (decimal)0)
            {
                Total += RowCost;
            }
        }
        ViewState["RequestTarifTotal"] = Total;
        if (grdRequirementsCost.Rows.Count > 0)
        {
            lblRequirementsTarifs.Text = "עלות דרישות";
        }
        else
        {
            lblRequirementsTarifs.Text = "אין עלויות לדרישות";
        }
    }
    protected void btnAddStep_Click(object sender, ImageClickEventArgs e)
    {
        if(inpShippingTypes.SelectedIndex>0)
        {
            dsRequestShippingTarifs.RequestShippingTarifsDataTable RequestShippingTarifsTable=new dsRequestShippingTarifs.RequestShippingTarifsDataTable();
            dsRequestShippingTarifs.RequestShippingTarifsRow RequestShippingTarifsRow = RequestShippingTarifsTable.NewRequestShippingTarifsRow();


            RequestShippingTarifsRow.Comments = inpComments.Text;
            RequestShippingTarifsRow.RequestID = long.Parse(ViewState["RequestID"].ToString());
            RequestShippingTarifsRow.TarifCode = byte.Parse(inpShippingTypes.SelectedValue);
            RequestShippingTarifsRow.TarifPrice = decimal.Parse(lblTarifCost.Text);

            blRequests objblRequests = new blRequests();
            objblRequests.AddShippingToRequest(RequestShippingTarifsRow);
            inpShippingTypes.SelectedIndex = 0;
            inpComments.Text = "";
            GetShippings();
            CalculateGrandTotal();
            getShippingCost();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetRequirementsCost();
    }
    protected void grdShippings_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdShippings.PageIndex = e.NewPageIndex;
        GetShippings();
    }
    protected void inpShippingTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        getShippingCost(); 
    }
    private void getShippingCost()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        lblTarifCost.Text = objblSysTablesRequests.GetShippingCost(int.Parse(inpShippingTypes.SelectedValue)).ToString("#0.00");
    }

    protected void grdShippings_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdShippings.EditIndex = e.NewEditIndex;
        GetShippings();
    }
    protected void grdShippings_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdShippings.EditIndex =-1;
        GetShippings();
    }
    protected void grdShippings_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdShippings.Rows[grdShippings.EditIndex].FindControl("inpComments");
        long RowID = long.Parse(grdShippings.DataKeys[grdShippings.EditIndex].Values[1].ToString());
        blRequests objblRequests = new blRequests();
        objblRequests.UpdateShippingToRequest(RowID, txtTemp.Text);
        grdShippings.EditIndex = -1;
        GetShippings();
    }

    public void SetNewRequestID()
    {

        ViewState["RequestID"] = _RequestID;
        ViewState["AddTarifTotal"] = 0;
        ViewState["RequestTarifTotal"] = 0;
        ViewState["ShippingTotal"] = 0;
        ViewState["isEditable"] = 1;
        GetShippingTypes();
        GetShippings();
        GetTarifs();
        GetRequirementsCost();
        getShippingCost();
        CalculateGrandTotal();
        GetRequestStatus();
        CheckIfEditiable();
    }
}
