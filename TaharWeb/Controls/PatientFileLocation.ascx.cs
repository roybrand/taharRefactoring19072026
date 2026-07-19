using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class Controls_PatientFileLocation : System.Web.UI.UserControl
{
    private int HospitalCode;
   
    public event EventHandler OnbtnYesSaveClick;
    protected void Page_Load(object sender, EventArgs e)
    {
       
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNoFile.Attributes["style"] = "display:none;";
       
    }

    public void SetParams(long RequestID,long ParentRequiermentID,int FileType)
    {
        ViewState["RequestID"] = RequestID;
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["ParentRequirementID"] = ParentRequiermentID;
        ViewState["FileType"] = FileType;
        FormInit();
    }
    private void FormInit()
    {
      
        //HospitalCode = 120;
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        ViewState["Result"] = tblResult;

       // GetFileTypes();

    }
    //private void GetFileTypes()
    //{
    //    blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
    //    BindDataUtils.BuildComboBoxWithOption(objblSysTablesGeneral.GetAllDataFromSingleTable("Tbl_WSFilesLocationSugFile").Tables[0], inpFileTypes, "FileType", "FileTypeDesc", "FileTypeDesc", "", "הכל");
      
    //}
    protected void GetArchive()
    {
        DataTable tblResult = (DataTable)ViewState["Result"];
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = new dsPatientFileLocation.FileLocationsForOrderDataTable();
        ViewState["AchiveList"] = tblAchiveList;
        string OtherArchives = "";
        if (tblResult.Rows.Count > 0)
        {
            ATDPatientFileLocation objATDPatientFileLocation = new ATDPatientFileLocation(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            string WrongAnswer;
            DataTable tblLocations = objATDPatientFileLocation.GetPatientFileLocation(tblResult.Rows[0], int.Parse(ViewState["Mosad"].ToString()), 0, 0, out OtherArchives, int.Parse(ViewState["FileType"].ToString()), out WrongAnswer);
            ViewState["LocationList"] = tblLocations;
            if (WrongAnswer.Length > 0)
            {
                lblMessage.Text = WrongAnswer;
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            }
            else
            {
                SetDataOnGrid();
                if (OtherArchives.Length > 0) // has other archives
                {
                    lblOtherArchives.Text = "קיימים ארכיונים נוספים: " + OtherArchives;
                }
            }
            
           
        }
      
    }
    private void SetDataOnGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["LocationList"]);
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count == 0)
        {
            trNoRowsMesage.Visible = true;
            tdGrid.Attributes["style"] = "border:2px solid darkblue;height:130px";
        }
        else
        { 
            trNoRowsMesage.Visible = false;
            tdGrid.Attributes["style"] = "border:2px solid darkblue;height:160px";
        }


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
  
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetArchive();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
        DataTable tblLocations = (DataTable)ViewState["LocationList"];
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

            if (tblAchiveList.Select("ArchiveCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString() +
                                       " and FileType=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString() +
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

        ATDPatientFileOrder objOrder = new ATDPatientFileOrder(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        string [] UnitsList;
        string Units="";
        foreach (GridViewRow MyRow in grdSubRequirements.Rows)
        {
            CheckBox chkTemp = (CheckBox)MyRow.FindControl("chkSign");
            if (chkTemp.Checked)  // belong to archive
            {
                Units += Units.Length == 0 ? grdSubRequirements.DataKeys[MyRow.RowIndex].Values[3].ToString() : "," + grdSubRequirements.DataKeys[MyRow.RowIndex].Values[3].ToString();
            }
           
        }
        if (Units.Length > 0)
            UnitsList = Units.Split(',');
        else
            UnitsList=new string []{} ;
        objOrder.SendPatientFilesOrder(((DataTable)ViewState["Result"]).Rows[0], int.Parse(ViewState["Mosad"].ToString()), tblAchiveList, UnitsList, Session["UserFullName"].ToString());
        string ArchiveXML = "<Archives>";
        foreach (DataRow myRow in tblAchiveList.Rows)
        {
            ArchiveXML += "<Archive ArchiveCode='" + myRow["ArchiveCode"].ToString() + "' SiteCode='" + myRow["SiteCode"].ToString() + "' Mosad='" + ViewState["Mosad"].ToString() + "' />";
        }
        ArchiveXML += "</Archives>";
        objCreate.UpdateRequirementSonsForArchive(long.Parse(ViewState["ParentRequirementID"].ToString()), ArchiveXML, Session["UserName"].ToString());


        if (OnbtnYesSaveClick != null)
        {
            OnbtnYesSaveClick(sender, e);

        }                                                                                                

   }
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNoFile.Attributes["style"] = "display:none";
        dsPatientFileLocation.FileLocationsForOrderDataTable tblAchiveList = (dsPatientFileLocation.FileLocationsForOrderDataTable)ViewState["AchiveList"];
        bool isRowsChecked = false;
        foreach (GridViewRow MyRow in grdSubRequirements.Rows)
        {
            CheckBox chkTemp = (CheckBox)MyRow.FindControl("chkSign");
            if (chkTemp.Checked)  // belong to archive
            {
                isRowsChecked = true;
                break;
            }

        }
        if (tblAchiveList.Rows.Count > 0 && isRowsChecked)
        {
            divYesNoFile.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        else
        {
            lblMessage.Text = "לשליחת הזמנה יש לסמן שורה אחת לפחות";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        }

    }

    private void GetSonRequirements(int ArchiveRowIndex)
    {
        blRequirements objRequirements = new blRequirements();

        DataView vResult = new DataView(objRequirements.GetSonsForArchiveList(long.Parse(ViewState["ParentRequirementID"].ToString())).Tables[0]);
        vResult.Sort = "RequirementNumber";
        vResult.RowFilter = "(MosadArchive=" + ViewState["Mosad"].ToString() + " and ArchiveCode=" + grdResult.DataKeys[ArchiveRowIndex].Values[1].ToString() + " and SiteCode=" + grdResult.DataKeys[ArchiveRowIndex].Values[2].ToString() + ") or MosadArchive=0";
        grdSubRequirements.DataSource = vResult;
        grdSubRequirements.DataBind();
        foreach (GridViewRow MyRow in grdSubRequirements.Rows)
        {
            if (!grdSubRequirements.DataKeys[MyRow.RowIndex].Values[2].ToString().Equals("0"))  // belong to archive
            {
                CheckBox tmpChk = (CheckBox)MyRow.FindControl("chkSign");
                tmpChk.Checked = true;
            }
            CheckBox chkTempRow = (CheckBox)MyRow.FindControl("chkSign");
            if(!chkTempRow.Checked)
                chkTempRow.Checked = chkisAllReqChecked.Checked;
        }

    }
    protected void lnkbArchiveCode_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow myRow = (GridViewRow)tmpLink.Parent.Parent;
        ViewState["CurrentArchiveRowIndex"] = myRow.RowIndex;
        GetSonRequirements(myRow.RowIndex);
        grdResult.SelectedIndex = myRow.RowIndex;
    }
    protected void chkSign_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow myRow = (GridViewRow)tmpCheck.Parent.Parent;
        long RequirementSonID =long.Parse(grdSubRequirements.DataKeys[myRow.RowIndex].Values[0].ToString());
        blRequirements objRequirements = new blRequirements();
        if (tmpCheck.Checked)
        { 
            int CurrentRowIndex=int.Parse(ViewState["CurrentArchiveRowIndex"].ToString());
            int ArchiveCode,SiteCode ;
            int.TryParse(grdResult.DataKeys[CurrentRowIndex].Values[1].ToString(), out ArchiveCode);
            int.TryParse(grdResult.DataKeys[CurrentRowIndex].Values[2].ToString(), out SiteCode);
            objRequirements.AddRequirementToArchive(RequirementSonID, ArchiveCode, SiteCode, int.Parse(ViewState["Mosad"].ToString()));
        }
        else
        {
            objRequirements.RemoveRequirementFromArchive(RequirementSonID);
        }

    }
    private void CheckAllRows()
    {
        int CurrentRowIndex = int.Parse(ViewState["CurrentArchiveRowIndex"].ToString());
        blRequirements objRequirements = new blRequirements();
        int ArchiveCode, SiteCode;
        int.TryParse(grdResult.DataKeys[CurrentRowIndex].Values[1].ToString(), out ArchiveCode);
        int.TryParse(grdResult.DataKeys[CurrentRowIndex].Values[2].ToString(), out SiteCode);
        foreach (GridViewRow ReqRow in grdSubRequirements.Rows)
        {
            long RequirementSonID = long.Parse(grdSubRequirements.DataKeys[ReqRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)ReqRow.FindControl("chkSign");
            chkTemp.Checked = chkisAllReqChecked.Checked;
        }

    }
    protected void chkisAllReqChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckAllRows();
    }
  
}
