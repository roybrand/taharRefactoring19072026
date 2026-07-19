using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class Controls_RequestFormTypes : System.Web.UI.UserControl
{
    public event EventHandler OnClickOKButton;
    public event EventHandler OnChangedIsSelectedCheckBox;
    public event EventHandler OnClickFormTypeDescLinkButton;
    public event EventHandler OnSelectedIndexChangedFormStatusDropDownList;
    public event EventHandler OnSelectedIndexChangedchkRequestedReasonCheckBoxList;
    public event EventHandler OnchkPsychRestrictionCheckedChanged;



    protected void Page_Load(object sender, EventArgs e)
    {
        divYesNo.Attributes["style"] = "display:none;";
        if (!IsPostBack)
            FormInit();

        //DisplayRequestFormTypes();
    }

    private void FormInit()
    {
        if (long.Parse(ViewState["RequestID"].ToString()) > 0)

            SetDataOnPage(true);
        else
            SetDataOnPage(false);
    }

    public void GetDataFromRequest(long RequestID, DataSet dsDPTables)
    {
        ViewState["RequestID"] = RequestID;
        //ViewState["SessionID"] = RequestID > 0 ? 
        ViewState["tblRequestFormTypesResult"] = dsDPTables.Tables[3];
        ViewState["tblRequestFormStatusesResult"] = dsDPTables.Tables[4];
        ViewState["tblRequestedFormTypesResult"] = dsDPTables.Tables[8];
        ViewState["FormTypeID"] = null;

        lblRequestFormTypeDesc.Visible = false;
        inpRequestFormTypeDesc.Visible = false;
        inpRequestReasonDesc.Visible = false;
        divRequestedReasons.Visible = false;
        if (Session["isPsycRestriction"] != null)
        {
            chkPsychRestriction.Checked = Session["isPsycRestriction"].ToString().Equals("1");
            chkPsychRestriction.BackColor = chkPsychRestriction.Checked ? System.Drawing.Color.Yellow : inpRequestReasonDesc.BackColor;
        }
        if (long.Parse(ViewState["RequestID"].ToString()) > 0)
            SetDataOnPage(true);
        else
            SetDataOnPage(false);
    }

    private void SetDataOnPage(bool isRowExist)
    {
        DataTable tblFormTypesResult = (DataTable)ViewState["tblRequestFormTypesResult"];
        DataTable tblFormStatusesResult = (DataTable)ViewState["tblRequestFormStatusesResult"];
        //DataTable tblRequestedCurrentReasonsResult = (DataTable)ViewState["tblRequestedCurrentReasonsResult"];
        DataTable tblRequestedFormTypesResult = (DataTable)ViewState["tblRequestedFormTypesResult"];

        grdResult.DataSource = tblRequestedFormTypesResult;
        grdResult.DataBind();
    }






    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable tblRequestFormStatusesResult = (DataTable)ViewState["tblRequestFormStatusesResult"];
        DataTable tblRequestedCurrentReasonsResult = new DataTable();


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int rowIndex = e.Row.RowIndex;
            ViewState["gvRowIndex"] = rowIndex;
            Label tmpLabel = (Label)e.Row.FindControl("lblFormTypeDesc");
            CheckBox tmpCheckBox = (CheckBox)e.Row.FindControl("chkIsSelected");
            LinkButton tmpLinkButton = (LinkButton)e.Row.FindControl("inpFormTypeDesc");
            DropDownList tmpDropDownList = (DropDownList)e.Row.FindControl("inpFormStatus");
            BindDataUtils.BuildComboBoxWithOption(tblRequestFormStatusesResult, tmpDropDownList, "StatusCode", "StatusDesc", "StatusCode", "1", "בחר סטטוס");


            short FormType = short.Parse(grdResult.DataKeys[e.Row.RowIndex].Values[1].ToString());
            try
            {
                tmpDropDownList.SelectedIndex = -1;
                tmpDropDownList.Items.FindByValue(grdResult.DataKeys[e.Row.RowIndex].Values[3].ToString()).Selected = true;
            }
            catch
            {
                tmpDropDownList.SelectedIndex = 0;

            }

            ViewState["FormTypeID"] = FormType;
            if (tmpCheckBox.Checked)
            {
                tmpLabel.Visible = false;
                tmpLinkButton.Visible = true;
                tmpDropDownList.Enabled = true;



                ViewState["FormStatus"] = short.Parse(tmpDropDownList.SelectedValue);
                short FormStatus = short.Parse(tmpDropDownList.SelectedValue);
                long RequestID = long.Parse(ViewState["RequestID"].ToString());
                if (grdResult.Rows.Count > 0 && grdResult.DataKeys[e.Row.RowIndex] != null && grdResult.DataKeys[e.Row.RowIndex].Values[2] != string.Empty)
                {

                    Session["FormType"] = tmpDropDownList.SelectedItem.Text + " " + grdResult.DataKeys[e.Row.RowIndex].Values[2];
                    blRequests obj = new blRequests();
                    bool dsRequestFormTypeCurrentReasons = obj.SetOnlineFormType(RequestID, Session["FormType"].ToString());


                }
                else
                    Session["FormType"] = "";



            }
            else
            {

                DeactivateFormType(e.Row);
            }
        }
    }

    protected void chkIsSelected_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheckBox = (CheckBox)sender;
        GridViewRow gvr = (GridViewRow)tmpCheckBox.Parent.Parent;
        int rowIndex = gvr.RowIndex;
        ViewState["gvRowIndex"] = rowIndex;

        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(grdResult.DataKeys[gvr.RowIndex].Values[1].ToString());
        LinkButton tmpLinkButton = (LinkButton)gvr.FindControl("inpFormTypeDesc");
        DropDownList tmpDropDownList = (DropDownList)gvr.FindControl("inpFormStatus");
        short FormStatus = short.Parse(tmpDropDownList.SelectedValue);

        if (ViewState["FormTypeID"] != null)
        {
            if (FormType != short.Parse(ViewState["FormTypeID"].ToString()) &&
                   short.Parse(ViewState["FormTypeID"].ToString()) != 0)
            {
                SetRequestFormTypeReasons(1);
            }
        }

        ViewState["FormTypeID"] = FormType;
        ViewState["FormStatus"] = FormStatus;
        DataTable tblRequestedCurrentReasonsResult = new DataTable();
        blSysTablesRequests obj = new blSysTablesRequests();


        if (tmpCheckBox.Checked)
        {
            SetRequestFormType(1);
            tmpLinkButton.Enabled = true;
            tmpDropDownList.Enabled = true;

            lblRequestFormTypeDesc.Visible = false;
            inpRequestFormTypeDesc.Visible = false;
            inpRequestReasonDesc.Visible = false;
            divRequestedReasons.Visible = false;


            if (!(FormStatus == 0 || obj.GetFormStatusIndication(FormStatus) == 1))
            {
                GetRequestFormTypeReasons(RequestID, FormType, gvr);
                tblRequestedCurrentReasonsResult = (DataTable)ViewState["tblRequestedCurrentReasonsResult"];
                BuildRequestedReasonsList(tblRequestedCurrentReasonsResult);
                ActivateFormType(obj, gvr);
            }
        }
        else
        {
            //UnCheckRequestedReasonsList(gvr);
            SetRequestFormType(0);
            SetRequestFormTypeReasons(0);
            DeactivateFormType(gvr);
        }

        if (OnChangedIsSelectedCheckBox != null)
            OnChangedIsSelectedCheckBox(this, e);
    }

    protected void inpFormTypeDesc_Click(object sender, EventArgs e)
    {
        LinkButton tmpLinkButton = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;
        int rowIndex = gvr.RowIndex;
        ViewState["gvRowIndex"] = rowIndex;

        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(grdResult.DataKeys[gvr.RowIndex].Values[1].ToString());

        DropDownList tmpDropDownList = (DropDownList)gvr.FindControl("inpFormStatus");
        short FormStatus = short.Parse(tmpDropDownList.SelectedValue);

        if (ViewState["FormTypeID"] != null)
        {
            if (FormType != short.Parse(ViewState["FormTypeID"].ToString()) &&
                   short.Parse(ViewState["FormTypeID"].ToString()) != 0)
            {
                SetRequestFormTypeReasons(1);
            }
        }

        ViewState["FormTypeID"] = FormType;
        ViewState["FormStatus"] = FormStatus;

        DataTable tblRequestedCurrentReasonsResult = new DataTable();
        blSysTablesRequests obj = new blSysTablesRequests();

        if (FormStatus == 0 || obj.GetFormStatusIndication(FormStatus) == 1)
        {
            SetRequestFormTypeReasons(0);
            lblRequestFormTypeDesc.Visible = false;
            inpRequestFormTypeDesc.Visible = false;
            inpRequestReasonDesc.Visible = false;
            divRequestedReasons.Visible = false;
        }
        else
        {
            GetRequestFormTypeReasons(RequestID, FormType, gvr);
            tblRequestedCurrentReasonsResult = (DataTable)ViewState["tblRequestedCurrentReasonsResult"];
            BuildRequestedReasonsList(tblRequestedCurrentReasonsResult);
            ActivateFormType(obj, gvr);
        }

        if (OnClickFormTypeDescLinkButton != null)
            OnClickFormTypeDescLinkButton(this, e);
    }

    protected void inpFormStatus_SelectedIndexChanged(Object sender, EventArgs e)
    {
        DropDownList tmpDropDownList = (DropDownList)sender;

        GridViewRow gvr = (GridViewRow)tmpDropDownList.Parent.Parent;
        Label tmpLabel = (Label)gvr.FindControl("lblFormTypeDesc");
        LinkButton tmpLinkButton = (LinkButton)gvr.FindControl("inpFormTypeDesc");

        int rowIndex = gvr.RowIndex;
        ViewState["gvRowIndex"] = rowIndex;
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(grdResult.DataKeys[gvr.RowIndex].Values[1].ToString());

        DataTable tblRequestedCurrentReasonsResult = new DataTable();
        blSysTablesRequests obj = new blSysTablesRequests();
        blRequests objRequest = new blRequests();

        if (ViewState["FormTypeID"] != null)
        {
            if (FormType != short.Parse(ViewState["FormTypeID"].ToString()) &&
                   short.Parse(ViewState["FormTypeID"].ToString()) != 0)
            {
                //ViewState["FormTypeID"] = FormType;
                if (ViewState["FormStatus"] == null ||
                    (short.Parse(ViewState["FormStatus"].ToString()) == 0 || obj.GetFormStatusIndication(short.Parse(ViewState["FormStatus"].ToString())) == 1))
                {
                    objRequest.SetRequestFormTypeCurrentReasons(RequestID, Session.SessionID, FormType, "", ",", 0);
                }

                else
                {
                    SetRequestFormTypeReasons(1);
                }
            }
        }
        else
        {
            ViewState["FormTypeID"] = FormType;
        }

        ViewState["FormStatus"] = tmpDropDownList.SelectedValue;

        SetRequestFormTypeStatus(RequestID, Session.SessionID, FormType, short.Parse(ViewState["FormStatus"].ToString()));
        GetRequestFormTypeReasons(RequestID, FormType, gvr);
        tblRequestedCurrentReasonsResult = (DataTable)ViewState["tblRequestedCurrentReasonsResult"];
        BuildRequestedReasonsList(tblRequestedCurrentReasonsResult);
        //ViewState["FormTypeID"] = FormType;

        if (tmpDropDownList.SelectedIndex == 0 || obj.GetFormStatusIndication(short.Parse(tmpDropDownList.SelectedValue)) == 1)
        {
            tmpLabel.Visible = true;
            tmpLinkButton.Visible = false;
            lblRequestFormTypeDesc.Visible = false;
            inpRequestFormTypeDesc.Visible = false;
            inpRequestReasonDesc.Visible = false;
            divRequestedReasons.Visible = false;
            UnCheckRequestedReasonsList(gvr);
            objRequest.SetRequestFormTypeCurrentReasons(RequestID, Session.SessionID, FormType, "", ",", 0);

            //DisplayRequestReasonDesc(sender);
        }
        else
        {
            ActivateFormType(obj, gvr);
        }

        if (OnSelectedIndexChangedFormStatusDropDownList != null)
            OnSelectedIndexChangedFormStatusDropDownList(this, e);
    }

    private void SetRequestFormTypeStatus(long RequestID, string SessionID, short FormType, short FormStatus)
    {
        blRequests obj = new blRequests();
        obj.SetRequestFormTypeStatus(RequestID, SessionID, FormType, FormStatus);
    }

    private void GetRequestFormTypeReasons(long RequestID, short FormType, GridViewRow gvr)
    {
        //GridViewRow gvr = grdResult.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        blRequests obj = new blRequests();
        DataSet dsRequestFormTypeCurrentReasons = obj.GetRequestFormTypeCurrentReasons(RequestID, Session.SessionID, FormType);
        DataTable tblRequestedCurrentReasonsResult = dsRequestFormTypeCurrentReasons.Tables[0];
        ViewState["tblRequestedCurrentReasonsResult"] = tblRequestedCurrentReasonsResult;
    }

    protected void DisplayRequestReasonDesc(Object sender)
    {
        blSysTablesRequests obj = new blSysTablesRequests();

        DropDownList tmpDropDownList = (DropDownList)sender;

        if (tmpDropDownList.SelectedIndex == 0 || obj.GetFormStatusIndication((short)tmpDropDownList.SelectedIndex) == 1)
        {
            lblRequestFormTypeDesc.Attributes["Style"] = "display:none";
            inpRequestFormTypeDesc.Attributes["Style"] = "display:none";
            inpRequestReasonDesc.Attributes["Style"] = "display:none";
            //UnCheckRequestedReasonsList(gvr);
        }
        else
        {
            lblRequestFormTypeDesc.Attributes["Style"] = "display:inline";
            inpRequestFormTypeDesc.Attributes["Style"] = "display:inline";
            inpRequestReasonDesc.Attributes["Style"] = "display:inline";
        }
    }

    private void ActivateFormType(blSysTablesRequests obj, GridViewRow gvr)
    {
        //GridViewRow gvr = grdResult.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        Label tmpLabel = (Label)gvr.FindControl("lblFormTypeDesc");
        LinkButton tmpLinkButton = (LinkButton)gvr.FindControl("inpFormTypeDesc");
        DropDownList tmpDropDownList = (DropDownList)gvr.FindControl("inpFormStatus");

        tmpLabel.Visible = tmpDropDownList.SelectedIndex == 0 || obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) == 1;
        tmpLinkButton.Visible = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
        tmpDropDownList.Enabled = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
        inpRequestFormTypeDesc.Text = tmpLinkButton.Text;
        lblRequestFormTypeDesc.Visible = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
        inpRequestFormTypeDesc.Visible = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
        inpRequestReasonDesc.Visible = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
        divRequestedReasons.Visible = tmpDropDownList.SelectedIndex != 0 && obj.GetFormStatusIndication(short.Parse((tmpDropDownList.SelectedValue))) != 1;
    }

    private void DeactivateFormType(GridViewRow gvr)
    {
        //if (grdResult.Rows.Count > 0)
        //{
        //GridViewRow gvr = grdResult.Rows[int.Parse(ViewState["gvRowIndex"].ToString())-1];
        blRequests obj = new blRequests();
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = 0;

        CheckBox tmpCheckBox = (CheckBox)gvr.FindControl("chkIsSelected");
        Label tmpLabel = (Label)gvr.FindControl("lblFormTypeDesc");
        LinkButton tmpLinkButton = (LinkButton)gvr.FindControl("inpFormTypeDesc");
        DropDownList tmpDropDownList = (DropDownList)gvr.FindControl("inpFormStatus");

        tmpLabel.Visible = true;
        tmpLinkButton.Visible = false;
        tmpDropDownList.Enabled = false;
        inpRequestFormTypeDesc.Text = tmpLinkButton.Text;
        lblRequestFormTypeDesc.Visible = false;
        inpRequestReasonDesc.Visible = false;
        divRequestedReasons.Visible = false;
        tmpDropDownList.SelectedValue = "0";

        if (ViewState["FormTypeID"] != null)
        {
            FormType = short.Parse(ViewState["FormTypeID"].ToString());
            UnCheckRequestedReasonsList(gvr);
            obj.SetRequestFormTypeCurrentReasons(RequestID, Session.SessionID, FormType, "", ",", 0);
        }
        //}
    }

    private void UnCheckRequestedReasonsList(GridViewRow gvr)
    {
        //GridViewRow gvr = grdResult.Rows[int.Parse(ViewState["gvRowIndex"].ToString())-1];
        Label tmpSelectedReasons = (Label)gvr.FindControl("inpSelectedReasons");
        foreach (ListItem myItem in chkRequestedReason.Items)
        {
            myItem.Selected = false;
        }
        inpRequestReasonDesc.Text = "לא נבחרו סיבות";

        tmpSelectedReasons.Text = "";
    }

    private void BuildRequestedReasonsList(DataTable tblReasons)
    {
        //DataTable tblReasons = dvReasons.ToTable();
        chkRequestedReason.Items.Clear();
        int CheckedReasons = 0;
        string ReasonDesc = "";

        foreach (DataRow myRow in tblReasons.Rows)
        {
            ListItem tmpItem = new ListItem(myRow["ReasonDesc"].ToString(), myRow["ReasonCode"].ToString());
            if (myRow["isSelected"].ToString().Equals("1"))
            {
                tmpItem.Selected = true;
                ReasonDesc = myRow["ReasonDesc"].ToString();
                CheckedReasons++;
            }
            chkRequestedReason.Items.Add(tmpItem);
        }
        if (CheckedReasons > 0)
        {
            inpRequestReasonDesc.Text = CheckedReasons == 1 ? ReasonDesc : "נבחרו " + CheckedReasons + " סיבות";
        }
        else
            inpRequestReasonDesc.Text = "לא נבחרו סיבות";
    }

    public void SaveCurrentReasons(long RequestID)
    {
        //long requestID = long.Parse(ViewState["RequestID"].ToString());
        string selectedReasons = "";

        foreach (ListItem item in chkRequestedReason.Items)
        {
            if (item.Selected)
            {
                selectedReasons += selectedReasons.Length > 0 ? "," + item.Value : item.Value;
            }
        }

        blRequests objRequest = new blRequests();
        objRequest.SetRequestCurrentReasons(RequestID, selectedReasons, ",", 3, 0);
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        if (ViewState["FormTypeID"] != null)
        {
            SetRequestFormTypeReasons(1);
            ViewState["FormTypeID"] = null;
        }
        if (OnClickOKButton != null)
            OnClickOKButton(this, e);
    }
    protected void chkRequestedReason_SelectedIndexChanged(object sender, EventArgs e)
    {
        /*CheckBoxList tmpCheckBox = (CheckBoxList)sender;
        blRequests obj = new blRequests();
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(ViewState["FormTypeID"].ToString());

        obj.SetRequestFormTypeCurrentReasons(RequestID, FormType, int.Parse(tmpCheckBox.SelectedValue));
        */
        GridViewRow gvr = grdResult.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        int selectedReasons = 0;
        foreach (ListItem myItem in chkRequestedReason.Items)
        {
            if (myItem.Selected)
                selectedReasons++;
        }

        Label tmpSelectedReasons = (Label)gvr.FindControl("inpSelectedReasons");
        tmpSelectedReasons.Text = selectedReasons.ToString();


        if (OnSelectedIndexChangedchkRequestedReasonCheckBoxList != null)
            OnSelectedIndexChangedchkRequestedReasonCheckBoxList(this, e);
    }

    private void SetRequestFormType(byte Status)
    {
        blRequests obj = new blRequests();
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(ViewState["FormTypeID"].ToString());
        short FormStatus = short.Parse(ViewState["FormStatus"].ToString());

        obj.SetRequestFormType(RequestID, Session.SessionID, FormType, FormStatus, Status);
    }

    private void SetRequestFormTypeReasons(byte Status)
    {
        blRequests obj = new blRequests();
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        short FormType = short.Parse(ViewState["FormTypeID"].ToString());

        string selectedReasonsSQL = "";
        List<string> selectedReasons = chkRequestedReason.Items.Cast<ListItem>()
                                       .Where(li => li.Selected)
                                       .Select(li => li.Value)
                                       .ToList();

        foreach (string reasonCode in selectedReasons)
            selectedReasonsSQL += reasonCode + ',';

        if (selectedReasonsSQL != "")
        {
            selectedReasonsSQL = selectedReasonsSQL.Remove(selectedReasonsSQL.LastIndexOf(','));
        }

        obj.SetRequestFormTypeCurrentReasons(RequestID, Session.SessionID, FormType, selectedReasonsSQL, ",", Status);
    }
    protected void chkPsychRestriction_CheckedChanged(object sender, EventArgs e)
    {
        if (chkPsychRestriction.Checked)
        {
            Session["isPsycRestriction"] = chkPsychRestriction.Checked ? 1 : 0;
            blRequests objReq = new blRequests();
            long RequestID = long.Parse(ViewState["RequestID"].ToString());
            if (RequestID > 0)
                objReq.UpdatePsycRestrictionRequestStatus(RequestID, int.Parse(Session["isPsycRestriction"].ToString()), Session["UserName"].ToString());
            chkPsychRestriction.BackColor = chkPsychRestriction.Checked ? System.Drawing.Color.Yellow : inpRequestReasonDesc.BackColor;

        }
        else
        {
            chkPsychRestriction.Checked = true;
            divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        if (OnchkPsychRestrictionCheckedChanged != null)
            OnchkPsychRestrictionCheckedChanged(this, e);
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        chkPsychRestriction.Checked = false;
        Session["isPsycRestriction"] = chkPsychRestriction.Checked ? 1 : 0;
        blRequests objReq = new blRequests();
        long RequestID = long.Parse(ViewState["RequestID"].ToString());
        if (RequestID > 0)
            objReq.UpdatePsycRestrictionRequestStatus(RequestID, int.Parse(Session["isPsycRestriction"].ToString()), Session["UserName"].ToString());
        chkPsychRestriction.BackColor = chkPsychRestriction.Checked ? System.Drawing.Color.Yellow : inpRequestReasonDesc.BackColor;
        if (OnchkPsychRestrictionCheckedChanged != null)
            OnchkPsychRestrictionCheckedChanged(this, e);
    }
}