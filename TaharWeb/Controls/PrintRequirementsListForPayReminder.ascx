<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsListForPayReminder.ascx.cs" Inherits="Controls_PrintRequirementsListForPayReminder" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:720px" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
   <td style="border-right: black 1px solid; border-top: black 1px solid;width:90px" align=right>שם מטופל</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>ת.ז.</td>
     <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>ת. דרישת תשלום</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=right>אסמכתא</td>
     <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>יחידה</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;width:140px">סוג תיק</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=center>עלות</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=center>שולמה מקדמה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=center>סה"כ לתשלום</td>
  
</tr>
<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
</tr>
<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
</tr></table>
<div style="direction:rtl;width:90%">

<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" GridLines=Both
                  HorizontalAlign="Right" Width="700px" BorderStyle=Solid BorderWidth=1px BorderColor=Black DataKeyNames="RemainToPay">
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=90px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField>
                   <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField  DataField="SendpayDate" HeaderText="ת. דרישת תשלום" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    
                   <asp:BoundField DataField="RequesterSimuhin" HeaderText="אסמכתא" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  Width=90px BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                
                   <asp:BoundField DataField="CostAfterDiscount" HeaderText="עלות" DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=60px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="Payed" HeaderText="שולמה מקדמה" DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=60px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="RemainToPay" HeaderText="סה''כ לתשלום" DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=70px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                                     
                </Columns>
                
            </asp:GridView>
            
           
          
        
</div>
<div style="direction:rtl;width:700px">
  <table cellspacing="0"  border="0" style="width:700px" id=tblTotal runat=server> 
                   <tr align=right style="font-family:david;font-weight:bold" >
   
                      <td  align=left>סה"כ לתשלום: </td>
                        <td style="width:90px" align=center><asp:Label ID=lblTotal runat=server></asp:Label>&nbsp;ש"ח</td>
                  </tr>
               </table>
               </div>
<table width=100%>
	    <tr>
	        <td style="height:20px"></td>
	    </tr>
	</table>
    </center>