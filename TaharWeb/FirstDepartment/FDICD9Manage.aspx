<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDICD9Manage.aspx.cs" Inherits="FirstDepartment_FDICD9Manage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>


<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" runat="Server">
    <asp:UpdatePanel ID="pnlUpdate" runat="server">
        <ContentTemplate>
            <table style="width: 850px; height: 100%; margin-top: 10px" border="0">
                <tr>
                    <td align="center" valign="middle" class="Hospital" colspan="3">
                        <asp:Label ID="lblSugFilePageHeader" runat="server">ניהול אבחנות ICD9</asp:Label></td>
                </tr>
                <tr>
                    <td style="" align="center" valign="top">
                        <table cellpadding="0" cellspacing="0" width="50%">
                            <tr>
                                <td style="width: 150px;" align="right">
                                    <asp:Label ID="lblClaimMainType" runat="server" CssClass="newsIn">סוג תביעה כללי</asp:Label></td>
                                <td style="" align="right" dir="rtl" colspan="5">
                                    <asp:DropDownList ID="ddlMainClaimTypes" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddlMainClaimTypes_SelectedIndexChanged" Width="150px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 150px;" align="right">
                                    <asp:Label ID="lblDiagType" runat="server" CssClass="newsIn">קוד ICD9</asp:Label></td>
                                <td style="width: 150px" align="right">
                                    <asp:TextBox ID="txtDiagType" Width="146px"
                                        runat="server" CssClass="InputTextClass"></asp:TextBox></td>
                                <td style="width: 250px" align="right">
                                    <table cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td style="width: 5px;"></td>
                                            <td style="height: 20px; width: 50px;" align="right">
                                                <asp:Button ID="btnAdd" runat="server" 
                                                    CssClass="btnClaimClassGreen" Text="הוספה" 
                                                    Width="50px"  
                                                    OnClick="btnAdd_Click"
                                                    Visible="true"/> 
                                            </td>
                                            <td style="height: 20px; width: 25px;"></td>
                                            <td style="height: 20px; width: 50px;">
                                                <asp:Button ID="btnSearch" runat="server" Text="חפש" Width="50px"
                                                                CssClass="btnClassGreen" OnClick="btnSearch_Click" TabIndex="6" />
                                            </td>
                                            <td style="height: 20px; width: 5px;"></td>
                                            <td style="height: 20px; width: 50px;" colspan="2">
                                                <asp:Button ID="btnClear" runat="server" Text="נקה" Width="50px"
                                                                CssClass="btnClassGreen" OnClick="btnClear_Click" TabIndex="7" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="" align="center" valign="top">
                        <table width="50%" cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="height: 20px;" colspan="3">
                                    <asp:Label ID="lblError" runat="server" CssClass="NoteFather"></asp:Label></td>
                            </tr>
                            <tr>
                                <td  align="center" valign="bottom" class="Hospital" colspan="3">
                                    <asp:Label runat="server" ID="lblGrdTitle" Text="רשימת אבחנות עבור - " />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" style="height: 180px" valign="top">

                                    <asp:GridView ID="grdResult" runat="server" CssClass="MapFather"
                                        AllowPaging="True" PageSize="20"
                                        Height="20px" HorizontalAlign="Center" 
                                        AutoGenerateColumns="False"  DataKeyNames="ClaimFormTypeCode, DiagCode"
                                        Width="100%"
                                        OnPageIndexChanging="grdResult_PageIndexChanging"
                                        OnRowCancelingEdit="grdResult_RowCancelingEdit"
                                        OnRowEditing="grdResult_RowEditing" 
                                        OnRowUpdating="grdResult_RowUpdating"
                                        OnRowDeleting="grdResult_RowDeleting"
                                        AllowSorting="True"
                                        OnSorting="grdResult_Sorting">
                                        <EditRowStyle HorizontalAlign="Right"></EditRowStyle>
                                        <HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField HeaderText="קוד" SortExpression="DiagCode">
                                                <HeaderStyle ForeColor="White" Width="65%"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Right" Width="65%" CssClass="MapFather"></ItemStyle>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblClaimFormTypeCode" Text='<%# Eval("DiagCode")%>' >
                                                    </asp:Label>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:TextBox MaxLength="150" Width="95%" runat="server" Text='<%# Eval("DiagCode")%>' 
                                                        ID="txtDiagType" CssClass="MapFatherHeb">
                                                    </asp:TextBox>
                                                </EditItemTemplate>
                                            </asp:TemplateField>

                                            <asp:CommandField CancelText="יציאה" EditText="עדכן" UpdateText="שמור"  DeleteText="הסר" 
                                                ShowEditButton="True"
                                                EditImageUrl="../SitePics/edit_pencil.png">
                                                <ItemStyle HorizontalAlign="Center" ForeColor="#006600" CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                            </asp:CommandField>

                                            <asp:CommandField CancelText="יציאה" DeleteText="הסר" UpdateText="שמור" 
                                                ShowDeleteButton="True" 
                                                DeleteImageUrl="../SitePics/trash.png">
                                                <ItemStyle HorizontalAlign="Center" ForeColor="#006600" CssClass="MapSun" VerticalAlign="Middle"></ItemStyle>
                                            </asp:CommandField>

                                        </Columns>
                                        <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
                                        <AlternatingRowStyle BackColor="#d1dbf3" />
                                    </asp:GridView>
                                </td>
                            </tr>

                        </table>
                    </td>

                </tr>
            </table>
            <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                    <table width="100%">
                        <tr>
                            <td valign="middle" class="MapFather" align="center" colspan="2" style="height: 50px">
                                <asp:Label ID="lblSavemessage" runat="server">האם ברצונך להסיר קוד זה מרשומות?</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom" align="center">
                                <asp:Button runat="server" ID="btnYesSave" Text="כן" Width="70px"
                                    CssClass="btnClassGreen" OnClick="btnYesSave_Click" />
                            </td>
                            <td valign="bottom" align="center">
                                <input type="button" id="btnNoSave" value="לא" style="width: 70px"
                                    class="btnClassRed" onclick="javascript:viewYesNo()" />
                            </td>
                        </tr>
                    </table>
                </div>
        </div>
        <script>
            function viewYesNo() {

                var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                if (divReject.style.display == 'none')
                    divReject.style.display = 'inline';
                else
                    divReject.style.display = 'none';
            }
        </script>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

