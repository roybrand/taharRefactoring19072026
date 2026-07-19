using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using DALLibrary.DataSets;

public partial class Controls_RequesterProp : System.Web.UI.UserControl
{
    private blSysTablesGeneral objSysTablesGeneral;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {

        if (objSysTablesGeneral == null)
        {
            objSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblResult = objSysTablesGeneral.GetUnitProps(int.Parse(Session["UserMosad"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                ViewState["GeneralMosadName"] = tblResult.Rows[0]["UnitDesc"].ToString();
            }
        }

        bool isClali = false;
        if (Request["isClali"] != null)
            isClali = Request["isClali"].Equals("1");
        ViewState["GeneralMosad"] = isClali ? 0 : Session["UserMosad"];
        inpMosadName.Text = isClali ? "" : ViewState["GeneralMosadName"].ToString();                     

        bool allowRequestersManage = Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersManage'", ',') > -1;
        bool allowRequestersManageClalMosdi = Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersManageClalMosdi'", ',') > -1;
        
        ViewState["IsReadOnly"] = !(isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage);            

        ViewState["RequesterRowID"] = "0";
        ViewState["CurrentGroup"] = 0;
        if (Request["RequesterRowID"] != null)
        {
            ViewState["RequesterRowID"] = Request["RequesterRowID"] == null ? "0" : Request["RequesterRowID"];
            ViewState["RequesterGroupDefault"] = Request["RequesterGroupDefault"] == null ? "0" : Request["RequesterGroupDefault"];
          //  CheckExistRequester();   
        }

        CheckExistRequester();
        ViewState["ServicesOpened"] = 0;

    }
    private void CheckExistRequester()
    {
        if (int.Parse(ViewState["RequesterRowID"].ToString()) > 0)
        {
            SetDataOnPage(true);
            lnkButtonMahozot.Visible = Session["isLogicalMosad"].ToString().Equals("1");
           

        }
        else // new requester
        {
            ViewState["isDeleted"] = 0;
            SetDataOnPage(false);
            inpDeliveryTypeCopies.SelectedValue = "1";
            lnkButtonMahozot.Visible = false;
        }
    }
    private void SetDataOnPage(bool isRowExist)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        DataSet dsResult = new DataSet();
        if (isRowExist)
        {
            dsResult = objRequest.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterRowID"].ToString()));
        }

        DataSet dsDPTables = objRequest.GetRequesterDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), !isRowExist);
       
        ViewState["ResultGroups"] = dsDPTables.Tables["RequesterGroup"];
       
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(pnlUpdate, "RequesterProps", isRowExist, true, isRowExist ? dsResult.Tables[0].Rows[0] : null);

        lblDeliverType.Visible = false;
        inpDeliverType.Visible = false;
        inpDeliverType.SelectedValue = "99"; // לא פעיל
        trAddAddresses.Visible = false;
        if (!isRowExist)
        {
            inpMosad.Text = ViewState["GeneralMosad"].ToString();
            try
            {
                inpRequesterGroup.SelectedIndex = -1;
                inpRequesterGroup.Items.FindByValue(ViewState["RequesterGroupDefault"].ToString()).Selected = true;                
            }
            catch
            {

            }

           
         

        }
        else
        {
            //if (inpMosad.Text.Equals("0"))   // canceled by client 28.05.12
            //{
            //    trAddAddresses.Visible = true;
            //    string PanelShow = " var DDE;  function pageLoad() { DDE = $find('" + sltAddAddresses.ClientID + "'); "+
            //                    " if (DDE._dropDownControl) { $common.removeHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates); }"+
            //                    " DDE._dropDownControl$delegates = { click: Function.createDelegate(DDE, ShowMe), contextmenu: Function.createDelegate(DDE, DDE._dropDownControl_oncontextmenu) }; "+
            //                    " $addHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);  } "+
            //                    " function EndRequestHandler(sender, args) { $find(\"" + sltAddAddresses.ClientID + "\").show(); } ";
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "panel", PanelShow, true);
            //    int RowCount = int.Parse(dsResult.Tables[0].Rows[0]["AdditionalRowsQty"].ToString());
            //    if (RowCount > 0)
            //        inpAddAddressesText.Text = "קיימות " + RowCount + " רשומות";
            //    else
            //        inpAddAddressesText.Text = "אין רשומות נוספות";
            //    BuildAdditionalAddresses();
            //}
            //else
            //{
            //    string PanelShow = "function pageLoad() {}  function EndRequestHandler(sender, args) {} ";
            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "panel", PanelShow, true);
            //}

            lblchkisHasToPay.Visible = false;
            if (lblchkisHasToPay.Text.Length>0)
            {
                lblisHasToPay.Text = "קיים חוב";
                tdisDebt.BgColor = "red";
                lblisHasToPay.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                lblisHasToPay.Text = "לא קיים חוב";
                lblisHasToPay.ForeColor = System.Drawing.Color.Green;
            }
            ViewState["isDeleted"] = dsResult.Tables[0].Rows[0]["isDeleted"].ToString();
            ViewState["ActiveRequestQty"] = dsResult.Tables[0].Rows[0]["ActiveRequestsQty"].ToString();
        }
        ViewState["CurrentGroup"] = inpRequesterGroup.SelectedValue;
        ViewState["tblPaymentTypes"] = objRequest.GetRequesterpaymentTypes(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterRowID"].ToString()),int.Parse(inpRequesterGroup.SelectedValue)).Tables[0];
        BuildPaymentTypes((DataTable)ViewState["tblPaymentTypes"]);
        inpRequesterName.Enabled = int.Parse(inpRequesterGroup.SelectedValue) != 1 && int.Parse(inpRequesterGroup.SelectedValue) != 20;   //  not private requester group 
        CheckEnabledFields(false);
               
        lblAdditionalID.Visible = int.Parse(Session["UserMosad"].ToString()) == 860000 ? true : false;
        inpAdditionalID.Visible = int.Parse(Session["UserMosad"].ToString()) == 860000 ? true : false;
        
    }

    public string CheckFieldsOnPanel(DataRow tmpRow)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        string Message = "";
        inpCityCode.Text = objblSysTablesGeneral.GetCityCodeByName(inpCity.Text).ToString();
        Message = PageBuilding.CheckFieldsForPage(pnlUpdate, "RequesterProps", tmpRow);

        if (Message.Length == 0)
        {
            bool isSelected = false;
            foreach (ListItem item in chkPaymentType.Items)
            {
                if (item.Selected)
                {
                    isSelected = true;
                    break;
                }
            }
            Message = isSelected ? "" : "חובה לבחור לפחות צורת תשלום  אחת";
        }
        return Message;
    }




    protected void inpRequesterGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckEnabledFields(true);
        ViewState["CurrentGroup"] = inpRequesterGroup.SelectedValue;
        blSysTablesRequests objRequest = new blSysTablesRequests();
        DataTable tblGroupProps = objRequest.GetRequesterGroupProps(int.Parse(inpRequesterGroup.SelectedValue)).Tables[0];
        if (tblGroupProps.Rows.Count > 0)
        {
            try
            {
                inpPaymentTypeAccordingTo.SelectedIndex = -1;
                inpPaymentTypeAccordingTo.Items.FindByValue(tblGroupProps.Rows[0]["PaymentTypeAccordingTo"].ToString()).Selected = true;
            }
            catch
            {

            }
        }
    }

    private void CheckEnabledFields(bool isValueChanged)
    {
        DataView vResultGroups = new DataView((DataTable) ViewState["ResultGroups"] );
        vResultGroups.RowFilter = "RequesterGroup=" + inpRequesterGroup.SelectedValue;
       if (vResultGroups.Count > 0)
       {
           if (!isValueChanged)
           {
               if (int.Parse(vResultGroups[0]["isAllowAddDeleteRequester"].ToString()) == 0 || bool.Parse(ViewState["IsReadOnly"].ToString()))
               {
                   lblRequesterGroup.Enabled = false;
                   inpRequesterGroup.Enabled = false;
               }
               else
               {
                   lblRequesterGroup.Enabled = true;
                   inpRequesterGroup.Enabled = true;
               }
           }
           else
           {
               if (int.Parse(vResultGroups[0]["isAllowAddDeleteRequester"].ToString()) == 0 || bool.Parse(ViewState["IsReadOnly"].ToString()))
                    try
                    {
                        inpRequesterGroup.SelectedIndex = -1;
                        inpRequesterGroup.Items.FindByValue(ViewState["CurrentGroup"].ToString()).Selected = true;
                    }
                    catch
                    { 
                        
                    }
           }
           if (int.Parse(vResultGroups[0]["isPrivateRequesterGroup"].ToString()) == 1 || bool.Parse(ViewState["IsReadOnly"].ToString()))
           {
               
               inpisPrePay.Enabled = false;
               lblisPrePay.Enabled = false;
               inpisNalan.Enabled = false;
               lblisNalan.Enabled = false;
               inpisPDFPosibitly.Enabled = false;
               lblisPDFPosibitly.Enabled = false;
               inpisPermanent.Enabled = false;
               lblisPermanent.Enabled = false;
               lblLastDateCall.Enabled = false;
               inpLastDateCall.Enabled = false;
               lblContactPersonName.Enabled = false;
               inpContactPersonName.Enabled = false;
               lblCity.Enabled = false;
               inpCity.Enabled = false;
               lblCityCode.Enabled = false;
               inpCityCode.Enabled = false;
               inpArea1.Enabled = false;
               lblArea1.Enabled = false;
               inpArea2.Enabled = false;
               lblArea2.Enabled = false;
               inpFax.Enabled = false;
               lblFax.Enabled = false;
               inpFaxArea.Enabled = false;
               lblFaxArea.Enabled = false;
               inpHouse.Enabled = false;
               lblHouse.Enabled = false;
               inpMail.Enabled = false;
               lblMail.Enabled = false;
               inpPhone1.Enabled = false;
               lblPhone1.Enabled = false;
               inpPhone2.Enabled = false;
               lblPhone2.Enabled = false;
               inpStreet.Enabled = false;
               lblStreet.Enabled = false;
               inpZIP.Enabled = false;
               lblZIP.Enabled = false;
               inpTaDoar.Enabled = false;
               lblTaDoar.Enabled = false;
              
           }
           else
           {
               
               inpisPrePay.Enabled = true;
               lblisPrePay.Enabled = true;
               inpisNalan.Enabled = true;
               lblisNalan.Enabled = true;
               inpisPDFPosibitly.Enabled = true;
               lblisPDFPosibitly.Enabled = true;
               inpisPermanent.Enabled = true;
               lblisPermanent.Enabled = true;
               lblLastDateCall.Enabled = true;
               inpLastDateCall.Enabled = true;
               lblContactPersonName.Enabled = true;
               inpContactPersonName.Enabled = true;
               lblCity.Enabled = true;
               inpCity.Enabled = true;
               lblCityCode.Enabled = true;
               inpCityCode.Enabled = true;
               inpArea1.Enabled = true;
               lblArea1.Enabled = true;
               inpArea2.Enabled = true;
               lblArea2.Enabled = true;
               inpFax.Enabled = true;
               lblFax.Enabled = true;
               inpFaxArea.Enabled = true;
               lblFaxArea.Enabled = true;
               inpHouse.Enabled = true;
               lblHouse.Enabled = true;
               inpMail.Enabled = true;
               lblMail.Enabled = true;
               inpPhone1.Enabled = true;
               lblPhone1.Enabled = true;
               inpPhone2.Enabled = true;
               lblPhone2.Enabled = true;
               inpStreet.Enabled = true;
               lblStreet.Enabled = true;
               inpZIP.Enabled = true;
               lblZIP.Enabled = true;
               inpTaDoar.Enabled = true;
               lblTaDoar.Enabled = true;
           }
       }

    }

    public int CheckifCanDeleteStatus()
    {
        if (int.Parse(inpMosad.Text)>0)
        {
            if (ViewState["isDeleted"].ToString().Equals("1"))
                return 2;  // can restore
           else
                return 1;
        }
        else
            return 0;
    }
    public void RefreshData(long RequesterRowID)
    {
        ViewState["RequesterRowID"] = RequesterRowID;
        SetDataOnPage(true);
    }
    private void BuildAdditionalAddresses()
    {
        RequesterAdditionalAddresses.BuildRequesterAddresses(0, int.Parse(ViewState["RequesterRowID"].ToString()), 0);
    }
    private void BuildPaymentTypes(DataTable tblFileTypes)
    {
        lblPaymentType.ForeColor = System.Drawing.Color.Red;
        chkPaymentType.Items.Clear();
        int CheckedFiles = 0;
        string FileName = "";

        foreach (DataRow myRow in tblFileTypes.Rows)
        {
            ListItem tmpItem = new ListItem(myRow["PaymentDesc"].ToString(), myRow["PaymentType"].ToString());
            if (myRow["isExists"].ToString().Equals("1"))
            {
                tmpItem.Selected = true;
                FileName = myRow["PaymentDesc"].ToString();
                CheckedFiles++;
            }
            chkPaymentType.Items.Add(tmpItem);
        }
        if (CheckedFiles > 0)
        {
            inpPaymentType.Text = CheckedFiles == 1 ? FileName : "נבחרו " + CheckedFiles + " צורות תשלום";
        }
        else
            inpPaymentType.Text = "לא נבחרו";
    }
    public void UpdatePaymentTypes(long RequesterID)
    {
        string FileList = "";
        foreach (ListItem item in chkPaymentType.Items)
        {
            if (item.Selected)
            {
                FileList += FileList.Length > 0 ? "," + item.Value : item.Value;
            }
        }
        if (FileList.Length > 0)
        {
            blSysTablesRequests objRequester = new blSysTablesRequests();
            objRequester.UpdateRequesterPaymentTypes(RequesterID, FileList);
        }
    }

    protected void lnkButtonMahozot_Click(object sender, EventArgs e)
    {
        if (int.Parse(ViewState["ServicesOpened"].ToString()) == 0)
        {
            MorServicesRequester1.SetParams(long.Parse(ViewState["RequesterRowID"].ToString()));
            ViewState["ServicesOpened"] = 1;
        }
        else
        {
            MorServicesRequester1.SetParams(0);
            ViewState["ServicesOpened"] = 0;
        }
        //ModalPopupProps.Show();
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        //ModalPopupProps.Hide();
    }
}
