<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LetterMerukazGrid.ascx.cs" Inherits="Controls_LetterMerukazGrid" %>



<table cellspacing="0" width="700px" border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
<td style="border-right: black 1px solid; border-top: black 1px solid;width:200px">גורם מבקש</td>
<td style="border-right: black 1px solid; border-top: black 1px solid;width:200px">סוג תיק</td>
<td style="border-right: black 1px solid; border-top: black 1px solid;width:200px">שם מטופל</td>

<td style="border-right: black 1px solid; border-top: black 1px solid;width:100px">ת.ז</td>
</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
</tr>
<tr>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>

<td style="border-right: black 1px solid; border-top: black 1px solid"><br/></td>
</tr></table>
<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" 
                  HorizontalAlign="Right" Width="700px" >
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                
                             <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=200px />
                    </asp:BoundField >
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק"  >
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle HorizontalAlign="Right" Width=200px />
                    </asp:BoundField >
                
                 <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=200px  />
                    </asp:BoundField >
                   
                  
                    
                </Columns>
             
            </asp:GridView>
<table width=100%>
	    <tr>
	        <td style="height:50px"></td>
	    </tr>
	</table>