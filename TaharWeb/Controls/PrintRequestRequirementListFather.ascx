<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestRequirementListFather.ascx.cs" Inherits="Controls_PrintRequestRequirementListFather" %>
<table style="width:935px;" border=0>
    <tr>
                            <td  style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td  align=right  class="HeaderPass" >רשימת דרישות</td>
                        </tr>
                        <tr>
                            <td  style="height:5px;font-size:5px"></td>
                        </tr>
        
        <tr>
            <td style="height:20px" valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין דרישות לבקשה</asp:Label></td>
        </tr>
        
        <tr>
            <td align=right valign=top>
            <asp:Literal ID=ltrRows runat=server></asp:Literal>
       
            </td>
        </tr>
        </table>