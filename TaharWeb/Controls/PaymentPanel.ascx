<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PaymentPanel.ascx.cs" Inherits="Controls_PaymentPanel" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:UpdatePanel ID=pnlPayment runat=server>
<ContentTemplate>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <table width=100% border=0 id=tblPaymentPanelReadOnly runat=server >
      <tr>
                                         <td align=left style="padding-left:30px" >
                                        <asp:HyperLink ID=lnkPaymentsReadOnly runat=server NavigateUrl="javascript:viewPayments()" Text="הצג תשלומים" CssClass="lnkNewsHead"></asp:HyperLink></td>
                                        </tr>
                                         
     </table>
    <table  width=100% border=0 id=CostINfoRow runat=server>
        <tr>
                                         <td align=right style="width:75px" >
                                             <asp:Label ID=lblTotalCostSum runat=server 
                                                 CssClass="MapFather">עלות דרישה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpTotalCostSum runat=server Width="50" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                           <td align=right style="width:75px" ><asp:HyperLink ID=lnkManualDiscount runat=server NavigateUrl="javascript:viewDiscount()" Text="***" CssClass="lnkNewsHead" ToolTip="עדכון הנחה בהרשאה מיוחדת"></asp:HyperLink>
                                             <asp:Label ID=lblDiscount runat=server 
                                                 CssClass="MapFather">%הנחה</asp:Label></td>
                                            <td align=right >
                                                <asp:TextBox ID=inpDiscount runat=server Width="25" 
                                                    CssClass=InputTextClass AutoPostBack="True" 
                                                    ontextchanged="inpDiscount_TextChanged" MaxLength="3"></asp:TextBox></td>
                                             <td align=left style="width:70px" >
                                             <asp:Label ID=lblSumAfterDiscount runat=server 
                                                 CssClass="MapFather">לאחר הנחה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpSumAfterDiscount runat=server Width="60" 
                                                    CssClass=InputTextClass></asp:TextBox></td>

                                            <td align=left style="width:80px" >
                                             <asp:Label ID=lblShipment runat=server 
                                                 CssClass="MapFather">עלות משלוח</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpShipment runat=server Width="40" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                             <td align=left style="width:85px" >
                                             <asp:Label ID=lblTotalToPay runat=server 
                                                 CssClass="MapFather">סה"כ לתשלום</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpTotalToPay runat=server Width="65" 
                                                    CssClass=InputTextClass></asp:TextBox></td>

                                                    <td align=left style="width:50px" >
                                             <asp:Label ID=lblPayed runat=server 
                                                 CssClass="MapFather">שולם</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpPayed runat=server Width="65" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                             <td align=left >
                                             <asp:Label ID=lblRemainToPay runat=server 
                                                 CssClass="MapFather">יתרה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpRemainToPay runat=server Width="65" 
                                                    CssClass=InputTextClassEng></asp:TextBox></td>
                                        </tr>
    </table>
     <table width=100% border=0 id=tblPaymentPanel runat=server >
                                       
                                         <!--  payment types -->
                                          <tr id=trpayments runat=server>
                                          <td  align=right colspan=14>
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                            <tr>
                                             
                                           <td align=right style="width:70px" >
                                             <asp:Label ID=lblStepTypes runat=server 
                                                 CssClass="MapFatherRed">סוג פעולה</asp:Label></td>
                                            <td align=right style="width:100px" dir=rtl><asp:DropDownList ID=inpStepTypes 
                                                    runat=server Width="100" 
                                                    CssClass=InputTextClass AutoPostBack="True" 
                                                    onselectedindexchanged="inpStepTypes_SelectedIndexChanged"></asp:DropDownList></td>
                                             <td align=left style="width:65px;padding-left:4px" >
                                             <asp:Label ID=lblPaymentType runat=server 
                                                 CssClass="MapFatherRed">צורת תשלום</asp:Label></td>
                                            <td align=right style="width:135px"><asp:DropDownList ID=inpPaymentType 
                                                    runat=server Width="135" 
                                                    CssClass=InputTextClass onchange="javascript:ViewDiv(this.value)" 
                                                    ></asp:DropDownList></td>
                                                <td align=left style="width:55px;padding-left:3px" >
                                             <asp:Label ID=lblSumToPay runat=server 
                                                 CssClass="MapFatherRed">סכום</asp:Label></td>
                                            <td align=right style="width:60px"><asp:TextBox ID=inpSumToPay runat=server Width="60px" 
                                                    CssClass=InputTextClass onchange="ValidateDecimalCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:60px;padding-left:4px" >
                                            <asp:Label ID=lblClinicBill runat=server 
                                                 CssClass="MapFather">מס' קבלה</asp:Label></td>
                                            <td align=right style="width:80px"><asp:TextBox ID=inpClinicBill runat=server Width="80px" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                                <td align=left style="width:70px;padding-left:3px" >
                                             <asp:Label ID=lblPayDate runat=server 
                                                 CssClass="MapFatherRed">תאריך תשלום</asp:Label></td>
                                                 <td align=right  style="width:120px">
                                            <asp:CalendarExtender ID="datePatDate" runat="server" TargetControlID=inpPayDate Format="dd/MM/yyyy" PopupButtonID=btnPayDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                            </asp:CalendarExtender>
                                        <asp:TextBox ID=inpPayDate runat=server CssClass=InputTextClass Width=65 
                                           OnClientShowing="showDate"  TabIndex=8 onchange="ValidateDateCtl(this)"></asp:TextBox>
                                         <asp:ImageButton ID=btnPayDate1 ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=2  /></td>
                                            <td align=right style="padding-right:7px" >
                                                <asp:Button runat=server id=btnPayment  Text="אשר תשלום" Width=100px  CssClass=btnClassGreen onclick="btnPayment_Click" />                                                
                                            </td>
                                            <td align=left style="width:80px" > <asp:HyperLink ID=lnkPayments runat=server NavigateUrl="javascript:viewPayments()" Text="הצג תשלומים" CssClass="lnkNewsHead"></asp:HyperLink>
                                                        
                                            </td>
                                            </tr>

                                            </table>
                                          </td>
                                        
                                        </tr>
                                         <tr id=divCheck style="display:none">
                                          <td  align=right colspan=14>
                                       
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblBankCode runat=server 
                                                 CssClass="MapFatherRed">קוד בנק</asp:Label></td>
                                            <td align=right style="width:50px"><asp:TextBox ID=inpBankCode runat=server Width="50" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                           <td align=left style="width:75px;padding-left:3px" >
                                             <asp:Label ID=lblBranchNumber runat=server 
                                                 CssClass="MapFatherRed">מס' סניף</asp:Label></td>
                                            <td align=right style="width:35px"><asp:TextBox ID=inpBranchNumber runat=server Width="35" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                            <td align=left style="width:75px;padding-left:3px" >
                                             <asp:Label ID=lblAccountNumber runat=server 
                                                 CssClass="MapFatherRed">מס' חשבון</asp:Label></td>
                                            <td align=right style="width:70px"><asp:TextBox ID=inpAccountNumber runat=server Width="70" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:66px;padding-left:3px" >
                                             <asp:Label ID=lblCheckNumber runat=server  
                                                 CssClass="MapFatherRed">מס' צ'ק</asp:Label></td>
                                            <td align=right style="width:40px"><asp:TextBox ID=inpCheckNumber runat=server Width="40" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>

                                            <td align=left style="width:70px;padding-left:3px" >
                                             <asp:Label ID=lblCheckDate runat=server 
                                                 CssClass="MapFatherRed">תאריך צ'ק</asp:Label></td>
                                                 <td align=right  style="width:120px">
                                            <asp:CalendarExtender ID="dateCheckDate" runat="server" TargetControlID=inpCheckDate Format="dd/MM/yyyy" PopupButtonID=btnCheckDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                            </asp:CalendarExtender>
                                        <asp:TextBox ID=inpCheckDate runat=server CssClass=InputTextClass Width=65 
                                           OnClientShowing="showDate"  TabIndex=8 onchange="ValidateDateCtl(this)"></asp:TextBox>
                                         <asp:ImageButton ID=btnCheckDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=7  /></td>
                                             <td align=left  >&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                      
                                        </td>
                                        </tr>
                                         <tr id=divHarshaa style="display:none">
                                          <td  align=right colspan=14>
                                         
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblHasmahta runat=server 
                                                 CssClass="MapFatherRed">מס' אסמכתא</asp:Label></td>
                                            <td align=right style="width:147px"><asp:TextBox ID=inpHasmahta runat=server Width="147" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                         
                                             <td align=left  >&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                      
                                        </td>
                                        </tr>
                                         <tr id=divPostBank style="display:none">
                                          <td  align=right colspan=14>
                                        
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblPostNumber runat=server 
                                                 CssClass="MapFatherRed">מס' שובר</asp:Label></td>
                                            <td align=right style="width:147px"><asp:TextBox ID=inpPostNumber runat=server Width="147" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                          
                                             <td align=left  >&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                     
                                        </td>
                                        </tr>
                                         <tr  id=divClinic >
                                          <td  align=right colspan=14>
                                         
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                        
                                         
                                             <td align=left>&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                        
                                        </td>
                                        </tr>
                                         <tr id=divCreditCard style="display:none">
                                          <td  align=right colspan=14>
                                       
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblCardTypes runat=server 
                                                 CssClass="MapFatherRed">סוג כרטיס</asp:Label></td>
                                            <td align=right style="width:132px"><asp:DropDownList ID=inpCardTypes runat=server Width="132px" 
                                                    CssClass=InputTextClass></asp:DropDownList></td>
                                           <td align=left style="width:65px;padding-left:3px" >
                                             <asp:Label ID=lblCardNumber runat=server 
                                                 CssClass="MapFatherRed">מס' כרטיס</asp:Label></td>
                                            <td align=right style="width:140px"><asp:TextBox ID=inpCardNumber runat=server Width="140px" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                            <td align=left style="width:60px;padding-left:3px" >
                                            <asp:Label ID=lblCardValid runat=server 
                                                 CssClass="MapFatherRed">תוקף</asp:Label></td>
                                            <td align=right style="width:40px"><asp:TextBox ID=inpCardValid runat=server Width="40" 
                                                    CssClass=InputTextClass onchange="ValidateCardValidCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:37px;padding-left:3px" >
                                            <asp:Label ID=lblCardTZNumber runat=server 
                                                 CssClass="MapFatherRed">ת.ז.</asp:Label></td>
                                            <td align=left style="width:80px"><asp:TextBox ID=inpCardTZNumber runat=server Width="80" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:37px;padding-left:3px" >
                                            <asp:Label ID=lblCardHolderName runat=server 
                                                 CssClass="MapFatherRed">שם</asp:Label></td>
                                            <td align=left with="80px"><asp:TextBox ID=inpCardHolderName runat=server Width="80px" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                         
                                        </tr>
                                        </table>
                                      
                                        </td>
                                        </tr>
                                    </table>
                                      <div class=messageBoxNoHeight id=divPayments  style="position:absolute;width:840px;top:260px;left:20px;display:none" runat=server>
                <div class="VEShadowNoHeight" style="width:840px" id=divPaymentsShadow runat=server> </div>
                <div class=messageBoxInsideNoHeight>
                <br />
                    <asp:GridView id="grdPayments" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="PaymentRowID"
							                                Height="20px"  HorizontalAlign="Center" 
                        AutoGenerateColumns="False" Width="830px" 
                        onrowcancelingedit="grdPayments_RowCancelingEdit" 
                        onrowediting="grdPayments_RowEditing" onrowupdating="grdPayments_RowUpdating" >
                                                            
							                                <HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
							                                <Columns>
                                                              
							                                  
							                                 <asp:BoundField DataField="CreateDate" HeaderText="ת. יצירה" 
                                                           ReadOnly=true DataFormatString="{0:dd/MM/yyyy HH:mm}">
                                                         <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=120px/>
                                                        </asp:BoundField >
								                                <asp:BoundField DataField="StepDesc" HeaderText="סוג" ReadOnly=true>
									                                <HeaderStyle ForeColor="#FFFFFF" Width="80px"></HeaderStyle>
									                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
								                                </asp:BoundField>
						                                           <asp:BoundField DataField="PaymentDesc" HeaderText="צורת תשלום" ReadOnly=true>
									                                <HeaderStyle ForeColor="#FFFFFF" Width="80px"></HeaderStyle>
									                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
								                                </asp:BoundField> 
                                                                   <asp:BoundField DataField="PaymentProps" HeaderText="פרטי תשלום" ReadOnly=true>
									                                <HeaderStyle ForeColor="#FFFFFF" Width="300px"></HeaderStyle>
									                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
								                                </asp:BoundField>                     								
							                                    <asp:TemplateField HeaderText="סכום ששולם">
                                                                    <ItemTemplate>
                                                                        <span dir=ltr><asp:Label ID="Label1" runat="server" Text='<%# Bind("Sum") %>'></asp:Label></span>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle ForeColor="White" Width="80px" />
                                                                    <ItemStyle HorizontalAlign="Right" />
                                                                </asp:TemplateField>
                                                                 <asp:TemplateField HeaderText="מס' קבלה">
                                                                     <EditItemTemplate>
                                                                         <span dir=rtl><asp:TextBox ID="txtClinicBill" runat="server" Text='<%# Bind("ClinicBill") %>' Width="98%" ></asp:TextBox></span>
                                                                     </EditItemTemplate>
                                                                     <ItemTemplate>
                                                                         <asp:Label ID="lblClinicBill" runat="server" Text='<%# Bind("ClinicBill") %>'></asp:Label>
                                                                     </ItemTemplate>
                                                                     <HeaderStyle ForeColor="White" Width="80px" />
                                                                     <ItemStyle HorizontalAlign="Right" />
                                                                </asp:TemplateField>
							                                                             								
							                                    <asp:CommandField CancelText="יציאה" EditText="עדכן" ShowEditButton="True" ItemStyle-HorizontalAlign=Center 
                                                                    UpdateText="שמור" >
							                                  
							                                                               								
							                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:CommandField>
							                                  
							                                                               								
							                                </Columns>
							                                <PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							                                <AlternatingRowStyle BackColor="#d1dbf3" />
						                                </asp:GridView>
                                                        <br />
                </div>
        </div>
        
       <div class=messageBoxNoHeight id=divDiscount  style="position:absolute;width:300px;top:360px;left:400px;display:none" runat=server>
                <div class="VEShadowNoHeight" style="width:300px" id=divDiscountShadow runat=server> </div>
                <div class=messageBoxInsideNoHeight>
                <br />
                  <table width=100% >
                       <tr>
                                         
                                           <td align=right style="width:70px" >
                                             <asp:Label ID=lbliscountPersent runat=server 
                                                 CssClass="MapFather">% הנחה</asp:Label></td>
                                            <td align=right tyle="width:100px" >
                                                <asp:TextBox ID=inpDiscountPersent runat=server Width="70" 
                                                    CssClass=InputTextClass 
                                                     MaxLength="5" AutoPostBack="True" 
                                                    ontextchanged="inpDiscountPersent_TextChanged"></asp:TextBox></td>
                                             <td align=left style="padding-left:20px"></td>
                                             </tr>
                                        <tr>
                                         
                                           <td align=right style="width:70px" >
                                             <asp:Label ID=lblManualDiscSum runat=server 
                                                 CssClass="MapFather">סכום הנחה</asp:Label></td>
                                            <td align=right tyle="width:100px" >
                                                <asp:TextBox ID=inpManualDiscSum runat=server Width="70" 
                                                    CssClass=InputTextClass 
                                                     MaxLength="5" AutoPostBack="True" 
                                                    ontextchanged="inpManualDiscSum_TextChanged"></asp:TextBox></td>
                                             <td align=left style="padding-left:20px"><asp:Button runat=server id=btnSetManualDiscount  Text="אשר הנחה" 
                                                     Width=100px  CssClass=btnClassGreen onclick="btnSetManualDiscount_Click"    /></td>
                                             </tr>
                                             
                                              <tr>
                                             
                                           <td align=right style="width:70px" >
                                             <asp:Label ID=lblDiscountReason runat=server 
                                                 CssClass="MapFatherRed">סיבת הנחה</asp:Label></td>
                                            <td align=right style="width:200px" dir=rtl colspan=2><asp:DropDownList ID=inpDiscountReason 
                                                    runat=server Width="200" 
                                                    CssClass=InputTextClass 
                                                    ></asp:DropDownList></td>
                                             </tr>
                                             </table>   
                                                        <br />
                </div>
        </div>
           <div class=messageBox id=divMessage runat=server style="position:absolute;top:30%;left:35%;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div>       
<script>
    function ViewDiv(Type) {
       
        var divCheck = document.getElementById("RequirementInfo_PaymentPanel_divCheck");
        var divHarshaa = document.getElementById("RequirementInfo_PaymentPanel_divHarshaa");
        var divPostBank = document.getElementById("RequirementInfo_PaymentPanel_divPostBank");
        var divClinic = document.getElementById("RequirementInfo_PaymentPanel_divClinic");
        var divCreditCard = document.getElementById("RequirementInfo_PaymentPanel_divCreditCard");
        divCheck.style.display = "none";
        divHarshaa.style.display = "none";
        divPostBank.style.display = "none";
        divClinic.style.display = "none";
        divCreditCard.style.display = "none";
        switch (parseInt(Type)) {
            case 1: divClinic.style.display = 'inline'; break;
            case 2: divCheck.style.display = 'inline'; break;
            case 3: divCreditCard.style.display = 'inline'; break;
            case 4: divHarshaa.style.display = 'inline'; break;
            case 5: divPostBank.style.display = 'inline'; break;
            case 7: divHarshaa.style.display = 'inline'; break;
            default: break;
        }
    }
    function ValidateDateCtl(objdate) {
        var date = document.getElementById(objdate.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_AnyDate(date, box, message);
    }
    function ValidateDecimalCtl(number) {
        var number = document.getElementById(number.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_Decimal(number, box, message);
    }
    function ValidateNumberCtl(number) {

        var number = document.getElementById(number.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_Number(number, box, message);
    }
    function ValidateCardValidCtl(number) {

        var number = document.getElementById(number.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_CardValid(number, box, message);
    }
    
</script>
<script>

    function viewPayments() {
        var divL = document.getElementById("<%=divPayments.ClientID %>");
        var divShadow = document.getElementById("<%=divPaymentsShadow.ClientID %>");
        if (divL.style.display == 'none') {
            divL.style.display = 'inline';
            divShadow.style.height = divL.clientHeight;

        }
        else
            divL.style.display = 'none';
    }
    function viewDiscount() {
        var divL = document.getElementById("<%=divDiscount.ClientID %>");
        var divShadow = document.getElementById("<%=divDiscountShadow.ClientID %>");
        if (divL.style.display == 'none') {
            divL.style.display = 'inline';
            divShadow.style.height = divL.clientHeight;

        }
        else
            divL.style.display = 'none';
    }
       </script>
</ContentTemplate>
</asp:UpdatePanel>
 