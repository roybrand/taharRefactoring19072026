<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UnitsMailsManagment.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_UnitsMailsManagment" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול ד. אלקטרוני ליחידות</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=90% cellpadding=0 cellspacing=0>
                <tr>
                                             <td style="width:64px"><asp:Label ID=lblClinic runat=server CssClass=MapFather>יחידה/רופא</asp:Label></td>
                                <td dir=rtl  align="right"><asp:TextBox ID=inpClinic runat=server 
                                        CssClass=InputTextClass Width=300px  TabIndex=13></asp:TextBox>
                               <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/ClinicsAutoComplite.asmx" 
                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpClinic"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel">
                                        
                            </asp:AutoCompleteExtender>
                            <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White/>
                            
                                </td>
                                     <td style="width:64px"><asp:Label ID=lblUpdateType runat=server CssClass=MapFather>סוג עדכון</asp:Label></td>
                                <td dir=rtl  align="right">
                                <asp:DropDownList ID=sltUpdateType runat=server Width=100px>
                                 <asp:ListItem Value="0" Text="הכל"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="אוטמטי"></asp:ListItem>
                                     <asp:ListItem Value="2" Text="ידני"></asp:ListItem>
                                </asp:DropDownList>
                                </td>
                                <td style="width:100px">
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                        onclick="btnSearch_Click" TabIndex="15" Text="הצג יחידות" Width="96%" />
                                             </td>
                                <td style="width:100px">
                                    <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                        onclick="btnClear_Click" TabIndex="16" Text="נקה תחום" Width="96%" />
                                             </td>
                                </tr>
                <tr>
                    <td style="height:20px;" colspan=6><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                 <tr>
                    <td style="height:20px;" colspan=6 align=right><asp:Label ID="lblComment" runat=server CssClass="MapFatherRed">**יחידות עודכנו ידנית דרך המערכת</asp:Label></td>
                </tr>
                <tr>
                    <td colspan=6 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            AllowSorting="True" onsorting="grdResult_Sorting" DataKeyNames="UnitCode,FAxPrefix,Updateuser,PhonePrefix1,PhonePrefix2">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>								
								<asp:CommandField CancelText="יציאה"  EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								 <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה" ReadOnly=true
                              SortExpression="UnitCode" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=12%/>
                                        </asp:BoundField >
                                         <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה"  ReadOnly=true
                              SortExpression="UnitDesc" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=18% />
                                        </asp:BoundField >
								<asp:TemplateField  HeaderText="ד. אלקטרוני" SortExpression="Email">
									<HeaderStyle ForeColor="White" Width="20%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="20%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("Email") %>' ID="lblEmail">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=50 Width=95% runat="server" Text='<%# Bind("Email") %>' ID="txtEmail" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  <asp:TemplateField  HeaderText="איש קשר"  SortExpression="ContactPerson" >
									<HeaderStyle ForeColor="White" Width="13%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="13%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("ContactPerson") %>' ID="lblContactName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=50 Width=94% runat="server" Text='<%# Bind("ContactPerson") %>' ID="txtContactName" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
                                 <asp:TemplateField  HeaderText="פקס"  SortExpression="FullFaxNumber" >
									<HeaderStyle ForeColor="White" Width="12%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="12%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("FAx") %>' ID="lblFax"></asp:Label> - <asp:Label runat="server" Text='<%# Bind("FAxPrefix") %>' ID="lblInterFax"></asp:Label>										
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=7 Width=80px runat="server" Text='<%# Bind("Fax") %>' ID="txtInterFax" CssClass="MapFatherHeb" >
										</asp:TextBox>&nbsp;<asp:DropDownList ID="sltFaxPrefix" runat="server" Width="60px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode"></asp:DropDownList>
									</EditItemTemplate>
								</asp:TemplateField>

                                <asp:TemplateField  HeaderText="טלפון 1"  SortExpression="FullPhone1Number" >
									<HeaderStyle ForeColor="White" Width="12%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="12%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("Phone1") %>' ID="lblPhone1"></asp:Label> - <asp:Label runat="server" Text='<%# Bind("PhonePrefix1") %>' ID="lblPhonePrefix1"></asp:Label>										
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=7 Width=80px runat="server" Text='<%# Bind("Phone1") %>' ID="txtPhone1" CssClass="MapFatherHeb" >
										</asp:TextBox>&nbsp;<asp:DropDownList ID="sltPhonePrefix1" runat="server" Width="60px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode"></asp:DropDownList>
									</EditItemTemplate>
								</asp:TemplateField>                                								
                                
                                <asp:TemplateField  HeaderText="טלפון 2"  SortExpression="FullPhone2Number" >
									<HeaderStyle ForeColor="White" Width="12%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="12%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("Phone2") %>' ID="lblPhone2"></asp:Label> - <asp:Label runat="server" Text='<%# Bind("PhonePrefix2") %>' ID="lblPhonePrefix2"></asp:Label>										
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=7 Width=80px runat="server" Text='<%# Bind("Phone2") %>' ID="txtPhone2" CssClass="MapFatherHeb" >
										</asp:TextBox>&nbsp;<asp:DropDownList ID="sltPhonePrefix2" runat="server" Width="60px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode"></asp:DropDownList>
									</EditItemTemplate>
								</asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                    </td>
                </tr>
                
            </table>
        </td>
       
    </tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>
