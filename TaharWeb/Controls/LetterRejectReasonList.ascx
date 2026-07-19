<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetterRejectReasonList.ascx.cs" Inherits="Controls_LetterRejectReasonList" %>

<table cellspacing="0" width="500px" border="0"  style="font-family:david;" id=tblTest runat=server dir=rtl>
<tr align=right style="" >
<td style="width:20px">1. 
</td>
    <td style="width:480px">סיבה ראשונה</td>
   
</tr>
<tr align=right>
<td >2.</td>
<td >סיבה שניה</td>

</tr>
<tr align=right>
<td >3.</td>
<td >סיבה שלישית</td>

</tr></table>
<div style="text-align:right;padding-right:70px">

<asp:DataList ID=grdResult runat=server RepeatDirection=Vertical RepeatLayout=Table >
<ItemTemplate>
    <span style="width:20px;vertical-align:top"><%# DataBinder.Eval(Container.DataItem, "AutoRowID") %>.</span>
    <span style="width:480px"><%# DataBinder.Eval(Container.DataItem, "ReasonDescLetterHTML")%>.</span>
</ItemTemplate>
</asp:DataList>
</div>
