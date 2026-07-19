<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FileManagersManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_FileManagersManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול גורמים מטפלים למוסד</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=95% cellpadding=0 cellspacing=0>
                <tr>
                    <td>
                        <table width=100%>
                             <tr>
                            
                <td align="left" style="width:70px"><asp:Label ID=lblCopierName runat=server CssClass="newsIn">שם גורם</asp:Label></td>
                    <td  style="width:130px" align="right">
                        <asp:TextBox ID="txtCopiername" 
                            runat="server" Width="97%" CssClass=InputTextClass></asp:TextBox></td>
                           <td align="left" style="width:50px"><asp:Label ID=lblUserName runat=server CssClass="newsIn">משתמש</asp:Label></td>
                    <td  style="width:80px" align="right">
                        <asp:TextBox ID="txtUserName" 
                            runat="server" Width="96%" CssClass=InputTextClass></asp:TextBox></td>
                            <td align="left" style="width:50px"><asp:Label ID=lblMail runat=server CssClass="newsIn">מייל</asp:Label></td>
                    <td  style="width:100px" align="right">
                        <asp:TextBox ID="txtMail" 
                            runat="server" Width="96%" CssClass=InputTextClass></asp:TextBox></td>
                            <td align="left" style="width:50px"><asp:Label ID=lblPhone runat=server CssClass="newsIn">טלפון</asp:Label></td>
                    <td  style="width:120px" align="right">
                        <asp:TextBox ID="txtPhone" 
                            runat="server" Width="65px" CssClass=InputTextClass></asp:TextBox>&nbsp;<asp:DropDownList ID=sltPhonePrefix runat=server Width="45px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode" CssClass=InputTextClass></asp:DropDownList></td>
                            <td align="left" style="width:50px"><asp:Label ID=lblFax runat=server CssClass="newsIn">פקס</asp:Label></td>
                    <td  style="width:120px" align="right">
                        <asp:TextBox ID="txtFax" 
                            runat="server" Width="65" CssClass=InputTextClass></asp:TextBox>&nbsp;<asp:DropDownList ID=sltFaxPrefix runat=server Width="45px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode" CssClass=InputTextClass></asp:DropDownList></td>
                          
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
                            AllowSorting="True" onsorting="grdResult_Sorting" DataKeyNames="RowID,FAxPrefix,PhonePrefix,WorkerName,isActive,Username">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה"  EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								
								
								<asp:TemplateField  HeaderText="שם גורם" >
									<HeaderStyle ForeColor="White" Width="17%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("WorkerName") %>' ID="lblName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox Width=95% runat="server" Text='<%# Bind("WorkerName") %>' ID="txtName" CssClass="MapFatherHeb" MaxLength=30 >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
                                <asp:TemplateField  HeaderText="משתמש" >
									<HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("Username") %>' ID="lbluserName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox Width=90% runat="server" Text='<%# Bind("Username") %>' ID="txtuserName" CssClass="MapFatherHeb" MaxLength=30 >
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
									<ItemStyle HorizontalAlign="Right" CssClass="MapFather" Width="15%"></ItemStyle>
								</asp:TemplateField>
                                    <asp:TemplateField  HeaderText="מייל" >
									<HeaderStyle ForeColor="White" Width="25%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="25%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("email") %>' ID="lblMail">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox  Width=95% runat="server" Text='<%# Bind("email") %>' ID="txtMail" CssClass="MapFatherHeb" MaxLength=30 >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>
								 <asp:TemplateField  HeaderText="טלפון"   >
									<HeaderStyle ForeColor="White" Width="15%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="15%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("Phone") %>' ID="lblPhone"></asp:Label> - <asp:Label runat="server" Text='<%# Bind("PhonePrefix") %>' ID="lblPhonePref"></asp:Label>
										
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=7 Width=80px runat="server" Text='<%# Bind("Phone") %>' ID="txtPhone" CssClass="MapFatherHeb" >
										</asp:TextBox>&nbsp;<asp:DropDownList ID=grdPhonePref runat=server Width="60px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode"></asp:DropDownList>
									</EditItemTemplate>
								</asp:TemplateField>
							  <asp:TemplateField  HeaderText="פקס"   >
									<HeaderStyle ForeColor="White" Width="15%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="15%" CssClass="MapFather"></ItemStyle>
										<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("FAx") %>' ID="lblFax"></asp:Label> - <asp:Label runat="server" Text='<%# Bind("FAxPrefix") %>' ID="lblFaxPref"></asp:Label>
										
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=7 Width=80px runat="server" Text='<%# Bind("Fax") %>' ID="txtFax" CssClass="MapFatherHeb" >
										</asp:TextBox>&nbsp;<asp:DropDownList ID=grdFaxPref runat=server Width="60px" DataTextField="PhoneAreaCode" DataValueField="PhoneAreaCode"></asp:DropDownList>
									</EditItemTemplate>
								</asp:TemplateField>
								 <asp:TemplateField HeaderText="דרישה">
                                                                       <ItemTemplate>
                                                                         <asp:LinkButton ID="lnkButton" runat="server" Text='סוגי תיקים' onclick="lnkButton_Click" Width=100%></asp:LinkButton>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="10%" />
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
<asp:Panel ID="pnlSubRequirementProps" runat="server"  CssClass="PopUp" Width=320px Height=200px>
                
                <table width=290px style="padding:10px;text-align:right">
                <tr>
                    <td ><asp:Label ID="lblGoremMetapel" runat="server" CssClass="MapFather">גורם מטפל</asp:Label></td>
                    <td ><asp:Label ID="inpGoremMetapel" runat="server" CssClass="MapFather"></asp:Label></td>
                </tr>
                <tr id="trFileTypes" runat=server>
               
                    <td>
                        <asp:Label ID="lblFileTypes" runat="server" CssClass="MapFather">סוגי תיקים</asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="sltAllFileTypes" runat="server" CssClass="InputTextClass"  DataTextField="FileTypeDesc" DataValueField="FileType"
                            TabIndex="2" Width="70%"></asp:DropDownList>&nbsp;<asp:ImageButton 
                            ID=btnAddType runat=server 
                             ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;" onclick="btnAddType_Click"  />
                        
                    </td>
                    </tr>
                <tr>
                 <td style="height:100px" valign=top><asp:Label ID="lblRequestedFileType" runat="server" CssClass="MapFather">סוגים לגורם</asp:Label></td>
                                            <td align="right" dir="rtl" style="width:70%;" >
                                              <asp:GridView id="grdUserFileTypes" runat="server" CssClass="MapFather" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            
                            onsorting="grdResult_Sorting" DataKeyNames="FileType" onrowdeleting="grdUserFileTypes_RowDeleting">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								
								
							    <asp:BoundField HeaderText="סוג תיק" DataField="FileTypeDesc">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:CommandField DeleteText="מחק" ShowDeleteButton="True" ItemStyle-HorizontalAlign=Center/>
								
								
								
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