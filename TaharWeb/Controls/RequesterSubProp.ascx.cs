using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using DALLibrary.DataSets;

public partial class Controls_RequesterSubProp : System.Web.UI.UserControl
{
    private blSysTablesGeneral objSysTablesGeneral;
    private blSysTablesRequests objSysTablesRequests;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {

        if (objSysTablesGeneral == null)
        {
            objSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblResult = objSysTablesGeneral.GetUnitProps(int.Parse(Session["UserMosad"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                ViewState["GeneralMosadName"] = tblResult.Rows[0]["UnitDesc"].ToString();
            }
        }

        ViewState["RequesterRowID"] = Request["RequesterRowID"];        

        if (objSysTablesRequests == null)
        {
            objSysTablesRequests = new blSysTablesRequests();
            DataTable tblResult = objSysTablesRequests.GetRequesterProps(int.Parse(Session["UserMosad"].ToString()),int.Parse(ViewState["RequesterRowID"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                ViewState["RequesterCode"] = tblResult.Rows[0]["RequesterCode"].ToString();
                ViewState["RequesterName"] = tblResult.Rows[0]["RequesterName"].ToString();
            }
        }

        bool isClali = false;
        if (Request["isClali"] != null)
            isClali = Request["isClali"].Equals("1");
        ViewState["GeneralMosad"] = isClali ? 0 : Session["UserMosad"];
        inpMosadName.Text = isClali ? "" : ViewState["GeneralMosadName"].ToString();                     

        bool allowRequestersManage = Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowSubRequestersManage'", ',') > -1;
        bool allowRequestersManageClalMosdi = Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowSubRequestersManageClalMosdi'", ',') > -1;
        
        ViewState["IsReadOnly"] = !(isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage);            

        ViewState["RequesterSubRowID"] = "0";        
        if (Request["RequesterSubRowID"] != null)
        {
            ViewState["RequesterSubRowID"] = Request["RequesterSubRowID"] == null ? "0" : Request["RequesterSubRowID"];            
          //  CheckExistRequester();

        }

        CheckExistRequester();
        ViewState["ServicesOpened"] = 0;

    }
    private void CheckExistRequester()
    {
        if (int.Parse(ViewState["RequesterSubRowID"].ToString()) > 0)
        {
            SetDataOnPage(true);                       
        }
        else // new sub requester
        {
            ViewState["isDeleted"] = 0;
            SetDataOnPage(false);            
        }
    }
    private void SetDataOnPage(bool isRowExist)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        DataSet dsResult = new DataSet();
        if (isRowExist)
        {
            dsResult = objRequest.GetRequesterSubProps(int.Parse(ViewState["RequesterSubRowID"].ToString()));
        }

        DataSet dsDPTables = objRequest.GetRequesterSubDPTTables(!isRowExist);               
       
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(pnlUpdate, "RequesterSubProps", isRowExist, true, isRowExist ? dsResult.Tables[0].Rows[0] : null);

        inpMosad.Text = ViewState["GeneralMosad"].ToString();
        inpRequesterCode.Text = ViewState["RequesterCode"].ToString();
        inpRequesterName.Text = ViewState["RequesterName"].ToString();

        if (!isRowExist)
        {            
            try
            {

            }
            catch
            {

            }
        }
        else
        {
            ViewState["isDeleted"] = dsResult.Tables[0].Rows[0]["isDeleted"].ToString();
            CheckEnabledFields(false);
        }   
        
    }

    public string CheckFieldsOnPanel(DataRow tmpRow)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        string Message = "";
        inpCityCode.Text = objblSysTablesGeneral.GetCityCodeByName(inpCity.Text).ToString();
        Message = PageBuilding.CheckFieldsForPage(pnlUpdate, "RequesterSubProps", tmpRow);

        if (Message.Length == 0)
        {           
        }
        return Message;
    }
    

    private void CheckEnabledFields(bool isValueChanged)
    {
        DataView vResultGroups = new DataView((DataTable) ViewState["ResultGroups"] );        
       if (vResultGroups.Count > 0)
       {
           if (!isValueChanged)
           {
               if (int.Parse(vResultGroups[0]["isAllowAddDeleteRequester"].ToString()) == 0 || bool.Parse(ViewState["IsReadOnly"].ToString()))
               {

               }
               else
               {

               }
           }
           else
           {
               if (int.Parse(vResultGroups[0]["isAllowAddDeleteRequester"].ToString()) == 0 || bool.Parse(ViewState["IsReadOnly"].ToString()))
                    try
                    {

                    }
                    catch
                    { 
                        
                    }
           }
           if (int.Parse(vResultGroups[0]["isPrivateRequesterGroup"].ToString()) == 1 || bool.Parse(ViewState["IsReadOnly"].ToString()))
           {                              
               lblContactPersonName.Enabled = false;
               inpContactPersonName.Enabled = false;
               lblCity.Enabled = false;
               inpCity.Enabled = false;
               lblCityCode.Enabled = false;
               inpCityCode.Enabled = false;
               inpArea1.Enabled = false;
               lblArea1.Enabled = false;
               inpArea2.Enabled = false;
               lblArea2.Enabled = false;
               inpFax.Enabled = false;
               lblFax.Enabled = false;
               inpFaxArea.Enabled = false;
               lblFaxArea.Enabled = false;
               inpHouse.Enabled = false;
               lblHouse.Enabled = false;
               inpMail.Enabled = false;
               lblMail.Enabled = false;
               inpPhone1.Enabled = false;
               lblPhone1.Enabled = false;
               inpPhone2.Enabled = false;
               lblPhone2.Enabled = false;
               inpStreet.Enabled = false;
               lblStreet.Enabled = false;
               inpZIP.Enabled = false;
               lblZIP.Enabled = false;
               inpTaDoar.Enabled = false;
               lblTaDoar.Enabled = false;
              
           }
           else
           {                              
               lblContactPersonName.Enabled = true;
               inpContactPersonName.Enabled = true;
               lblCity.Enabled = true;
               inpCity.Enabled = true;
               lblCityCode.Enabled = true;
               inpCityCode.Enabled = true;
               inpArea1.Enabled = true;
               lblArea1.Enabled = true;
               inpArea2.Enabled = true;
               lblArea2.Enabled = true;
               inpFax.Enabled = true;
               lblFax.Enabled = true;
               inpFaxArea.Enabled = true;
               lblFaxArea.Enabled = true;
               inpHouse.Enabled = true;
               lblHouse.Enabled = true;
               inpMail.Enabled = true;
               lblMail.Enabled = true;
               inpPhone1.Enabled = true;
               lblPhone1.Enabled = true;
               inpPhone2.Enabled = true;
               lblPhone2.Enabled = true;
               inpStreet.Enabled = true;
               lblStreet.Enabled = true;
               inpZIP.Enabled = true;
               lblZIP.Enabled = true;
               inpTaDoar.Enabled = true;
               lblTaDoar.Enabled = true;
           }
       }

    }

    public int CheckifCanDeleteStatus()
    {
        if (int.Parse(inpMosad.Text)>0)
        {
            if (ViewState["isDeleted"].ToString().Equals("1"))
                return 2;  // can restore
           else
                return 1;
        }
        else
            return 0;
    }
    public void RefreshData(long RequesterSubRowID)
    {
        ViewState["RequesterSubRowID"] = RequesterSubRowID;
        SetDataOnPage(true);
    }        
}
