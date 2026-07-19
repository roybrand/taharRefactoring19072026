using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_BLCheckClalitTZnumber : System.Web.UI.UserControl
{
    public event EventHandler OnClickOKTZButton;
    public event EventHandler OnAnyActionTZ;
    protected void Page_Load(object sender, EventArgs e)
    {
        divYesNoTZ.Attributes["style"] = "position:absolute;width:400px;height:110px;display:none; top:100px;left:100px;";
    }
    public void FormInit(int OrderNumber,string BLOrderList)
    {
        ViewState["OrderNumber"] = OrderNumber;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        lblOrderProps.Text ="מספר הזמנה מרוכזת: "+ OrderNumber +" , "+ " מספרי הזמנות ביטוח לאומי :" + BLOrderList;
        lblErrorMessage.Visible = false;
        ClearFields();
         GetData();
    }
    private void GetData()
    {
        blBLOrdersManage objOrders = new blBLOrdersManage();
      //  GetData order data
        DataTable tblResult = objOrders.GetBLOrderPatientProps(int.Parse(ViewState["OrderNumber"].ToString())).Tables[0];
        DateTime Birthdate,DeathDate;
        long TZClalit = 0;
        if (tblResult.Rows.Count > 0)
        {
            long.TryParse(tblResult.Rows[0]["TZNumberClalit"].ToString(), out TZClalit);
            if (TZClalit > 0) // alredy jas TZ 
            {
                inpTZNumber.Text = TZClalit.ToString();
                CheckTZInClalit();
            }
            DateTime.TryParse(tblResult.Rows[0]["BirthDate"].ToString(), out Birthdate);
            DateTime.TryParse(tblResult.Rows[0]["DeathDate"].ToString(), out DeathDate);

            inpBirthDateBL.Text = Birthdate>DateTime.MinValue? Birthdate.ToString("dd/MM/yyyy"):"";
            inpDeathDateBL.Text = DeathDate > DateTime.MinValue ? DeathDate.ToString("dd/MM/yyyy") : "";
            inpPassportBL.Text = tblResult.Rows[0]["PassportNumber"].ToString();
            inpFullTZNumberBL.Text = tblResult.Rows[0]["FullTZnumber"].ToString();
            inpPatientNameBL.Text = tblResult.Rows[0]["FirstNameEng"].ToString();
            inpPatienLastNameBL.Text = tblResult.Rows[0]["LastNameEng"].ToString();
            inpPatientNameBLHeb.Text = tblResult.Rows[0]["FirstNameHeb"].ToString();
            inpPatientLastNameBLHeb.Text = tblResult.Rows[0]["LastNameHeb"].ToString();
            inpCountryBL.Text = tblResult.Rows[0]["Country"].ToString();
        }
  
    }
    protected void btnUpdateTZ_Click(object sender, EventArgs e)
    {
        divYesNoTZ.Attributes["style"] = "position:absolute;top:100px;left:100px;display:inline;height:110px;width:400px;";
        if (OnAnyActionTZ != null)
            OnAnyActionTZ(this, e);
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
       
        blBLOrdersManage objOrder = new blBLOrdersManage();
        int CheckDigitClalit, OrderNumber;
        long TZNumberClalit;
        DateTime DeathDate;

        DateTime.TryParse(inpDeathDate.Text, out DeathDate);
        int.TryParse(ViewState["OrderNumber"].ToString(), out OrderNumber);
        int.TryParse(inpCheckNumber.Text, out CheckDigitClalit);
        long.TryParse(inpTZNumber.Text, out TZNumberClalit);
        ///   update TZ in order
        blBLOrdersManage objOrders = new blBLOrdersManage();
        objOrders.UpdateOrderPatientTZClalit(OrderNumber, TZNumberClalit, CheckDigitClalit, DeathDate);
        if (OnClickOKTZButton != null)
            OnClickOKTZButton(this, e);
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
      
    }

    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        lblErrorMessage.Visible = false;
        btnUpdateTZ.Enabled = false;
        ClearFields();

        if (Utils.isLong(inpTZNumber.Text))
        {

            blSysTablesGeneral objGeneral = new blSysTablesGeneral();
            string Message = int.Parse(Session["MosadType"].ToString()) == 1 ? objGeneral.CheckTZInBlackList(long.Parse(inpTZNumber.Text)) : "";

            if (Message.Length == 0)
            {
                if (!CheckTZInClalit())
                {

                    lblErrorMessage.Text = "ת.ז. לא נכונה ";
                    lblErrorMessage.Visible = true;
                }
                else
                    btnUpdateTZ.Enabled = true;
            }
            else
            {

                lblErrorMessage.Text = Message;
                lblErrorMessage.Visible = true;

            }
        }
        else
        {
            lblErrorMessage.Visible = true;
            lblErrorMessage.Text = "יש להזין ערך נומרי שלם";
        }
        inpTZNumber.Focus();
        if (OnAnyActionTZ != null)
            OnAnyActionTZ(this, e);

    }

    private bool  CheckTZInClalit()
    {

        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataRow tmpRow = null;
        string ErrorMessage = "";
        tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);


        if (tmpRow != null)
        {

            inpCheckNumber.Text = tmpRow["SifratBikoret"].ToString();
            inpPatientName.Text = tmpRow["FirstName"].ToString();
            inpPatientLastName.Text = tmpRow["LastName"].ToString();
            inpBirthDate.Text = ((DateTime)tmpRow["BirthDate"]) == DateTime.MinValue ? "" : ((DateTime)tmpRow["BirthDate"]).ToString("dd/MM/yyyy");
            inpDeathDate.Text = ((DateTime)tmpRow["DeathDate"]) == DateTime.MinValue ? "" : ((DateTime)tmpRow["DeathDate"]).ToString("dd/MM/yyyy");

            return true;

        }
        else
        {
            if (ErrorMessage.Length > 0)
            {
                lblErrorMessage.Visible = true;
                lblErrorMessage.Text = ErrorMessage;
            }
            return false;
        }
    }
    private void ClearFields()
    {
        inpBirthDate.Text = "";
        inpDeathDate.Text = "";
        inpCheckNumber.Text = "";
        inpPassport.Text = "";
        inpPatientLastName.Text = "";
        inpPatientName.Text = "";
    }

}