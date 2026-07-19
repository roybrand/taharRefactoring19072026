<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LetterForMultiplePrint.aspx.cs" Inherits="MainSite_LetterForMultiplePrint" %>


<html>
<head id="Head1" runat="server">
    <title>הדפסת מכתב</title>
    <link rel="stylesheet" href="../App_Themes/PrintingStyle/StyleSheet.css" type="text/css" media="print" />
    <style type="text/css">
@media print{
  body{ background-color:#FFFFFF; background-image:none; color:#000000 }
  #header{ display:none;}
  #footer{ display:none;}
  #contentarea{ height:100%;}
}
</style>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
</head>
<body style="margin:0px">
    <form id="form1" runat="server">
    <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
    <table style="width:670px;height:100%;" border=0 cellpadding=0 cellspacing=0>
   
    <tr>
        <td  valign=top id="contentarea" runat=server >
            <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
        <asp:Literal ID=ltrLetterBody runat=server></asp:Literal>
        </td>
        </tr>
      </table>

    </form>
</body>
</html>