using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;
using BLLibrary;
using System.Data;

public partial class BugSystem_BugAttachments : System.Web.UI.UserControl
{
    private int _TaskID;

    public int TaskID
    {
        get
        { return _TaskID; }
        set
        { _TaskID = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage.Visible = false;
        if (!IsPostBack)
        {
            FormInit();
            
        }
    }
  
    private void FormInit()
    {
        
        //if (_TaskID > 0)
        //{
        ViewState["SortOrder"] = "CreateDate desc";
            ViewState["TaskID"] = _TaskID;
           
            GetData();
        //}
    }
    private void GetData()
    {
        blBugSystem objblBugSystem = new blBugSystem();
        DataView vResult = new DataView(objblBugSystem.GetAttachmentsForTask(int.Parse(ViewState["TaskID"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdAttachments.DataSource = vResult;
        grdAttachments.DataBind();
        foreach (GridViewRow myRow in grdAttachments.Rows)
        {
            if (!grdAttachments.DataKeys[myRow.RowIndex].Values[2].ToString().ToLower().Equals(Session["UserNameBugs"].ToString().ToLower()))
                myRow.Cells[2].Text = "";
        }
    }
    protected void grdAttachments_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdAttachments.PageIndex = e.NewPageIndex;
        GetData();
    }
    protected void grdAttachments_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }

    private bool FieldValidate()
    {

        lblMessage.Text = "";
       
        if (uldAttachment.PostedFile.FileName.Trim().Length == 0)
        {
            lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" : "";
            lblMessage.Text += "אנא בחר/י מסמך לצירוף";
        }
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Visible = true;
            return false;
        }

        return true;
    }
    private string FileUpload()
    {
        string FileName = "";
        string DirPath = Server.MapPath("Attachments" + "\\Task" + ViewState["TaskID"].ToString());
        if (!Directory.Exists(DirPath))
            Directory.CreateDirectory(DirPath);

        FileName = DirPath + "\\" + uldAttachment.FileName;
        try
        {
            uldAttachment.SaveAs(FileName);
            FileName = "Task" + ViewState["TaskID"].ToString() + "/" + uldAttachment.FileName;
        }
        catch
        {
            FileName = "";
        }

        return FileName;
    }

    protected void btnAddAttachment_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidate())
        {
            string FileName = FileUpload();
            if (FileName.Length > 0)
            {
                blBugSystem objblBugSystem = new blBugSystem();
                objblBugSystem.AddAttachmentToTask(int.Parse(ViewState["TaskID"].ToString()), inpAttachName.Text, FileName, Session["UserNameBugs"].ToString());
                ClearFields();
                GetData();
            }
            else
            {
                lblMessage.Text = "הראה תקלה בצירוף מסמך .אנא נסה שוב";
                divMessage.Visible = true;
            }
        }
    }
    private void ClearFields()
    {
        inpAttachName.Text = "";
    }
    protected void inpAttachmentTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpAttachName.Text = "";
        foreach (GridViewRow myRow in grdAttachments.Rows)
        {
            if (!grdAttachments.DataKeys[myRow.RowIndex].Values[2].ToString().ToLower().Equals(Session["UserNameBugs"].ToString().ToLower()))
                myRow.Cells[3].Text = "";
        }
    }
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        int AttachmentID = int.Parse(grdAttachments.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        blBugSystem objblBugSystem = new blBugSystem();
        objblBugSystem.DeleteAttachmentFromTask(AttachmentID);
        GetData();
    }
    public void SetNewTaskID()
    {

        ViewState["TaskID"] = _TaskID;
        ViewState["SortOrder"] = "CreateDate desc";
        GetData();
    }
    public void SetActiveToControls(bool isActive)
    {
        inpAttachName.Enabled = isActive;
        btnAddAttachment.Enabled = isActive;
        uldAttachment.Enabled = isActive;
        if (!isActive)
        {
            ViewState["TaskID"] = 0;
            ViewState["SortOrder"] = "CreateDate desc";
            GetData();
        }
    }
}