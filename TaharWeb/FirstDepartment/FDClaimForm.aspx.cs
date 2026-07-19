using BLLibrary;
using DALLibrary.DataSets;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Web;
using System.Data.SqlClient;
using Tahar.Utilities.LoginManagment;
using System.Linq;
using System.Web.UI;


public partial class FDClaimForm : System.Web.UI.Page
{
    blFDClaimsManage bl;
    //dsFDClaims.FD_ClaimsToBLRow ClaimDetailsRow;
    FDClaimsDetails FDParams;
    public string ExtraDetailsContent = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        //divSendWin.Attributes["style"] = "position:absolute;width:500px;height:170px;display:none; right: 100px;top:200px";
        divPBSendForms.Attributes["style"] = "position:absolute;width:720px;display:none;left :10px;top:150px";
        if (!IsPostBack)
        {
            blFDClaimsManage blCm = new blFDClaimsManage();

            //Session["UserMosadName"] this is Mahoz
            if (Session["UserMosadName"] != null && Request.QueryString["MachozCategoryValueChosen"] != null)
            {
                DataTable tbl = blCm.Get_machoz_CategoryDesc_ByCategory(Convert.ToInt32(Request.QueryString["MachozCategoryValueChosen"]));

                string MachozCategoryDescChosen = tbl.Rows.Count > 0 ? tbl.Rows[0]["Machoz_Category_desc"].ToString() : "";
                ExtraDetails.Text = Session["UserMosadName"].ToString() + " " + MachozCategoryDescChosen;
            }
            else
            {
                DataSet dset = blCm.GetMachozCategoryDesc_MosadName(Convert.ToInt32(Request.Params["ClaimID"]), Convert.ToInt32(Request.Params["PID"]));

                if (dset != null)
                {
                    if (dset.Tables.Count >= 2)
                    {
                        ExtraDetails.Text = dset.Tables[0].Rows[0]["Machoz_Category_desc"].ToString() + " " + dset.Tables[1].Rows[0]["MosadName"].ToString();
                    }
                }



            }



            WriteToLog();
            divClaims.Visible = false;
            Session["CurrPatientID"] = "0";
            ViewState["HospitalInDate"] = "01/01/1900";
            //string strFDTempPDFFiles = FDClaimsDetails.FDTempPDFFiles;

            //FDParams = new FDClaimsDetails();
            //string strFDTempPDFFiles = FDParams.FDTempPDFFiles;

            hdnUserName.Value = Session["UserName"].ToString();

            //if(hdnClaimID.Value == "0") New Claim
            if (Request.QueryString["returnFromClaimForm"] != null)
            {
                Session["ReturnFromClaimForm"] = true;
            }
            else
            {
                Session["ReturnFromClaimForm"] = false;
            }
            if (FormSaved.Value != "1")
            {
                Session["FormSaved"] = "0";
            }

            if (Request.QueryString["PID"] != null)
                hdnPatientID.Value = Request.QueryString["PID"].ToString();

            if (Request.QueryString["ClaimID"] != null)
                hdnClaimID.Value = Request.QueryString["ClaimID"].ToString();

            AllowAttachments(!hdnClaimID.Value.Equals("0") && !hdnClaimID.Value.Equals(""));    // set upload file panel 

            if (Request.QueryString["ClaimType"] != null)
                hdnClaimType.Value = Request.QueryString["ClaimType"].ToString();

            if (Request.QueryString["Aggravation"] != null)
                hdnAggravation.Value = Request.QueryString["Aggravation"].ToString();

            if (Request.QueryString["AdmissionNo"] != null)
                hdnAdmissionNo.Value = Request.QueryString["AdmissionNo"].ToString();

            if (Request.QueryString["UnitCodeCam"] != null)
                hdnUnitCodeCam.Value = Request.QueryString["UnitCodeCam"].ToString();

            if (Request.QueryString["UnitNameCam"] != null)
                hdnUnitNameCam.Value = Request.QueryString["UnitNameCam"].ToString();

            if (Request.QueryString["ClaimStatus"] != null && hdnClaimStatus.Value.Equals("0"))
                hdnClaimStatus.Value = Request.QueryString["ClaimStatus"].ToString();

            if (Request.QueryString["HospitalInDate"] != null && hdnClaimStatus.Value.Equals("0"))
                ViewState["HospitalInDate"] = Request.QueryString["HospitalInDate"].ToString();

            //|| (Session["selectedClaimValue"].ToString()!="" && Session["selectedUnitValue"].ToString()!=""))


            if (hdnPatientID.Value != "" && hdnClaimType.Value != "")
            {


                bl = new blFDClaimsManage();
                //get data for ddls

                Session["ClaimFormData"] = GetClaimFormLists();
                set_ddlRelationshipData();
                set_ddlFormTypeData();
                //set_ddlClaimStatusData();
                set_ddlCitiesData();
                set_ddlDocumentsTypeData();

                getClaimFormDetails();
                hidClaimFormUrl.Value = FDClaimPatient.ClaimFormUrl;
                hidClaimForm.Value = "T2668.pdf";     // Aggravation form file name 
            }
            else
                DisableTheForm();//form1.Attributes.Add("disabled", "disabled");

            trSpecDocs.Visible = Session["MosadType"].ToString().Equals("2"); // for hospitals only 
        }

    }

    private void DisableTheForm()
    {
        //form1.Disabled = true;
        tblMainForm.Disabled = true;
        btnSendFiles.Visible = btnSave.Visible = false;
        AllowAttachments(false);
        tbltdUploadDocs.Visible = lblCreatCalimFirst.Visible = false;
        Label1.Visible = false;
        ddlClaimStatus.Enabled = false;
        txtEventDate.ReadOnly = true;
        txtClaimDate.ReadOnly = true;
        txtTZNumberClaimBy.ReadOnly = true;
        txtLastNameClaimBy.ReadOnly = true;
        txtFirstNameClaimBy.ReadOnly = true;
        ddlRelationship.Enabled = false;
        txtPhoneNumPatient1.ReadOnly = true;
        txtPhoneNumPatient2.ReadOnly = true;
        txtEmail.ReadOnly = true;
        txtStreet.ReadOnly = true;
        txtHouse.ReadOnly = true;
        ddlCities.Enabled = false;
        txtZipCode.ReadOnly = true;
        gvReqDocuments.Enabled = false;
        //FileUpload1.Enabled = false;
        //btnCancelUploadClaim.Enabled = false;
        //FileUpload2.Enabled = false;
        //CancelUploadDoc.Enabled = false;
        //btnSaveFiles.Enabled = false;
        btnExit.Enabled = true;
        btnDownLoadClaimForm.Visible = false;
        cbAggravation.Visible = false;
    }

    private void set_ddlDocumentsTypeData()
    {
        ddlDocumentsType.DataSource = ((DataSet)Session["ClaimFormData"]).Tables["DocumentsType"];
        ddlDocumentsType.DataBind();
    }

    private void set_ddlCitiesData()
    {
        DataSet ds = ((DataSet)Session["ClaimFormData"]);
        DataTable dt = ds.Tables["Cities"];



        dt.DefaultView.Sort = "CityName" + " " + "asc";
        dt = dt.DefaultView.ToTable();

        ddlCities.DataSource = dt; //((DataSet)Session["ClaimFormData"]).Tables["Cities"];
        ddlCities.DataBind();
    }

    private void AllowAttachments(bool isAllow)
    {
        lblCreatCalimFirst.Visible = !isAllow;
        tblUploadDocs.Style["display"] = (isAllow ? "block" : "none");
        lblInfo.Visible = isAllow;
        btnSave.Text = isAllow ? "עדכן תביעה" : "צור תביעה ";
    }

    private DataSet GetClaimFormLists()
    {
        DataSet ClaimFormLists = bl.GetClaimFormLists();

        //ClaimFormLists.Tables[0].TableName = "ClaimStatus";
        ClaimFormLists.Tables[0].TableName = "FormType";
        ClaimFormLists.Tables[1].TableName = "Relationship";
        ClaimFormLists.Tables[2].TableName = "SendingTypes";
        ClaimFormLists.Tables[3].TableName = "Cities";
        ClaimFormLists.Tables[4].TableName = "DocumentsType";

        return ClaimFormLists;
    }

    private void set_ddlClaimStatusData()
    {
        //SELECT ClaimStatus, ClaimStatusDesc FROM dbo.Tbl_FdClaimToBLStatus
        int currClaimStatus = int.Parse(hdnClaimStatus.Value);
        //DataView dvClaimStatus = new DataView(((DataSet)Session["ClaimFormData"]).Tables["ClaimStatus"]);
        //if (hdnClaimID.Value.Equals("0"))
        //    currClaimStatus = 0;
        //else
        //    currClaimStatus = int.Parse(ddlClaimStatus.SelectedValue);

        ddlClaimStatus.DataSource = GetClaimStatusList(currClaimStatus);
        ddlClaimStatus.DataBind();
    }

    private DataTable GetClaimStatusList(int currClaimStatus)
    {
        return new blFDClaimsManage().GetClaimStatusList(currClaimStatus);
    }

    private void set_ddlFormTypeData()
    {
        //SELECT FormType, FormTypeDesc, BLClaimCode FROM dbo.Tbl_FdFormTypes WHERE(FormType > 0)
        ddlFormType.DataValueField = "FormType";
        ddlFormType.DataTextField = "FormTypeDesc";
        ddlFormType.DataSource = ((DataSet)Session["ClaimFormData"]).Tables["FormType"];
        ddlFormType.DataBind();
    }

    private void set_ddlRelationshipData()
    {
        //SELECT RelationshipCode, RelationshipDesc FROM dbo.Tbl_FdRelationToPatient
        ddlRelationship.DataSource = ((DataSet)Session["ClaimFormData"]).Tables["Relationship"];
        ddlRelationship.DataBind();
    }

    private void getClaimFormDetails()
    {
        string idcard = hdnPatientID.Value;
        DataTable ClaimDataRow = new DataTable();

        if (int.Parse(hdnClaimID.Value) > 0)
        {
            //1). FORM
            ClaimDataRow = new blFDClaimsManage()
                .getPatientClaimData(idcard, Session["HospBLCode"].ToString(), int.Parse(hdnClaimType.Value), long.Parse(hdnClaimID.Value));

            tdClaimCreatorUserName.Visible = true;
            lblClaimCreatorUserName.Visible = true;
            lblAllClimesLink.Visible = true;
            lblMosadDesc.Visible = true;

            lblClaimCreatorUserName.Text = ClaimDataRow.Rows[0]["UserName"].ToString();
            ViewState["HospitalInDate"] = ClaimDataRow.Rows[0]["HospitalInDate"].ToString();
            lblMosadDesc.Text = ", " + ClaimDataRow.Rows[0]["MosadName"].ToString();

            set_gvReqDocumentsData();
            SetManualClaimFormFlag(hdnClaimID.Value);
            SetReceipDataFoPBSend(ClaimDataRow.Rows[0]);
            DataTable historyTbl= GetClaimPBSendHistory();
            bool disableButton = ShouldDisablePBSend(historyTbl);
            btnOpenSendWin.Disabled = disableButton;
            if(disableButton)
            {
                btnOpenSendWin.Style["background-color"] = "bfbfbf";
                btnOpenSendWin.Style["color"] = "#666666";

            }
        }
            //2). FILES
        else  // is new 
        {
            string ErrorMessage = "";
            // check TZ in DemographyInfo

            tdClaimCreatorUserName.Visible = false;
            lblClaimCreatorUserName.Visible = false;
            lblAllClimesLink.Visible = false;
            lblClaimCreatorUserName.Text = "";

            if (Session["CurrPatientID"].ToString() == "0")
            {
                DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(idcard), int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
                if (tmpRow == null && int.Parse(Session["MosadType"].ToString()) == 2)
                {
                    ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                    tmpRow = objATDInfo.GetPacientInformation(long.Parse(idcard), int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
                }

                if (tmpRow != null)
                {   // TZ ok!
                    Session["CurrPatientID"] = idcard;

                    // && hdnUnitNameCam.Value != ""
                    if (hdnClaimType.Value != "" && hdnUnitCodeCam.Value != "")
                    {
                        ClaimDataRow = bl.getPatientClaimNew(idcard, Session["HospBLCode"].ToString(), int.Parse(hdnClaimType.Value));
                        ClaimDataRow.Rows[0]["UnitCodeCam"] = int.Parse(hdnUnitCodeCam.Value);
                        ClaimDataRow.Rows[0]["UnitNameCam"] = hdnUnitNameCam.Value;
                    }
                    else
                    {
                        hdnClaimType.Value = Session["selectedClaimValue"].ToString();
                        hdnUnitCodeCam.Value = Session["selectedUnitValue"].ToString();
                        hdnUnitNameCam.Value = Session["selectedUnitText"].ToString();

                        ClaimDataRow = bl.getPatientClaimNew(idcard, Session["HospBLCode"].ToString(), int.Parse(hdnClaimType.Value));
                        ClaimDataRow.Rows[0]["UnitCodeCam"] = int.Parse(hdnUnitCodeCam.Value);
                        ClaimDataRow.Rows[0]["UnitNameCam"] = hdnUnitNameCam.Value;

                    }

                }
                else
                {
                    ViewMessage();
                    if (ErrorMessage.Length > 0)
                    {
                        lblError.Text = ErrorMessage;
                    }
                    else
                        lblError.Text = "ת.ז. לא נכונה ";

                }
            }

        }

        Session["ClaimDataRow"] = ClaimDataRow;

        setControls(ClaimDataRow);
    }

    public string getFileStyle(string DocumentCodeType)
    {
        if (DocumentCodeType == "1")
            return "background-color:aquamarine";
        else if (DocumentCodeType != "1")
            return "background-color:lightskyblue";

        return "";
    }

    private string GetPdfUrl(string sendingStatus, string documentId)

    {

        DataView dv = (DataView)Session["vDocsList"];

        dv.RowFilter = "DocumentID=" + documentId;

        if (dv.Count == 0)

            return "";

        // OT file -> use your OT open flow (this needs a URL endpoint, not JS)

        // If OT opening is only possible via JS (OpenLetterFromOTService),

        // then for OT we should keep the old JS approach OR create an OT handler.

        // For now, return empty so it disables the icon for OT.

        //if (dv[0]["OTFileName"].ToString().Length > 0 && dv[0]["OT_GUID"].ToString().Length > 0)

        //    return "";

        if (sendingStatus == "1")

        {

            string fullPath = dv[0]["FullPath"].ToString();

            string encodedPath = HttpUtility.UrlEncode(fullPath);

            // IMPORTANT: handler path exactly as in your working example

            return ResolveUrl("~/MainSite/PdfHandler.ashx?fullPath=" + encodedPath);

        }

        return "";

    }


    private void set_gvReqDocumentsData()
    {
        long ClaimID = 0;
        long.TryParse(hdnClaimID.Value, out ClaimID);

        DataTable DocsList = new blFDClaimsManage().GetClaimDocuments(ClaimID);


        Session["vDocsList"] = new DataView(DocsList);
        Session["DocsList"] = DocsList;

        DataView dvWaitingToSend = new DataView(DocsList, "SendingStatus=1", "DocumentCodeType", DataViewRowState.CurrentRows);
        Session["dvWaitingToSend"] = dvWaitingToSend;

        //btnSendFiles.Enabled = DocsList.Select("DocumentCodeType=1").Length > 0 && DocsList.Select("SendingStatus=1 and DocumentCodeType<>1").Length > 0
        //    || DocsList.Select("SendingStatus=1 and DocumentCodeType=1").Length > 0 && DocsList.Rows.Count > 1;

        gvReqDocuments.DataSource = new DataView(DocsList, "", "DocumentListOrder", DataViewRowState.CurrentRows); //DocsList.Select("", "DocumentCodeType");
        gvReqDocuments.DataBind();
    }

    private void setControls(DataTable ClaimDataRow)
    {
        if (ClaimDataRow.Rows.Count > 0)
        {


            lblIDCardPatient.Text = ClaimDataRow.Rows[0]["ClaimerSBikoret"].ToString() + " / " + ClaimDataRow.Rows[0]["TZNumber"].ToString();    //ClaimDataRow["IDCard;

            txtLastNamePatient.Text = ClaimDataRow.Rows[0]["LastNamePatient"].ToString();
            txtFirstNamePatient.Text = ClaimDataRow.Rows[0]["FirstNamePatient"].ToString();

            txtTZNumberClaimBy.Text = ClaimDataRow.Rows[0]["TZNumberClaimBy"].ToString();
            txtSBikoret.Text = ClaimDataRow.Rows[0]["ClaimerbySBikoret"].ToString();
            txtLastNameClaimBy.Text = ClaimDataRow.Rows[0]["LastNameClaimBy"].ToString();
            txtFirstNameClaimBy.Text = ClaimDataRow.Rows[0]["FirstNameClaimBy"].ToString();

            txtPhoneNumPatient1.Text = ClaimDataRow.Rows[0]["PhoneNumPatient1"].ToString();
            txtPhoneNumPatient2.Text = ClaimDataRow.Rows[0]["PhoneNumPatient2"].ToString();
            txtEmail.Text = ClaimDataRow.Rows[0]["Email"].ToString();

            txtStreet.Text = ClaimDataRow.Rows[0]["Street"].ToString();
            txtHouse.Text = ClaimDataRow.Rows[0]["House"].ToString();
            if (ClaimDataRow.Rows[0]["CityCode"].ToString().Length > 0)
                ddlCities.SelectedValue = ClaimDataRow.Rows[0]["CityCode"].ToString();
            //txtAddress.Text = ClaimDataRow.Rows[0]["PatientAddress"].ToString();
            txtZipCode.Text = ClaimDataRow.Rows[0]["ZipCode"].ToString();

            //if (!String.IsNullOrEmpty(ClaimDataRow.Rows[0]["RelationshipCode"].ToString()))
            ddlRelationship.SelectedValue = ClaimDataRow.Rows[0]["RelationshipCode"].ToString();

            //if (!String.IsNullOrEmpty(ClaimDataRow.Rows[0]["FormType"].ToString()))
            ddlFormType.SelectedValue = ClaimDataRow.Rows[0]["FormType"].ToString();
            hdnBLClaimCode.Value = ((DataSet)Session["ClaimFormData"]).Tables["FormType"].Select("FormType=" + ClaimDataRow.Rows[0]["FormType"].ToString())[0]["BLClaimCode"].ToString().Trim();
            btnDownLoadClaimForm.Visible = ClaimDataRow.Rows[0]["FormType"].ToString().Equals("3");
            cbAggravation.Visible = (ClaimDataRow.Rows[0]["FormType"].ToString().Equals("3") || ClaimDataRow.Rows[0]["FormType"].ToString().Equals("1") || ClaimDataRow.Rows[0]["FormType"].ToString().Equals("2"));

            //if (!String.IsNullOrEmpty(ClaimDataRow.Rows[0]["ClaimStatus"].ToString()))
            hdnClaimStatus.Value = ClaimDataRow.Rows[0]["ClaimStatus"].ToString();
            set_ddlClaimStatusData();
            ddlClaimStatus.SelectedValue = ClaimDataRow.Rows[0]["ClaimStatus"].ToString();

            txtClaimDate.Text = DateTime.Parse(ClaimDataRow.Rows[0]["ClaimDate"].ToString()).ToString("dd/MM/yyyy");

            txtEventDate.Text = DateTime.Parse(ClaimDataRow.Rows[0]["EventDate"].ToString()).ToString("dd/MM/yyyy");

            lblAge.Text = float.Parse(ClaimDataRow.Rows[0]["CurrentAgePatient"].ToString()).ToString("N2");
            if (float.Parse(lblAge.Text) < 18)
            {
                Age18a.Visible = Age18b.Visible = Age18c.Visible = true;
                divScroll2.Attributes["style"] = "width:100%;height:230px;overflow-y:scroll;vertical-align:top";
            }
            else
            {
                Age18a.Visible = Age18b.Visible = Age18c.Visible = false;
                divScroll2.Attributes["style"] = "width:100%;height:290px;overflow-y:scroll;vertical-align:top";
            }

            lblMirpMahoz.Text = ClaimDataRow.Rows[0]["MirpMahoz"].ToString();
            lblMotherClinic.Text = ClaimDataRow.Rows[0]["MotherClinikDesc"].ToString();

            hdnAggravation.Value = ClaimDataRow.Rows[0]["Aggravation"].ToString();
            hdnUnitCodeCam.Value = ClaimDataRow.Rows[0]["UnitCodeCam"].ToString();
            hdnUnitNameCam.Value = ClaimDataRow.Rows[0]["UnitNameCam"].ToString();
            hdnClaimID.Value = hdnClaimID.Value != "0" && hdnClaimID.Value != "" ? hdnClaimID.Value : ClaimDataRow.Rows[0]["ClaimID"].ToString();
            //Session["CurrReqID"] = hdnClaimID.Value;
            lblContent.Text = (ClaimDataRow.Rows[0]["ClaimID"].ToString() == "0" ? "<B> תביעה חדשה   </B> עבור" : "מספר תביעה: " + ClaimDataRow.Rows[0]["ClaimID"].ToString() + ",  שם ") + " : " + ClaimDataRow.Rows[0]["LastNamePatient"] + " " + ClaimDataRow.Rows[0]["FirstNamePatient"] + ",   ת.ז.: " + ClaimDataRow.Rows[0]["TZNumber"].ToString() + "-" + new FDClaimPatient().TZSB(long.Parse(ClaimDataRow.Rows[0]["TZNumber"].ToString())) + " ";
            //ddlFormType.Enabled = !(gvReqDocuments.Rows.Count > 0);

            cbAggravation.Checked = (hdnAggravation.Value == "1" || cbAggravation.Checked);
            btnDownLoadClaimForm.Enabled = cbAggravation.Checked;

            //cbAggravation.Enabled = ClaimDataRow.Rows[0]["ClaimID"].ToString() == "0";


            trChooseFormType.Visible = true;// hdnAggravation.Value == "1";


            if (hdnClaimStatus.Value.Equals("99") || hdnClaimStatus.Value.Equals("90"))
            {
                DisableTheForm();
            }
            else
            if (ClaimDataRow.Rows[0]["TZNumber"].ToString().Trim().Length > 8)   // larg ID number for non citizens larger than 8 digits for TZ without Check Digit 
            {
                ViewMessage();
                lblError.Text = "לא ניתן להקים תביעה עבור ת.ז. שאינה בפורמט 9 ספרות </br>(8 ספרות + ספרת ביקורת).";
                DisableTheForm();
            }
            else
            {
                blFDClaimsManage objClaim = new blFDClaimsManage();

                if (!objClaim.CheckisHasRightAgeToClaim(int.Parse(ClaimDataRow.Rows[0]["FormType"].ToString()), long.Parse(ClaimDataRow.Rows[0]["TZNumber"].ToString())))
                {
                    ViewMessage();
                    lblError.Text = " לא ניתן ליצור תביעה מסוג  " + ddlFormType.SelectedItem.Text + "<br/>" + " עבור ת.ז. " + lblIDCardPatient.Text + "<br/>" + " עקב חוסר התאמה מבחינת גיל. ";
                    DisableTheForm();
                }
            }


        }
        else
        {
            lblContent.Text = "לא נמצאו נתונים עבור " + hdnPatientID.Value;
            SetTopMessage(true, "שגיאה ביבוא הנתונים, סגור טופס ונסה שנית !");

            validateInput();
            DisableTheForm();
            //
        }
    }

    private void init_all()
    {
        lblMessage.Visible = false;
        ddlFormType.BackColor = System.Drawing.Color.White;
        //ddlClaimStatus.BackColor = System.Drawing.Color.White;
        txtLastNamePatient.BackColor = System.Drawing.Color.White;
        txtFirstNamePatient.BackColor = System.Drawing.Color.White;
        txtClaimDate.BackColor = System.Drawing.Color.White;
        txtEventDate.BackColor = System.Drawing.Color.White;
        txtTZNumberClaimBy.BackColor = System.Drawing.Color.White;
    }

    private bool validateInput()
    {
        bool res = true;
        DateTime tDT;//= new DateTime();
        //CultureInfo.CreateSpecificCulture("fr-FR")
        string strSetTopMessage = "";
        init_all();

        ////סוג טופס 
        //if (ddlFormType.SelectedValue == "0")
        //{
        //    ddlFormType.BackColor = System.Drawing.Color.Yellow;
        //    lblWarn1.Visible = true;
        //    lblDebug.Visible = true;
        //    res = false;
        //}
        //// סטטוס
        //if (ddlClaimStatus.SelectedValue == "0")
        //{
        //    ddlClaimStatus.BackColor = System.Drawing.Color.Yellow;
        //    lblWarn1.Visible = true;
        //    //lblDebug.Visible = true;
        //    res = false;
        //}

        // שם משפחה מקבל גמלה
        if (txtLastNamePatient.Text == "" || txtLastNamePatient.Text == "???")
        {
            txtLastNamePatient.BackColor = System.Drawing.Color.Yellow;
            res = false;
        }
        // שם פרטי מקבל גמלה
        if (txtFirstNamePatient.Text == "" || txtFirstNamePatient.Text == "???")
        {
            txtFirstNamePatient.BackColor = System.Drawing.Color.Yellow;
            res = false;
        }
        // תאריך אירוע
        if (txtEventDate.Text == "" || !DateTime.TryParse(txtEventDate.Text, out tDT))
        {
            txtEventDate.BackColor = System.Drawing.Color.Yellow;
            res = false;
        }
        // תאריך תביעה
        if (txtClaimDate.Text == "" || !DateTime.TryParse(txtClaimDate.Text, out tDT))
        {
            txtClaimDate.BackColor = System.Drawing.Color.Yellow;
            res = false;
        }

        // תעודת זהות הורה
        string sAge = lblAge.Text;
        if (sAge != "")
        {
            float nAge = float.Parse(sAge);
            if (nAge < 18)
            {
                if (txtTZNumberClaimBy.Text == "")
                {
                    txtTZNumberClaimBy.BackColor = System.Drawing.Color.Yellow;
                    strSetTopMessage += "פרטי מגיש התביעה לקטין, ";
                    res = false;
                }
            }
        }

        if (res == false) SetTopMessage(true, "נא להשלים פרטים : " + strSetTopMessage);
        return res;
    }

    private void SetTopMessage(bool isError, string UniqMessage)
    {
        lblMessage.CssClass = isError ? "MapFatherRed" : "MapFatherBlue";
        lblMessage.Text = UniqMessage.Trim().Length > 0 ? UniqMessage : "אנא מלא את השדות החובה";
        lblMessage.Visible = true;
    }

    protected bool isDeletable(object oSendingStatus, object oUserName)
    {
        if (oUserName != null && oUserName.ToString().Equals("taharsvc"))
            return false;

        return (oSendingStatus.ToString() == "0" || oSendingStatus.ToString() == "1") && int.Parse(hdnClaimStatus.Value) < 90;
    }

    protected string isAbsorbed(object oSendingStatus, object oSendDocDesc, object oSendingDate)
    {
        if (oSendingStatus.ToString() != "3")
        {
            return oSendDocDesc.ToString();
        }
        else
        {
            return oSendDocDesc.ToString() + " - " + string.Format("{00: HH:mm dd/MM/yyyy}", oSendingDate);
        }
    }

    protected void btnSaveFiles_Click(object sender, EventArgs e)
    {
        if (getTheFiles())
        {
            set_gvReqDocumentsData();
            FormSaved.Value = "1";
        }
    }

    private bool getTheFiles()
    {
        Boolean file1OK = false; Boolean file2OK = false;
        FDClaimsDetails FDParams;
        FDParams = new FDClaimsDetails();
        String Tempath = FDParams.FDTempPDFFiles;
        String TempathDoc1 = hdnClaimID.Value + "_file_1.pdf", TempathDoc5 = hdnClaimID.Value + "_file_" + ddlDocumentsType.SelectedValue + ".pdf";

        //DataView dvDocsList = new DataView((DataTable)Session["DocsList"]);
        DataView dvDocsList = (DataView)Session["vDocsList"];
        bl = new blFDClaimsManage();

        lblCreatCalimFirst.Text = "";
        if (FileUpload1.HasFile)
        {

            if (FileUpload1.PostedFile.ContentType == "application/pdf")
            {
                TempathDoc1 = Tempath + getFormatFileName(1, dvDocsList);
                FileUpload1.PostedFile.SaveAs(TempathDoc1);
                file1OK = File.Exists(TempathDoc1);
                hdnHasManualClaimForm.Value = "1";
            }
            else
            {
                lblCreatCalimFirst.Text += "סוג הקובץ." + System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName) + " לא מורשה !!<br/>";
                TempathDoc1 = FileUpload1.PostedFile.FileName;
            }


            if (file1OK)
            {
                file1OK = bl.addTempClaimDocument(hdnClaimID.Value, 1, Session["UserName"].ToString(), TempathDoc1);
            }
            else
            {
                lblCreatCalimFirst.Text += "הקובץ " + TempathDoc1 + " לא נשמר !!<br/>";
            }

        }

        if (FileUpload2.HasFile)
        {
            if (FileUpload2.PostedFile.ContentType == "application/pdf")
            {
                string FileName = getFormatFileName(int.Parse(ddlDocumentsType.SelectedValue), dvDocsList);
                FileName = FileExistInGridLogic(FileName);
                TempathDoc5 = Tempath + FileName; FileUpload2.PostedFile.SaveAs(TempathDoc5);
                file2OK = File.Exists(TempathDoc5);
            }
            else
            {
                lblCreatCalimFirst.Text += "סוג הקובץ." + System.IO.Path.GetExtension(FileUpload2.PostedFile.FileName) + " לא מורשה !!<br/>";
                TempathDoc5 = FileUpload2.PostedFile.FileName;
            }
            if (file2OK)
            {
                file2OK = bl.addTempClaimDocument(hdnClaimID.Value, int.Parse(ddlDocumentsType.SelectedValue), Session["UserName"].ToString(), TempathDoc5);
            }
            else
            {
                lblCreatCalimFirst.Text += "הקובץ " + TempathDoc5 + " לא נשמר !!<br/>";
            }
        }


        lblCreatCalimFirst.Visible = (lblCreatCalimFirst.Text.Length > 0);

        return (file1OK | file2OK);
    }

    private string getFormatFileName(int DocType, DataView dvDocsList)
    {
        dvDocsList.RowFilter = "DocumentCodeType=" + DocType;
        int DocNumerator = dvDocsList.Count > 0 ? int.Parse(dvDocsList[0]["MAXTypeDocNum"].ToString()) + 1 : 1;


        string sFilePathFrom = "";//sPDFFiles2; //Server.MapPath(sPDFFiles2);
        DateTime tDT;

        // part1
        // ת.ז. מטופל
        string s1 = hdnPatientID.Value.Trim() + new FDClaimPatient().TZSB(long.Parse(hdnPatientID.Value.Trim()));// with check digit !!!!!!!!!!!!!
        long n1 = long.Parse(s1);
        long template1 = 1000000000;
        long sum1 = template1 + n1;
        string s2 = sum1.ToString();

        string skey1 = s2.Substring(1);

        // part2
        // ת.ז. הורה 
        s1 = txtTZNumberClaimBy.Text.Length > 0 ? txtTZNumberClaimBy.Text.Trim() + txtSBikoret.Text : "0";
        if (float.Parse(lblAge.Text) < 18 && s1 != "")
        {
            n1 = long.Parse(s1);
        }
        else
        {
            n1 = 0;
        }
        template1 = 1000000000;
        sum1 = template1 + n1;
        s2 = sum1.ToString();
        string skey2 = s2.Substring(1);

        // part3 
        // תאריך תביעה 
        s1 = txtClaimDate.Text.Trim();
        string skey3;
        if (DateTime.TryParse(s1, out tDT))
            skey3 = tDT.ToString("ddMMyyyy"); //  s1.Replace(@"/", "");
        else
            return "";

        //// part 5
        // קוד מסמך 
        // 1-תביעה חדשה 
        // 5-מסמך נוסף לתביעה
        string skey5 = DocType.ToString();//ddlDocumentCode.SelectedValue;
        // part 6
        // מקור דיווח
        // 0442 – קוד בית חולים סורוקה
        string skey6 = Session["HospBLCode"].ToString(); // System.Configuration.ConfigurationManager.AppSettings.Get("HospitalCode").ToString();

        //part 7
        // קוד גמלה
        string skey7 = hdnBLClaimCode.Value;

        //// part 4
        //// DocNumerator 
        string skey4 = DocNumerator.ToString();

        sFilePathFrom = String.Format("{0}_{1}_{2}_{3}_{4}_{5}_{6}.pdf", skey1, skey2, skey3, skey5, skey6, skey7, skey4);

        return sFilePathFrom;//details.

    }

    protected void txtTZNumberClaimBy_TextChanged(object sender, EventArgs e)
    {
        txtLastNameClaimBy.Text = "";
        txtFirstNameClaimBy.Text = "";

        string sTZ = ((TextBox)sender).Text;

        string ErrorMessage = "";
        if (!Utils.isLong(sTZ))
        {
            SetTopMessage(true, "ת.ז. שגויה. נא להזין מספר תקין");
        }
        else
        {
            // check TZ in DemographyInfo
            DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString())); // Session["UserPass"].ToString()"Y2ZnJXc0NWZu"
            DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(sTZ), int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
            if (tmpRow == null && int.Parse(Session["MosadType"].ToString()) == 2)
            {
                ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                tmpRow = objATDInfo.GetPacientInformation(long.Parse(sTZ), int.Parse(Session["UserMosadForDemo"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
            }
            if (tmpRow != null)
            {   // TZ ok!
                DataTable ClaimByData;// = new DataTable();

                ClaimByData = new blRequests().GetPersonDemographyData(long.Parse(sTZ)).Tables[0];

                txtFirstNameClaimBy.Text = ClaimByData.Rows[0]["FirstName"].ToString();
                txtLastNameClaimBy.Text = ClaimByData.Rows[0]["LastName"].ToString();
                txtPhoneNumPatient1.Text = ClaimByData.Rows[0]["MobilePhone"].ToString();
                txtPhoneNumPatient2.Text = ClaimByData.Rows[0]["PhoneArea1"].ToString() + "-" + tmpRow["Phone1"].ToString();
                //txtAddress.Text = ClaimByData.Rows[0]["Street"].ToString() + " " + ClaimByData.Rows[0]["House"].ToString() +
                //    ClaimByData.Rows[0]["Entrance"].ToString() +  " ???-" +
                //    ClaimByData.Rows[0]["CityCode"].ToString();  //+ tmpRow["TownDescription"].ToString()
                txtStreet.Text = ClaimByData.Rows[0]["Street"].ToString();
                txtHouse.Text = ClaimByData.Rows[0]["House"].ToString();
                ddlCities.SelectedValue = ClaimByData.Rows[0]["CityCode"].ToString();
                txtZipCode.Text = ClaimByData.Rows[0]["ZipCode"].ToString();

                txtEmail.Text = ClaimByData.Rows[0]["Email"].ToString();
                txtSBikoret.Text = ClaimByData.Rows[0]["SifratBikoret"].ToString();

            }
            else
            {
                if (ErrorMessage.Length > 0)
                {
                    SetTopMessage(true, ErrorMessage);
                }
                else
                    SetTopMessage(true, "ת.ז. " + sTZ + " לא נמצאה !");
            }
        }
    }
    private void SetManualClaimFormFlag(string claimId)
    {
        // default MUST be 0 so it never stays "1" by accident
        hdnHasManualClaimForm.Value = "0";

        // Example: find manual claim form by DocumentCodeType or by DocumentCodeDesc

        const int ManualFormDocType = 1;
        var dv = Session["vDocsList"] as DataView;
        if (dv == null) return;
        // IMPORTANT: do not keep RowFilter "stuck" for the rest of the page
        string oldFilter = dv.RowFilter;
        try
        {
            // If vDocsList contains multiple claims (sometimes happens), filter by ClaimID too
            // only if the column exists:
            // dv.RowFilter = $"ClaimID={claimId} AND DocumentCodeType={ManualFormDocType}";
            dv.RowFilter = "DocumentCodeType=" + ManualFormDocType;
            if (dv.Count > 0)
                hdnHasManualClaimForm.Value = "1";
        }
        finally
        {
            dv.RowFilter = oldFilter;
        }
    }

    protected void btnSendFiles_Click(object sender, EventArgs e)
    {
        bool bOK = validateInput();
        if (bOK)
        {

            DataView dvWaitingToSend = (DataView)Session["dvWaitingToSend"];
            if (dvWaitingToSend.Count > 0)
            {
                int n = 0;
                OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
                foreach (DataRowView drv in dvWaitingToSend)
                {
                    if (SendToBTLFolder(drv))
                    {
                        n++;
                        if (drv["OT_GUID"].ToString().Length == 0)   // if not exists in OT 
                        {
                            objOT.RunOTProcess(long.Parse(drv["DocumentID"].ToString()), "FD_ClaimsToBLAttachments");
                        }

                    }
                }
                lblInfo.Text = "נשלחו " + n + " מסמכים מתוך " + dvWaitingToSend.Count + " שהיו בהמתנה";
                set_gvReqDocumentsData();
                if (dvWaitingToSend.Count == n)
                {
                    hdnClaimStatus.Value = "5";
                    set_ddlClaimStatusData();
                    try
                    {
                        ddlClaimStatus.SelectedIndex = -1;
                        ddlClaimStatus.Items.FindByValue(hdnClaimStatus.Value).Selected = true;
                    }
                    catch
                    {



                    }

                }


            }
        }

    }

    protected void gvReqDocuments_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        bool bCont = (e.CommandName == "DeleteFile"); // (e.CommandName == "SendPDF" || )
        if (!bCont)
            return;
        //dal = new DataAccessLayer();
        GridViewRow row1 = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
        Label DocumentID = (Label)row1.FindControl("lblDocumentNumber");
        if (e.CommandName == "DeleteFile")
        {
            if (new blFDClaimsManage().deleteClaimDocument(long.Parse(DocumentID.Text)))
            {
                FDParams = new FDClaimsDetails();
                String Tempath = FDParams.FDTempPDFFiles;

                string f = Tempath + ((Label)row1.FindControl("lblDocumentName")).Text;
                //dal.AddActionToLog(((Label)row1.FindControl("lblDocumentName")).Text, "DeleteFile", Session["LoggedUserName"].ToString(), Session["UserIP"].ToString());
                try { File.Delete(f); }
                catch { }
                FileUpload1.Enabled = true;
                FileUpload2.Enabled = true;
                btnSaveFiles.Enabled = true;
                btnOpenSendWin.Disabled = false;
                //btnSaveClaimFile.Enabled = true;
                set_gvReqDocumentsData();
                //gvReqDocuments.DataBind();
            }
        }
    }

    protected void gvReqDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        string sendingStatus = DataBinder.Eval(e.Row.DataItem, "SendingStatus").ToString();
        string documentId = DataBinder.Eval(e.Row.DataItem, "DocumentID").ToString();

        // OT fields (from your data source)
        string otFileName = DataBinder.Eval(e.Row.DataItem, "OTFileName") == null

            ? "" : DataBinder.Eval(e.Row.DataItem, "OTFileName").ToString();

        string otGuid = DataBinder.Eval(e.Row.DataItem, "OT_GUID") == null
            ? ""            : DataBinder.Eval(e.Row.DataItem, "OT_GUID").ToString();

        HyperLink lnk = (HyperLink)e.Row.FindControl("lnkShowPdf");
        ImageButton btn = (ImageButton)e.Row.FindControl("btnShowOT");
        bool hasOT = !string.IsNullOrEmpty(otFileName) && !string.IsNullOrEmpty(otGuid);

        // --- 1) OpenText case: use JS function ---
        if (hasOT)
        {
            if (lnk != null) lnk.Visible = false;

            if (btn != null)
            {
                btn.Visible = true;
                // Safe JS escaping for single quotes
                string jsOtFile = otFileName.Replace("'", "\\'");
                string jsGuid = otGuid.Replace("'", "\\'");
                btn.OnClientClick = "OpenLetterFromOTService('" + jsOtFile + "','" + jsGuid + "','5'); return false;";
                btn.ToolTip = "הצג מסמך מארכיב (OpenText)";
            }
            return;
        }
        // --- 2) Non-OT: use handler URL if possible ---

        if (btn != null) btn.Visible = false;

        if (lnk != null)
        {
            string url = GetPdfUrl(sendingStatus, documentId);
            if (!string.IsNullOrEmpty(url))
            {
                lnk.Visible = true;
                lnk.NavigateUrl = url;
                lnk.Target = "_blank";
                lnk.Enabled = true;
                lnk.Attributes.Remove("style");
                lnk.ToolTip = "הצג";
            }

            else
            {
                // disabled icon
                lnk.Visible = true;
                lnk.NavigateUrl = "javascript:void(0);";
                lnk.Enabled = false;
                lnk.ToolTip = "קובץ לא נתמך";
                lnk.Attributes["style"] = "opacity:0.4; cursor:not-allowed;";
            }
        }
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblInfo.Text = "רשימת מסמכים לשליחה";
        if (!validateInput())
            return;
        SaveForm();
        //if (Session["ClaimDetails"] == null)
        //    getReqDetails();
    }

    private void SaveForm()
    {
        DataTable ClaimDataRow = (DataTable)Session["ClaimDataRow"];
        //ClaimDetailsRow = (FDClaimDetailsls)Session["ClaimDetails"];
        long ClaimID = 0;
        long.TryParse(hdnClaimID.Value, out ClaimID);
        if (ClaimID == 0)
        {
            FileUpload1.Visible = FileUpload1.Enabled = true;
            FileUpload2.Visible = FileUpload2.Enabled = true;
        }
        ClaimDataRow.Rows[0]["ClaimID"] = ClaimID;
        //ClaimDataRow.Rows[0]["TZNumber"] = //canot change
        ClaimDataRow.Rows[0]["LastNamePatient"] = txtLastNamePatient.Text.Trim();
        ClaimDataRow.Rows[0]["FirstNamePatient"] = txtFirstNamePatient.Text.Trim();
        ClaimDataRow.Rows[0]["ClaimStatus"] = int.Parse(ddlClaimStatus.SelectedValue);
        hdnClaimStatus.Value = ddlClaimStatus.SelectedValue;
        ClaimDataRow.Rows[0]["MosadBLCode"] = Convert.ToInt32(Session["HospBLCode"]);
        ClaimDataRow.Rows[0]["PhoneNumPatient1"] = txtPhoneNumPatient1.Text.Trim();
        ClaimDataRow.Rows[0]["PhoneNumPatient2"] = txtPhoneNumPatient2.Text.Trim();
        ClaimDataRow.Rows[0]["Email"] = txtEmail.Text.Trim();
        ClaimDataRow.Rows[0]["RelationshipCode"] = int.Parse(ddlRelationship.SelectedValue);
        ClaimDataRow.Rows[0]["Street"] = txtStreet.Text.Trim();
        ClaimDataRow.Rows[0]["House"] = txtHouse.Text.Trim();
        ClaimDataRow.Rows[0]["CityCode"] = ddlCities.SelectedValue;
        //ClaimDataRow.Rows[0]["PatientAddress"] = txtAddress.Text.Trim();
        if (txtZipCode.Text.Trim().Length > 0)
            ClaimDataRow.Rows[0]["ZipCode"] = txtZipCode.Text.Trim();
        //ClaimDataRow.Rows[0]["ClaimDate"] = DateTime.Parse(txtClaimDate.Text.Trim());
        ClaimDataRow.Rows[0]["EventDate"] = DateTime.Parse(txtEventDate.Text.Trim());
        //ClaimDataRow.Rows[0]["FormType"] = //canot change 
        ClaimDataRow.Rows[0]["Aggravation"] = cbAggravation.Checked == true ? 1 : 0;
        Int32 tempmachozcategorychosen = 0;
        if (Session["MachozCategoryValueChosen"] != null)
        {
            tempmachozcategorychosen = Convert.ToInt32(Session["MachozCategoryValueChosen"].ToString());
            ClaimDataRow.Rows[0]["Machoz_Category_Code"] = tempmachozcategorychosen;
            ClaimDataRow.Rows[0]["Machoz_Category"] = true;
        }
        else
        {

            ClaimDataRow.Rows[0]["Machoz_Category"] = false;
        }





        string sAge = lblAge.Text;
        if (sAge != "")
        {
            float nAge = float.Parse(sAge);
            if (nAge < 18 && long.Parse(txtTZNumberClaimBy.Text) > 0)
            {
                ClaimDataRow.Rows[0]["TZNumberClaimBy"] = long.Parse(txtTZNumberClaimBy.Text);
                ClaimDataRow.Rows[0]["FirstNameClaimBy"] = txtFirstNameClaimBy.Text.Trim();
                ClaimDataRow.Rows[0]["LastNameClaimBy"] = txtLastNameClaimBy.Text.Trim();
            }
            //else
            //    ClaimDataRow.Rows[0]["TZNumberClaimBy"] = 0;
        }
        //else
        //    ClaimDataRow.Rows[0][".TZNumberClaimBy"] = 0;

        string sUserLogInName = Session["UserName"].ToString();
        string sUserName = Session["UserFullName"].ToString();

        ClaimDataRow.Columns.Remove("MirpMahoz");
        ClaimDataRow.Columns.Remove("MotherClinikDesc");

        ClaimDataRow.Columns.Remove("ClaimerSBikoret");
        ClaimDataRow.Columns.Remove("ClaimerbySBikoret");
        ClaimDataRow.Columns.Remove("HospitalInDate");
        ClaimDataRow.Columns.Remove("MosadName");



        ClaimID = new blFDClaimsManage().UpdateFDClaimDataRow(ClaimDataRow, sUserLogInName, sUserName, ViewState["HospitalInDate"].ToString());
        if (ClaimID > 0)
        {
            //dal.AddActionToLog("RequestID: "+hdnClaimeID.Value , "Update Request Details", Session["LoggedUserName"].ToString(), Session["UserIP"].ToString());
            if (hdnClaimID.Value.Equals("0"))
            {
                hdnClaimID.Value = ClaimID.ToString();
                SetTopMessage(false, "תביעה נוצרה בהצלחה");
                set_ddlClaimStatusData();
            }
            else
                SetTopMessage(false, "תביעה עודכנה בהצלחה");

            AllowAttachments(true);

            getClaimFormDetails();
            //Session["ClaimDetails"] = ClaimDetailsRow;
            //gvReqDocuments.DataBind();
            FormSaved.Value = "1";
            Session["FormSaved"] = "1";

        }
        else
        {
            Session["FormSaved"] = "0";
        }
    }

    private bool SendToBTLFolder(DataRowView drv)
    {
        //FDClaimsDetails FDParams;
        FDParams = new FDClaimsDetails();
        String TempPDFFilespath = FDParams.FDTempPDFFiles;
        String CyberArcToBTLpath = FDParams.FDCyberArcToBTL;
        bool res = true;

        if (drv["OTFileName"].ToString().Length > 0 && drv["OT_GUID"].ToString().Length > 0) // check if file is already in OT 
        {
            blOTProcess obj = new blOTProcess();
            DataSet dsResult = obj.GetDocDataForPDFConverting(long.Parse(drv["DocumentID"].ToString()), "FD_ClaimsToBLAttachments");
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                // get file from OT and save into CyberArcToBTLpath 
                OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
                byte[] FileContent = objOT.GetFileBinaryFromOT(5, dsResult.Tables[0].Rows[0], drv["OTFileName"].ToString(), long.Parse(drv["OT_GUID"].ToString()));
                if (FileContent != null)
                {
                    try
                    {
                        File.WriteAllBytes(CyberArcToBTLpath + drv["DocumentName"].ToString(), FileContent);
                    }
                    catch
                    {

                    }

                }
            }
        }
        else
        if (File.Exists(TempPDFFilespath + drv["DocumentName"].ToString()))
             File.Copy(TempPDFFilespath + drv["DocumentName"].ToString(), CyberArcToBTLpath + drv["DocumentName"].ToString(), true);

        res = File.Exists(CyberArcToBTLpath + drv["DocumentName"].ToString());

        return res;
    }



    protected void btnCancelUploadClaim_Click(object sender, EventArgs e)
    {
        FileUpload1.Dispose();
        lblCreatCalimFirst.Visible = false;
    }

    protected void CancelUploadDoc_Click(object sender, EventArgs e)
    {
        FileUpload2.Dispose();
        lblCreatCalimFirst.Visible = false;
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
        {
            Response.Write("<script type='text/javascript'> parent.parent.GB_hide(); parent.parent.location.reload();</script>");
            Response.Flush();
            Response.End();
        }
        //    Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        //int SessionResult;
        //blSecurity SessionTest = new blSecurity();
        //SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        //if (SessionResult > 0)
        //{
        //    Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        //}
    }

    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 202, 0, blSecurity.objQueryParams);
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
        lblMessage.ForeColor = System.Drawing.Color.Red;
    }

    private string FileExistInGridLogic(string TempFullDocNameToInsertGrid)
    {
        try
        {
            string[] SplitedTextFulleName = TempFullDocNameToInsertGrid.Split('_');
            if (SplitedTextFulleName[3] == "59")
            {
                SplitedTextFulleName[3] = "5";
                TempFullDocNameToInsertGrid = String.Format("{0}_{1}_{2}_{3}_{4}_{5}_{6}", SplitedTextFulleName[0], SplitedTextFulleName[1], SplitedTextFulleName[2], SplitedTextFulleName[3], SplitedTextFulleName[4], SplitedTextFulleName[5], SplitedTextFulleName[6]);
            }
            foreach (GridViewRow row in gvReqDocuments.Rows)
            {
                if (((Label)row.FindControl("lblDocumentNameBL")).Text == TempFullDocNameToInsertGrid)
                {
                    if (gvReqDocuments.Rows.Count == 1)
                    {
                        string[] GridFileNameSplited = ((Label)row.FindControl("lblDocumentNameBL")).Text.Split('_');
                        string DocGridEnumerator = GridFileNameSplited[6];
                        string LastEnumerator = DocGridEnumerator.Split('.')[0];
                        int IntDocGridEnumerator = Convert.ToInt32(LastEnumerator);
                        int NewIntDocGridEnumerator = IntDocGridEnumerator + 1;
                        SplitedTextFulleName[6] = NewIntDocGridEnumerator.ToString();
                        TempFullDocNameToInsertGrid = String.Format("{0}_{1}_{2}_{3}_{4}_{5}_{6}.pdf", SplitedTextFulleName[0], SplitedTextFulleName[1], SplitedTextFulleName[2], SplitedTextFulleName[3], SplitedTextFulleName[4], SplitedTextFulleName[5], SplitedTextFulleName[6]);
                    }
                    else
                    {

                        int max = 0;
                        foreach (GridViewRow row2 in gvReqDocuments.Rows)
                        {
                            string[] GridFileNameSplited = ((Label)row2.FindControl("lblDocumentNameBL")).Text.Split('_');
                            string DocGridEnumerator = GridFileNameSplited[6];
                            string LastEnumerator = DocGridEnumerator.Split('.')[0];
                            int IntDocGridEnumerator = Convert.ToInt32(LastEnumerator);
                            if (IntDocGridEnumerator >= max)
                            {
                                max = IntDocGridEnumerator;

                            }
                        }
                        max = max + 1;
                        SplitedTextFulleName[6] = max.ToString();
                        TempFullDocNameToInsertGrid = String.Format("{0}_{1}_{2}_{3}_{4}_{5}_{6}.pdf", SplitedTextFulleName[0], SplitedTextFulleName[1], SplitedTextFulleName[2], SplitedTextFulleName[3], SplitedTextFulleName[4], SplitedTextFulleName[5], SplitedTextFulleName[6]);
                    }
                }
            }
            return TempFullDocNameToInsertGrid;
        }
        catch (Exception ex)
        {
            return "";
        }
    }


    protected void btnGetBioSummaryLetter_Click(object sender, EventArgs e)
    {
        int DocType = 59;   // biosocio letter type 
        string ErrorMessage = "";
        long TZNumber = 0;
        long.TryParse(hdnPatientID.Value, out TZNumber);
        if (TZNumber > 0)
        {
            CamilionWebServices obj = new CamilionWebServices(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

            // TZNumber = 99999921; //  for test only 
            byte[] LetterResult = obj.GetCamilionPatientSummaryLetter(TZNumber, int.Parse(Session["UserMosadForDemo"].ToString()), DateTime.Today.AddMonths(-6), DocType, out ErrorMessage);
            if (LetterResult != null)
            {
                if (SaveBinaryLetterinPDF(LetterResult, DocType))
                {
                    SetTopMessage(false, "מסמך עם מידע ביופסיכוסוציאלי נוסף בהצלחה ");
                }
                else
                {
                    lblError.Text = "שגיאה בשמירת הקובץ. אנא נסה שנית ";
                    ViewMessage();
                }
            }
            else
            {
                lblError.Text = ErrorMessage.Trim().Length > 0 ? ErrorMessage : " לא נמצא מידע ביופסיכוסוציאלי עבור המטופל </br> בהתאם לקריטריון החיפוש המוגדר";
                ViewMessage();
            }
        }
    }

    private bool SaveBinaryLetterinPDF(byte[] LetterBody, int DocType)
    {
        bool isSuccess = true;
        FDClaimsDetails FDParams;
        FDParams = new FDClaimsDetails();
        DataView dvDocsList = (DataView)Session["vDocsList"];
        String Tempath = FDParams.FDTempPDFFiles;
        String TempFullDocName = hdnClaimID.Value + "_file_" + DocType.ToString().Trim() + ".pdf";

        TempFullDocName = Tempath + getFormatFileName(DocType, dvDocsList);
        try
        {
            File.WriteAllBytes(TempFullDocName, LetterBody);
            bl = new blFDClaimsManage();
            bl.addTempClaimDocument(hdnClaimID.Value, DocType, Session["UserName"].ToString(), TempFullDocName);
            set_gvReqDocumentsData();
            FormSaved.Value = "1";

        }
        catch
        {
            isSuccess = false;

        }
        return isSuccess;
    }

    protected void lblAllClimesLink_Click(object sender, EventArgs e)
    {
        if (!divClaims.Visible)
        {
            divClaims.Visible = true;
            SetClaims();
        }
        else
            divClaims.Visible = false;
    }
    protected void chkAllClaims_CheckedChanged(object sender, EventArgs e)
    {
        SetClaims();
    }

    private void SetClaims()
    {
        PacientClaims.GetClimesHistory(hdnClaimID.Value);

    }

    protected void cbAggravation_CheckedChanged(object sender, EventArgs e)
    {
        btnDownLoadClaimForm.Enabled = cbAggravation.Checked;
    }
    private void SetReceipDataFoPBSend(DataRow ClaimDataRow)
    {
        sltReceipData.Items.Clear();
        if (ClaimDataRow["PhoneNumPatient1"].ToString().Trim().Length > 0)
            sltReceipData.Items.Add(ClaimDataRow["PhoneNumPatient1"].ToString());
        if (ClaimDataRow["PhoneNumPatient2"].ToString().Trim().Length > 0)
            sltReceipData.Items.Add(ClaimDataRow["PhoneNumPatient2"].ToString());
        if (ClaimDataRow["Email"].ToString().Trim().Length > 0)
            sltReceipData.Items.Add(ClaimDataRow["Email"].ToString());

    }

    private string LoadGlobalParameters() {
        CacheManage objCasheManage = new CacheManage();
        //if (HttpContext.Current.Cache["global"] == null)
        objCasheManage.GetGlobalParams();

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='SystemName'";
        string SystemName = "";
        if (vGlobals.Count > 0)
        {
            SystemName = vGlobals[0]["ParamValue"].ToString();
            return SystemName;
        }
        return SystemName;
    }

    private static string NormalizePhoneNumber(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        // Keep digits only
        var digits = new string(raw.Where(char.IsDigit).ToArray());

        // Convert 972XXXXXXXXX (from +972...) to local 0XXXXXXXXX
        if (digits.StartsWith("972"))
            digits = "0" + digits.Substring(3);

        return digits;
    }

    private bool ValidateKosherPhone(string NormalizePhoneNumber)
    {
        if (NormalizePhoneNumber.Length < 10)
            return true;
        
        blFDClaimsManage objFD = new blFDClaimsManage();
        if (objFD.IsKosherPhone(NormalizePhoneNumber))
        {
            lblSendMessage.Text = "לא ניתן לשלוח טופס חכם אל מספר טלפון כשר/נייח. פעולה מבוטלת";
            return true;
        }
        return false;
    } 
    /// <summary>
    /// check if a smart PB form was already sent, and disables button 
    /// </summary>
    /// <param name="dataTable"></param>
    private void ApplySendPBButtonPermission(DataTable dataTable)
    {
        
    }
    protected void btnSendFormtoPB_Click(object sender, EventArgs e)
    {
        if(sltReceipData.SelectedValue==txtPhoneNumPatient1.Text || sltReceipData.SelectedValue == txtPhoneNumPatient2.Text)
        {
            string phone = sltReceipData.SelectedValue.ToString().Trim();
            string normalizedPhone = NormalizePhoneNumber(phone);
            //check wrether mobilePhoneNumber has a kosher prefix and return if it is
            if (ValidateKosherPhone(normalizedPhone))
            {
                ShowSendResultMessage(lblSendMessage.Text);
                return;
            }
        }
       
        string SystemName = LoadGlobalParameters(); //collect systemname from globalParamneters
        ClaimContext claimData = LoadClaimData();  //collect all data regarding to claim itself 
        dsPrintBossData dsPBData = new dsPrintBossData();
        dsPrintBossData.tblPrintBossMetaDataRow rowMetaData = BuildMetadata(claimData, SystemName, dsPBData); //collect data for pb_metadata table
        dsPrintBossData.tblPrintBossParametersRow rowClaimInfo=BuildPBParameters(claimData, dsPBData);//collect data for pb_parameters table
        dsPBData.tblPrintBossMetaData.AddtblPrintBossMetaDataRow(rowMetaData); 
        dsPBData.tblPrintBossParameters.AddtblPrintBossParametersRow(rowClaimInfo);
        string socialWorkerFullName = Session["UserFullName"].ToString();
        string mosadFullName = Session["UserMosadName"].ToString();
        string printBossServiceResponse = SendThroughPrintBoss(claimData, dsPBData, socialWorkerFullName, mosadFullName);
        ShowSendResultMessage(printBossServiceResponse);
    }

    private void ShowSendResultMessage(string printBossServiceResponse)
    {
        divSendWin.Attributes["style"] = "position:absolute;width:500px;height:170px;display:inline; right: 100px;top:200px";
        if (printBossServiceResponse.Length == 0)
        {
            lblSendMessage.Text = "טופס תביעה מקוון נשלח בהצלחה למטופל למספר." + sltReceipData.SelectedValue + "</br> לאחר שהמטופל ישלים אותו בהצלחה, הטופס יוצג בתביעה זו כמסמך מצורף.";
        }
        else
        {
            lblSendMessage.Text = printBossServiceResponse;
        }
        getClaimFormDetails();


    }
    private string SendThroughPrintBoss(ClaimContext claimData, dsPrintBossData dsPBData, string socialWorkerFullName, string mosadFullName)
    {
        string ErrorMessage = "";
        PrintBossForms obj = new PrintBossForms(
            Session["UserName"].ToString(),
            Session["UserDomain"].ToString(),
            Utils.Base64Decoding(Session["UserPass"].ToString())
            );
        obj.SendClaimFormToPatient(
            claimData.TZNumber,
            claimData.Mosad,
            claimData.MosadMF,
            claimData.FormType,
            Session["UserName"].ToString(),
            dsPBData,
            claimData.FileNameToOT, socialWorkerFullName, mosadFullName,
            out ErrorMessage
            );

        return ErrorMessage;
    }


    private bool ShouldDisablePBSend(DataTable tblPBSendHistory)
    {
        if(hdnClaimStatus.Value == "5" || hdnClaimStatus.Value == "99")
            return true;

        if (tblPBSendHistory == null || tblPBSendHistory.Rows.Count == 0)
            return false; // No rows → don't disable

        foreach (DataRow row in tblPBSendHistory.Rows)
        {
            int status = Convert.ToInt32(row["FormStatus"]);
            if (status == 3)
                return true; //Found a status different equal to 3, so disable!
        }

        return false; // All rows are  1 or 4 → Don't disable
    }

    

    private DataTable GetClaimPBSendHistory()
    {
        long ClaimID = 0;
        long.TryParse(hdnClaimID.Value, out ClaimID);
        blFDClaimsManage objFD = new blFDClaimsManage();
        DataTable tblPBSendHistory = objFD.FDGetClaimPBSendHistory(ClaimID);
        inpPBSendHistory.Visible = tblPBSendHistory.Rows.Count > 0;
        grdPBSendForms.DataSource = tblPBSendHistory;
        grdPBSendForms.DataBind();
        return tblPBSendHistory;
    }
    private class ClaimContext
    {
        public long ClaimId;
        public long TZNumber;
        public string TZWithSB;
        public int Mosad;
        public int MosadMF;
        public string BLDocumentName;
        public string OTDocCode;
        public int FormType;
        public string FileNameToOT;
    }

    private dsPrintBossData.tblPrintBossMetaDataRow BuildMetadata(ClaimContext ctx, string systemName, dsPrintBossData dsPBData)
    {
        var row = dsPBData.tblPrintBossMetaData.NewtblPrintBossMetaDataRow();
        row.ClaimID = ctx.ClaimId.ToString();
        if (sltReceipData.SelectedValue.Contains("@"))
        {
            row.destinationMail = sltReceipData.SelectedValue;
            row.destinationMobileNumber =string.Empty;

        }
        else
        {
            row.destinationMail = string.Empty;
            row.destinationMobileNumber = sltReceipData.SelectedValue.Replace("-", "");

        }
        row.docTypeCode = ctx.OTDocCode;
        row.Discipline = rdoChooseFormType.SelectedValue == "5" ? "1" : "0";
        row.profSNCode = "1010"; // looks constant
        row.systemCode = ConfigurationManager.AppSettings["DemographyAppCode"];
        row.systemName = systemName;
        row.initiateDateTime = DateTime.Now.ToString();
        row.FileNameForOT = ctx.FileNameToOT;
        return row;
    }

    private dsPrintBossData.tblPrintBossParametersRow BuildPBParameters(

     ClaimContext claim,

     dsPrintBossData dsPBData)
    {
        // Create row in the SAME dataset instance
        dsPrintBossData.tblPrintBossParametersRow row =
            dsPBData.tblPrintBossParameters.NewtblPrintBossParametersRow();
        // Get claim data from session (as in the original code)

        DataTable claimData = (DataTable)Session["ClaimDataRow"];

        // RESTORED original logic:

        row.Mosad = Session["UserMosad"].ToString();

        // Correct TZ

        row.claimerTZ_with_SB = claim.TZWithSB.ToString();

        // ✔ FIXED: Restore original FirstName and LastName

        row.claimerFirstName = claimData.Rows[0]["FirstNamePatient"].ToString();

        row.claimerLastName = claimData.Rows[0]["LastNamePatient"].ToString();

        // Address fields from UI

        row.claimerCity = ddlCities.SelectedItem.Text;

        row.claimerStreet = txtStreet.Text;

        row.claimerHouseNumber = txtHouse.Text;

        row.claimerEnterance = "";               // original logic

        row.claimerApartment = "";               // original logic

        row.claimerZipCode = txtZipCode.Text;

        // Phone + mail

        if (sltReceipData.SelectedValue.Contains("@"))
        {
            row.claimerEmail = sltReceipData.SelectedValue;
            row.claimerMobileNumber = string.Empty;
            row.claimerTelephoneNumber = string.Empty;
        }
        else if (sltReceipData.SelectedValue == txtPhoneNumPatient1.Text)
        {
            row.claimerMobileNumber = sltReceipData.SelectedValue.Replace("-", "");
            row.claimerEmail = string.Empty;
            row.claimerTelephoneNumber = string.Empty;
        }
        else if(sltReceipData.SelectedValue == txtPhoneNumPatient2.Text)
        {
            row.claimerTelephoneNumber = sltReceipData.SelectedValue.Replace("-", "");
            row.claimerEmail = string.Empty;
            row.claimerMobileNumber = string.Empty;
        }
        return row;
    }

    public static string FormatTZNumber(string tzNumber)
    {
        if (string.IsNullOrWhiteSpace(tzNumber))
            return "000000000";

        // Remove spaces just in case (optional, depends on your input source)
        tzNumber = tzNumber.Trim();

        // Ensure only digits (optional validation step)
        // You can remove this if not needed
        foreach (char c in tzNumber)
        {
            if (!char.IsDigit(c))
                throw new ArgumentException("TZ number must contain only digits.");
        }

        // Pad with zeros to the left until length = 9
        return tzNumber.PadLeft(9, '0');
    }
    private ClaimContext LoadClaimData()
    {
        ClaimContext ctx = new ClaimContext();
        DataTable claim = (DataTable)Session["ClaimDataRow"];
        string fullTZNumber = claim.Rows[0]["TZNumber"].ToString() + claim.Rows[0]["ClaimerSBikoret"];
        if (fullTZNumber.Length < 9)
            fullTZNumber = FormatTZNumber(fullTZNumber);
        ctx.ClaimId = long.Parse(claim.Rows[0]["ClaimID"].ToString());
        ctx.TZNumber = long.Parse(claim.Rows[0]["TZNumber"].ToString());
        ctx.TZWithSB=fullTZNumber;
        int.TryParse(Session["UserMosad"].ToString(), out ctx.Mosad);
        int.TryParse(Session["UserMosadForDemo"].ToString(), out ctx.MosadMF);
        DataView dvDocsList = (DataView)Session["vDocsList"];
        ctx.BLDocumentName = getFormatFileName(1, dvDocsList);
        if (ddlFormType.SelectedValue == "3" & rdoChooseFormType.SelectedValue == "5")
            ctx.FormType = 4;
        else
            ctx.FormType = int.Parse(ddlFormType.SelectedValue);

        DataTable tblDocInfo = new blFDClaimsManage().GetOTDocumentType(ctx.FormType); //num value of the form id itself (1,2,3,4)
        if (tblDocInfo.Rows.Count > 0)
            ctx.OTDocCode = tblDocInfo.Rows[0]["PBFormCode"].ToString();
        ctx.FileNameToOT = ctx.ClaimId.ToString()+"_"+ctx.OTDocCode.ToString()+"_PB_"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+ ".pdf";

        return ctx;
    }
}
