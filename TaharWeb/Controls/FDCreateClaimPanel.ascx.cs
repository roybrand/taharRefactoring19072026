using BLLibrary;
using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;

public class DataTableEventArgs : EventArgs
{
    public DataTable DataTable { get; private set; }
    public string SelectedClaimValue { get; private set; }
    public string SelectedUnitValue { get; private set; }
    public string SelectdedUnitText { get; private set; }

    public string Sunit { get; private set; }
    public int UserMosadForDemo { get; private set; }
    public string UserName { get; private set; }

    public DataTableEventArgs(DataTable dataTable, string selectedClaimValue, string selectedUnitValue, string selectdedUnitText, string sunit, int userMosadForDemo, string userName)
    {
        DataTable = dataTable;
        SelectedClaimValue = selectedClaimValue;
        SelectedUnitValue = selectedUnitValue;
        SelectdedUnitText = selectdedUnitText;
        Sunit = sunit;
        UserMosadForDemo = userMosadForDemo;
        UserName = userName;

    }

}

public partial class Controls_FDCreateClaimPanel : UserControl
{

    public string UserName { get; set; }
    public string MachozCategoryValueChosen = "";
    public string MachozCategoryDescChosen = "";
    public string machozChosen = "";
    public void SetSelectedValues(string selectedClaimValue, string selectedUnitValue)
    {
        // Find the item with the desired value and set its Selected property to true

        var claimItem = inpClaim.Items.FindByValue(selectedClaimValue);
        if (claimItem != null)
        {
            claimItem.Selected = true;
        }

        var unitItem = inpUnit.Items.FindByValue(selectedUnitValue);
        if (unitItem != null)
        {
            unitItem.Selected = true;
        }


    }

    public delegate void SetDataOnGridEventHandler(object sender, DataTableEventArgs e);

    public event SetDataOnGridEventHandler SetDataOnGridEvent;
    public event EventHandler DropDownListSelectedIndexChanged;
    private void OnSetDataOnGridEvent(DataTable dt)
    {
        if (dt != null)
        {
            string selectedClaimValue = inpClaim.SelectedValue;
            string selectedUnitValue = inpUnit.SelectedValue;
            string selectdedUnitText = inpUnit.SelectedItem.Text;
            if (SetDataOnGridEvent != null)
            {
                SetDataOnGridEvent(this, new DataTableEventArgs(dt, selectedClaimValue, selectedUnitValue, selectdedUnitText, inpUnit.SelectedValue, int.Parse(Session["UserMosadForDemo"].ToString()), UserName));
            }
        }
    }



    private void SetDataOnGrid()
    {
        //ltrPages.Text = "";
        DataView vResult;
        if (Session["FDPatientsInHosp"] == null)
        {
            vResult = new DataView();
        }
        else
        {
            vResult = new DataView(((DataTable)Session["FDPatientsInHosp"]));
            if (ViewState["SortOrder"] != null)
            {
                vResult.Sort = ViewState["SortOrder"].ToString();
            }

        }


        //gvBituachLeumiPatients.DataSource = vResult;
        //gvBituachLeumiPatients.DataBind();
    } 
    private void GetPatientsInHospByUnit()
    {
        string sUnit = inpUnit.SelectedValue;
        FDClaimPatient bl = new FDClaimPatient();
        // olde WS version 
        // DataSet dsPatientByUnit = (sUnit != "0" ? bl.getPatientByUnitName(sUnit, Session["ChameleonHospID"].ToString()) : new DataSet());
        //  new WS 22/02/2022 Igor
        string ErrorMessage = "";
        DataSet dsPatientByUnit = (sUnit != "0" ? bl.GetPatientsByDepart(int.Parse(sUnit), 0, int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage, UserName) : new DataSet());

        if (dsPatientByUnit.Tables.Count == 2)
        {
            Session["FDPatientsInHosp"] = SetDataTables(dsPatientByUnit);
        }
        else
        {
            if (ErrorMessage.Length > 0)
            {
                lblSearchResult.Text = ErrorMessage;
                lblSearchResult.Visible = true;
            }

            Session["FDPatientsInHosp"] = null;// dsPatientByUnit.Tables[0];
            Session["FDPatientsDiag"] = null;// dsPatientByUnit.Tables[1];
        }
    }

    protected void inpUnit_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Access the parent page
        //Control ctl = this.Parent;
        // Raise the custom event when selected index changes
        if (DropDownListSelectedIndexChanged != null)
        {
            DropDownListSelectedIndexChanged(this, EventArgs.Empty);
        }

        lblPatient.Text = "";
        inpTZNumber.Text = "";

        Session["UnitCodeCam"] = inpUnit.SelectedValue;
        Session["UnitNameCam"] = inpUnit.SelectedItem.Text;
        if (inpUnit.SelectedValue != "0")
        {
            GetPatientsInHospByUnit();
            OnSetDataOnGridEvent((DataTable)Session["FDPatientsInHosp"]); // Raise the custom event with the DataTable

            //SelectedIndexChanged(this, EventArgs.Empty);

        }
        else
        {
            lblSearchResult.Text = "";
            //ltrPages.Text = "";
            //lblResultMsg.Text = "";
            //tblPaging.Visible = false;
            //gvBituachLeumiPatients.DataSource = null;
            //gvBituachLeumiPatients.DataBind();
        }
    }
    protected void GetMosadBLCode()
    {

    }

    protected void showfullcombo()
    {
        int MosadType = 0;
        int.TryParse(Session["MosadType"].ToString(), out MosadType);
        var tClaimTypes = new DataTable();
        tClaimTypes = new blFDClaimsManage()
            .getClaimTypes(MosadType);

        inpClaim.DataSource = tClaimTypes;
        inpClaim.DataTextField = "FormTypeDesc";
        inpClaim.DataValueField = "FormType";
        inpClaim.DataBind();
    }
    protected void BindminimizeCombo()
    {
        var tClaimTypes = new DataTable();
        tClaimTypes = (DataTable)Session["tClaimTypes"];
        //loop on tClaimTypes remove all but "גמלת ילד" 
        string filterExpression = "FormType <> 2";

        DataRow[] rowsToDelete = tClaimTypes.Select(filterExpression);

        foreach (DataRow row in rowsToDelete)
        {
            tClaimTypes.Rows.Remove(row);
        }
        inpClaim.DataSource = tClaimTypes;
        inpClaim.DataTextField = "FormTypeDesc";
        inpClaim.DataValueField = "FormType";
        inpClaim.DataBind();
    }


    protected void chkList_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList list = (CheckBoxList)sender;
        string lastClickedItemValue = Request.Form["__EVENTTARGET"].Split('$').Last();
        inpClaim.Enabled = true;
        // Uncheck all items except the one that triggered the postback
        int counter = 0;
        foreach (ListItem item in list.Items)
        {
            if (lastClickedItemValue != counter.ToString())
            {
                item.Selected = false;

            }
            counter++;
        }
        int counterunselectedcheckbox = 0;
        foreach (ListItem item in list.Items)
        {


            if (item.Selected == false)
            {

                counterunselectedcheckbox++;

            }
            else
            {
                Session["MachozCategoryValueChosen"] = item.Value;
                //Session["MachozCategoryDescChosen"] = item.Text;
            }

        }
        if (counterunselectedcheckbox == 8)
        {
            Session["MachozCategoryValueChosen"] = null;
            // Session["MachozCategoryDescChosen"] = null;
            inpClaim.Enabled = false;
        }
        else
        {
            inpClaim.Enabled = true;
        }

        // Handle other logic based on the selected item
        if (counterunselectedcheckbox != 8)
        {

            switch (lastClickedItemValue)
            {
                case "0":
                    BindminimizeCombo();
                    var res0 = new blFDClaimsManage().GetMosadBLCode(1, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res0;
                    hidClaimType.Value = inpClaim.SelectedValue;
                    break;
                case "1":
                    var res1 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res1;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    // Handle logic for mentalhealth
                    break;
                case "2":
                    var res2 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res2;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    // Handle logic for mentalhealth
                    break;
                case "3":
                    var res3 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res3;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    // Handle logic for mentalhealth
                    break;
                case "4":
                    var res4 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res4;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    // Handle logic for mentalhealth
                    break;
                case "5":
                    var res5 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res5;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    break;
                case "6":
                    var res6 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res6;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    // Handle logic for mentalhealth
                    break;
                case "7":
                    var res7 = new blFDClaimsManage().GetMosadBLCode(200, Convert.ToInt32(Session["UserMosad"]));
                    Session["HospBLCode"] = res7;
                    showfullcombo();
                    hidClaimType.Value = "1";
                    //hidClaimType.Value = inpClaim.SelectedValue;
                    // Handle logic for mentalhealth
                    break;
            }

        }





        inpTZNumber.Text = "";

        ScriptManager.RegisterStartupScript(this, this.GetType(), "SetFocusToInpTZNumber", "document.getElementById('" + inpTZNumber.ClientID + "').focus();", true);




    }



    protected void Page_Load(object sender, EventArgs e)
    {
        var bl = new FDClaimPatient();
        if (!IsPostBack)
        {


            Session["MachozCategoryValueChosen"] = null;
            blFDClaimsManage blCm = new blFDClaimsManage();
            //Session["UserMosadName"]
            if (Session["UserMosadName"].ToString().IndexOf("מחוז") != -1 || Session["UserMosadName"].ToString().IndexOf("אזור") != -1 || Session["UserMosadName"].ToString().IndexOf("איזור") != -1)
            {


                DataTable tbl = blCm.GetMachozCategoryLIst();


                foreach (DataRow row in tbl.Rows)
                {
                    string categoryDesc = row["Machoz_Category_desc"].ToString();
                    string categoryCode = row["Machoz_Category_Code"].ToString();
                    // Create a new ListItem with categoryDesc as text and value
                    ListItem listItem = new ListItem(categoryDesc, categoryCode);

                    // Add the ListItem to the CheckBoxList
                    chkList.Items.Add(listItem);
                }
                checkboxtable.Visible = true;
                inpUnit.Visible = false;
                lblUnit.Visible = false;

                checkboxtable.Visible = true;
                inpUnit.Visible = false;
                lblUnit.Visible = false;

            }
            else
            {
                checkboxtable.Visible = false;
                inpUnit.Visible = true;
                lblUnit.Visible = false;
            }



            string ErrorMessage = "";
            string userName = UserName;
            string sUnit = inpUnit.SelectedValue;
            DataSet dsResult = bl.GetDepartsListByHosp(int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage, userName);

            if (dsResult != null && dsResult.Tables.Count > 0)
            {
                DataTable tUnitsList = dsResult.Tables[0];
                /////

                hidClaimFormUrl.Value = FDClaimPatient.ClaimFormUrl; //"http://mkwebt118/TaharwebDev/FDPDFForms/";

                if (tUnitsList.Rows.Count == 1 && tUnitsList.Columns.Count == 2 || ErrorMessage.Length > 0)
                {
                    string Error = ErrorMessage.Length > 0 ? ErrorMessage : "שגיאה ביבוא הנתונים עבור ";
                    lblSearchResult.Text = Error + Session["ChameleonHospID"].ToString() + "<br>" + tUnitsList.Rows[0][0].ToString() + "<br>" + tUnitsList.Rows[0][1].ToString();
                    return;
                }
                DataView dvUnitsList = new DataView(tUnitsList, "", tUnitsList.Columns[2].ColumnName + " ASC", DataViewRowState.CurrentRows);

                DataTable tUnitsList1 = dvUnitsList.ToTable();
                Session["tUnitsList1"] = tUnitsList1;
                //DataTable t2 = new DataTable();
                DataRow dr = tUnitsList1.NewRow();
                dr[0] = Session["ChameleonHospID"].ToString();
                dr[1] = "0";
                dr[2] = " בחר מחלקה ";
                dr[3] = "0";

                tUnitsList1.Rows.InsertAt(dr, 0);

                inpUnit.DataSource = tUnitsList1;
                inpUnit.DataTextField = tUnitsList1.Columns[2].ColumnName; // "UnitName";
                inpUnit.DataValueField = tUnitsList1.Columns[1].ColumnName; // "UnitCode";
                inpUnit.DataBind();

                if (Convert.ToBoolean(Session["ReturnFromClaimForm"]))
                {

                    if (Session["selectedClaimValue"] != null && Session["selectedUnitValue"] != null)
                    {

                        // Retrieve the values from the session
                        string selectedClaimValue = Session["selectedClaimValue"].ToString();
                        string selectedUnitValue = Session["selectedUnitValue"].ToString();
                        var selectedItem = inpUnit.Items.FindByValue(selectedUnitValue);
                        if (selectedItem != null)
                        {
                            selectedItem.Selected = true;
                        }
                    }
                }


            }











            hidClaimFormUrl.Value = FDClaimPatient.ClaimFormUrl;
            GetInpClaimListData();
            lnkOpenClaim.Visible = false;
        }
    }


    protected void inpClaim_SelectedIndexChanged(object sender, EventArgs e)
    {
        ClearFields();

        //if (hidClaimType.Value.Length > 0)
        //    inpClaim.SelectedValue = hidClaimType.Value;
        //else
        hidClaimType.Value = inpClaim.SelectedValue;

        //SetFormURLbutton();
    }


    private void GetInpClaimListData()
    {
        var tClaimTypes = new DataTable();
        if (Session["tClaimTypes"] != null)
        {
            if (((DataTable)Session["tClaimTypes"]).Rows.Count>0)
            {
                tClaimTypes = (DataTable)Session["tClaimTypes"];
            }
            else
            {
                int MosadType = 0;
                int.TryParse(Session["MosadType"].ToString(), out MosadType);

                tClaimTypes = new blFDClaimsManage()
                    .getClaimTypes(MosadType);

                Session["tClaimTypes"] = tClaimTypes;
            }
        }
        else
        {
            int MosadType = 0;
            int.TryParse(Session["MosadType"].ToString(), out MosadType);

            tClaimTypes = new blFDClaimsManage()
                .getClaimTypes(MosadType);

            Session["tClaimTypes"] = tClaimTypes;
        }

        inpClaim.DataSource = tClaimTypes;
        inpClaim.DataTextField = "FormTypeDesc";
        inpClaim.DataValueField = "FormType";
        inpClaim.DataBind();

        if (string.IsNullOrWhiteSpace(hidClaimType.Value))
        {
            hidClaimType.Value = inpClaim.SelectedValue;
        }
        else
        {
            inpClaim.SelectedValue = hidClaimType.Value;
        }

        //SetFormURLbutton();
    }
    //private void SetFormURLbutton()
    //{
    //    btnDownLoadClaimForm.OnClientClick = "javascript:GetFilePath("+hidClaimType.Value+",'" + hidClaimFormUrl.Value +"')";

    //}

    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        lblPatient.Text = "";
        lblPatient.Visible = false;

        lblSearchResult.Text = "";
        lblSearchResult.Visible = false;

        lnkOpenClaim.Visible = false;
        LiteralClaims.Text = "";

        long TZNumber = 0;
        long.TryParse(((TextBox)sender).Text, out TZNumber);

        string ErrorMessage = "";
        if (TZNumber == 0)
        {
            lblSearchResult.Text = "ת.ז. שגויה. נא להזין מספר תקין";
            lblSearchResult.Visible = true;
        }
        else
        {

            // check TZ in DemographyInfo
            var objDemographyInfo = new DemographyInfo(
                Session["UserName"].ToString(),
                Session["UserDomain"].ToString(),
                Session["UserPass"].ToString());


            DataRow tmpRow = objDemographyInfo
                .GetPacientInformation(
                    TZNumber,
                    int.Parse(Session["UserMosadForDemo"].ToString()),
                    Session["UserName"].ToString(),
                    out ErrorMessage);
            if (tmpRow == null && int.Parse(Session["MosadType"].ToString()) == 2)
            {
                ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                tmpRow = objATDInfo.GetPacientInformation(TZNumber, int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
            }

            if (tmpRow == null)
            {
                lblSearchResult.Text = "ת.ז. שגויה. ";
                lblSearchResult.Visible = true;
                lblPatient.Visible = false;
                LiteralClaims.Text = "";
            }
            else
            {
                if (tmpRow["FirstName"].ToString().Trim().Length == 0)
                    tmpRow["FirstName"] = "לא ידוע";
                // TZ ok
                Session["TZNumberFull"] =
                    TZNumber.ToString() + tmpRow["SifratBikoret"].ToString();

                DateTime BirthDate = DateTime.MinValue;
                DateTime.TryParse(tmpRow["BirthDate"].ToString(), out BirthDate);
                string PatienAge = "";
                if (BirthDate > DateTime.MinValue)
                    PatienAge = "(גיל " + float.Parse(((DateTime.Now - BirthDate).TotalDays / 365.0).ToString("N2")) + ")";

                lblPatient.Text =
                    tmpRow["FirstName"].ToString() + " " + tmpRow["LastName"].ToString() + " " + PatienAge;

                lblPatient.Visible = true;
                lnkOpenClaim.Visible = true;

                //There are no opened claims for current person
                DataTable dt = new blFDClaimsManage()
                    .getPatientClaims(TZNumber.ToString(), Session["HospBLCode"].ToString());

                if (dt != null && dt.Rows.Count > 0)
                {
                    LiteralClaims.Text = GetClaimsList(dt);

                    //lnkOpenClaim.Visible = dt
                    //    .Select("FormType=" + inpClaim.SelectedValue + " and ClaimStatus < 90").Length == 0;
                    //by PBI 57398
                    lnkOpenClaim.Visible = true;
                }

                if (lnkOpenClaim.Visible)
                {
                    string HospInDate = "01/01/1900";
                    if (Session["FDPatientsInHosp"] != null)
                    {
                        DataTable dtInHosp = (DataTable)Session["FDPatientsInHosp"];

                        if (dtInHosp != null && dtInHosp.Rows.Count > 0)
                        {
                            HospInDate = dtInHosp.Rows[0]["Admission_Date"].ToString();
                        }
                    }

                    lnkOpenClaim.Attributes
                        .Add("onclick", "return GB_showCenter('טופס תביעה חדשה', this.href,810,1000)");

                    string AttribKeyVal = "";
                    //UnitNameCam=לא באשפוז
                    if (Session["UserMosadName"].ToString().IndexOf("מחוז") != -1 || Session["UserMosadName"].ToString().IndexOf("איזור") != -1)
                    {
                        AttribKeyVal =
                        "FDClaimForm.aspx?PID=" + inpTZNumber.Text + "&ClaimID=0&ClaimType=" + hidClaimType.Value +
                        "&UnitCodeCam=0&Admission_No=0&Aggravation=0&HospitalInDate=" + HospInDate + "&MachozCategoryValueChosen=" + Session["MachozCategoryValueChosen"].ToString();


                        //AttribKeyVal =
                        //"FDClaimForm.aspx?PID=" + inpTZNumber.Text + "&ClaimID=0&ClaimType=" + inpClaim.SelectedValue +
                        //"&UnitCodeCam=0&UnitNameCam=לא באשפוז&Admission_No=0&Aggravation=0&HospitalInDate=" + HospInDate + "&Mahoz=" + Session["UserMosadName"].ToString() + "&MachozCategoryValueChosen=" + Session["MachozCategoryValueChosen"].ToString() + "&MachozCategoryDescChosen=" + Session["MachozCategoryDescChosen"];

                    }
                    else
                    {
                        //&UnitNameCam=לא באשפוז
                        AttribKeyVal =
                        "FDClaimForm.aspx?PID=" + inpTZNumber.Text + "&ClaimID=0&ClaimType=" + inpClaim.SelectedValue +
                        "&UnitCodeCam=0&Admission_No=0&Aggravation=0&HospitalInDate=" + HospInDate;// +"&Mahoz="+
                    }





                    lnkOpenClaim.Attributes.Add("href", AttribKeyVal);
                }

            }
        }
    }


    private string GetClaimsList(DataTable dt)
    {
        String sClimesList = "", strTitle = "";
        sClimesList += "<div dir='rtl'>";
        foreach (DataRow dr in dt.Select("", "ClaimDate desc")) //dt.Rows
        {
            strTitle = "<span class='tooltiptext'>"
                + (dr["IsCurrentMosad"].ToString().Equals("1")
                    ? ""
                    : "נוצר ב-<u><b>" + dr["MosadName"].ToString() + "</b></u> ע\"י " + dr["UserName"].ToString() + "</br>\n")
                + "סטאטוס  : " + dr["ClaimStatusDesc"].ToString() + "</br>\n"
                + "מסמך תביעה : " + dr["ClaimDoc"].ToString() + "</br>\n"
                + "מסמך נלווה : " + dr["MedicalDoc"].ToString() + "</br>\n"
                + (dr["IsCurrentMosad"].ToString().Equals("1")
                    ? ("נוצרה ב-" + dr["MosadName"].ToString())
                    : "")
                + "</span>";


            if (dr["IsCurrentMosad"].ToString().Equals("1"))
            {
                sClimesList += "<span " + "class=\"tooltip\" >";

                sClimesList += "<A " + " class=\"MapFather\" onclick=\"return GB_showCenter('פרטי תביעה', this.href, 810, 1000);\" id=\"ClaimDoc_"
                    + dr["ClaimID"] + "\" href=\"FDClaimForm.aspx?PID=" + dr["TZNumber"] + "&ClaimID=" + dr["ClaimID"] + "&ClaimType=" + dr["FormType"] + "&ClaimStatus="
                    + dr["ClaimStatus"] + "\">";

                sClimesList += "<IMG id=\"imgDoc" + dr["ClaimID"]
                    + "\" style=\"BORDER - LEFT - WIDTH: 0px; BORDER - RIGHT - WIDTH: 0px; BORDER - BOTTOM - WIDTH: 0px; BORDER - TOP - WIDTH: 0px\" src=\"../SitePics/flag_"
                    + (int.Parse(dr["ClaimStatus"].ToString()) < 90 ? "green" : "red") + ".png\">";

                sClimesList += "&nbsp;&nbsp;";

                sClimesList += dr["FormTypeDesc"] + " - " + DateTime.Parse(dr["ClaimDate"].ToString()).ToString("HH:mm dd/MM/yyyy") + "";

                sClimesList += " </A>" + strTitle + "</span></br>";
            }
            else
            {
                sClimesList += "<span " + "class=\"tooltip\">";
                sClimesList += "<span  class=\"MapFather\"> <IMG id=\"imgDoc" + dr["ClaimID"] +
                    "\" style=\"BORDER - LEFT - WIDTH: 0px; BORDER - RIGHT - WIDTH: 0px; BORDER - BOTTOM - WIDTH: 0px; BORDER - TOP - WIDTH: 0px\" src=\"../SitePics/flag_" +
                    (int.Parse(dr["ClaimStatus"].ToString()) < 90 ? "green" : "red") + ".png\">";

                sClimesList += "&nbsp;&nbsp;";

                sClimesList += dr["FormTypeDesc"] + " - " + DateTime.Parse(dr["ClaimDate"].ToString()).ToString("HH:mm dd/MM/yyyy") + "";

                sClimesList += strTitle + "</span> </span>" + "</br>";
            }
        }
        sClimesList += "</div>";

        return sClimesList;
    }


    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        inpClaim.SelectedIndex = 0;
        hidClaimType.Value = inpClaim.SelectedValue;
        lnkOpenClaim.Visible = false;
    }


    private void ClearFields()
    {
        lblSearchResult.Text = "";
        lblSearchResult.Visible = false;

        lblPatient.Text = "";
        inpTZNumber.Text = "";
        LiteralClaims.Text = "";
    }
    private void SetDiagnosisForClaimType(string ClaimID)
    {
        if (Session["DiagnosisForClaim"] == null
            ||
            (Session["DiagnosisForClaim"] != null && !((DataTable)Session["DiagnosisForClaim"]).Rows[0]["FormType"].ToString().Equals(ClaimID))
            )
            Session["DiagnosisForClaim"] = new blFDClaimsManage().getClaimDiagnosis(ClaimID);
    }

    protected void btnDownLoadClaimForm_Click(object sender, EventArgs e)
    {
        //string fileParameter = HttpUtility.UrlEncode(hidClaimFormUrl.Value + hidClaimType.Value+".pdf");
        string fileParameter = HttpUtility.UrlEncode(hidClaimType.Value + ".pdf");
        string handlerUrl = ResolveUrl("~/Controls/DownloadFile.ashx?file=" + fileParameter);

        string script = "window.open('" + handlerUrl + "', '_blank');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPDF", script, true);
    }

    private DataTable SetDataTables(DataSet dsPatientByUnit)
    {

        //merge patients with their diagnosis
        var rPatientsDiag = from t0 in dsPatientByUnit.Tables[0].AsEnumerable()
                            join t1 in dsPatientByUnit.Tables[1].AsEnumerable()
                            on new
                            {
                                Patient = (long)t0["Patient"],
                                Admission_No = (string)t0["Admission_No"]
                            } equals new
                            {
                                Patient = (long)t1["Patient"],
                                Admission_No = (string)t1["Admission_No"]
                            }
                            select new
                            {
                                Patient = (long)t0["Patient"],
                                Id_Num = (string)t0["Id_Num"],
                                First_Name = (string)t0["First_Name"],
                                Last_Name = (string)t0["Last_Name"],
                                Admission_No = (string)t0["Admission_No"],
                                Gender = (Byte)t0["Gender"],
                                AgeYearFloat = (Decimal)t0["AgeYearFloat"],
                                ICD9 = (string)t1["Diagnosis_Icd"],
                                DESCRIPTION = (string)t1["Diagnosis_Name"],
                                Field = (Byte)t1["Field"],
                                type = t1["DiagnosesIN"] == System.DBNull.Value ? "??" : (string)t1["DiagnosesIN"]
                            };


        DataTable tPatientsDiag = new DataTable();
        tPatientsDiag.Columns.Add("Patient", typeof(long));
        tPatientsDiag.Columns.Add("Id_Num", typeof(string));
        tPatientsDiag.Columns.Add("First_Name", typeof(string));
        tPatientsDiag.Columns.Add("Last_Name", typeof(string));
        tPatientsDiag.Columns.Add("Admission_No", typeof(string));
        tPatientsDiag.Columns.Add("Gender", typeof(Byte));
        tPatientsDiag.Columns.Add("AgeYearFloat", typeof(Decimal));
        tPatientsDiag.Columns.Add("ICD9", typeof(string));
        tPatientsDiag.Columns.Add("DESCRIPTION", typeof(string));
        tPatientsDiag.Columns.Add("Field", typeof(Byte));
        tPatientsDiag.Columns.Add("type", typeof(string));
        foreach (var item in rPatientsDiag)
        {
            tPatientsDiag.Rows.Add(new object[] { item.Patient, item.Id_Num, item.First_Name, item.Last_Name, item.Admission_No, item.Gender, item.AgeYearFloat,
                item.ICD9, item.DESCRIPTION, item.Field, item.type });
        }

        //save to show on patient diagnosis windiw
        Session["FDPatientsDiag"] = tPatientsDiag;



        dsPatientByUnit.Tables[0].Columns.Add("BackGroundDiagnoses", typeof(string));
        dsPatientByUnit.Tables[0].Columns.Add("HospitalDiagnoses", typeof(string));
        dsPatientByUnit.Tables[0].Columns.Add("cDiagnoses", typeof(int));
        SetDiagnosisForClaimType(inpClaim.SelectedValue);


        DataTable DiagnosisForClaim = (DataTable)Session["DiagnosisForClaim"];
        DataTable PatientsDiag = tPatientsDiag;

        //get age parameters for current ClaimType
        DataView vCurrentFormType = new DataView((DataTable)Session["tClaimTypes"]);
        vCurrentFormType.RowFilter = "FormType=" + inpClaim.SelectedValue;
        float MinMaleAge = float.Parse(vCurrentFormType[0]["MinMaleAge"].ToString());
        float MaxMaleAge = float.Parse(vCurrentFormType[0]["MaxMaleAge"].ToString());
        float MinFemaleAge = float.Parse(vCurrentFormType[0]["MinFemaleAge"].ToString());
        float MaxFemaleAge = float.Parse(vCurrentFormType[0]["MaxFemaleAge"].ToString());
        DataTable CurrentFormTypeParams = vCurrentFormType.ToTable(true, new string[] { "MinMaleAge", "MaxMaleAge", "MinFemaleAge", "MaxFemaleAge" });

        // check ICD9, Gender and Age
        var rPatientsDiagForClaim = from table1 in PatientsDiag.AsEnumerable()
                                    join table2 in DiagnosisForClaim.AsEnumerable()
                                        on ((string)table1["ICD9"]).Replace(".", "").Replace(" ", "") equals ((string)table2["DiagCode"]).Replace(".", "").Replace(" ", "")
                                    where (int.Parse(table1["Gender"].ToString()) == 1 && float.Parse(table1["AgeYearFloat"].ToString()) >= MinMaleAge && float.Parse(table1["AgeYearFloat"].ToString()) <= MaxMaleAge)
                                        ||
                                        (int.Parse(table1["Gender"].ToString()) == 2 && float.Parse(table1["AgeYearFloat"].ToString()) >= MinFemaleAge && float.Parse(table1["AgeYearFloat"].ToString()) <= MaxFemaleAge)
                                    select new
                                    {
                                        Patient = long.Parse(table1["Patient"].ToString()),
                                        Admission_No = (string)table1["Admission_No"],
                                        Field = int.Parse(table1["Field"].ToString())
                                    };

        DataTable tPatientsDiagForClaim = new DataTable();
        tPatientsDiagForClaim.Columns.Add("Patient", typeof(long));
        tPatientsDiagForClaim.Columns.Add("Admission_No", typeof(string));
        tPatientsDiagForClaim.Columns.Add("Field", typeof(int));

        foreach (var item in rPatientsDiagForClaim)
        {
            tPatientsDiagForClaim.Rows.Add(new object[] { item.Patient, item.Admission_No, item.Field });
        }

        DataView vPatientsDiagForClaim = new DataView(tPatientsDiagForClaim);
        DataView vPatientsDiag = new DataView(PatientsDiag);

        foreach (DataRow dr in dsPatientByUnit.Tables[0].Select())
        {
            vPatientsDiag.RowFilter = "Admission_No='" + dr["Admission_No"].ToString() + "'";
            dr["cDiagnoses"] = vPatientsDiag.Count;

            vPatientsDiagForClaim.RowFilter = "Patient=" + dr["Patient"].ToString() + " and Admission_No='" + dr["Admission_No"].ToString() + "' and Field=1";
            if (vPatientsDiagForClaim.Count > 0)
            {
                dr["BackGroundDiagnoses"] = "v";
            }

            vPatientsDiagForClaim.RowFilter = "Patient=" + dr["Patient"].ToString() + " and Admission_No='" + dr["Admission_No"].ToString() + "' and Field in(2,3)";
            if (vPatientsDiagForClaim.Count > 0)
            {
                dr["HospitalDiagnoses"] = "v";
            }
        }

        return dsPatientByUnit.Tables[0];
    }
}