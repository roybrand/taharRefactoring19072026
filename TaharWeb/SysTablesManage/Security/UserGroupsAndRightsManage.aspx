<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserGroupsAndRightsManage.aspx.cs" Inherits="SysTablesManage_Security_UserGroupsAndRightsManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblRightsPageHeader runat=server>ניהול הרשאות וקבוצות משתמשים</asp:Label></td>
    </tr>
    <tr>
        <td style="width:47%" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=5 style="height:20px" valign=top >
                        רשימת הרשאות מערכת </th>
                </tr>
                <tr>
                 <td align="right"><asp:Label ID=lblRightCode runat=server CssClass="newsIn">קוד</asp:Label></td>
                    <td  style="width:130px" align="right">
                        <asp:TextBox ID="txtRightCode" 
                            runat="server" Width="99%" CssClass=InputTextClass MaxLength="50"></asp:TextBox></td>
                <td align="right"><asp:Label ID=lblRightDesc runat=server CssClass="newsIn">תאור</asp:Label></td>
                    <td  style="width:130px" align="right">
                        <asp:TextBox ID="txtRightDesc" 
                            runat="server" Width="99%" CssClass=InputTextClass MaxLength="50"></asp:TextBox></td>
                   <td style="width:30px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=5 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="6"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            DataKeyNames="RightCode,RightDesc" AllowSorting="True" 
                            onsorting="grdResult_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="RightCode"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="RightCode">
									<HeaderStyle ForeColor="#FFFFFF" Width="40%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור הרשאה" SortExpression="RightDesc">
									<HeaderStyle ForeColor="White" Width="45%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="45%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("RightDesc") %>' ID="lblRightName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("RightDesc") %>' ID="txtRightName" CssClass="mapfatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                    </td>
                </tr>
                 <tr>
                 <td colspan=5>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblRightsList>
                        <tr>
                           <td style="height:20px;" ><asp:Label ID="lblChooseRights" runat=server CssClass="MapGrandfather">בחר ושייך הרשאות לקבוצה הנבחרת</asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstRights runat=server Width=100% 
                                    DataTextField="RightDesc" DataValueField="RightCode" Rows="6" 
                                    SelectionMode="Multiple" CssClass="comboHeb"></asp:ListBox></td> 
                        </tr>
                    </table>
                 </td>
                    
                </tr>
            </table>
        </td>
        <td style="padding-top:260px" align=center>
        <div id=divButtons runat=server>
        <asp:Button CssClass="btnClass" runat=server ID=btnAddAll Width=40px Text=">>" 
                ToolTip="שיוך כל ההרשאות לקבוצה" onclick="btnAddAll_Click"/>
        <br />
        <asp:Button CssClass="btnClass" runat=server ID=btnAddChoosen Width=40px Text=">" 
                ToolTip="שיוך הרשאות נבחרות לקבוצה" onclick="btnAddChoosen_Click"/>
                <br />
               
        <asp:Button CssClass="btnClass" runat=server ID=btnRemoveChoosen Width=40px 
                Text="<" ToolTip="הסרת הרשאות נבחרות מקבוצה" 
                onclick="btnRemoveChoosen_Click"/>
        <br />
         <asp:Button CssClass="btnClass" runat=server ID=btnRemoveAll Width=40px Text="<<" 
                ToolTip="הסרת כל ההרשאות מקבולה" onclick="btnRemoveAll_Click"/>

        </div>
        </td>
        <td style="width:47%" valign=top>
             <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=5 style="height:20px" valign=top >
                        רשימת קבוצות&nbsp; משתמשים</th>
                </tr>
                <tr>
                 <td align="right"><asp:Label ID=lblGroupType runat=server CssClass="newsIn">קוד</asp:Label></td>
                    <td  style="width:50px" align="right">
                        <asp:TextBox ID="txtGroupType" 
                            runat="server" Width="99%" CssClass=InputTextClass Wrap="False" 
                            MaxLength="3"></asp:TextBox></td>
                <td align="right"><asp:Label ID=lblGroupDesc runat=server CssClass="newsIn">תאור</asp:Label></td>
                    <td  style="width:180px" align="right">
                        <asp:TextBox ID="txtGroupDesc" 
                            runat="server" Width="99%" CssClass=InputTextClass Wrap="False" 
                            MaxLength="50"></asp:TextBox></td>
                   <td style="width:50px"><asp:ImageButton ID=btnAddGroup runat=server 
                            onclick="btnAddActivity_Click" ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblPermissionError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=5 style="height:180px;" valign=top>
                    
                        <asp:GridView id="grdGroups" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="8"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                             DataKeyNames="PermissionType,PermissionDesc" 
                            AllowSorting="True" onpageindexchanging="grdGroups_PageIndexChanging" 
                            onrowcancelingedit="grdGroups_RowCancelingEdit" 
                            onrowediting="grdGroups_RowEditing" onrowupdating="grdGroups_RowUpdating" 
                            onselectedindexchanging="grdGroups_SelectedIndexChanging" 
                            onsorting="grdGroups_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="PermissionType"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="PermissionType">
									<HeaderStyle ForeColor="#FFFFFF" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור קבוצה" SortExpression="PermissionDesc">
									<HeaderStyle ForeColor="White" Width="50%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="50%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("PermissionDesc") %>' ID="lblPermissionDesc" >
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("PermissionDesc") %>' ID="txtPermissionDesc" CssClass="mapfatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  
								
							    <asp:CommandField SelectText="הצג הרשאות" ShowSelectButton="True" 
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
                 <td colspan=5>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblRightsToGroups>
                        <tr>
                           <td style="height:20px;" ><asp:Label ID="lblRightsToGroups" runat=server CssClass="MapGrandfather">הרשאות משויכות ל  </asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstRightsToGroups runat=server Width=100% 
                                    DataTextField="RightDesc" DataValueField="RightCode" Rows="6" 
                                    SelectionMode="Multiple" CssClass="comboHeb"></asp:ListBox></td> 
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
