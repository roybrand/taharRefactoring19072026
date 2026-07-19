<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RiskAnalisysValidateData.aspx.cs" Inherits="MainSite_RiskAnalisysValidateData" Theme="MainSite"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table border="0" cellpadding="0" cellspacing="0" width=100%>
            <tr>
                <td align=center>
                    <asp:Label ID=lblMessage runat=server CssClass="MapFatherRed"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align=center>
                    <asp:Button ID="btnSearch" runat="server" Text="הרצת תהליך" 
                                         CssClass=btnClassGreen Width=100px onclick="btnSearch_Click" TabIndex=15/>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
