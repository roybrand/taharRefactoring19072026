<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MorServicesManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_MorServicesManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <script language=javascript src="../../JSFunctions/SysTablesManage.js"></script>
     <script src="../../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
      <table style="width:750px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול הסכמים מיוחדים </asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=95% cellpadding=0 cellspacing=0>
                <tr>
                    <td align=right>
                        <table width=50%>
                             <tr>
                            
                <td align="left" style="width:70px"><asp:Label ID=lblCopierName runat=server CssClass="newsIn">שם שרות</asp:Label></td>
                    <td  style="width:130px" align="right">
                        <asp:TextBox ID="txtServiceName" 
                            runat="server" Width="97%" CssClass=InputTextClass></asp:TextBox></td>
                          
                   
                   <td style="width:40px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                
                        </table>
                    </td>
                </tr>
              <tr>
                    <td style="height:20px;" ><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr> 
                <tr>
                    <td  style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            AllowSorting="True" onsorting="grdResult_Sorting" DataKeyNames="ServiceCode,ServiceName,isActive,hasHistory">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה"  EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								
								
								<asp:TemplateField  HeaderText="שם שירות" >
									<HeaderStyle ForeColor="White" Width="40%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("ServiceName") %>' ID="lblName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox Width=95% runat="server" Text='<%# Bind("ServiceName") %>' ID="txtName" CssClass="MapFatherHeb" MaxLength=30 >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
                                
                                <asp:TemplateField  HeaderText="סטטוס" >
									<ItemTemplate>
                                        <asp:Label ID="lblisActive" runat="server" Text='<%# Bind("isActiveDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:CheckBox ID="chkisActive" runat="server"  ></asp:CheckBox>
                                    </EditItemTemplate>
									<HeaderStyle ForeColor="White"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" CssClass="MapFather" Width="20%"></ItemStyle>
								</asp:TemplateField>
                               
								 <asp:TemplateField HeaderText="היסטוריה">
                                                                       <ItemTemplate>
                                                                         <asp:LinkButton ID="lnkButton" runat="server" Text='הצג היסטוריה' onclick="lnkButton_Click" Width=100%></asp:LinkButton>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="20%" />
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
  <asp:HyperLink ID="lnkSubRequirementProps" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupProps" runat="server" 
                    Drag="true"
                   TargetControlID="lnkSubRequirementProps"
                   PopupControlID="pnlSubRequirementProps" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlSubRequirementProps" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlSubRequirementProps" runat="server"  CssClass="PopUp" Width=420px Height=200px>
                
                <table width=400px style="padding:10px;text-align:right" >
                <tr>
                    <td style="width:80px" ><asp:Label ID="lblServiceName" runat="server" CssClass="MapFather">שם שירות</asp:Label></td>
                    <td style="width:320px" align=right ><asp:Label ID="inpServiceName" runat="server" CssClass="MapFather"></asp:Label></td>
                </tr>
                <tr id="trFileTypes" runat=server>
               
                    <td colspan=2 align=center>
                        <asp:Label ID="lblFileTypes" runat="server" CssClass="MapFather">היסטוריה שינוים</asp:Label>
                    </td>
                   
                    </tr>
                <tr>
                
                                            <td align="right" dir="rtl" colspan=2 align=center >
                                              <asp:GridView id="grdUserFileTypes" runat="server" CssClass="MapFather" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            
                            onsorting="grdResult_Sorting"  >
						
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								
								
							    <asp:BoundField HeaderText="תאריך פעולה" DataField="UpdateDate" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                                <ItemStyle Width="130px"  />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="פעולה" DataField="IsActiveDesc">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="שם המבצע" DataField="UserFullName">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>   
                    </td>
                  
                </tr>
                    <tr>
                        <td colspan="2" style="height:35px" valign="bottom" align=center>
                            <asp:Button ID="btnExit" runat="server" CssClass="btnClassRed" 
                                onclick="btnExit_Click" Text="יציאה" Width="120px" />
                        </td>
                    </tr>
                </table>
              
    </asp:Panel>
    </ContentTemplate>
    </asp:UpdatePanel>
    </asp:Content>
