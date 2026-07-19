<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MorService4RequesterManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_MorService4RequesterManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="../../Controls/MorServicesRequester.ascx" tagname="MorServicesRequester" tagprefix="uc1" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <script language=javascript src="../../JSFunctions/SysTablesManage.js"></script>
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
      <table style="width:900px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server> ניהול הסכמים מיוחדים עבור גורמים מבקשים</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=95% cellpadding=0 cellspacing=0>
                <tr>
                    <td align=right>
                        <table width=50%>
                        <tr>
                                         <td align=right style="width:40%"><asp:Label ID=lblRequesterGroup runat=server CssClass="MapFather">קבוצת גורם מבקש</asp:Label></td>
                                            <td align=right >
                                                <asp:ComboBox ID=inpRequesterGroup runat=server Width=131px
                                                   DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                                    CssClass=CustomComboBoxStyle  AutoPostBack="True" Height="17px" 
                                                    onselectedindexchanged="inpRequesterGroup_SelectedIndexChanged" TabIndex=0></asp:ComboBox></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequester runat=server CssClass="MapFather">גורם מבקש</asp:Label></td>
                                            <td align=right ><asp:ComboBox ID=inpRequester runat=server Width=131px TabIndex=1
                                                    DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                                    CssClass=CustomComboBoxStyle  AutoPostBack="True" Height="17px"  
                                                    onselectedindexchanged="inpRequester_SelectedIndexChanged"></asp:ComboBox>
                                                    <asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;padding-right:20px"  /></td>
                                           
                                        </tr>
                   
                
                        </table>
                    </td>
                </tr>
              <tr>
                    <td style="height:20px;" ><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr> 
                <tr>
                    <td  style="height:180px" valign=top>
                      <uc1:MorServicesRequester ID="MorServicesRequester1" runat="server" />
                      
                     
                    </td>
                </tr>
                
            </table>
        </td>
       
    </tr>
</table>
 
    </ContentTemplate>
    </asp:UpdatePanel>
    </asp:Content>