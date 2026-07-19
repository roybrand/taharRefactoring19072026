using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using BLLibrary;

using System.Linq;

public partial class FisrtDepartment_FDClaimsList : System.Web.UI.Page
{

    public string  selectedClaimValue="";
    public string selectedUnitValue = "";
    public string selectedUnitText = "";
    public int sUnit = 0;
    public int UserMosadForDemo = 0;
    public string UserName = "";
    protected System.Drawing.Color getColor(object oBackGroundDiagnoses, object oHospitalDiagnoses)
    {
        string s1 = oBackGroundDiagnoses.ToString();
        string s2 = oHospitalDiagnoses.ToString();
        if ((s1 != "" && s1 != "0") || (s2 != "" && s2 != "0"))
            return System.Drawing.Color.Brown;
        else
            return System.Drawing.Color.Navy;
    }

    protected System.Drawing.Color setBackColor(object oBackGroundDiagnoses, object oHospitalDiagnoses)
    {
        string s1 = oBackGroundDiagnoses.ToString();
        string s2 = oHospitalDiagnoses.ToString();
        if ((s1 != "" && s1 != "0") || (s2 != "" && s2 != "0"))
            return System.Drawing.Color.Yellow;
        else
            return System.Drawing.Color.Empty;
    }

    protected string getSW(string valueSW)
    {
        string res = "";
        if (valueSW == "כן")
            res = valueSW;
        else
            res = "";
        return res;
    }

    protected System.Drawing.Color setSWBackColor(string valueSW)
    {
        if (valueSW == "כן")
            return System.Drawing.Color.Lime;
        else
            return System.Drawing.Color.Empty;
    }

    protected string showDiag(object oDiag)
    {
        string s1 = oDiag.ToString();
        if (s1 == "0")
            return "";
        else
            return s1;
    }

    protected void FDCreateClaimPanel_SetDataOnGridEvent(object sender, DataTableEventArgs e)
    {
        // Access the selected values here
         selectedClaimValue = e.SelectedClaimValue;
        Session["selectedClaimValue"] = selectedClaimValue;

         selectedUnitValue = e.SelectedUnitValue;
        Session["selectedUnitValue"] = selectedUnitValue;


        selectedUnitText = e.SelectdedUnitText;
        Session["selectedUnitText"] = selectedUnitText;

        sUnit = Convert.ToInt32(e.Sunit);
        Session["sUnit"] = sUnit;
        UserMosadForDemo = e.UserMosadForDemo;
        Session["UserMosadForDemo"] = UserMosadForDemo;
        UserName = e.UserName;
        DataTable dataTable = e.DataTable;

        DataView vResult = dataTable.DefaultView;
        
        // Use the DataTable to set data on the GridView "gvClaimsList"
        gvBituachLeumiPatients.DataSource = vResult;
        gvBituachLeumiPatients.DataBind();


        if (gvBituachLeumiPatients.Rows.Count > 0)
        {
            //trNoRowsMesage.Visible = false;
            lblResultMsg1.Text = "נמצאו " + vResult.Table.Select("HospitalDiagnoses='v' or BackGroundDiagnoses='v'").Length + " זכאים מתוך " + vResult.Count + " מטופלים במחלקה ";
            //lblSearchResult.Text = "";
            tblPaging1.Visible = true;
        }
        else
        {
            //lblSearchResult.Text = inpTZNumber.Text.Length > 0 ? "לא נמצא המטופל" : "לא נמצאו מטופלים במחלקה המבוקשת";
            //trNoRowsMesage.Visible = true;
            lblResultMsg1.Text = "";
            tblPaging1.Visible = false;
        }

        int PageNumber = vResult.Count / int.Parse(ViewState["FDPageSize"].ToString());
        //if (vResult.Count % int.Parse(ViewState["FDPageSize"].ToString()) > 0)
        //    PageNumber++;
        //ViewState["TotalPageQty"] = PageNumber;

        ////PAGE NUMBERING
        //int PageSize = int.Parse(ViewState["FDPagesinList"].ToString());

        //int FromPage = PageSize * ((gvBituachLeumiPatients.PageIndex) / PageSize);
        //int ToPage = PageSize + PageSize * ((gvBituachLeumiPatients.PageIndex) / PageSize); ;
        //if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
        //    ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        //if (gvBituachLeumiPatients.PageIndex > 0)
        //    ltrPages1.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages1.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        //if (gvBituachLeumiPatients.PageIndex > 0)
        //{
        //    if (gvBituachLeumiPatients.PageIndex % PageSize == 0 && gvBituachLeumiPatients.PageIndex == FromPage) //first page in set 
        //        ltrPages1.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
        //    else
        //        ltrPages1.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvBituachLeumiPatients.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages1.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        //for (int i = FromPage; i < ToPage; i++)
        //{
        //    int RealPage = i + 1;
        //    if (gvBituachLeumiPatients.PageIndex == i)
        //        ltrPages1.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages1.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //}

        //if (gvBituachLeumiPatients.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //{
        //    if (gvBituachLeumiPatients.PageIndex % PageSize == 0 && gvBituachLeumiPatients.PageIndex > FromPage)
        //        ltrPages1.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages1.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvBituachLeumiPatients.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages1.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        //if (gvBituachLeumiPatients.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //    ltrPages1.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages1.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        ////set text for paging 
        int CurrentPage = gvBituachLeumiPatients.PageIndex + 1;
        lblPagesText1.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";



    }
    //bool bShow;
    protected void gvBituachLeumiPatients_OnSorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils
            .SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils
            .GetSortColumnName(gvBituachLeumiPatients, e.SortExpression, ViewState["SortOrder"].ToString());
        SetDataOnGrid();
    }
    protected void gvBituachLeumiPatients_PageIndexChanged(object sender, EventArgs e)
    {
        //int i = e.GetHashCode();
    }
    protected void gvBituachLeumiPatients_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBituachLeumiPatients.PageIndex = e.NewPageIndex;
        // int i = e.GetHashCode();

    }
    protected void gvBituachLeumiPatients_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "CreateClaim")
        {

            GridViewRow row1 = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
            Label lblIDCard = (Label)row1.FindControl("lblIDCard");
        }
    }
    protected void gvBituachLeumiPatients_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Image imgDiagInfo = (Image)e.Row.FindControl("imgDiagInfo");
            Label lblIDCard = (Label)e.Row.FindControl("lblIDCard");

            Literal LiteralClaims = (Literal)e.Row.FindControl("LiteralClaims2");
            Label lblAdmissionNo = (Label)e.Row.FindControl("lblAdmissionNo");
            HyperLink lnkDiagnosInfo = (HyperLink)e.Row.FindControl("lnkDiagnosInfo");

            lnkDiagnosInfo.Visible = lblAdmissionNo.Text != "0" && lblAdmissionNo.Text != "";

            DataTable dt = new blFDClaimsManage().getPatientClaims(lblIDCard.Text, Session["HospBLCode"].ToString());

            HyperLink lnkOpenClaim = (HyperLink)e.Row.FindControl("lnkOpenClaim");

            //            LiteralClaims.Text = "";

            if (dt.Rows.Count > 0)
            {
                LiteralClaims.Text = GetClaimsList(dt);
                //lnkOpenClaim.Visible = (dt.Select("FormType=" + inpClaim.SelectedValue).Length == 0); // and BLProcessDate > 3 month ??
            }

            //changed by PBI 57398  
            //if ((lnkOpenClaim.Visible = (dt.Select("FormType=" + inpClaim.SelectedValue + " and ClaimStatus < 90" ).Length == 0))) //; and BLProcessDate > 3 month ??
            //{
            string HospInDate = "01/01/1900";
            if (Session["FDPatientsInHosp"] != null)
            {
                DataTable dtInHosp = (DataTable)Session["FDPatientsInHosp"];
                if (dtInHosp.Rows.Count > 0)
                    HospInDate = dtInHosp.Rows[0]["Admission_Date"].ToString();
            }


            lnkOpenClaim.Attributes.Add("onclick", "return GB_showCenter('טופס תביעה חדשה', this.href,810,1000)");
            string AttribKeyVal = "FDClaimForm.aspx?PID=" + lblIDCard.Text + "&ClaimID=0&ClaimType=" + selectedClaimValue +
           "&UnitCodeCam=" + selectedUnitValue + "&UnitNameCam=" + (selectedUnitValue == "0" ? "לא באשפוז" : selectedUnitText) +
           "&Admission_No=" + lblAdmissionNo.Text + "&Aggravation=0" + "&HospitalInDate=" + HospInDate + "&returnFromClaimForm=1";
            // + cbAggravation;
            lnkOpenClaim.Attributes.Add("href", AttribKeyVal);
            //}
        }
    }

    private string GetClaimsList(DataTable dt)
    {
        String sClimesList = "", strTitle = "";
        sClimesList += "<div dir='rtl'>";
        foreach (DataRow dr in dt.Select("", "ClaimDate desc")) //dt.Rows
        {
            strTitle = "<span class='tooltiptext'>" + (dr["IsCurrentMosad"].ToString().Equals("1") ? "" : "נוצר ב-<u><b>" + dr["MosadName"].ToString() + "</b></u> ע\"י " + dr["UserName"].ToString() + "</br>\n")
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
                sClimesList += "<A " + " CssClass=\"MapFather\" onclick=\"return GB_showCenter('פרטי תביעה', this.href, 810, 1000);\" id=\"ClaimDoc_" + dr["ClaimID"] + "\" href=\"FDClaimForm.aspx?PID=" + dr["TZNumber"] + "&ClaimID=" + dr["ClaimID"] + "&ClaimType=" + dr["FormType"] + "&ClaimStatus=" + dr["ClaimStatus"] + "\">";
                sClimesList += "<IMG id=\"imgDoc" + dr["ClaimID"] + "\" style=\"BORDER - LEFT - WIDTH: 0px; BORDER - RIGHT - WIDTH: 0px; BORDER - BOTTOM - WIDTH: 0px; BORDER - TOP - WIDTH: 0px\" src=\"../SitePics/flag_" + (int.Parse(dr["ClaimStatus"].ToString()) < 90 ? "green" : "red") + ".png\">";
                sClimesList += "&nbsp;&nbsp;";
                sClimesList += dr["FormTypeDesc"] + " - " + DateTime.Parse(dr["ClaimDate"].ToString()).ToString("HH:mm dd/MM/yyyy") + "";
                sClimesList += " </A>" + strTitle + "</span></br>";
            }
            else
            {
                sClimesList += "<span " + "class=\"tooltip\"  CssClass=\"MapFather\">";
                sClimesList += "<IMG id=\"imgDoc" + dr["ClaimID"] + "\" style=\"BORDER - LEFT - WIDTH: 0px; BORDER - RIGHT - WIDTH: 0px; BORDER - BOTTOM - WIDTH: 0px; BORDER - TOP - WIDTH: 0px\" src=\"../SitePics/flag_" + (int.Parse(dr["ClaimStatus"].ToString()) < 90 ? "green" : "red") + ".png\">";
                sClimesList += "&nbsp;&nbsp;";
                sClimesList += dr["FormTypeDesc"] + " - " + DateTime.Parse(dr["ClaimDate"].ToString()).ToString("HH:mm dd/MM/yyyy") + "";
                sClimesList += strTitle + "</span>" + "</br>";
            }
            //sClimesList += "<div>";
            //sClimesList += "</div>";
        }
        sClimesList += "</div>";

        return sClimesList;
    }
    private void SetDiagnosisForClaimType(string ClaimID)
    {
        if (Session["DiagnosisForClaim"] == null
            ||
            (Session["DiagnosisForClaim"] != null && !((DataTable)Session["DiagnosisForClaim"]).Rows[0]["FormType"].ToString().Equals(ClaimID))
            )
            Session["DiagnosisForClaim"] = new blFDClaimsManage().getClaimDiagnosis(ClaimID);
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
        SetDiagnosisForClaimType( Session["selectedClaimValue"].ToString());


        DataTable DiagnosisForClaim = (DataTable)Session["DiagnosisForClaim"];
        DataTable PatientsDiag = tPatientsDiag;

        //get age parameters for current ClaimType
        DataView vCurrentFormType = new DataView((DataTable)Session["tClaimTypes"]);
        vCurrentFormType.RowFilter = "FormType=" + Session["selectedClaimValue"].ToString();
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
  
        protected void Page_Load(object sender, EventArgs e)
       {
       

       // Response.Redirect(Request.Url.AbsoluteUri, true);
        
        SessionCheck();
        FDCreateClaimPanel.SetDataOnGridEvent += FDCreateClaimPanel_SetDataOnGridEvent;
        // Register the event handler for the custom event in the user control
        FDCreateClaimPanel.DropDownListSelectedIndexChanged += FDCreateClaimPanel_DropDownListSelectedIndexChanged;
        if (!IsPostBack)
        {
            

            // Register the event handler for the custom event
            //FDCreateClaimPanel.SelectedIndexChanged += FDCreateClaimPanel_SelectedIndexChanged;
            // FDCreateClaimPanel.SelectedIndexChanged += FDCreateClaimPanel_SelectedIndexChanged;
            if (Convert.ToBoolean(Session["ReturnFromClaimForm"]))
            {

                //if (Session["FormSaved"].ToString()=="1")
                //{
                     gvBituachLeumiPatients.Visible = false;
                //    Session["FormSaved"] = "0";
                //}
                //else
                //{
                // gvBituachLeumiPatients.Visible = true;
                // }



                FDClaimPatient bl = new FDClaimPatient();
                string ErrorMessage = "";
                DataSet dsPatientByUnit = (Convert.ToInt32(Session["sUnit"]) != 0 ? bl.GetPatientsByDepart(Convert.ToInt32(Session["sUnit"]), 0, Convert.ToInt32(Session["UserMosadForDemo"]), out ErrorMessage, UserName) : new DataSet());

                DataTable dataTable = SetDataTables(dsPatientByUnit);

                DataView vResult = dataTable.DefaultView;

                // Use the DataTable to set data on the GridView "gvClaimsList"
                gvBituachLeumiPatients.DataSource = vResult;
                gvBituachLeumiPatients.DataBind();
            }
            else
            {
                gvBituachLeumiPatients.Visible = false;
            }



            ViewState["FDPageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
            ViewState["FDPagesinList"] = ConfigurationManager.AppSettings["PagesinList"];

            FDCreateClaimPanel.UserName = User.Identity.Name;



            inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
            FormInit();
        }
    }

    private void FDCreateClaimPanel_DropDownListSelectedIndexChanged(object sender, EventArgs e)
    {
        gvBituachLeumiPatients.Visible = true;
    }

    private void FormInit()
    {
        WriteToLog();
        Form.DefaultButton = btnSearch.UniqueID;

        ViewState["SortOrder"] = "ClaimDate desc"; 
        ViewState["SortOrderDesc"] = "תאריך תביעה בסדר יורד";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["FDclPageSize"] = ConfigurationManager.AppSettings["PageSize"];  
        ViewState["FDclPagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        gvClaimsList.PageSize = int.Parse(ViewState["FDclPageSize"].ToString());
        
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);

        GetSearchFiltersData();
        GetClaimsList();
        ClearFields();
    }

    private void ClearFields()
    {

        inpTZNumber.Text = "";
        inpLastName.Text = "";
        inpLastName.Enabled = true;
        inpFirstName.Text = "";
        inpFirstName.Enabled = true;
        inpClaimNo.Text = "";
        lblMessage.Text = "";

        inpIsClaimAggravated.Checked = false;

        inpClaimTypes.SelectedIndex = 0;
        inpClaimersList.SelectedIndex = 0;
        inpClaimeStatus.SelectedIndex = 0;

        inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");

        SetDataOnGrid();
    }


    protected void gvClaimsList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
            return;
        }

        Label lblTzNumber = (Label)e.Row.FindControl("lblTZNumber");
        Label lblClaimId = (Label)e.Row.FindControl("lblClaimID");
        Label lblFormType = (Label)e.Row.FindControl("lblFormType");
        Label lblClaimStatus = (Label)e.Row.FindControl("lblClaimStatus");

        Literal literalClaims = (Literal)e.Row.FindControl("LiteralClaims2");
        HyperLink lnkDiagnosInfo = (HyperLink)e.Row.FindControl("lnkDiagnosInfo");

        HyperLink lnkOpenClaim = (HyperLink)e.Row.FindControl("lnkOpenClaim");

        lnkOpenClaim.Attributes.Add("onclick", "return GB_showCenter('פרטי תביעה', this.href,810,1000)");

        string attribKeyVal = 
            "FDClaimForm.aspx?PID=" + lblTzNumber.Text + "&ClaimID=" + lblClaimId .Text + "&ClaimType=" + lblFormType.Text + "&ClaimStatus=" + lblClaimStatus.Text + "";
        
        lnkOpenClaim.Attributes.Add("href", attribKeyVal);
    }

    protected void GetClaimsList()
    {
        blFDClaimsManage bl = new blFDClaimsManage();

        DateTime fromDate;
        DateTime toDate;

        var isFromDateValid = DateTime.TryParse(inpFromDate.Text, out fromDate);
        var isToDateValid = DateTime.TryParse(inpToDate.Text, out toDate);


        if (!isFromDateValid || !isToDateValid)
        {
            if (!isFromDateValid)
            {
                inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
                inpFromDate.DataBind();
            }
            
            if (!isToDateValid)
            {
                inpToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                inpToDate.DataBind();
            }

            return;
        }


        Session["FDClaimsList"] = bl
            .GetClaimsList(
                Session["HospBLCode"].ToString(), 
                inpClaimNo.Text,
                inpClaimTypes.SelectedIndex.ToString(),
                inpClaimeStatus.SelectedIndex.ToString(),
                inpClaimersList.SelectedValue,
                inpFirstName.Text,
                inpLastName.Text,
                (DateTime.Parse(inpFromDate.Text)).ToString(CultureInfo.InvariantCulture),
                (DateTime.Parse(inpToDate.Text).AddDays(1)).ToString(CultureInfo.InvariantCulture),
                inpIsClaimAggravated.Checked ? "1" : "0"
            );

        SetDataOnGrid();

    }

    protected void GetSearchFiltersData()
    {
        if (Session["UserMosad"] == null)
        {
            SessionCheck();
        }

        var unitCode = Session["UserMosad"];
        blFDClaimsManage objClaims = new blFDClaimsManage();
        DataSet filtersComboDataSet = objClaims
            .GetSearchFiltersData(int.Parse(unitCode.ToString()));

        ViewState["ClaimersList"] = filtersComboDataSet.Tables["ClaimersList"];
        ViewState["ClaimTypes"] = filtersComboDataSet.Tables["ClaimTypes"];
        ViewState["ClaimStatusesList"] = filtersComboDataSet.Tables["ClaimStatusesList"];

        inpClaimTypes.DataSource = ViewState["ClaimTypes"];
        inpClaimTypes.DataBind();
        inpClaimersList.DataSource = ViewState["ClaimersList"];
        inpClaimersList.DataBind();
        inpClaimeStatus.DataSource = ViewState["ClaimStatusesList"];
        inpClaimeStatus.DataBind();
    }


    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult;
        //string filterTxt = "";
        if (Session["FDClaimsList"] == null)
        {
            vResult = new DataView();
        }
        else
        {
            vResult = 
                new DataView((DataTable) Session["FDClaimsList"]) 
                {
                    Sort = ViewState["SortOrder"].ToString(),
                    RowFilter = ""
                };

            if (inpTZNumber.Text.Length > 0)
            {
                vResult.RowFilter = "Convert(TZNumber, 'System.String') LIKE '%" + inpTZNumber.Text + "%'";
            }
        }

        gvClaimsList.DataSource = vResult;
        gvClaimsList.DataBind();

        if (gvClaimsList.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " תביעות ";// + filterTxt;
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו תביעות";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }

        int pageNumber = vResult.Count / int.Parse(ViewState["FDclPageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["FDclPageSize"].ToString()) > 0)
            pageNumber++;
        ViewState["TotalPageQty"] = pageNumber;

        //PAGE NUMBERING
        int pageSize = int.Parse(ViewState["FDclPagesinList"].ToString());

        int fromPage = pageSize * ((gvClaimsList.PageIndex) / pageSize);
        int toPage = pageSize + pageSize * ((gvClaimsList.PageIndex) / pageSize); 

        if (toPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            toPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (gvClaimsList.PageIndex > 0)
            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        if (gvClaimsList.PageIndex > 0)
        {
            if (gvClaimsList.PageIndex % pageSize == 0 && gvClaimsList.PageIndex == fromPage) //first page in set 
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (fromPage - pageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvClaimsList.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        for (int i = fromPage; i < toPage; i++)
        {
            int realPage = i + 1;
            if (gvClaimsList.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + realPage + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + realPage + "</a>&nbsp;&nbsp;";
        }

        if (gvClaimsList.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (gvClaimsList.PageIndex % pageSize == 0 && gvClaimsList.PageIndex > fromPage)
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + toPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvClaimsList.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        if (gvClaimsList.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + pageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";

        //set text for paging 
        int currentPage = gvClaimsList.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + currentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + pageNumber + "</span>";
    }

    protected void btnPaging_Click(object sender, EventArgs e)
    {
        //gvClaimsList.SelectedIndex = -1;
        int currentPage = int.Parse(hidPageCode.Value);
        if (currentPage < 0)
            gvClaimsList.PageIndex = 0;
        else if (currentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            gvClaimsList.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["FDclPagesinList"].ToString());
        else
        {
            if (gvClaimsList.PageIndex - currentPage == int.Parse(ViewState["FDclPagesinList"].ToString())) //change page 
                gvClaimsList.PageIndex--;
            else
                gvClaimsList.PageIndex = currentPage;
        }

        SetDataOnGrid();
    }

    protected void gvClaimsList_PageIndexChanged(object sender, EventArgs e)
    {
        //int i = e.GetHashCode();
    }

    protected void gvClaimsList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvClaimsList.PageIndex = e.NewPageIndex;
        // int i = e.GetHashCode();
    }

    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align:center";

        if (inpTZNumber.Text.Trim().Length == 0 
            ||
            string.IsNullOrWhiteSpace(inpTZNumber.Text.Trim().Replace(" ", "")))
        {
            inpFirstName.Text = "";
            inpFirstName.Enabled = true;
            inpLastName.Text = "";
            inpLastName.Enabled = true;
            return;
        }

        if (Utils.isLong(inpTZNumber.Text))
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblPatient = objblSysTablesGeneral
                .GetPatientProperties(long.Parse(inpTZNumber.Text)).Tables[0];

            if (tblPatient.Rows.Count > 0)
            {
                inpFirstName.Text = tblPatient.Rows[0]["FirstName"].ToString();
                inpFirstName.Enabled = false;
                inpFirstName.DataBind();

                inpLastName.Text = tblPatient.Rows[0]["LastName"].ToString();
                inpLastName.Enabled = false;
                inpLastName.DataBind();
                inpTZNumber.Text = tblPatient.Rows[0]["TZNumber"].ToString();

            }
            else
            {
                ViewMessage();
                lblMessage.Text = "ת.ז. לא נכונה ";
                inpTZNumber.Text = "";

            }
        }
        else
        {
            ViewMessage();
            lblMessage.Text = "ת.ז. שגויה. אנא הזן מספר תקין";
        }
        inpTZNumber.Focus();
    }

    private void ViewMessage()
    {
        divMessage.Attributes["style"] = 
            "position:absolute;top:200px;left:450px;display:inline;text-align:center";
    }



    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        GetClaimsList();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetClaimsList();
    }

    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
        {
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
        blSecurity sessionTest = new blSecurity();
        var sessionResult = sessionTest
            .CheckSession(Session.SessionID, Session["ClientIP"].ToString(),true);

        if (sessionResult <= 0)
        {
            return;
        }

        Session.Abandon();
        try
        {
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
        catch
        {
            Response.Redirect("../MainSite/LoginPage.aspx");
        }
        
    }

    private bool CheckDates()
    {
        string error = "";

        try
        {
            if (DateTime.Parse(inpFromDate.Text) > DateTime.Parse(inpToDate.Text))
                error += error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                error += error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
        }
        catch
        {
            error += error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (error.Trim().Length <= 0)
        {
            return true;
        }

        ViewMessage();
        lblMessage.Text = error;
        return false;
    }


    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);
        Log.WriteLog(
            Session["UserName"].ToString(), 
            Session["UserFullName"].ToString(), 
            Session.SessionID, 
            Session["ClientIP"].ToString(), 
            201, 
            0, 
            blSecurity.objQueryParams);
    }


    protected void gvClaimsList_OnSorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils
            .SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils
            .GetSortColumnName(gvClaimsList, e.SortExpression, ViewState["SortOrder"].ToString());
        SetDataOnGrid();
    }


    protected void btnClaimCreate_Click(object sender, EventArgs e)
    {
        ToggleByButtonPressNewClaimArea();
    }


    public void ToggleByButtonPressNewClaimArea()
    {
        btnClaimCreate.Visible = !btnClaimCreate.Visible;
        FDCreateClaimPanel.Visible = !FDCreateClaimPanel.Visible;
        ClaimPanel.Visible = !ClaimPanel.Visible;

    }
}