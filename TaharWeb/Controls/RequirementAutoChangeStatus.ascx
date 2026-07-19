<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequirementAutoChangeStatus.ascx.cs" Inherits="Controls_RequirementAutoChangeStatus"  %>
<table style="width:380px;margin:10px;" dir="rtl" cellpadding="4" cellspacing="4">
     <tr>
          <td align=right style="width:65%"><asp:Label ID=lblYesNo runat=server CssClass="MapFather">האם לסגור דרישות אוטומטית לאחר תשלום</asp:Label></td>
                                           <td align=right>
                                              <asp:DropDownList ID=inpYesNo runat=server Width="40%" 
                                                    CssClass=InputTextClass 
                                                    TabIndex="1" >
                                                  <asp:ListItem Text="כן" Value="1" Selected="True"/>
                                                   <asp:ListItem Text="לא" Value="0"/>

                                              </asp:DropDownList>
                                             </td>
    </tr>
    <tr>
          <td align=right><asp:Label ID=lblChangeInnerStatus runat=server CssClass="MapFatherRed">סטטוס חדש לשינוי אוטומטי לאחר תשלום</asp:Label></td>
                                           <td align=right>
                                              <asp:DropDownList ID=inpChangeInnerStatus runat=server Width="100%" 
                                                    CssClass=InputTextClass 
                                                    TabIndex="2" ></asp:DropDownList>
                                             </td>
    </tr>
    <tr>
                        <td colspan="2" style="height:50px" valign="bottom" align=center>
                           <div> <asp:Label ID="lblError" runat="server" CssClass="MapFatherRed" Visible="false" >חובה לבחור סטטוס</asp:Label></div>
                            <asp:Button ID="btnConfirm" runat="server" CssClass="btnClass" 
                                 Text="אשר" Width="120px" OnClick="btnConfirm_Click" />
                        </td>
                    </tr>
</table>
