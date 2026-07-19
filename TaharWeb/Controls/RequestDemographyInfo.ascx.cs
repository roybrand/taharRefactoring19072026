using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using CustomerDescService;
using Tahar.Utilities.LoginManagment;

public partial class Controls_RequestDemographyInfo : System.Web.UI.UserControl
{
    private long _TZNUmber;
    public long TZNumber 
    { 
       get {return _TZNUmber; } 
        
       set { _TZNUmber = value; } 
    }
    private long _RequestID;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    private int _RequesterGroup=0;
     public int RequesterGroup 
    { get
        {return _RequesterGroup;}
        set
        { _RequesterGroup = value; }
     }
     private int _RequesterID=0;
     public int RequesterID
     {
         get
         { return _RequesterID; }
         set
         { _RequesterID = value; }
     }    

    protected void Page_Load(object sender, EventArgs e)
    {
        //this.PreRender += new EventHandler(Page_PreRender);
        if (!IsPostBack)
        {
            divAccidents.Visible = false;
            ViewState["RequestID"] = _RequestID;
            ViewState["TZNUmber"] = _TZNUmber;
            ViewState["RequesterGroup"] =_RequesterGroup;
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["RequesterID"] = _RequesterID;
            ViewState["RequesterSuRowID"] = 0;
            trAddAddresses.Visible = false;
            //lblAllAccidentLink.Visible = false;
            if (_TZNUmber > 0 && _RequestID == 0)
            {
                ViewState["TZNUmber"] = _TZNUmber;
                //new request
                GetInfo();
               // BuildAddionalAddresses(false);   // canceled by client 28.05.12
            }
            else if (_RequestID > 0)
            {// exists 
                ViewState["RequestID"] = _RequestID;
                ViewState["TZNUmber"] = _TZNUmber;
                GetRequestInfo();
                //  BuildAddionalAddresses(true); // canceled by client 28.05.12
            }
           
        }
    }
    private void BuildAddionalAddresses(bool isExit)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        DataSet dsResult = new DataSet();
        dsResult = objRequest.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterID"].ToString()));
        int RowCount = int.Parse(dsResult.Tables[0].Rows[0]["AdditionalRowsQty"].ToString());
        if (RowCount > 0)
        {
            trAddAddresses.Visible = false; // canceled by client 28.05.12
            //string PanelShow = " var DDE;  function pageLoad() { DDE = $find('" + sltAddAddresses.ClientID + "'); " +
            //                " if (DDE._dropDownControl) { $common.removeHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates); }" +
            //                " DDE._dropDownControl$delegates = { click: Function.createDelegate(DDE, ShowMe), contextmenu: Function.createDelegate(DDE, DDE._dropDownControl_oncontextmenu) }; " +
            //                " $addHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);  } " +
            //                " function EndRequestHandler(sender, args) { $find(\"" + sltAddAddresses.ClientID + "\").show(); } ";
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "panel", PanelShow, true);

            inpAddAddressesText.Text = "קיימות " + RowCount + " רשומות";
            RequesterAdditionalAddresses.BuildRequesterAddresses(1, int.Parse(ViewState["RequesterID"].ToString()), 0);
        }
        else
            trAddAddresses.Visible = false;
        
    }
    //private void SetVisibleAccidentLink()
    //{
    //    lblAllAccidentLink.Visible = inpLastAccidentDate.Text.Trim().Length > 0;
    //}
    private void GetInfo()
    {
        lblAllClinics.NavigateUrl = "../MainSite/PatientClinicsVisitsInfo.aspx?TZNumber=" + ViewState["TZNUmber"].ToString();
        blRequests objblRequests = new blRequests();

        DataSet dsResult = objblRequests.GetPersonDemographyData(long.Parse(ViewState["TZNUmber"].ToString()));


        DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse Serviceresult = CallWebServiceClalitCustomersDescription();




        DataTable dt = dsResult.Tables[0];
        //if (dt.Rows.Count > 0)
        //{
        dt.Columns.Add("Isclassified", typeof(string));
        dt.Columns.Add("fatherId", typeof(long));
        dt.Columns.Add("passportId", typeof(string));
        dt.Columns.Add("ClalitJoiningDate", typeof(DateTime));


        DataRow row = dt.Rows[0];
        row["Isclassified"] = Serviceresult.Results==null?"": Serviceresult.Results.OfekConfident;
        row["fatherId"] = Serviceresult.Results == null ?0: Serviceresult.Results.FatherID;
        row["passportId"] = Serviceresult.Results == null?"": Serviceresult.Results.PassportNo == "" ? "" : Serviceresult.Results.PassportNo;
        row["ClalitJoiningDate"] = Serviceresult.Results == null ? Convert.ToDateTime("01/01/1800"): Serviceresult.Results.ClalitJoiningDate.ToString() == "01/01/0001 00:00:00" ? Convert.ToDateTime("01/01/1800") : Serviceresult.Results.ClalitJoiningDate;
        


        Session["Isclassified"] = Serviceresult.Results == null ? "" : Serviceresult.Results.OfekConfident;
        Session["fatherId"] = Serviceresult.Results == null ? 0 : Serviceresult.Results.FatherID;
        Session["passportId"] = Serviceresult.Results == null ? "" : Serviceresult.Results.PassportNo == "" ? "" : Serviceresult.Results.PassportNo;
        Session["ClalitJoiningDate"] = Serviceresult.Results == null ? Convert.ToDateTime("01/01/1800") : row["ClalitJoiningDate"];

        
        PageBuilding.SetFieldsDataOnPage(pnlDemography, "DemographyForm", true, true, dt.Rows[0]);
        SetDates();
        //SetVisibleAccidentLink();
        SetSendingAddress();

    }
    private void SetSendingAddress()
    {
         CacheManage objCasheManage = new CacheManage();        

        if (HttpContext.Current.Cache["global"] == null)
            objCasheManage.GetGlobalParams();
        
        if (HttpContext.Current.Cache["requesterssub"] == null)
            objCasheManage.GetRequestersSub();

        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();       

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='PatientOtherGroup' or ParamCode='PatientsGroup'";
        bool isPatient = false;
        if (vGlobals.Count > 0)
        {
            isPatient = int.Parse(vGlobals[0]["ParamValue"].ToString()) == int.Parse(ViewState["RequesterGroup"].ToString());
            if (!isPatient && vGlobals.Count > 1)
            {
                isPatient = int.Parse(vGlobals[1]["ParamValue"].ToString()) == int.Parse(ViewState["RequesterGroup"].ToString());
            }

        }

        if (int.Parse(ViewState["RequesterSubRowID"].ToString()) > 0)
        {
            DataTable dlRequesterSubProps = new DataTable();
            dlRequesterSubProps = objblSysTablesRequests.GetRequesterSubProps(int.Parse(ViewState["RequesterSubRowID"].ToString())).Tables[0];

            inpRequestRecieverCityDesc.Text = dlRequesterSubProps.Rows[0]["CityName"].ToString();
            inpRequestRecieverHouse.Text = dlRequesterSubProps.Rows[0]["House"].ToString();
            inpRequestRecieverTaDoar.Text = dlRequesterSubProps.Rows[0]["TaDoar"].ToString();
            inpRequestRecieverName.Text = dlRequesterSubProps.Rows[0]["RequesterSubName"].ToString();
            inpRequestRecieverPhone.Text = dlRequesterSubProps.Rows[0]["Phone1Full"].ToString();
            inpRequestRecieverMobile.Text = dlRequesterSubProps.Rows[0]["Phone2Full"].ToString();
            inpRequestRecieverStreet.Text = dlRequesterSubProps.Rows[0]["Street"].ToString();
            inpRequestRecieverZipCode.Text = dlRequesterSubProps.Rows[0]["ZipCode"].ToString();
        }
            else
            {
                if (isPatient)
                {
                    inpRequestRecieverCityDesc.Text = inpCityDemo.Text;
                    inpRequestRecieverHouse.Text = inpHouseDemo.Text;
                    inpRequestRecieverTaDoar.Text = inpRequestRecieverTaDoar.Text;
                    inpRequestRecieverName.Text = inpPathientName.Text;
                    inpRequestRecieverPhone.Text = inpPhoneDemo.Text;
                    inpRequestRecieverMobile.Text = inpMobileDemo.Text;
                    inpRequestRecieverStreet.Text = inpStreetDemo.Text;
                    inpRequestRecieverZipCode.Text = inpZipCodeDemo.Text;
                }
                else
                {
                    if (int.Parse(ViewState["RequesterID"].ToString()) > 0)
                    {
                        DataTable tblResult = objblSysTablesRequests.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterID"].ToString())).Tables[0];
                        if (tblResult.Rows.Count > 0)
                        {
                            inpRequestRecieverCityDesc.Text = tblResult.Rows[0]["CityName"].ToString();
                            inpRequestRecieverHouse.Text = tblResult.Rows[0]["House"].ToString();
                            inpRequestRecieverTaDoar.Text = tblResult.Rows[0]["TaDoar"].ToString();
                            inpRequestRecieverName.Text = tblResult.Rows[0]["RequesterName"].ToString();
                            inpRequestRecieverPhone.Text = tblResult.Rows[0]["Phone1Full"].ToString();
                            inpRequestRecieverMobile.Text = tblResult.Rows[0]["Phone2Full"].ToString();
                            inpRequestRecieverStreet.Text = tblResult.Rows[0]["Street"].ToString();
                            inpRequestRecieverZipCode.Text = tblResult.Rows[0]["ZipCode"].ToString();
                        }
                    }
                    else
                    {
                        inpRequestRecieverCityDesc.Text = "";
                        inpRequestRecieverHouse.Text = "";
                        inpRequestRecieverTaDoar.Text = "";
                        inpRequestRecieverName.Text = "";
                        inpRequestRecieverPhone.Text = "";
                        inpRequestRecieverMobile.Text = "";
                        inpRequestRecieverStreet.Text = "";
                        inpRequestRecieverZipCode.Text = "";
                    }
                }
        }
    }

    private DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse CallWebServiceClalitCustomersDescription()
    {
        DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse myResponse = new DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse();
        DemographyService.ClalitCustomersDescriptionService PacientRequest = new DemographyService.ClalitCustomersDescriptionService();

        /*
         Session["UserName"].ToString(),
                Session["UserDomain"].ToString(),
                Session["UserPass"].ToString());
         */
        if (ConfigurationManager.AppSettings["site"].IndexOf("localhost") > 0)
        {
            ICredentials credentials = new NetworkCredential(Session["UserName"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()), Session["UserDomain"].ToString());
            PacientRequest.Credentials = credentials;
        }
        else
            PacientRequest.UseDefaultCredentials = true;


       
        DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest myRequest = new DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest();
        myRequest.Parameters = new DemographyService.DemogParameters();
        myRequest.Parameters.PatientId = TZNumber;
        myRequest.Parameters.PatientIdSpecified = true;
        myRequest.MessageInfo = new DemographyService.DemogMessageInfo();
        myRequest.MessageInfo.Application = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        myRequest.MessageInfo.DateSent = DateTime.Now;
        myRequest.Parameters.Decentralization = 2;
        myRequest.Parameters.UserName = Session["UserName"].ToString();
        myRequest.MessageInfo.MessageID = Guid.NewGuid().ToString();
        myRequest.MessageInfo.InstituteCode = 71;// Convert.ToInt32(Session["UserMosad"].ToString());


        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(DemographyService.ClalitCustomersDescriptionQueryClalitCustomersRequest));
        // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\Demog"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+".xml", FileMode.CreateNew), myRequest);
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "DemogWSError"; //"CustomersDescriptionWSError";// yochevedst need to add service to table 
        loggerMessage.ServiceUrl = PacientRequest.Url;
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
        loggerMessage.TZNumber = TZNumber;
        loggerMessage.MosadCode = 0;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.Request = LoggerHelper.ToJson(myRequest);
        loggerMessage.CurrentUser = Session["UserName"] + "/" + Session["UserDomain"];// Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
        loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
        int logId = new LogUtilityClass().InsertLog(loggerMessage);

        try
        {
            myResponse = PacientRequest.ClalitCustomersDescriptionQuery(myRequest);
            return myResponse;
        }
        catch (Exception ex)
        {
            ErrorsMessage exMessage = new ErrorsMessage();
            exMessage.Message = ex.Message;
            exMessage.LogId = logId;
            exMessage.TechnicalMessage = (ex.InnerException != null) ? ex.InnerException.Message : string.Empty;
            exMessage.Source = ex.Source; //stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            exMessage.TargetSite = (ex.TargetSite != null) ? ex.TargetSite.ToString() : string.Empty;
            exMessage.StackTrace = ex.StackTrace;
            //ErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);

        }

        return null;
        
    }



    private void GetRequestInfo()
    {
        lblAllClinics.NavigateUrl = "../MainSite/PatientClinicsVisitsInfo.aspx?RequestID=" + ViewState["RequestID"].ToString();
        blRequests objblRequests = new blRequests();
        DataSet dsResult = objblRequests.GetPersonDemographyDataForRequest(_RequestID);

        if (dsResult!=null && dsResult.Tables[0].Rows.Count>0)
        {
            Session["KodMahoz"] = dsResult.Tables[0].Rows[0]["Mahozcode"].ToString() == "" ? "0" : dsResult.Tables[0].Rows[0]["Mahozcode"].ToString();
        }
        else
        {
            Session["KodMahoz"] = "0";
        }
        ///added logic  get from ws demography
        ///
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataRow tmpDemoRow = null;
        string ErrorMessage = "";
        //http://onlinedemog.clalit.org.il:8199/Clalit.ClalitCustomers/ClalitCustomersDescriptionService.asmx
        //tmpDemoRow = objDemographyInfo.GetPacientInformation(TZNumber,1, Session["UserName"].ToString(), out ErrorMessage);
        //long FatherId = ((DALLibrary.DataSets.dsDemographyData.DemographyDataRow)tmpDemoRow).FatherID;
        //here eyal code
        DemographyService.ClalitCustomersDescriptionQueryResponseClalitCustomersResponse Serviceresult = CallWebServiceClalitCustomersDescription();

        // TempTxt.Text = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
        //pasportnumber
        //isconfidential
        ///on this dsResult.Tables[0].Rows[0] need to add 3 column  FatherId, confedential,pasport
        //on FieldsToPage table need to add the three columns of father,confedential,pasport


        PacientAccidents.isAccidentWebServiceWorked = int.Parse(dsResult.Tables[0].Rows[0]["isWebserviceWorked"].ToString());
       
        
        //here eyal code
        DataTable dt = dsResult.Tables[0];

        string email = dsResult.Tables[0].Rows[0]["EMail"].ToString();
        // Set the email value to the HyperLink control
        lnkEmailDemo.NavigateUrl = "mailto:" + email;
        lnkEmailDemo.Text = email;
        //if (dt.Rows.Count > 0)
        //{
        dt.Columns.Add("Isclassified", typeof(string));
            dt.Columns.Add("fatherId", typeof(long));
            dt.Columns.Add("passportId", typeof(string));
            dt.Columns.Add("ClalitJoiningDate", typeof(DateTime));
            
            DataRow row = dt.Rows[0];
        if (Serviceresult != null)
        {
            row["Isclassified"] = Serviceresult.Results == null ? "" : Serviceresult.Results.OfekConfident;
            row["fatherId"] = Serviceresult.Results == null ? 0 : Serviceresult.Results.FatherID;
            row["passportId"] = Serviceresult.Results == null ? "" : (Serviceresult.Results.PassportNo == "" ? "" : Serviceresult.Results.PassportNo);
            row["ClalitJoiningDate"] = Serviceresult.Results == null ? Convert.ToDateTime("01/01/1800") : (Serviceresult.Results.ClalitJoiningDate.ToString() == "01/01/0001 00:00:00" ? Convert.ToDateTime("01/01/1800") : Serviceresult.Results.ClalitJoiningDate);

            Session["Isclassified"] = Serviceresult.Results == null ? "" : Serviceresult.Results.OfekConfident;
            Session["fatherId"] = Serviceresult.Results == null ? 0 : Serviceresult.Results.FatherID;
            Session["passportId"] = Serviceresult.Results == null ? "" : (Serviceresult.Results.PassportNo == "" ? "" : Serviceresult.Results.PassportNo);
            Session["ClalitJoiningDate"] = row["ClalitJoiningDate"];
            
        }
        //}
        //end eyal code

        PageBuilding.SetFieldsDataOnPage(pnlDemography, "RequestDemographyForm", true, true, dt.Rows[0]);
        SetDates();
        //SetVisibleAccidentLink();
    }
    private void SetDates()
    {

        if (inpBirthDateDemo.Text.Trim().Length > 0)
        {
              DateTime tmrBirthDate;
              DateTime.TryParse(inpBirthDateDemo.Text, out tmrBirthDate);
          if(tmrBirthDate>DateTime.Parse("01/01/0001"))
              inpBirthDateDemo.Text = DateTime.Parse(inpBirthDateDemo.Text).ToString("dd/MM/yyyy");
           
        }
        if (inpDeathDateDemo.Text.Trim().Length > 0)
            inpDeathDateDemo.Text = DateTime.Parse(inpDeathDateDemo.Text).ToString("dd/MM/yyyy");
        //if (inpLastAccidentDate.Text.Trim().Length > 0)
        //    inpLastAccidentDate.Text = DateTime.Parse(inpLastAccidentDate.Text).ToString("dd/MM/yyyy");
    }
    public void ReloadData()
    {
            
        if (_TZNUmber > 0)
        {
            ViewState["TZNUmber"] = _TZNUmber;

            if (!(int.Parse(ViewState["RequesterGroup"].ToString()) > 0 &&
                int.Parse(ViewState["RequesterID"].ToString()) > 0))
                ResetRequesterSub();

            GetInfo();
        }
    }
    public void ResetRequester()
    {
        if (int.Parse(ViewState["RequesterID"].ToString()) != _RequesterID)
        {
            ResetRequesterSub();
        }
        ViewState["RequesterID"] = _RequesterID;        
        
        if (long.Parse(ViewState["TZNUmber"].ToString()) > 0)
        {
            SetSendingAddress();
        }        
    }
    public void ResetRequesterGroup()
    {
        if (int.Parse(ViewState["RequesterGroup"].ToString()) != _RequesterGroup ||
            int.Parse(ViewState["RequesterID"].ToString()) != _RequesterID)
        {
            ViewState["RequesterID"] = _RequesterID;
            ResetRequesterSub();
        }
        ViewState["RequesterGroup"] = _RequesterGroup;
        
        if (long.Parse(ViewState["TZNUmber"].ToString()) > 0)
        {
            SetSendingAddress();
        }        
    }

    public void ResetRequesterSub()
    {
        ViewState["RequesterSubRowID"] = 0;
        inpRequesterSubRowID.Text = "";
        inpRequesterSubName.Text = "";
    }

    public void DisplayRequesterSub(bool display)
    {
        if (display)
        {            
            lblRequesterSubName.Attributes["style"] = "display:inline";
            inpRequesterSubName.Attributes["style"] = "display:inline";
        }
        else
        {
            lblRequesterSubName.Attributes["style"] = "display:none";
            inpRequesterSubName.Attributes["style"] = "display:none";
        }
    }

    //update Data 
    public string CheckFieldsOnPanel(DataRow tmpRow)
    {
        string Message = "";
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        inpRequestRecieverCity.Text = objblSysTablesGeneral.GetCityCodeByName(inpRequestRecieverCityDesc.Text).ToString();
        Message = PageBuilding.CheckFieldsForPage(pnlDemography, "RequestDemographyForm", tmpRow);
        
        return Message;
    }

    protected void lblAllAccidentLink_Click(object sender, EventArgs e)
    {
        if (!divAccidents.Visible)
        {
            divAccidents.Visible = true;
            SetAccidents();
        }
        else
            divAccidents.Visible = false;
    }
    private void SetAccidents()
    {
       
            PacientAccidents.TZNumber = long.Parse(ViewState["TZNUmber"].ToString());
            PacientAccidents.RequestID = long.Parse(ViewState["RequestID"].ToString());
            PacientAccidents.isAllAccidents = chkAllAccidents.Checked;
            PacientAccidents.ViewAccidents();
        
        //string Script = " var pos = document.getElementById(\"" + inpDoctorDemo.ClientID + "\"); " +
        //                " var divAccidents = document.getElementById(\"" + divAccidents.ClientID + "\"); " +
        //                " if (divAccidents != null) { divAccidents.style.left = getPositionLeft(pos) - 20; " +
        //                " divAccidents.style.top = getPositionTop(pos) - 300; }";
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "accident", Script, true);
    }
    protected void chkAllAccidents_CheckedChanged(object sender, EventArgs e)
    {
        SetAccidents();
    }
    public void SetNewRequestID()
    {

        ViewState["RequestID"] = _RequestID;
        ViewState["TZNUmber"] = _TZNUmber;
        GetRequestInfo();
    }

    public void SetRequesterSubServiceContext()
    {
        inpRequesterSubAutoCompleteExtender.ContextKey = ViewState["RequesterID"].ToString() + ":";
    }

    protected void inpRequesterSubName_TextChanged(object sender, EventArgs e)
    {
        CheckRequesterSubString();
        SetSendingAddress();
    }

    private void CheckRequesterSubString()
    {
        string Error = "";
        //divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        TextBox txtRequesterSubSearch = inpRequesterSubName;

        if (Utils.IsNumeric(txtRequesterSubSearch.Text.Split(':')[0].Trim()))
        {
            string requesterSubRowID = txtRequesterSubSearch.Text.Split(':')[0].ToString();
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            inpRequesterSubName.Text = "";
            DataTable tblSelectedRequesterSub = objblSysTablesGeneral.GetRequesterSubByCode(int.Parse(requesterSubRowID)).Tables[0];
            //inpRequesterSubRowID.DataSource = tblSelectedRequesterSub;
            //inpRequesterSubRowID.DataBind();

            ViewState["RequesterSubRowID"] = tblSelectedRequesterSub.Rows[0]["RequesterSubRowID"].ToString();
            inpRequesterSubRowID.Text = ViewState["RequesterSubRowID"].ToString();
            //inpRequesterSubRowID.Items.FindByValue(requesterSubRowId.Trim()).Selected = true;

            /*if (int.Parse(ViewState["CurrentRequestID"].ToString()) == 0)
            {
                inpRequesterSubName.ToolTip = GetRequesterSubAddress(requesterSubRowId);
                inpRequesterSearch.ToolTip = inpRequester.ToolTip;
            }
            UpdateRequesterSubData();*/
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequesterSubName.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {            
            //divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            //lblMessage.Text = Error;
            inpRequesterSubName.Text = "";            
        }
        inpRequesterSubName.Focus();
    }
    private string CheckRequesterSubStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpRequesterSubName.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequesterSubName.Text + "'' לא תקין";
        }

        return Error;
    }

  

  




}
