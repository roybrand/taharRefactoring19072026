<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LetterForPrint.aspx.cs" Inherits="MainSite_LetterForPrint" EnableEventValidation = "false" Theme="PrintSite"%>

<html>
<head runat="server">
    <title>הדפסת מכתב</title>
    <link rel="stylesheet" href="../App_Themes/PrintingStyle/StyleSheet.css" type="text/css" media="print" />
    <style type="text/css">
@media print {
  @page {
    margin: 10mm;
  }

  html, body, form {
    margin: 0 !important;
    padding: 0 !important;
  }

  .no-print {
    display: none !important;
  }

  #contentarea {
    height: auto !important;
    overflow: visible !important;
  }

  .letter29-print-fix #contentarea p {
    margin: 4px 0 !important;
  }

  .letter29-print-fix #contentarea div {
    margin-top: 0 !important;
    margin-bottom: 0 !important;
  }

}
</style>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
</head>
<body id="bodyTag" runat="server" style="margin:0px">
    <form id="form1" runat="server">
    <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
    <table style="width:670px;" border=0 cellpadding=0 cellspacing=0>
    <tr class="no-print">
        <td style="height:30px;padding-left:15px"><a href="javascript:window.print()"><img src="../SitePics/printer.gif"
            class="print_button" style="border-style:none" /></a>&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:LinkButton 
                runat=server id=btnSend Text="שליחת אימייל" Width=110px 
                            CssClass=lnkNewsHead onclick="btnSave_Click" TabIndex="1" />
                             <asp:LinkButton 
                runat=server id=btnFaxSend Text="שליחת פקס" Width=110px 
                            CssClass=lnkNewsHead  TabIndex="2" 
                onclick="btnFaxSend_Click" />
<span style="padding-bottom:20px;"><asp:ImageButton 
                runat=server id=btnSend0 Text="שלח" 
                            CssClass=btnPDF onclick="btnSend0_Click" TabIndex="1" Visible=true ImageAlign="Middle" ImageUrl="~/SitePics/pdf.png"/></span></td>
    </tr>
    <tr>
        <td  valign=top id="contentarea" runat=server >
      
        <asp:Literal ID=ltrLetterBody runat=server></asp:Literal>
        </td>
        </tr>
        </table>
<script type="text/javascript">
    function RefreshParent() { if (window.opener != null && window.opener.RefreshData != null) { window.opener.RefreshData(); } }
    </script>
    
    <asp:Literal ID=ltrPrintScript runat=server></asp:Literal>
    
    </form>
</body>
</html>
