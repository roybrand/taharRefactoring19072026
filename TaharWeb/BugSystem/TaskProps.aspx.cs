using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;

public partial class BugSystem_TaskProps : System.Web.UI.Page
{
    bool RecreateTask;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        lblTaskID.Text = Request["TaskID"] == null ? "0" : Request["TaskID"];
        RecreateTask = false;
        BuildCombos();
        CheckExists();
    }
    private void CheckExists()
    {
        if (int.Parse(lblTaskID.Text.ToString()) > 0) //exists
        {
            GetData();
            BugAttachments.SetActiveToControls(true);
            btnSave.Visible = true;
        }
        else
        {
            if (!RecreateTask)
            {
                ViewState["SystemCode"] = Request["SystemCode"] == null ? "1" : Request["SystemCode"];
                ViewState["UserLogin"] = Request["To"] == null ? "igormo" : Request["To"];
                
                inpSystemName.Text = Session["SystemName"].ToString();
                inpProgrammerName.Text = Session["ProgrammerName"].ToString();
            }

            SetDefaultValues();
            BugAttachments.SetActiveToControls(false);
            btnSave.Visible = false;
        }
       
    }

    private void BuildCombos()
    { 
        blBugSystem objblBugSystem=new blBugSystem();
        DataView vResult = new DataView(objblBugSystem.GetSmallTables(Session["UserNameBugs"].ToString()).Tables[0]);
        vResult.Sort = "ValueCode";
        // Task Type
        vResult.RowFilter = "TableCode=1";
        SetTaskTypes(vResult);
        // Priority Type
        vResult.RowFilter = "TableCode=2";
        SetPriorityTypes(vResult);
        // Statuses
        vResult.RowFilter = "TableCode=3";
        SetStatusTypes(vResult);
    }
    private void SetTaskTypes(DataView vResult)
    {
        sltTaskType.DataSource = vResult;
        sltTaskType.DataBind();
       
    }
    private void SetPriorityTypes(DataView vResult)
    {
        sltPriority.DataSource = vResult;
        sltPriority.DataBind();
      
    }
    private void SetStatusTypes(DataView vResult)
    {
        sltStatus.DataSource = vResult;
        sltStatus.DataBind();
      
    }
    private void GetData()
    {
        BugAttachments.TaskID = int.Parse(lblTaskID.Text);
        BugAttachments.SetNewTaskID();
        blBugSystem objblBugSystem = new blBugSystem();
        DataTable tblResult = objblBugSystem.GetTaskProps(int.Parse(lblTaskID.Text)).Tables[0];

        if (tblResult.Rows.Count > 0)
        {
            lblCreatorValue.Text = tblResult.Rows[0]["username"].ToString();
            lblCreateDateValue.Text = DateTime.Parse(tblResult.Rows[0]["CreateDate"].ToString()).ToString("dd/MM/yyyy");
            lblUpdateDateValue.Text = DateTime.Parse(tblResult.Rows[0]["UpdateDate"].ToString()).ToString("dd/MM/yyyy");
            txtAnswer.Text = tblResult.Rows[0]["TaskAnswer"].ToString();
            inpSubject.Text = tblResult.Rows[0]["Subject"].ToString();
            txtDEscription.Text = tblResult.Rows[0]["TaskDescription"].ToString();

            ViewState["SystemCode"] = tblResult.Rows[0]["SystemCode"].ToString();
            ViewState["UserLogin"] = tblResult.Rows[0]["ForUserLogin"].ToString();
            inpProgrammerName.Text = tblResult.Rows[0]["ProgrammerName"].ToString();
            inpSystemName.Text = tblResult.Rows[0]["SystemName"].ToString();

            try
            {
                sltPriority.SelectedIndex = -1;
                sltPriority.Items.FindByValue(tblResult.Rows[0]["TaskPriority"].ToString()).Selected = true;
            }
            catch
            {
            
            }

            try
            {
                sltTaskType.SelectedIndex = -1;
                sltTaskType.Items.FindByValue(tblResult.Rows[0]["TaskType"].ToString()).Selected = true;
            }
            catch
            {

            }
            try
            {
                sltStatus.SelectedIndex = -1;
                sltStatus.Items.FindByValue(tblResult.Rows[0]["TaskStatus"].ToString()).Selected = true;
            }
            catch
            {

            }
        }

    }
    private void SetDefaultValues()
    {
        lblCreateDateValue.Text = DateTime.Today.ToString("dd/MM/yyyy");
        lblUpdateDateValue.Text = DateTime.Today.ToString("dd/MM/yyyy");
        lblCreatorValue.Text = Session["UserFullNameBugs"].ToString();
        lblTaskID.Text = "0";
        inpSubject.Text="";
        txtDEscription.Text="";
        txtAnswer.Text="";
        sltTaskType.SelectedIndex = 0;
        sltPriority.SelectedIndex = 0;
        sltStatus.SelectedIndex = 0;
    }
   
    protected void btnSave_Click(object sender, EventArgs e)
    {
        blBugSystem objblBugSystem = new blBugSystem();
        if (int.Parse(lblTaskID.Text) > 0)
        {

            objblBugSystem.UpdateRequest(int.Parse(lblTaskID.Text), inpSubject.Text, txtDEscription.Text, txtAnswer.Text, int.Parse(sltTaskType.SelectedValue), int.Parse(sltPriority.SelectedValue), int.Parse(sltStatus.SelectedValue));
            GetData();
        }
      
    }
    protected void btnCreate_Click(object sender, EventArgs e)
    {
        if (int.Parse(lblTaskID.Text) == 0)
        {
            blBugSystem objblBugSystem = new blBugSystem();
            lblTaskID.Text = objblBugSystem.CreateTask(inpSubject.Text, txtDEscription.Text, txtAnswer.Text, int.Parse(sltTaskType.SelectedValue), int.Parse(sltPriority.SelectedValue), int.Parse(sltStatus.SelectedValue), Session["UserNameBugs"].ToString(), int.Parse(ViewState["SystemCode"].ToString()), ViewState["UserLogin"].ToString()).ToString();
            CheckExists();
        }
        else
        {
            lblTaskID.Text = "0";
            RecreateTask = true;
            CheckExists();
        }
    }
}