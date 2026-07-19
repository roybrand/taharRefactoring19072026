<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsWaitng.ascx.cs" Inherits="Controls_PrintRequirementsWaitng" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:720px" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
 
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>מס' דרישה</td>
       <td style="border-right: black 1px solid; border-top: black 1px solid;width:100px">סוג תיק</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>יחידה</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>שם רופא</td>
       
  
</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

</tr>
<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

</tr></table>
<div style="text-align:right;padding-top:10px;padding-right:40px">
    <asp:Label ID=lblFileNotExists runat=server Text="*לתשומת לבכם, אנו ממתינים לתיעוד נוסף:" Visible=false></asp:Label>
</div>
<div style="direction:rtl;width:710px" id=divGrid runat=server>


<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" GridLines=Both
                  HorizontalAlign="Right" Width="710px" BorderStyle=Solid BorderWidth=1px BorderColor=Black  DataKeyNames="PrevInnerStatusDesc">
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                 
                     <asp:BoundField DataField="FullRequirementNumber" HeaderText="מס' דרישה" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                 
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  Width=150px BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                
                <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      <asp:BoundField DataField="DoctorName" HeaderText="שם רופא" >
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=120px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      <asp:BoundField DataField="Payed" HeaderText="מקדמה" DataFormatString="{0:N}" Visible=false>
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    
                                     
                </Columns>
             
            </asp:GridView>
    
              
  
</div>
<div style="text-align:right;padding-top:10px;padding-right:40px">
    <asp:Label ID=lblFooter runat=server Text="במידה ואין לכם צורך בתיק/ים הנוסף/ים, נא לשלוח הודעת ביטול" Visible=false></asp:Label>
</div>


<table width=100%>
	    <tr>
	        <td style="height:20px"></td>
	    </tr>
	</table>
    </center>