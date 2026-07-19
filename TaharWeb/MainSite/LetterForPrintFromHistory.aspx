<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LetterForPrintFromHistory.aspx.cs" Inherits="MainSite_LetterForPrintFromHistory" Theme="PrintSite"%>


<html >
<head id="Head1" runat="server">
    <title>הדפסת מכתב</title>
</head>
<body style="margin:0px">
    <form id="form1" runat="server">
    
    <table style="width:670px;height:100%;" border=0 cellpadding=0 cellspacing=0>
    <tr>
        <td style="height:30px;padding-left:15px"><a href="javascript:window.print()"><img src="../SitePics/printer.gif" class="print_button" style="border-style:none" /></a>&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:LinkButton 
                runat=server id=btnSend Text="שליחת אימייל" Width=110px 
                            CssClass=lnkNewsHead onclick="btnSave_Click" TabIndex="1" />
                             <asp:LinkButton 
                runat=server id=btnFaxSend Text="שליחת פקס" Width=110px 
                            CssClass=lnkNewsHead  TabIndex="2" 
                onclick="btnFaxSend_Click" />
            <asp:Button 
                runat=server id=btnSend0 Text="שלח" Width=80px 
                            CssClass=btnPDF  TabIndex="1" Visible=false/></td>
    </tr>
    <tr>
        <td  valign=top  >
        <asp:Literal ID=ltrLetterBody runat=server></asp:Literal>
        </td>
        </tr>
        </table>
    
    
   <%-- <script>
        window.print();
    </script>--%>
    
    
    
    </form>
</body>
</html>
