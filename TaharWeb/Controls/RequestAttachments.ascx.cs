using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.IO;
using System.Data;
using System.Configuration;
using System.Web.Util;

public class FileAttachmentProps
{
    public string RequesterSimuhin { get; set; }
    public int  RequesterCode { get; set; }
    public int AttachmentType { get; set; }
}



public partial class Controls_RequestAttachments : System.Web.UI.UserControl
{
    private long _RequestID;
    private string RequesterGroup = "";
    private string Tznumber = "";
    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(Request.QueryString["RequesterGroup"]))
        {
            RequesterGroup = Request.QueryString["RequesterGroup"];
        }
        if (!String.IsNullOrEmpty(Request.QueryString["Tznumber"]))
        {
            Tznumber = Request.QueryString["Tznumber"];
        }
        divMessage.Visible = false;
        if (!IsPostBack)
        {
            FormInit();
            GetAttachmentTypes();
        }
    }
    private void GetAttachmentTypes()
    { 
        blSysTablesRequests objblSysTablesRequests=new blSysTablesRequests();
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesRequests.GetAttachmentTypes().Tables[0], inpAttachmentTypes, "AttachmentType", "AttachTypeDesc", "AttachTypeDesc", "", "אחר");
    }
    private void FormInit()
    {
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        if (_RequestID > 0)
        {
            ViewState["RequestID"] = _RequestID;
            ViewState["SortOrder"] = "CreateDate desc";
            
            GetData();
        }
    }
    private void GetData()
    {
        string encodedBaseUrl;
        string encodedFilePath;
        string fullFilePath;
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataView vResult = new DataView(objblSysTablesRequests.GetAttachmentsForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdAttachments.DataSource = vResult;
        grdAttachments.DataBind();
        string fileNamefromDB;
        string DirPath = ConfigurationManager.AppSettings["RequestAttachmentsDir"] + "Mosad" + ViewState["GeneralMosad"].ToString();
        foreach (GridViewRow myRow in grdAttachments.Rows)
        {
            if (!grdAttachments.DataKeys[myRow.RowIndex].Values[2].ToString().ToLower().Equals(Session["UserName"].ToString().ToLower()))
            myRow.Cells[3].Text = "";
            HyperLink tmpLink = (HyperLink)myRow.FindControl("lnkAttachment");
            if(tmpLink!=null)
            if (grdAttachments.DataKeys[myRow.RowIndex].Values["OT_GUID"].ToString().Trim().Length > 0)
            {
                tmpLink.NavigateUrl = "../MainSite/ViewDocFileFromOT.ashx?Table=3&FileName=" + grdAttachments.DataKeys[myRow.RowIndex].Values["FileName"].ToString() + "&OT_GUID=" + grdAttachments.DataKeys[myRow.RowIndex].Values["OT_GUID"].ToString();
            }
            else
            {
                    fileNamefromDB = grdAttachments.DataKeys[myRow.RowIndex].Values[1].ToString();
                    string environmentPath = GetBaseDirectoryByEnvironment(RequesterGroup);
                    
                    fullFilePath = environmentPath;
                    if(!fileNamefromDB.StartsWith("\\"))
                    {
                        fullFilePath += "\\" + fileNamefromDB;

                    }
                    else
                        fullFilePath = environmentPath + fileNamefromDB;
                    if (!File.Exists(fullFilePath))
                    {
                        encodedBaseUrl = HttpUtility.UrlEncode(DirPath, System.Text.Encoding.UTF8);
                        encodedFilePath = HttpUtility.UrlEncode(fileNamefromDB, System.Text.Encoding.UTF8);
                        tmpLink.NavigateUrl = "../MainSite/ShowManualFile.ashx?Baseurl=" + encodedBaseUrl + "&filePath=" + encodedFilePath;

                    }
                    else
                    {
                        encodedBaseUrl = HttpUtility.UrlEncode(environmentPath, System.Text.Encoding.UTF8);
                        encodedFilePath = HttpUtility.UrlEncode(fileNamefromDB, System.Text.Encoding.UTF8);
                        tmpLink.NavigateUrl = "../MainSite/ShowManualFile.ashx?Baseurl=" + encodedBaseUrl + "&filePath=" + encodedFilePath;

                    }

                }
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
        if (inpAttachmentTypes.SelectedIndex == 0 && inpAttachName.Text.Trim().Length == 0)
        {
            lblMessage.Text = "אם לא נבחר סוג מסמך יש להזין תאור ידני";
        }
        if (uldAttachment.PostedFile==null)
        {
            lblMessage.Text +=lblMessage.Text.Length>0?"<br>":"";
            lblMessage.Text+="אנא בחר/י מסמך לצירוף";
        }
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Visible = true;
            return false;
        }

        return true;
    }

        private string BuildYearMonthDayDirectory(string basePath)
        {
            string yearMonth = DateTime.Now.ToString("yyyyMM");
            string day = DateTime.Now.ToString("yyyyMMdd");
            string daySuffix = day + "-1";

            string yearMonthPath = Path.Combine(basePath, yearMonth);
            string finalPath = Path.Combine(yearMonthPath, daySuffix);

            // Ensure directories exist
            if(!Directory.Exists(yearMonthPath))
            {
                Directory.CreateDirectory(yearMonthPath);
            }

            if (!Directory.Exists(finalPath))
            {
                Directory.CreateDirectory(finalPath);
            }

            return finalPath;
        }

        private bool VerifyAttachmentType(string requestId)
        {
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests(); 
            DataTable tblResult = objblSysTablesRequests.VerifyAttachmenttype(long.Parse(requestId)).Tables[0]; 
            // Check if any value in tblResult equals 13, 14, or 15
            foreach (DataRow row in tblResult.Rows) 
            { if (row[0] != DBNull.Value) 
                { int attachmentType = Convert.ToInt32(row[0]); 
                    if (attachmentType == 13 || attachmentType == 14 || attachmentType == 15) 
                    { return true;  }
                } 
            } return false; 
        }
    private string SeperateUploadLogicAttachmentsFile(string RequesterGroup, string Requestid, string Tznumber)
    {
        string environmentPath = GetBaseDirectoryByEnvironment(RequesterGroup);
        if (string.IsNullOrEmpty(environmentPath))
        {
            return "";
        }

        try
        {
            // Example check on attachment type
            if (RequesterGroup == "4" && !VerifyAttachmentType(ViewState["RequestID"].ToString()))
            {
                return "";
            }

            // Example: build or create the day folder
            string targetDir = BuildYearMonthDayDirectory(environmentPath);

            // Original file info
            string originalFileName = Path.GetFileNameWithoutExtension(uldAttachment.FileName);
            string extension = Path.GetExtension(uldAttachment.FileName);

            // Hard-coded values
            string ConstName = "morInstMedDoc";
            string Currentyear = DateTime.Now.Year.ToString();
            string Demandnumber = "0";

            // Format date/time as you like; e.g. just hours-minutes-seconds
            string Day_Hour_minute_seconds = DateTime.Now.ToString("ddMMyyyyHHmmss");

            // Get additional info from DB
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            DataSet tblResult = objblSysTablesRequests.GetFileProps(long.Parse(Requestid));

            // Make sure the dataset actually has rows
            if (tblResult == null || tblResult.Tables.Count == 0 || tblResult.Tables[0].Rows.Count == 0)
            {
                // Handle no-data scenario
                return "";
            }

            // Use string.Format with the correct number of placeholders
            // We have 11 parameters => placeholders {0} through {10}
            string newFileName = string.Format(
                "{0}_{1}_{2}_{3}_{4}_{5}_{6}_{7}_{8}_{9}{10}",
                ConstName,
                tblResult.Tables[0].Rows[0]["RequestNumber"], 
                Currentyear,
                Tznumber,
                RequesterGroup,
                tblResult.Tables[0].Rows[0]["RequesterCode"],
                tblResult.Tables[0].Rows[0]["RequesterSimuhin"],
                Demandnumber,
                inpAttachmentTypes.SelectedValue,
                Day_Hour_minute_seconds,
                extension // no underscore here if you want ".pdf" etc. appended directly
            );

            // Save the file
            string filePath = Path.Combine(targetDir, newFileName);
            uldAttachment.SaveAs(filePath);

            // Return only the relative path
            return filePath.Replace(environmentPath, "").TrimStart('\\');
        }
        catch (Exception ex)
        {
            // Log exception as needed
            return "";
        }
    }
    private string GetBaseDirectoryByEnvironment(string RequesterGroup)
    {
        string basePath = "";   
        int requesterGroupCode;
        //string environment = GetEnvironment(); // Test or Production
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        bool success = int.TryParse(RequesterGroup, out requesterGroupCode);
        if(success)
        {
            DataSet ds = objblSysTablesRequests.GetParamValueByRequesterGroup(requesterGroupCode);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                basePath = ds.Tables[0].Rows[0][0].ToString();
            if (basePath.EndsWith("\\"))
                basePath = basePath.TrimEnd('\\');
        }
     
        return basePath;
    }



    //private string GetBaseDirectoryByEnvironment(string RequesterGroup)
    //{

    //    string basePath = "";
    //    //string environment = GetEnvironment(); // Test or Production
    //    blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
    //    DataSet ds = objblSysTablesRequests.GetParamValueByRequesterGroup(int.Parse(RequesterGroup));
    //    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
    //        basePath = ds.Tables[0].Rows[0][0].ToString();
    //    if (basePath.EndsWith("\\"))
    //        basePath = basePath.TrimEnd('\\');
    //    return basePath;
    //}


    //private string FileUpload()
    //{
    //    if (RequesterGroup != "")
    //    {
    //        string UploadedfilePath = SeperateUploadLogicAttachmentsFile(RequesterGroup);
    //    }
    //    string FileName = "";
    //    string DirPath =ConfigurationManager.AppSettings["RequestAttachmentsDir"]+"Mosad"+ViewState["GeneralMosad"].ToString()+"\\Request"+ViewState["RequestID"].ToString();
    //    if (!Directory.Exists(DirPath))
    //        Directory.CreateDirectory(DirPath);

    //    FileName=DirPath+"\\"+uldAttachment.FileName;
    //    try
    //    {
    //        uldAttachment.SaveAs(FileName);
    //        FileName = "\\Request" + ViewState["RequestID"].ToString() + "\\" + uldAttachment.FileName;
    //    }
    //    catch
    //    {
    //        FileName = "";
    //    }

    //    return FileName;
    //}


    private string FileUpload()
    {
        string FileName = "";
        string UploadedfilePath = "";

      if(!string.IsNullOrEmpty(RequesterGroup)) // Check if RequesterGroup is not empty
      {
        UploadedfilePath = SeperateUploadLogicAttachmentsFile(RequesterGroup, ViewState["RequestID"].ToString(), Tznumber);
        if(!string.IsNullOrEmpty(UploadedfilePath))
        {
                return UploadedfilePath; // Return relative path directly if successful
        }
      }

        // Fall back to default directory logic if RequesterGroup is empty or upload failed
        string DirPath = ConfigurationManager.AppSettings["RequestAttachmentsDir"] +
                         "Mosad" + ViewState["GeneralMosad"].ToString() +
                         "\\Request" + ViewState["RequestID"].ToString();

      if(!Directory.Exists(DirPath))
        Directory.CreateDirectory(DirPath);

        FileName = Path.Combine(DirPath, uldAttachment.FileName);

        try
        {
            uldAttachment.SaveAs(FileName);
            // Return relative path for the default directory
            FileName = "\\Request" + ViewState["RequestID"].ToString() + "\\" + uldAttachment.FileName;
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
                blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
                DataTable tblResult = objblSysTablesRequests.AddAttachmentToRequest(long.Parse(ViewState["RequestID"].ToString()), inpAttachName.Text, int.Parse(inpAttachmentTypes.SelectedValue), FileName, Session["UserName"].ToString()).Tables[0];
                SendFileToOT(tblResult);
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
        inpAttachmentTypes.SelectedIndex = 0;
        inpAttachName.Text = "";
    }
    protected void inpAttachmentTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpAttachName.Text = "";
        foreach (GridViewRow myRow in grdAttachments.Rows)
        {
            if (!grdAttachments.DataKeys[myRow.RowIndex].Values[2].ToString().ToLower().Equals(Session["UserName"].ToString().ToLower()))
                myRow.Cells[3].Text = "";
        }
    }
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp=(LinkButton)sender;
        GridViewRow tmpRow=(GridViewRow)lnkTemp.Parent.Parent;
        long AttachmentID=long.Parse(grdAttachments.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        objblSysTablesRequests.DeleteAttachmentFromRequest(AttachmentID);
        GetData();
    }
    public void SetNewRequestID()
    {

        ViewState["RequestID"] = _RequestID;
        ViewState["SortOrder"] = "CreateDate desc";
        GetData();
    }
    private void SendFileToOT(DataTable tblResult)
    {
        if (tblResult.Rows.Count > 0)
        {
            OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
            long CurrentRow = 0;
            long.TryParse(tblResult.Rows[0]["NewDocID"].ToString(), out CurrentRow);
            objOT.RunOTProcess(CurrentRow, tblResult.Rows[0]["DocTableName"].ToString());
        }

    }
}   
