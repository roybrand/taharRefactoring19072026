<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DTMCancelWin.ascx.cs" Inherits="Controls_DTMCancelWin" %>

<head>
    <style type="text/css">
        .btnClassGreen
        {}
    </style>
</head>

<table width=400px >
<tr style="height:40px" valign=middle>
 <td class="MapFather">סיבת ביטול</td>
 <td dir=rtl style="width:200px" align=right><asp:DropDownList ID=sltReasons runat=server Width=98%></asp:DropDownList></td>
   
</tr>
 <tr>
                    <td valign=top class=MapFather><asp:Label ID=lblRejectComments runat=server> הזן הערה לדחיה</asp:Label>  </td>
                        
                    <td>
                    <asp:TextBox ID=inpCancelComments runat=server CssClass=InputTextClass TextMode=MultiLine Rows=3 Width=250px MaxLength=100></asp:TextBox> 
                    </td>
                    </tr>
<tr>
<td colspan=2 align=center>
        <asp:Button runat=server id=btnDelete Text="בטל דרישת תשלום" Width=114px  
            CssClass=btnClassGreen onclick="btnDelete_Click"   />
                             &nbsp; &nbsp; &nbsp;
          <input type=button value="יציאה" onclick="javascript:CloseDeleteWin()" Class=btnClassRed style="Width:90px" />
   
       
    </td>
    
</tr>
</table>