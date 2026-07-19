<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintVisitsHosp.ascx.cs" Inherits="Controls_PrintVisitsHosp" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:700px" id=tblTest runat=server dir="rtl">
<tr align=right style="font-family:david;font-weight:bold" >
 <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=right>סוג ביקור</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>ת. קבלה.</td>
   
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>ת. שחרור</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;width:60px">קוד יחידה</td>
     
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:160px" align=right>
        שם יחידה</td>
  <td style="border-right: black 1px solid; border-top: black 1px solid;width:90px" align=center>
       מספר קבלה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>
        ת. כניסה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>
        ת. יציאה</td>
   
</tr>

<tr>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
  
</tr></table>
<div style="direction:rtl;width:700px" id=divGrid runat=server>


<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" GridLines=Both
                  HorizontalAlign="Right" Width="700px" BorderStyle=Solid BorderWidth=1px BorderColor=Black >
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                  <asp:BoundField HeaderText="סוג ביקור" DataField="SystemCodeDesc">
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=70px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                     <asp:BoundField DataField="EntranceDate" HeaderText="ת. קבלה" 
                          DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   
                   
                      <asp:BoundField DataField="ExitDate" HeaderText="ת. שחרור"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                     <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה">
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  Width=60px BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                
                                      <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה" >
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=130px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                 
                    <asp:BoundField DataField="VisitNumber" HeaderText="מספר קבלה" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Center" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    
                      <asp:BoundField DataField="EntranceDateUNit" HeaderText="ת. כניסה" 
                          DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   
                   
                      <asp:BoundField DataField="ExitDateUNit" HeaderText="ת. יציאה"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      
                </Columns>
             
            </asp:GridView>
    
              
  
</div>


<table width=100%>
	    <tr>
	        <td style="height:20px"></td>
	    </tr>
	</table>
    </center>