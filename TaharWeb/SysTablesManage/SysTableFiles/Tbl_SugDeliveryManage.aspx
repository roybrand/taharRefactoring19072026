<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Tbl_SugDeliveryManage.aspx.cs" Inherits="SysTablesManage_SysTableFiles_Tbl_SugDeliveryManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugDeliveryPageHeader runat=server>ניהול צורות משלוח וסוגי פעילויות</asp:Label></td>
    </tr>
    <tr>
        <td style="width:45%" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=3 style="height:20px" valign=top >רשימת צורות משלוח</th>
                </tr>
                <tr>
                <td align="right"><asp:Label ID=lblDEliveryDesc runat=server CssClass="newsIn">תאור</asp:Label></td>
                    <td  style="width:250px" align="right"><asp:TextBox ID="txtDEliveryDesc" 
                            runat="server" Width="99%" CssClass=InputTextClass></asp:TextBox></td>
                   <td style="width:50px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=3 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="6"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            DataKeyField="DeliveryType" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            DataKeyNames="DeliveryType" AllowSorting="True" 
                            onsorting="grdResult_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="DeliveryType"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="DeliveryType">
									<HeaderStyle ForeColor="#FFFFFF" Width="15%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור צורת משלוח" SortExpression="DeliveryDesc">
									<HeaderStyle ForeColor="White" Width="65%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="65%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("DeliveryDesc") %>' ID="lblPanelName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("DeliveryDesc") %>' ID="txtDeliveryName" CssClass="mapfatherHeb" >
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
                 <td colspan=3>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblDeliveryList>
                        <tr>
                           <td style="height:20px;" ><asp:Label ID="lblChooseDelivery" runat=server CssClass="MapGrandfather">בחר ושייך צורות משלוח לפעילות הנבחרת</asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstDeliveryTypes runat=server Width=100% 
                                    DataTextField="DeliveryDesc" DataValueField="DeliveryType" Rows="6" 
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
                ToolTip="שיוך כל המשלוחים לפעילות" onclick="btnAddAll_Click"/>
        <br />
        <asp:Button CssClass="btnClass" runat=server ID=btnAddChoosen Width=40px Text=">" 
                ToolTip="שיוך המשלוחים נבחרים לפעילות" onclick="btnAddChoosen_Click"/>
                <br />
               
        <asp:Button CssClass="btnClass" runat=server ID=btnRemoveChoosen Width=40px 
                Text="<" ToolTip="מסיר המשלוחים נבחרים מפעילות" 
                onclick="btnRemoveChoosen_Click"/>
        <br />
         <asp:Button CssClass="btnClass" runat=server ID=btnRemoveAll Width=40px Text="<<" 
                ToolTip="מסיר כל המשלוחים מפעילות" onclick="btnRemoveAll_Click"/>

        </div>
        </td>
        <td style="width:45%" valign=top>
             <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <th class="MapGrandfather" align=center colspan=3 style="height:20px" valign=top >רשימת סוגי פעילויות</th>
                </tr>
                <tr>
                <td align="right"><asp:Label ID=lblActivityDesc runat=server CssClass="newsIn">תאור</asp:Label></td>
                    <td  style="width:250px" align="right">
                        <asp:TextBox ID="txtActivityDesc" 
                            runat="server" Width="99%" CssClass=InputTextClass Wrap="False"></asp:TextBox></td>
                   <td style="width:50px"><asp:ImageButton ID=btnAddActivity runat=server 
                            onclick="btnAddActivity_Click" ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblActivityError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=3 style="height:180px;" valign=top>
                    
                        <asp:GridView id="grdActivities" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="8"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            DataKeyField="ActivityCode" 
                            onpageindexchanging="grdActivities_PageIndexChanging" 
                            onrowcancelingedit="grdActivities_RowCancelingEdit" 
                            onrowediting="grdActivities_RowEditing" 
                            onrowupdating="grdActivities_RowUpdating" DataKeyNames="ActivityCode" 
                            onselectedindexchanging="grdActivities_SelectedIndexChanging" 
                            AllowSorting="True" onsorting="grdActivities_Sorting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField DataField="ActivityCode"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="ActivityCode">
									<HeaderStyle ForeColor="#FFFFFF" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור פעילות" SortExpression="ActivityDesc">
									<HeaderStyle ForeColor="White" Width="50%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="50%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("ActivityDesc") %>' ID="lblActivityName" >
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("ActivityDesc") %>' ID="txtActivityName" CssClass="mapfatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  
								
							    <asp:CommandField SelectText="הצג משלוחים" ShowSelectButton="True" 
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
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblDEliveryToActivities>
                        <tr>
                           <td style="height:20px;" ><asp:Label ID="lblDEliveryToActivities" runat=server CssClass="MapGrandfather">צורות משלוח משויכות ל </asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstDEliveryToActivities runat=server Width=100% 
                                    DataTextField="DeliveryDesc" DataValueField="DeliveryType" Rows="6" 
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
