<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintVATManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_PrintVATManage"  Theme="PrintSite"  EnableEventValidation = "false"%>

<%@ Register src="../../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת רשימת מע"מ</title>
</head>
<body dir=rtl>
   <form id="form1" runat="server" >
         <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
    <script src="../../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
    <asp:UpdatePanel ID="pnlUpdate" runat="server">
<ContentTemplate>
    <div id="DivMain">
      <table style="width:100%;height:100%;" border=0 align="center">
      <tr>
    <td align=center valign=middle class="MapFather" dir=rtl>
    <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
    </td>
   </tr>     
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 >
            <asp:Label ID=lblSugFilePageHeader runat=server>רשימת מע"מ</asp:Label>
        </td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width="80%">
                <tr>                    
                    <td align="right" width="11%">
                        <asp:Label ID=lblUpdateUser runat=server CssClass="MapFather" Visible="false">שם משתמש:</asp:Label>
                    </td>
                    <td align="right" width="11%">
                        <asp:Label ID="inpUpdateUser" runat="server"  CssClass=MapGrandfather Visible="false"></asp:Label>
                    </td>                                                                        
                    <td align="right" width="11%">
                        <asp:Label ID=lblUpdateDate runat=server CssClass="MapFather" Visible="false">תאריך הקלדה:</asp:Label>
                    </td>
                    <td align="right" width="11%">
                        <asp:Label ID=inpUpdateDate runat=server CssClass="MapGrandfather" Visible="false"></asp:Label>
                    </td>
                    <td align="right" width="8%">
                        <asp:Label ID=lblVAT runat=server CssClass="MapFather" Visible="false">% מע"מ:</asp:Label>
                    </td>                                                           
                    <td  align="right" width="10%">
                        <asp:Label ID="inpVAT" runat="server"  width="70px" CssClass=MapGrandfather Visible="false"></asp:Label>
                    </td>
                    <td  align="right" width="10%">
                        <asp:Label ID=lblEntryDate runat=server CssClass="MapFather" Visible="false">תאריך נכונות:</asp:Label>
                    </td>
                    <td  align="right" width="15%">
                        <asp:Label ID=inpEntryDate runat=server CssClass=MapGrandfather Width=65 Visible="false"></asp:Label>
                    </td>                                        
                </tr>
                <tr>
                    <td style="height:20px;" colspan=9>

                        <asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan=9 style="height:180px" valign=top>
                    
                        <asp:GridView ID="grdResult" runat="server" 
                            AllowSorting="False" AutoGenerateColumns="False" 
                            DataKeyNames="RecordId,UpdateUser,UpdateDate,VAT,EntryDate"
                            Height="20px" BorderStyle="Solid" BorderColor="Black" GridLines="Both"
                            HorizontalAlign="Center" Width="100%">                                                    
							<HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
							<Columns>																
                                 <asp:TemplateField  HeaderText='שורה' Visible="false">
									<HeaderStyle ForeColor="Black" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" ID="RecordId" CssClass="MapFather" Text='<%# Bind("RecordId") %>'>
										</asp:Label>
									</ItemTemplate>									
								</asp:TemplateField>
																 
                                <asp:TemplateField  HeaderText='שם משתמש' >
									<HeaderStyle ForeColor="Black" Width="20%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="20%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" ID="UpdateUser" CssClass="MapFather" Text='<%# Bind("UpdateUser") %>'>
										</asp:Label>
									</ItemTemplate>									
								</asp:TemplateField>

								<asp:TemplateField  HeaderText="תאריך הקלדה" >
									<HeaderStyle ForeColor="Black" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("UpdateDate") %>' ID="UpdateDate">
										</asp:Label>
									</ItemTemplate>									
								</asp:TemplateField>
                                
                                <asp:TemplateField  HeaderText='% מע"מ' >
									<HeaderStyle ForeColor="Black" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("VAT") %>' ID="VAT">
										</asp:Label>
									</ItemTemplate>									
								</asp:TemplateField>

								<asp:TemplateField  HeaderText="תאריך נכונות" >
									<HeaderStyle ForeColor="Black" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("EntryDate") %>' ID="EntryDate">
										</asp:Label>
									</ItemTemplate>									
								</asp:TemplateField>								
							</Columns>														
						</asp:GridView>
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
</div>
</ContentTemplate>
</asp:UpdatePanel>
   <script>
         printFull();
    </script>
</form>
</body>
</html>