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

public partial class SysTablesManage_SysTablesGeneral_VATManage : System.Web.UI.Page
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
        inpUpdateUser.Text = Session["UserName"].ToString();
        inpUpdateDate.Text = DateTime.Today.ToShortDateString();
        GetData();
    }
    
    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataSet dsResult = objSysTables.GetVATList();
       
        /*if (dsResult.Tables[0].Rows.Count >0) //code and desc
        {
            string RecordIdFieldName = dsResult.Tables[0].Rows[0]["RecordId"].ToString();
            string UserNameFieldName = dsResult.Tables[0].Rows[0]["UpdateUser"].ToString();
            string UpdateDateFieldName = dsResult.Tables[0].Rows[0]["UpdateDate"].ToString();
            string VATFieldName = dsResult.Tables[0].Rows[0]["VAT"].ToString();
            string EntryDateFieldName = dsResult.Tables[0].Rows[0]["EntryDate"].ToString();

            if (ViewState["SortOrder"].ToString().Trim().Length == 0) // first time for table
                ViewState["SortOrder"] = EntryDateFieldName;

            BoundField RecordId = (BoundField)grdResult.Columns[1];
            TemplateField UpdateUserField = (TemplateField)grdResult.Columns[2];
            TemplateField UpdateDateField = (TemplateField)grdResult.Columns[3];
            TemplateField VATField = (TemplateField)grdResult.Columns[4];
            TemplateField EntryDateField = (TemplateField)grdResult.Columns[5];
            
            VATField.SortExpression = VATFieldName;
            EntryDateField.SortExpression = EntryDateFieldName;*/
            DataView vResult = new DataView(dsResult.Tables[0]);
            //vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;  // data from table
            //grdResult.DataKeyNames = new string[5] { RecordIdFieldName, UserNameFieldName, UpdateDateFieldName, VATFieldName, EntryDateFieldName };
            grdResult.DataBind();

            //foreach (GridViewRow myRow in grdResult.Rows)
            //{
            //    if (myRow.RowIndex == grdResult.EditIndex) //edit mode
            //    {
            //        Label lblRecordIdTemp = (Label)myRow.FindControl("lblRecordId");
            //        Label lblVATUpdateUserTemp = (Label)myRow.FindControl("lblVATUpdateUser");
            //        Label lblVATUpdateDateTemp = (Label)myRow.FindControl("lblVATUpdateDate");
            //        TextBox txtVATTemp = (TextBox)myRow.FindControl("txtVAT");
            //        TextBox txtVATEntryDateTemp = (TextBox)myRow.FindControl("txtVATEntryDate");

            //        if (lblRecordIdTemp != null)
            //            lblRecordIdTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
            //        if (lblVATUpdateUserTemp != null)
            //            lblVATUpdateUserTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
            //        if (lblVATUpdateDateTemp != null)
            //            lblVATUpdateDateTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString();
            //        if (txtVATTemp != null)
            //            txtVATTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[3].ToString();
            //        if (txtVATTemp != null)
            //            txtVATEntryDateTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[4].ToString();
            //    }
            //    else  //view mode
            //    {
            //        Label lblRecordIdTemp = (Label)myRow.FindControl("lblRecordId");
            //        Label lblVATUpdateUserTemp = (Label)myRow.FindControl("lblVATUpdateUser");
            //        Label lblVATUpdateDateTemp = (Label)myRow.FindControl("lblVATUpdateDate");
            //        Label lblVATTemp = (Label)myRow.FindControl("lblVAT");
            //        Label lblVATEntryDateTemp = (Label)myRow.FindControl("lblVATEntryDate");

            //        if (lblRecordIdTemp != null)
            //            lblRecordIdTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
            //        if (lblVATUpdateUserTemp != null)
            //            lblVATUpdateUserTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
            //        if (lblVATUpdateDateTemp != null)
            //            lblVATUpdateDateTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString();
            //        if (lblVATTemp != null)
            //            lblVATTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[3].ToString();
            //        if (lblVATEntryDateTemp != null)
            //            lblVATEntryDateTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[4].ToString();
            //    }
            //}
        //}

        //if (dsResult.Tables[2].Rows.Count > 0)  //field types 
        //{
        //    ViewState["isFieldNumeric"] = dsResult.Tables[2].Rows[0]["IsCodeNumeric"].ToString().Equals("1");
        //    inpVAT.MaxLength = int.Parse(dsResult.Tables[2].Rows[0]["CodeSize"].ToString());
        //    inpEntryDate.MaxLength = int.Parse(dsResult.Tables[2].Rows[0]["DescSize"].ToString());
        //    inpVAT.Enabled = dsResult.Tables[2].Rows[0]["IsAutoIncrement"].ToString().Equals("0");
        //    if (inpVAT.Enabled)
        //    {
        //        inpVAT.BackColor = System.Drawing.Color.White;
        //        lblVAT.ForeColor = System.Drawing.Color.Black;
        //    }
        //    else
        //    {
        //        inpVAT.BackColor = System.Drawing.Color.LightGray;
        //        lblVAT.ForeColor = System.Drawing.Color.LightGray;
        //    }
        //}
    }

    private void ClearFields()
    {
        inpVAT.Text = "";
        inpEntryDate.Text = "";
        lblError.Text = "";
    }

    private bool FieldValidity()
    {
        lblError.Text = "";
        if (inpVAT.Enabled)
        {
            if (!(Utils.isInteger(inpVAT.Text) || Utils.IsDecimal(inpVAT.Text)))
            {
                lblError.Text = "יש להזין ערך נומרי לשדה % מעמ";
                return false;
            }
            if (inpVAT.Text.Trim().Length == 0)
            {
                lblError.Text = "יש להזין ערך לשדה % מעמ";
                return false;
            }
        }
        if (inpEntryDate.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין תאריך נכונות";
            return false;
        }
        return true;
    }

    private bool GridFieldValidity(TextBox gridControl)
    {
        string ControlID = gridControl.ID;
        string ControlText = gridControl.Text;

        lblError.Text = "";
        switch (ControlID)
        {
            case "txtVAT":
                if (!(Utils.isInteger(ControlText) || Utils.IsDecimal(ControlText)))
                {
                    lblError.Text = "יש להזין ערך נומרי לשדה % מעמ";
                    gridControl.Focus();
                    return false;
                }
                if (ControlText.Trim().Length == 0)
                {
                    lblError.Text = "יש להזין ערך לשדה % מעמ";
                    gridControl.Focus();
                    return false;
                }
                break;
            case "txtEntryDate":
                if (ControlText.Trim().Length == 0)
                {
                    lblError.Text = "חובה להזין תאריך נכונות";
                    gridControl.Focus();
                    return false;
                }
                break;
            default:
                return true;
        }

        return true;
    }

    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidity())
        {
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.AddVAT(float.Parse(inpVAT.Text), DateTime.Parse(inpEntryDate.Text), Session["UserName"].ToString());
            ClearFields();
            GetData();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData();
    }
    protected void grdResult_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdResult.EditIndex = e.NewEditIndex;
        GetData();
    }
    protected void grdResult_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdResult.EditIndex = -1;
        GetData();
    }
    protected void grdResult_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtVatTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtVAT");
        TextBox txtEntryDateTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtEntryDate");

        if (GridFieldValidity(txtVatTemp) && GridFieldValidity(txtEntryDateTemp))
        {
            int RecordId = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateVAT(RecordId, float.Parse(txtVatTemp.Text), DateTime.Parse(txtEntryDateTemp.Text), Session["UserName"].ToString());
            grdResult.EditIndex = -1;
            GetData();
            ClearFields();
        }
    }

    protected void grdResult_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {               
        int RecordId = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        objSysTables.DeleteVAT(RecordId);
        grdResult.EditIndex = -1;
        GetData();
        ClearFields();        
    }

    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }    
}
