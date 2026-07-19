using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using DALLibrary.DataSets;

public partial class Controls_RequesterAdditionalAddresses : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        ClearFields();
    }
    protected void btnAddUpdate_Click(object sender, EventArgs e)
    {
        if (CheckFields())
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            inpCityCode.Text = objblSysTablesGeneral.GetCityCodeByName(inpCity.Text).ToString();

            dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesDataTable Tbl_RequestersAdditionalAddressesTable = new dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesDataTable();
            dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow Tbl_RequestersAdditionalAddressesRow = Tbl_RequestersAdditionalAddressesTable.NewTbl_RequestersAdditionalAddressesRow();

          
            Tbl_RequestersAdditionalAddressesRow.AdditionalName = inpAddRequesterName.Text;
            Tbl_RequestersAdditionalAddressesRow.Address = inpStreet.Text;
            Tbl_RequestersAdditionalAddressesRow.CityCode = int.Parse(inpCityCode.Text);
            Tbl_RequestersAdditionalAddressesRow.ContactName = inpAddContactPersonName.Text;
            Tbl_RequestersAdditionalAddressesRow.EMail = inpMail.Text;
            Tbl_RequestersAdditionalAddressesRow.Fax = inpFax.Text;
            Tbl_RequestersAdditionalAddressesRow.FaxArea = inpFaxArea.SelectedValue;
            Tbl_RequestersAdditionalAddressesRow.Phone1 = inpPhone1.Text;
            Tbl_RequestersAdditionalAddressesRow.Phone2 = inpPhone2.Text;
            Tbl_RequestersAdditionalAddressesRow.PhoneArea1 = inpArea1.SelectedValue;
            Tbl_RequestersAdditionalAddressesRow.PhoneArea2 = inpArea2.SelectedValue;
            Tbl_RequestersAdditionalAddressesRow.RequesterRowID = int.Parse(ViewState["RequesterRowID"].ToString());
            Tbl_RequestersAdditionalAddressesRow.TaDoar = inpTaDoar.Text;
            Tbl_RequestersAdditionalAddressesRow.UpdateUser = Session["UserName"].ToString();
            Tbl_RequestersAdditionalAddressesRow.ZipCode = inpZIP.Text;

            blSysTablesRequests objRequest = new blSysTablesRequests();
            if (int.Parse(ViewState["RowID"].ToString()) > 0)
            {
                Tbl_RequestersAdditionalAddressesRow.RowID = int.Parse(ViewState["RowID"].ToString());
                objRequest.UpdateAdditionalAddressesToRequester(Tbl_RequestersAdditionalAddressesRow);
            }
            else
               objRequest.AddAdditionalAddressesToRequester(Tbl_RequestersAdditionalAddressesRow);

            ClearFields();
            GetAdditionalAddresses(); 
        }

        
    }
    private bool CheckFields()
    {
        if (inpAddRequesterName.Text.Trim().Length == 0)
            return false;
        if (inpArea1.SelectedIndex == 0)
            return false;
        if (inpPhone1.Text.Trim().Length == 0)
            return false;

        return true;
    }
    public void BuildRequesterAddresses(int isForChoice,int RequesterRowID,int Mosad)
    {
        ViewState["isForChoice"] = isForChoice;
        ViewState["RequesterRowID"] = RequesterRowID;
        ViewState["GeneralMosad"] = Mosad;
        ViewState["RowID"] = 0;
        blSysTablesRequests objRequest = new blSysTablesRequests();
        DataSet dsResult = new DataSet();
        DataSet dsDPTables = objRequest.GetRequesterDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), false);
        BindDataUtils.BuildComboBoxWithOption(dsDPTables.Tables[4], inpArea1, "PhoneAreaCode", "PhoneAreaCode", "PhoneAreaCode", "","ללא");
        BindDataUtils.BuildComboBoxWithOption(dsDPTables.Tables[5], inpArea2, "PhoneAreaCode", "PhoneAreaCode", "PhoneAreaCode", "", "ללא");
        BindDataUtils.BuildComboBoxWithOption(dsDPTables.Tables[6], inpFaxArea, "PhoneAreaCode", "PhoneAreaCode", "PhoneAreaCode", "", "ללא");
        if (int.Parse(ViewState["isForChoice"].ToString()) == 0)
            ClearFields();
        else
        {
            ClearFieldsForChoice();
           
        }
        GetAdditionalAddresses();
       
    }
    private void GetAdditionalAddresses()
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        grdRows.DataSource=objRequest.GetRequesterAdditionalAddresses(int.Parse(ViewState["RequesterRowID"].ToString())).Tables[0];
        grdRows.DataBind();
        if (int.Parse(ViewState["isForChoice"].ToString())>0 && grdRows.Rows.Count > 0)
        {
            grdRows.SelectedIndex = 0;
            SetDataToFields();
        }
        
    }

    private void ClearFieldsForChoice()
    {
        btnExit.Visible = false;
        btnAddUpdate.Text = "בחר";
        inpAddContactPersonName.ReadOnly = true;
        inpAddRequesterName.ReadOnly = true;
        inpArea1.Enabled = false;
        inpArea2.Enabled = false;
        inpFaxArea.Enabled = false;
        inpCity.ReadOnly = true;
        inpFax.ReadOnly = true;
        inpMail.ReadOnly = true;
        inpPhone1.ReadOnly = true;
        inpPhone2.ReadOnly = true;
        inpStreet.ReadOnly = true;
        inpTaDoar.ReadOnly = true;
        inpZIP.ReadOnly = true;
    }
   
    private void ClearFields()
    {
        inpAddContactPersonName.Text = "";
        inpAddRequesterName.Text = "";
        inpArea1.SelectedIndex = 0;
        inpArea2.SelectedIndex = 0;
        inpFaxArea.SelectedIndex = 0;
        inpCity.Text = "";
        inpFax.Text = "";
        inpMail.Text = "";
        inpPhone1.Text = "";
        inpPhone2.Text = "";
        inpStreet.Text = "";
        inpTaDoar.Text = "";
        inpZIP.Text = "";
        btnExit.Enabled = false;
        btnAddUpdate.Text = "הוספה";
        grdRows.SelectedIndex = -1;
        ViewState["RowID"] = 0;
    }
    private void SetDataToFields()
    {
        inpAddContactPersonName.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[3].ToString();
        inpAddRequesterName.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[2].ToString();
        inpArea1.SelectedIndex = -1;
        try
        {
            inpArea1.Items.FindByValue(grdRows.DataKeys[grdRows.SelectedIndex].Values[7].ToString()).Selected = true;
        }
        catch
        {
            inpArea1.SelectedIndex = 0;
        }

        inpArea2.SelectedIndex = -1;
        try
        {
            inpArea2.Items.FindByValue(grdRows.DataKeys[grdRows.SelectedIndex].Values[9].ToString()).Selected = true;
        }
        catch
        {
            inpArea2.SelectedIndex = 0;
        }
        inpFaxArea.SelectedIndex = -1;
        try
        {
            inpFaxArea.Items.FindByValue(grdRows.DataKeys[grdRows.SelectedIndex].Values[11].ToString()).Selected = true;
        }
        catch
        {
            inpFaxArea.SelectedIndex = 0;
        }

        inpCity.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[11].ToString();
        inpCityCode.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[5].ToString();
        inpFax.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[12].ToString();
        inpMail.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[13].ToString();
        inpPhone1.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[8].ToString();
        inpPhone2.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[10].ToString();
        inpStreet.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[4].ToString();
        inpTaDoar.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[14].ToString();
        inpZIP.Text = grdRows.DataKeys[grdRows.SelectedIndex].Values[6].ToString();
      
        ViewState["RowID"] = grdRows.DataKeys[grdRows.SelectedIndex].Values[0].ToString();
    }
    protected void grdRows_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ViewState["isForChoice"].ToString()) == 0)
        {
            btnAddUpdate.Text = "עדכון";
            btnExit.Enabled = true;
            btnExit.Enabled = true;
        }
        SetDataToFields();
       
    }
    protected void grdRows_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRows.PageIndex = e.NewPageIndex;
        GetAdditionalAddresses();
    }
}