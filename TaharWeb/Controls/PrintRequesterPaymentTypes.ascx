<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequesterPaymentTypes.ascx.cs" Inherits="Controls_PrintRequesterPaymentTypes" %>

<table cellspacing="0" width="500px" border="0"  style="font-family:david;" id=tblTest runat=server dir=rtl>
<tr align=right style="" >
<td style="width:20px">1. 
</td>
    <td style="width:480px">אמצעי תשלום ראשון</td>
   
</tr>
<tr align=right>
<td >2.</td>
<td >אמצעי תשלום שני</td>

</tr>
<tr align=right>
<td >3.</td>
<td >אמצעי תשלום שלישי</td>

</tr></table>
<div style="text-align:right;padding-right:70px">

<asp:DataList ID=grdResult runat=server RepeatDirection=Vertical RepeatLayout=Table >
<ItemTemplate>
    <span style="width:20px"><%# DataBinder.Eval(Container.DataItem, "AutoRowID") %>.</span>
    <span style="width:480px"><%# DataBinder.Eval(Container.DataItem, "PaymentDescLetter")%>.</span>
</ItemTemplate>
</asp:DataList>
</div>