<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestAttachments.ascx.cs" Inherits="Controls_RequestAttachments" %>
<asp:UpdatePanel ID=pnlAttach runat=server>
<Triggers>
<asp:PostBackTrigger ControlID="btnAddAttachment" />
</Triggers>
    <ContentTemplate>
        <table style="width:920px;height:100%;margin-top:5px" border=0>
  
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="width:600px" dir=rtl>
            <tr>
                <td >
                    <table cellpadding=4 cellspacing=0 width=600px>
                        <tr align=right>
                            <td style="width:100px" class="MapFather">סוג מסמך</td>
                            <td style="width:250px" dir=rtl><asp:DropDownList ID=inpAttachmentTypes 
                                    runat=server Width=250px AutoPostBack="True" 
                                    onselectedindexchanged="inpAttachmentTypes_SelectedIndexChanged"></asp:DropDownList></td>
                            <td style="width:100px;" dir=rtl class="MapFather">תאור </td>
                            <td style="width:150px" dir=rtl><asp:TextBox ID=inpAttachName runat=server MaxLength=100 Width=150px CssClass=InputTextClass ></asp:TextBox></td>
                            
                            
                        </tr>
                        <tr align=right>
                            <td style="width:100px" class="MapFather">צרף מסמך</td>
                            <td style="width:250px" dir=rtl>
                                <asp:FileUpload ID="uldAttachment" runat="server" Width="250px" />
                            </td>
                            <td style="width:100px;" dir=rtl >
                                <asp:ImageButton ID=btnAddAttachment runat=server 
                           ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;" onclick="btnAddAttachment_Click"  /></td>
                            <td style="width:150px" dir=rtl>&nbsp;</td>
                            
                            
                        </tr>
                    </table>
                </td>
            </tr>
                <tr>
                    <td valign=top  style="width:600px">
                    <asp:GridView id="grdAttachments" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="8"
							Height="30px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="600px" 
                            DataKeyNames="AttachmentID,FileName,CreateUser,OT_GUID" 
                            AllowSorting="True" onpageindexchanging="grdAttachments_PageIndexChanging" 
                            onsorting="grdAttachments_Sorting" >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="30px" CssClass="headergrid"></HeaderStyle>
							<Columns>
							<asp:BoundField DataField="CreateDate"  ReadOnly="True" HeaderText="תאריך צירוף" 
                                    SortExpression="CreateDate" DataFormatString="{0:dd/MM/yyyy}">
									<HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
							  <asp:BoundField DataField="AttachTypeDesc" HeaderText="סוג מסמך"  SortExpression="AttachTypeDesc">
							       <HeaderStyle ForeColor="#FFFFFF" Width="250px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								 <asp:TemplateField HeaderText="תאור מסמך" SortExpression="AttachmentDesc" >
                                        <HeaderStyle ForeColor=White />
                                         <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px  />
                                        <ItemTemplate>
                                      <asp:HyperLink ID="lnkAttachment" runat="server" CssClass="lnkNewsHead" NavigateUrl=""  Text='<%# Bind("AttachmentDesc") %>' Target="_blank"></asp:HyperLink>
                                     </ItemTemplate>
                             </asp:TemplateField>
							
                             
							    <asp:TemplateField>
							    <ItemTemplate>
							        <asp:LinkButton ID=lnkDelete runat=server onclick="lnkDelete_Click" OnClientClick="return ConfirmDelete();" Text="מחק"></asp:LinkButton>
							    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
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
 
 <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        <script>
            function ConfirmDelete() 
            {
                var r = confirm("האם ברצונך למחוק מסמך מצורף");
                return r;
            }
        </script>
    </ContentTemplate>
</asp:UpdatePanel>
