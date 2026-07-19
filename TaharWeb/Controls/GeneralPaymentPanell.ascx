<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GeneralPaymentPanell.ascx.cs" Inherits="Controls_GeneralPaymentPanell" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtool" %>
<asp:UpdatePanel ID=pnlPayment runat=server>
<ContentTemplate>
  <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <table width=900px>
                                   
                                         <!--  payment types -->
                                          <tr>
                                          <td  align=right>
                                            <table cellpadding=0 cellspacing=0 width=100% border="0">
                                            <tr>
                                             
                                           <td align=right style="width:70px" >
                                             <asp:Label ID=lblStepTypes runat=server 
                                                 CssClass="MapFatherRed">סוג פעולה</asp:Label></td>
                                            <td align=right style="width:100px" dir=rtl><asp:DropDownList ID=inpStepTypes runat=server Width="100" 
                                                    CssClass=InputTextClass></asp:DropDownList></td>
                                             <td align=left style="width:65px;padding-left:4px" >
                                             <asp:Label ID=lblPaymentType runat=server 
                                                 CssClass="MapFatherRed">צורת תשלום</asp:Label></td>
                                            <td align=right style="width:120px"><asp:DropDownList ID=inpPaymentType runat=server Width="120px" 
                                                    CssClass=InputTextClass OnSelectedIndexChanged="inpPaymentType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList></td>
                                                <td align=left style="width:45px;padding-left:3px" >
                                             <asp:Label ID=lblSumToPay runat=server 
                                                 CssClass="MapFatherRed">סכום</asp:Label></td>
                                            <td align=right style="width:60px"><asp:TextBox ID=inpSumToPay runat=server Width="60px" 
                                                    CssClass=InputTextClass onchange="ValidateDecimalCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:60px;padding-left:4px" >
                                            <asp:Label ID=lblClinicBill runat=server 
                                                 CssClass="MapFatherRed">מס' קבלה</asp:Label></td>
                                            <td align=right style="width:60px"><asp:TextBox ID=inpClinicBill runat=server Width="60px" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:70px;padding-left:3px"  id="tdlblPayDate" runat="server">
                                             <asp:Label ID=lblPayDate runat=server 
                                                 CssClass="MapFatherRed">ת. תשלום</asp:Label></td>
                                                 <td align=right  style="width:120px" id="tdinpPayDate" runat="server">
                                            <ajaxtool:CalendarExtender ID="datePatDate" runat="server" TargetControlID=inpPayDate Format="dd/MM/yyyy" PopupButtonID=btnPayDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                            </ajaxtool:CalendarExtender>
                                        <asp:TextBox ID=inpPayDate runat=server CssClass=InputTextClass Width=65 
                                           OnClientShowing="showDate"  TabIndex=8 onchange="ValidateDateCtl(this)" ></asp:TextBox>
                                         <asp:ImageButton ID=btnPayDate1 ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=2  /></td>
                                            <td align="left" style="padding-right:7px">
                                                <asp:Button runat=server id=btnPayment  Text="אשר תשלום" Width=100px  CssClass=btnClassGreen onclick="btnPayment_Click"   />
                                                <asp:Button runat=server id=btnUpdateBill  Text="עדכן קבלה" Width=100px  CssClass=btnClassGreen onclick="btnUpdateBill_Click" />
                                            </td>
                                            </tr>
                                            </table>
                                            </td>
                                            </tr>

                                         <tr id=divCheck style="display:none" runat="server">
                                          <td  align=right>
                                       
                                            <table cellpadding=0 cellspacing=0 width=100% border=0>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblBankCode runat=server 
                                                 CssClass="MapFatherRed">קוד בנק</asp:Label></td>
                                            <td align=right style="width:50px"><asp:TextBox ID=inpBankCode runat=server Width="50" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                           <td align=left style="width:112px;padding-left:3px" >
                                             <asp:Label ID=lblBranchNumber runat=server 
                                                 CssClass="MapFatherRed">מס' סניף</asp:Label></td>
                                            <td align=right style="width:35px"><asp:TextBox ID=inpBranchNumber runat=server Width="35" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                              <td align=left style="width:112px;padding-left:3px" >
                                             <asp:Label ID=lblAccountNumber runat=server 
                                                 CssClass="MapFatherRed">מס' חשבון</asp:Label></td>
                                            <td align=right style="width:70px"><asp:TextBox ID=inpAccountNumber runat=server Width="70" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:141px;padding-left:3px" >
                                             <asp:Label ID=lblCheckNumber runat=server  
                                                 CssClass="MapFatherRed">מס' צ'ק</asp:Label></td>
                                            <td align=right style="width:60px"><asp:TextBox ID=inpCheckNumber runat=server Width="60" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>

                                            <td align=left style="width:62px;padding-left:3px" >
                                             <asp:Label ID=lblCheckDate runat=server 
                                                 CssClass="MapFatherRed">תאריך צ'ק</asp:Label></td>
                                                 <td align=right  style="width:120px">
                                            <ajaxtool:CalendarExtender ID="dateCheckDate" runat="server" TargetControlID=inpCheckDate Format="dd/MM/yyyy" PopupButtonID=btnCheckDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                            </ajaxtool:CalendarExtender>
                                        <asp:TextBox ID=inpCheckDate runat=server CssClass=InputTextClass Width=65 
                                           OnClientShowing="showDate"  TabIndex=8 onchange="ValidateDateCtl(this)"></asp:TextBox>
                                         <asp:ImageButton ID=btnCheckDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=7  /></td>
                                             <td align=left  >&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                      
                                        </td>
                                        </tr>
                                         <tr id=divHarshaa style="display:none" runat="server">
                                          <td  align=right>
                                         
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
                                         <tr id=divPostBank style="display:none" runat="server">
                                          <td  align=right>
                                        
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
                                         <tr  id=divClinic runat="server">
                                          <td  align=right>
                                         
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                        
                                         
                                             <td align=left>&nbsp;
                                            </td>
             
                                        </tr>
                                        </table>
                                        
                                        </td>
                                        </tr>
                                         <tr id=divCreditCard style="display:none" runat="server">
                                          <td  align=right>
                                       
                                            <table cellpadding=0 cellspacing=0 width=100%>
                                          <tr> 

                                         <td align=right style="width:70px" >
                                            <asp:Label ID=lblCardTypes runat=server 
                                                 CssClass="MapFatherRed">סוג כרטיס</asp:Label></td>
                                            <td align=right style="width:100px"><asp:DropDownList ID=inpCardTypes runat=server Width="100" 
                                                    CssClass=InputTextClass></asp:DropDownList></td>
                                           <td align=left style="width:66px;padding-left:3px" >
                                             <asp:Label ID=lblCardNumber runat=server 
                                                 CssClass="MapFatherRed">מס' כרטיס</asp:Label></td>
                                            <td align=right style="width:162px"><asp:TextBox ID=inpCardNumber runat=server Width="162" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                            <td align=left style="width:34px;padding-left:3px" >
                                            <asp:Label ID=lblCardValid runat=server 
                                                 CssClass="MapFatherRed">תוקף</asp:Label></td>
                                            <td align=right style="width:40px"><asp:TextBox ID=inpCardValid runat=server Width="40" 
                                                    CssClass=InputTextClass onchange="ValidateCardValidCtl(this)"></asp:TextBox></td>
                                             <td align=left style="width:61px;padding-left:3px" >
                                            <asp:Label ID=lblCardTZNumber runat=server 
                                                 CssClass="MapFatherRed">ת.ז.</asp:Label></td>
                                            <td align=left style="width:80px"><asp:TextBox ID=inpCardTZNumber runat=server Width="80" 
                                                    CssClass=InputTextClass onchange="ValidateNumberCtl(this)"></asp:TextBox></td>
                                             <td align=left style="padding-left:3px" >
                                            <asp:Label ID=lblCardHolderName runat=server 
                                                 CssClass="MapFatherRed">שם</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpCardHolderName runat=server Width="80" 
                                                    CssClass=InputTextClass></asp:TextBox></td>
                                           
             
                                        </tr>
                                        </table>
                                      
                                        </td>
                                        </tr>
         </table>
                                     
             
           <div class=messageBox id=divMessage runat=server style="position:absolute;top:30%;left:35%;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div>       

        <script language="javascript" type="text/javascript">
           
           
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
</ContentTemplate>
</asp:UpdatePanel>
 