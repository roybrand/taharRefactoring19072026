using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using DALLibrary.DataSets;

public partial class FisrtDepartment_FDUnitsPatientsList : System.Web.UI.Page
{
    //bool bShow;
    protected void Page_Load(object sender, EventArgs e)
    {
       
        SessionCheck();
        if (Session["DisplayLoginMessage"] != null)
        {
            if (Session["DisplayLoginMessage"].ToString() == "1")
            {
                if (!(Session["LoginMessage"] == null))
                {
                    lblMessage.Text = Session["LoginMessage"].ToString();
                    divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:normal;text-align: right;";
                    Session["LoginMessage"] = "";
                }
                else
                {
                    divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align: center;";
                }
                Session["DisplayLoginMessage"] = 0;
            }
            else
            {
                divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align: center;";
            }
        }
        if (Session["vClaimType"] == null)
        {
            Session["vClaimType"] = 1;
        }

        if (!IsPostBack)
        {
            WriteToLog();

            ViewState["SortOrder"] = "HospitalDiagnoses desc , BackGroundDiagnoses desc ";
            ViewState["SortOrderDesc"] = "תאריך תביעה בסדר יורד";
            ViewState["FDPageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
            ViewState["FDPagesinList"] =  ConfigurationManager.AppSettings["PagesinList"];
            gvBituachLeumiPatients.PageSize = int.Parse(ViewState["FDPageSize"].ToString());

            string sUnit = inpUnit.SelectedValue;
            FDClaimPatient bl = new FDClaimPatient();
            //old version of Units WS
            //DataTable tUnitsList = bl.getUnitsList(Session["ChameleonHospID"].ToString());
            // new WS
            string ErrorMessage = "";

            DataSet dsResult = bl.GetDepartsListByHosp(int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage, User.Identity.Name);
            if (dsResult!=null && dsResult.Tables.Count > 0)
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

                int MosadType = 0;
                int.TryParse(Session["MosadType"].ToString(), out MosadType);

                DataTable tClaimTypes = new blFDClaimsManage().getClaimTypes(MosadType);
                inpClaim.DataSource = tClaimTypes;
                inpClaim.DataTextField = "FormTypeDesc";
                inpClaim.DataValueField = "FormType";
                inpClaim.DataBind();

                Session["tClaimTypes"] = tClaimTypes;

                hidClaimType.Value = Session["vClaimType"].ToString();
                if (hidClaimType.Value.Length > 0)
                    inpClaim.SelectedValue = hidClaimType.Value;
                else
                    hidClaimType.Value = inpClaim.SelectedValue;

                if (Session["UnitCodeCam"] != null && Session["UnitCodeCam"].ToString() != "0" && inpUnit.SelectedValue != Session["UnitCodeCam"].ToString())
                {
                    inpUnit.SelectedValue = Session["UnitCodeCam"].ToString();
                    inpUnit_SelectedIndexChanged(inpUnit, null);
                }
                if (Session["FDPageIndex"] != null && Session["FDPageIndex"].ToString() != "0")//)
                {
                    hidPageCode.Value = Session["FDPageIndex"].ToString();
                    btnPaging_Click(btnPaging, null);
                }
            }
            else if( ErrorMessage.Length > 0)
            {
                lblSearchResult.Text = ErrorMessage;
            }
        }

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
            string AttribKeyVal = "FDClaimForm.aspx?PID=" + lblIDCard.Text + "&ClaimID=0&ClaimType=" + inpClaim.SelectedValue +
                "&UnitCodeCam=" + inpUnit.SelectedValue + "&UnitNameCam=" + (inpUnit.SelectedValue == "0" ? "לא באשפוז" : inpUnit.SelectedItem.Text) +
                "&Admission_No=" + lblAdmissionNo.Text + "&Aggravation=0"+ "&HospitalInDate="+HospInDate;  // + cbAggravation;
            lnkOpenClaim.Attributes.Add("href", AttribKeyVal);            
            //}
        }
    }

    protected bool docFound(string TZNumber, out string[] sendDate)
    {
        bool res = false;
        sendDate = new String[2] { "", "" };

        blFDClaimsManage bl = new blFDClaimsManage();
        DataTable tbl = bl.getPatientReqDocByID(TZNumber, Session["ChameleonHospID"].ToString());
        if (tbl != null && tbl.Rows.Count > 0)
        {
            DataRow drow = tbl.Rows[0];
            sendDate[0] = drow["ClaimDate"].ToString();
            if (sendDate[0] != "")
            {
                sendDate[0] = sendDate[0].Substring(0, 10);
                sendDate[1] = drow["MosadName"].ToString();
            }
            res = true;
        }
        return res;
    }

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

    protected void inpClaim_SelectedIndexChanged(object sender, EventArgs e)
    {
        hidClaimType.Value = inpClaim.SelectedValue;
        Session["vClaimType"] = inpClaim.SelectedValue;

        //gvBituachLeumiPatients.PageIndex = 0;
        SetDiagnosisForClaimType(inpClaim.SelectedValue);
        string sUnit = inpUnit.SelectedValue;
        int PageIndex = gvBituachLeumiPatients.PageIndex;
        ClearFields();
        inpUnit.SelectedValue = sUnit;
        //inpUnit_SelectedIndexChanged(inpUnit, null);
        gvBituachLeumiPatients.PageIndex = PageIndex;
        if (inpUnit.SelectedValue != "0")
        {
            GetPatientsInHospByUnit();
            btnPaging_Click(btnPaging, null);
        }
    }

    private void SetDiagnosisForClaimType(string ClaimID)
    {
        if( Session["DiagnosisForClaim"]==null 
            || 
            (Session["DiagnosisForClaim"]!=null && !((DataTable)Session["DiagnosisForClaim"]).Rows[0]["FormType"].ToString().Equals(ClaimID))
            )
            Session["DiagnosisForClaim"] = new blFDClaimsManage().getClaimDiagnosis(ClaimID);
    }

    protected void inpUnit_SelectedIndexChanged(object sender, EventArgs e)
    {
        gvBituachLeumiPatients.PageIndex = 0;
        lblPatient.Text = "";
        inpTZNumber.Text = "";

        Session["UnitCodeCam"] = inpUnit.SelectedValue;
        Session["UnitNameCam"] = inpUnit.SelectedItem.Text;
        if (inpUnit.SelectedValue != "0")
        {
            GetPatientsInHospByUnit();
            SetDataOnGrid();
        }
        else
        {
            lblSearchResult.Text = "";
            ltrPages.Text = "";
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            gvBituachLeumiPatients.DataSource = null;
            gvBituachLeumiPatients.DataBind();
        }
    }

    private void GetPatientsInHospByUnit()
    {
        string sUnit = inpUnit.SelectedValue;
        FDClaimPatient bl = new FDClaimPatient();
        // olde WS version 
       // DataSet dsPatientByUnit = (sUnit != "0" ? bl.getPatientByUnitName(sUnit, Session["ChameleonHospID"].ToString()) : new DataSet());
        //  new WS 22/02/2022 Igor
        string ErrorMessage = "";
        DataSet dsPatientByUnit= (sUnit != "0" ? bl.GetPatientsByDepart(int.Parse(sUnit),0, int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage, User.Identity.Name) : new DataSet());

        if (dsPatientByUnit.Tables.Count==2)
        {
            Session["FDPatientsInHosp"] = SetDataTables(dsPatientByUnit);
        }
        else
        {
            if (ErrorMessage.Length > 0)
                 lblSearchResult.Text = ErrorMessage;
            
            Session["FDPatientsInHosp"] = null;// dsPatientByUnit.Tables[0];
            Session["FDPatientsDiag"] = null;// dsPatientByUnit.Tables[1];
        }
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
        //DataTable PatientsDiag = dsPatientByUnit.Tables[1];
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
            if (vPatientsDiagForClaim.Count > 0) dr["BackGroundDiagnoses"] = "v";

            vPatientsDiagForClaim.RowFilter = "Patient=" + dr["Patient"].ToString() + " and Admission_No='" + dr["Admission_No"].ToString() + "' and Field in(2,3)";
            if (vPatientsDiagForClaim.Count > 0) dr["HospitalDiagnoses"] = "v";
        }

        return dsPatientByUnit.Tables[0];
    }

    private DataTable GetPatientInHospByID(string sTZ)
    {
        //FDClaimPatient bl = new FDClaimPatient();
        // old WS version 
       
        // DataSet dsPatientInHospByID = new FDClaimPatient().getPatientInHospByIDCard(sTZ, Session["ChameleonHospID"].ToString());

        //  new WS 22/02/2022 Igor
        FDClaimPatient bl = new FDClaimPatient();
        string ErrorMessage = "";
        DataSet dsPatientInHospByID=bl.GetPatientsByDepart(0, long.Parse(sTZ), int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage, User.Identity.Name);

        if (dsPatientInHospByID.Tables.Count==2)
        {
            return SetDataTables(dsPatientInHospByID);
        }
        else
        {
            if (ErrorMessage.Length > 0)
                lblSearchResult.Text = ErrorMessage;
            Session["FDPatientsInHosp"] = null;// dsPatientInHospByID.Tables[0];
            Session["FDPatientsDiag"] = null;// dsPatientInHospByID.Tables[1];
        }
        return new DataTable();
    }

    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult;
        if (Session["FDPatientsInHosp"] == null)
        {
            vResult = new DataView();
        }
        else
        {
            vResult = new DataView(((DataTable)Session["FDPatientsInHosp"]));
            vResult.Sort = ViewState["SortOrder"].ToString();
        }

        //vResult.Sort = ViewState["SortOrder"].ToString();
        gvBituachLeumiPatients.DataSource = vResult;
        gvBituachLeumiPatients.DataBind();
        //lnkPrint.Visible = grdResult.Rows.Count > 0;

        if (gvBituachLeumiPatients.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Table.Select("HospitalDiagnoses='v' or BackGroundDiagnoses='v'").Length + " זכאים מתוך " + vResult.Count + " מטופלים במחלקה ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblSearchResult.Text = inpTZNumber.Text.Length > 0 ? "לא נמצא המטופל" : "לא נמצאו מטופלים במחלקה המבוקשת";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }

        int PageNumber = vResult.Count / int.Parse(ViewState["FDPageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["FDPageSize"].ToString()) > 0)
            PageNumber++;
        ViewState["TotalPageQty"] = PageNumber;

        //PAGE NUMBERING
        int PageSize = int.Parse(ViewState["FDPagesinList"].ToString());

        int FromPage = PageSize * ((gvBituachLeumiPatients.PageIndex) / PageSize);
        int ToPage = PageSize + PageSize * ((gvBituachLeumiPatients.PageIndex) / PageSize); ;
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (gvBituachLeumiPatients.PageIndex > 0)
            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        if (gvBituachLeumiPatients.PageIndex > 0)
        {
            if (gvBituachLeumiPatients.PageIndex % PageSize == 0 && gvBituachLeumiPatients.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvBituachLeumiPatients.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (gvBituachLeumiPatients.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        }

        if (gvBituachLeumiPatients.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (gvBituachLeumiPatients.PageIndex % PageSize == 0 && gvBituachLeumiPatients.PageIndex > FromPage)
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (gvBituachLeumiPatients.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        if (gvBituachLeumiPatients.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        //set text for paging 
        int CurrentPage = gvBituachLeumiPatients.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }

    protected void btnPaging_Click(object sender, EventArgs e)
    {
        //gvBituachLeumiPatients.SelectedIndex = -1;
        int CurrentPage = int.Parse(hidPageCode.Value);
        if (CurrentPage < 0)
            gvBituachLeumiPatients.PageIndex = 0;
        else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            gvBituachLeumiPatients.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["FDPagesinList"].ToString());
        else
        {
            if (gvBituachLeumiPatients.PageIndex - CurrentPage == int.Parse(ViewState["FDPagesinList"].ToString())) //change page 
                gvBituachLeumiPatients.PageIndex--;
            else
                gvBituachLeumiPatients.PageIndex = CurrentPage;
        }
        Session["FDPageIndex"] = gvBituachLeumiPatients.PageIndex;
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

    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        trNoRowsMesage.Visible = false;
        inpUnit.SelectedValue = "0";
        gvBituachLeumiPatients.PageIndex = 0;
        gvBituachLeumiPatients.DataSource = null;
        gvBituachLeumiPatients.DataBind();
        ltrPages.Text = "";
        lblResultMsg.Text = "";
        tblPaging.Visible = false;


        
        long TZNumber = 0;
        long.TryParse(((TextBox)sender).Text, out TZNumber);
        lblPatient.Text = "";
        string ErrorMessage = "";
        if (TZNumber==0)
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.Text = "ת.ז. שגויה. נא להזין מספר תקין";
        }
       
        else
        {

            // check TZ in DemographyInfo
            var objDemographyInfo = new DemographyInfo(
                Session["UserName"].ToString(), 
                Session["UserDomain"].ToString(), 
                Session["UserPass"].ToString()); 

            DataRow tmpRow = objDemographyInfo
                .GetPacientInformation(TZNumber, int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
            if (tmpRow == null && int.Parse(Session["MosadType"].ToString()) == 2)
            {
                ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                tmpRow = objATDInfo.GetPacientInformation(TZNumber, int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
            }

            if (tmpRow != null)
            {   // TZ ok!

               
                DataTable dtInHosp = GetPatientInHospByID(TZNumber.ToString());
                if (dtInHosp.Rows.Count == 0)
                {
                    //dtInHosp.Columns.Add(new DataColumn("Patient",  typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Id_Num", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("First_Name", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Last_Name", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Gender_Text", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("AgeYearFloat", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Hospital", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Admission_No", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("BackGroundDiagnoses", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("HospitalDiagnoses", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("cDiagnoses", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("UnitName", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Unit", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Num_days", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Gender", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Birth_Date", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Room_Name", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Room_Code", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("Admission_Date", typeof(string))); 
                    dtInHosp.Columns.Add(new DataColumn("SW_Contact", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("UnitCodeCam", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("UnitNameCam", typeof(string)));
                    dtInHosp.Columns.Add(new DataColumn("SBikoret", typeof(string)));
                    DataRow newRow = dtInHosp.NewRow();
                    newRow["Id_Num"] = TZNumber.ToString();
                    newRow["SBikoret"] = tmpRow["SifratBikoret"].ToString();
                    newRow["First_Name"] = tmpRow["FirstName"];
                    newRow["Last_Name"] = tmpRow["LastName"];
                    newRow["Gender_Text"] = tmpRow["Sex"];
                    newRow["AgeYearFloat"] = float.Parse(((DateTime.Now - (DateTime)tmpRow["BirthDate"]).TotalDays / 365.0).ToString("N2"));
                    //newRow["EncounterDate"] = tmpRow[""];
                    newRow["Hospital"] = ""; 
                    newRow["Admission_No"] = ""; // tmpRow[""];
                    newRow["BackGroundDiagnoses"] = ""; // tmpRow[""];
                    newRow["HospitalDiagnoses"] = ""; // tmpRow[""];
                    newRow["UnitName"] = "לא נמצא בבית החולים";
                    newRow["Unit"] = 0; // tmpRow[""];
                    newRow["Num_days"] = 0; // tmpRow[""];
                    newRow["Gender"] = tmpRow["Sex"].ToString().Equals("ז") ? "1" : tmpRow["Sex"].ToString().Equals("נ") ? "2" : "0";
                    newRow["Birth_Date"] = tmpRow["BirthDate"].ToString().Substring(0, 10);
                    //newRow["Room_Code"] = tmpRow[""];
                    //newRow["Room_Name"] = tmpRow[""];
                    newRow["Admission_Date"] = DateTime.Now;
                    newRow["SW_Contact"] = "לא"; // tmpRow[""];
                    dtInHosp.Rows.Add(newRow);

                }
                Session["FDPatientsInHosp"] = dtInHosp;

                SetDataOnGrid();
                inpUnit.SelectedValue = dtInHosp.Rows[0]["Unit"].ToString();

                Session["TZNumberFull"] = TZNumber.ToString() + tmpRow["SifratBikoret"].ToString();
                lblPatient.Text = tmpRow["FirstName"].ToString() + ' ' + tmpRow["LastName"].ToString();

            }
            else
            {
                trNoRowsMesage.Visible = true;
                if (ErrorMessage.Length > 0)
                {
                    lblSearchResult.Text = ErrorMessage;
                }
                else
                    lblSearchResult.Text = "ת.ז. שגויה. ";
            }
        }


    }

    private string GetClaimsList(DataTable dt)
    {
        String sClimesList = "",strTitle="";
        sClimesList += "<div dir='rtl'>";
        foreach(DataRow dr in dt.Select("", "ClaimDate desc")) //dt.Rows
        {
            strTitle = "<span class='tooltiptext'>" + (dr["IsCurrentMosad"].ToString().Equals("1")?"": "נוצר ב-<u><b>" + dr["MosadName"].ToString()+ "</b></u> ע\"י " + dr["UserName"].ToString() + "</br>\n")
                +"סטאטוס  : "+ dr["ClaimStatusDesc"].ToString() + "</br>\n"
                + "מסמך תביעה : "+ dr["ClaimDoc"].ToString() + "</br>\n"
                + "מסמך נלווה : "+ dr["MedicalDoc"].ToString()+ "</br>\n"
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
                sClimesList += " </A>"+strTitle+"</span></br>";
            }
            else
            {
                sClimesList += "<span " + "class=\"tooltip\"  CssClass=\"MapFather\">";
                sClimesList += "<IMG id=\"imgDoc" + dr["ClaimID"] + "\" style=\"BORDER - LEFT - WIDTH: 0px; BORDER - RIGHT - WIDTH: 0px; BORDER - BOTTOM - WIDTH: 0px; BORDER - TOP - WIDTH: 0px\" src=\"../SitePics/flag_" + (int.Parse(dr["ClaimStatus"].ToString()) < 90 ? "green" : "red") + ".png\">";
                sClimesList += "&nbsp;&nbsp;";
                sClimesList += dr["FormTypeDesc"] + " - " + DateTime.Parse(dr["ClaimDate"].ToString()).ToString("HH:mm dd/MM/yyyy") + "";
                sClimesList += strTitle+"</span>" + "</br>";
            }
            //sClimesList += "<div>";
            //sClimesList += "</div>";
        }
        sClimesList += "</div>";

        return sClimesList;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        ViewState["SortOrder"] = "HospitalDiagnoses desc , BackGroundDiagnoses desc ";
        ViewState["SortOrderDesc"] = "תאריך תביעה בסדר יורד";
    }

    private void ClearFields()
    {
        inpUnit.SelectedValue = "0";
        lblSearchResult.Text = "";
        ltrPages.Text = "";
        lblResultMsg.Text = "";
        tblPaging.Visible = false;
        gvBituachLeumiPatients.DataSource = null;
        gvBituachLeumiPatients.DataBind();
        lblPatient.Text = "";
        inpTZNumber.Text = "";
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        if (Session["ChameleonHospID"].ToString().Trim().Length==0)   //  check if not hospital user
            Response.Redirect("../FirstDepartment/FDClaimsList.aspx");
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
        blSecurity.CreateStructObject(0);
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 200, 0, blSecurity.objQueryParams);
    }


    protected void gvBituachLeumiPatients_OnSorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils
            .SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils
            .GetSortColumnName(gvBituachLeumiPatients, e.SortExpression, ViewState["SortOrder"].ToString());
        SetDataOnGrid();
    }

}