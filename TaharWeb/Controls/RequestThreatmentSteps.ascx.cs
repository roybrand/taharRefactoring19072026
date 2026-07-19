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

public partial class Controls_RequestThreatmentSteps : System.Web.UI.UserControl
{
    private long _RequestID=0;
    public static string ScrollPos = String.Empty;
    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage.Visible = false;
        ScrollPos = ((HtmlInputHidden)scrollPosT).ClientID.ToString();
          if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        ViewState["SortOrder"] = "RequirementID";
        ViewState["StepsFilter"] = "";
        ViewState["RequestID"] = _RequestID;
        tblNewRow.Visible = _RequestID > 0;
        if (_RequestID > 0)
            SetDataOnPage();
       

    }
    private void SetDataOnPage()
    {
        //spGetRequestStepsDPTTables
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequestSteps(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdRequirements.DataSource = vResult;
        grdRequirements.DataBind();
            grdRequirements.SelectedIndex = 0;
            SetgrdRequirementsSelectedIndex();
            ViewState["StepsOrder"] = "StepDateTime desc";
            GetStepsForRequirement();
            BuildCombos(); 

    }
    private void BuildCombos()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_SugAction").Tables[0], inpActionDesc, "Code", "CodeDesc", "CodeDesc", "","בחר");
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_SugSubject").Tables[0], inpSubjectDesc, "Code", "CodeDesc", "CodeDesc", "","בחר");
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetAllDataFromSingleTable("vTbl_SugDeliveriesForActivities").Tables[0], inpDeliveryDesc, "DeliveryType", "DeliveryDesc", "DeliveryDesc", "ActivityCode=2","בחר");

    }
    private void GetStepsForRequirement()
    {
        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsSteps(long.Parse(grdRequirements.DataKeys[grdRequirements.SelectedIndex].Values[0].ToString()),long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
        vResult.RowFilter = BuildStepFilter();
        vResult.Sort = ViewState["StepsOrder"].ToString();
        grdSteps.DataSource = vResult;
        grdSteps.DataBind();
        foreach (GridViewRow myRow in grdSteps.Rows)
        {
            if (!grdSteps.DataKeys[myRow.RowIndex].Values[1].ToString().ToLower().Equals(Session["UserName"].ToString().ToLower()))
            {
                myRow.Cells[7].Text = "";
                myRow.Cells[8].Text = "";
            }
           
        }
        if (grdSteps.EditIndex > -1)
            SetEditRowData();
    }
    private void SetEditRowData()
    {
        DropDownList sltAction = (DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpActionDesc");
        DropDownList sltSubject = (DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpSubjectDesc");
        DropDownList sltDelivery = (DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpDeliveryDesc");

        blSysTablesGeneral objblSysTablesGeneral=new blSysTablesGeneral();
        BindDataUtils.BuildComboBox(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_SugAction").Tables[0], sltAction, "Code", "CodeDesc", "CodeDesc", "");
        BindDataUtils.BuildComboBox(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_SugSubject").Tables[0], sltSubject, "Code", "CodeDesc", "CodeDesc", "");
        BindDataUtils.BuildComboBox(objblSysTablesGeneral.GetAllDataFromSingleTable("vTbl_SugDeliveriesForActivities").Tables[0], sltDelivery, "DeliveryType", "DeliveryDesc", "DeliveryDesc", "ActivityCode=2");

        try
        {
            sltAction.SelectedIndex = -1;
            sltAction.Items.FindByValue(grdSteps.DataKeys[grdSteps.EditIndex].Values[5].ToString()).Selected = true;
        }
        catch
        {
            sltAction.SelectedIndex = 0;
        }
        try
        {
            sltSubject.SelectedIndex = -1;
            sltSubject.Items.FindByValue(grdSteps.DataKeys[grdSteps.EditIndex].Values[4].ToString()).Selected = true;
        }
        catch
        {
            sltSubject.SelectedIndex = 0;
        }
        try
        {
            sltDelivery.SelectedIndex = -1;
            sltDelivery.Items.FindByValue(grdSteps.DataKeys[grdSteps.EditIndex].Values[3].ToString()).Selected = true;
        }
        catch
        {
            sltDelivery.SelectedIndex = 0;
        }

        
    }
   
    protected void lnkSelect_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        grdRequirements.SelectedIndex = tmpRow.RowIndex;
        SetgrdRequirementsSelectedIndex();
        ViewState["StepsOrder"] = "StepDateTime desc";
        ClearFields();
        GetStepsForRequirement();
    }
    private void SetgrdRequirementsSelectedIndex()
    {
        lblCurrentRequirement.Text = grdRequirements.SelectedIndex > 0 ? " דרישה " + grdRequirements.DataKeys[grdRequirements.SelectedIndex].Values[1].ToString() : grdRequirements.DataKeys[grdRequirements.SelectedIndex].Values[1].ToString();
        foreach (GridViewRow myRow in grdRequirements.Rows)
        {
            LinkButton lnkBut = (LinkButton)myRow.FindControl("lnkSelect");
            lnkBut.ForeColor = myRow.RowIndex == grdRequirements.SelectedIndex ? System.Drawing.Color.White : System.Drawing.Color.DarkBlue;

        }
    }
    private void ClearFields()
    {
        inpComments.Text = "";
        inpRecieverNameManual.Text = "";
        inpActionDesc.SelectedIndex=0;
        inpDeliveryDesc.SelectedIndex = 0;
        inpSubjectDesc.SelectedIndex = 0;
      
    }
    protected void grdSteps_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        blRequirements objblRequirements = new blRequirements();
        objblRequirements.DeleteRequirementsStep(long.Parse(grdSteps.DataKeys[e.RowIndex].Values[0].ToString()));
        GetStepsForRequirement();
    }
    protected void grdSteps_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdSteps.EditIndex = -1;
        GetStepsForRequirement();
    }
    protected void grdSteps_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdSteps.EditIndex = e.NewEditIndex;
        GetStepsForRequirement();
    }
    protected void grdSteps_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DropDownList sltAction=(DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpActionDesc");
        TextBox txtReciever=(TextBox)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpRecieverNameManual");
        DropDownList sltSubject=(DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpSubjectDesc");
        DropDownList sltDelivery=(DropDownList)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpDeliveryDesc");
        TextBox txtComments=(TextBox)grdSteps.Rows[grdSteps.EditIndex].FindControl("inpComments");

        dsRequirementSteps.RequirementStepsDataTable tblTemp = new dsRequirementSteps.RequirementStepsDataTable();
        dsRequirementSteps.RequirementStepsRow RequirementsStepsRow = tblTemp.NewRequirementStepsRow();
        
        RequirementsStepsRow.Comments = txtComments.Text;
        RequirementsStepsRow.DeliveryType = byte.Parse(sltDelivery.SelectedValue);
        RequirementsStepsRow.isAutomatic = 0;
        RequirementsStepsRow.Proccess = byte.Parse(sltAction.SelectedValue);
        RequirementsStepsRow.RecieverNameManual = txtReciever.Text;
        RequirementsStepsRow.Subject = byte.Parse(sltSubject.SelectedValue);
        RequirementsStepsRow.StepID = long.Parse(grdSteps.DataKeys[grdSteps.EditIndex].Values[0].ToString());

        blRequirements objblRequirements = new blRequirements();
        objblRequirements.UpdateRequirementsStep(RequirementsStepsRow);

        grdSteps.EditIndex = -1;
        GetStepsForRequirement();

    }
    protected void grdSteps_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["StepsOrder"] = BindDataUtils.SetSortString(ViewState["StepsOrder"].ToString(), e.SortExpression);
        GetStepsForRequirement();
    }
    protected void btnAddStep_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidate())
        {
            dsRequirementSteps.RequirementStepsDataTable tblTemp = new dsRequirementSteps.RequirementStepsDataTable();
            dsRequirementSteps.RequirementStepsRow RequirementsStepsRow = tblTemp.NewRequirementStepsRow();
    

            RequirementsStepsRow.Comments = inpComments.Text;
            RequirementsStepsRow.DeliveryType = byte.Parse(inpDeliveryDesc.SelectedValue);
            RequirementsStepsRow.isAutomatic = 0;
            RequirementsStepsRow.Proccess = byte.Parse(inpActionDesc.SelectedValue);
            RequirementsStepsRow.RecieverNameManual = inpRecieverNameManual.Text;
            RequirementsStepsRow.Subject = byte.Parse(inpSubjectDesc.SelectedValue);
            RequirementsStepsRow.RequirementID = long.Parse(grdRequirements.DataKeys[grdRequirements.SelectedIndex].Values[0].ToString());
            RequirementsStepsRow.UserName = Session["UserName"].ToString();

            blRequirements objblRequirements = new blRequirements();
            objblRequirements.AddRequirementsStep(RequirementsStepsRow,long.Parse(ViewState["RequestID"].ToString()));

            grdSteps.EditIndex = -1;

            inpComments.Text = "";
            inpRecieverNameManual.Text = "";
            ClearFields();
            GetStepsForRequirement();
        }
    }
  
   
    private string BuildStepFilter()
    {
        string Filter = "";
        if (inpActionDesc.SelectedIndex > 0)
        {
            Filter += Filter.Length > 0 ? " and Proccess=" + inpActionDesc.SelectedValue : " Proccess=" + inpActionDesc.SelectedValue;
        }
        if (inpSubjectDesc.SelectedIndex > 0)
        {
            Filter += Filter.Length > 0 ? " and Subject=" + inpSubjectDesc.SelectedValue : " Subject=" + inpSubjectDesc.SelectedValue;
        }
        if (inpDeliveryDesc.SelectedIndex > 0)
        {
            Filter += Filter.Length > 0 ? " and DeliveryType=" + inpDeliveryDesc.SelectedValue : " DeliveryType=" + inpDeliveryDesc.SelectedValue;
        }
       
        return Filter;
    }
    private bool FieldValidate()
    {

        lblMessage.Text = "";
        if (inpSubjectDesc.SelectedIndex == 0)
        {
            lblMessage.Text = "יש לבחור נושא";
        }
        if (inpActionDesc.SelectedIndex == 0)
        {
            lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" : "";
            lblMessage.Text += "יש לבחור פעולה";
        }
        if (inpDeliveryDesc.SelectedIndex == 0)
        {
            lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" : "";
            lblMessage.Text += "יש לבחור אמצעי";
        }
        if (inpRecieverNameManual.Text.Trim().Length == 0)
        {
            lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" : "";
            lblMessage.Text += "יש להזין שם מקבל";
        }
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Visible = true;
            return false;
        }

        return true;
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        ClearFields();
        GetStepsForRequirement();
    }
    public void SetNewRequestID()
    {
        ViewState["SortOrder"] = "RequirementID";
        ViewState["StepsFilter"] = "";
        ViewState["RequestID"] = _RequestID;
        tblNewRow.Visible = true;
        SetDataOnPage();
    }
    protected void grdSteps_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSteps.EditIndex = -1;
        grdSteps.PageIndex = e.NewPageIndex;
        GetStepsForRequirement();
    }
    protected void grdRequirements_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequirements.EditIndex = -1;
        grdRequirements.PageIndex = e.NewPageIndex;
        SetDataOnPage();
    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        grdSteps.EditIndex = -1;
        GetStepsForRequirement();
    }
}
