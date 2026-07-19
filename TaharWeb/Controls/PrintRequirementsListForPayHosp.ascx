<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsListForPayHosp.ascx.cs" Inherits="Controls_PrintRequirementsListForPayHosp" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:720px" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
 <td style="border-right: black 1px solid; border-top: black 1px solid;width:150px" align=right>שם מטופל</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:90px" align=right>ת.ז.</td>
   
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>אסמכתא</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;width:200px">סוג תיק</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>תאריך דרישה</td>
       
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>
        לתשלום</td>
  
</tr>
<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>

<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
</tr>
<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
</tr></table>
<div style="direction:rtl;width:710px" id=divGrid runat=server>


<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" GridLines=Both
                  HorizontalAlign="Right" Width="710px" BorderStyle=Solid BorderWidth=1px BorderColor=Black  DataKeyNames="RemainToPay">
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=150px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   
                   
                       <asp:BoundField DataField="RequesterSimuhin" HeaderText="אסמכתא" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  Width=170px BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                
                <asp:BoundField DataField="RequestCreateDate" HeaderText="תאריך דרישה" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                 
                    <asp:BoundField DataField="RemainToPay" HeaderText="לתשלום" DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                                     
                </Columns>
             
            </asp:GridView>
    
              
  
</div>
<div style="direction:rtl;width:710px" >
<table cellspacing="0"  border="0" style="width:710px" id=tblTotal runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
   
    <td  align=left>סה"כ לתשלום: </td>
    <td style="width:100px" align=center><asp:Label ID=lblTotal runat=server></asp:Label>&nbsp;ש"ח</td>
</tr>
</table>
</div>
<div style="text-align:right;padding-top:10px;padding-right:40px">
    <asp:Label ID=lblFileNotExists runat=server Text="** בדרישות ,בהן לא קיים מידע, החיוב הוא עבור חיפוש בלבד" Visible=false></asp:Label>
</div>

<table width=100%>
	    <tr>
	        <td style="height:20px"></td>
	    </tr>
	</table>
    </center>