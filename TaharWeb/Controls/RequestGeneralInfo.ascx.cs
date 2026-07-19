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
using DALLibrary.DataSets;

public partial class Controls_RequestGeneralInfo : System.Web.UI.UserControl
{

    public long RequestID;
    private int _RequesterGroup;
    public int RequesterGroup 
    { get
        {return _RequesterGroup;}
        set
        { _RequesterGroup = value; }
     }
    private long _TZNumber;
    public long TZNumber
    {
        get
        { return _TZNumber; }
        set
        { _TZNumber = value; }
    }
    private long _SifratBikoret;
    public long SifratBikoret
    {
        get
        { return _SifratBikoret; }
        set
        { _SifratBikoret = value; }
    }
    private int _RequesterID;
    public int RequesterID
    {
        get
        { return _RequesterID; }
        set
        { _RequesterID = value; }
    }
    private short _RequestStatus;
    public short RequestStatus
    {
        get
        { return _RequestStatus; }
        set
        { _RequestStatus = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        this.RequestFormTypes.OnChangedIsSelectedCheckBox += new EventHandler(RequestFormTypes_Show);
        this.RequestFormTypes.OnClickFormTypeDescLinkButton += new EventHandler(RequestFormTypes_Show);
        this.RequestFormTypes.OnSelectedIndexChangedFormStatusDropDownList += new EventHandler(RequestFormTypes_Show);
        this.RequestFormTypes.OnSelectedIndexChangedchkRequestedReasonCheckBoxList += new EventHandler(RequestFormTypes_Show);
        this.RequestFormTypes.OnClickOKButton += new EventHandler(RequestFormTypes_OnClickOKButton);
        this.RequestFormTypes.OnchkPsychRestrictionCheckedChanged += new EventHandler(RequestFormTypes_Show);

        if (!IsPostBack)
            FormInit();
        //DisplayRequestReasonDesc();
    }

    protected void RequestFormTypes_Show(object sender, EventArgs e)
    {
        mpeRequestFormTypes.Show();
    }

    protected void RequestFormTypes_OnChangedIsSelectedCheckBox(object sender, EventArgs e)
    {
        mpeRequestFormTypes.Show();        
    }

    protected void RequestFormTypes_OnClickOKButton(object sender, EventArgs e)
    {
        mpeRequestFormTypes.Hide();        
    }

    private void FormInit()
    {
        ViewState["RequestID"] = RequestID;
        ViewState["TZNumber"] = _TZNumber;
        ViewState["RequesterGroup"] = _RequesterGroup;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["RequesterID"] = _RequesterID;
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["SifratBikoret"] = _SifratBikoret;
        GetTransferToTypes();
        SetFormCombos(false);
        if (RequestID > 0)
            SetDataOnPage(true);
        else
            SetDataOnPage(false);        
    }
    public void SetFormCombos(bool isRefresh)
    {
        if (isRefresh)
        {
            ViewState["RequesterGroup"] = _RequesterGroup;
            ViewState["TZNumber"] = _TZNumber;
            SetDataOnPage(false);
        }
        SetRequesterFields(int.Parse(ViewState["RequesterID"].ToString()));
        if (_RequesterGroup > 0 && _TZNumber > 0)
        {
            lnkRequestFormTypes.Enabled = true;
            //inpDefaultForm.Enabled = true;
            //inpRequestFormStatus.Enabled = true;
        }
        else
        {
            //inpDefaultForm.Enabled = false;
            //inpRequestFormStatus.Enabled = false;
        }
        
    }


    protected void Page_PreRender(object sender, EventArgs e)
    {
        SetSelectedValueForDropdown();
    }

    private void SetSelectedValueForDropdown()
    {
        // Find and bind the dropdown list
        DropDownList ddlSugDeliveryRecieve = (DropDownList)pnlMainUpdate.FindControl("inpSugDeliveryRecieve");
        if (ddlSugDeliveryRecieve != null)
        {
            // Add the default "בחר סוג" option with value 0 at the first position
            if (ddlSugDeliveryRecieve.Items.Count == 0 || ddlSugDeliveryRecieve.Items[0].Value != "0")
            {
                ddlSugDeliveryRecieve.Items.Insert(0, new ListItem("בחר סוג", "0"));
            }
            
            string orderNumberManage = HttpContext.Current.Request.QueryString["OrderNumberManage"];
            if (!string.IsNullOrEmpty(orderNumberManage))
            {
                blRequests obj = new blRequests();
                DataSet OnlineFormTypeResult = obj.GetOnlineFormType(long.Parse(ViewState["RequestID"].ToString()));

                inpFormTypeDesc.Text = OnlineFormTypeResult.Tables[0].Rows[0]["OnlineFormType"].ToString();
            }
        }
    }


    private void SetDataOnPage(bool isRowExist)
    {
        blRequests objRequest = new blRequests();
        blSysTablesRequests objSysTablesRequests=new blSysTablesRequests();        
        DataTable tblResult = new DataTable();        
        DataTable tblRequestCurrentReasonsResult = new DataTable();
        DataTable tblRequestFormTypesInitResult = new DataTable();
        DataTable tblRequestFormTypeCurrentReasonsInitResult = new DataTable();

        DataSet dsDPTables = objRequest.GetRequestGeneralInfoDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString()),long.Parse(ViewState["TZNumber"].ToString()),long.Parse(ViewState["RequestID"].ToString()),Session.SessionID);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);


       


        RequestFormTypes.GetDataFromRequest(long.Parse(ViewState["RequestID"].ToString()), dsDPTables);
        
        tblRequestCurrentReasonsResult = dsDPTables.Tables[7];                
        //Session["tblRequestCurrentReasonsResult"] = tblRequestCurrentReasonsResult;
        spnVasarDeleted.Visible = false;

        if (isRowExist)
        {
            DataSet dsResult = objRequest.GetRequestGeneralInfo(long.Parse(ViewState["RequestID"].ToString()));
            tblResult = dsResult.Tables[0];
            spnVasarDeleted.Visible = tblResult.Rows[0]["isVasarDeleted"].ToString().Equals("1");
        }
        else
            if (int.Parse(ViewState["RequesterID"].ToString()) > 0)
            {
                isRowExist = true;
                tblResult = objSysTablesRequests.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterID"].ToString())).Tables[0];
               
            }
       
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestGeneralInfo", isRowExist, true,isRowExist? tblResult.Rows[0]:null);
        ViewState["tblRequestedReasons"] = tblRequestCurrentReasonsResult;
        //Session["tblRequestedFormTypesInitResult"] = dsDPTables.Tables[8];
        //BuildRequestedReasonsList(tblRequestCurrentReasonsResult);

        //ViewState["tblRequestedReasons"] = tblRequestCurrentReasonsResult;
        //BuildRequestedReasonsList(tblRequestCurrentReasonsResult);

        //DisplayRequestReasonDesc();        
            
        inpPathientAge.Text=inpPathientAge.Text.Replace(".00", "");
        lblDebtExists.Visible = lblchkDebtExists.Text.Length > 0;
        inpUrgency.Enabled = _RequestStatus == 1 || _RequestStatus == 6 || RequestID == 0 ? true : false;
        
       // lblPrePaidRequired.Visible = lblchkPrePaidRequired.Text.Length > 0;
        lnkRequestFormTypes.Enabled = long.Parse(ViewState["TZNumber"].ToString()) > 0 && int.Parse(ViewState["RequesterGroup"].ToString()) > 0;
        inpFormTypeDesc.Text=inpFormTypeDesc.Text.Replace("\n", ","); 
        


       // lblPrePaidRequired.Visible = lblchkPrePaidRequired.Text.Length > 0;     
        ViewState["Urgency"] = inpUrgency.SelectedValue;
    }

    private void GetTransferToTypes()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        grdResult.DataSource = objblSysTablesRequests.GetTrasferToForRequest(int.Parse(ViewState["RequestID"].ToString())).Tables[0];
        grdResult.DataBind();
        if (long.Parse(ViewState["RequestID"].ToString()) > 0)
        {
            foreach (GridViewRow myRow in grdResult.Rows)
            {
               
            }
            grdResult.Enabled = true;
        }
        else
            grdResult.Enabled = false;
        
    }
    //not in use 
    //protected void chkistransfer_CheckedChanged(object sender, EventArgs e)
    //{
    //    blRequests objblRequests = new blRequests();
    //    CheckBox chkTemp = (CheckBox)sender;
    //    GridViewRow tmpRow=(GridViewRow)chkTemp.Parent.Parent;
    //    int TransferToType=int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
    //    objblRequests.UpdateTransferToList(long.Parse(ViewState["RequestID"].ToString()), TransferToType, chkTemp.Checked, "", Session["UserName"].ToString());
    //    GetTransferToTypes();
    //}
   
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetTransferToTypes();
    }
    public string CheckFieldsOnPanel(DataRow tmpRow)
    {
        string Message = "";
        Message = PageBuilding.CheckFieldsForPage(pnlMainUpdate, "RequestGeneralInfo", tmpRow);
        if (grdResult.Enabled)
        {
            dsRequestsTransferTo.RequestsTransferToDataTable RequestsTransferToTable = new dsRequestsTransferTo.RequestsTransferToDataTable();
           
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                TextBox txtDate=(TextBox)myRow.FindControl("txtDate");
                TextBox txtQty=(TextBox)myRow.FindControl("txtDays");
                if (txtDate.Text.Trim().Length > 0)
                {
                    if (!Utils.isInteger(txtQty.Text))
                        txtQty.Text = "0";
                    RequestsTransferToTable.AddRequestsTransferToRow(long.Parse(ViewState["RequestID"].ToString()),
                                                                                byte.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()),
                                                                                "", Session["UserName"].ToString(), DateTime.Parse(txtDate.Text), int.Parse(txtQty.Text));
                    blRequests objblRequests = new blRequests();
                    objblRequests.UpdateTransferToList(RequestsTransferToTable);
                }
            }
        }

        blRequests obj = new blRequests();
        if (!(obj.IsRequestWithFormTypes(long.Parse(ViewState["RequestID"].ToString()), Session.SessionID)))
            Message += "<br />חובה לבחור סוג טופס.";
        if (obj.IsRequestFormTypeWithoutStatus(long.Parse(ViewState["RequestID"].ToString()), Session.SessionID))
            Message += "<br />חובה לבחור סטטוס לסוג טופס שנבחר.";
        if (obj.IsRequestFormTypeWithoutReasons(long.Parse(ViewState["RequestID"].ToString()), Session.SessionID))
            Message += "<br />חובה לבחור סיבות שגיאה לסוג טופס שגוי שנבחר.";


        return Message;
    }
    
    public void ReloadData()
    {
        ViewState["RequesterID"] = _RequesterID;
        SetDataOnPage(false);
    }
    public void SetTempPacientData(string Zakay,bool isAdditionalRequests,string DeathDate,string PacientAge)
    {
        inpAdditionalRequest.Checked = isAdditionalRequests;
        lblchkAdditionalRequest.Text = inpAdditionalRequest.Checked ? "√" : "";
        inpDeathDate.Text = DeathDate;
        inpPathientAge.Text = PacientAge;
        inpZakaut.Text = Zakay;
        if (decimal.Parse(PacientAge) == 0)
        {
            inpPathientAge.ForeColor = System.Drawing.Color.White;
        }
    }
    public bool isNalan()
    {
        return inpNalan.Checked;
    }
    public void SetRequesterFields(int RequesterID)
    {
        if (RequesterID > 0)
        {
            ViewState["RequesterID"] = RequesterID;
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            DataTable tblResult = objblSysTablesRequests.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterID).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                inpNalan.Checked = int.Parse(tblResult.Rows[0]["isNalan"].ToString()) == 1;
                inpPrePaidRequired.Checked = int.Parse(tblResult.Rows[0]["isPrePay"].ToString()) == 1;
                inpContactPerson.Text = tblResult.Rows[0]["ContactPersonName"].ToString();

                if (tblResult.Rows[0]["DeliveryTypeLetters"].ToString().Trim().Length > 0)
                {
                    try
                    {
                        inpSugDeliverySend.SelectedIndex = -1;
                        var deliveryTypeLetters = tblResult.Rows[0]["DeliveryTypeLetters"].ToString().Trim();
                        var itemToSelect = inpSugDeliverySend.Items.FindByValue(deliveryTypeLetters);

                        if (itemToSelect != null)
                        {
                            itemToSelect.Selected = true;
                        }
                        else
                        {
                            // Handle the case where the key does not exist in the list
                            // For example, you could log a message or take other appropriate action.
                        }

                    }
                    catch
                    {


                    }
                }                                    
            }
        }
        else
        {
            ViewState["RequesterID"] = 0;
            inpContactPerson.Text = "";
            inpNalan.Checked = false;
            inpPrePaidRequired.Checked = false;
        }
    }
    public void SetNewRequestID()
    {
        ViewState["RequestID"] = RequestID;
        GetTransferToTypes();
        SetDataOnPage(RequestID>0);
     }
    public void SetNewIDForCopy()
    {
        ViewState["RequestID"] = RequestID;
        inpFormTypeDesc.Text = "";
    }
    //protected void inpRequestFormStatus_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    DisplayRequestReasonDesc();        
    //}

    //protected void DisplayRequestReasonDesc()
    //{
    //    blSysTablesRequests obj = new blSysTablesRequests();

    //    if (inpRequestFormStatus.SelectedIndex == 0 || obj.GetFormStatusIndication((short)inpRequestFormStatus.SelectedIndex) == 1)
    //    {
    //        lblRequestReasonDesc.Attributes["Style"] = "display:none";
    //        inpRequestReasonDesc.Attributes["Style"] = "display:none";
    //        UnCheckRequestedReasonsList();
    //    }
    //    else
    //    {
    //        lblRequestReasonDesc.Attributes["Style"] = "display:inline";
    //        inpRequestReasonDesc.Attributes["Style"] = "display:inline";
    //    }
    //}


    //private void UnCheckRequestedReasonsList()
    //{
    //    foreach (ListItem myItem in chkRequestedReason.Items)
    //    {
    //        myItem.Selected = false;
    //    }
    //    inpRequestReasonDesc.Text = "לא נבחרו סיבות";
    //}

    //private void BuildRequestedReasonsList(DataTable tblReasons)
    //{

    //    chkRequestedReason.Items.Clear();
    //    int CheckedReasons = 0;
    //    string ReasonDesc = "";

    //    foreach (DataRow myRow in tblReasons.Rows)
    //    {
    //        ListItem tmpItem = new ListItem(myRow["ReasonDesc"].ToString(), myRow["ReasonCode"].ToString());
    //        if (myRow["isSelected"].ToString().Equals("1"))
    //        {
    //            tmpItem.Selected = true;
    //            ReasonDesc = myRow["ReasonDesc"].ToString();
    //            CheckedReasons++;
    //        }
    //        chkRequestedReason.Items.Add(tmpItem);
    //    }
    //    if (CheckedReasons > 0)
    //    {
    //        inpRequestReasonDesc.Text = CheckedReasons == 1 ? ReasonDesc : "נבחרו " + CheckedReasons + " סיבות";
    //    }
    //    else
    //        inpRequestReasonDesc.Text = "לא נבחרו סיבות";
    //}

    public void SetRequestIdToFormTypes(long RequestID, string SessionID, byte Status, byte NewRequest)
    {
        blRequests objRequest = new blRequests();
        objRequest.SetRequestIdToFormTypes(RequestID, SessionID, Status, NewRequest);
    }

    //public void SaveCurrentReasons(long RequestID)
    //{
    //    //long requestID = long.Parse(ViewState["RequestID"].ToString());
    //    string selectedReasons = "";
        
    //    foreach (ListItem item in chkRequestedReason.Items)
    //    {
    //        if (item.Selected)
    //        {
    //            selectedReasons += selectedReasons.Length > 0 ? "," + item.Value : item.Value;
    //        }
    //    }
        
    //    blRequests objRequest = new blRequests();
    //    objRequest.SetRequestCurrentReasons(RequestID, selectedReasons, ",", 3,0);                    
    //}
    protected void btnCheckDeathDate_Click(object sender, EventArgs e)
    {
      
        DataRow tmpRow = null;
        string ErrorMessage = "";
        if (int.Parse(Session["MosadType"].ToString()) == 2)
        {
            ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            tmpRow = objATDInfo.GetPacientInformation(long.Parse(ViewState["TZNumber"].ToString()), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
        }
        else
        {
            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            tmpRow=objDemographyInfo.GetPacientInformation(long.Parse(ViewState["TZNumber"].ToString()), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(), out  ErrorMessage);
        }
        if (ErrorMessage.Length > 0)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "deathmessage", "alert('" + ErrorMessage + "');", true);
        }

        if (tmpRow != null)
        {
          
            if (DateTime.Parse(tmpRow["DeathDate"].ToString()).CompareTo(DateTime.Parse("01/01/0001")) > 0)
            {
                inpDeathDate.Text = DateTime.Parse(tmpRow["DeathDate"].ToString()).ToString("dd/MM/yyyy");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "deathmessage", "alert('נא לא לשלוח חומר');", true);
            }
            else
            {
                int ErrorCode = 0;
                if (ViewState["TZNumber"].ToString().Trim().Length + ViewState["SifratBikoret"].ToString().Trim().Length <= 9)
                {
                    // check BituahLeumi service
                    BituahLeumiQuery objBLCheckDeath = new BituahLeumiQuery(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                    DateTime DeathDate = objBLCheckDeath.CheckPatientDeathDate(ViewState["TZNumber"].ToString() + ViewState["SifratBikoret"].ToString(), int.Parse(ViewState["Mosad"].ToString()), out ErrorCode,out ErrorMessage);
                    if (ErrorMessage.Length > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "deathmessage", "alert('"+ ErrorMessage + "');", true);
                    }
                    else
                    if (DeathDate > DateTime.MinValue)
                    {
                        tmpRow["DeathDate"] = DeathDate;
                        inpDeathDate.Text = DateTime.Parse(tmpRow["DeathDate"].ToString()).ToString("dd/MM/yyyy");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "deathmessage", "alert('נא לא לשלוח חומר');", true);
                    }
                }
            }
            blRequests objblRequests = new blRequests();
            objblRequests.AddToDeathCheckLog(long.Parse(ViewState["RequestID"].ToString()), DateTime.Parse(tmpRow["DeathDate"].ToString()), Session["UserName"].ToString());
            inpDeathCheckDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        }
    }

    protected void lnkRequestFormTypes_Click(object sender, EventArgs e)
    {
        blRequests objRequest = new blRequests();
        //SetDataOnPage(long.Parse(ViewState["RequestID"].ToString()) > 0);   
        DataSet dsDPTables = objRequest.GetRequestGeneralInfoDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString()), long.Parse(ViewState["TZNumber"].ToString()), long.Parse(ViewState["RequestID"].ToString()), Session.SessionID);
        RequestFormTypes.GetDataFromRequest(long.Parse(ViewState["RequestID"].ToString()), dsDPTables);
        mpeRequestFormTypes.Show();
    }

    protected void btnOK_Click(object sender, ImageClickEventArgs e)
    {
        mpeRequestFormTypes.Hide();
    }

    public bool IsUrgencyChanged()
    {
        return !(inpUrgency.SelectedValue.Equals(ViewState["Urgency"].ToString()));
    }
    public void HideControls()
    {
        lnkRequestFormTypes.Visible = false;
        btnCheckDeathDate.Enabled = false;
    }
   
}
