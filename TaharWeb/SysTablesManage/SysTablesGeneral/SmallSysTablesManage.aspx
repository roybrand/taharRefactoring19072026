<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SmallSysTablesManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_SmallSysTablesManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 ><asp:Label ID=lblSugFilePageHeader runat=server>ניהול טבלאות תשתית קטנות</asp:Label></td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=50% cellpadding=0 cellspacing=0>
               <tr>
                <td align="right"><asp:Label ID=lblTable runat=server CssClass="newsIn">בחר טבלה</asp:Label></td>
                    <td  style="width:300px" align="right" dir="rtl">
                        <asp:DropDownList ID="sltSysTables" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="sltTablesList_SelectedIndexChanged" Width="60%">
                        </asp:DropDownList>
                        </td>
                   <td style="width:50px"></td>
               </tr>
                <tr>
                <td align="right"><asp:Label ID=lblCode runat=server CssClass="newsIn">קוד</asp:Label></td>
                    <td  style="width:300px" align="right">
                        <asp:TextBox ID="txtCode" 
                            runat="server" Width="20%" CssClass=InputTextClass></asp:TextBox></td>
                   <td style="width:50px"></td>
                </tr>
                <tr>
                <td align="right"><asp:Label ID=lblDesc runat=server CssClass="newsIn">תאור</asp:Label></td>
                    <td  style="width:300px" align="right">
                        <asp:TextBox ID="txtDesc" 
                            runat="server" Width="98%" CssClass=InputTextClass></asp:TextBox></td>
                   <td style="width:50px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=3><asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan=3 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" 
                            AllowSorting="True" onsorting="grdResult_Sorting" >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  
                                    UpdateText="שמור" ShowEditButton="True" >
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>
								
								<asp:BoundField   ReadOnly="True" HeaderText="קוד " >
									<HeaderStyle ForeColor="#FFFFFF" Width="15%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField  HeaderText="תאור" >
									<HeaderStyle ForeColor="White" Width="65%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="65%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='' ID="lblName">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=150 Width=95% runat="server" Text='' ID="txtName" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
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
</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>
