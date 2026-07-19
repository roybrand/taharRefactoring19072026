<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestDeleteWin.ascx.cs" Inherits="Controls_RequestDeleteWin" %>
<table width=300px >
<tr style="height:40px" valign=middle>
 <td class="MapFather">סיבת ביטול</td>
 <td dir=rtl style="width:200px" align=right><asp:DropDownList ID=sltReasons runat=server Width=98%></asp:DropDownList></td>
   
</tr>
<tr>
<td colspan=2 align=center>
        <asp:Button runat=server id=btnDelete Text="בטל בקשה" Width=90px  CssClass=btnClassGreen onclick="btnDelete_Click"   />
                             &nbsp; &nbsp; &nbsp;
          <input type=button value="יציאה" onclick="javascript:CloseDeleteWin()" Class=btnClassRed style="Width:90px" />
   
       
    </td>
    
</tr>
</table>
