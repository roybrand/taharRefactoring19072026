<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetterRequirementsForOrderList.ascx.cs" Inherits="Controls_LetterRequirementsForOrderList" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
  
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px">ת.ז</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:110px">שם מבוטח</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;">סוג תיק</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>גורם מבקש</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>הופק ל</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>הערות</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>דחיפות</td>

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
<tr>
<td colspan=3></td>

<td style="border-right: black 1px solid;border-left: black 1px solid; border-top: black 1px solid;font-weight:bold">מתאריך</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid;font-weight:bold">עד תאריך</td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>



</tr></table>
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
                        <ItemStyle  HorizontalAlign="Right" Width=90px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=90px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle HorizontalAlign="Right" Font-Bold=false  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                
                <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FileToDate" HeaderText="עד תאריך" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                    <asp:BoundField DataField="CommentToUnit" HeaderText="הערות" >
                     <HeaderStyle   HorizontalAlign="Right" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                   <asp:BoundField DataField="UrgenDate" HeaderText="דחיפות" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=true BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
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