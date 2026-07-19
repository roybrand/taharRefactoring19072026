<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Tbl_SugForm4RequesterSuperGroupsManage.aspx.cs" Inherits="SysTablesManage_SysTablesForms_Tbl_SugForm4RequesterSuperGroupsManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugDeliveryPageHeader runat=server>ניהול שיוך טפסי חובה לקבוצות על</asp:Label></td>
    </tr>
    <tr>
        <td style="width:45%" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0>
            <tr style="height:25px" valign=middle>
               
                <td align=right Class="MapFather"><asp:Label ID=lblSuperGroup runat=server>בחר קבוצת על</asp:Label></td>
                 <td colspan=2 align=right><asp:DropDownList ID=sltSuperGroups runat=server 
                         Width=200px onselectedindexchanged="sltSuperGroups_SelectedIndexChanged" 
                         AutoPostBack="True"></asp:DropDownList></td>
            </tr>
             <tr style="height:25px" valign=middle>
               
                <td align=right Class="MapFather"><asp:Label ID=lblPerson runat=server>עבור</asp:Label></td>
                 <td colspan=2 align=right><asp:DropDownList ID=sltPersons runat=server Width=200px 
                         onselectedindexchanged="sltPersons_SelectedIndexChanged" 
                         AutoPostBack="True"></asp:DropDownList></td>
            </tr>
                <tr>
                 <td colspan=3>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblDeliveryList>
                        <tr>
                           <td style="height:30px;" valign=bottom><asp:Label ID="lblChooseForm" runat=server CssClass="MapGrandfather">בחר ושייך טפסים לקבוצת על</asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstFormTypes runat=server Width=100% 
                                    DataTextField="TypeDesc" DataValueField="TypeCode" Rows="8" 
                                    SelectionMode="Multiple" CssClass="comboHeb"></asp:ListBox></td> 
                        </tr>
                    </table>
                 </td>
                    
                </tr>
            </table>
        </td>
        <td style="padding-top:70px" align=center>
        <div id=divButtons runat=server>
        <asp:Button CssClass="btnClass" runat=server ID=btnAddAll Width=40px Text=">>" 
                ToolTip="שיוך כל טפסים לקבוצה" onclick="btnAddAll_Click"/>
        <br />
        <asp:Button CssClass="btnClass" runat=server ID=btnAddChoosen Width=40px Text=">" 
                ToolTip="שיוך טפסים נבחרים לקבוצה" onclick="btnAddChoosen_Click"/>
                <br />
               
        <asp:Button CssClass="btnClass" runat=server ID=btnRemoveChoosen Width=40px 
                Text="<" ToolTip="מסיר טפסים נבחרים מקבוצה" 
                onclick="btnRemoveChoosen_Click"/>
        <br />
         <asp:Button CssClass="btnClass" runat=server ID=btnRemoveAll Width=40px Text="<<" 
                ToolTip="מסיר כל הטפסים מקבוצה" onclick="btnRemoveAll_Click"/>

        </div>
        </td>
        <td style="width:45%" valign=top>
             <table width=100% cellpadding=0 cellspacing=0>
                <tr>
                    <td colspan=3 style="height:50px">&nbsp;</td>
                </tr>
                <tr>
                 <td colspan=3>
                    <table cellpadding=0 cellspacing=0 width=100% runat=server id=tblDEliveryToActivities>
                        <tr>
                           <td style="height:30px;" valign=bottom><asp:Label ID="lblFormsToGroups" 
                                   runat=server CssClass="MapGrandfather">טפסים משויכים ל </asp:Label></td> 
                        </tr>
                        <tr>
                            <td valign=top><asp:ListBox ID=lstFormsToSuperGroups runat=server Width=100% 
                                    DataTextField="TypeDesc" DataValueField="TypeCode" Rows="8" 
                                    SelectionMode="Multiple" CssClass="comboHeb"></asp:ListBox></td> 
                        </tr>
                    </table>
                 </td>
                    
                </tr>
            </table>
            </td>
    </tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>

