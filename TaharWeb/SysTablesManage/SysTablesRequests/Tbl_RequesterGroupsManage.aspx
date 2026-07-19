<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Tbl_RequesterGroupsManage.aspx.cs" Inherits="SysTablesManage_SysTablesRequests_Tbl_RequesterGroupsManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugDeliveryPageHeader runat=server>ניהול קבוצות של גורם מבקש</asp:Label></td>
    </tr>
    <tr>
        <td style="width:53%" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=3 style="height:20px" valign=top >רשימת קבוצות</th>
                </tr>
                <tr>
                <td align="right"><asp:Label ID=lbGroupDesc runat=server CssClass="newsIn">שם קבוצה</asp:Label></td>
                    <td  style="width:190px" align="right"><asp:TextBox ID="txtGroupDesc" 
                            runat="server" Width="95%" CssClass=InputTextClass></asp:TextBox></td>
                     <td  style="width:150px" align="right"><asp:DropDownList ID=lstSuperGroups runat=server Width=95% Height=19px></asp:DropDownList></td>
                   <td style="width:30px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=4 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="13"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            DataKeyNames="RequesterGroup,RequseterSuperGroup" AllowSorting="True" 
                            onsorting="grdResult_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="RequesterGroup"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="RequesterGroup">
									<HeaderStyle ForeColor="#FFFFFF" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="שם קבוצה" SortExpression="GroupDesc">
									<HeaderStyle ForeColor="White" Width="40%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="40%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("GroupDesc") %>' ID="lblPanelName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("GroupDesc") %>' ID="txtGroupName" CssClass="mapfatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  
								
							    <asp:TemplateField  HeaderText="שם קבוצה על" SortExpression="SuperGroupDesc">
							    <ItemStyle HorizontalAlign="Right" CssClass="MapFather"></ItemStyle>
							    <HeaderStyle ForeColor="White" Width="30%"></HeaderStyle>
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="sltSuperGroups" runat="server" Width=95%></asp:DropDownList>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%# Bind("SuperGroupDesc") %>' ID="lblSuperGroupDesc"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
								
							  
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                    </td>
                </tr>
                 
            </table>
        </td>
        <td  align=center>
        
        </td>
        <td style="width:45%" valign=top>
             <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=3 style="height:20px" valign=top >רשימת קבוצות על</th>
                </tr>
                <tr>
                <td align="right"><asp:Label ID=lblSuperGroupDesc runat=server CssClass="newsIn">שם קבוצה</asp:Label></td>
                    <td  style="width:250px" align="right">
                        <asp:TextBox ID="txtSuperGroupsDesc" 
                            runat="server" Width="99%" CssClass=InputTextClass Wrap="False"></asp:TextBox></td>
                   <td style="width:50px">
                       <asp:ImageButton ID=btnAddSuperGroup runat=server 
                            onclick="btnAddSuperGroup_Click" ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblSuperGroupError" runat=server 
                            CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=3 style="height:180px;" valign=top>
                    
                        <asp:GridView id="grdSuperGroups" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="9"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdSuperGroups_PageIndexChanging" 
                            onrowcancelingedit="grdSuperGroups_RowCancelingEdit" 
                            onrowediting="grdSuperGroups_RowEditing" 
                            onrowupdating="grdSuperGroups_RowUpdating" DataKeyNames="SuperGroup" 
                            onselectedindexchanging="grdSuperGroups_SelectedIndexChanging" 
                            AllowSorting="True" onsorting="grdSuperGroups_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="SuperGroup"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="SuperGroup">
									<HeaderStyle ForeColor="#FFFFFF" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור פעילות" SortExpression="GroupDesc">
									<HeaderStyle ForeColor="White" Width="50%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="50%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("GroupDesc") %>' ID="lblSuperGroupName" >
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("GroupDesc") %>' ID="txtSuperGroupName" CssClass="mapfatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  
								
							    <asp:CommandField SelectText="הצג קבוצות" ShowSelectButton="True" 
                                    ItemStyle-CssClass="MapSun" ItemStyle-Width=22%>
								
							  
								
							        <ItemStyle CssClass="MapSun" Width="22%" />
                                </asp:CommandField>
								
							  
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
							<SelectedRowStyle BackColor="#003399" ForeColor="white" />
						</asp:GridView>
                    </td>
                </tr>
                 <tr>
                 <td colspan=3>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblSuperGroups>
                        <tr>
                           <td style="height:20px;" ><asp:Label ID="lblRequesterGroupsToSuper" runat=server CssClass="MapGrandfather">קבוצות משויכות ל </asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top>
                                <asp:ListBox ID=lstRequesterGroupsToSuper runat=server Width=100% 
                                    DataTextField="GroupDesc" DataValueField="RequesterGroup" Rows="6" 
                                    CssClass="comboHeb"></asp:ListBox></td> 
                        </tr>
                    </table>
                 </td>
                    
                </tr>
            </table>
            </td>
    </tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>

