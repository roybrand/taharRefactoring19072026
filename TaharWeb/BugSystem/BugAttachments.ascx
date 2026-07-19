<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BugAttachments.ascx.cs" Inherits="BugSystem_BugAttachments" %>

        <table style="width:350px;height:100%;margin-top:5px" border=0>
  
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="width:350px" dir=rtl>
            <tr>
                <td >
                    <table cellpadding=4 cellspacing=0 width=350px>
                        <tr align=right>
                           
                            <td style="width:150px;" dir=rtl class="MapFather" align=right>תאור </td>
                            <td style="width:100px" dir=rtl align=right><asp:TextBox ID=inpAttachName runat=server MaxLength=100 Width=100px CssClass=InputTextClass ></asp:TextBox></td>
                             <td style="width:50px" class="MapFather" colspan=2></td>
                            
                            
                        </tr>
                        <tr align=right>
                            <td  class="MapFather">צרף מסמך</td>
                            <td  dir=rtl>
                                <asp:FileUpload ID="uldAttachment" runat="server"  />
                            </td>
                            <td  dir=rtl >
                                <asp:ImageButton ID=btnAddAttachment runat=server 
                           ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;" onclick="btnAddAttachment_Click"  /></td>
                            
                            
                        </tr>
                    </table>
                </td>
            </tr>
                <tr>
                    <td valign=top  style="width:350px">
                    <asp:GridView id="grdAttachments" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="10"
							Height="30px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="350px" 
                            DataKeyNames="AttachmentID,FileName,CreateUser" 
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
							 
								 <asp:TemplateField HeaderText="תאור מסמך" SortExpression="AttachmentDesc" >
                                        <HeaderStyle ForeColor=White />
                                         <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=230px  />
                                        <ItemTemplate>
                                      <asp:HyperLink ID="lnkAttachment" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("FileName","Attachments/{0}") %>' Text='<%# Bind("AttachmentDesc") %>' Target="_blank"></asp:HyperLink>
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
 
 <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:50px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        <script>
            function ConfirmDelete() {
                var r = confirm("האם ברצונך למחוק מסמך מצורף");
                return r;
            }
        </script>
