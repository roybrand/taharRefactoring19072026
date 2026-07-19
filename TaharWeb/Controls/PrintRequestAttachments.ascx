<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestAttachments.ascx.cs" Inherits="Controls_PrintRequestAttachments" %>
<table style="width:935px;" border=0>
    <tr>
                            <td colspan=7 style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td colspan=7 align=right  class="HeaderPass" >מסמכים מצורפים לבקשה</td>
                        </tr>
                        <tr>
                            <td colspan=7 style="height:5px;font-size:5px"></td>
                        </tr>
        
        <tr>
            <td  valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין מסמכים מצורפים לבקשה</asp:Label></td>
        </tr>
        
        <tr>
            <td align=right valign=top>
           
               <asp:GridView id="grdAttachments" runat="server" CssClass="MapFather" 
                            AllowPaging="false"
							Height="30px"  HorizontalAlign="Right" AutoGenerateColumns="False" Width="600px" 
                            DataKeyNames="AttachmentID,FileName" 
                            AllowSorting="false">
							
							<HeaderStyle HorizontalAlign="Right" Height="30px" CssClass="headergrid"></HeaderStyle>
							<Columns>
							<asp:BoundField DataField="CreateDate"  ReadOnly="True" HeaderText="תאריך צירוף" 
                                     DataFormatString="{0:dd/MM/yyyy}">
									<HeaderStyle  Width="100px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
							  <asp:BoundField DataField="AttachTypeDesc" HeaderText="סוג מסמך" >
							       <HeaderStyle  Width="250px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								 <asp:BoundField DataField="AttachTypeDesc" HeaderText="סוג מסמך"  >
							       <HeaderStyle Width="250px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
														
                             
							</Columns>
							
						</asp:GridView>
            </td>
        </tr>
        </table>