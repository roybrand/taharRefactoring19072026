<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestReasonsManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_RequestReasonsManage"  MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול סיבות לבקשות</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0>
            
                <tr>
                <td align="right" style="width:50px"><asp:Label ID=lblReasonName runat=server CssClass="newsIn">סיבה</asp:Label></td>
                    <td  style="width:150px" align="right">
                        <asp:TextBox ID="txtReasonName" 
                            runat="server" Width="98%" CssClass=InputTextClass></asp:TextBox></td>
                 <td align="left" style="width:90px"><asp:Label ID=lblReasonLetter runat=server CssClass="newsIn">תאור למכתבים</asp:Label></td>
                    <td  style="width:160px" align="right">
                        <asp:TextBox ID="txtReasonLetter" 
                            runat="server" Width="98%" CssClass=InputTextClass></asp:TextBox></td>
                      <td align="left" style="width:90px"><asp:Label ID=lblRequestStatus runat=server CssClass="newsIn">משנה לסטטוס</asp:Label></td>
                    <td  style="width:180px" align="right" dir=rtl>
                        <asp:DropDownList ID="sltRequestStatus" 
                            runat="server" Width="98%" CssClass=InputTextClass></asp:DropDownList></td>
                            <td>
                                <asp:CheckBox ID="chkisManual" runat="server" Checked="True" Text="עדכון ידני" CssClass="newsIn"/>
                    </td>
                   <td style="width:40px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=4><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=8 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            AllowSorting="True" onsorting="grdResult_Sorting" DataKeyNames="ReasonCode, RequestStatus,isManual">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה"  EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:TemplateField  HeaderText="סיבה" >
									<HeaderStyle ForeColor="White" Width="25%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="25%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("ReasonDesc") %>' ID="lblName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("ReasonDesc") %>' ID="txtName" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
                                <asp:TemplateField  HeaderText="תאור למכתבים" >
									<HeaderStyle ForeColor="White" Width="30%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="30%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("ReasonDescLetter") %>' ID="lblNameLetter">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='<%# Bind("ReasonDescLetter") %>' ID="txtNameLetter" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								  <asp:TemplateField  HeaderText="משנה לסטטוס" >
									<HeaderStyle ForeColor="White" Width="25%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="25%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("StatusDesc") %>' ID="lblStatus">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
                                    <span dir=rtl>
                                    	<asp:DropDownList MaxLength=150 Width=95% runat="server"  ID="sltStatus" CssClass="MapFatherHeb" >
										</asp:DropDownList>
                                    </span>
									
									</EditItemTemplate>
								</asp:TemplateField>
							  <asp:TemplateField  HeaderText="עדכון ידני" >
									<HeaderStyle ForeColor="White" Width="5%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="5%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='' ID="lblisManual">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:CheckBox ID="chkisManual" runat="server" Checked="True" Text="" />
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
