using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using DALLibrary.DataSets;

public partial class Controls_PaymentPanel : System.Web.UI.UserControl
{
   
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void CheckUserRights()
    {
        blSecurity objblSecurity = new blSecurity();
        lnkManualDiscount.Visible = objblSecurity.IsObjectPermittedForUser(lnkManualDiscount.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
    }

    public void SetData(DataSet dsData, DataSet dsCombos, long RequirementID)
    {
        bool isWritable = true;
        ViewState["RequirementID"] = RequirementID;
        if (Session["isLogicalMosad"].ToString().Equals("1"))
            grdPayments.Columns[6].Visible = false;

        if (dsData.Tables[0].Rows.Count > 0 && RequirementID > 0)
        {
            ViewState["InnerStatus"] = dsData.Tables[0].Rows[0]["InnerStatus"].ToString();
            decimal RemainToPay = 0;
            decimal.TryParse(dsData.Tables[0].Rows[0]["RemainToPay"].ToString(), out RemainToPay);
            isWritable = RemainToPay > 0 && short.Parse(ViewState["InnerStatus"].ToString()) != 30;
        }
        else
        {
            ViewState["InnerStatus"] = 0;
            isWritable = true;
           
        }
        lnkManualDiscount.Visible = true;
        PageBuilding.BindCombosAndListsToPage(pnlPayment, dsCombos);
        if (RequirementID > 0)
        {
            PageBuilding.SetFieldsDataOnPage(pnlPayment, "RequirementInfo", true, isWritable, dsData.Tables[0].Rows[0]);

            decimal discountSum = 0, discountPercent = 0;
            decimal.TryParse(dsData.Tables[0].Rows[0]["ManualDiscountSum"].ToString(),out discountSum);
            decimal.TryParse(dsData.Tables[0].Rows[0]["DiscountPersent"].ToString(), out discountPercent);
            ViewState["DiscountPersent"] = discountPercent;
            inpManualDiscSum.Text = discountSum.ToString("N1");
            inpDiscountPersent.Text = discountPercent.ToString("N1");
            inpDiscount.Text = discountPercent.ToString("N1");
            if (inpTotalCostSum.Text=="")
            {
                inpTotalCostSum.Text = "0";
            }
            if (decimal.Parse(inpTotalCostSum.Text) == 0)
            {
                trpayments.Visible = false;
                inpDiscount.Text = "0";
            }
            ViewState["TotalSum"] = inpRemainToPay.Text;
            decimal RemainToPay = 0;
            decimal.TryParse(inpRemainToPay.Text, out RemainToPay);
            if (RemainToPay < 0)
            {
                inpRemainToPay.Font.Bold = true;
                inpRemainToPay.ForeColor = System.Drawing.Color.Red;
            }
            GetPaymentsForRequirement();
            CheckPaymentFields();
            inpDiscount.ToolTip = decimal.Parse(inpDiscount.Text.Trim()) == 0 ? "אין הנחה" : dsData.Tables[0].Rows[0]["DiscountReason"].ToString();
                //inpDiscount.Text.Trim().Equals("0") ? "אין הנחה" : dsData.Tables[0].Rows[0]["DiscountReason"].ToString();
            //  inpDiscount.ReadOnly = dsData.Tables[0].Rows[0]["isManualDiscount"].ToString().Equals("0");
            if (dsData.Tables[0].Rows[0]["RemainToPay"].ToString()=="")
            {
                dsData.Tables[0].Rows[0]["RemainToPay"] = 0;
            }
            if (decimal.Parse(dsData.Tables[0].Rows[0]["RemainToPay"].ToString()) < 0)
                inpPayed.Text = dsData.Tables[0].Rows[0]["PayedReal"].ToString();

            inpStepTypes.Enabled = false; // at 4.02.18
            try
            {
                inpStepTypes.SelectedIndex = -1;
                var val = inpStepTypes.Items.FindByValue("1");
                if (val!=null)
                    val.Selected = true;  // prepay
                

            }
            catch
            {


            }
            try
            {
                if (dsData.Tables[0].Rows[0]["ManualDiscountReason"].ToString().Length > 0)
                {
                    inpDiscountReason.SelectedIndex = -1;
                    inpDiscountReason.Items.FindByValue(dsData.Tables[0].Rows[0]["ManualDiscountReason"].ToString()).Selected = true;
                }
            }
            catch
            {

            }
            if (isWritable)
            {
               // inpStepTypes.Enabled = false;  // true   at 4.02.18
                inpPaymentType.Enabled = true;
                inpSumToPay.ReadOnly = false;
                inpClinicBill.ReadOnly = false;
                btnPayment.Enabled = true;
            }
            else
            {
                //  inpStepTypes.Enabled = false; at 4.02.18
                inpPaymentType.Enabled = false;
                inpSumToPay.ReadOnly = true;
                inpClinicBill.ReadOnly = true;
                btnPayment.Enabled = false;
            }
        }
        if (int.Parse(Session["isLogicalMosad"].ToString()) == 1 || int.Parse(Session["UserMosad"].ToString()) != 90000)
        {
            tblPaymentPanel.Visible = false;
            tblPaymentPanelReadOnly.Visible = true;
        }
        else
        {
            tblPaymentPanel.Visible = true;
            tblPaymentPanelReadOnly.Visible = false;
        }
        CostINfoRow.Visible = true;

        CheckUserRights();
    }

    protected void btnPayment_Click(object sender, EventArgs e)
    {
        if (isSumsEqual())
        {

            blRequirements objRequirements = new blRequirements();
            dsRequirementsPayments.RequirementsPaymentsDataTable tblTemp = new dsRequirementsPayments.RequirementsPaymentsDataTable();
            dsRequirementsPayments.RequirementsPaymentsRow RequirementsPaymentsRow = tblTemp.NewRequirementsPaymentsRow();

            RequirementsPaymentsRow.RequirementID = long.Parse(ViewState["RequirementID"].ToString());
            RequirementsPaymentsRow.PaymentType = byte.Parse(inpPaymentType.SelectedValue);
            RequirementsPaymentsRow.CreateUser = Session["UserName"].ToString();
            RequirementsPaymentsRow.PaymentStepType = byte.Parse(inpStepTypes.SelectedValue);
            RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;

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
                case 6: RequirementsPaymentsRow.ClinicBill = inpClinicBill.Text;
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

            int NewInnerStatus = 7;
            if (int.Parse(inpStepTypes.SelectedValue) == 4)
            {
               NewInnerStatus = 32;
            }
           
                RequirementsPaymentsRow.Sum = decimal.Parse(inpSumToPay.Text);
            bool isFinish ;
            if ((decimal.Parse(inpSumToPay.Text) == decimal.Parse(ViewState["TotalSum"].ToString()) && !inpStepTypes.SelectedValue.Equals("1")) || inpStepTypes.SelectedValue.Equals("4"))
                isFinish = true;
            else
                isFinish = false;
            inpSumToPay.Text = "";
            inpClinicBill.Text="";

            objRequirements.AddPayment(RequirementsPaymentsRow, isFinish, NewInnerStatus);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "Refresh()", true);
        }
       
      
    }
    private void GetPaymentsForRequirement()
    {
        blRequirements objRequirements = new blRequirements();
        DataView vResult=new DataView( objRequirements.GetPaymentsForRequirement(long.Parse( ViewState["RequirementID"].ToString())).Tables[0]);
        vResult.Sort = "CreateDate desc";
        grdPayments.DataSource = vResult;
        grdPayments.DataBind();
        if (vResult.Count > 0)
        {
            lnkPayments.Visible = true;
            lnkPaymentsReadOnly.Visible = true;
        }
        else
        {
            lnkPayments.Visible = false;
            lnkPaymentsReadOnly.Visible = false;
        }
       

    }
    private bool isSumsEqual()
    {
        lblMessage.Text = "";



        if (!Utils.IsDecimal(inpSumToPay.Text))
        {
            inpSumToPay.Text = "0";
            lblMessage.Text = "יש להזין ערך נומרי לשדה סכום";
        }
        else
        {
            if (decimal.Parse(inpSumToPay.Text) == 0)
            {
                lblMessage.Text = "יש להזין סכום שונה מ 0";
            }
            else
            {
                if (!inpStepTypes.SelectedValue.Equals("1") && !inpStepTypes.SelectedValue.Equals("4"))   // not pre pay  or not zikuy
                {
                    if (decimal.Parse(ViewState["TotalSum"].ToString()) != decimal.Parse(inpSumToPay.Text))
                    {
                        lblMessage.Text = "אי התאמה בין סה''כ לתשלום לסכום שהוזן";
                    }
                }
                else if(inpStepTypes.SelectedValue.Equals("1"))
                {
                    if (decimal.Parse(ViewState["TotalSum"].ToString()) < decimal.Parse(inpSumToPay.Text))
                    {
                        lblMessage.Text = "יש להזין סכום קטן או שווה לסכום לתשלום";
                    }
                }
            }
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
                if (!Utils.IsDate(inpCheckDate.Text))
                    lblMessage.Text += "<br>" + "יש להזין תאריך תקין לשדה תאריך הצ'יק";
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

        //if (inpClinicBill.Text.Trim().Length == 0)
        //{
        //    lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" + "יש להזין מספר קבלה" : "יש להזין מספר קבלה";
        //}
      
        if (lblMessage.Text.Length > 0)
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
    protected void grdPayments_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdPayments.EditIndex = -1;
        GetPaymentsForRequirement();
        divPayments.Attributes["style"] = "position:absolute;width:820px;top:260px;left:50px;display:inline";
    }
    protected void grdPayments_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdPayments.EditIndex = e.NewEditIndex;
        GetPaymentsForRequirement();
        divPayments.Attributes["style"] = "position:absolute;width:820px;top:260px;left:50px;display:inline";
    }
    protected void grdPayments_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int PaymentRowID = int.Parse(grdPayments.DataKeys[e.RowIndex].Values[0].ToString());
        string Kabala = ((TextBox)grdPayments.Rows[e.RowIndex].FindControl("txtClinicBill")).Text;
        blRequirements objRequirements = new blRequirements();
        objRequirements.UpdatePaymentKabala(PaymentRowID, Kabala, Session["UserName"].ToString());
        grdPayments.EditIndex = -1;
        GetPaymentsForRequirement();
        divPayments.Attributes["style"] = "position:absolute;width:820px;top:260px;left:50px;display:inline";
    }
    protected void inpDiscount_TextChanged(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        if (!Utils.isInteger(inpDiscount.Text))
        {
            inpDiscount.Text = "0";
            lblMessage.Text = "יש להזין ערך נומרי שלם לשדה הנחה";
        }
        else
        {
            blRequirements objRequirements = new blRequirements();
            objRequirements.UpdateRequirementDiscount(long.Parse(ViewState["RequirementID"].ToString()), int.Parse(inpDiscount.Text),Session["UserName"].ToString());
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "Refresh()", true);
        }

        if (lblMessage.Text.Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";
       
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";
            
        }
    }
    private void CheckPaymentFields()
    {
        decimal RemainToPay;
        decimal.TryParse(inpRemainToPay.Text, out RemainToPay);               
       
        if (int.Parse(inpStepTypes.SelectedValue) == 4)
        {
            btnPayment.Visible = true;
            inpSumToPay.Text = inpPayed.Text;
            inpPaymentType.Enabled = false;
            inpClinicBill.Enabled = false;
        }
        else if (RemainToPay == 0)
        {
            btnPayment.Visible = false;
            inpPaymentType.Enabled = false;
            inpClinicBill.Enabled = false;
            btnPayment.Visible = false;
            inpSumToPay.Text = "";

        }
        else if (ViewState["InnerStatus"].ToString().Equals("32")) //zikuy
        {
            inpSumToPay.Enabled = false;
            btnPayment.Visible = false;
            inpPaymentType.Enabled = false;
            inpClinicBill.Enabled = false;
            inpStepTypes.Enabled = false;
        }
        else
        {
            btnPayment.Visible = true;
            inpPaymentType.Enabled = true;
            inpClinicBill.Enabled = true;
            inpSumToPay.Enabled = true;
        }
    }
    protected void inpStepTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckPaymentFields();
    }

    protected void btnSetManualDiscount_Click(object sender, EventArgs e)
    {
        if (CheckManualDiscountFields())
        {
            blRequirements objRequirements = new blRequirements();

            objRequirements.UpdateManualDiscount(long.Parse(ViewState["RequirementID"].ToString()), decimal.Parse(inpManualDiscSum.Text), decimal.Parse(ViewState["DiscountPersent"].ToString()), short.Parse(inpDiscountReason.SelectedValue),Session["UserName"].ToString());
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "Refresh()", true);
        }
        else
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "discwind", "viewDiscount();", true);
    }
    private bool CheckManualDiscountFields()
    {
        lblMessage.Text = "";
        if (!Utils.IsDecimal(inpManualDiscSum.Text) || !Utils.IsDecimal(inpDiscountPersent.Text))
        { lblMessage.Text = "יש להזין ערך נומרי לשדה סכום הנחה/אחוז הנחה"; }
        else
        if (inpDiscountReason.SelectedIndex == 0 && decimal.Parse(inpManualDiscSum.Text)>0)
        {
            lblMessage.Text +="<br/>"+ "יש לבחור סיבת הנחה";
        }
        
        

       
       // divDiscount.Attributes["style"] = "position:absolute;width:300px;top:360px;left:400px;display:inline";
        
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";
            return false;
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";
            return true;
        }
        
    }
    protected void inpManualDiscSum_TextChanged(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        if (!Utils.IsDecimal(inpManualDiscSum.Text))
        { lblMessage.Text = "יש להזין ערך נומרי לשדה סכום הנחה"; }
        else
            if (decimal.Parse(inpManualDiscSum.Text) > decimal.Parse(inpTotalCostSum.Text))
            {
                lblMessage.Text += "<br/>" + "סכום הנחה גדול מעלות הדרישה";
            }
        

        if (lblMessage.Text.Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";
            
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";
            CalculateManualDiscount(2);
        }
        //divDiscount.Attributes["style"] = "position:absolute;width:300px;top:360px;left:400px;display:inline";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "discwind", "viewDiscount();", true);
    }
    protected void inpDiscountPersent_TextChanged(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        if (!Utils.IsDecimal(inpDiscountPersent.Text))
        { lblMessage.Text = "יש להזין ערך נומרי לשדה אחוז הנחה"; }

        else

            if (decimal.Parse(inpDiscountPersent.Text) > 100)
            {
                lblMessage.Text += "<br/>" + "% הנחה גבוה מעלות הדרישה";
            }

        if (lblMessage.Text.Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:inline";

        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:30%;left:35%;display:none";
            CalculateManualDiscount(1);
        }
        //divDiscount.Attributes["style"] = "position:absolute;width:300px;top:360px;left:400px;display:inline";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "discwind", "viewDiscount();", true);
    }
    private void CalculateManualDiscount(int FieldType)
    {
        decimal TotalSum = decimal.Parse(inpTotalCostSum.Text);
        
        switch (FieldType)
        {
            case 1:     
                    decimal DiscountSum=  TotalSum*(decimal.Parse(inpDiscountPersent.Text)/100);
                    ViewState["DiscountPersent"] = inpDiscountPersent.Text;
                    inpManualDiscSum.Text=DiscountSum.ToString("N1"); // BY PERCENT
                break;
            case 2: decimal DiscountPercent =(decimal.Parse(inpManualDiscSum.Text) * 100) / TotalSum ;
                    ViewState["DiscountPersent"] = DiscountPercent;
                   inpDiscountPersent.Text = DiscountPercent.ToString("N1");           // BY SUM 
                break;

            default:
                break;
        }
    }    
}
