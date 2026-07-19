<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequesterProp.ascx.cs" Inherits="Controls_RequesterProp" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<%@ Register src="RequesterAdditionalAddresses.ascx" tagname="RequesterAdditionalAddresses" tagprefix="uc1" %>
<%@ Register src="MorServicesRequester.ascx" tagname="MorServicesRequester" tagprefix="uc2" %>
<asp:UpdatePanel ID=pnlUpdate runat=server>
        <ContentTemplate>
        <table width=920px>
         <tr>
            <td dir=rtl style="text-align:right">
                    <table width=920px dir=ltr cellpadding=2 >
                        <tr>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblAddressInfo runat=server>כתובת</asp:Label></td>
                            <td></td>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblGeneralInfo runat=server>כללי</asp:Label></td>
                        </tr>
                        <tr>
                           
                        <td style="width:330px;height:270px" class=tdpanelClass valign=top>
                         <table width=300px cellpadding=2 cellspacing=0 border=0 >
                                    <tr>
                                      <td dir=rtl style="width:180px" align=right> <asp:TextBox ID="inpCity" 
                                              runat="server" Width=180px TabIndex=13></asp:TextBox>
                                      <asp:TextBox ID=inpCityCode runat=server CssClass=MapFather style="display:none" ></asp:TextBox>
                                      <asp:Label ID=lblCityCode runat=server CssClass=MapFather style="display:none" ></asp:Label>
                                      
                                       <asp:AutoCompleteExtender ID="inpCitiesAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/CitiesAutoComplite.asmx" 
                                        ServiceMethod="GetCitiesSearch" TargetControlID="inpCity"  UseContextKey="False" 
                                            MinimumPrefixLength="2"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="100" CompletionListElementID="autocompleteDropDownPanel">
                                        
                                             </asp:AutoCompleteExtender>
                                             <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White/>
                                            </td>
                            <td align=right style="width:100px;"><asp:Label ID=lblCity runat=server CssClass=MapFather>עיר</asp:Label></td>
                          </tr>
                            <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpStreet" runat="server" Width=180px 
                                              TabIndex=14></asp:TextBox>      </td>
                            <td align=right ><asp:Label ID=lblStreet runat=server CssClass=MapFather>רחוב</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpHouse" runat="server" Width=60px 
                                              TabIndex=15></asp:TextBox> </td>
                            <td align=right ><asp:Label ID=lblHouse runat=server     CssClass=MapFather>בית</asp:Label></td>
                          </tr>
                          <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpZIP" runat="server" Width=60px 
                                              TabIndex=16></asp:TextBox> </td>
                            <td align=right ><asp:Label ID=lblZIP runat=server 
                                  CssClass=MapFather>מיקוד</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpTaDoar" runat="server" Width=60px 
                                              TabIndex=17></asp:TextBox>  </td>
                            <td align=right ><asp:Label ID=lblTaDoar runat=server 
                                  CssClass=MapFather>ת. דואר</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpPhone1" runat="server" Width=80px 
                                              TabIndex=19></asp:TextBox>
                                        <asp:DropDownList ID=inpArea1 runat=server Width=50px TabIndex=18></asp:DropDownList> <asp:Label ID=lblArea1 runat=server 
                                  CssClass=MapFather style="display:none"></asp:Label>  </td>
                            <td align=right ><asp:Label ID=lblPhone1 runat=server   CssClass=MapFather>טלפון</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpPhone2" runat="server" Width=80px 
                                              TabIndex=21></asp:TextBox>
                                        <asp:DropDownList ID=inpArea2 runat=server Width=50px TabIndex=20></asp:DropDownList>
                                        <asp:Label ID=lblArea2 runat=server CssClass=MapFather style="display:none"></asp:Label> 
                                         </td>
                            <td align=right ><asp:Label ID=lblPhone2 runat=server CssClass=MapFather>טלפון</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpFax" runat="server" Width=80px 
                                              TabIndex=23></asp:TextBox>
                                        <asp:DropDownList ID=inpFaxArea runat=server Width=50px TabIndex=22></asp:DropDownList>
                                          <asp:Label ID=lblFaxArea runat=server CssClassClass=MapFather style="display:none"></asp:Label> 
                                         </td>
                            <td align=right ><asp:Label ID=lblFax runat=server CssClass=MapFather>פקס</asp:Label></td>
                          </tr>
                          <tr>
                                      <td dir=rtl  align=right> 
                                          <asp:TextBox ID="inpMail" runat="server" Width=180px 
                                              TabIndex=24></asp:TextBox></td>
                            <td align=right ><asp:Label ID=lblMail runat=server CssClass=MapFather>ד. אלקטרוני</asp:Label></td>
                          </tr>
                         <tr id=trAddAddresses runat=server>
                         <td   align=right>
                         <asp:UpdatePanel ID=pnlUpdateControl runat=server>
                             <ContentTemplate>
                         <asp:DropDownExtender ID="sltAddAddresses" runat="server" TargetControlID="inpAddAddressesText"  
                                                       DropDownControlID="pnlFileChoice"  >                                              
                                                </asp:DropDownExtender></span> 
                                                <asp:TextBox    ID="inpAddAddressesText"  runat="server"  Text="קיימות 10 רשומות" ReadOnly=true Width=180px CssClass="InputTextClass" TabIndex=3>  </asp:TextBox>
                                                <asp:Panel ID=pnlFileChoice runat=server Width=800px ScrollBars=None Height=370px CssClass="messageBoxInside" style="border:1px solid darkgreen;text-align:center;display:none">
                                                  
                                                    <uc1:RequesterAdditionalAddresses ID="RequesterAdditionalAddresses" 
                                                        runat="server" />
                                                </asp:Panel>
                            </ContentTemplate>
                            </asp:UpdatePanel>
                            </td>
                             <td align=right ><asp:Label ID=lblAddAddress runat=server CssClass=MapFather>תתי מבקשים</asp:Label></td>
                         </tr>
                          </table>
                        
                        </td>
                         <td style="width:10px"></td>
                         <td style="width:580px" class=tdpanelClass  valign=top>
                              <table width=590px cellpadding=2 cellspacing=0 border=0>
                                    <tr>
                                      <td dir=rtl style="width:180px" align=right>
                                          <asp:DropDownList ID=inpRequesterGroup 
                                 runat=server Width=180px TabIndex=1 AutoPostBack="True" 
                                      onselectedindexchanged="inpRequesterGroup_SelectedIndexChanged"></asp:DropDownList>      </td>
                            <td align=right style="width:100px;"><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קבוצה</asp:Label></td>
                            <td dir=rtl style="" align=right>
                                <asp:Label ID=inpMosad runat=server CssClass=NewsHead>10000</asp:Label>&nbsp;
                                <asp:Label ID=inpMosadName runat=server CssClass=NewsHead></asp:Label>
                            </td>
                            <td align=right style="width:100px;" ><asp:Label ID=lblMosad runat=server CssClass=MapFather>מוסד</asp:Label></td>
                        </tr>
                        <tr>
                             <td dir=rtl align=right> 
                                 <asp:TextBox ID="inpRequesterName" runat="server" Width=175px TabIndex=2 CssClass=InputTextClass></asp:TextBox> 
                                      </td>
                            <td align=right ><asp:Label ID=lblRequesterName runat=server CssClass=MapFather>שם</asp:Label></td>
                        <td dir=rtl  align=right> 
                            <asp:Label ID="inpRequesterCode" runat="server" CssClass=NewsHead>10000</asp:Label>
                                    </td>
                            <td align=right ><asp:Label ID=lblRequesterCode runat=server CssClass=MapFather >קוד</asp:Label></td>
                        </tr>
                        <tr>
                             <td dir=rtl align=right> 
                                 <asp:TextBox ID="inpContactPersonName" 
                                runat="server" Width=175px TabIndex=4 CssClass=InputTextClass></asp:TextBox> 
                                      </td>
                            <td align=right ><asp:Label ID=lblContactPersonName runat=server  CssClass=MapFather>איש קשר</asp:Label></td>
                        <td dir=rtl  align=right> 
                           <asp:TextBox ID="inpLastDateCall" runat="server" Width=80px TabIndex=3></asp:TextBox> 
                        
                                    </td>
                            <td align=right  ><asp:Label ID=lblLastDateCall runat=server CssClass=MapFather>קשר אחרון</asp:Label></td>
                        </tr>
                         <tr>
                         <td dir=rtl style="" align=right>
                              
                                     <span style=""><asp:DropDownExtender ID="sltPaymentType" runat="server" TargetControlID="inpPaymentType"  
                                                       DropDownControlID="pnlPaymentType"  >                                              
                                                </asp:DropDownExtender></span> 
                                                <asp:TextBox    ID="inpPaymentType"  runat="server"  Text="נבחרו 2 סוגים" ReadOnly=true Width=97% CssClass="InputTextClass" TabIndex=3>  </asp:TextBox>
                                                <asp:Panel ID=pnlPaymentType runat=server Width=220px ScrollBars=Auto Height=300px CssClass="messageBoxInside" style="border:1px solid darkgreen">
                                                    <asp:CheckBoxList ID="chkPaymentType" runat="server" Width=200px CssClass="MapFather" >
                                                      
                                                    </asp:CheckBoxList>
                                                </asp:Panel> 
                                      </td>
                            <td align=right ><asp:Label ID=lblPaymentType runat=server CssClass=MapFather>צורת תשלום</asp:Label></td>
                          <td dir=rtl style="" align=right>
                              <asp:DropDownList ID=inpPaymentTypeAccordingTo runat=server Width=180px 
                                  TabIndex=5></asp:DropDownList>   
                                      </td>
                            <td align=right ><asp:Label ID=lblPaymentTypeAccordingTo runat=server CssClass=MapFather>סוג תשלום</asp:Label></td>
                        </tr>
                          <tr>
                           
                          <td dir=rtl style="" align=right colspan=4 class="tdTopBottomClass"> 
                                    
                           <asp:Label ID=lblLetters runat=server CssClass=MapGrandfather>מכתבים</asp:Label></td>
                        </tr>
                        <tr>
                           
                          <td dir=rtl style="" align=right>
                            <asp:DropDownList ID=inpDeliveryTypeCopies runat=server Width=180px TabIndex=7></asp:DropDownList>  
                                      </td>
                            <td align=right ><asp:Label ID=lblDeliveryTypeCopies runat=server 
                                  CssClass=MapFather>צורת עותקים</asp:Label></td>
                         <td dir=rtl align=right> 
                                  <asp:DropDownList ID=inpDeliverType 
                                 runat=server Width=180px TabIndex=6 Visible="false"></asp:DropDownList>     
                                      </td>
                            <td align=right ><asp:Label ID=lblDeliverType  runat=server CssClass=MapFather Visible="false">צורת משלוח</asp:Label></td>
                        </tr>
                         <tr>
                           
                          <td dir=rtl style="" align=right colspan=4 class="tdTopBottomClass"> 
                                     <asp:Label ID=lblIndications runat=server CssClass=MapGrandfather>אינדיקציות</asp:Label></td>
                        </tr>
                        <tr>
                            <td colspan=4 style="font-size:5px;height:5px">&nbsp;</td>
                        </tr>
                        <tr >
                           <td colspan=2>  <asp:CheckBox ID="inpisHasToPay" runat="server" TabIndex="8" 
                                   Text="" TextAlign="Right" /><asp:Label ID=lblchkisHasToPay runat=server CssClass="MapGrandfather"></asp:Label></td>
                         
                         <td dir=rtl align=right colspan=2 id=tdisDebt runat=server> 
                                 <asp:Label ID=lblisHasToPay runat=server 
                                  CssClass=MapFather>קיים חוב</asp:Label></td>
                        </tr>
                        <tr>
                           
                          <td dir=rtl style="" align=right><asp:CheckBox ID=inpisPermanent runat=server  
                                  Text="" TextAlign="Right" TabIndex=10 CssClass="NonVisible" />
                                    <asp:Label ID=lblchkisPermanent runat=server CssClass="NonVisible"></asp:Label>
                                    </td>
                            <td align=right ><asp:Label ID=lblisPermanent runat=server  CssClass=NonVisible>קבוע</asp:Label></td>
                         <td dir=rtl align=right> 
                                  <asp:CheckBox ID="inpisPrePay" runat="server" Text=""    TextAlign="Right"  CssClass="NonVisible"
                                      TabIndex=9  /> <asp:Label ID=lblchkisPrePay runat=server CssClass="NonVisible"></asp:Label>
                                      </td>
                            <td align=right ><asp:Label ID=lblisPrePay runat=server    CssClass=NonVisible>משלם מקדמה</asp:Label></td>
                        </tr>
                         <tr>
                           
                          <td dir=rtl style="" align=right>  <asp:CheckBox ID="inpisPDFPosibitly" 
                                  runat="server" Text=""    TabIndex=12  CssClass="NonVisible" />
                                         <asp:Label ID=lblchkisPDFPosibitly runat=server CssClass="NonVisible"></asp:Label>
                                         </td>
                            <td align=right dir=rtl>
                                <asp:Label ID=lblisPDFPosibitly runat=server   CssClass=NonVisible>הפקת PDF</asp:Label>
                            </td>
                            <td dir=rtl align=right> 
                                <asp:CheckBox ID="inpisNalan" runat="server" TabIndex="11" Text="" 
                                         TextAlign="Right"  CssClass="NonVisible"/> <asp:Label ID=lblchkisNalan runat=server CssClass="NonVisible"></asp:Label>
                            </td>
                            <td align=right ><asp:Label ID=lblisNalan runat=server CssClass=NonVisible>נל''ן</asp:Label></td>
                        </tr>
                        <tr>
                            <td align=right dir=rtl colspan=2><asp:LinkButton ID="lnkButtonMahozot" 
                                    runat="server" Text='ניהול הסכמים מיוחדים '  Width=100%  CssClass="lnkNewsHead"
                                    onclick="lnkButtonMahozot_Click"></asp:LinkButton>
                            </td>
                            <td align=right dir=rtl><asp:Label ID=inpAdditionalID runat=server CssClass=MapFather></asp:Label></td>
                            <td align=right dir=rtl><asp:Label ID=lblAdditionalID runat=server CssClass=MapFather>מזהה נוסף</asp:Label></td>                            
                        </tr>                        
                        </table>                                  
                    </td>
                </tr>
            </table>
                    </td>
                </tr>
                <tr>
            <td  style="height:180px" valign=top>
                <uc2:MorServicesRequester ID="MorServicesRequester1" runat="server" />
            </td>
        </tr>
</table>

<script>                          
    // Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    //Sys.Application.add_load(pageLoad);


    var DDE;
    function pageLoad() {
        DDE = $find('<%= sltPaymentType.ClientID %>');
        // DDE._dropWrapperHoverBehavior_onhover();
        if (DDE._dropDownControl) {
            $common.removeHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
        }
        DDE._dropDownControl$delegates = {
            click: Function.createDelegate(DDE, ShowMe),
            contextmenu: Function.createDelegate(DDE, DDE._dropDownControl_oncontextmenu)
        }
        $addHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
    }
                                                 
    function ShowMe() {
        DDE._wasClicked = true;
    }
    function doNothing() { }

                           
    function ViewPanel(panelID) {

        // alert(panelID);
        panelID.style.display = "inline";
        panelID.style.visible = "true";
    }

    function sltRequestedFileType_pageLoad() {
        //               $find('<%=sltPaymentType.ClientID %>').unhover = doNothing;
        //               $find('<%=sltPaymentType.ClientID %>')._dropWrapperHoverBehavior_onhover();

    }
</script>
<asp:HyperLink ID="lnkSubRequirementProps" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupProps" runat="server" 
                    Drag="true"
                   TargetControlID="lnkSubRequirementProps"
                   PopupControlID="pnlSubRequirementProps" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlSubRequirementProps" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlSubRequirementProps" runat="server"  CssClass="PopUp" Width=920px Height=600px>
  <table width=100% style="padding:10px;text-align:right" >
                <tr>
                <td>
             
             </td>
             </tr>
               <tr>
                        <td style="height:35px" valign="bottom" align=center>
                            <asp:Button ID="btnExit" runat="server" CssClass="btnClassRed" 
                                onclick="btnExit_Click" Text="יציאה" Width="120px" />
                        </td>
                    </tr>
              </table>
    </asp:Panel>
</ContentTemplate>
 </asp:UpdatePanel>   