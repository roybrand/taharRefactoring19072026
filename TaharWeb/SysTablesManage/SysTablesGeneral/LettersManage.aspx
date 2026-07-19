<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LettersManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_LettersManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<script language=javascript src="../../JSFunctions/SysTablesManage.js"></script>
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0 cellpadding=0 cellspacing=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblLetterManagePageHeader runat=server>ניהול מכתבים במערכת</asp:Label></td>
    </tr>
    <tr style="height:35px" valign=middle>
        <td style="width:300px" align=right>
       
            <asp:HyperLink ID="lnkCreateLetter" runat="server" CssClass="lnkNewsHead" NavigateUrl="javascript:OpenLetterProp(0)">צור מכתב חדש</asp:HyperLink>&nbsp;&nbsp;&nbsp;&nbsp;
             <asp:HyperLink ID="HyperLink1" runat="server" CssClass="lnkNewsHead" NavigateUrl="javascript:OpenHeaderProp()">עדכון ראש ותחתית המכתב</asp:HyperLink>
        </td><td style="width:250px" align=center></td>
        <td style="width:300px;" align=left class="MapGrandfather">
        חיפוש מקורב :&nbsp;<asp:TextBox ID="txtSearchText" runat="server" CssClass="InputTextClass" 
            Width="150px" Wrap="False"></asp:TextBox>&nbsp;<asp:Button runat=server 
                id=btnSearch Text="הצג" 
                            Width=50px CssClass=btnClassGreen onclick="btnSearch_Click" />
        </td>
    </tr>
    <tr>
        <td colspan=3 align=center>
        
            <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                DataKeyNames="LetterID" Height="20px" 
                HorizontalAlign="Center" PageSize="13" Width="100%" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onrowcancelingedit="grdResult_RowCancelingEdit" 
                onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                onsorting="grdResult_Sorting">
                <EditRowStyle HorizontalAlign="Right" />
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                    <asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן תאור" 
                        ShowEditButton="True" UpdateText="שמור">
                        <ItemStyle CssClass="MapSun" ForeColor="#006600" HorizontalAlign="Center" 
                            VerticalAlign="Middle" />
                    </asp:CommandField>
                    <asp:TemplateField HeaderText="תאור מכתב" SortExpression="LetterName">
                        <HeaderStyle  Width="30%" ForeColor="White" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="50%" />
                        <ItemTemplate>
                            <asp:Label ID="lblLetterName" runat="server" Text='<%# Bind("LetterName") %>'>
										</asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtLetterName" runat="server" CssClass="mapfatherHeb" 
                                MaxLength="150" Text='<%# Bind("LetterName") %>' Width="95%">
										</asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>
                      <asp:BoundField DataField="CreateDate" HeaderText="תאריך יצירה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle  Width="15%" HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"/>
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="UpdateDate" HeaderText="ת. עדכון אחרון" 
                        SortExpression="UpdateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle  Width="15%" HorizontalAlign="Center" ForeColor="White" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  />
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="" >
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" />
                        <HeaderStyle  Width="10%" />
                        <ItemTemplate>
                          <a href="javascript:OpenLetterProp('<%# Eval("LetterID") %>')"  class="lnkNewsHead" >פרטי מכתב</a>
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
        
        </td>
    </tr>
    </table>
</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>
