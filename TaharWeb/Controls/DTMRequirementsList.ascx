<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DTMRequirementsList.ascx.cs" Inherits="Controls_DTMRequirementsList" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
      
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px">שם מטופל</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px">ת.ז</td>    
    <td style="border-right: black 1px solid; border-top: black 1px solid;display:none">תאריך דרישה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>אסמכתא</td>
     <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>מס' דרישה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=right>מחוז</td>
      <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>יחידה</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;" align=right>שם רופא</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>סוג תיק</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>יתרה לתשלום</td>

</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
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
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

</tr></table>
<div style="direction:rtl;width:700px;">

    <asp:GridView ID="grdResult" runat="server"
            AutoGenerateColumns="False" CssClass="MapFather"
            HorizontalAlign="Right" Width="700px" BorderStyle=Solid 
        BorderWidth=1px BorderColor=Black  
        DataKeyNames="RemainToPay,PrevPresentinPayLetter,PrevInnerStatusDesc">
        <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
        <Columns>                 
            <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" >
                <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                <ItemStyle  HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
            </asp:BoundField >
            <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
            </asp:BoundField >                     
            <asp:BoundField DataField="RequestCreateDate" HeaderText="תאריך דרישה" 
                DataFormatString="{0:dd/MM/yyyy}" Visible=false>
                <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
            </asp:BoundField >
            <asp:BoundField DataField="RequesterSimuhin" HeaderText="אסמכתא" >
                <HeaderStyle   HorizontalAlign="Right" BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
            </asp:BoundField >
              <asp:BoundField DataField="FullRequirementNumber" HeaderText="מס' דרישה" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      <asp:BoundField DataField="MosadName" HeaderText="מחוז" >
                     <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
            <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" >
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
                      <asp:BoundField DataField="DoctorName" HeaderText="שם רופא" >
                     <HeaderStyle   HorizontalAlign="Center"  BorderStyle=Solid BorderWidth=1px BorderColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px Font-Bold=false BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                    </asp:BoundField >
            <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" >
                <HeaderStyle   HorizontalAlign="Right"  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
                <ItemStyle HorizontalAlign="Right" Font-Bold=false  BorderStyle=Solid BorderWidth=1px BorderColor=Black/>
            </asp:BoundField >                
            <asp:TemplateField HeaderText="יתרה לתשלום">
               
                <ItemTemplate>
                    <span dir=ltr><asp:Label ID="Label1" runat="server" Text='<%# Bind("RemainToPay") %>'></asp:Label></span>
                </ItemTemplate>
                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" 
                    HorizontalAlign="Right" />
                <ItemStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" 
                    CssClass="MapFather" Font-Bold="False" HorizontalAlign="Right" Width="80px" />
            </asp:TemplateField>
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
    <asp:Label ID=lblFileNotExists runat=server Text="** בדרישות ,בהן לא קיים מידע, החיוב הוא עבור חיפוש בלבד"></asp:Label>
</div>

<table width=100%>
	    <tr>
	        <td style="height:10px"></td>
	    </tr>
	</table>
    </center>