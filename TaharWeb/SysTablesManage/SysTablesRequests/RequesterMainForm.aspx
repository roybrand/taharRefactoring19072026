<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequesterMainForm.aspx.cs" Inherits="MainSite_RequesterMainForm"  MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register src="../../Controls/RequesterProp.ascx" tagname="RequesterProp" tagprefix="uc1" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <asp:UpdatePanel ID=pnlmainUpdate runat=server>
        <ContentTemplate>
    <table style="width:920px" border=0>
    <tr>
    <td align=center valign=middle class="Hospital" colspan=2><asp:Label ID=lblRequestersListHeader runat=server>פרטי גורם מבקש</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center valign=top>
        
            <uc1:RequesterProp ID="RequesterProps" runat="server" />
        
        </td>
    </tr>
     <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr>
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="31" /></td>
                    <td dir=rtl  align=left >
                              <asp:Button ID="btnAddUpdate" runat="server" Text="עדכן פרטים" 
                    onclick="btnAddUpdate_Click" Width="156px" CssClass=btnClassGreen TabIndex="30"/>
                    </td>
                    <td dir=rtl  align=left >
                              <asp:Button ID="btnRequesterSub" runat="server" Text="תתי גורמים" 
                    onclick="btnRequeterSub_Click" Width="156px" CssClass=btnClassGreen TabIndex="32"/>
                    </td>
                    <td dir=rtl  align=left >
                        <asp:Button runat=server id=btnDelete Text="מחיקת גורם מבקש" Width=120px 
                            CssClass=btnClassRed TabIndex="33"  Visible=false
                            onclick="btnDelete_Click" />
                    </td>
                    <td dir=rtl  align=left >
                        <asp:Button runat=server id=btnRestore Text="להחזיר לפעיל" Width=120px 
                    CssClass=btnClassGreen TabIndex="34" onclick="btnRestore_Click" Visible=false />
                    </td>
                </tr>
            </table>
        </td>
     </tr>
</table>
 <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
