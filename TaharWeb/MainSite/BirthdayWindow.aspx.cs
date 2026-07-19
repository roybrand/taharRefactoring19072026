using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_BirthdayWindow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        divMessage.Attributes["style"] = "position:absolute;top:100px;left:100px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
        inpMotherNameDemo.ForeColor = System.Drawing.Color.Black;
        inpMotherNameDemo.Font.Bold = false;
        inpMotherName.ForeColor = System.Drawing.Color.Black;
        inpMotherName.Font.Bold = false;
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 14, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        lblSearchResult.Text = "";
        WriteToLog();
        dsChild.ChildPropsDataTable tblTemp = new dsChild.ChildPropsDataTable();
        ViewState["Child"] = tblTemp;
        ViewState["RequestID"] = Request["RequestID"];
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["MotherFirstName"] = "";
      
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];

        // Get Urgen Taarif Type For request
        DataTable tblRequest = objblRequests.GetRequestGeneralInfo(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        ViewState["UrgenTaarifType"] = tblRequest.Rows[0]["UrgenTaarifType"].ToString().Length > 0 ? tblRequest.Rows[0]["UrgenTaarifType"].ToString() : "0";

        if (tblResult.Rows.Count > 0)
        {
            inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
            inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString() ;
            inpTZCheckNumber.Text =  tblResult.Rows[0]["SifratBikoret"].ToString()+"/" ;
            ViewState["MotherCheckNumber"] = tblResult.Rows[0]["SifratBikoret"].ToString();
            ViewState["MotherFirstName"] = tblResult.Rows[0]["FirstName"].ToString();
            ViewState["MotherTZ"] = tblResult.Rows[0]["MotherID"].ToString();
        }
        inpClinicAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString();
        
        ClearFields();
      
    }
    protected void btnHospitals_Click(object sender, EventArgs e)
    {

    }
    
    private void ChildGrid()
    {
        grdChild.DataSource = (DataTable)ViewState["Child"];
        grdChild.DataBind();
       
    }
 
    protected void grdChild_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdChild.PageIndex = e.NewPageIndex;
        ChildGrid();
    }

   
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        if (CheckFields())
        {
            string TZList = "";
            divMessage.Attributes["style"] = "display:none";
            divYesNo.Attributes["style"] = "display:none";
            foreach (GridViewRow myRow in grdChild.Rows)
            {
                TZList += TZList.Length > 0 ? "," + grdChild.DataKeys[myRow.RowIndex].Values[0].ToString() : grdChild.DataKeys[myRow.RowIndex].Values[0].ToString();
            }

            if (TZList.Length > 0)
            {

                ViewState["TZList"] = TZList;
                divYesNo.Attributes["style"] = "position:absolute;top:100px;left:100px;display:inline;height:110px;width:400px;";
            }
            else
            {
                lblMessage.Text = "ליצירת דרישות יש לבחור ת.ז. אחת";
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:100px;display:inline";
            }
        }


    }

    private bool CheckFields()
    {
        char[] delimiter = new char[] { ':' };
        string[] UnitProp = inpUnit.Text.Split(delimiter);
        inpUnitCode.Text = "0";
        if (UnitProp.Length == 2)
        {
            int UnitCode = 0;
            int.TryParse(UnitProp[0].Trim(), out UnitCode);
            inpUnitCode.Text = UnitCode.ToString();
        }
        if (inpUnitCode.Text.Equals("0"))
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:100px;";
            lblMessage.Text = "יש לבחור יחידה";
            return false;
        }
        if (grdChild.Rows.Count == 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:100px;";
            lblMessage.Text = "יש לבחור לפחות ת.ז. אחת";
            return false;
        }
        if (inpMotherTZ.Text.Trim().Length == 0 && !chkNoMotherTZ.Checked)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:100px;";
            lblMessage.Text = "יש להזין ת.ז של האם";
            return false;
        }
        return true;
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        string TZList = ViewState["TZList"].ToString();
        blRequirements objCreate = new blRequirements();
        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);
        long MotherTZ = 0;
        long.TryParse(inpMotherTZ.Text, out MotherTZ);
        objCreate.CreateRequirementsFromBirthDayLetter(long.Parse(ViewState["RequestID"].ToString()), TZList, Session["UserName"].ToString(), int.Parse(inpUnitCode.Text), MotherTZ, RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        lblSearchResult.Text = "";
        if (inpTZChild.Text.Trim().Length > 0)
        {

            dsChild.ChildPropsDataTable tblTemp = (dsChild.ChildPropsDataTable)ViewState["Child"];
            dsChild.ChildPropsRow tmpRow=tblTemp.NewChildPropsRow();
            if (tblTemp.Select("TZNUmber=" + inpTZChild.Text).Length == 0)
            {
                tmpRow.TZNUmber = long.Parse(inpTZChild.Text);
                tmpRow.ChildFullName = inpChildName.Text;
                DateTime tmpDate;
                DateTime.TryParse(ViewState["BirthDate"].ToString(), out tmpDate );
                tmpRow.BithDate = tmpDate;
                tblTemp.Rows.Add(tmpRow);
                ViewState["Child"] = tblTemp;
                ChildGrid();
            }
            
            inpTZChild.Text = "";
            inpChildName.Text = "";
            inpMotherNameDemo.Text = "";
            inpCheckNumber.Text = "";
            sltrequesterType.SelectedIndex = 0;
        }
        else
            lblSearchResult.Text = "יש להזין ת.ז. של הילד";
    }
    protected void grdChild_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        dsChild.ChildPropsDataTable tblTemp = (dsChild.ChildPropsDataTable)ViewState["Child"];
        long TZNumber = long.Parse(grdChild.DataKeys[e.RowIndex].Values[0].ToString());
        for (int i = 0; i < tblTemp.Rows.Count; i++)
        {
            if (long.Parse(tblTemp.Rows[i]["TZNUmber"].ToString()) == TZNumber)
            {
                tblTemp.Rows.RemoveAt(i);
                break;
            }
        }
        ViewState["Child"] = tblTemp;
        ChildGrid();

    }
    protected void inpTZChild_TextChanged(object sender, EventArgs e)
    {
        lblSearchResult.Text = "";
        string ErrorMessage = "";
        if (!Utils.isLong(inpTZChild.Text))
        {

            lblSearchResult.Text = "ת.ז. שגויה.אנא האזן מספר תקין";

        }
        else
        {
            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(inpTZChild.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
            if (tmpRow != null)
            {
                inpChildName.Text = tmpRow["FirstName"].ToString() + ' ' + tmpRow["LastName"].ToString();
                ViewState["BirthDate"] = tmpRow["BirthDate"].ToString();
                inpMotherNameDemo.Text = tmpRow["MotherName"].ToString();
                inpCheckNumber.Text = tmpRow["SifratBikoret"].ToString();

                if (long.Parse(tmpRow["MotherID"].ToString()) != 0 && long.Parse(tmpRow["MotherID"].ToString()) != long.Parse(inpTZNumber.Text))
                {
                    // lblSearchResult.Text = "אין אינדיקציה לקרבה משפחתית.";
                    NonEqualMotherID();

                }
                else
                {
                    if (!ViewState["MotherFirstName"].ToString().Trim().Equals(inpMotherNameDemo.Text))
                    {
                        NonEqualMotherName();
                    }
                }
   
            }
            else
            {
                if (ErrorMessage.Length > 0)
                {
                    lblSearchResult.Text = ErrorMessage;
                }
                else
                    lblSearchResult.Text = "ת.ז. לא נכונה ";
            }
        }
    }
    protected void inpMotherTZ_TextChanged(object sender, EventArgs e)
    {
        lblSearchResult.Text = "";
        string ErrorMessage = "";
        if (!Utils.isLong(inpMotherTZ.Text))
        {

            lblSearchResult.Text = "ת.ז. שגויה.אנא האזן מספר תקין";
            inpMotherTZ.Text = "";
        }
        else
        {

            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(inpMotherTZ.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
            if (tmpRow != null)
            {

                inpMotherName.Text = tmpRow["FirstName"].ToString() + ' ' + tmpRow["LastName"].ToString();
                inpMotherCheckNumber.Text = tmpRow["SifratBikoret"].ToString();
                if (long.Parse(ViewState["MotherTZ"].ToString()) == 0)
                {
                    if (!tmpRow["FirstName"].ToString().Trim().Equals(inpMotherNameDemo.Text))
                    {
                        NonEqualMotherName();
                    }
                }
                else if (long.Parse(ViewState["MotherTZ"].ToString()) != long.Parse(inpMotherTZ.Text))
                {
                    NonEqualMotherID();
                }




            }
            else
            {
                if (ErrorMessage.Length > 0)
                {
                    lblSearchResult.Text = ErrorMessage;
                }
                else
                {
                    inpMotherTZ.Text = "";
                    lblSearchResult.Text = "ת.ז. לא נכונה ";
                }
            }
        
        }
    }
    protected void sltrequesterType_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckRequesterType();
    }
    private void CheckRequesterType()
    {
        string ErrorMessage = "";
        if (sltrequesterType.SelectedIndex == 1)
        {
            inpMotherName.Text = inpPacientName.Text;
            inpMotherTZ.Text = inpTZNumber.Text;
            inpMotherCheckNumber.Text = ViewState["MotherCheckNumber"].ToString();
            inpMotherTZ.ReadOnly = true;
            inpTZChild.Text = "";
            inpTZChild.ReadOnly = false;
            inpMotherNameDemo.Text ="";
            inpCheckNumber.Text = "";
            chkNoMotherTZ.Visible = false;
            chkNoMotherTZ.Checked = false;
        }
        else
        if (sltrequesterType.SelectedIndex == 2)
        {
            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
            if (tmpRow != null)
            {
                inpChildName.Text = tmpRow["FirstName"].ToString() + ' ' + tmpRow["LastName"].ToString();
                ViewState["BirthDate"] = tmpRow["BirthDate"].ToString();
                inpMotherNameDemo.Text = tmpRow["MotherName"].ToString();
                inpCheckNumber.Text = tmpRow["SifratBikoret"].ToString();
                inpTZChild.Text = inpTZNumber.Text;
                inpTZChild.ReadOnly = true;
                inpMotherName.Text = "";
                inpMotherTZ.Text = "";
                inpMotherCheckNumber.Text = "";
                inpMotherTZ.ReadOnly = false;
                chkNoMotherTZ.Visible = true;
            }
            else
            {
                if (ErrorMessage.Length > 0)
                {
                    lblSearchResult.Text = ErrorMessage;
                }
            }
        }
        else
        {
            ClearFields();
        }
    }
    private void NonEqualMotherName()
    {
        lblSearchResult.Text = "אין התאמה בין שם האם ושם האם שרשום לילד ";
        inpMotherNameDemo.ForeColor = System.Drawing.Color.Red;
        inpMotherNameDemo.Font.Bold = true;
        inpMotherName.ForeColor = System.Drawing.Color.Red;
        inpMotherName.Font.Bold = true;
    }
    private void NonEqualMotherID()
    {
        lblSearchResult.Text = "אין התאמה בין ת.ז. האם ות.ז. האם שרשומה לילד ";
        inpMotherNameDemo.ForeColor = System.Drawing.Color.Red;
        inpMotherNameDemo.Font.Bold = true;
        inpMotherName.ForeColor = System.Drawing.Color.Red;
        inpMotherName.Font.Bold = true;
    }
    private void ClearFields()
    {
        inpMotherName.Text = "";
        inpMotherTZ.Text = "";
        inpMotherCheckNumber.Text = "";
        inpMotherTZ.ReadOnly = true;
        inpTZChild.Text = "";
        inpTZChild.ReadOnly = true;
        inpMotherNameDemo.Text = "";
        inpCheckNumber.Text = "";
        inpChildName.Text = "";
        sltrequesterType.SelectedIndex = -1;
        chkNoMotherTZ.Visible = false;
        chkNoMotherTZ.Checked = false;
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
    }
}
