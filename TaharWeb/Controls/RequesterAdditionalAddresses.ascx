<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequesterAdditionalAddresses.ascx.cs" Inherits="Controls_RequesterAdditionalAddresses" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<asp:UpdatePanel ID=pnlUpdateControl runat=server>
                                                 <ContentTemplate>
        <table width=780px border=0>
         <tr>
            <td dir=rtl style="text-align:right">
                    <table width=780px dir=ltr cellpadding=2 >
                        <tr>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblAddressInfo runat=server>פרטי כתובת</asp:Label></td>
                            <td></td>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblGeneralInfo runat=server>רשימת תתי מבקשים</asp:Label></td>
                        </tr>
                        <tr>
                           
                        <td style="width:230px;height:300px" class=tdpanelClass valign=top>
                         <table width=210px cellpadding=2 cellspacing=0 border=0 >
                          <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpAddRequesterName" runat="server" Width=140px TabIndex=2></asp:TextBox>      </td>
                            <td align=right ><asp:Label ID=lblAddRequesterName runat=server CssClass=MapFather ForeColor=Black>שם </asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpAddContactPersonName" runat="server" Width=140px TabIndex=3></asp:TextBox> </td>
                            <td align=right ><asp:Label ID=lblAddContactPersonName runat=server     CssClass=MapFather>איש קשר</asp:Label></td>
                          </tr>
                                    <tr>
                                      <td dir=rtl style="width:140px" align=right> <asp:TextBox ID="inpCity" runat="server" Width=140px TabIndex=1></asp:TextBox>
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
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpStreet" runat="server" Width=140px TabIndex=2></asp:TextBox>      </td>
                            <td align=right ><asp:Label ID=lblStreet runat=server CssClass=MapFather>כתובת</asp:Label></td>
                          </tr>
                          
                          <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpZIP" runat="server" Width=60px TabIndex=4></asp:TextBox> </td>
                            <td align=right ><asp:Label ID=lblZIP runat=server 
                                  CssClass=MapFather>מיקוד</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpTaDoar" runat="server" Width=60px TabIndex=5></asp:TextBox>  </td>
                            <td align=right ><asp:Label ID=lblTaDoar runat=server 
                                  CssClass=MapFather>ת. דואר</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpPhone1" runat="server" Width=80px TabIndex=6></asp:TextBox>
                                        <asp:DropDownList ID=inpArea1 runat=server Width=50px TabIndex=7></asp:DropDownList> <asp:Label ID=lblArea1 runat=server 
                                  CssClass=MapFather style="display:none"></asp:Label>  </td>
                            <td align=right ><asp:Label ID=lblPhone1 runat=server   CssClass=MapFather ForeColor=Red>טלפון</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right><asp:TextBox ID="inpPhone2" runat="server" Width=80px TabIndex=8></asp:TextBox>
                                        <asp:DropDownList ID=inpArea2 runat=server Width=50px TabIndex=9></asp:DropDownList>
                                        <asp:Label ID=lblArea2 runat=server CssClass=MapFather style="display:none"></asp:Label> 
                                         </td>
                            <td align=right ><asp:Label ID=lblPhone2 runat=server CssClass=MapFather>טלפון</asp:Label></td>
                          </tr>
                           <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpFax" runat="server" Width=80px TabIndex=10></asp:TextBox>
                                        <asp:DropDownList ID=inpFaxArea runat=server Width=50px TabIndex=11></asp:DropDownList>
                                          <asp:Label ID=lblFaxArea runat=server CssClassClass=MapFather style="display:none"></asp:Label> 
                                         </td>
                            <td align=right ><asp:Label ID=lblFax runat=server CssClass=MapFather>פקס</asp:Label></td>
                          </tr>
                          <tr>
                                      <td dir=rtl  align=right> <asp:TextBox ID="inpMail" runat="server" Width=140px 
                                              TabIndex=12></asp:TextBox></td>
                            <td align=right ><asp:Label ID=lblMail runat=server CssClass=MapFather>ד. אלקטרוני</asp:Label></td>
                          </tr>
                            <tr>
                           <td  align=left style="padding-top:5px">
                            <asp:Button runat=server id=btnExit Text="בטל שינוי" Width=80px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="11" /></td>
                        <td  align=right style="padding-top:5px">
                        <asp:Button 
                                   runat=server id=btnAddUpdate Text="הוספה" Width=70px 
                            CssClass=btnClassGreen TabIndex="12" onclick="btnAddUpdate_Click"  />
                           </td>
                            </tr>
                          </table>
                        
                        </td>
                         <td style="width:10px"></td>
                         <td style="width:540px" class=tdpanelClass  valign=top dir=rtl>
                              <asp:GridView ID="grdRows" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                 Height="20px" 
                HorizontalAlign="Center" Width="520px"    DataKeyNames="RowID,RequesterRowID,AdditionalName,ContactName,Address,CityCode,ZipCode,PhoneArea1,Phone1,PhoneArea2,Phone2,FaxArea,Fax,EMail,TaDoar" 
                                  onpageindexchanging="grdRows_PageIndexChanging" 
                                  onselectedindexchanged="grdRows_SelectedIndexChanged"  >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   
                     <asp:BoundField DataField="AdditionalName" HeaderText="שם"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Height=20px  Width=120px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ContactName" HeaderText="איש קשר" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullPhone1" HeaderText="טלפון" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="ד. אלקטרוני">
                         <ItemTemplate>
                             <asp:HyperLink ID="lnkmail" runat="server" NavigateUrl='mailto:<%# Eval("Email") %>' 
                                 Text='<%# Eval("Email") %>'></asp:HyperLink>
                         </ItemTemplate>
                         <HeaderStyle HorizontalAlign="Right" />
                         <ItemStyle HorizontalAlign="Left"  Width=120px/>
                     </asp:TemplateField>
                                    
                  
                     <asp:TemplateField ShowHeader="False" >
                         <ItemTemplate >
                             <asp:LinkButton ID="lnkSelect" runat="server" CausesValidation="False" ForeColor=Salmon
                                 CommandName="Select" Text="פרטים"></asp:LinkButton>
                         </ItemTemplate>
                     </asp:TemplateField>
                                    
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <SelectedRowStyle BackColor="#003399" ForeColor="white" />
            </asp:GridView>
                                
                            </td>
                            
                        </tr>
                        
                                               
                                </table>
                            </td>
                        </tr>
                     
                       
                        </table>
       </ContentTemplate>
                                                </asp:UpdatePanel>