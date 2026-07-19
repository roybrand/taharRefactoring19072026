<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetterSonsRequirementsForOrderList.ascx.cs" Inherits="Controls_LetterSonsRequirementsForOrderList" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid" id=tblTest runat=server dir=rtl>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
  
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px">ת.ז</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:110px">שם מטופל</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;">סוגי טפסים</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>מספר קבלה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>יחידה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>ת. כניסה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>ת. יציאה</td>

</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid;border-bottom: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid;border-bottom: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid;border-bottom: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid">&nbsp;</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

</tr>
</table>
<div style="direction:rtl;width:660px;float:left;padding-top:20px;margin-left:10px">

<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" GridLines=Both
                  HorizontalAlign="Right" Width="660px" BorderStyle=Solid BorderWidth=1px BorderColor=Black>
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                 
                   <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג טפסים" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="KabalNumber" HeaderText="מספר קבלה" >
                     <HeaderStyle   HorizontalAlign="Right" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="UnitDesc" HeaderText="יחידה"  >
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                <asp:BoundField DataField="FileFromDate" HeaderText="ת. כניסה" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FileToDate" HeaderText="ת. יציאה" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                 
                   
                    
                </Columns>
             
            </asp:GridView>

</div>
<table width=660px>
	    <tr>
	        <td style="height:50px"></td>
	    </tr>
	</table>
    </center>