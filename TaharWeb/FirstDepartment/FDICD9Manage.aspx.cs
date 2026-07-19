using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;
using BLLibrary;

public partial class FirstDepartment_FDICD9Manage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divYesNo.Attributes["style"] = "display:none;";

        if (!IsPostBack)
        { 
            FormInit();
        }
        else
        {
            lblError.Text = "";
        }
    }

    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
        { 
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 41, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "";
        ViewState["isSearch"] = false;
        GetTables();
    }

    private void GetTables()
    {
        blFDClaimsManage objFDClaims = new blFDClaimsManage();
        DataTable dtFDClaims = objFDClaims.GetMainClaimTypes();

        BindDataUtils.BuildComboBox(dtFDClaims, ddlMainClaimTypes, "ClaimMainType", "ClaimMainDesc", "ClaimMainDesc", "");
        if (ddlMainClaimTypes.Items.Count > 0)
        {
            ddlMainClaimTypes.SelectedIndex = 0;
            GetDataForTable();
            lblGrdTitle.Text = "רשימת אבחנות עבור - " + ddlMainClaimTypes.SelectedItem;
        }
    }

    private void GetDataForTable()
    {
        var isSearch = ViewState["isSearch"];
        if ((bool)isSearch)
        {
            SearchData();
            return;
        }
        blFDClaimsManage objFDClaims = new blFDClaimsManage();
        DataTable dtFDClaims = new DataTable();
        int codeId;
        if(int.TryParse(ddlMainClaimTypes.SelectedValue, out codeId))
        {
            dtFDClaims = objFDClaims.GetClaimDiagnosisCodes(codeId);
        }

        if (dtFDClaims.Rows.Count > 1) 
        {
            if (ViewState["SortOrder"].ToString().Trim().Length == 0) 
            {
                ViewState["SortOrder"] = "DiagCode ASC";
            }
            DataView vResult = new DataView(dtFDClaims);
            vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;  
            grdResult.DataBind();
            lblGrdTitle.Visible = vResult.Count > 0;
        }
    }

    private bool PipeData()
    {
        int codeId;
        if (int.TryParse(ddlMainClaimTypes.SelectedValue, out codeId))
        {
            blFDClaimsManage objFDClaims = new blFDClaimsManage();
            DataTable dtFDClaims = objFDClaims.GetClaimDiagnosisCodes(codeId);

            if (dtFDClaims.Rows.Count > 1) 
            {
                if (ViewState["SortOrder"].ToString().Trim().Length == 0) 
                    ViewState["SortOrder"] = "DiagCode ASC";

                DataView vResult = new DataView(dtFDClaims);
                vResult.Sort = ViewState["SortOrder"].ToString();
                vResult.RowFilter = "DiagCode='" + txtDiagType.Text+"'";
                grdResult.DataSource = vResult;  
                grdResult.DataBind();

                if(vResult.Count > 0)
                {
                    SetTopMessage(true, "ערך זה כבר קיים במערכת");
                    return false;
                }
                return true;
            }
        }
        return true;
    }

    private bool SearchData()
    {
        if (txtDiagType.Text.Length == 0)
        {
            SetTopMessage(true, "יש להזין ערך לשדה קוד ICD9");

            return true;
        }
        int codeId;
        if (int.TryParse(ddlMainClaimTypes.SelectedValue, out codeId))
        {
            blFDClaimsManage objFDClaims = new blFDClaimsManage();
            DataTable dtFDClaims = objFDClaims.GetClaimDiagnosisCodes(codeId);

            if (dtFDClaims.Rows.Count > 1)
            {
                if (ViewState["SortOrder"].ToString().Trim().Length == 0) 
                    ViewState["SortOrder"] = "DiagCode ASC";

                DataView vResult = new DataView(dtFDClaims);
                vResult.Sort = ViewState["SortOrder"].ToString();
                vResult.RowFilter = "DiagCode LIKE'" + txtDiagType.Text + "%'";
                grdResult.DataSource = vResult;  // data from table
                grdResult.DataBind();
                lblGrdTitle.Visible = vResult.Count > 0;
                if (vResult.Count == 0)
                {
                    SetTopMessage(true, "ערך קוד זה לא נמצא ברשימות");

                    return false;
                }
                return true;
            }
        }
        return true;
    }

    protected void ddlMainClaimTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["SortOrder"] = "";
        ViewState["isSearch"] = false;
        ClearFields();
        GetDataForTable();
        lblGrdTitle.Text = "רשימת אבחנות עבור - " + ddlMainClaimTypes.SelectedItem;
    }

    private void ClearFields()
    {
        txtDiagType.Text = "";
        lblError.Text = "";
    }

    private bool FieldValidity()
    {
        lblError.Text = "";

        if (txtDiagType.Text.Trim().Length == 0)
        {
            SetTopMessage(true, "יש להזין ערך לשדה קוד ICD9");
            return false;
        }

        return true;
    }

    private bool GridFieldValidity(string Name)
    {
        lblError.Text = "";
        if (Name.Trim().Length == 0)
        {
            SetTopMessage(true, "חובה להזין קוד ICD9");
            return false;
        }

        return true;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ViewState["isSearch"] = false;
        if (txtDiagType.Text.Length == 0)
        {
            SetTopMessage(true, "יש להזין ערך לשדה קוד ICD9");
        }
        else if (PipeData())
        {
            if (FieldValidity())
            {
                int actType = 1;
                int codeId;
                if (int.TryParse(ddlMainClaimTypes.SelectedValue, out codeId))
                {
                    try
                    {
                        blFDClaimsManage objFDClaims = new blFDClaimsManage();
                        objFDClaims.UpdateICD9Code(codeId, txtDiagType.Text, "", actType, Session["UserName"].ToString());
                        string txtMes = "קוד " + txtDiagType.Text + " נוסף בהצלחה ";
                        SetTopMessage(false, txtMes);
                        txtDiagType.Text = "";
                    }
                    catch
                    {
                        SetTopMessage(true, "פעולת הוספה לא הצליחה נסו במועד מאוחר יותר");
                    }                    
                }
                GetDataForTable();
            }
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
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtDiagType");
        string tempVal = txtDiagType.Text;
        txtDiagType.Text = txtTemp.Text;
        //if (PipeData())
        //  {
        if (GridFieldValidity(txtTemp.Text))
        {
            // GetDataForTable();

            string Code = grdResult.DataKeys[e.RowIndex].Values[0].ToString();
            string diagCode = grdResult.DataKeys[e.RowIndex].Values[1].ToString();
            int actType = 2;
            int codeId;
            if (int.TryParse(Code, out codeId))
            {
                
                try
                {
                    blFDClaimsManage objFDClaims = new blFDClaimsManage();
                    objFDClaims.UpdateICD9Code(codeId, txtTemp.Text, diagCode, actType, Session["UserName"].ToString());
                    string txtMes = "קוד " + txtDiagType.Text + " עודכן בהצלחה ";
                    SetTopMessage(false, txtMes);
                    txtDiagType.Text = "";
                    grdResult.EditIndex = -1;
                }
                catch
                {
                    SetTopMessage(true, "פעולת עדכון לא הצליחה נסו במועד מאוחר יותר");
                }
            }
            ViewState["isSearch"] = false;
            GetDataForTable();
        }
       // }
        txtDiagType.Text = tempVal;
    }

    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetDataForTable();
    }

    protected void grdResult_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        Session["ClaimCode"] = grdResult.DataKeys[e.RowIndex].Values[0].ToString();
        Session["DiagCode"] = grdResult.DataKeys[e.RowIndex].Values[1].ToString();
        divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        lblSavemessage.Text = " האם ברצונך להסיר קוד " + Session["DiagCode"].ToString() + " מרשומות? ";
    }

    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        string claimCode = Session["ClaimCode"].ToString();
        string diagCode = Session["DiagCode"].ToString();
        int actType = 3;
        int codeId;

        if (int.TryParse(claimCode, out codeId))
        {
            try
            {
                blFDClaimsManage objFDClaims = new blFDClaimsManage();
                objFDClaims.UpdateICD9Code(codeId, "", diagCode, actType, Session["UserName"].ToString());
                string txtMes = "קוד " + diagCode + " נמחק בהצלחה ";
                SetTopMessage(false, txtMes);
                txtDiagType.Text = "";
                grdResult.EditIndex = -1;
            }
            catch
            {
                SetTopMessage(true, "פעולת מחיקה לא הצליחה נסו במועד מאוחר יותר");
            }
        }
        ViewState["isSearch"] = false;
        GetDataForTable();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ViewState["isSearch"] = false;
        ClearFields();
        GetDataForTable();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["isSearch"] = true;
        if (FieldValidity())
        {
            SearchData();
        }
    }

    private void SetTopMessage(bool isError, string UniqMessage)
    {
        lblError.CssClass = isError ? "MapFatherRed" : "MapFatherBlue";
        lblError.Text = UniqMessage.Trim().Length > 0 ? UniqMessage : "אנא מלא את השדות החובה";
        lblError.Visible = true;
    }
}