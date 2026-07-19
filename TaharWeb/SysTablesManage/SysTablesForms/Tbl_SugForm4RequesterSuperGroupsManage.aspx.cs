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

public partial class SysTablesManage_SysTablesForms_Tbl_SugForm4RequesterSuperGroupsManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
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
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 35, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        GetSuperGroups();
        GetPersons();
    }
    private void GetSuperGroups()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        BindDataUtils.BuildComboBox(objblSysTablesRequests.GetAllRequesterSuperGroups().Tables[0], sltSuperGroups, "SuperGroup", "GroupDesc", "SuperGroup", "");
    }
    private void GetPersons()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        BindDataUtils.BuildComboBox(objblSysTablesGeneral.GetAllPersonTypes().Tables[0], sltPersons, "PersonType", "PersonDesc", "PersonType", "");
        if (sltPersons.Items.Count > 0 && sltSuperGroups.Items.Count > 0)
            GetFormsForGroups();
    }
    private void GetFormsForGroups()
    {
        blSysTablesForms objblSysTablesForms = new blSysTablesForms();
        lblFormsToGroups.Text = "טפסים משויכות ל - " + sltSuperGroups.SelectedItem.Text+" (" + sltPersons.SelectedItem.Text+")";
        int GroupCode = int.Parse(sltSuperGroups.SelectedValue);
        int PersonCode = int.Parse(sltPersons.SelectedValue);
        blSysTableFiles objblSysTableFiles = new blSysTableFiles();
        DataSet dsResult = objblSysTablesForms.GetFormsForSuperGroups(GroupCode,PersonCode);
        BindDataUtils.BuildListBox(dsResult.Tables[0], lstFormsToSuperGroups, "FormTypeForPerson", "TypeDesc", "TypeDesc", "");
        BindDataUtils.BuildListBox(dsResult.Tables[1], lstFormTypes, "TypeCode", "TypeDesc", "TypeDesc", "");

    }
    protected void btnAddAll_Click(object sender, EventArgs e)
    {
        if (lstFormTypes.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstFormTypes.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
           
            int GroupCode = int.Parse(sltSuperGroups.SelectedValue);
            int PersonCode = int.Parse(sltPersons.SelectedValue);
            blSysTablesForms objblSysTablesForms = new blSysTablesForms();
            objblSysTablesForms.AddFormType4RequesterSuperGroup(GroupCode, PersonCode, GetFormsArray(StringList));
            GetFormsForGroups();
        }
    }
    protected void btnAddChoosen_Click(object sender, EventArgs e)
    {
        if (lstFormTypes.SelectedIndex > -1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstFormTypes.Items)
            {
                if (typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
           
            int GroupCode = int.Parse(sltSuperGroups.SelectedValue);
            int PersonCode = int.Parse(sltPersons.SelectedValue);
            blSysTablesForms objblSysTablesForms = new blSysTablesForms();
            objblSysTablesForms.AddFormType4RequesterSuperGroup(GroupCode, PersonCode, GetFormsArray(StringList));
            GetFormsForGroups();
        }
    }
    protected void btnRemoveChoosen_Click(object sender, EventArgs e)
    {
        if (lstFormsToSuperGroups.SelectedIndex > -1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstFormsToSuperGroups.Items)
            {
                if (typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
           
            int GroupCode = int.Parse(sltSuperGroups.SelectedValue);
            int PersonCode = int.Parse(sltPersons.SelectedValue);
            blSysTablesForms objblSysTablesForms = new blSysTablesForms();
            objblSysTablesForms.DeleteFormType4RequesterSuperGroup(GroupCode, PersonCode, GetFormsArray(StringList));
            GetFormsForGroups();
        }

    }
    protected void btnRemoveAll_Click(object sender, EventArgs e)
    {
        if (lstFormsToSuperGroups.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstFormsToSuperGroups.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            
            int GroupCode = int.Parse(sltSuperGroups.SelectedValue);
            int PersonCode = int.Parse(sltPersons.SelectedValue);
            blSysTablesForms objblSysTablesForms = new blSysTablesForms();
            objblSysTablesForms.DeleteFormType4RequesterSuperGroup(GroupCode, PersonCode, GetFormsArray(StringList));
            GetFormsForGroups();
        }
    }
    private string[] GetFormsArray(string StringList)
    {
        char[] delimiter = new char[1] { ',' };
        return StringList.Split(delimiter);
    }

    protected void sltSuperGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFormsForGroups();
    }
    protected void sltPersons_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFormsForGroups();
    }
}
