using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class Controls_MorServicesRequester : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblError.Text = "";
        divYesNo.Attributes["style"] = "display:none;";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
    }

    public void SetParams(long RequesterRowID)
    {
        if (RequesterRowID > 0)
        {
            ViewState["RequesterRowID"] = RequesterRowID;
            ViewState["Mosad"] = Session["UserMosad"].ToString();
            ViewState["CurrentTaarifRow"] = 0;
            tblServicesMain.Visible = true;
            FormInit();
        }
        else
            tblServicesMain.Visible = false;
    }
    private void FormInit()
    {
        grdMahozot.DataSource = null;
        grdMahozot.DataBind();
        grdServices.DataSource = null;
        grdServices.DataBind();
        grdServicesForRequester.DataSource = null;
        grdServicesForRequester.DataBind();

        dsMorServicesRequester.Tbl_SugMorServiceDataTable tblMorServices = new dsMorServicesRequester.Tbl_SugMorServiceDataTable();
        dsMorServicesRequester.Tbl_SugMorServices4RequesterMosadDataTable tblMorMahozot = new dsMorServicesRequester.Tbl_SugMorServices4RequesterMosadDataTable();
        ViewState["MorServices"] = tblMorServices;
        ViewState["MorMahozot"] = tblMorMahozot;
        btnAdd.Visible = false;
        inpCost.Enabled = false;
        inpValidSince.Enabled = false;
        btnValidSince.Enabled = false;
        GetServices();
       
    }
    private void GetServices()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        ViewState["ServicesList"] = objSysTables.GetMorServicesForRequester(long.Parse(ViewState["RequesterRowID"].ToString())).Tables[0];
        SetServicesDataOnGrid();
    }
    private void GetMahozot()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        ViewState["MahozotList"] = objSysTables.GetMorMahozotForRequester(long.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(ViewState["CurrentRowID"].ToString()), int.Parse(ViewState["Mosad"].ToString())).Tables[0];
        SetMahozotDataOnGrid();
    }
    private void GetRequesterTaarifim()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView tblTaarifim = new DataView(objSysTables.GetMorServicesTaarifimForRequester(long.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(ViewState["CurrentRowID"].ToString())).Tables[0]);
        grdServicesForRequester.DataSource = tblTaarifim;
        grdServicesForRequester.DataBind();
        foreach (GridViewRow myRow  in grdServicesForRequester.Rows)
        {
            if (grdServicesForRequester.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1"))
            {
                LinkButton tmpLink = (LinkButton)myRow.FindControl("lnkDelete");
                tmpLink.Visible = false;
            }
        }
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        
        if (!Utils.IsDecimal(inpCost.Text))
            lblError.Text = "יש להזין ערך נומרי לשדה עלות ";
        else
            if (inpValidSince.Text.Trim().Length == 0)
                lblError.Text = "יש להזין תאריך תוקף ";
            else
            {
                blSysTablesGeneral objSysTables = new blSysTablesGeneral();
                objSysTables.AddMorServicesCostForRequester(int.Parse(ViewState["CurrentRowID"].ToString()), long.Parse(ViewState["RequesterRowID"].ToString()), DateTime.Parse(inpValidSince.Text), Session["UserName"].ToString(), decimal.Parse(inpCost.Text));
                GetRequesterTaarifim();
                inpCost.Text = "";
                inpValidSince.Text = "";
            }

    }
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        ViewState["CurrentTaarifRow"] = grdServicesForRequester.DataKeys[tmpRow.RowIndex].Values[0].ToString();

        DataView vMahozot = new DataView((DataTable)ViewState["MahozotList"]);
        DataView vServicesCosts = new DataView((DataTable)ViewState["ServicesList"]);
        vMahozot.RowFilter = "isChecked=1";
        vServicesCosts.RowFilter = "ServiceCode=" + ViewState["CurrentRowID"].ToString();
        if (vMahozot.Count > 0 && vServicesCosts.Count == 1)   // last cost row and checked mahoz
        {
            lblSavemessage.Text = "מחיקת העלות האחרונה תבטל שיוך שירות למוסדורת. האם להמשיך";
        }
        else
        {
            lblSavemessage.Text = "האם ברצונך למחוק עלות השירות";
        }

        divYesNo.Attributes["style"] = "position:absolute;top:40%;left:300px;display:inline;height:110px;width:400px;";
      
    }

    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        objSysTables.DeleteMorServicesCostForRequester(int.Parse(ViewState["CurrentTaarifRow"].ToString()),Session["UserName"].ToString());
        ViewState["CurrentTaarifRow"] = 0;
        GetServices();
        GetRequesterTaarifim();
        GetMahozot();
    }

    protected void grdServicesForRequester_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdServicesForRequester.PageIndex = e.NewPageIndex;
        GetRequesterTaarifim();
    }
     protected void lnkServiceButton_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        ViewState["CurrentServiceName"] = grdServices.DataKeys[tmpRow.RowIndex].Values[2].ToString();
        ViewState["CurrentRowID"] = grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        grdServices.SelectedIndex = tmpRow.RowIndex;
        btnAdd.Visible = true;
        inpCost.Enabled = true;
        inpValidSince.Enabled = true;
        btnValidSince.Enabled = true;
        GetRequesterTaarifim();
        GetMahozot();
    }
   
    #region Mor Services Table
    private void SetServicesDataOnGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["ServicesList"]);
        grdServices.DataSource = vResult;
        grdServices.DataBind();


        foreach (GridViewRow myRow in grdServices.Rows)
        {
            CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTmp.Checked = grdServices.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1");

        }
    }
    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        dsMorServicesRequester.Tbl_SugMorServiceDataTable tblMorServices = (dsMorServicesRequester.Tbl_SugMorServiceDataTable)ViewState["MorServices"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        DataTable tblLocations = (DataTable)ViewState["ServicesList"];
        if (!tmpCheck.Checked)
        {
            for (int i = 0; i < tblMorServices.Rows.Count; i++)
            {
                if (int.Parse(tblMorServices.Rows[i]["ServiceCode"].ToString()) == int.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    tblMorServices.Rows[i].Delete();
                    break;
                }
            }
            foreach (DataRow myRow in tblLocations.Rows)
            {
                if (int.Parse(myRow["ServiceCode"].ToString()) == int.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow["isChecked"] = false;
                    break;
                }
            }
        }
        else
        {

            if (tblMorServices.Select("ServiceCode=" + grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString()).Length == 0)
            {
                dsMorServicesRequester.Tbl_SugMorServiceRow myFileRow = tblMorServices.NewTbl_SugMorServiceRow();
                myFileRow.ServiceCode = int.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString());
               

                tblMorServices.Rows.Add(myFileRow);

                foreach (DataRow myRow in tblLocations.Rows)
                {
                    if (int.Parse(myRow["ServiceCode"].ToString()) == int.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                    {
                        myRow["isChecked"] = true;
                        break;
                    }
                }
            }
        }

        ViewState["MorServices"] = tblMorServices;
        ViewState["ServicesList"] = tblLocations;
        SetServicesDataOnGrid();

    }
  
    protected void lnkServiceName_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        ViewState["CurrentRowID"] = grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString();
       
        GetMahozot();
        GetRequesterTaarifim();
    }
    

    private void GetHistoryData()
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        DataSet dsFileTypes = objFiles.GetMorServicesRequesterHistory(int.Parse(ViewState["CurrentRowID"].ToString()),long.Parse(ViewState["RequesterRowID"].ToString()));

        grdUserFileTypes.DataSource = dsFileTypes.Tables[0];
        grdUserFileTypes.DataBind();
        ModalPopupProps.Show();
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        ModalPopupProps.Hide();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdServices.PageIndex = e.NewPageIndex;
        GetServices();

    }
    protected void lnkButton_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        inpServiceName.Text = grdServices.DataKeys[tmpRow.RowIndex].Values[2].ToString();
        ViewState["CurrentRowID"] = grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        GetHistoryData();
    }
    #endregion
    #region Mahozot Mor Services Table
    private void SetMahozotDataOnGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["MahozotList"]);
        grdMahozot.DataSource = vResult;
        grdMahozot.DataBind();


        foreach (GridViewRow myRow in grdMahozot.Rows)
        {
            CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTmp.Checked = grdMahozot.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");

        }
    }
    protected void chkisCheckedMahozot_CheckedChanged(object sender, EventArgs e)
    {
        //dsMorServicesRequester.Tbl_SugMorServices4RequesterMosadDataTable tblMorMahozot = (dsMorServicesRequester.Tbl_SugMorServices4RequesterMosadDataTable)ViewState["MorMahozot"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        blSysTablesGeneral objSys = new blSysTablesGeneral();
        if (tmpCheck.Checked)
        {
             
            if (grdServicesForRequester.Rows.Count > 0)
            {
                objSys.AddMOrServicesMosadToRequester(int.Parse(ViewState["CurrentRowID"].ToString()), long.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()), Session["UserName"].ToString());
                CheckBox chkService = (CheckBox)grdServices.SelectedRow.FindControl("chkisChecked");
                if (chkService != null)
                    chkService.Checked = true;

            }
            else
            {
                lblError.Text = "יש להוסיף לפחות שורת עלות אחת לפני שיוך למחוז";
            }
        }
        else
        {
            objSys.RemoveMorServicesMosadFromRequester(int.Parse(ViewState["CurrentRowID"].ToString()), long.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()), Session["UserName"].ToString());
            CheckBox chkService = (CheckBox)grdServices.SelectedRow.FindControl("chkisChecked");
            if (chkService != null)
                chkService.Checked = false;
        }
        //DataTable tblLocations = (DataTable)ViewState["MahozotList"];
        //if (!tmpCheck.Checked)
        //{
        //    for (int i = 0; i < tblMorMahozot.Rows.Count; i++)
        //    {
        //        if (int.Parse(tblMorMahozot.Rows[i]["ServiceCode"].ToString()) == int.Parse(ViewState["CurrentRowID"].ToString()) &&
        //            int.Parse(tblMorMahozot.Rows[i]["Mosad"].ToString()) == int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
        //        {
        //            tblMorMahozot.Rows[i].Delete();
        //            break;
        //        }
        //    }
        //    foreach (DataRow myRow in tblLocations.Rows)
        //    {
        //        if (int.Parse(myRow["ServiceCode"].ToString()) == int.Parse(ViewState["CurrentRowID"].ToString())
        //            && int.Parse(myRow["Mosad"].ToString()) == int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
        //        {
        //            myRow["isChecked"] = false;
        //            break;
        //        }
        //    }
        //}
        //else
        //{

        //    if (tblMorMahozot.Select("ServiceCode=" + ViewState["CurrentRowID"].ToString() + " and Mosad=" + grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()).Length == 0)
        //    {
        //        dsMorServicesRequester.Tbl_SugMorServices4RequesterMosadRow myFileRow = tblMorMahozot.NewTbl_SugMorServices4RequesterMosadRow();
        //        myFileRow.ServiceCode = int.Parse(ViewState["CurrentRowID"].ToString());
        //        myFileRow.Mosad = int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString());


        //        tblMorMahozot.Rows.Add(myFileRow);

        //        foreach (DataRow myRow in tblLocations.Rows)
        //        {
        //            if (int.Parse(myRow["ServiceCode"].ToString()) == int.Parse(ViewState["CurrentRowID"].ToString())
        //                 && int.Parse(myRow["Mosad"].ToString()) == int.Parse(grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
        //            {
        //                myRow["isChecked"] = true;
        //                break;
        //            }
        //        }
        //    }
        //}

        //ViewState["MorMahozot"] = tblMorMahozot;
        //ViewState["MahozotList"] = tblLocations;
        GetMahozot();
        GetServices();

    }
    protected void lnkButtonMahozot_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        inpServiceNameMahoz.Text = ViewState["CurrentServiceName"].ToString(); 
        inpMahozName.Text = grdMahozot.DataKeys[tmpRow.RowIndex].Values[3].ToString();
        ViewState["CurrentMosad"] = grdMahozot.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        GetHistoryDataMahozot();
    }
    private void GetHistoryDataMahozot()
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        DataSet dsFileTypes = objFiles.GetMorMahozotForRequesterHistory(long.Parse(ViewState["RequesterRowID"].ToString()), int.Parse(ViewState["CurrentRowID"].ToString()), int.Parse(ViewState["CurrentMosad"].ToString()));

        grdMahozotHistory.DataSource = dsFileTypes.Tables[0];
        grdMahozotHistory.DataBind();
        ModalPopupExtenderMahozot.Show();
    }
    protected void btnMahozotExit_Click(object sender, EventArgs e)
    {
        ModalPopupExtenderMahozot.Hide();
    }
    protected void grdMahozot_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMahozot.PageIndex = e.NewPageIndex;
        GetMahozot();
    }
    #endregion



    protected void btnSave_Click(object sender, EventArgs e)
    {

    }
}