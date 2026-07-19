<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LettersForRequest.aspx.cs" Inherits="MainSite_LettersForRequest" Theme="MainSite" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtool" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>מכתבים שנשלחו</title>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
</head>
<body dir="rtl">
    <form id="lettersForm" runat="server">
        <ajaxtool:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </ajaxtool:ToolkitScriptManager>

        <asp:UpdatePanel ID="pnlUpdateLetters" runat="server">
            <ContentTemplate>
                <table style="width: 100%; height: 100%;" border="0">
                    <tr>
                        <td>
                            <asp:GridView ID="grdLetters" runat="server" PageSize="6" DataKeyNames="RowID,LetterFileName,OT_GUID"
                                CssClass="MapFather" HorizontalAlign="Center" AutoGenerateColumns="False" OnRowDataBound="grdLetters_RowDataBound">
                                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                                <Columns>
                                    <asp:BoundField DataField="CreateDate" HeaderText="ת. יצירה"
                                        ReadOnly="true" DataFormatString="{0:HH:mm dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="LetterName" HeaderText="סוג מכתב"></asp:BoundField>

                                    <asp:TemplateField HeaderText="הדפס">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkLetter" runat="server" Text="הדפס" CssClass="lnkNewsHead" Target=""></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
                                <AlternatingRowStyle BackColor="#d1dbf3" />
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Button runat="server" ID="btnExit" Text="יציאה" Width="80px"
                                CssClass="btnClassRed"
                                OnClientClick="if(parent.parent!=null) parent.parent.GB_hide();" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
