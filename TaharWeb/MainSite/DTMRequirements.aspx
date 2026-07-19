<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DTMRequirements.aspx.cs" Inherits="MainSite_DTMRequirements" Theme="MainSite"%>


<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<%@ Register src="~/Controls/GeneralPaymentPanell.ascx" tagname="GeneralPaymentPanel" tagprefix="uc1" %>
<%@ Register src="~/Controls/DTMCancelWin.ascx" tagname="DTMCancelWin" tagprefix="uc10" %>
<%@ Register src="../Controls/DTMPaymentsInfo.ascx" tagname="DTMPaymentsInfo" tagprefix="uc2" %>
<%@ Register src="../Controls/DTMPaymentsCanceled.ascx" tagname="DTMPaymentsCanceled" tagprefix="uc3" %>
<%@ Register src="../Controls/RequirementAutoChangeStatus.ascx" tagname="RequirementAutoChangeStatus" tagprefix="uc4" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>פרטי DTM</title>
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
        <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:900px;height:250px;border: 1px solid #0066CC;
            overflow-y:scroll;
         }        
        .WrapperDiv TH {
            position:relative;
        }
        .WrapperDiv TR 
        {
	        /* Needed for IE */
            height:0px;
        } 
        
         .btnClassRed
         {}
        
    </style>
   
</head>
<body dir=rtl>
    <form id="form1" runat="server">
          <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ToolkitScriptManager >

  <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:910px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת דרישות לדת"מ</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center >
            <table width=900px  id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=880px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                               <td style="width:80px"><asp:Label ID=lblDtm runat=server CssClass=MapFather>מס' דת"מ</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:80px;" >
                                    <asp:Label ID=inpDtm runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                 <td style="width:80px"><asp:Label ID=lblStatus runat=server CssClass=MapFather>סטטוס</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:100px;" >
                                    <asp:Label ID=inpStatus runat=server CssClass=NewsHead></asp:Label>
                                </td>
                              <td style="width:80px"><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:200px;" >
                                    <asp:Label ID=inpRequester runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                <td style="width:80px"><asp:Label ID=lblCreateDate runat=server CssClass=MapFather>ת. יצירה</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:100px;" >
                                    <asp:Label ID=inpCreateDate runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                </tr>
                                <tr align=right valign=middle>
                               <td ><asp:Label ID=lblDTMType runat=server CssClass=MapFather>סוג</asp:Label>&nbsp;</td>
                               <td dir=rtl  >
                                    <asp:Label ID=inpDTMType runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                <td ><asp:Label ID=lblRequrementQty runat=server CssClass=MapFather>מס' דרישות</asp:Label>&nbsp;</td>
                               <td dir=rtl  >
                                    <asp:Label ID=inpRequrementQty runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                   <td ><asp:Label ID=lblFileTypeQty runat=server CssClass=MapFather>מס' תיקים</asp:Label>&nbsp;</td>
                               <td  >
                                    <asp:Label ID=inpFileTypeQty runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                <td colspan=2></td>

                            </tr>
                             <tr align=right valign=middle>
                               <td ><asp:Label ID=lblPhoneNumber runat=server CssClass=MapFather>טלפון</asp:Label>&nbsp;</td>
                               <td dir=rtl  >
                                    <asp:Label ID=inpPhoneNumber runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                <td ><asp:Label ID=lblMobilePhone runat=server CssClass=MapFather>טלפון נייד</asp:Label>&nbsp;</td>
                               <td dir=rtl  >
                                    <asp:Label ID=inpMobilePhone runat=server CssClass=NewsHead></asp:Label>
                                </td>
                             
                                <td colspan=4></td>

                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
   </tr>
        <tr  id=trCanceledDTM runat=server>
        <td style="height:20px;vertical-align:middle" valign=middle align=center class="tdpanelClassGray" >
            <table width=100% cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                               <td style="width:60px"><asp:Label ID=lblCancelReason runat=server CssClass=MapFather>סיבת ביטול</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:160px;" >
                                    <asp:Label ID=inpCancelReason runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                 <td style="width:60px"><asp:Label ID=lblUserName runat=server CssClass=MapFather>שם מבטל</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:100px;" >
                                    <asp:Label ID=inpUserName runat=server CssClass=NewsHead></asp:Label>
                                </td>
                              <td style="width:70px"><asp:Label ID=lblCancelDate runat=server CssClass=MapFather>תאריך ביטול</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:90px;" >
                                    <asp:Label ID=inpCancelDate runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                <td style="width:40px"><asp:Label ID=lblCancelComments runat=server CssClass=MapFather>הערה</asp:Label>&nbsp;</td>
                               <td dir=rtl  >
                                    <asp:Label ID=inpCancelComments runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                </tr>
                               
                        </table>  

        </td>

        </tr>
         <tr id=trDTmGeneralComment runat=server>
             <td style="height:20px;vertical-align:middle"  align="center">
                <table width=99% cellpadding=1 cellspacing=1>
                    <tr>
                        
                    <td style="width:85px" align="right" valign="top">
                        
                        <asp:Label ID="lblComments" runat="server" CssClass="MapFather">הערה כללית:</asp:Label></td>      
                   <td align="right" style="width:710px">
                      <asp:TextBox runat="server" ID="inpComments" MaxLength="500" Width="710px" Rows="2" TextMode="MultiLine" CssClass="InputTextClass" ></asp:TextBox> 
                   </td>
                     <td valign="bottom"><asp:Button runat=server id=btnUpdateComment Text="עדכן הערה" Width=70px 
                            CssClass=btnClassGreen TabIndex="24" OnClick="btnUpdateComment_Click" />
                            </td>

                    </tr>
                </table>
             </td>
         </tr>
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות בדת"מ</asp:Label></td>
        </tr>
        
        
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="880px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,ispayed,RemainToPay,CostAfterDiscount,InnerStatus,isInternal,IsOriginalFile,AdministrationCode,DTMNumber"  AllowPaging="false">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                <asp:BoundField DataField="isPayed" HeaderText="שולם" 
                        SortExpression="isPayed" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="30px"/>
                    </asp:BoundField >
                   <asp:BoundField DataField="RemainToPay" HeaderText="עלות סופית" 
                        SortExpression="RemainToPay" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px  />
                    </asp:BoundField >
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px />
                    </asp:BoundField >
                               
                         <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >

                    <asp:BoundField DataField="RequesterSimuhin" HeaderText="אסמכתא" 
                        SortExpression="RequesterSimuhin" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                    <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="בקשה" SortExpression="FullRequestNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
<%--                           <asp:HyperLink ID="lnkRequestID" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequestID","javascript:OpenRequestProps({0},1)") %>' Text='<%# Bind("FullRequestNumber") %>' Width=80px ></asp:HyperLink>--%>
                           
                            
                            <asp:HyperLink ID="lnkRequestID" runat="server" CssClass="lnkNewsHead"

                                 NavigateUrl='<%# "javascript:OpenRequestProps("

                                     + Eval("RequestID") + ",1,\""

                                     + Eval("onlineOrderNumber") + "\",\""

                                     + Eval("RequesterGroup") + "\")" %>'

                                 Text='<%# Eval("FullRequestNumber") %>' Width="80px" />
 
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","javascript:OpenRequirementProps({0})") %>' Text='<%# Bind("FullRequirementNumber") %>' Width=80px ></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:BoundField DataField="MosadName" HeaderText="מחוז" 
                        SortExpression="MosadName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                    <asp:TemplateField>

                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"      oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"    oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                </Columns>
             
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
        <tr id="trTotalRow" runat="server">
             <td style="height:18px" align=left  dir=rtl>
            <table width=95% cellpadding=0 cellspacing=0 dir=ltr border=0>
           <tr>
              <td align=right style="width:70px" Class="NewsHead">
                 <asp:Label ID="txtTotalSum" runat="server" CssClass="NewsHead"></asp:Label>
                   </td>
                <td align=center style="width:130px" dir=rtl class=MapFather>סה"כ לתשלום</td>
               <td align=right dir=rtl>
                <asp:Label ID=lblWarrning runat=server CssClass=MapFatherRed>*במקרה ויבוצע תשלום חלקי, על שאר הדרישות יווצר דת''ם חדש </asp:Label>
            </td>
        </tr>
            </table>
            </td>
        </tr>
         <tr>
            <td style="height:30px" align=left  dir=rtl>
            <table width=900px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server >
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
         <tr>
                                    <td class=tdpanelClass valign=top  style="height:48px">
                                       <div id=divPayments runat=server  style="display:inline"><uc1:GeneralPaymentPanel ID="PaymentPanel" runat="server" /></div>
                                       <div id=divblank runat=server>&nbsp;</div>
                                </td>
                                </tr>
       <tr>
        <td align=left>
            <table cellpadding=1 cellspacing=0 dir=ltr width=880x border=0>
                <tr>
                    <td>
                        <asp:Button runat=server id=btnExit Text="יציאה" Width=70px 
                            CssClass=btnClassRed 
                            OnClientClick="ExitWin()" OnClick="btnExit_Click"  />
                            
                            <asp:Button runat=server id=btnRepeatSend Text="שליחה חוזרת" Width=100px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click"  />

                              <asp:Button runat=server id=btnSendDTmUpdated 
                            Text="שליחת דת&quot;מ מעודכן" Width=140px 
                            CssClass=btnClassGreen onclick="btnSendDTmUpdated_Click"  />
                            
                        <asp:Button runat=server id=btnDTMReminder Text="תזכורת דת''מ" Width=100px 
                            CssClass=btnClassGreen onclick="btnDTMReminder_Click"  Visible=false/>
                            
                                <asp:Button ID="btnNonEqual" runat="server"  CssClass="btnClassGreen" 
                                    Text="ללא התאמה" Width="120px" onclick="btnNonEqual_Click" Visible=false/>
                            
                            <asp:Button runat=server id=btnDelete Text="ביטול ד. תשלום" Width=100px 
                            CssClass=btnClassRed TabIndex="13" onclick="btnDelete_Click" />
                                                <asp:Button runat=server id=btnPrint Text="הדפסה" Width=120px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click" Visible=false />

                   <input type=button id=btnDeleteLogicalRequirement value="ביטול דרישה" style="Width:100px"
                            class=btnClassRed runat=server
                            onclick="javascript:viewYesNoDelete()" tabindex="32" />
                             <asp:Button runat=server id=btnRemoveFromDTM Text="הוצאת דרישה" Width=100px 
                            CssClass=btnClassRed TabIndex="13" onclick="btnRemoveFromDTM_Click" ToolTip=" הוצאת דרישה מד. תשלום" />
                            <asp:Button runat=server id=btnCanceled Text="הצגת מבוטלים/מועברים" Width=140px 
                            CssClass=btnClassGreen onclick="btnCanceled_Click"    />
                            <asp:Button runat=server id=btnPaymentsInfo Text="פירוט תשלומים" Width=100px 
                            CssClass=btnClassGreen onclick="btnPaymentsInfo_Click"   />
                            <asp:Button runat=server id=btnDTMLetters Text="מכתבים" Width=100px 
                            CssClass=btnClassGreen OnClick="btnDTMLetters_Click" />
                            <%--<input type="button" runat="server" id="btnDTMLetters" value="מכתבים" Width="100px" 
                            class="btnClassGreen" onclick="javascript:viewLetters();"    />                      --%>  
                    </td>
                    
                </tr>
                <tr>
                    <td align="right">
                         <input type=button id=btnAutoCloseReq value="סגירת דרישות אוטומטית" style="Width:150px"
                            class=btnClassRed runat=server
                            onclick="javascript: viewAutoClose()" tabindex="32" />
                    </td>

                </tr>
            </table>
        </td>
    </tr>
        </table>
        <asp:HyperLink ID="lnlModal" runat="server" style="display:none"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" 
                   BehaviorID="modelPopupExtender" 
                   TargetControlID="lnlModal"
                   PopupControlID="popUpPanel" 
                   CancelControlID="btnCancel"
                   BackgroundCssClass="modalBackground" >
</asp:ModalPopupExtender>
<asp:Panel ID="popUpPanel" runat="server"  CssClass="PopUp" style="display:none">
<asp:Button ID=btnCancel runat=server style="display:none"/>
     <uc10:DTMCancelWin ID="DTMCancelWin" runat="server" />
     
    </asp:Panel>
      <asp:HyperLink ID="lnkMOdalPayments" runat="server" style="display:none"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopUpPayments" runat="server" 
                   BehaviorID="modelPopupExtender1" 
                   TargetControlID="lnkMOdalPayments"
                   PopupControlID="popupPanelPayments" 
                   CancelControlID="btnCancelPayments"
                   BackgroundCssClass="modalBackground" >
</asp:ModalPopupExtender>
<asp:Panel ID="popupPanelPayments" runat="server"  CssClass="PopUp" style="display:none">
<asp:Button ID=btnCancelPayments runat=server style="display:none"/>
    
     <uc2:DTMPaymentsInfo ID="DTMPaymentsInfo1" runat="server" />
 
    </asp:Panel>
    <asp:HyperLink ID="lnkMOdalCanceled" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="ModalPopUpCanceled" runat="server" 
                   BehaviorID="modelPopupExtender2" 
                   TargetControlID="lnkMOdalCanceled"
                   PopupControlID="popupPanelCanceled" 
                   CancelControlID="btnCancelCanceled"
                   BackgroundCssClass="modalBackground" >
</asp:ModalPopupExtender>
<asp:Panel ID="popupPanelCanceled" runat="server"  CssClass="PopUp" style="display:none">
<asp:Button ID=btnCancelCanceled runat=server style="display:none"/>
    
     <uc3:DTMPaymentsCanceled ID="DTMPaymentsCanceled1" runat="server" />
 
    </asp:Panel>


     <div class="messageBox" id="divYesNoLogicalDelete"
                style="position:absolute;width:400px;height:150px;display:none; top:100px;left:300px;" 
                runat=server>
                <div class="VEShadow" style="width:400px;height:150px"> </div>
                <div class="messageBoxInside" style="width:400px;height:150px">
                <br />
                  <table width="390px" dir=ltr>
                    <tr>
                        <td valign="top" class="MapFather" align="center" colspan="2">
                            <asp:Label ID="lblLogicalDelete" runat="server" ForeColor="Red"> .פעולה זו תמחוק לוגית את הדרישה<br>
                                   </br> &nbsp; &nbsp;?האם  ברצונך למחוק </asp:Label>                              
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
                        <td>&nbsp;</td>
                   </tr>
                   <tr>      
                        <td valign="bottom" align="center">
                            <input type="button" id="btnNoLogicalDelete" value="לא" style="width:70px"
                            class="btnClassRed" onclick="javascript:viewYesNoDelete()"/> 
                        </td>
                    <td valign="bottom" align="center">
                        <asp:Button runat="server" id="btnYesLogicalDelete" Text="כן" Width="70px" 
                            CssClass="btnClassGreen" onclick="btnYesLogicalDelete_Click"  /> 
                    </td>
                        
                    </tr>
                  </table>
                </div>
        </div>
        <asp:Button ID=btnPayment runat=server onclick="btnPayment_Click" style="display:none" />
        <asp:Button ID=btnRefresh runat=server onclick="btnRefresh_Click" style="display:none"  />
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
          <div class=messageBox id=divAutoCloseDTM runat=server style="position:absolute;top:200px;left:450px;width:400px;height:160px;display:none" >
          <div class="VEShadow" style="width:400px;height:160px"> </div>
                <div class=messageBoxInside style="width:400px;height:160px">
                    <uc4:RequirementAutoChangeStatus ID="ctrRequirementAutoChangeStatus" runat="server" />
                </div>
        </div> 

        <div class="messageBoxNoHeight" id="divLetters"  style="position:absolute;width:400px;top:40%;left:30%;" runat=server>
            <div class="VEShadowNoHeight" style="width:400px" id="divLettersShadow" runat="server"> </div>
            <div class="messageBoxInsideNoHeight">
            <br />
                <asp:GridView id="grdLetters" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="RowID,LetterFileName,OT_GUID"
					Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="390px" OnRowDataBound="grdLetters_RowDataBound" >
                                                            
					<HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
					<Columns>
						<asp:BoundField DataField="CreateDate" HeaderText="ת. יצירה" 
                            ReadOnly=true DataFormatString="{0:HH:mm dd/MM/yyyy}">
                        <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="120px"/>
                        </asp:BoundField >
						<asp:BoundField DataField="LetterName" HeaderText="סוג מכתב" >
							<HeaderStyle ForeColor="#FFFFFF" Width="150px"></HeaderStyle>
							<ItemStyle HorizontalAlign="Right"></ItemStyle>
						</asp:BoundField>
						                                                               								
						<asp:TemplateField HeaderText="הדפס">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkLetter" runat="server"  Text="הדפס" CssClass="lnkNewsHead" ></asp:HyperLink>
                            </ItemTemplate>
                            <HeaderStyle ForeColor="White" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
					</Columns>
					<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
					<AlternatingRowStyle BackColor="#d1dbf3" />
				</asp:GridView>
                <br />
            </div>
        </div>


        <script language=javascript>
            function RunPayment() {
                var btn = document.getElementById("<%=btnPayment.ClientID %>");
                btn.click();
            }

            function RefreshParent() {
                if (parent.parent.parent != null) {
                    parent.parent.parent.RefreshPage();
                    parent.parent.parent.GB_hide();
                }

            }
            function ExitWin() {
                if (parent.parent.parent != null) {
                    parent.parent.parent.RefreshPage();
                    parent.parent.parent.GB_hide();
                }
                else
                    window.close();
               

            }
            function ExitWinFromRequirement()
            {
                if (window.opener != null)
                {
                    window.opener.RefreshData();
                    window.close();
                }
                else
                    if (parent.parent.parent != null) {
                        parent.parent.parent.RefreshPage();
                        parent.parent.parent.GB_hide();
                    }
            }
            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
            FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
            function FreezeGridViewHeader(gridID, wrapperDivCssClass) {
                var grid = document.getElementById(gridID);

                if (grid != null) {
                    grid.style.visibility = 'hidden';

                    var div = null;

                    if (grid.parentNode != null) {
                        //Find wrapper div output by GridView
                        div = grid.parentNode;
                        if (div.tagName == "DIV") {
                            div.className = wrapperDivCssClass;
                            div.style.overflow = "auto";
                        }
                    }
                    var tags = grid.getElementsByTagName('TBODY');
                    if (tags != null) {
                        var tbody = tags[0];
                        var trs = tbody.getElementsByTagName('TR');
                        var headerHeight = 8;
                        if (trs != null) {
                            headerHeight += trs[0].offsetHeight;
                            var headTR = tbody.removeChild(trs[0]);

                            var head = document.createElement('THEAD');
                            head.appendChild(headTR);
                            grid.insertBefore(head, grid.firstChild);
                        }
                        //Needed for Firefox
                        tbody.style.height =
                      (div.offsetHeight - headerHeight) + 'px';
                        tbody.style.overflowX = "hidden";
                        tbody.overflow = 'auto';
                        tbody.overflowX = 'hidden';
                    }
                    grid.style.visibility = 'visible';
                }
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(EndRequest);

            function EndRequest(sender, args) {
                FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');

            }
            function RefreshPage() {
                var btn = document.getElementById("<%=btnRefresh.ClientID %>");
                btn.click();

            }
     
          function CloseDeleteWin() {

           btnCancel = document.getElementById("<%= btnCancel.ClientID%>");
           btnCancel.click();
       }
       function ClosePaymentWin() {

           btnCancel = document.getElementById("<%= btnCancelPayments.ClientID%>");
           btnCancel.click();
       }
       function CloseCanceledWin() {

           btnCancel = document.getElementById("<%= btnCancelCanceled.ClientID%>");
           btnCancel.click();
       }
       function viewYesNoDelete() {

           var divDelete;
           divDelete = document.getElementById("<%=divYesNoLogicalDelete.ClientID %>");

           if (divDelete.style.display == 'none')
               divDelete.style.display = 'inline';
           else
               divDelete.style.display = 'none';
       }
            function viewAutoClose()
            {
                var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
              
                if (Win.style.display == 'none')
                    Win.style.display = 'inline';
                else
                    Win.style.display = 'none';
               
            }
            function CloseWinAutoClose() {
                var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
                   Win.style.display = 'none';
            }
            function ViewWinAutoClose() {
                var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
                Win.style.display = 'inline';
            }

            function viewLetters() {
                var divL = document.getElementById("<%=divLetters.ClientID %>");
                 var divShadow = document.getElementById("<%=divLettersShadow.ClientID %>");
                // if (divL.style.display == 'none') {
                //     divL.style.display = 'inline';
            if(divL!=null)
                     divShadow.style.height = divL.clientHeight;

              //   }
               //  else
              //       divL.style.display = 'none';
                 
             }
   </script>
        </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>