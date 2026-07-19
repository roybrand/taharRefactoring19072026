using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;


public partial class MainSite_PatientFileLocation : System.Web.UI.Page
{
    private int HospitalCode;
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
        if (!IsPostBack)
        {
            FormInit();
        }
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 15, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        //HospitalCode = 120;
        if (Utils.isInteger(Request["RequestID"]))
        {
            ViewState["RequestID"] = Request["RequestID"];
            ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];



            ViewState["Result"] = tblResult;
         
            GetFileTypes();
            if (tblResult.Rows.Count > 0)
            {
                inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
                inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
                ViewState["PatientData"] = tblResult;
                GetArchive();
            }
           
        }

    }
    private void GetFileTypes()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_WSFilesLocationSugFile").Tables[0], inpFileTypes, "FileType", "FileTypeDesc", "FileTypeDesc", "", "הכל");
        BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetArchives(int.Parse(ViewState["Mosad"].ToString())).Tables[0], inpArchive, "SiteCode", "SiteName", "SiteName", "", "הכל");
    }
    protected void GetArchive()
    {
        DataTable tblResult = (DataTable)ViewState["Result"];
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = new dsPatientFileLocation.FileLocationsForOrderDataTable();
        ViewState["AchiveList"] = tblAchiveList;
        //if (tblResult.Rows.Count > 0)
        //{
        //    ATDPatientFileLocation objATDPatientFileLocation = new ATDPatientFileLocation(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        //    DataTable tblLocations = objATDPatientFileLocation.GetPatientFileLocation(tblResult.Rows[0], int.Parse(ViewState["Mosad"].ToString()), int.Parse(inpFileTypes.SelectedValue), int.Parse(inpArchive.SelectedValue));
        //    ViewState["LocationList"] = tblLocations;
        //    SetDataOnGrid();
           
        //}
    }
    private void SetDataOnGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["LocationList"]);
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        trNoRowsMesage.Visible = grdResult.Rows.Count == 0;

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTmp.Checked = bool.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
       
        GetArchive();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpArchive.SelectedIndex = 0;
        inpFileTypes.SelectedIndex = 0;
        GetArchive();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetArchive();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
       DataTable tblLocations=  (DataTable)ViewState["LocationList"];
        tblAchiveList.Clear();

        foreach (DataRow myRow in tblLocations.Rows)
        {
            if (chkAll.Checked)
            {
                dsPatientFileLocation.FileLocationsForOrderRow myFileRow = tblAchiveList.NewFileLocationsForOrderRow();
                myFileRow.ArchiveCode = int.Parse(myRow["ArchiveCode"].ToString());
                myFileRow.FileType = int.Parse(myRow["FileType"].ToString());
                myFileRow.SiteCode = int.Parse(myRow["SiteCode"].ToString());
                tblAchiveList.Rows.Add(myFileRow);
                myRow["isChecked"] = true;
            }
            else
            {
                myRow["isChecked"] = false;
            }
        }
        ViewState["AchiveList"] = tblAchiveList;
        ViewState["LocationList"] = tblLocations;
        SetDataOnGrid();
        CheckBox tmpAllCheck = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        tmpAllCheck.Checked = chkAll.Checked;
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        DataTable tblLocations = (DataTable)ViewState["LocationList"];
        if (!tmpCheck.Checked)
        {
            for (int i = 0; i < tblAchiveList.Rows.Count; i++)
            {
                if (int.Parse(tblAchiveList.Rows[i]["ArchiveCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString())
                    && int.Parse(tblAchiveList.Rows[i]["FileType"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString())
                    && int.Parse(tblAchiveList.Rows[i]["SiteCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()))
                {
                    tblAchiveList.Rows[i].Delete();
                    break;
                }
            }
            foreach (DataRow myRow in tblLocations.Rows)
            {
                if (int.Parse(myRow["ArchiveCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString())
                    && int.Parse(myRow["FileType"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString())
                    && int.Parse(myRow["SiteCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()))
                {
                    myRow["isChecked"] = false;
                    break;
                }
            }
        }
        else
        {

            if (tblAchiveList.Select("ArchiveCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString()+
                                       " and FileType=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()+
                                       " and SiteCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()).Length == 0)
            {
                dsPatientFileLocation.FileLocationsForOrderRow myFileRow = tblAchiveList.NewFileLocationsForOrderRow();
                myFileRow.ArchiveCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
                myFileRow.FileType = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
                myFileRow.SiteCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                
                tblAchiveList.Rows.Add(myFileRow);

                foreach (DataRow myRow in tblLocations.Rows)
                {
                    if (int.Parse(myRow["ArchiveCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString())
                    && int.Parse(myRow["FileType"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString())
                    && int.Parse(myRow["SiteCode"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()))
                    {
                        myRow["isChecked"] = true;
                        break;
                    }
                }
            }
        }

        ViewState["AchiveList"] = tblAchiveList;
        ViewState["LocationList"] = tblLocations;
        SetDataOnGrid();
       
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
        blRequirements objCreate = new blRequirements();
        // not in use for send orders only without creating requirements
        //int [] RequirementList= objCreate.CreateRequirementsFromFileLOcations(long.Parse(ViewState["RequestID"].ToString()), tblAchiveList, Session["UserName"].ToString(),int.Parse(ViewState["Mosad"].ToString()));
        //if (RequirementList.Length > 0)
        //{
        //    for (int i = 0; i < RequirementList.Length; i++)
        //    {
        //        tblAchiveList.Rows[i]["RequirementID"] = RequirementList[i];
        //    }
        ATDPatientFileOrder objOrder = new ATDPatientFileOrder(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

            //objOrder.SendPatientFilesOrder(((DataTable)ViewState["PatientData"]).Rows[0], int.Parse(ViewState["Mosad"].ToString()), tblAchiveList);
        //}
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none";
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
        if (tblAchiveList.Rows.Count > 0)
        {
            divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        else
        {
            lblMessage.Text = "לשליחת הזמנה יש לסמן שורה אחת לפחות";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        }

    }
}
