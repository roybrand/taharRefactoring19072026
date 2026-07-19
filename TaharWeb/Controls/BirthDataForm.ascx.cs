using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class Controls_BirthDataForm : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage1.Attributes["style"] = "position:absolute;top:30px;left:50px;display:none;width:250px;height:80px";
    }
    private void GetData()
    {
        blRequirements objRequirements = new blRequirements();
        blRequests objRequest = new blRequests();
        DataTable tblResult = new DataTable();
        bool isRowExist = int.Parse(ViewState["RequirementID"].ToString())>0;

        if (isRowExist)
        {
            tblResult = objRequirements.GetBirthData(long.Parse(ViewState["RequirementID"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                
                inpTZNumber.Text = tblResult.Rows[0]["ChieldTZNumber"].ToString();
                inpCheckNumber.Text = tblResult.Rows[0]["SifratBikoret"].ToString();
                inpBirthDateDemo.Text = DateTime.Parse(tblResult.Rows[0]["BirthDate"].ToString()).ToString("dd/MM/yyyy");
                inpBirthHeight.Text = tblResult.Rows[0]["Height"].ToString();
                inpBirthTime.Text = tblResult.Rows[0]["FullBirthTime"].ToString().Length > 6 ? DateTime.Parse(tblResult.Rows[0]["FullBirthTime"].ToString()).ToString("HH:mm") : "";
                inpFirstName.Text = tblResult.Rows[0]["FirstName"].ToString();
                inpLastName.Text = tblResult.Rows[0]["LastName"].ToString();
                inpBirthWeight.Text = tblResult.Rows[0]["Weight"].ToString();
                inpMotherCheckNUmber.Text = tblResult.Rows[0]["MotherCheckNumber"].ToString();
                inpMotherTZ.Text = tblResult.Rows[0]["MotherTZNumber"].ToString(); 

            }
        }
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {

    }
    protected void btnDemographyLetter_Click(object sender, EventArgs e)
    {
        if (CheckFields())
        {
            blRequirements objRequirements = new blRequirements();
            decimal Weight;
            decimal Height;
            decimal.TryParse(inpBirthWeight.Text, out Weight);
            decimal.TryParse(inpBirthHeight.Text, out Height);
            objRequirements.UpdateBirthDateLetter(long.Parse(ViewState["RequirementID"].ToString()), inpBirthDateDemo.Text, inpBirthTime.Text, Weight, Height);
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnBirthDateLetter.ID.Replace("btn", "").Trim()).Tables[0];
            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "RequirementID=" + ViewState["RequirementID"].ToString();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "show", "ViewModular();", true);
        }
    }
    private bool CheckFields()
    {
        if (inpBirthWeight.Text.Length > 0 && !Utils.isInteger(inpBirthWeight.Text))
        {
            divMessage1.Attributes["style"] = "position:absolute;top:30px;left:50px;display:inline;width:250px;height:80px";
            lblMessage1.Text = "יש להזין ערך נומרי לשדה משקל";
            return false;
        }
        if (inpBirthHeight.Text.Length > 0 && !Utils.isInteger(inpBirthHeight.Text))
        {
            divMessage1.Attributes["style"] = "position:absolute;top:30px;left:50px;display:inline;width:250px;height:80px";
            lblMessage1.Text = "יש להזין ערך נומרי לשדה גובה";
            return false;
        }
        return true;
    }
    public void SetRequirementData(long RequirementID)
    {
        ViewState["RequirementID"] = RequirementID;
        GetData();
    }
    public void ViewError()
    {
        divMessage1.Attributes["style"] = "position:absolute;top:30px;left:50px;display:inline;width:250px;height:80px";
    }
}