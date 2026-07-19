<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequesterSubProp.ascx.cs" Inherits="Controls_RequesterSubProp" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<%@ Register src="RequesterAdditionalAddresses.ascx" tagname="RequesterAdditionalAddresses" tagprefix="uc1" %>
<%@ Register src="MorServicesRequester.ascx" tagname="MorServicesRequester" tagprefix="uc2" %>
<asp:UpdatePanel ID=pnlUpdate runat=server>
    <ContentTemplate>
    <table width=920px>
        <tr>

           <%-- <td dir=rtl style="text-align:right" valign="top">
                <table dir=ltr cellpadding=2>
                    <tr>    --%>                       
                    <td dir="rtl" style="width:50%" class=tdpanelClass  valign=top>
                        <table dir=ltr width="100%" cellpadding=2 cellspacing=0 border=0>
                        <tr>
                            <td class=MapGrandfather colspan="2" align="right">
                                <asp:Label ID=lblGeneralInfo runat=server>כללי</asp:Label>
                            </td>                            
                        </tr>
                        <tr>
                            <td dir=rtl style="" align=right>                                
                                <asp:Label ID=inpMosad runat=server CssClass=NewsHead>10000</asp:Label>                                
                                <asp:Label ID=inpMosadName runat=server CssClass=NewsHead></asp:Label>
                            </td>
                            <td align=right>
                                <asp:Label ID=lblMosad runat=server CssClass=MapFather>מוסד</asp:Label>
                            </td>
                        </tr>
                        <tr>                            
                            <td dir=rtl align=right> 
                                <asp:Label ID="inpRequesterCode" runat="server" CssClass=NewsHead>10000</asp:Label>
                                <asp:Label ID="inpRequesterName" runat="server" Width=175px TabIndex=2 CssClass=NewsHead></asp:Label>                                                     
                            </td>                                                
                            <td align=right >
                                <asp:Label ID=lblRequesterCode runat=server CssClass=MapFather >גורם מבקש</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td dir=rtl align=right> 
                                <asp:Label ID=inpRequesterSubCode runat=server CssClass=MapFather style="display:none"></asp:Label>
                                <asp:TextBox ID="inpRequesterSubName" runat="server" Width=175px TabIndex=2 CssClass=InputTextClass></asp:TextBox> 
                            </td>                    
                            <td align=right>
                                <asp:Label ID=lblRequesterSubName runat=server CssClass=MapFather>שם</asp:Label>
                            </td>                                                        
                            <!--td dir=rtl  align=right> 
                                <asp:Label ID="lblSubRequesterCode" runat="server" CssClass=NewsHead>10000</asp:Label>
                            </!--td-->                                                                                    
                        </tr>
                        <tr>                                                                
                            <td dir=rtl align=right> 
                                <asp:TextBox ID="inpContactPersonName" runat="server" Width=175px TabIndex=4 CssClass=InputTextClass style="display:none"></asp:TextBox> 
                            </td>
                            <td align=right>
                                <asp:Label ID=lblContactPersonName runat=server  CssClass=MapFather style="display:none">איש קשר</asp:Label>
                            </td>
                        </tr>                        
                       </table>
                    </td>
            <td dir="rtl" width="50%" class=tdpanelClass valign=top align="right">
                <table dir="ltr" width="100%" cellpadding=2 cellspacing=0 border=0 >
                    <tr>
                        <td class=MapGrandfather colspan="2" align="right">
                            <asp:Label ID=lblAddressInfo runat=server>כתובת</asp:Label>
                        </td>                                                
                    </tr>
                    <tr>
                        <td dir=rtl align=right> 
                            <asp:TextBox ID="inpCity" runat="server" Width=180px TabIndex=13></asp:TextBox>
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
                        <td dir=rtl align=right style="width:50px;"><asp:Label ID=lblCity runat=server CssClass=MapFather>עיר</asp:Label></td>
                    </tr>
                    <tr>
                        <td dir=rtl  align=right> <asp:TextBox ID="inpStreet" runat="server" Width=180px 
                            TabIndex=14></asp:TextBox>      
                        </td>
                        <td align=right ><asp:Label ID=lblStreet runat=server CssClass=MapFather>רחוב</asp:Label></td>
                    </tr>
                    <tr>                        
                        <td dir=rtl  align=right> 
                            <asp:TextBox ID="inpHouse" runat="server" Width=60px TabIndex=15></asp:TextBox> </td>
                        <td align=right ><asp:Label ID=lblHouse runat=server CssClass=MapFather>בית</asp:Label></td>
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
                        <td dir=rtl align=right Width="50px"><asp:Label ID=lblTaDoar runat=server 
                            CssClass=MapFather>ת. דואר</asp:Label>
                        </td>
                    </tr>

                    <tr>
                        <td dir=rtl  align=right><asp:TextBox ID="inpPhone1" runat="server" Width=80px 
                            TabIndex=19></asp:TextBox>
                            <asp:DropDownList ID=inpArea1 runat=server Width=50px TabIndex=18></asp:DropDownList>
                            <asp:Label ID=lblArea1 runat=server CssClass=MapFather style="display:none"></asp:Label>  
                        </td>
                        <td dir=rtl width="50px" align=right>
                            <asp:Label ID=lblPhone1 runat=server CssClass=MapFather>טלפון</asp:Label>
                        </td>
                    </tr>
                        <tr>
                        <td dir=rtl  align=right><asp:TextBox ID="inpPhone2" runat="server" Width=80px 
                            TabIndex=21></asp:TextBox>
                            <asp:DropDownList ID=inpArea2 runat=server Width=50px TabIndex=20></asp:DropDownList>
                            <asp:Label ID=lblArea2 runat=server CssClass=MapFather style="display:none"></asp:Label> 
                        </td>
                        <td dir=rtl width="55px" align=right >
                            <asp:Label ID=lblPhone2 runat=server CssClass=MapFather>טלפון</asp:Label>
                        </td>
                    </tr>
                        <tr>
                        <td dir=rtl  align=right> <asp:TextBox ID="inpFax" runat="server" Width=80px 
                                TabIndex=23></asp:TextBox>
                            <asp:DropDownList ID=inpFaxArea runat=server Width=50px TabIndex=22></asp:DropDownList>
                            <asp:Label ID=lblFaxArea runat=server CssClassClass=MapFather style="display:none"></asp:Label> 
                        </td>
                        <td dir=rtl width="55px" align=right >
                            <asp:Label ID=lblFax runat=server CssClass=MapFather>פקס</asp:Label>
                        </td>
                    </tr>
                    <tr>                                            
                        <td dir=rtl  align=right>                                                                                                                                                                                                 
                            <asp:TextBox ID="inpMail" runat="server" Width=160px TabIndex=24></asp:TextBox>&nbsp;
                                                
                            </td>
                        <td dir=rtl width="95px" align=right >
                            <asp:Label ID=lblMail runat=server CssClass=MapFather>ד. אלקטרוני</asp:Label>
                        </td>
                    </tr>                                    
                </table>    
            </td>

                    </tr>
                </table>
            </td>
        </tr>
    </ContentTemplate>
 </asp:UpdatePanel>   