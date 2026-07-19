<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VATManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_VATManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <script src="../../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
    <script src="../../JSFunctions/SysTablesManage.js" language="javascript" type="text/javascript"></script>
    <asp:UpdatePanel ID="pnlUpdate" runat="server">
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=3 >
            <asp:Label ID=lblSugFilePageHeader runat=server>ניהול מע"מ</asp:Label>
        </td>
    </tr>
    <tr>
        <td style="" align=center valign=top>
            <table width=100% cellpadding=0 cellspacing=0 border=0>                
                <tr>                    
                    <td align="right" width="11%">
                        <asp:Label ID=lblUpdateUser runat=server CssClass="newsIn">שם משתמש:</asp:Label>
                    </td>
                    <td align="right" width="11%">
                        <asp:Label ID="inpUpdateUser" runat="server"  CssClass=InputTextClass></asp:Label>
                    </td>                                                                        
                    <td align="right" width="11%">
                        <asp:Label ID=lblUpdateDate runat=server CssClass="newsIn">תאריך הקלדה:</asp:Label>
                    </td>
                    <td align="right" width="11%">
                        <asp:Label ID=inpUpdateDate runat=server CssClass="newsIn"></asp:Label>
                    </td>
                    <td align="right" width="8%">
                        <asp:Label ID=lblVAT runat=server CssClass="newsIn">% מע"מ:</asp:Label>
                    </td>                                                           
                    <td  align="right" width="10%">
                        <asp:TextBox ID="inpVAT" runat="server"  width="70px" CssClass=InputTextClass></asp:TextBox>
                    </td>
                    <td  align="right" width="10%">
                        <asp:Label ID=lblEntryDate runat=server CssClass="newsIn">תאריך נכונות:</asp:Label>
                    </td>
                    <td  align="right" width="15%">
                        <asp:TextBox ID=inpEntryDate runat=server CssClass=InputTextClass Width=65 
                                onchange="Validate_Date2(this)"></asp:TextBox>
                        <asp:CalendarExtender ID="CalendarExtender" runat="server" TargetControlID=inpEntryDate Format="dd/MM/yyyy" PopupButtonID=btnEntryDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                        </asp:CalendarExtender>
                        <asp:ImageButton ID=btnEntryDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                    </td>                    
                    </td>
                    <td style="width:50px">
                        <asp:ImageButton ID=btnAdd runat=server onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  />
                    </td>
                    <td align=left>
                        <asp:HyperLink ID=lnkPrint runat=server NavigateUrl="javascript:OpenVATManagePrint()"><img src="../../SitePics/printer.gif" style="border:none"/></asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td style="height:20px;" colspan=9>

                        <asp:Label ID="lblError" runat=server CssClass="NoteFather"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan=9 style="height:180px" valign=top>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            onrowcancelingedit="grdResult_RowCancelingEdit" 
                            onrowediting="grdResult_RowEditing" onrowupdating="grdResult_RowUpdating" onrowdeleting="grdResult_RowDeleting"
                            DataKeyNames="RecordId,UpdateUser,UpdateDate,VAT,EntryDate"
                            AllowSorting="True" onsorting="grdResult_Sorting">
                            
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Center" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								<asp:CommandField CancelText="יציאה" DeleteText="מחק" EditText="עדכן"  HeaderText = "פעולות"
                                    UpdateText="שמור" ShowEditButton="True" ShowDeleteButton="True" >
                                <HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
								<ItemStyle HorizontalAlign="Center" ForeColor="#006600"  CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                 </asp:CommandField>                                 
                                 <asp:TemplateField  HeaderText='שורה' Visible="false">
									<HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" ID="RecordId" CssClass="MapFatherHeb" Text='<%# Bind("RecordId") %>'>
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:Label Width=10% runat="server" ID="txtRecordId" CssClass="MapFatherHeb" Text='<%# Bind("RecordId") %>'>
										</asp:Label>
									</EditItemTemplate>
								</asp:TemplateField>
																 
                                <asp:TemplateField  HeaderText='שם משתמש'>
									<HeaderStyle ForeColor="White" Width="20%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="20%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" ID="UpdateUser" CssClass="MapFatherHeb" Text='<%# Bind("UpdateUser") %>'>
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:Label Width=20% runat="server" ID="txtUpdateUser" CssClass="MapFatherHeb" Text='<%# Bind("UpdateUser") %>'>
										</asp:Label>
									</EditItemTemplate>
								</asp:TemplateField>

								<asp:TemplateField  HeaderText="תאריך הקלדה" >
									<HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("UpdateDateString") %>' ID="UpdateDate">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:Label Width="10%" runat="server" Text='<%# Bind("UpdateDateString") %>' ID="txtUpdateDate" CssClass="MapFatherHeb" >
										</asp:Label>
									</EditItemTemplate>                                    
								</asp:TemplateField>
                                
                                <asp:TemplateField  HeaderText='% מע"מ' >
									<HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("VAT") %>' ID="VAT">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=6 Width=30% runat="server" Text='<%# Bind("VAT") %>' ID="txtVAT" CssClass="MapFatherHeb" >
										</asp:TextBox>
									</EditItemTemplate>
								</asp:TemplateField>

								<asp:TemplateField  HeaderText="תאריך נכונות" >
									<HeaderStyle ForeColor="White" Width="10%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center" Width="10%" CssClass="MapFather"></ItemStyle>
									<ItemTemplate>
										<asp:Label runat="server" Text='<%# Bind("EntryDateString") %>' ID="EntryDate">
										</asp:Label>
									</ItemTemplate>
									<EditItemTemplate>
										<asp:TextBox MaxLength=10 Width=35% runat="server" Text='<%# Bind("EntryDateString") %>' ID="txtEntryDate" CssClass="MapFatherHeb" onchange="Validate_Date2(this)">
										</asp:TextBox>
                                        <asp:CalendarExtender ID="dateTxtEntryDate" runat="server" TargetControlID="txtEntryDate" Format="dd/MM/yyyy" PopupButtonID=btnTxtEntryDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                        </asp:CalendarExtender>                                        
                                        <asp:ImageButton ID="btnTxtEntryDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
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

<div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
    <div class="VEShadow" > </div>
        <div class=messageBoxInside>
                <br />
                <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
        </div>
</div>

<script language=javascript>
    function ValidateDate(objdate) 
    {
        var date = document.getElementById(objdate.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_Date(date, box, message);
    }

    function Validate_Date2(objdate) {
        var date = document.getElementById(objdate.id);
        var box = document.getElementById("<%=divMessage.ClientID %>");
        var message = document.getElementById("<%=lblMessage.ClientID %>");
        Validate_DateType(2, date, box, message);
    }
</script>

</ContentTemplate>
</asp:UpdatePanel>
   
</asp:Content>
