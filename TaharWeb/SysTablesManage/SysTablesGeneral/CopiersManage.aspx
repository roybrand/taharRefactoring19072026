<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CopiersManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_CopiersManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול צלמים למוסד</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=50% cellpadding=0 cellspacing=0>
            
                <tr>
                <td align="right" style="width:70px"><asp:Label ID=lblCopierName runat=server CssClass="newsIn">שם צלם</asp:Label></td>
                    <td  style="width:200px" align="right">
                        <asp:TextBox ID="txtCopiername" 
                            runat="server" Width="98%" CssClass=InputTextClass></asp:TextBox></td>
                            <td>
                                <asp:CheckBox ID="chkisActive" runat="server" Checked="True" Text="פעיל" />
                    </td>
                   <td style="width:50px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=4><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=4 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            AllowSorting="True" onsorting="grdResult_Sorting" DataKeyNames="CopierCode, isActive">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה"  EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:TemplateField  HeaderText="תאור" >
									<HeaderStyle ForeColor="White" Width="55%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="55%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("CopierName") %>' ID="lblName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("CopierName") %>' ID="txtName" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								
							  <asp:TemplateField  HeaderText="פעיל" >
									<HeaderStyle ForeColor="White" Width="25%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="25%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='' ID="lblisActive">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:CheckBox ID="chkisActive" runat="server" Checked="True" Text="" />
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
