<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsForPayDtm.ascx.cs" Inherits="Controls_PrintRequirementsForPayDatam" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:720px" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
      <td style="border-right: black 1px solid; border-top: black 1px solid;width:100px">ת.ז</td>
               <td style="border-right: black 1px solid; border-top: black 1px solid;width:110px">שם מבוטח</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:90px" align=center>מס' דרישה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>ת. בקשה</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;width:170px">סוג תיק</td>
        <td style="border-right: black 1px solid; border-top: black 1px solid;width:70px" align=center>% הנחה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>עלות דרישה</td>
  
</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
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
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

</tr></table>
<div style="direction:ltr;width:790px">


<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" 
                  HorizontalAlign="Right" Width="790px" >
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Center" />
                <Columns>
                       <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל">
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                      <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                      <asp:BoundField DataField="RequestNumber" HeaderText="מס' בקשה" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                          <asp:BoundField DataField="RequestCreateDate" HeaderText="ת. בקשה" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=170px  />
                    </asp:BoundField >
                           <asp:BoundField DataField="DiscountPersent" HeaderText="% הנחה" 
                        ReadOnly=true>
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=70px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="MainTarifCost" HeaderText="עלות דרישה" 
                        ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
             
                </Columns>
             
            </asp:GridView>

</div>
<table width=100%>
	    <tr>
	        <td style="height:50px"></td>
	    </tr>
	</table>
    </center>