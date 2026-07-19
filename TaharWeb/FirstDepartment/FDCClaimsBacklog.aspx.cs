using BLLibrary;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

public partial class FirstDepartment_FDCClaimsBacklog : System.Web.UI.Page
{

    public string UploadSucceedMessage = "";
    public string ShowFileUploadSection = "hidden";
    public string CurrentDocumentSelected = "";
    string path = ConfigurationManager.AppSettings["FDPDFForms"];
    DataTable res = new DataTable();
    public bool ClaimUserLoggedin = false;
    public string SelectedGroup = "";
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
        {
            Response.Write("<script type='text/javascript'> parent.parent.GB_hide(); parent.parent.location.reload();</script>");
            Response.Flush();
            Response.End();
        }
        
    }
    protected bool CheckIfUserPartOfAdmin(string Allgroups)
    {
        string[] GroupsPermissionArray = Allgroups.Split(',');
        bool result = false;
        foreach(var singlegroup in GroupsPermissionArray)
        {
            string Strsinglegroup = singlegroup.Replace("'", "");
            if (Strsinglegroup == SelectedGroup)
            {
                result=true;
                break;
            }
        }
        return result;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       //ileUpload1.UploadedComplete += FileUpload1_UploadedComplete;
        SessionCheck();

        SelectedGroup = ConfigurationManager.AppSettings["SelectedGroup"].ToString();
        ClaimUserLoggedin = CheckIfUserPartOfAdmin(Session["UserRightsList"].ToString());

        UploadSucceedMessage = "";
        if (!Page.IsPostBack)
        {
          
            Upload.Visible = ClaimUserLoggedin;
            FileUploadSection.Visible = ClaimUserLoggedin;
            FileUpload1.Enabled = false;
            OldClaims.Enabled = true;
            FileNameToSave.Enabled = true;
           

            blFDClaimsManage bl = new blFDClaimsManage();
            res = bl.GetAlltypesOfClaims();
            gvClaimsListBacklog.DataSource = res;
            gvClaimsListBacklog.DataBind();
            
            gvClaimsListBacklog.Columns[9].Visible = ClaimUserLoggedin;
            gvClaimsListBacklog.Columns[10].Visible = ClaimUserLoggedin;


            DataTable ResOld = new DataTable();
            ResOld = bl.GetOldClaimsFileList();
            DataRow newRow = ResOld.NewRow();
            newRow["BLClaimCode"] = "-1";
            newRow["FormTypeDesc"] = "בחר סוג מסמך קיים ";
            // Add the new row to the DataTable
            ResOld.Rows.Add(newRow);

            // Bind the DataTable to the DropDownList
            OldClaims.DataSource = ResOld;
            OldClaims.DataTextField = "FormTypeDesc";
            OldClaims.DataValueField = "BLClaimCode";
            OldClaims.SelectedValue = "-1";
            OldClaims.DataBind();


           
            
          


        }

    }
    protected void FileNameToSave_TextChanged(object sender, EventArgs e)
    {
        if (FileNameToSave.Text != "")
        {
            OldClaims.Enabled = false;
            FileUpload1.Enabled = true;
        }
        else
        {
            OldClaims.Enabled = true;
            
        }
    }
    protected void OldClaims_SelectedIndexChanged(object sender,EventArgs e)
    {
        if (OldClaims.SelectedValue.ToString()=="-1")
        {
            FileNameToSave.Enabled = true;
            UploadSucceedMessage = "";
            FileUpload1.Enabled = false;
        }
        else
        {
           // UploadSucceedMessage = "<div  style='color:red;' >" + "לפני בחירת הקובץ יש לדאוג ששם הקובץ הישן שניבחר יהיה  " + OldClaims.SelectedValue.ToString().Split('+')[0] + ".pdf" + "</div>";
            CurrentDocumentSelected = OldClaims.SelectedValue.ToString();
            FileNameToSave.Enabled = false;
            FileUpload1.Enabled = true;

            DataTable res = new DataTable();

            blFDClaimsManage bl = new blFDClaimsManage();
            int formtype = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[0]);
            int BLClaimCode = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[1]);
            
            

        }
        
        
    }

    //public void btnShowUPloadSection_Click(object sender, System.EventArgs e)
    //{
    //    if (FileUploadSection.Visible)
    //    {
    //        FileUploadSection.Visible = false;
    //    }
    //    else
    //    {
    //        FileUploadSection.Visible = true;
    //    }
    //}

    public void btnPreviousDoc_Click(object sender, System.EventArgs e)
    {
        blFDClaimsManage bl = new blFDClaimsManage();
        int formtype = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[0]);
        int BLClaimCode = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[1]);
        bool res = false;
        if (File.Exists(path + formtype.ToString() + ".pdf"))
        {
            File.Delete(path + formtype.ToString() + ".pdf");
            File.Move(path + formtype.ToString() + "_Previous.pdf",path + formtype.ToString() + ".pdf");
            res = bl.SwitchToPreviousForm(formtype, BLClaimCode);
            if (res)
            {
                UploadSucceedMessage = "<div  style='color:blue;' >" + "קובץ הוחלף בהצלחה" + "</div>";
               
            }
            else
            {
                UploadSucceedMessage = "";
            }

        }



            

    }
    public string sortDirection
    {
        get
        {
            return ViewState["sortDirection"] == null ? "ASC" : ViewState["sortDirection"].ToString();
        }
        set
        {
            ViewState["sortDirection"] = value;
        }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        //  You can cache the DataTable for improving performance
        blFDClaimsManage bl = new blFDClaimsManage();
        DataView dv = new DataView(bl.GetAlltypesOfClaims());
        if (sortDirection == "Ascending")
        {
            dv.Sort = sortExpression + " " + "ASC";
        }
        else
        {
            dv.Sort = sortExpression + " " + "DESC";
        }
        gvClaimsListBacklog.DataSource = dv;
       
        gvClaimsListBacklog.DataBind();
    }
    protected void gvClaimsListBacklog_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortExpression = "";
        if (sortDirection == e.SortDirection.ToString())
        {
            sortDirection = "Descending";
             sortExpression = e.SortExpression.ToString();
            SortGridView(sortExpression, sortDirection.ToString());
        }
        else
        {
            sortDirection = "Ascending";
            sortExpression = e.SortExpression.ToString();
            SortGridView(sortExpression, sortDirection.ToString());
        }



    }




    public void btnUpload_Click(object sender, System.EventArgs e)
    {

        //CurrentDocumentSelected

        if (FileUpload1.HasFile)
        {
            HttpPostedFile uploadedFile = FileUpload1.PostedFile;
            string fileType = uploadedFile.ContentType;

            if (fileType != "application/pdf")
            {
                // Display an error message to the user
                UploadSucceedMessage = "<div  style='color:red;' >" + " יש לטעון רק קבצי  PDF" + "</div>";
                return;
            }
            else { UploadSucceedMessage = ""; }

            // The uploaded file is a PDF
            // Process the file as required
        }








        string filename = FileUpload1.FileName.ToString();
        blFDClaimsManage bl = new blFDClaimsManage();
        if (FileNameToSave.Text == "")
        {

            int formtype = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[0]);
            int BLClaimCode = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[1]);
            if (FileUpload1.HasFile)
            {
                string fileName = Path.GetFileName(FileUpload1.FileName);
                string newFileName = formtype.ToString() + ".pdf"; // Set your desired new file name here
                string filePath = path + newFileName;
                bool res = false;

                ///if file already exist with same name change it to _Previous
                if (File.Exists(filePath))
                {

                    if (File.Exists(path + formtype.ToString() + "_Previous.pdf"))
                    {
                        File.Delete(path + formtype.ToString() + "_Previous.pdf");
                        File.Move(filePath, path + formtype.ToString() + "_Previous.pdf");//change the old file name to new name with 1_previous
                        FileUpload1.PostedFile.SaveAs(filePath);//save the new file for example 1.pdf
                       //int BLClaimCode = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[1]);
                        res = bl.UpdateCurrentDoc(filename, formtype.ToString() + "_Previous.pdf", formtype, BLClaimCode, Session["UserName"].ToString());
                    }
                    else
                    {
                        File.Move(filePath, path + formtype.ToString() + "_Previous.pdf");//change the old file name to new name with 1_previous
                        FileUpload1.PostedFile.SaveAs(filePath);//save the new file for example 1.pdf
                        //int BLClaimCode = Convert.ToInt32(OldClaims.SelectedValue.ToString().Split('+')[1]);
                        res = bl.UpdateCurrentDoc(filename, formtype.ToString() + "_Previous.pdf", formtype, BLClaimCode,Session["UserName"].ToString());

                    }
                    if (res)
                    {
                        UploadSucceedMessage = "<div  style='color:blue;' >" + "קובץ נטען בהצלחה" + "</div>";


                       



                    }


                }








            }
            Response.Redirect("~/FirstDepartment/FDCClaimsBackLog.aspx");

        }
        else
        {
            path = path + filename;
            if (File.Exists(path))
            {
                File.Delete(path);
                FileUpload1.PostedFile.SaveAs(path);
            }
            else
            {
                FileUpload1.PostedFile.SaveAs(path);
            }
               
            bool res = bl.AddFileClaim(FileNameToSave.Text, Session["UserName"].ToString(), filename);
            Response.Redirect("~/FirstDepartment/FDCClaimsBackLog.aspx");
        }
    }

    protected void gvClaimsListBacklog_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            System.Web.UI.WebControls.Button deleteButton = e.Row.FindControl("DeleteButton") as System.Web.UI.WebControls.Button;
            string FormClaimTYpe = DataBinder.Eval(e.Row.DataItem, "FormClaimTYpe").ToString();
            if (FormClaimTYpe == "2")
            {
                deleteButton.Visible = false;
            }
            else
            {
                deleteButton.Visible = true;
            }


            System.Web.UI.WebControls.Button PreviousButton = e.Row.FindControl("PreviousButton") as System.Web.UI.WebControls.Button;
            string BLClaimCode=DataBinder.Eval(e.Row.DataItem, "BlClameCode").ToString();
            string FormType= DataBinder.Eval(e.Row.DataItem, "FormType").ToString();
            string PreviousForm = DataBinder.Eval(e.Row.DataItem, "PreviousForm").ToString();
            
            if (BLClaimCode!=string.Empty && FormType!= string.Empty && PreviousForm!=string.Empty)
            {
                PreviousButton.Visible = true;
            }
            else
            {
                PreviousButton.Visible = false;
            }

        }


    }


    protected void Download_Command(object sender, CommandEventArgs e)
    {

        //DateTime currentDate = DateTime.Now;
        //long dateNumber = Convert.ToInt64(currentDate.ToString("yyyyMMddHHmmss"));

        //string strJS = "<script type='text/javascript'>window.open('http://mkwebt118/TaharwebDev/FDPDFForms/" + e.CommandArgument.ToString()+".pdf?v=" + dateNumber + ", '_blank');</script>";
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "strJSAlert", strJS);

        string[] args = e.CommandArgument.ToString().Split('+');
        string formtype = args[0];
        string FormPath = args[1];
        string FormClaimType = args[2];
        string strJS = "";
        if (FormClaimType == "1")
        {
            strJS = ("<script type='text/javascript'>window.open('http://mkwebt118/TaharwebDev/FDPDFForms/" + FormPath + "','_blank');</script>");
            Page.ClientScript.RegisterStartupScript(this.GetType(), "strJSAlert", strJS);
        }
        else
        {

            strJS = ("<script type='text/javascript'>window.open('http://mkwebt118/TaharwebDev/FDPDFForms/" + formtype.ToString() + ".pdf" + "','_blank');</script>");
            Page.ClientScript.RegisterStartupScript(this.GetType(), "strJSAlert", strJS);
            // Set the content type
        }



        //string contentType = "application/octet-stream";


        //Response.Clear();
        //Response.ContentType = contentType;
        //Response.AddHeader("Content-Disposition", "attachment; filename=" + e.CommandArgument.ToString());
        //string FileToDownloadPath = @"\\MKWEBT118\FDPDFForms\" + e.CommandArgument.ToString();
        //Response.WriteFile(FileToDownloadPath);
        //Response.End();


        //Response.Clear();
        //// Specify the path of the PDF file to display
        //string filePath = @"\\MKWEBT118\FDPDFForms\" + e.CommandArgument.ToString();

        //// Set the content type of the response to PDF
        //Response.ContentType = "application/pdf";

        //// Set the content disposition to inline so the PDF opens in the browser
        //Response.AddHeader("content-disposition", "inline;filename=" + filePath);

        //// Write the PDF file to the response output stream
        //Response.TransmitFile(filePath);

        //// End the response to prevent any other content from being added
        //Response.End();



    }


    
    protected void Previous_Command(object sender, CommandEventArgs e)
    {
        string[] args = e.CommandArgument.ToString().Split('+');
        int formtype = Convert.ToInt32(args[0]);
        int BLClaimCode = Convert.ToInt32(args[1]);
        bool res = false;
        blFDClaimsManage bl = new blFDClaimsManage();
        if (File.Exists(path + formtype.ToString() + ".pdf"))
        {
            File.Delete(path + formtype.ToString() + ".pdf");
            File.Move(path + formtype.ToString() + "_Previous.pdf", path + formtype.ToString() + ".pdf");
            res = bl.SwitchToPreviousForm(formtype, BLClaimCode);
            if (res)
            {
                Response.Redirect("~/FirstDepartment/FDCClaimsBackLog.aspx");
            }

        }

    }
    protected void Delete_Command(object sender, CommandEventArgs e)
    {
        int Id = Convert.ToInt32(e.CommandArgument);
        blFDClaimsManage bl = new blFDClaimsManage();
        bool res = bl.DeleteClaimByID(Id);
        DataTable resDT = new DataTable();

      
        resDT = bl.GetAlltypesOfClaims();
        gvClaimsListBacklog.DataSource = resDT;
        gvClaimsListBacklog.DataBind();

    }
    

    protected void gvClaimsListBacklog_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvClaimsListBacklog.PageIndex = e.NewPageIndex;
        // int i = e.GetHashCode();
    }
}