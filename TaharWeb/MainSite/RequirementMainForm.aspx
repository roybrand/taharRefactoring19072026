<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementMainForm.aspx.cs" Inherits="MainSite_RequirementMainForm" Theme="MainSite" EnableEventValidation="false"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtool" %>

<%@ Register src="../Controls/RequirementInfo.ascx" tagname="RequirementInfo" tagprefix="uc1" %>

<%@ Register src="../Controls/RequirementListForDiscount.ascx" tagname="RequirementListForDiscount" tagprefix="uc2" %>

<%@ Register src="../Controls/BirthDataForm.ascx" tagname="BirthDataForm" tagprefix="uc3" %>
<%@ Register src="../Controls/RequirementAutoChangeStatus.ascx" tagname="RequirementAutoChangeStatus" tagprefix="uc4" %>

<%@ Register src="../Controls/PsycoRestrictionMessage.ascx" tagname="PsycoRestrictionMessage" tagprefix="uc5" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>פרטי דרישה</title>
  
    <script src="../JSFunctions/EditorInit.js"></script>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
    <script src="../JSFunctions/Requirements.js" type="text/javascript"></script>

     <script type="text/javascript">   var GB_ROOT_DIR = "../MainSite/greybox/"; </script>
<script type="text/javascript" src="greybox/AJS.js"></script>
<script type="text/javascript" src="greybox/gb_scripts.js"></script>
<link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" />
</head>
<body dir=ltr style="margin:0px">
    <form id="form1" runat="server" defaultbutton="btnFake">
  
      <ajaxtool:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
   </ajaxtool:ToolkitScriptManager>
        
   
 <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
<center>
    
     <table style="width:860px;height:100%;margin-top:0px;" border=0 onkeypress="onkeypress_global()" id=tblSubMain name=tblSubMain>
   <tr>
       <td align="right">
           <uc5:PsycoRestrictionMessage ID="PsycoRestrictionMessage1" runat="server" />
       </td>
   </tr>
    <tr>
        <td align=left >
            <table border="1" cellpadding=0 cellspacing=0 style="height:60px;width:860px;"  border=0>
                <tr>
                    <td valign=top dir=rtl class="tdpanelClass">
                     <table width=860px cellpadding=1 cellspacing=1>
                            <tr align=right>
                                <td style="width:100px"><asp:Label ID=lblRequestNumber runat=server 
                                        CssClass=MapFather>מס' בקשה</asp:Label></td>
                                <td style="width:100px"><asp:Label ID=inpRequestNumber runat=server 
                                        CssClass=NewsHead></asp:Label></td>
                                <td style="width:50px">
                                    <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                </td>
                                <td dir=rtl style="width:130px">
                                    <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td style="width:100px">
                                    <asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl style="width:180px">
                                    <asp:Label ID="inpRequester" runat="server" CssClass="NewsHead"></asp:Label>
                                    <span class="NewsHead">(</span>
                                    <asp:Label ID="inpRequesterCode" runat="server" CssClass="NewsHead"></asp:Label>
                                    <span class="NewsHead">)</span>
                                </td>
                                                             
                                <td style="width:80px">
                                    <asp:Label ID="lblRequestDate" runat="server" CssClass="MapFather">ת. בקשה</asp:Label>
                                </td>
                                <td dir=rtl style="width:100px">
                                    <asp:Label ID="inpRequestDate" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               
                            </tr>
                             <tr align=right>
                                <td ><asp:Label ID="lblRequestStatus" runat=server CssClass=MapFather>סטטוס בקשה</asp:Label></td>
                                <td ><asp:Label ID="inpRequestStatus" runat=server CssClass=NewsHead></asp:Label></td>
                                <td >
                                    <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                </td>
                                <td dir=rtl >
                                    <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="lblClinic" runat="server" CssClass="MapFather">מרפאת אם</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpClinic" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                                             
                                <td >
                                    <asp:Label ID="lblSignDate" runat="server" CssClass="MapFather">ת. חותמת</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpSignDate" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td dir=rtl style="text-align:center" align=center>
          
            <uc1:RequirementInfo ID="RequirementInfo" runat="server" />
            
         
        </td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="RefreshParent()" TabIndex="18" OnClick="btnExit_Click" />
                           </td>
                    <td>
                        <asp:Button ID="btnSave" runat="server" CssClass="btnClassGreen" Text="שמירה" 
                            Width="120px" onclick="btnSave_Click" TabIndex="19" />
                            </td>
                          
                     <td>       
                        <asp:Button runat=server id=btnOrderFile Text="הזמנת תיק" Width=120px 
                            CssClass=btnClassGreen onclick="btnOrderFile_Click" TabIndex="20" />
                            <asp:Button runat=server id=btnUnitReminder Text="תזכורת ליחידה" Width=120px 
                            CssClass=btnClassGreen onclick="btnUnitReminder_Click" TabIndex="21" 
                             Visible="False"  /></td>
                    <td><asp:Button runat=server id=btnMerukOrder Text="הזמנה מרוכזת" Width=120px 
                            CssClass=btnClassGreen onclick="btnMerukOrder_Click" TabIndex="22" />
                            <asp:Button runat=server id=btnMerukazPayRequest Text="ד. תשלום מרוכזת" Width=120px 
                            CssClass=btnClassGreen onclick="btnMerukazPayRequest_Click" style="display:none" 
                            TabIndex="23"  />
                             <asp:Button runat=server id=btnAllRequirementPayMerukaz  
                           onclick="btnAllRequirementPayMerukaz_Click" style="display:none"
                             />
                            </td>
                    
                    

                     <td><asp:Button runat=server id=btnPayRequest Text="דרישת תשלום" Width=120px
                            CssClass=btnClassGreen onclick="btnPayRequest_Click" TabIndex="24" style="display:none" />
                            <asp:Button runat=server id=btnSetDiscount Text="דרישת תשלום" Width=120px
                            CssClass=btnClassGreen onclick="btnSetDiscount_Click" TabIndex="25"   />
                         </td>

                     <td><input type=button id=btnOpenRejectLetter value="מכתב דחיה/השהיה" style="Width:120px" 
                            class=btnClassGreen tabindex="26" onclick="javascript:viewReject()" runat=server /></td>
                       <td> 
                           <asp:Button ID="btnReminder" runat="server" CssClass="btnClassGreen" 
                            Text="תזכורת" Width="120px" onclick="btnReminder_Click" TabIndex="27" 
                               Visible="False" /></td>
                     <td> 
                         <asp:Button ID="btnBirthData" runat="server" CssClass="btnClassGreen" 
                            Text="פרטי לידה" Width="120px" onclick="btnBirthData_Click" 
                             TabIndex="28"  />
                      </td>
                       <td><asp:Button runat=server id=btnDemographyLetter Text="מכתב דמוגרפיה" 
                            Width=120px CssClass=btnClassGreen OnClick="btnDemographyLetter_Click" 
                               TabIndex="29" /></td>
                       <td><input type=button id=btnPaymenttest value="תשלום דרישה" style="Width:120px" 
                            class=btnClassGreen tabindex="30" onclick="javascript:void(0)" runat=server  visible="false"/>
                          <div class=btnClassGreen style="Width:130px;height:20px" id="divbtnPayment" runat="server"> <a id="btnPayment"  
                            class=btnClassGreen tabindex="30"  runat=server >טיפול בדרישת תשלום</a></div>
                       </td>
                      <td>
                        <input type=button id=btnDeleteRequirement value="מחיקת דרישה" style="Width:120px"
                            class=btnClassRed runat=server
                            onclick="javascript:viewYesNoDelete(1)" tabindex="31" />

                        <input type=button id=btnDeleteLogicalRequirement value="מחיקת דרישה" style="Width:120px"
                            class=btnClassRed runat=server
                            onclick="javascript:viewYesNoDelete(2)" tabindex="32" />
                    </td>
                    <td>
                        <asp:Button ID="btnCloseAfterZikuy" runat="server" CssClass="btnClassGreen" Text="סגירת דרישה סופית" 
                            Width="150px"  TabIndex="32" onclick="btnCloseAfterZikuy_Click" />
                            </td>
                           <td><asp:Button runat=server id=btnCopyRequest Text="העתקת דרישה" 
                            Width=120px CssClass=btnClassGreen OnClick="btnCopyRequest_Click" TabIndex="17" OnClientClick="return ConfirmCopy();"/></td>
                     <td>       
                </tr>
            </table>
        </td>
    </tr>
        </table>
        </center>
     <asp:Button ID=btnRefreshData runat=server  style="display:none" 
        onclick="btnRefreshData_Click"/>
        <asp:Button ID=btnOpenDemography runat=server  style="display:none" 
        onclick="btnOpenDemography_Click"/>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:100px;left:300px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        <div class=messageBox id=divRejectComment  
                style="position:absolute;width:500px;height:100px;display:none; left: 200px;top:400px" 
                runat=server>
                <div class="VEShadow" style="width:500px;height:100px"> </div>
                <div class=messageBoxInside style="width:500px;height:100px">
                <br />
                  <table width="480px" dir=rtl>
                    <tr>
                    <td valign=top class=MapFather><asp:Label ID=lblRejectComments runat=server> הזן הערה לדחיה</asp:Label>  </td>
                        
                    <td>
                    <asp:TextBox ID=inpRejectComments runat=server CssClass=InputTextClass TextMode=MultiLine Rows=3 Width=250px MaxLength=300></asp:TextBox> 
                    </td>
                    <td valign=bottom><asp:Button runat=server id=btnRequirementRejectLetter Text="שלח" Width=60px 
                            CssClass=btnClassGreen    OnClick="btnRequirementRejectLetter_Click"/> </td>
                              <td valign=bottom><input type=button id=btnCancel value="בטל" style="width:60px"
                            class=btnClassRed  onclick="javascript:viewReject()"/> </td>
                    </tr>
                  </table>
                </div>
        </div>
        <div class=messageBox id=divRequrementsDiscount  runat=server  style="position:absolute;width:820px;height:350px;left: 20px;top:20px;display:none" >
        <div class="VEShadow" style="width:820px;height:350px;" > </div>
                <div class=messageBoxInside style="width:820px;height:350px;">
                    
                </div>
          
        </div>
         <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:100px"> </div>
                <div class=messageBoxInside style="width:400px;height:100px">
                <br />
                  <table width="390px">
                    <tr>
                    <td valign=top class=MapFather align=center colspan=2><asp:Label ID=lblSavemessage runat=server> לאחר פעולה זו לא תהיה אפשרות לייצור דרישה נוספת לבקשה.<br></br> ?האם להמשיך</asp:Label>  </td>
                   </tr>
                   <tr>      
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNo()"/> </td>
                    <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        
                    </tr>
                  </table>
                </div>
        </div>

        <div class=messageBox id=divYesNoDelete  
                style="position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:100px"> </div>
                <div class=messageBoxInside style="width:400px;height:100px">
                <br />
                  <table width="390px">
                    <tr>
                        <td valign="top" class="MapFather" align="center" colspan="2">
                            <asp:Label ID="lblDelete" runat="server" ForeColor="Red"> פעולה זו תמחוק את הדרישה לצמיתות.<br></br> ?האם ברצונך למחוק</asp:Label>                              
                        </td>
                   </tr>
                   <tr>      
                        <td valign=bottom align=center ><input type=button id=btnNoDelete value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNoDelete(1)"/> 
                        </td>
                    <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesDelete Text="כן" Width=70px 
                            CssClass=btnClassGreen OnClick="btnYesDelete_Click"   /> 
                    </td>
                        
                    </tr>
                  </table>
                </div>
        </div>

        <div class="messageBox" id="divYesNoLogicalDelete"
                style="position:absolute;width:400px;height:150px;display:none; top:100px;left:300px;" 
                runat=server>
                <div class="VEShadow" style="width:400px;height:150px"> </div>
                <div class="messageBoxInside" style="width:400px;height:150px">
                <br />
                  <table width="390px">
                    <tr>
                        <td valign="top" class="MapFather" align="center" colspan="2">
                            <asp:Label ID="lblLogicalDelete" runat="server" ForeColor="Red"> .פעולה זו תמחוק לוגית את הדרישה<br></br> ?האם ברצונך למחוק</asp:Label>                              
                        </td>
                   </tr>
                   <tr>
                        <td valign="top" class="MapFather" align="center" colspan="2">                        
                            <asp:DropDownList ID="inpSugDeleteReasons" runat="server" Width="80%" 
                                CssClass="InputTextClass" TabIndex="1" 
                                onselectedindexchanged="inpSugDeleteReasons_SelectedIndexChanged" AutoPostBack="True">                                
                            </asp:DropDownList>
                            <asp:Label id="lblSugDeleteReasons" runat="server">:סיבת ביטול</asp:Label>
                        </td>
                   </tr>
                   <tr>
                        <td></td>
                   </tr>
                   <tr>      
                        <td valign="bottom" align="center">
                            <input type="button" id="btnNoLogicalDelete" value="לא" style="width:70px"
                            class="btnClassRed" onclick="javascript:viewYesNoDelete(2)"/> 
                        </td>
                    <td valign="bottom" align="center">
                        <asp:Button runat="server" id="btnYesLogicalDelete" Text="כן" Width="70px" 
                            CssClass="btnClassGreen" onclick="btnYesLogicalDelete_Click"  /> 
                    </td>
                        
                    </tr>
                  </table>
                </div>
        </div>

      <asp:Literal ID=ltrJavascript runat=server></asp:Literal>
      <asp:Button ID=btnViewModular runat=server onclick="btnViewModular_Click" style="display:none"/>
      <asp:HiddenField ID=isFromWindowDiscount runat=server Value=0 />
     <script>
         function RefreshParent() {
             if (window.opener != null) {
                 window.opener.RefreshPage();
                 window.close();
             }
             else
             if (parent.parent.parent != null) {
                 parent.parent.parent.RefreshPage();
                 parent.parent.GB_hide();
             }

         }
         function RefreshData() {
             var btn = document.getElementById("<%=btnRefreshData.ClientID %>");
             btn.click();
             
         }
         function OpenDemoButton() {
             var btn = document.getElementById("<%=btnOpenDemography.ClientID %>");
             btn.click();
         }
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }
           
            function viewReject() {

                var divReject = document.getElementById("<%=divRejectComment.ClientID %>");

                if (divReject.style.display == 'none')
                    divReject.style.display = 'inline';
                else
                    divReject.style.display = 'none';
            }
            function viewYesNo() {

                var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                if (divReject.style.display == 'none')
                    divReject.style.display = 'inline';
                else
                    divReject.style.display = 'none';
            }

            function viewYesNoDelete(divType) {

                var divDelete;
                if(divType == 1)
                    divDelete = document.getElementById("<%=divYesNoDelete.ClientID %>");
                else
                    divDelete = document.getElementById("<%=divYesNoLogicalDelete.ClientID %>");
                
                if (divDelete.style.display == 'none')
                    divDelete.style.display = 'inline';
                else
                    divDelete.style.display = 'none';
            }
            
            function ViewModular() {
                var btn = document.getElementById("<%=btnViewModular.ClientID %>");
                btn.click();
            }
</script>
   <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
</div>

      <div class=messageBox id=divAutoCloseDTM runat=server style="position:absolute;top:200px;left:450px;width:400px;height:160px;display:none" >
          <div class="VEShadow" style="width:400px;height:160px"> </div>
                <div class=messageBoxInside style="width:400px;height:160px">
                    <uc4:RequirementAutoChangeStatus ID="ctrRequirementAutoChangeStatus" runat="server" />
                </div>
        </div> 
    <div class=messageBox id=divClicksDataError runat=server style="position:absolute;top:100px;left:300px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblClicksErrorMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
         <script>
             function SaveAfterLetter() {

                 setTimeout(SaveClick(), 3000);
                
             }
             function SaveClick() {
                 var objbtnSave = document.getElementById("<%=btnSave.ClientID %>");
                 objbtnSave.click();
             }
             function onkeypress_global() {
                
                 var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                 var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                 if (key1 == 13) {

                     if (messagebox.style.display == 'inline')
                         messagebox.style.display = 'none';

                 }
             }
             function CloseDiv() {
                 var div = document.getElementById("<%= btnSave.ClientID%>");
                 div.click();

             }
         </script>
       
       <script>
           function onSubUpdating() {
               // get the update progress div
               var updateProgressDiv = $get('updateProgressDiv');
               // make it visible
               updateProgressDiv.style.display = 'inline';
           }

           function onSubUpdated() {
               // get the update progress div
               var updateProgressDiv = $get('updateProgressDiv');
               var messagebox = $get("<%=divMessage.ClientID %>");

               if (messagebox.style.display == 'inline') {
                   var updatetbl = $get('tblSubMain');
                   updatetbl.focus();
               }

               // make it invisible
               updateProgressDiv.style.display = 'none';
           }
           function btnPayrequestClick() {
         
               var div = document.getElementById("<%=divRequrementsDiscount.ClientID %>");
               div.style.display = "none";
               var btnPay = document.getElementById("<%= btnPayRequest.ClientID %>");
               btnPay.click();
           }
           function btnPayDTMClick() {
               var div = document.getElementById("<%=divRequrementsDiscount.ClientID %>");
               div.style.display = "none";
               var btnPay = document.getElementById("<%= btnAllRequirementPayMerukaz.ClientID %>");
               var isWindowDiscount = document.getElementById("<%=isFromWindowDiscount.ClientID %>");
               isWindowDiscount.value = 1;
               btnPay.click();
           }
           
             function ConfirmCopy() {
                 var r = confirm("האם ברצונך ליצור עותק של דרישה הנוכחית ");
                 return r;
             }
             function CloseWinAutoClose() {
                 var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
                 Win.style.display = 'none';
                
          }
          function ViewWinAutoClose() {
              var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
                Win.style.display = 'inline';
            }
        
   </script>
   
   <asp:LinkButton ID="btnFake" runat="server" style="display:none" OnClientClick="return false;" ></asp:LinkButton>   
  
   <asp:HyperLink ID="lnlModal" runat="server" style="display:none"></asp:HyperLink>
<ajaxtool:ModalPopupExtender ID="ModalPopupExtender" runat="server"  
                  
                   TargetControlID="lnlModal"
                   PopupControlID="popUpPanel" 
                   BackgroundCssClass="modalBackground" >
</ajaxtool:ModalPopupExtender>
<asp:Panel ID="popUpPanel" runat="server"   style="display:none"
           CssClass="PopUp">
       <uc3:BirthDataForm ID="BirthDataForm" runat="server" />
    </asp:Panel>
 <asp:HyperLink ID="lnkDiscountWin" runat="server"></asp:HyperLink>
<ajaxtool:ModalPopupExtender ID="ModalPopupDiscount" runat="server" 
                    Drag="true"
                   TargetControlID="lnkDiscountWin"
                   PopupControlID="pnlDiscountWin" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlDiscountWin" >
</ajaxtool:ModalPopupExtender>
<asp:Panel ID="pnlDiscountWin" runat="server"  
           CssClass="PopUp">
      <uc2:RequirementListForDiscount ID="RequirementListForDiscount"      runat="server" />
    </asp:Panel>
  </ContentTemplate>
</asp:UpdatePanel>


  
    </form>
</body>
</html>
