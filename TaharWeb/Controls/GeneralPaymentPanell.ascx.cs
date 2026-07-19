using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using DALLibrary.DataSets;


public partial class Controls_GeneralPaymentPanell : System.Web.UI.UserControl
{
    //public event EventHandler OnUpdateClinicBill;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            SetData();
        else
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";

    }
    private void SetData()
    {
        ViewState["TotalSum"] = 0;
        blRequirements objblRequests = new blRequirements();
        DataSet dsDPTables = objblRequests.GetDTMGeneralDPTTables();
        PageBuilding.BindCombosAndListsToPage(pnlPayment, dsDPTables);
        //PageBuilding.SetFieldsDataOnPage(pnlPayment, "GeneralPayment", false, true,null);
        try
        {
            inpStepTypes.SelectedIndex = -1;
            inpStepTypes.Items.FindByValue("2").Selected = true;
        }
        catch 
        {
            
           
        }
       
       
    }

    protected void btnPayment_Click(object sender, EventArgs e)
    {

        if (ViewState["DTMID"] != null || ViewState["DTMTable"] != null)
            RunDTMPayment();
        else if (ViewState["RequestID"] != null)
            RunRequestPayment();


    }
    private void RunDTMPayment()
    {
        if (isSumsEqual())
        {
            blRequirements objRequirements = new blRequirements();
            dsDTMPayments.DTMPaymentsDataTable RequirementsTable = new dsDTMPayments.DTMPaymentsDataTable();
            dsDTMPayments.DTMPaymentsRow DTMPaymentsRow = RequirementsTable.NewDTMPaymentsRow();

            
            DTMPaymentsRow.PaymentType = byte.Parse(inpPaymentType.SelectedValue);
            DTMPaymentsRow.CreateUser = Session["UserName"].ToString();
            DTMPaymentsRow.PaymentStepType = byte.Parse(inpStepTypes.SelectedValue);

            switch (DTMPaymentsRow.PaymentType)
            {
                case 1: DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 2: DTMPaymentsRow.CheckNumber = long.Parse(inpCheckNumber.Text);
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpCheckDate.Text);
                    DTMPaymentsRow.BankNumber = int.Parse(inpBankCode.Text);
                    DTMPaymentsRow.BranchNumber = int.Parse(inpBranchNumber.Text);
                    DTMPaymentsRow.AccountNumber = long.Parse(inpAccountNumber.Text);
                    DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    break;
                case 3: DTMPaymentsRow.CardType = byte.Parse(inpCardTypes.SelectedValue);
                    DTMPaymentsRow.CardNumber = inpCardNumber.Text;
                    DTMPaymentsRow.CardValidTo = inpCardValid.Text;
                    DTMPaymentsRow.CardHolderTZ = long.Parse(inpCardHolderName.Text);
                    DTMPaymentsRow.CardHolderName = inpCardHolderName.Text;
                    DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 4: DTMPaymentsRow.BankAsmahta = inpHasmahta.Text;
                    DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 5: DTMPaymentsRow.PostBank = inpPostNumber.Text;
                    DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 7: DTMPaymentsRow.BankAsmahta = inpHasmahta.Text;
                    DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 10: break;
                default: DTMPaymentsRow.ClinicBill = inpClinicBill.Text;
                    DTMPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
            }

            DTMPaymentsRow.Sum = decimal.Parse(inpSumToPay.Text);
            inpSumToPay.Text = "";
            inpClinicBill.Text = "";

            if (ViewState["DTMTable"] != null)
            {
                dsDTMs.DTMsDataTable DTMTable = (dsDTMs.DTMsDataTable)ViewState["DTMTable"];
                foreach (dsDTMs.DTMsRow DTMRow in DTMTable.Rows)
                {
                    DTMPaymentsRow.DTMID = DTMRow.DTMCode;
                    objRequirements.AddDTMPayment(DTMPaymentsRow);
                }
            }
            else
            {
                DTMPaymentsRow.DTMID = long.Parse(ViewState["DTMID"].ToString());
                objRequirements.AddDTMPayment(DTMPaymentsRow);
                inpSumToPay.Text = "";
                inpClinicBill.Text = "";
            }
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "RunPayment()", true);
        }
        else
        {
            lblMessage.Text = lblMessage.Text.Length==0 ? "אי התאמה בין סה''כ לתשלום לסכום שהוזן": lblMessage.Text;
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";
        }
    }
    private void RunRequestPayment()
    {
        if (isSumsEqual())
        {
            blRequirements objRequirements = new blRequirements();
            dsRequirementsPayments.RequirementsPaymentsDataTable tblTemp = new dsRequirementsPayments.RequirementsPaymentsDataTable();
            dsRequirementsPayments.RequirementsPaymentsRow RequirementsPaymentsRow = tblTemp.NewRequirementsPaymentsRow();

            RequirementsPaymentsRow.RequirementID = long.Parse(ViewState["RequestID"].ToString());
            RequirementsPaymentsRow.PaymentType = byte.Parse(inpPaymentType.SelectedValue);
            RequirementsPaymentsRow.CreateUser = Session["UserName"].ToString();
            RequirementsPaymentsRow.PaymentStepType = byte.Parse(inpStepTypes.SelectedValue);

            switch (RequirementsPaymentsRow.PaymentType)
            {
                case 1: RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                    RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 2: RequirementsPaymentsRow.CheckNumber = long.Parse(inpCheckNumber.Text);
                    RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpCheckDate.Text);
                    RequirementsPaymentsRow.BankNumber = int.Parse(inpBankCode.Text);
                    RequirementsPaymentsRow.BranchNumber = int.Parse(inpBranchNumber.Text);
                    RequirementsPaymentsRow.AccountNumber = long.Parse(inpAccountNumber.Text);
                    RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                    break;
                case 3: RequirementsPaymentsRow.CardType = byte.Parse(inpCardTypes.SelectedValue);
                    RequirementsPaymentsRow.CardNumber = inpCardNumber.Text;
                    RequirementsPaymentsRow.CardValidTo = inpCardValid.Text;
                    RequirementsPaymentsRow.CardHolderTZ = long.Parse(inpCardHolderName.Text);
                    RequirementsPaymentsRow.CardHolderName = inpCardHolderName.Text;
                    RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                    RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 4: RequirementsPaymentsRow.BankAsmahta = inpHasmahta.Text;
                    RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                    RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 5: RequirementsPaymentsRow.PostBank = inpPostNumber.Text;
                    RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                    RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 7: RequirementsPaymentsRow.BankAsmahta = inpHasmahta.Text;
                       RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                       RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                    break;
                case 10: break;
                default:
                          RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
                          RequirementsPaymentsRow.CheckDate = DateTime.Parse(inpPayDate.Text);
                          break;
            }

            RequirementsPaymentsRow.Sum = decimal.Parse(inpSumToPay.Text);
            inpSumToPay.Text = "";
            inpClinicBill.Text = "";
            objRequirements.AddPaymentbyRequestLevel(RequirementsPaymentsRow);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "RunPayment()", true);
        }
       
    }
    public void SetDTMID(long DTMIDID)
    {
        ViewState["DTMID"] = DTMIDID;
    }
    public void SetRequestID(long RequestID)
    {
        ViewState["RequestID"] = RequestID;
    }
    public void UpdateTotalSum(decimal Sum)
    {
        ViewState["TotalSum"] = Sum;
    }
    public void SetDTMTable(dsDTMs.DTMsDataTable DTMTable)
    {
        ViewState["DTMTable"] = DTMTable;
    }
    private bool isSumsEqual()
    {
        lblMessage.Text = "";
        if (inpSumToPay.Text.Trim().Length == 0)
        { lblMessage.Text = "יש להזין סכום לתשלום"; }
        else
        if (decimal.Parse(ViewState["TotalSum"].ToString()) != decimal.Parse(inpSumToPay.Text))
        {
            lblMessage.Text = "אי התאמה בין סה''כ לתשלום לסכום שהוזן";
        }


        switch (byte.Parse(inpPaymentType.SelectedValue))
        {
            case 1: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
            case 2:
                if (!Utils.isLong(inpCheckNumber.Text))
                    lblMessage.Text += "<br>" + "יש להזין ערך נומרי לשדה מספר הצ'יק";
                if (!Utils.isInteger(inpBankCode.Text))
                    lblMessage.Text += "<br>" + "יש להזין ערך נומרי לשדה קוד בנק";
                if (!Utils.isInteger(inpBranchNumber.Text))
                    lblMessage.Text += "<br>" + "יש להזין ערך נומרי לשדה מספר סניף בנק";
                if (!Utils.isLong(inpAccountNumber.Text))
                    lblMessage.Text += "<br>" + "יש להזין ערך נומרי לשדה מספר חשבון בנק";
                break;
            case 3:
                if (!Utils.isInteger(inpCardHolderName.Text))
                    lblMessage.Text += "<br>" + "יש להזין ערך נומרי לשדה ת.ז. מחזיק הכרטיס";
                if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";

                break;

            case 4: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
            case 5: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
            case 6: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
            case 7: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
            case 10:
                break;

            default: if (!Utils.IsDate(inpPayDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך תשלום";
                break;
        }


        if(lblMessage.Text.Length>0)
        {
                    
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "payment", "ViewDiv(" + inpPaymentType.SelectedValue + ");", true);
            return false;
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";
            return true;
        }
     
    }
    protected void inpPaymentType_SelectedIndexChanged(object sender, EventArgs e)
    {
                divCheck.Attributes["style"]="display:none";
                divHarshaa.Attributes["style"]="display:none";
                divPostBank.Attributes["style"]="display:none";
                divClinic.Attributes["style"]="display:none";
                divCreditCard.Attributes["style"]="display:none";
                tdinpPayDate.Visible = true;
                tdlblPayDate.Visible = true;
                switch (int.Parse(inpPaymentType.SelectedValue)) {
                    case 1: divClinic.Attributes["style"]="display:inline"; break;
                    case 2: divCheck.Attributes["style"]="display:inline"; 
                         tdinpPayDate.Visible = false;
                         tdlblPayDate.Visible = false;
                        break;
                    case 3: divCreditCard.Attributes["style"]="display:inline"; break;
                    case 4: divHarshaa.Attributes["style"]="display:inline"; break;
                    case 5: divPostBank.Attributes["style"]="display:inline"; break;
                    case 7: divHarshaa.Attributes["style"]="display:inline"; break;
                    default: break;
                }
    }

    public void ClearPaymentData()
    {

    }

    public void CheckPaymentFields()
    {
        if(Request["DTMStatus"] != null && int.Parse(Request["DTMStatus"].ToString()) == 3)        
        {
            lblPaymentType.Visible = false;
            lblStepTypes.Visible = false;
            lblSumToPay.Visible = false;
            inpPaymentType.Visible = false;
            inpStepTypes.Visible = false;
            inpSumToPay.Visible = false;
            btnPayment.Visible = false;
            inpSumToPay.Text = "";
            tdlblPayDate.Visible = false;
            tdinpPayDate.Visible = false;
            btnUpdateBill.Visible = true;
            inpClinicBill.Enabled = true;
        }
        else
        {
            lblPaymentType.Visible = true;
            lblStepTypes.Visible = true;
            lblSumToPay.Visible = true;
            inpPaymentType.Visible = true;
            inpStepTypes.Visible = true;
            inpSumToPay.Visible = true;
            btnPayment.Visible = true;                       
            inpClinicBill.Enabled = true;
            tdlblPayDate.Visible = true;
            tdinpPayDate.Visible = true;
            btnUpdateBill.Visible = false;
        }

    }

    protected void btnUpdateBill_Click(object sender, EventArgs e)
    {
        blRequirements objblRequirements = new blRequirements();
        objblRequirements.UpdateClinicBillInDTMPayments(int.Parse(Request["DTMCode"].ToString()), inpClinicBill.Text, Session["UserName"].ToString());        
        inpClinicBill.Text = "";

        //if (OnUpdateClinicBill != null)
        //    OnUpdateClinicBill(this, e); 
    }
}
