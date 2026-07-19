using BLLibrary;
using DALLibrary.DataSets;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using Clicks = NituvClicksProd;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.ServiceModel;

public partial class MainSite_OnlineManage : System.Web.UI.Page
{
    protected void OrderFormTypes_OnClickOKButton(object sender, EventArgs e)
    {
        //GetData();
        //mpeOrderFormTypes.Hide();
        //// check if vassar was comfirmed and has no requests 
        //if (grdResult.SelectedIndex > -1)
        //{
        //    DropDownList tmpDrop = (DropDownList)grdResult.Rows[grdResult.SelectedIndex].FindControl("sltStatus");
        //    if (tmpDrop.Enabled && tmpDrop.Items.Count <= 1)
        //    {
        //        CreateRequestWin(grdResult.SelectedIndex);
        //    }
        //}



    }
    //protected void CheckClalitTZnumber_OnClickOKTZButton(object sender, EventArgs e)
    //{
    //   // GetData();
    //    mpeCheckClalitTZnumber.Hide();
    //}
    //protected void CheckClalitTZnumber_Show(object sender, EventArgs e)
    //{
    //    mpeCheckClalitTZnumber.Show();
    //}
    //protected void btnYesSave_Click(object sender, EventArgs e)
    //{
    //    // Show the loader
    //    divYesNo.Visible = false;
    //    divYesNo.Attributes["style"] = "display:none;";
    //    loader.Visible = true;

    //    int RowIndex = -1;
    //    RowIndex = int.Parse(ViewState["CurrentGridRowNumber"].ToString());
    //    grdResult.SelectedIndex = RowIndex;
    //    ViewState["CurrentGridRowNumber"] = -1;
    //    SetNavigationRule();
    //    CreateNewRequest(RowIndex);

    //    // Hide the loader after processing
    //    loader.Visible = false;
    //}

    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        // Execute your server-side logic
        PerformCreateRequestLogic();
        string hideLoaderScript = "hideLoader();";
        ScriptManager.RegisterStartupScript(this, GetType(), "hideLoader", hideLoaderScript, true);

    }

    private void PerformCreateRequestLogic()
    {
        // Get the current grid row number from ViewState
        int RowIndex = -1;
        if (ViewState["CurrentGridRowNumber"] != null)
        {
            RowIndex = int.Parse(ViewState["CurrentGridRowNumber"].ToString());
        }

        // Set the selected index of the grid result
        grdResult.SelectedIndex = RowIndex;

        // Clear the current grid row number from ViewState
        ViewState["CurrentGridRowNumber"] = -1;

        // Execute your logic
        AddRelationToNituv(RowIndex);
        CreateNewRequest(RowIndex);

    }



    private void SendFileToOT(DataTable tblResult)
    {
        if (tblResult.Rows.Count > 0)
        {
            OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
            long CurrentRow = 0;
            long.TryParse(tblResult.Rows[0]["NewDocID"].ToString(), out CurrentRow);
            objOT.RunOTProcess(CurrentRow, tblResult.Rows[0]["DocTableName"].ToString());
        }

    }
    private void SetRequestFormType(byte Status,int orderNumber)
    {
        blBLOrdersManage obj = new blBLOrdersManage();
        int OrderNumber = orderNumber;
        short FormType = 10;
        short FormStatus = 5;

        obj.SetOrderFormType(OrderNumber, FormType, FormStatus, Status, Session["UserName"].ToString());
    }
    protected void CreateNewRequest(int GridRowIndex)
    {

        //private void CreateRequestRows(int OrderNumber, long RequestID,long CurrentOrderRowID,long TZNumber,DateTime FromDate,DateTime ToDate,int Profession, short CheckDigit)
        string CurrentOrderRowID = grdResult.DataKeys[GridRowIndex].Values["Rownumfiletype"].ToString();
        int OrderNumber = int.Parse(grdResult.DataKeys[GridRowIndex].Values["OrderNumber"].ToString()); //OnLineOrderNumber
        DateTime FromDate = Convert.ToDateTime(grdResult.DataKeys[GridRowIndex].Values["FromDate"].ToString());
        DateTime ToDate = Convert.ToDateTime(grdResult.DataKeys[GridRowIndex].Values["ToDate"].ToString());
        // Get the original TZnumber as a string
        string originalTZNumber = grdResult.DataKeys[GridRowIndex].Values["TZnumber"].ToString();
        short CheckDigit = short.Parse(grdResult.DataKeys[GridRowIndex].Values["SifratBikoretClalit"].ToString());
        // Remove the first left digit
        string modifiedTZNumber;

        if (originalTZNumber.Length == 10)
        {
            // If it's 11 digits, keep it as-is
            modifiedTZNumber = originalTZNumber;
        }
        else if (originalTZNumber.Length > 8)
        {
            // If it's more than 8 digits but not 11, remove the first digit
            modifiedTZNumber = originalTZNumber.Substring(1);
        }
        else
        {
            // Otherwise, keep it as-is
            modifiedTZNumber = originalTZNumber;
        }

        long TZNumber = long.Parse(modifiedTZNumber);
        string MiktzoaCode = grdResult.DataKeys[GridRowIndex].Values["MiktzoaCode"].ToString();

        string UiComments = grdResult.DataKeys[GridRowIndex].Values["Comments"].ToString();

        int RequesterGroup = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequesterGroup"].ToString());


        //int RequesterRowID = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequesterRowID"].ToString());//בועז יחזיר תשובה
        //int MorRequesterRowID = int.Parse(grdResult.DataKeys[GridRowIndex].Values["MorRequesterRowID"].ToString());//לא רלוונטי 
        DateTime UploadTime;
        //DateTime.TryParse(grdResult.DataKeys[GridRowIndex].Values["UploadTime"].ToString(), out UploadTime);//לא רלוונטי בנתיים //eyal remark take  the current dattime .now

        DateTime OrderDate;
        DateTime.TryParse(grdResult.DataKeys[GridRowIndex].Values["OrderDate"].ToString(), out OrderDate);//OrderDate
        //bool isExistPrevRequest = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequestQty"].ToString()) > 0;// remark eyal should be the aggregation of  count of profession because i changedthe key on table RequestsOnLineOrdersList  new key is OnLineOrderNumber,MosadDemogCode,TZnumber,OrderDate
        //int Requestnumber = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequestQty"].ToString())
        // int VasarAttachmentType = int.Parse(grdResult.DataKeys[GridRowIndex].Values["VasarAttachmentType"].ToString());//לא רלוונטי בנתיים 
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataRow tmpDemoRow = null;
        long NewRequestID = 0;

        string ErrorMessage = "";
        tmpDemoRow = objDemographyInfo.GetPacientInformation(TZNumber, int.Parse(ViewState["MosadDemog"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
        if (tmpDemoRow != null)
        {
            blSecurity objSecurity = new blSecurity();
            blRequests objRequests = new blRequests();
            objSecurity.AddNewTZNumberLog(int.Parse(ViewState["GeneralMosad"].ToString()), TZNumber, tmpDemoRow["FirstName"].ToString() + ' ' + tmpDemoRow["LastName"].ToString(), Session["UserName"].ToString());

            dsRequests.RequestsDataTable tblTemp = new dsRequests.RequestsDataTable();
            dsRequests.RequestsRow tmpRow = tblTemp.NewRequestsRow();


            tmpRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
            tmpRow.RequestYear = DateTime.Today.Year;
            tmpRow.FormType = 0;
            tmpRow.FormStatus = 0;
            tmpRow.ReceiveDate = DateTime.Now;
            tmpRow.EventDate = OrderDate;
            tmpRow.WriteDate = DateTime.Today;
            tmpRow.WriteTime = DateTime.Now.ToString("HH:mm");

            //// Define dictionaries to map Mosad to RequesterRowID based on RequesterGroup for the specified domain
            //Dictionary<int, int> appCrossGroup1RowIds = new Dictionary<int, int>() // מטופל עבור עצמו
            //{
            //    { 200000, 65900 }, { 210000, 65901 }, { 220000, 65902 }, { 230000, 65903 },
            //    { 240000, 65904 }, { 260000, 65905 }, { 280000, 65906 }, { 290000, 65907 },
            //    { 300000, 65908 }, { 600000, 65909 }, { 610000, 65910 }, { 620000, 65911 },
            //    { 640000, 65912 }, { 650000, 65913 }, { 690000, 65914 }
            //};

            //Dictionary<int, int> appCrossGroup20RowIds = new Dictionary<int, int>() // אחר עבור מטופל
            //{
            //    { 200000, 65915 }, { 210000, 65916 }, { 220000, 65917 }, { 230000, 65918 },
            //    { 240000, 65919 }, { 260000, 65920 }, { 280000, 65921 }, { 290000, 65922 },
            //    { 300000, 65923 }, { 600000, 65924 }, { 610000, 65925 }, { 620000, 65926 },
            //    { 640000, 65927 }, { 650000, 65928 }, { 690000, 65929 }
            //};

            //// Define dictionaries for other environments (Test and Localhost)
            //Dictionary<int, int> group1RowIds = new Dictionary<int, int>() // מטופל עבור עצמו
            //{
            //    { 200000, 65007 }, { 210000, 65008 }, { 220000, 65009 }, { 230000, 65010 },
            //    { 240000, 65011 }, { 260000, 65012 }, { 280000, 65013 }, { 290000, 65014 },
            //    { 300000, 65015 }, { 600000, 65016 }, { 610000, 65017 }, { 620000, 65018 },
            //    { 640000, 65019 }, { 650000, 65020 }, { 690000, 65021 }
            //};

            //Dictionary<int, int> group20RowIds = new Dictionary<int, int>() // אחר עבור מטופל
            //{
            //    { 200000, 65022 }, { 210000, 65023 }, { 220000, 65024 }, { 230000, 65025 },
            //    { 240000, 65026 }, { 260000, 65027 }, { 280000, 65028 }, { 290000, 65029 },
            //    { 300000, 65030 }, { 600000, 65031 }, { 610000, 65032 }, { 620000, 65033 },
            //    { 640000, 65034 }, { 650000, 65035 }, { 690000, 65036 }
            //};

            // Check if the current URL is in the specified domain
            string currentUrl = Request.Url.AbsoluteUri;
            bool isAppCrossDomain = currentUrl.StartsWith("https://appcross.clalit.org.il");
            blRequests objblRequests = new blRequests();
            if (isAppCrossDomain)
            {
                // Use AppCross domain-specific dictionaries
                if (tmpRow.Mosad == 860000 && RequesterGroup == 1)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup);
                }
                else if (tmpRow.Mosad == 860000 && RequesterGroup == 20)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל
                }
                else if (RequesterGroup == 1 && tmpRow.Mosad != 860000)
                {
                    //tmpRow.RequesterRowID = appCrossGroup1RowIds[tmpRow.Mosad];
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל

                }
                else if (RequesterGroup == 20 && tmpRow.Mosad != 860000)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל
                }
                else
                {
                    throw new Exception("Invalid Mosad or RequesterGroup combination for AppCross domain.");
                }
            }
            else
            {
                // Use default dictionaries (for Test and Localhost)
                if (tmpRow.Mosad == 860000 && RequesterGroup == 1)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // מטופל עבור עצמו
                }
                else if (tmpRow.Mosad == 860000 && RequesterGroup == 20)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל
                }
                else if (RequesterGroup == 1 && tmpRow.Mosad != 860000)
                {
                    //tmpRow.RequesterRowID = appCrossGroup1RowIds[tmpRow.Mosad];
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל

                }
                else if (RequesterGroup == 20 && tmpRow.Mosad != 860000)
                {
                    tmpRow.RequesterRowID = objblRequests.GetRequesterRowID(tmpRow.Mosad, RequesterGroup); // אחר עבור מטופל
                }
                else
                {
                    throw new Exception("Invalid Mosad or RequesterGroup combination for Test or Localhost.");
                }
            }


            //tmpRow.RequesterRowID = tmpRow.Mosad == 860000   ? MorRequesterRowID : RequesterRowID;//לא רלוונטי
            tmpRow.TZnumber = TZNumber;
            tmpRow.UpdateUser = Session["UserName"].ToString();
            tmpRow.Comments = UiComments;
            tmpRow.Target4Copy = 5; //אתר אינטרנט
            tmpRow.isNalan = 0;
            tmpRow.isAutoLetterDevelope = 0;
            tmpRow.DeliveryTypeSend = (byte)DeliveryTypeEnum.Interface;
            tmpRow.DeliveryTypeReceive = (byte)DeliveryTypeEnum.Automated_Online;
            tmpRow.RequesterSimuhin = OrderNumber.ToString();
            tmpRow.isPrePaidRequired = 0;
            tmpRow.PayRequesterRowID = 0;

            int ZakautCode = 0;
            int.TryParse(tmpDemoRow["ZakautCode"].ToString(), out ZakautCode);
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            tmpRow.ManualZakautCode = objblSysTablesRequests.GetManualZakautCodeBySugZakaut(ZakautCode);

            ViewState["ZakautCodeTaarif"] = tmpRow.ManualZakautCode;
            tmpRow.MainContactPerson = "";
            tmpRow.UrgenTaarifType = 0;
            tmpRow.RequestReason = 0;
            tmpRow.AgeAtRequest = Utils.CalculatePatientAge(tmpDemoRow["DeathDate"].ToString(), tmpDemoRow["BirthDate"].ToString());
            tmpRow.DiscountPersonal = 0;
            tmpRow.OnlineOrdernumber = OrderNumber;
            NewRequestID = objRequests.CreateRequest(tmpRow);

            if (NewRequestID > 0)
            {

                dsRequestAddress4Answers.RequestAddress4AnswersDataTable tblAnswer = new dsRequestAddress4Answers.RequestAddress4AnswersDataTable();
                dsRequestAddress4Answers.RequestAddress4AnswersRow RequestAddress4AnswersRow = tblAnswer.NewRequestAddress4AnswersRow();




                RequestAddress4AnswersRow.RequestID = NewRequestID;
                RequestAddress4AnswersRow.FullName = tmpDemoRow["FirstName"] == null || tmpDemoRow["LastName"] == null ? "" : String.Concat(tmpDemoRow["LastName"].ToString(), " ", tmpDemoRow["FirstName"].ToString());
                RequestAddress4AnswersRow.Street = tmpDemoRow["Street"] == null ? "" : tmpDemoRow["Street"].ToString();
                RequestAddress4AnswersRow.House = tmpDemoRow["House"] == null ? "" : tmpDemoRow["House"].ToString();
                RequestAddress4AnswersRow.CityCode = tmpDemoRow["CityCode"] == null ? 0 : Convert.ToInt32(tmpDemoRow["CityCode"]);
                RequestAddress4AnswersRow.Phone = tmpDemoRow["Phone1"] == null ? "" : tmpDemoRow["PhoneArea1"] == null ? tmpDemoRow["Phone1"].ToString() : String.Concat(tmpDemoRow["PhoneArea1"].ToString(), "-", tmpDemoRow["Phone1"].ToString());
                RequestAddress4AnswersRow.Mobile = tmpDemoRow["MobilePhone"] == null ? "" : tmpDemoRow["MobilePhone"].ToString();
                RequestAddress4AnswersRow.ZipCode = tmpDemoRow["ZipCode"] == null ? "" : tmpDemoRow["ZipCode"].ToString();
                objRequests.CreateAddressToReceiveForRequest(RequestAddress4AnswersRow);


                bool result = objRequests.AddRequestToRequestFormTypes(NewRequestID, Session.SessionID);
                objRequests.AddRequestStatus(NewRequestID, 1, 0, Session["UserName"].ToString());

                objblSysTablesRequests.UpdateLastDateCallToRequester(int.Parse(ViewState["GeneralMosad"].ToString()), tmpRow.RequesterRowID);//this update  SQLComm = "update Tbl_Requesters set LastDateCall=getdate()  where  RequesterRowID=" + RequesterRowID; not relevant

                SetRequestFormType(1, OrderNumber);

                //string FileName = FileUpload(grdResult.DataKeys[GridRowIndex].Values["VasarFileName"].ToString(), NewRequestID);//לא רלוונטי

                //if (FileName.Length > 0)
                //{
                //    DataTable tblResult = objblSysTablesRequests.AddAttachmentToRequest(NewRequestID, "מסמך מביטוח לאומי", VasarAttachmentType, FileName, Session["UserName"].ToString()).Tables[0];
                //    SendFileToOT(tblResult);
                //}


                //update Order data in new request 
                blBLOrdersManage obj = new blBLOrdersManage();
                obj.UpdateBLOrderDataInRequest(OrderNumber, NewRequestID);//here i activate this procedure spUpdateBLOrderDataInRequest that delet from RequestFormTypes and insert into RequestFormTypes from table Requests_BLFormTypes
                SetRequestFormType(0, OrderNumber);//here i delete	Requests_BLFormTypes row using this procedure spSetOrderFormType  when status is 0
                //if (!isExistPrevRequest) //eyal remarked temp to remove
                if (tmpRow.Mosad == 860000)
                {
                    CreateRequestRows(OrderNumber, NewRequestID, CurrentOrderRowID, TZNumber, FromDate, ToDate, MiktzoaCode, CheckDigit, RequesterGroup, OrderDate);
                }





                Response.Redirect("RequestMainForm.aspx?RequestID=" + NewRequestID + "&OrderNumberManage=" + OrderNumber, true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redirect", "window.location.href='RequestMainForm.aspx?RequestID=" + NewRequestID + "&OrderNumber=" + OrderNumber + "';", true);
                // JavaScript to hide the 'eyal' div after the server-side logic completes

                //HttpContext.Current.ApplicationInstance.CompleteRequest();


                //Page.Response.Redirect("RequestMainForm.aspx?RequestID=" + NewRequestID + "&OrderNumber=" + OrderNumber, true);
                //Page.Response.End();

                // GetData();
                // ViewMessage();
                // lblMessage.Text = " בקשה נוצרה בהצלחה  ";
                //  inpLastName.Text = "";
            }
            else if (NewRequestID == 0)
            {
                ViewMessage();
                lblMessage.Text = " ישנה בקשה פתוחה לא ניתן לייצר בקשה חדשה .  ";
                inpLastName.Text = "";
            }
            else
            {
                ViewMessage();
                lblMessage.Text = " תקלה ביצירת בקשה חדשה  ";
                inpLastName.Text = "";
            }

        }
        else
        {
            ViewMessage();
            if (ErrorMessage.Length > 0)
            {
                lblMessage.Text = ErrorMessage;
            }
            else
                lblMessage.Text = "ת.ז. לא נכונה ";
            inpLastName.Text = "";
        }
    }
    private bool CreateRequrementForPhysioVists(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        PhysioTherapyInfo objPhysioVisits = new PhysioTherapyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        blRequirements objCreate = new blRequirements();

        string OtherMosdot = "";
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();

        string ErrorMessage = "";

        DataSet dsResult = objPhysioVisits.GetPatientPhysioTherapyInfo(TZNumber, FromDate, ToDate, int.Parse(ViewState["MosadDemog"].ToString()), out OtherMosdot, MosadCode, isLogical, vMosdotLogic, out ErrorMessage);

        if (ErrorMessage == "")
        {
            DataView vUnits = new DataView(dsResult.Tables[0]);
            DataView vVisits = new DataView(dsResult.Tables[1]);
            vVisits.Sort = "EntranceDate DESC";
            if (vVisits.Count > 0)
            {
                vUnits.RowFilter = "UnitCode=" + vVisits[0]["UnitCode"].ToString();
                if (vUnits.Count > 0)
                {
                    string UnitsList, MosdotList;

                    UnitsList = vUnits[0]["UnitCode"].ToString();
                    MosdotList = vUnits[0]["Mosad"].ToString();


                    GeneralFunctions objFunc = new GeneralFunctions();
                    DateTime RecieveDate;
                    int DaysToReceive;
                    decimal UrgenTaarifPref;
                    objFunc.SetUrgenMekademToTarif(0, out RecieveDate, out UrgenTaarifPref, out DaysToReceive, MosadCode, DateTime.MinValue);

                    objCreate.CreateRequirementsFromPhysioTherapy(RequestID, UnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, 0, MosdotList, CurrentOrderRowID);

                    return true;
                }
                else
                    return false;
            }
            else
                return false;
        }
        else
            return false;

    }
    private void CreateRequestRows(int OrderNumber, long RequestID, string CurrentOrderRowID, long TZNumber, DateTime FromDate, DateTime ToDate, string SProfession, short CheckDigit,int RequesterGroup, DateTime OrderDate)
    {
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        //DataTable tblResult = objblOrders.GetOrdersRows(OrderNumber).Tables[0];
        dsBLOrdersForSearch.OrderListDataTable tblOrdersList = new dsBLOrdersForSearch.OrderListDataTable();

        //FromDate = ToDate.AddYears(-6);
        int MosadCode = int.Parse(ViewState["GeneralMosad"].ToString());
        CacheManage objCasheManage = new CacheManage();
        bool isLogical = Session["isLogicalMosad"].ToString().Equals("1");
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);
        // Split professions and CurrentOrderRowID strings into arrays
        string[] professions = SProfession.Split(',');
        string[] currentOrderRowIDS = CurrentOrderRowID.Split(',');

        // Ensure both arrays have the same length
        if (professions.Length != currentOrderRowIDS.Length)
        {
            throw new InvalidOperationException("Mismatch between professions and CurrentOrderRowID lengths.");
        }

        // Iterate over each profession in the array using an index
        for (int i = 0; i < professions.Length; i++)
        {
            // Declare the Profession variable
            int profession;
            int currentOrderRowID;

            // Parse the profession string and current order row ID string to integers
            if (int.TryParse(professions[i], out profession) && int.TryParse(currentOrderRowIDS[i], out currentOrderRowID))
            {
                DateTime fromDateArchive;
                DateTime toDateArchive;
                bool hasRequirements = false;

                if (FromDate.Year < 1995)
                {
                    fromDateArchive = FromDate;
                    DateTime.TryParse("01/01/1996", out FromDate);
                    DateTime.TryParse("31/12/1995", out toDateArchive);
                }
                else
                {
                    fromDateArchive = DateTime.MinValue;
                    toDateArchive = DateTime.MinValue;
                }

                if (ToDate.Year > 1995)
                {
                    switch (profession)
                    {
                        // Physiotherapy visits
                        case 87:
                            hasRequirements = CreateRequrementForPhysioVists(RequestID, currentOrderRowID, TZNumber, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, profession);
                            break;

                        // Taasukatit visits
                        case 4:
                            hasRequirements = CreateRequirementForTaasukatitVisits(RequestID, currentOrderRowID, TZNumber, CheckDigit, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, profession);
                            break;

                        // Community visits (default case)
                        default:
                            hasRequirements = CreateRequirementForCommunityVisits(RequestID, currentOrderRowID, TZNumber, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, profession, RequesterGroup,OrderDate);
                            break;
                    }
                }

                // Data before 1995 and not taasukatit
                if (fromDateArchive > DateTime.MinValue && profession != 4)
                {
                    CreateRequirementForArchive(RequestID, currentOrderRowID, TZNumber, MosadCode, fromDateArchive, toDateArchive, isLogical, vMosdotLogic, profession);
                }

                //if (hasRequirements) // For test only
                //{
                //    // Add Clicks Data Allow service
                //    ClicksDataPatients obj = new ClicksDataPatients();
                //    string errorMessage = obj.SetPatientTZToClicks(TZNumber, 1000, User.Identity.Name);
                //    if (errorMessage.Trim().Length > 0)
                //    {
                //        Session["ClicksDataError"] = "1";
                //    }
                //}
            }
            else
            {
                // Handle invalid parsing cases if needed
                throw new InvalidOperationException("Invalid profession or order row ID.");
            }
        }


    }

    private void CalculateTarif(int MosadCode, out decimal CurrentTaarifCost, int TarifType, out int FreePageQty)
    {
        CurrentTaarifCost = 0;
        FreePageQty = 0;

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);

        DataView vResult = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifs, DateTime.Today.ToString(), TarifType, MosadCode, int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["MosadDemog"].ToString()), 0);

        if (vResult.Count > 0)
        {
            FreePageQty = int.Parse(vResult[0]["ToPageNumber"].ToString());
            CurrentTaarifCost = decimal.Parse(vResult[0]["TotalCost"].ToString());

        }


    }
    private void CheckTarifForRequesterGroup(long RequestID, int SystemCode, out int TaarifType)
    {
        TaarifType = 0;
        blRequests objblRequests = new blRequests();

        try
        {

            TaarifType = objblRequests.CheckTarifForRequesterGroup(RequestID, SystemCode);


        }
        catch
        {
            TaarifType = 0;
        }

    }
    private void SetDefaultValues(int MosadCode, int SystemCode, out int DefaultUnitCode, out int DeliveryType, out int FileType, out int InnerStatus)
    {
        DefaultUnitCode = MosadCode;
        InnerStatus = 99; FileType = 0; DeliveryType = 1;
        blRequirements objRequirements = new blRequirements();
        DataView vDefaults = new DataView(objRequirements.GetRequirementDefaultValues(MosadCode, SystemCode).Tables[0]);
        vDefaults.RowFilter = "ValueCode='DefaultUnit'";
        if (vDefaults.Count > 0)
        {
            char[] delimiter = new char[1] { ':' };
            string[] VList = vDefaults[0]["Value"].ToString().Split(delimiter);
            DefaultUnitCode = int.Parse(VList[0]);

        }
        vDefaults.RowFilter = "ValueCode='DefaultInnerStatus'";
        if (vDefaults.Count > 0)
        {
            InnerStatus = int.Parse(vDefaults[0]["Value"].ToString());

        }
        vDefaults.RowFilter = "ValueCode='DefaultDeliveryCode'";
        if (vDefaults.Count > 0)
        {
            DeliveryType = int.Parse(vDefaults[0]["Value"].ToString());

        }


        vDefaults.RowFilter = "ValueCode='DefaultMainFileType'";
        if (vDefaults.Count > 0)
        {
            FileType = int.Parse(vDefaults[0]["Value"].ToString());

        }

    }
    private void CreateRequirementForArchive(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();
        dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();
        blRequirements objRequirements = new blRequirements();

        blBLOrdersManage objCreate = new blBLOrdersManage();
        int DefaultUnitCode, InnerStatus, FileType, DeliveryType, TaarifType, FreePageQty, SystemCode = 4;
        decimal TarifCost;
        SetDefaultValues(MosadCode, SystemCode, out DefaultUnitCode, out DeliveryType, out FileType, out InnerStatus);
        CheckTarifForRequesterGroup(RequestID, SystemCode, out TaarifType);
        CalculateTarif(MosadCode, out TarifCost, TaarifType, out FreePageQty);

        RequirementsRow.ClientRecievingDate = DateTime.MinValue;
        RequirementsRow.CommentToRequester = "";
        RequirementsRow.CommentToUnit = "";
        RequirementsRow.Comments = "";
        RequirementsRow.ConfidenceVisit = 0;

        RequirementsRow.CopierCode = 0;
        RequirementsRow.CreateUser = Session["UserName"].ToString();
        RequirementsRow.Date4PaymentLetter = DateTime.MinValue; ;
        RequirementsRow.DaysToClinicRecieve = 0;
        RequirementsRow.DeliveryType = DeliveryType == 0 ? (byte)13 : (byte)DeliveryType;

        RequirementsRow.DiskQty = 0;
        RequirementsRow.DoctorID = 0;
        RequirementsRow.DoctorLicenseNumber = 0;
        RequirementsRow.FileFromDate = FromDate;
        RequirementsRow.FileToDate = ToDate;
        RequirementsRow.FileType = FileType == 0 ? (byte)135 : (byte)FileType;    // general archive code 

        RequirementsRow.PaymentType = TaarifType == 0 ? 51004 : TaarifType;
        RequirementsRow.FreePagesQy = FreePageQty;
        RequirementsRow.MainTarifCost = TarifCost;


        RequirementsRow.FromClinicReceiveDate = DateTime.MinValue;



        RequirementsRow.PDFContactPerson = "";
        RequirementsRow.PageQty = 0;
        RequirementsRow.PagesCost = 0;

        RequirementsRow.PrintOptionCode = 1;

        RequirementsRow.SugMirpaaMikumFileGroup = 0;
        RequirementsRow.SystemCode = SystemCode;

        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.UrgenTaarifType = 0;
        RequirementsRow.isAutoLetterDevelope = 0;
        RequirementsRow.isExceptionalTaarif = 0;

        RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
        RequirementsRow.Status = 1;
        RequirementsRow.DoctorLicenseNumber = 0;
        RequirementsRow.isAutoLetterDevelope = 0;
        RequirementsRow.RequestID = RequestID;

        RequirementsRow.DiscountPersent = 0;
        RequirementsRow.isInternal = 0;
        RequirementsRow.SugMirpaaMikumFileGroup = 0;
        RequirementsRow.DiskBasicTaarifCost = 0;

        RequirementsRow.UnitCode = DefaultUnitCode;  // because of archive 
        RequirementsRow.MosadCode = MosadCode;
        RequirementsRow.InnerStatus = (byte)InnerStatus;

        long NewRequieremntID = objRequirements.CreateRequirement(RequirementsRow, CurrentOrderRowID);
        if (NewRequieremntID > 0)
        {


            RequirementsAdditionalFieldsRow.RequirementId = NewRequieremntID;
            RequirementsAdditionalFieldsRow.AdministrationCode = 0;//RequirementInfo.GetAdministrationCode();
            RequirementsAdditionalFieldsRow.IsOriginalFile = 0;
            RequirementsAdditionalFieldsRow.DeleteReasonCode = 0;

            objRequirements.CreateRequirementAdditionalFields(RequirementsAdditionalFieldsRow);
            objRequirements.UpdateRequestedFileTypes(NewRequieremntID, Profession.ToString(), true);



        }
    }


    private int FindMostRecentVisitForResult(DataView visits, DataView results)
    {
        int result = 0;
        for (int i = 0; i < visits.Count; i++)
        {
            for (int j = 0; j < results.Count; j++)
            {
                if ((int)results[j]["RowNumber"] == (int)visits[i]["MainRowNumber"])
                {
                    result = (int)visits[i]["MainRowNumber"];
                    return result;

                }

            }

        }
        return (int)results[0]["RowNumber"];
    }


    private bool CreateRequirementForCommunityVisits(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession, int RequesterGroup, DateTime OrderDate)
    {
        bool isCreateRequirement = false;
        string OtherMosdot = "";
        string OtherUnits = "";
        CommunityVisitsInfo objVisits = new CommunityVisitsInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

        blRequirements objCreate = new blRequirements();

        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        int rowNumber;
        objFunc.SetUrgenMekademToTarif(0, out RecieveDate, out UrgenTaarifPref, out DaysToReceive, MosadCode, DateTime.MinValue);

        string ErrorMessage = "";
        DataSet dsResult = objVisits.GetPatientVisits(TZNumber, int.Parse(ViewState["MosadDemog"].ToString()),
         FromDate, ToDate, out OtherMosdot, out OtherUnits, isLogical, vMosdotLogic, MosadCode, 0, out ErrorMessage);

        if (ErrorMessage == "")
        {
            DataView vResult = new DataView(dsResult.Tables[0]);
            DataView vVisits = new DataView(dsResult.Tables[1]);
            vVisits.RowFilter = "DoctorProfessionCode=" + Profession;
            vVisits.Sort = "VisitDate desc";
            if (vVisits.Count > 0)
            {
                rowNumber = FindMostRecentVisitForResult(vVisits, vResult);
                vResult.RowFilter = "RowNumber=" + rowNumber;

                //vResult.RowFilter = "RowNumber=" + vVisits[0]["MainRowNumber"].ToString();

            }
            else
                vResult.RowFilter = "1=2";
            //if (Profession > 0)
            //    vResult.RowFilter = " and DoctorProfessionCode=" + Profession;
            //else
            //    vResult.RowFilter = "";
            if (vResult.Count > 0)   // if has visits 
            {
                dsUnitsForOrder.UnitsDataTable tblUnitsList = new dsUnitsForOrder.UnitsDataTable();
                for (int i = 0; i < vResult.Count; i++)
                {
                    dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                    myFileRow.UnitCode = int.Parse(vResult[i]["UnitCode"].ToString());
                    myFileRow.DoctorName = vResult[i]["DoctorFullName"].ToString();
                    myFileRow.DoctorProfesion = vResult[i]["DoctorProfessionDesc"].ToString();
                    myFileRow.RowID = int.Parse(vResult[i]["RowNumber"].ToString());
                    myFileRow.DoctorLicense = int.Parse(vResult[i]["DoctorLicense"].ToString());
                    myFileRow.DoctorProfesionCode = int.Parse(vResult[i]["DoctorProfessionCode"].ToString());
                    myFileRow.Mosad = int.Parse(vResult[i]["Mosad"].ToString());
                    tblUnitsList.Rows.Add(myFileRow);
                }

                // Apply logic to create one or two requirements
                blRequests objblRequests = new blRequests();
                DataTable tblRequest = objblRequests.GetRequestGeneralInfo(RequestID).Tables[0];
                //ViewState["UrgenTaarifType"] = tblRequest.Rows[0]["UrgenTaarifType"].ToString().Length > 0 ? tblRequest.Rows[0]["UrgenTaarifType"].ToString() : "0";
                if (tblRequest.Rows.Count > 0)
                {
                    ViewState["RequestSignDate"] = tblRequest.Rows[0]["RequestSignDate"].ToString();
                }
                //ViewState["ZakautCode"] = tblRequest.Rows[0]["ZakautCode"].ToString();
                // ViewState["RequesterGroup"] = tblRequest.Rows[0]["RequesterGroup"].ToString();

                ViewState["OrderRowID"] = Request["OrderRowID"] != null ? Request["OrderRowID"] : "0"; // add orderrowID


                //int RequesterGroup;
                DateTime RequestSignDate;
                //int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
                DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
                int YearBeforeForData = 0;
                blSysTablesGeneral objGlob = new blSysTablesGeneral();



                /*
                  
                 *  The validation that should be inserted should include the logic in the page PatientCommunityVisitsInfo.aspx.cs
                 on row 539 to row 569. these rows calculate if opening two requirements is neccesary or not 
                 the check should as following:
                 required date range for the patient:

                22/12/2001 TO 20/05/2025 

                so, based on having actual visits on this date, we will create 2 requirements
                the answer for opening two requirenents is either
                the ToDate parameter falls between the last years [today's date - 5 years]
                ===========
                so one requirement will be:
                from 22/12/2001 To 21/05/2025 (which is exactly 5 years ago and 1 day)
                the second requirement will be from 22/05/2025 (when the last 5 years range starts) To 22/05/2025 [To include the 10 fare]
                our check for the bool value is: if the ToDate is bigger than today's date minus 5 years exactly.

                also, the first requirement here was established wrong
                 
                 */
                DataTable tblGlobParam = objGlob.GetParamProps("YearsForDataForLowTarif").Tables[0];
                if (tblGlobParam.Rows.Count > 0)
                    YearBeforeForData = int.Parse(tblGlobParam.Rows[0]["ParamValue"].ToString());
                DateTime DateForTwoRequirements = OrderDate.AddYears(-YearBeforeForData);
                bool CreateTwoRequirements = false; //  false -regular ,true- two requirements befor 5 years and after 5 years

                if (FromDate > DateTime.MinValue  && GeneralFunctions.isTaarifTypeExistsForDate(OrderDate, 51022))
                    CreateTwoRequirements = DateForTwoRequirements.Date <= ToDate.Date && DateForTwoRequirements.Date > FromDate.Date; //  two requirements



                for (int i = 0; i < tblUnitsList.Rows.Count; i++)
                {
                    if (!isCreateRequirement)
                        isCreateRequirement = true;

                    if (CreateTwoRequirements)
                    {
                        objCreate.CreateRequirementsFromCommunityVisits(RequestID, tblUnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"), DateForTwoRequirements.AddDays(-1).ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref,0, i, CurrentOrderRowID);
                        objCreate.CreateRequirementsFromCommunityVisits(RequestID, tblUnitsList, Session["UserName"].ToString(), DateForTwoRequirements.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, 0, i, CurrentOrderRowID);
                    }
                    else
                    {
                        // Regular requirement for full range
                        objCreate.CreateRequirementsFromCommunityVisits(RequestID, tblUnitsList, Session["UserName"].ToString(),
                            FromDate.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"),
                            RecieveDate, DaysToReceive, UrgenTaarifPref, 0, i, CurrentOrderRowID);
                    }
                }
            }
        }
        return isCreateRequirement;
    }
    private bool CreateRequirementForTaasukatitVisits(long RequestID, long CurrentOrderRowID, long TZNumber, short CheckDigit, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        return false;
    }
    private string FileUpload(string SourceFileName, long RequestID)
    {
        FileInfo FileProp = new FileInfo(SourceFileName);
        string FileName = "";
        string DirPath = ConfigurationManager.AppSettings["RequestAttachmentsDir"] + "Mosad" + ViewState["GeneralMosad"].ToString() + "\\Request" + RequestID.ToString();
        if (!Directory.Exists(DirPath))
            Directory.CreateDirectory(DirPath);

        FileName = DirPath + "\\" + FileProp.Name;
        try
        {
            File.Copy(SourceFileName, FileName);
            FileName = "\\Request" + RequestID.ToString() + "\\" + FileProp.Name;
        }
        catch
        {
            FileName = "";
        }

        return FileName;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //OrderFormTypes.OnChangedIsSelectedCheckBox += new EventHandler(OrderFormTypes_Show);
        //OrderFormTypes.OnClickFormTypeDescLinkButton += new EventHandler(OrderFormTypes_Show);
        //OrderFormTypes.OnSelectedIndexChangedFormStatusDropDownList += new EventHandler(OrderFormTypes_Show);
        //OrderFormTypes.OnSelectedIndexChangedchkRequestedReasonCheckBoxList += new EventHandler(OrderFormTypes_Show);
        //OrderFormTypes.OnClickOKButton += new EventHandler(OrderFormTypes_OnClickOKButton);
        //OrderFormTypes.OnchkPsychRestrictionCheckedChanged += new EventHandler(OrderFormTypes_Show);
        //CheckClalitTZnumber.OnClickOKTZButton += new EventHandler(CheckClalitTZnumber_OnClickOKTZButton);
        //CheckClalitTZnumber.OnAnyActionTZ += new EventHandler(CheckClalitTZnumber_Show);

        divMessage.Attributes["style"] = "display:none";
        divYesNo.Attributes["style"] = "display:none;";


        // ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();

        //SessionCheck();

        if (!IsPostBack)
            FormInit();
    }


    private string AddRelationToNituv(int GridRowIndex)//long TZnumber, int Mosad, string FullUserName
    {
        // for debuging purpose with params 

        string originalTZNumber = grdResult.DataKeys[GridRowIndex].Values["TZnumber"].ToString();
        long TZnumber = long.Parse(originalTZNumber);
        Log4.DebugFormat("AddRelationToNituv calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2}", TZnumber, int.Parse(ViewState["MosadDemog"].ToString()), Session["UserName"].ToString());
        string strError = "";
        if (true)    //  swtich for running service 
        {
            long[] patientsList = { TZnumber };
            int Mosad = int.Parse(ViewState["MosadDemog"].ToString());

            Clicks.NituvAddClient service = new Clicks.NituvAddClient("SecuredAuthenticationEndpoint");

            Clicks.MessageHeader msg = new Clicks.MessageHeader();
            msg.SourceApplicationCode = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
            msg.SourceMessageId = Guid.NewGuid().ToString();
            msg.SourceSIteId = Mosad;


            Clicks.AddPatientRelationServiceParameters param = new Clicks.AddPatientRelationServiceParameters();
            param.PatientsIds = patientsList;
            param.SysUserId = 13;
            param.UserDomainName = "clalit.org.il";
            param.UserGroup = 13;
            param.UserId = 13;

            int Days = int.Parse(ConfigurationManager.AppSettings["ClicksDataDaysAllow"]);
            param.ValidDate = DateTime.Now.AddDays(Days);

            // XmlSerializer xmlSerializer = new XmlSerializer(typeof(Clicks.AddPatientRelationServiceParameters));
            //  xmlSerializer.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvRequest250121.xml", FileMode.CreateNew), param);

            //XmlSerializer xmlSerializer1 = new XmlSerializer(typeof(Clicks.ClalitOnlineResponse));
            //xmlSerializer1.Serialize(new FileStream(@"C:\inetpub\wwwroot\NituvResponsetest250121.xml", FileMode.CreateNew), myResponse);

            Clicks.AddPatientRelationAddPatientRelationResponse myResponse = new Clicks.AddPatientRelationAddPatientRelationResponse();
            // run WS  and send error message if service was crashed 
            StackTrace stackTrace = new StackTrace();
            LoggerMessage loggerMessage = new LoggerMessage();
            loggerMessage.ServiceCode = "ClicksNituvWSError";
            loggerMessage.ServiceUrl = service.Endpoint.Address.ToString();
            loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
            loggerMessage.TZNumber = TZnumber;
            loggerMessage.MosadCode = 0;
            int mosadRequest = 0;
            Int32.TryParse(System.Web.HttpContext.Current.Session["UserMosad"].ToString(), out mosadRequest);
            loggerMessage.MosadCode = mosadRequest;
            loggerMessage.Request = LoggerHelper.ToJson(param);
            loggerMessage.CurrentUser = System.Web.HttpContext.Current.Session["UserDomain"].ToString() + "/" + System.Web.HttpContext.Current.Session["UserName"].ToString();
            loggerMessage.IP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            int logId = new LogUtilityClass().InsertLog(loggerMessage);


            try
            {
                myResponse = service.AddPatientRelation(msg, param);
            }
            catch (FaultException faultEx)
            {
                // Handle specific service faults
                strError = string.Format("FaultException: {0}", faultEx.Message);
                Log4.Error(strError);

                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = faultEx.Message;
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = (faultEx.InnerException != null) ? faultEx.InnerException.Message : string.Empty;
                exMessage.Source = faultEx.Source;
                exMessage.TargetSite = (faultEx.TargetSite != null) ? faultEx.TargetSite.ToString() : string.Empty;
                exMessage.StackTrace = faultEx.StackTrace;
                strError = new LogUtilityClass().InsertErrorLog(exMessage, faultEx, loggerMessage.ServiceCode);
            }
            catch (CommunicationException commEx)
            {
                // Handle communication errors
                strError = string.Format("CommunicationException: {0}", commEx.Message);
                Log4.Error(strError);

                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = commEx.Message;
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = (commEx.InnerException != null) ? commEx.InnerException.Message : string.Empty;
                exMessage.Source = commEx.Source;
                exMessage.TargetSite = (commEx.TargetSite != null) ? commEx.TargetSite.ToString() : string.Empty;
                exMessage.StackTrace = commEx.StackTrace;
                strError = new LogUtilityClass().InsertErrorLog(exMessage, commEx, loggerMessage.ServiceCode);
            }
            catch (TimeoutException timeoutEx)
            {
                // Handle timeout errors
                strError = string.Format("TimeoutException: {0}", timeoutEx.Message);
                Log4.Error(strError);

                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = timeoutEx.Message;
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = (timeoutEx.InnerException != null) ? timeoutEx.InnerException.Message : string.Empty;
                exMessage.Source = timeoutEx.Source;
                exMessage.TargetSite = (timeoutEx.TargetSite != null) ? timeoutEx.TargetSite.ToString() : string.Empty;
                exMessage.StackTrace = timeoutEx.StackTrace;
                strError = new LogUtilityClass().InsertErrorLog(exMessage, timeoutEx, loggerMessage.ServiceCode);
            }
            catch (Exception ex)
            {
                // General exception handling
                strError = string.Format("Exception: {0}", ex.Message);
                Log4.Error(strError);

                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = ex.Message;
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = (ex.InnerException != null) ? ex.InnerException.Message : string.Empty;
                exMessage.Source = ex.Source;
                exMessage.TargetSite = (ex.TargetSite != null) ? ex.TargetSite.ToString() : string.Empty;
                exMessage.StackTrace = ex.StackTrace;
                strError = new LogUtilityClass().InsertErrorLog(exMessage, ex, loggerMessage.ServiceCode);
            }
            finally
            {
                if (service != null && service.State == CommunicationState.Faulted)
                {
                    service.Abort();  // Abort the service if it's in a faulted state
                }
                else
                {
                    service.Close();  // Close the service if everything is fine
                }
            }



            if (myResponse != null)
            {
                int StatusCode = myResponse.nituvOutput.PatientCollection[0].StatusCode;
                strError = StatusCode == 0 ? "" : myResponse.nituvOutput.PatientCollection[0].StatusDescription;
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));


                // for error purpose with params 
                if (strError.Length > 0)
                {
                    Log4.ErrorFormat("ClicksDataPatients/SetPatientTZToClicks  error on calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2},Error:{3}", TZnumber, Mosad, Session["UserName"].ToString(), strError);
                    ErrorsMessage exMessage = new ErrorsMessage();
                    exMessage.Message = "No Exeption";
                    exMessage.LogId = logId;
                    exMessage.TechnicalMessage = "Error on call to WS ";
                    exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                    string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

                }

            }
            else
            {
                strError = "שגיאה כללית בפניה לשירות";
                // for error purpose with params 
                Log4.ErrorFormat("ClicksDataPatients/SetPatientTZToClicks general error on calls to WS NituvAdd.svc TZ:{0},MosadCode:{1},User:{2}", TZnumber, Mosad, Session["UserName"].ToString());
                ErrorsMessage exMessage = new ErrorsMessage();
                exMessage.Message = "No Exeption";
                exMessage.LogId = logId;
                exMessage.TechnicalMessage = "Error on call to WS ";
                exMessage.Source = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(0).GetMethod().Name;
                string strErrorMessage = new LogUtilityClass().InsertErrorLog(exMessage, null, loggerMessage.ServiceCode);

            }


        }

        return strError;

    }
    private void CreateRequestWin(int SelectedIndex)
    {
        ViewState["CurrentGridRowNumber"] = grdResult.SelectedIndex;
        lblSavemessage.Text = " האם ברצונך לייצור בקשה חדשה להזמנה " + grdResult.DataKeys[SelectedIndex].Values["OrderNumber"].ToString();
        divYesNo.Visible = true;
        divYesNo.Style["display"] = "block"; // Make sure it is displayed
        divYesNo.Style["position"] = "absolute";
        divYesNo.Style["top"] = "300px";
        divYesNo.Style["left"] = "400px";
        divYesNo.Style["height"] = "110px";
        divYesNo.Style["width"] = "400px";
    }


    protected void btnCreateUpdateRequest_Click(object sender, EventArgs e)
    {
        Button btnTemp = (Button)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.NamingContainer;

        // Check if the button's text is "צור בקשה"
        if (btnTemp.Text == "צור בקשה")
        {
            // Logic for "צור בקשה" (Create Request)
            grdResult.SelectedIndex = tmpRow.RowIndex;

            // Directly create a new request without checking for sltStatus
            CreateRequestWin(tmpRow.RowIndex);
        }
        else if (btnTemp.Text == "ערוך בקשה")
        {
            // Logic for "ערוך בקשה" (Edit Request)

            // Get the OrderNumber from the current row's DataKeys
            string orderNumber = grdResult.DataKeys[tmpRow.RowIndex].Values["OrderNumber"].ToString();

            // Fetch the RequestID from the database based on the selected order number
            string requestID = GetRequestIDFromDatabase(orderNumber);  // Your function to fetch the RequestID

            // Construct the redirect URL
            string redirectUrl = "RequestMainForm.aspx?RequestID=" + requestID + "&OrderNumberManage=" + orderNumber;

            // Redirect to the URL
            Response.Redirect(redirectUrl);
        }
    }



    private void FormInit()
    {
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        DataSet dsRequetsersForOnline = objblOrders.GetRequetsersForOnline();
        if (dsRequetsersForOnline != null && dsRequetsersForOnline.Tables.Count > 0 && dsRequetsersForOnline.Tables[0].Rows.Count > 0)
        {
            inpRequester.DataSource = dsRequetsersForOnline.Tables[0];
            inpRequester.DataTextField = "groupdesc"; // Assuming this is the display text
            inpRequester.DataValueField = "RequesterGroup"; // Assuming this is the key value
            inpRequester.DataBind();

            // Add the "הכל" item
            inpRequester.Items.Insert(0, new ListItem("הכל", "0"));
        }
        DataSet dsOnlineOrderStatuses = objblOrders.GetOnlineOrderStatuses();
        if (dsOnlineOrderStatuses != null && dsOnlineOrderStatuses.Tables.Count > 0 && dsOnlineOrderStatuses.Tables[0].Rows.Count > 0)
        {
            inpOrderStatus.DataSource = dsOnlineOrderStatuses.Tables[0];
            inpOrderStatus.DataTextField = "OrderStatusDesc"; // Assuming this is the display text
            inpOrderStatus.DataValueField = "OrderStatus"; // Assuming this is the key value
            inpOrderStatus.DataBind();
        }


        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["SortOrder"] = "OrderNumber desc";
        ViewState["SortOrderDesc"] = "תאריך הזמנה בסדר יורד";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["MosadDemog"] = Session["UserMosadForDemo"].ToString();
        ViewState["RequesterGroup"] = 3; // bituah leumi ;
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["CurrentGridRowNumber"] = -1;
        // grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        //ClearFields();
        inpFromDate.Text = DateTime.Now.AddMonths(-1).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        divYesNo.Visible = false;
        SetSearchParams();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);

        //GetData();


    }

    protected void btnExcelExport_Click(object sender, EventArgs e)
    {
        //  SetSearchParams();
        //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);

    }
    private bool ValidateField()
    {
        string Error = "";

        if (inpTZNumber.Text.Trim().Length > 0)
        {
            if (!Utils.IsNumeric(inpTZNumber.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''ת.ז.''";
        }
        if (inpOrderNo.Text.Trim().Length > 0)
        {
            if (!Utils.isInteger(inpOrderNo.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''מס הזמנה.''";
        }
        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) && inpOrderNo.Text.Trim().Length == 0)
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";
        }

        try
        {
            if (DateTime.Parse(inpFromDate.Text) > DateTime.Parse(inpToDate.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
            //if (DateTime.Parse(inpUploadDate.Text) > DateTime.Today)
            //    Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''ת. קליטת קובץ'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline;text-align:center";
    }
    //private void SetDataOnGrid()
    //{
    //    ltrPages.Text = "";
    //    DataView vResult = new DataView((DataTable)Session["OrdersManageResult"]);
    //    vResult.Sort = ViewState["SortOrder"].ToString();
    //    grdResult.DataSource = vResult;
    //    grdResult.DataBind();


    //    if (grdResult.Rows.Count > 0)
    //    {
    //        trNoRowsMesage.Visible = false;
    //        lblResultMsg.Text = "נמצאו " + vResult.Count + " הזמנות ";
    //        lblSearchResult.Text = "";
    //        tblPaging.Visible = true;
    //    }
    //    else
    //    {
    //        lblSearchResult.Text = "לא נמצאו הזמנות בתחום המבוקש";
    //        trNoRowsMesage.Visible = true;
    //        lblResultMsg.Text = "";
    //        tblPaging.Visible = false;
    //    }

    //    int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
    //    if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
    //        PageNumber++;
    //    ViewState["TotalPageQty"] = PageNumber;

    //    //PAGE NUMBERING
    //    int PageSize = int.Parse(ViewState["PagesinList"].ToString());

    //    int FromPage = PageSize * ((grdResult.PageIndex) / PageSize);
    //    int ToPage = PageSize + PageSize * ((grdResult.PageIndex) / PageSize); ;
    //    if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
    //        ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

    //    if (grdResult.PageIndex > 0)
    //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
    //    else
    //        ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
    //    if (grdResult.PageIndex > 0)
    //    {
    //        if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
    //            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
    //        else
    //            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

    //    }
    //    else
    //        ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


    //    for (int i = FromPage; i < ToPage; i++)
    //    {
    //        int RealPage = i + 1;
    //        if (grdResult.PageIndex == i)
    //            ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
    //        else
    //            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
    //    }

    //    if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
    //    {
    //        if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
    //            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
    //        else
    //            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

    //    }
    //    else
    //        ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

    //    if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
    //        ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
    //    else
    //        ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



    //    //set text for paging 
    //    int CurrentPage = grdResult.PageIndex + 1;
    //    lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    //}
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";

        DataView vResult = new DataView((DataTable)Session["OrdersManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();

        grdResult.AllowPaging = true; // Enable paging
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());

        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " הזמנות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו הזמנות בתחום המבוקש";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }

        int PageNumber = (vResult.Count + grdResult.PageSize - 1) / grdResult.PageSize; // Calculate the total number of pages
        ViewState["TotalPageQty"] = PageNumber;

        // PAGE NUMBERING
        int PageSize = int.Parse(ViewState["PagesinList"].ToString());
        int FromPage = PageSize * (grdResult.PageIndex / PageSize);
        int ToPage = FromPage + PageSize;
        if (ToPage > PageNumber)
            ToPage = PageNumber;

        ltrPages.Text = GetPagingHtml(grdResult.PageIndex, FromPage, ToPage, PageNumber);

        int CurrentPage = grdResult.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }

    private string GetPagingHtml(int currentPageIndex, int fromPage, int toPage, int totalPageQty)
    {
        StringBuilder pagingHtml = new StringBuilder();

        // First page button
        if (currentPageIndex > 0)
            pagingHtml.Append("&nbsp;&nbsp;<a href=\"javascript:void(0)\" class='page' onclick=\"javascript:SetPage(0);\"><<</a>&nbsp;&nbsp;");
        else
            pagingHtml.Append("&nbsp;&nbsp;<span class='page' disabled><<</span>&nbsp;&nbsp;");

        // Previous page button
        if (currentPageIndex > 0)
            pagingHtml.Append("&nbsp;&nbsp;<a href=\"javascript:void(0)\" class='page' onclick=\"javascript:SetPage(" + (currentPageIndex - 1) + ");\">קודם</a>&nbsp;&nbsp;&nbsp;");
        else
            pagingHtml.Append("&nbsp;&nbsp;<span class='page' disabled>קודם</span>&nbsp;&nbsp;&nbsp;");

        // Page numbers
        for (int i = fromPage; i < toPage; i++)
        {
            int realPage = i + 1;
            if (currentPageIndex == i)
                pagingHtml.Append("<span class='pageActivate'>" + realPage + "</span>&nbsp;&nbsp;");
            else
                pagingHtml.Append("<a href=\"javascript:void(0)\" class='page' onclick=\"javascript:SetPage(" + i + ");\">" + realPage + "</a>&nbsp;&nbsp;");
        }

        // Next page button
        if (currentPageIndex < totalPageQty - 1)
            pagingHtml.Append("&nbsp;&nbsp;<a href=\"javascript:void(0)\" class='page' onclick=\"javascript:SetPage(" + (currentPageIndex + 1) + ");\">הבא</a>&nbsp;&nbsp;");
        else
            pagingHtml.Append("&nbsp;&nbsp;<span class='page' disabled>הבא</span>&nbsp;&nbsp;");

        // Last page button
        if (currentPageIndex < totalPageQty - 1)
            pagingHtml.Append("<a href=\"javascript:void(0)\" class='page' onclick=\"javascript:SetPage(" + (totalPageQty - 1) + ");\">>></a>&nbsp;&nbsp;");
        else
            pagingHtml.Append("&nbsp;&nbsp;<span class='page' disabled>>></span>&nbsp;&nbsp;");

        return pagingHtml.ToString();
    }

    private void GetData()
    {
        //GetNavigationRule();
        //lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            blBLOrdersManage objblOrders = new blBLOrdersManage();
            dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrdersForSearchRow = (dsBLOrdersForSearch.BLOrdersForSearchParamsRow)Session["OrdersSearchParams"];
            DataTable tblResult = objblOrders.GetOnlineOrder(OrdersForSearchRow).Tables[0];
            dsBLOrdersForSearch.OrderListDataTable tblOrdersList = new dsBLOrdersForSearch.OrderListDataTable();
            foreach (DataRow OrderRow in tblResult.Rows)
            {
                tblOrdersList.AddOrderListRow(int.Parse(OrderRow["OrderNumber"].ToString()));
            }
            //DataTable tblRequestsList = objblOrders.GetRequetsForOrders(int.Parse(ViewState["GeneralMosad"].ToString()), tblOrdersList).Tables[0];
            //ViewState["RequestsList"] = tblRequestsList;
            Session["OrdersManageResult"] = tblResult;
            SetDataOnGrid();
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.ForeColor = System.Drawing.Color.Red;
            lblSearchResult.Text = "לקבלת תוצאות חדשות יש להמתין " + ConfigurationManager.AppSettings["MinRequestTimeSpanSec"] + " שניות";
        }
        Session["LastRequestTime"] = DateTime.Now;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        if (ValidateField())
        {
            grdResult.PageIndex = 0;
            SetSearchParams();
            GetData();
        }
    }
    private void SetSearchParams()
    {
        dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable OrdersForSearchTable = new dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable();
        dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrderForSearchRow = OrdersForSearchTable.NewBLOrdersForSearchParamsRow();

        //OrderForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        OrderForSearchRow.Requester = int.Parse(inpRequester.SelectedValue);


        OrderForSearchRow.TZNumber = inpTZNumber.Text.Trim().Length > 0 ? long.Parse(inpTZNumber.Text) : long.Parse("0");
        OrderForSearchRow.LastName = inpLastName.Text;
        OrderForSearchRow.FirstName = inpFirstName.Text;
        OrderForSearchRow.OrderNumber = inpOrderNo.Text.Trim().Length > 0 ? int.Parse(inpOrderNo.Text) : int.Parse("0");
        OrderForSearchRow.OrderStatus = byte.Parse(inpOrderStatus.SelectedValue);

        OrderForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        OrderForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();



        OrderForSearchRow.FromDate = inpFromDate.Text == string.Empty ? DateTime.Now.AddMonths(-1) : DateTime.Parse(inpFromDate.Text);

        // Set ToDate to the current date
        OrderForSearchRow.ToDate = inpToDate.Text == string.Empty ? DateTime.Now : DateTime.Parse(inpToDate.Text);


        OrderForSearchRow.Mosad = Convert.ToInt32(Session["UserMosad"].ToString());



        Session["OrdersSearchParams"] = OrderForSearchRow;

    }
    //protected void sltStatus_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    DropDownList tmpList = (DropDownList)sender;
    //    GridViewRow tmpRow = (GridViewRow)tmpList.Parent.Parent;
    //    grdResult.SelectedIndex = tmpRow.RowIndex;
    //    Button tmpButton = (Button)tmpRow.FindControl("btnCreateUpdateRequest");

    //    if (tmpList.SelectedIndex > 0)
    //    {
    //        tmpButton.Text = "עדכן בקשה";

    //    }
    //    else
    //    {
    //        tmpButton.Text = "צור בקשה";

    //    }
    //}

    private void ClearFields()
    {
        inpRequester.DataValueField = "1";
        inpOrderStatus.DataValueField = "1";
        inpTZNumber.Text = string.Empty;
        inpLastName.Text = string.Empty;
        inpFirstName.Text = string.Empty;
        inpOrderNo.Text = string.Empty;
        inpFromDate.Text = DateTime.Now.AddMonths(-1).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

        tblPaging.Visible = false;
        grdResult.DataSource = null;
        grdResult.DataBind();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["OrdersSearchParams"] = null;
        ClearFields();
        SetSearchParams();
    }
    protected void btnPaging_Click(object sender, EventArgs e)
    {
        grdResult.SelectedIndex = -1;
        int CurrentPage = int.Parse(hidPageCode.Value);
        if (CurrentPage < 0)
            grdResult.PageIndex = 0;
        else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            grdResult.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["PagesinList"].ToString());
        else
        {
            if (grdResult.PageIndex - CurrentPage == int.Parse(ViewState["PagesinList"].ToString())) //change page 
                grdResult.PageIndex--;
            else
                grdResult.PageIndex = CurrentPage;
        }

        SetDataOnGrid();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.SelectedIndex = -1;
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();

    }
    protected void lnkTouristTZNumber_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        int OrderNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values["OrderNumber"].ToString());
        string BLOrderNumbers = grdResult.DataKeys[tmpRow.RowIndex].Values["BLOrderNumbers"].ToString();
        //CheckClalitTZnumber.FormInit(OrderNumber, BLOrderNumbers);
        //mpeCheckClalitTZnumber.Show();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        grdResult.SelectedIndex = -1;
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrdersForSearchRow = (dsBLOrdersForSearch.BLOrdersForSearchParamsRow)Session["OrdersSearchParams"];
        OrdersForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        OrdersForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();
        Session["OrdersSearchParams"] = OrdersForSearchRow;
        SetDataOnGrid();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        // Get the button that was clicked
        Button btnDelete = (Button)sender;

        // Get the OrderNumber from the CommandArgument
        string orderNumberStr = btnDelete.CommandArgument;

        // Split the OrderNumber to get OnLineOrderNumber and OnLineOrderYear
        if (orderNumberStr.Length >= 4)
        {
            string onLineOrderYear = orderNumberStr.Substring(orderNumberStr.Length - 4); // Last 4 digits
            string onLineOrderNumber = orderNumberStr.Substring(0, orderNumberStr.Length - 4); // Remaining digits

            // Perform deletion logic here using onLineOrderNumber and onLineOrderYear
            int onLineOrderYearInt;
            int onLineOrderNumberInt;

            if (int.TryParse(onLineOrderYear, out onLineOrderYearInt) && int.TryParse(onLineOrderNumber, out onLineOrderNumberInt))
            {
                // Example: Call a function to delete the order based on onLineOrderNumber and onLineOrderYear
                DataTable dtresult = DeleteOrder(onLineOrderNumberInt, onLineOrderYearInt);

                if (dtresult != null && dtresult.Rows.Count > 0 && dtresult.Rows[0]["Message"] != DBNull.Value)
                {
                    // Success message after the delete
                    ViewMessage();
                    lblMessage.Text = "הזמנה " + orderNumberStr + "  נימחקה בהצלחה.";
                    SetSearchParams();
                    GetData();
                }
                else
                {
                    ViewMessage();
                    // If an error occurred in the stored procedure, show the error message
                    lblMessage.Text = "שגיאה במחיקת הזמנה: " + dtresult.Rows[0]["Message"].ToString();
                }

                // Optional: Rebind the GridView to reflect the changes after deletion
                // GetData(); // Call your method to reload the grid data
            }
            else
            {
                ViewMessage();
                // Handle error for invalid order number format
                lblMessage.Text = "שגיאה בפורמט  מספר הזמנה";
            }
        }
        else
        {
            ViewMessage();
            // Handle case where the order number is too short
            lblMessage.Text = "מספר הזמנה אינו נכון !";
        }
    }

    // Example function to delete the order
    private DataTable DeleteOrder(int onLineOrderNumber, int onLineOrderYear)
    {
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        return objblOrders.DeleteOrder(onLineOrderNumber, onLineOrderYear, Session["UserName"].ToString()).Tables[0];
    }

    private string GetRequestIDFromDatabase(string orderNumber)
    {
        string requestID = "";
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        DataTable dt = objblOrders.GetRequestIDFromDatabase(orderNumber).Tables[0];
        // Add your logic to query the database and get the RequestID based on orderNumber
        // Example: SELECT RequestID FROM Requests WHERE OnlineOrderNumber = @orderNumber
        // Use ADO.NET, Entity Framework, or another method to get the value from the database

        return dt.Rows[0]["RequestID"].ToString();
    }


    protected void ddlRequestNumberYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddl.NamingContainer; // Get the current row

        Button btnCreateUpdateRequest = (Button)row.FindControl("btnCreateUpdateRequest");

        // If a valid value is selected, enable and change the button text to "ערוך בקשה"
        if (ddl.SelectedValue != "-1")
        {
            if (btnCreateUpdateRequest != null)
            {
                btnCreateUpdateRequest.Enabled = true;
                btnCreateUpdateRequest.Text = "ערוך בקשה";
                btnCreateUpdateRequest.CssClass = "btnClassGreen"; // Reset to normal class
            }
        }
        else
        {
            // If "בחר בקשה" is selected, disable the button and reset text
            if (btnCreateUpdateRequest != null)
            {
                btnCreateUpdateRequest.Enabled = false;
                btnCreateUpdateRequest.Text = "צור בקשה";
                btnCreateUpdateRequest.CssClass = "btnClassGreenDisabled"; // Add disabled CSS class
            }
        }
    }


    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Find the DropDownList and Button in the current row
            DropDownList ddlRequestNumberYear = (DropDownList)e.Row.FindControl("ddlRequestNumberYear");
            Button btnCreateUpdateRequest = (Button)e.Row.FindControl("btnCreateUpdateRequest");
            Button btnDelete = (Button)e.Row.FindControl("btnDelete");

            // Populate the DropDownList (if needed)
            string requestNumberYear = DataBinder.Eval(e.Row.DataItem, "RequestNumberYear").ToString();
            ddlRequestNumberYear.Items.Add(new ListItem("בחר בקשה", "-1"));
            ddlRequestNumberYear.Items.Add(new ListItem(requestNumberYear, requestNumberYear));
            ddlRequestNumberYear.SelectedIndex = 0; // Default selected item

            // Disable/Enable button logic for orderStatus
            string orderStatus = inpOrderStatus.SelectedValue;

            if (orderStatus == "2")
            {
                // Explicitly set ddlRequestNumberYear visibility and disable buttons
                if (ddlRequestNumberYear != null) ddlRequestNumberYear.Visible = true;
                if (btnCreateUpdateRequest != null)
                {
                    btnCreateUpdateRequest.Enabled = false;
                    btnCreateUpdateRequest.CssClass = "btnClassGreenDisabled"; // Add disabled CSS class
                }

                // Disable the delete button explicitly
                if (btnDelete != null)
                {
                    btnDelete.Enabled = false;
                    btnDelete.CssClass = "btnClassRedDisabled"; // Optionally change class to show disabled state
                }
            }
            else
            {
                // Re-enable the controls if the order status is not 2
                if (ddlRequestNumberYear != null) ddlRequestNumberYear.Visible = false;
                if (btnCreateUpdateRequest != null)
                {
                    btnCreateUpdateRequest.Enabled = true;
                    btnCreateUpdateRequest.CssClass = "btnClassGreen"; // Reset to normal class
                }

                if (btnDelete != null)
                {
                    btnDelete.Enabled = true;
                    btnDelete.CssClass = "btnClassRed"; // Optionally reset to normal class
                }
            }
        }
    }





    //protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        LinkButton tmpbtnCheckVasar = (LinkButton)e.Row.FindControl("lnkOrderFormTypes");
    //        if (tmpbtnCheckVasar != null)
    //            tmpbtnCheckVasar.Enabled = grdResult.DataKeys[e.Row.RowIndex].Values["Mosad"].ToString().Equals(ViewState["GeneralMosad"].ToString()) && int.Parse(grdResult.DataKeys[e.Row.RowIndex].Values["RequestQty"].ToString()) == 0; // allow only for main mosad 
    //        HyperLink tmpLink = (HyperLink)e.Row.FindControl("lnkFile");
    //        if (tmpLink != null)
    //        {
    //            if (grdResult.DataKeys[e.Row.RowIndex].Values["VasarFileName"].ToString().Length > 0)
    //                tmpLink.NavigateUrl = grdResult.DataKeys[e.Row.RowIndex].Values["VasarFileName"].ToString();
    //            else
    //            {
    //                tmpLink.NavigateUrl = "";
    //                tmpLink.Text = "אין קובץ";
    //            }
    //        }
    //        int VasarStatus = 0;
    //        HyperLink tmpLinkRows = (HyperLink)e.Row.FindControl("lnkOrderRows");
    //        if (tmpLinkRows != null)
    //        {
    //            tmpLinkRows.NavigateUrl = "../MainSite/BlOrdersRowsManage.aspx?OrderNumber=" + grdResult.DataKeys[e.Row.RowIndex].Values["OrderNumber"].ToString() + "&isServices=1";
    //            tmpLinkRows.Attributes["onclick"] = "SetSelectedRow(this) ; return GB_showCenter('פרטי הזמנה', this.href,500,990)";
    //        }

    //        if (grdResult.DataKeys[e.Row.RowIndex].Values["TZnumber"].ToString().Substring(0, 2).Equals("77"))   //  Tourist
    //        {
    //            Label lblTZ = (Label)e.Row.FindControl("lblFullTZnumber");
    //            LinkButton lnkTZ = (LinkButton)e.Row.FindControl("lnkTouristTZNumber");
    //            if (lblTZ != null && lnkTZ != null)
    //            {
    //                lblTZ.Visible = false;
    //                lnkTZ.Visible = true;
    //                if (grdResult.DataKeys[e.Row.RowIndex].Values["FullTZnumberClalit"].ToString().Length > 0)
    //                {
    //                    lnkTZ.ToolTip = "ת.ז. בכללית: " + grdResult.DataKeys[e.Row.RowIndex].Values["FullTZnumberClalit"].ToString();

    //                }
    //                else
    //                {

    //                }
    //            }
    //        }



    //    }

    //}



}
