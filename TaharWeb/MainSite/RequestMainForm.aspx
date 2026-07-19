 <%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestMainForm.aspx.cs" Inherits="MainSite_RequestMainForm" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" EnableEventValidation="false"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="../Controls/RequestGeneralInfo.ascx" tagname="RequestGeneralInfo" tagprefix="uc1" %>

<%@ Register src="../Controls/RequestDemographyInfo.ascx" tagname="RequestDemographyInfo" tagprefix="uc2" %>

<%@ Register src="../Controls/RequestThreatmentSteps.ascx" tagname="RequestThreatmentSteps" tagprefix="uc3" %>

<%@ Register src="../Controls/RequestDeptsInfo.ascx" tagname="RequestDeptsInfo" tagprefix="uc4" %>
<%@ Register src="../Controls/RequestAddtionalRequests.ascx" tagname="RequestAddtionalRequests" tagprefix="uc5" %>
<%@ Register src="../Controls/RequestStatusHistory.ascx" tagname="RequestStatusHistory" tagprefix="uc6" %>
<%@ Register src="../Controls/RequestRequirementsList.ascx" tagname="RequestRequirementsList" tagprefix="uc7" %>

<%@ Register src="../Controls/RequestAttachments.ascx" tagname="RequestAttachments" tagprefix="uc9" %>


<%@ Register src="../Controls/RequestCostInfo.ascx" tagname="RequestCostInfo" tagprefix="uc8" %>


<%@ Register src="../Controls/RequestDeleteWin.ascx" tagname="RequestDeleteWin" tagprefix="uc10" %>


<%@ Register src="../Controls/VasarDeletedData.ascx" tagname="VasarDeletedData" tagprefix="uc11" %>

<%@ Register src="../Controls/PsycoRestrictionMessage.ascx" tagname="PsycoRestrictionMessage" tagprefix="uc12" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/EditorInit.js" type="text/javascript"></script>  
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
      
  

   

    <asp:UpdatePanel ID=pnlUpdate runat=server >
        <ContentTemplate>
      
     <table style="width:950px;height:100%;margin-top:0px" border=0  onkeypress="onkeypress_global()" id=tblMain name=tblMain >
   
    <tr>
        <td align=center>
            <table cellpadding=0 cellspacing=0 style="height:165px;width:935px">
                <tr>
                    <td valign=top>
                    <asp:UpdatePanel ID=pnlMainUpdate runat=server>
                        <ContentTemplate>
                        <asp:HiddenField ID=hidisRefreshPressed runat=server Value=0 />
                        <table cellpadding=0 cellspacing=0 width=100% >
                        
                            <tr>
                                 <td align=right class=MapGrandfather><asp:Label ID=lblRequesters runat=server>מבקשים</asp:Label></td>
                                 <td style="width:1%"></td>
                                <td style="width:28%" align=right  class=MapGrandfather><asp:Label ID=lblDates runat=server>תאריכים</asp:Label></td>
                                <td style="width:1%"></td>
                                <td style="width:40%" align=right class=MapGrandfather><asp:Label ID=lblRequestInfo runat=server>בקשה</asp:Label></td>
                            </tr>
                            <tr style="height:130px;">
                                <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                        <tr>
                                            <td align=right style="width:40%">
                                                <asp:Label ID=lblRequesterGroup runat=server CssClass="MapFather">קבוצת גורם מבקש</asp:Label>
                                            </td>
                                            <td align=right >
                                                <asp:ComboBox ID=inpRequesterGroup runat=server Width=131px
                                                   DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                                    CssClass=CustomComboBoxStyle  AutoPostBack="True" Height="17px" 
                                                    onselectedindexchanged="inpRequesterGroup_SelectedIndexChanged" TabIndex=0>
                                                </asp:ComboBox>
                                                <asp:HiddenField ID="hidRequesterGroup" runat="server" Value="0" />
                                            </td>                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:ImageButton ID=btnRequester runat=server 
                                                 ImageUrl="~/SitePics/property1.ico" style="float:left" 
                                                 onclick="btnRequester_Click" TabIndex=100/><asp:Label ID=lblRequester runat=server CssClass="MapFather">גורם מבקש</asp:Label></td>
                                            <td align=right >                                                  
                                                <asp:ComboBox ID=inpRequester runat=server Width=131px TabIndex=1
                                                    DropDownStyle=DropDownList AutoCompleteMode=Suggest
                                                    CssClass=CustomComboBoxStyle  AutoPostBack="True" Height="17px"  
                                                    onselectedindexchanged="inpRequester_SelectedIndexChanged">
                                                </asp:ComboBox>     
                                                 <asp:Button ID=btnCheckRequester runat=server    style="display:none;"  OnClick="btnCheckRequester_Click" />                                                                                                                                    
                                                <!-- Requester Search -->                                                
                                                <asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=152px  
                                                     TabIndex=1 AutoPostBack="false" OnTextChanged="inpRequesterSearch_TextChanged">
                                                </asp:TextBox>
                                                <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                                        ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                                    ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                                        MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                       CompletionListCssClass="completionListElement"  OnClientPopulated="onListPopulated" CompletionInterval="500"
                                                    CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButton">                                        
                                                </asp:AutoCompleteExtender>                                                                        
                                                <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />                                                
                                            </td>                                           
                                        </tr>
                                        <tr>
                                            <td align=right >
                                                <asp:Label ID=lblTZNumber runat=server CssClass="MapFather">ת. ז.</asp:Label>
                                            </td>
                                            <td align=right>
                                                <asp:TextBox ID=inpCheckNumber runat=server Width="7%" CssClass=InputTextClass></asp:TextBox>
                                                <asp:TextBox ID=inpTZNumber runat=server Width="85%" 
                                                        CssClass=InputTextClass AutoPostBack="True" TabIndex=2
                                                        ontextchanged="inpTZNumber_TextChanged">
                                            </asp:TextBox>
                                            </td>                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblLastName runat=server CssClass="MapFather">שם משפחה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpLastName runat=server Width="97%" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
                                        </tr>
                                         <tr>
                                        <td align=right style="width:40%"><asp:Label ID=lblPopulationType runat=server CssClass="MapFather">אוכלוסיה</asp:Label></td>
                                            <td align=right >
                                                <asp:ComboBox ID=inpPopulationType runat=server Width=131px
                                                   DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                                    CssClass=CustomComboBoxStyle  Height="17px" 
                                                   TabIndex=3></asp:ComboBox>
                                                <uc12:PsycoRestrictionMessage ID="PsycoRestrictionMessage1" runat="server" />
                                             </td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                        
                                        <tr>
                                         <td align=right style="width:40%"><asp:Label ID=lblRequestDate runat=server CssClass="MapFather">תאריך בקשה</asp:Label></td>
                                            <td align=right ><asp:CalendarExtender ID="dateRequestDate" runat="server" 
                                            TargetControlID=inpRequestDate Format="dd/MM/yyyy" PopupButtonID=btnRequestDate PopupPosition=BottomLeft  OnClientShowing="showDate">
                                    </asp:CalendarExtender>    
                                                <asp:TextBox ID=inpRequestDate runat=server Width="74%" 
                                                    CssClass=InputTextClass TabIndex=4
                                                    ontextchanged="inpRequestDate_TextChanged" onchange="ValidateDate(this)"></asp:TextBox>
                                                    <asp:ImageButton ID=btnRequestDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                                                    </td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestSignDate  runat=server CssClass="MapFather">תאריך חותמת</asp:Label><asp:Label ID=lblRequestSignTime  runat=server style="display:none">שעת חותמת</asp:Label></td>
                                            <td align=right ><asp:CalendarExtender ID="dateRequestSignDate" runat="server" TargetControlID=inpRequestSignDate Format="dd/MM/yyyy" PopupButtonID=btnRequestSignDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>  
                                            <asp:TextBox ID=inpRequestSignTime runat=server Width="20%" CssClass=InputTextClass 
                                                    ReadOnly=true BackColor=White TabIndex=6
                                                    ontextchanged="inpRequestSignTime_TextChanged"  onchange="ValidateTime(this)" Visible=false ></asp:TextBox><asp:TextBox 
                                                    ID=inpRequestSignDate runat=server Width="74%" CssClass=InputTextClass 
                                                    ReadOnly=true BackColor=White TabIndex=5
                                                    ontextchanged="inpRequestSignDate_TextChanged" onchange="ValidateDate(this)"></asp:TextBox>
                                                 <asp:ImageButton ID=btnRequestSignDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                                                    
                                                    </td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestTypingDate runat=server CssClass="MapFather">תאריך הקלדה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpRequestTypingDate runat=server Width="74%" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestTyper runat=server CssClass="MapFather">הוקלד ע"י</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpRequestTyper runat=server Width="97%" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
                                        </tr>

                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequestEventDate  runat=server CssClass="MapFather">תאריך אירוע</asp:Label><asp:Label ID=Label2  runat=server style="display:none">שעת חותמת</asp:Label></td>
                                            <td align=right ><asp:CalendarExtender ID="dateRequestEventDate" runat="server" TargetControlID=inpRequestEventDate Format="dd/MM/yyyy" PopupButtonID=btnRequestEventDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                            </asp:CalendarExtender>  
                                            <asp:TextBox ID=inpRequestEventTime runat=server Width="20%" CssClass=InputTextClass 
                                                     BackColor=White TabIndex=8
                                                     onchange="ValidateTime(this)" Visible=false ></asp:TextBox><asp:TextBox 
                                                    ID=inpRequestEventDate runat=server Width="74%" CssClass=InputTextClass 
                                                    BackColor=White TabIndex=7
                                                    onchange="ValidateDate(this)"></asp:TextBox>
                                                    <asp:ImageButton ID=btnRequestEventDate ImageUrl="~/SitePics/Calendar.png" runat=server />                                                    
                                             </td>                                           
                                        </tr>

                                        <tr id=trPayRequester runat=server>
                                        <td align=right >
                                            <asp:ImageButton ID=btnpayRequester runat=server 
                                                 ImageUrl="~/SitePics/property1.ico" style="float:left" 
                                                  TabIndex=101 onclick="btnpayRequester_Click"/>
                                            <asp:Label ID=lblPayRequester runat=server CssClass="NewsHead">גורם משלם</asp:Label>
                                        </td>
                                            <td align=right ><asp:ComboBox ID=inpPayRequester runat=server Width=126 TabIndex=7
                                                    DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                                    CssClass=CustomComboBoxStyle  Height="17px"></asp:ComboBox>

                                            <asp:Button ID="btnCheckPayRequester" runat="server" style="display:none;"  OnClick="btnCheckPayRequester_Click" />                                                                                                                                    
                                                <!-- PayRequester Search -->                                                
                                                <asp:TextBox ID="inpPayRequesterSearch" runat="server" CssClass="InputTextClass" Width="152px"
                                                     TabIndex=7 AutoPostBack="false" OnTextChanged="inpPayRequesterSearch_TextChanged">
                                                </asp:TextBox>
                                                <asp:AutoCompleteExtender ID="inpPayRequesterSearchAutoCompleteExtender" runat="server" 
                                                        ServicePath="~/Services/RequestersAutoComplete.asmx"
                                                    ServiceMethod="GetRequestersSearch" TargetControlID="inpPayRequesterSearch"  UseContextKey="True" 
                                                        MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                       CompletionListCssClass="completionListElement" OnClientPopulated="onPayRequesterListPopulated"
                                                    CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanelPayRequester" OnClientItemSelected="ClickButtonPayRequester">                                        
                                                </asp:AutoCompleteExtender>                                                                        
                                                <asp:Panel ID="autocompleteDropDownPanelPayRequester" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />                                                
                                            </td>
                                           
                                        </tr>
                                         <tr id=trDiscountHosp runat=server style="display:none">
                                         <td align=right ><asp:Label ID=lblDiscountHosp runat=server CssClass="MapFather">הנחת פרסונל</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpDiscountHosp runat=server Width="70px" 
                                                    CssClass=InputTextClass  BackColor=White MaxLength=3 AutoPostBack="True" 
                                                    ontextchanged="inpDiscountHosp_TextChanged"></asp:TextBox>
                                          
                                          <asp:Button runat=server id=btnConfirmDiscount Text="אשר" Width=50px   
                                                    CssClass=btnClassGreen TabIndex="14" onclick="btnConfirmDiscount_Click" />
                                            </td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                     <table  width=100% cellpadding=0 cellspacing=5 >
                                        
                                        <tr>
                                         <td align=right style="width:40%"><asp:Label ID=lblRequestNumber runat=server CssClass="MapFather">מספר בקשה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpRequestNumber runat=server Width="40%" CssClass=InputTextClass></asp:TextBox></td>
                                           
                                        </tr>
                                           <tr runat="server" id="trBLOrderClalitData" visible="false">
                                         <td align=right ><asp:Label ID=lblOrderIDClalit runat=server CssClass="MapFatherBlue" >מספר הזמנה כללית</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpOrderIDClalit runat=server Width="40%" CssClass=InputTextClass   ReadOnly="true"></asp:TextBox></td>
                                           
                                        </tr>
                                           <tr runat="server" id="trBLOrderData" visible="false">
                                         <td align=right ><asp:Label ID=lblOrderNumber runat=server CssClass="MapFatherBlue" >מספר הזמנה ב"ל</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpOrderNumber runat=server Width="80%" CssClass=InputTextClass   ReadOnly="true"></asp:TextBox></td>
                                           
                                        </tr>
                                          <tr runat="server" id="tronlineOrderNumber" visible="false">
                                         <td align=right ><asp:Label ID=lblOrderNumberOnline runat=server CssClass="MapFatherBlue" >מספר הזמנה און ליין</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpOrderNumberOnline runat=server Width="80%" CssClass=InputTextClass   ReadOnly="true"></asp:TextBox></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestStatuses  runat=server CssClass="MapFather">סטטוסים וסיבות</asp:Label></td>
                                            <td align=right style="height:22px"><asp:Label ID=inpRequestStatuses runat=server CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right valign=top><asp:Label ID=lblRequestResons runat=server CssClass="MapFather">סיבות לסטטוס</asp:Label></td>
                                            <td align=right >
                                                        <asp:HyperLink id=inpRequestResons NavigateUrl="javascript:void(0)" onclick="javascript:viewReasons()" Text="הצג סיבות" CssClass="lnkNewsHead" runat=server></asp:HyperLink></td>
                                                  </tr>
                                                   <tr>
                                         <td align=right valign=top><asp:Label ID=lblLetterHistory runat=server CssClass="MapFather">מכתבים שנשלחו</asp:Label></td>
                                            <td align=right >
                                                        <asp:HyperLink id=inpLetterHistory NavigateUrl="javascript:void(0)" onclick="javascript:viewLetters()" Text="הצג מכתבים" CssClass="lnkNewsHead" runat=server></asp:HyperLink></td>
                                                  </tr>
                                        
                                                  </table>
                                               </td></tr></table></ContentTemplate></asp:UpdatePanel>
                                               
                                               
                                               </td></tr></table></td></tr>
                                                        
                                              <tr>
        <td dir=rtl style="text-align:center">
            
            <asp:TabContainer ID="TabMain" runat="server" Width=935px ActiveTabIndex="0" 
                Height=420px Visible=true  ForeColor="#003399" 
                CssClass="ajax__tab_yuitabview-theme" TabIndex="10">
            <asp:TabPanel ID="TabGeneral" runat="server" HeaderText="מידע כללי" ><HeaderTemplate>מידע כללי</HeaderTemplate><ContentTemplate><uc1:RequestGeneralInfo ID="RequestGeneralInfo" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabRequirements" runat="server" HeaderText="דרישות"><HeaderTemplate>דרישות</HeaderTemplate><ContentTemplate><uc7:RequestRequirementsList ID="RequestRequirementsList" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabDemography" runat="server" HeaderText="דמוגרפיה"><ContentTemplate><uc2:RequestDemographyInfo ID="RequestDemographyInfo" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabThreatmentSteps" runat="server" HeaderText="שלבי טיפול"><ContentTemplate><uc3:RequestThreatmentSteps ID="RequestThreatmentSteps" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabDept" runat="server" HeaderText="חובות"><ContentTemplate><uc4:RequestDeptsInfo ID="RequestDeptsInfo" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabAdditionalRequests" runat="server" HeaderText="בקשות נוספות"><ContentTemplate><uc5:RequestAddtionalRequests ID="RequestAddtionalRequests" runat="server" /></ContentTemplate></asp:TabPanel>
             <asp:TabPanel ID="TabStatusHistory" runat="server" HeaderText="היסטורית סטטוסים"><ContentTemplate><uc6:RequestStatusHistory ID="RequestStatusHistory" runat="server" /></ContentTemplate></asp:TabPanel>
              <asp:TabPanel ID="TabAttachments" runat="server" HeaderText="מסמכים"><ContentTemplate><uc9:RequestAttachments ID="RequestAttachments" runat="server" /></ContentTemplate></asp:TabPanel>
            
             <asp:TabPanel ID="TabOthers" runat="server" HeaderText="עלויות הבקשה"><ContentTemplate><uc8:RequestCostInfo ID="RequestCostInfo" runat="server" /></ContentTemplate></asp:TabPanel>
            </asp:TabContainer>
        </td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr>
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="11" /></td>
                    <td><asp:Button runat=server id=btnPrint Text="הדפסת בקשה" Width=120px 
                            CssClass=btnClassGreen TabIndex="12"    /></td>
                     <td>
                        <asp:Button runat="server" ID="btnDemographyLetter"    Text="מכתב דמוגרפיה" Visible="false"
                            Width="120px" CssClass="btnClassGreen" onclick="btnDemographyLetter_Click" TabIndex="15" />
                    </td>
                    <td><asp:Button runat=server id=btnDelete Text="מחיקת בקשה" Width=120px 
                            CssClass=btnClassRed TabIndex="13" onclick="btnDelete_Click" /></td>
                    <td><asp:Button runat=server id=btnSave Text="שמירה"     Width=120px 
                            CssClass=btnClassGreen onclick="btnSave_Click" TabIndex="14" /></td>

                   

                    

                    <td><input type=button id=btnOpenRejectLetter value="מכתב דחיה/השהיה" style="Width:120px" 
                            class=btnClassGreen tabindex="16" onclick="javascript:viewReject()" runat=server /></td>
                   



                             <td><asp:Button runat=server id=btnCopyRequest Text="העתקת בקשה" 
                            Width=120px CssClass=btnClassGreen OnClick="btnCopyRequest_Click" TabIndex="17" OnClientClick="return ConfirmCopy();"/></td>
                                                  <td   align=right style="height:30px" valign=middle>
                                                      <asp:Button ID="btnCreateRequest" runat="server" CssClass="btnClassGreen"  
                                                          Text="צור בקשה חדשה" onclick="btnCreateRequest_Click" /></td>
                    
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
     <uc10:RequestDeleteWin ID="RequestDeleteWin" runat="server" />
     
    </asp:Panel>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none;" onclick="this.style.display='none'" >
          <div class="VEShadow" > </div>
                <div class=messageBoxInside >
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label>
                 </div>
            </div>
         <div id=divReason class=messageBox  style="position:absolute;width:200px;display:none" runat=server>
                <div class="VEShadow" style="width:200px"> </div>
                <div class=messageBoxInside >
                    <asp:GridView id="grdReasons" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="ReasonCode,ReasonDesc,isManual,inRequest"
							                                Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="200px" >
                                                            
							                                <HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
							                                <Columns>
                                								
                                								
								                                <asp:TemplateField HeaderText="סמן">
                                                                   <ItemTemplate>
                                                                       <asp:CheckBox ID="chkExist" runat="server"  />
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                								
                                								
								                                <asp:BoundField DataField="ReasonDesc" HeaderText="סיבה" 
                                                                    >
									                                <HeaderStyle ForeColor="#FFFFFF" Width="80%"></HeaderStyle>
									                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
								                                </asp:BoundField>
                                								
							                                                               								
							                                </Columns>
							                                <PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							                                <AlternatingRowStyle BackColor="#d1dbf3" />
						                                </asp:GridView>
                </div>
        </div>
         <div class=messageBoxNoHeight id=divLetters  style="position:absolute;width:400px;display:none" runat=server>
                <div class="VEShadowNoHeight" style="width:400px" id=divLettersShadow runat=server> </div>
                <div class=messageBoxInsideNoHeight>
                <br />
                    <asp:GridView id="grdLetters" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="RowID,LetterFileName,OT_GUID"
							                                Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="390px" OnRowDataBound="grdLetters_RowDataBound" >
                                                            
							                                <HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
							                                <Columns>
							                                 <asp:BoundField DataField="CreateDate" HeaderText="ת. יצירה" 
                                                           ReadOnly=true DataFormatString="{0:HH:mm dd/MM/yyyy}">
                                                         <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=120px/>
                                                        </asp:BoundField >
								                                <asp:BoundField DataField="LetterName" HeaderText="סוג מכתב" >
									                                <HeaderStyle ForeColor="#FFFFFF" ></HeaderStyle>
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
        <div class=messageBox id=divRejectComment  
                style="position:absolute;width:500px;height:200px;display:none; right: 518px;" 
                runat=server >
                <div class="VEShadow" style="width:500px;height:200px"> </div>
                <div class=messageBoxInside style="width:500px;height:200px">
                <br />
                  <table width="480px">
                    <tr>
                    <td valign=top class=MapFather><asp:Label ID=lblRejectComments runat=server> הזן הערה לדחיה</asp:Label>  </td>
                        
                    <td>
                    <asp:TextBox ID=inpRejectComments runat=server CssClass=InputTextClass TextMode="MultiLine" Rows=9 Width=250px  onkeypress="if (this.value.length >300) { this.value=this.value.slice(0, -1); }"></asp:TextBox> 
                    </td>
                    <td valign=bottom><asp:Button runat=server id=btnRejectLetter Text="שלח" Width=60px 
                            CssClass=btnClassGreen    OnClick="btnRejectLetter_Click"/> </td>
                              <td valign=bottom><input type=button id=btnCancel value="בטל" style="width:60px"
                            class=btnClassRed  onclick="javascript:viewReject()"/> </td>
                    </tr>
                  </table>
                </div>
        </div>
       
  <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
</div>
 <!-- vasar Delete panel-->    
    <asp:HyperLink ID="lnkModalVasarDelete" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeVasarDelete" runat="server"                   
                BehaviorID="modelPopupExtenderVasarDelete" 
                TargetControlID="lnkModalVasarDelete"
                PopupControlID="popUpPanelVasarDelete" 
                CancelControlID="btnCancelVasarDelete"
                BackgroundCssClass="modalBackground" 
       >
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelVasarDelete" runat="server"  CssClass="PopUp" style="width:830px;height:390px; display:none">
    <asp:Button ID="btnCancelVasarDelete" runat="server" style="display:none"/>
    
        <uc11:VasarDeletedData ID="ctrVasarDeletedData" runat="server" />
        
    </asp:Panel>  
                                                   
      <asp:Literal ID=ltrTabStyleScript runat=server></asp:Literal>
         <script>
             function CheckVasar() {
                 alert();
             }
             function onkeypress_global() {

                
                 var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                 var messagebox = document.getElementById("<%=divMessage.ClientID %>");
                
                 if (key1 == 13) {

                     if (messagebox.style.display == 'inline')
                         messagebox.style.display = 'none';

                 }
             }
  </script> 
        <script>



            function viewReasons() {
                var divR = document.getElementById("<%=divReason.ClientID %>");
                if (divR.style.display == 'none')
                    divR.style.display = 'inline';
                else
                    divR.style.display = 'none';
            }
            function viewLetters() {
                var divL = document.getElementById("<%=divLetters.ClientID %>");
                var divShadow = document.getElementById("<%=divLettersShadow.ClientID %>");
                if (divL.style.display == 'none') {
                    divL.style.display = 'inline';
                    divShadow.style.height = divL.clientHeight;

                }
                else
                    divL.style.display = 'none';
            }
            function viewReject() {

                var divReject = document.getElementById("<%=divRejectComment.ClientID %>");

                if (divReject.style.display == 'none')
                    divReject.style.display = 'inline';
                else
                    divReject.style.display = 'none';
            }
            var grpValue = document.getElementById("<%=hidRequesterGroup.ClientID %>");
            var pos = document.getElementById("<%=inpRequestResons.ClientID %>");
            var divL = document.getElementById("<%=divLetters.ClientID %>");
            var divR = document.getElementById("<%=divReason.ClientID %>");
            var divReject = document.getElementById("<%=divRejectComment.ClientID %>");
            
            if (grpValue.value == '5') {
                divR.style.left = getPositionLeft(pos) + 50;
                divL.style.left = getPositionLeft(pos) + 50;
            }
            else
            {
                divR.style.left = getPositionLeft(pos) - 120;
                divL.style.left = getPositionLeft(pos) - 120;
            }
            divR.style.top = getPositionTop(pos) + 20;
            
            divL.style.top = getPositionTop(pos) + 50;
            divReject.style.left = getPositionLeft(pos) + 100;
            divReject.style.top = getPositionTop(pos) + 200;

            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }
            function ValidateTime(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Time(date, box, message);
            }
            function ValidateNumber(objnumber) {
                var date = document.getElementById(objnumber.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Number(date, box, message);
            }
            function ValidateDateTransferTo(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                var SignDatestr = document.getElementById("<%=inpRequestSignDate.ClientID %>");
                Validate_Date(date, box, message);


                if (box.style.display == "none") {
                    var myDate = new Date(stringToDate(date.value,"/"));
                    var SignDate = new Date(stringToDate(SignDatestr.value, "/"));
                    if (myDate < SignDate) {
                        message.innerHTML = "תאריך העברה קטן מתאריך חותמת";
                        date.value = "";
                        date.focus();
                        box.style.display = "inline";
                    }

                }
            }
           
       </script>
        
   <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
   <asp:Button ID=btnRefreshRequest runat=server OnClick="btnRefreshRequest_Click" style="display:none"/>
          <script>
              function RefreshPage() {

                  btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                  btnRefresh1.click();
              }
              function RefreshRequest() {

                  btnRefresh1 = document.getElementById("<%=btnRefreshRequest.ClientID %>");
                  btnRefresh1.click();
              }
        </script>
         <script>
             function ConfirmCopy() {
                 var r = confirm("האם ברצונך ליצור עותק של הבקשה הנוכחית ");
                 return r;
             }
        </script>
         <script>
             function onUpdating() {
                 // get the update progress div
                 var updateProgressDiv = $get('updateProgressDiv');
                 // make it visible
                 updateProgressDiv.style.display = 'inline';

             }

             function onUpdated() {
                 // get the update progress div
                 var updateProgressDiv = $get('updateProgressDiv');
                 var messagebox = $get("<%=divMessage.ClientID %>");
                 if (messagebox.style.display == 'inline') {
                     var updatetbl = $get('tblMain');
                     updatetbl.focus();
                 }
                 else {
                     var sltRequesterGroup = $get("<%=inpRequesterGroup.ClientID %>");
                     var sltRequester = $get("<%=inpRequester.ClientID %>");
                     var TZ = $get("<%=inpTZNumber.ClientID %>");
                     if (sltRequesterGroup.selectedIndex > 0) {
                         if (sltRequester.selectedIndex > 0) {
                             TZ.focus();

                         }
                         else {
                             sltRequester.focus();
                         }
                     }
                     else {
                         sltRequesterGroup.focus();
                     }
                 }
                 // make it invisible
                 updateProgressDiv.style.display = 'none';
             }
   </script>
   <script>
       function CloseDeleteWin() {

           btnCancel = document.getElementById("<%= btnCancel.ClientID%>");
           btnCancel.click();
       }             

       function ClickButton(source, eventArgs) {
           var btn = document.getElementById("<%=btnCheckRequester.ClientID %>");
           btn.click();
       }
       
       function ClickButtonPayRequester(source, eventArgs) {
           var btn = document.getElementById("<%=btnCheckPayRequester.ClientID %>");
           btn.click();
       }
       function onListPopulated() {

           var completionList = $find("<%= inpRequesterSearchAutoCompleteExtender.ClientID%>").get_completionList();
           completionList.style.width = '400';
       }

       function onPayRequesterListPopulated() {

           var completionList = $find("<%= inpPayRequesterSearchAutoCompleteExtender.ClientID%>").get_completionList();
           completionList.style.width = '500';
       }
   </script>
    
       </ContentTemplate></asp:UpdatePanel>
       
         
       </asp:Content>
