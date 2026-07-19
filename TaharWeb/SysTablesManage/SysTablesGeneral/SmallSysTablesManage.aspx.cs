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

public partial class SysTablesManage_SysTablesGeneral_SmallSysTablesManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
            lblError.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 41, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["isFieldNumeric"] = false;
        ViewState["SortOrder"] = "";
        GetTables();
    }
    private void GetTables()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        BindDataUtils.BuildComboBox(objSysTables.GetAllDataFromSingleTable(sltSysTables.ID.Remove(0, 3), Session["UserRightsList"].ToString()).Tables[0], sltSysTables, "TableCode", "TableDesc", "TableDesc", "");
        if (sltSysTables.Items.Count > 0)
        {
            sltSysTables.SelectedIndex = 0;
            GetDataForTable();
        }
    }
    private void GetDataForTable()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataSet dsResult = objSysTables.GetDataForSysTable(sltSysTables.SelectedValue.ToString());
       
        if (dsResult.Tables[0].Rows.Count > 1) //code and desc
        {
            string CodeFieldName = dsResult.Tables[0].Rows[0]["Column_Name"].ToString();
            string DescFieldName = dsResult.Tables[0].Rows[1]["Column_Name"].ToString();

            if (ViewState["SortOrder"].ToString().Trim().Length == 0) // first time for table
                ViewState["SortOrder"] = CodeFieldName;

            BoundField FirstField = (BoundField)grdResult.Columns[1];
            TemplateField SecondField = (TemplateField)grdResult.Columns[2];
            FirstField.DataField = CodeFieldName;
            FirstField.SortExpression = CodeFieldName;
            SecondField.SortExpression = DescFieldName;
            DataView vResult = new DataView(dsResult.Tables[1]);
            vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;  // data from table
            grdResult.DataKeyNames = new string[2] { CodeFieldName, DescFieldName };
            grdResult.DataBind();
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                if (myRow.RowIndex == grdResult.EditIndex) //edit mode
                {
                    TextBox txtTemp = (TextBox)myRow.FindControl("txtName");
                    if (txtTemp != null)
                        txtTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
                }
                else  //view mode
                {
                    Label lblTemp = (Label)myRow.FindControl("lblName");
                    if (lblTemp != null)
                        lblTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
                }
            }

        }
        if (dsResult.Tables[2].Rows.Count > 0)  //field types 
        {
            ViewState["isFieldNumeric"] = dsResult.Tables[2].Rows[0]["IsCodeNumeric"].ToString().Equals("1");
            txtCode.MaxLength = int.Parse(dsResult.Tables[2].Rows[0]["CodeSize"].ToString());
            txtDesc.MaxLength = int.Parse(dsResult.Tables[2].Rows[0]["DescSize"].ToString());
            txtCode.Enabled = dsResult.Tables[2].Rows[0]["IsAutoIncrement"].ToString().Equals("0");
            if (txtCode.Enabled)
            {
                txtCode.BackColor = System.Drawing.Color.White;
                lblCode.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                txtCode.BackColor = System.Drawing.Color.LightGray;
                lblCode.ForeColor = System.Drawing.Color.LightGray;
            }
        }
    }
    protected void sltTablesList_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["SortOrder"] = "";
        ClearFields();
        GetDataForTable();
    }
    private void ClearFields()
    {
        txtCode.Text = "";
        txtDesc.Text = "";
        lblError.Text = "";
    }
    private bool FieldValidity()
    {
        lblError.Text = "";
        if (txtCode.Enabled)
        {
            if (((bool)ViewState["isFieldNumeric"]) && !Utils.isInteger(txtCode.Text))
            {
                lblError.Text = "יש להזין ערך נומרי לשדה קוד";
                return false;
            }
            if (txtCode.Text.Trim().Length == 0)
            {
                lblError.Text = "יש להזין ערך לשדה קוד";
                return false;
            }
        }
        if (txtDesc.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין תאור";
            return false;
        }
        return true;
    }
    private bool GridFieldValidity(string Name)
    {
        lblError.Text = "";
        if (Name.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין תאור";
            return false;
        }

        return true;
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidity())
        {
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.AddRowToSysTable(sltSysTables.SelectedValue.ToString(), txtCode.Text, txtDesc.Text, ((bool)ViewState["isFieldNumeric"]), !txtCode.Enabled);
            ClearFields();
            GetDataForTable();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetDataForTable();
    }
    protected void grdResult_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdResult.EditIndex = e.NewEditIndex;
        GetDataForTable();
    }
    protected void grdResult_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdResult.EditIndex = -1;
        GetDataForTable();
    }
    protected void grdResult_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtName");
        if (GridFieldValidity(txtTemp.Text))
        {
            string Code = grdResult.DataKeys[e.RowIndex].Values[0].ToString();
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateRowInSysTable(sltSysTables.SelectedValue.ToString(), Code, txtTemp.Text, ((bool)ViewState["isFieldNumeric"]));
            grdResult.EditIndex = -1;
            GetDataForTable();
            ClearFields();
        }
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetDataForTable();
    }
}
