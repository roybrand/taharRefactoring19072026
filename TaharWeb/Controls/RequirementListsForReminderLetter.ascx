<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequirementListsForReminderLetter.ascx.cs" Inherits="Controls_RequirementListsForReminderLetter" %>
<center>
<table cellspacing="0"  border="0"  style="border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid; border-bottom: black 1px solid;width:790px" id=tblTest runat=server>
<tr align=right style="font-family:david;font-weight:bold" dir=rtl>
    <td style="border-right: black 1px solid; border-top: black 1px solid;">הערה</td>

    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>ת. הגעה צפוי מיחידה</td>
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>תאריך הזמנה</td>
    
    <td style="border-right: black 1px solid; border-top: black 1px solid;width:150px">סוג תיק</td>
<td style="border-right: black 1px solid; border-top: black 1px solid;width:80px" align=center>ת. בקשה</td>
<td style="border-right: black 1px solid; border-top: black 1px solid;width:90px" align=center>מס' דרישה</td>
 <td style="border-right: black 1px solid; border-top: black 1px solid;width:110px">שם מבוטח</td>
 <td style="border-right: black 1px solid; border-top: black 1px solid;width:90px">ת.ז</td>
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
</tr></table>
<div style="direction:ltr;width:790px">


<asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" 
                  HorizontalAlign="Right" Width="790px" >
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Center" />
                <Columns>
                     <asp:BoundField DataField="CommentToUnit" HeaderText="הערות" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                             <asp:BoundField DataField="ClientRecievingDate" HeaderText="ת. הגעה צפוי מיחידה" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                             <asp:BoundField DataField="OrderFileDate" HeaderText="ת. הזמנת תיק" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px  />
                    </asp:BoundField >
                    
           
                            <asp:BoundField DataField="RequestCreateDate" HeaderText="ת. בקשה" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px  />
                    </asp:BoundField >
                       <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                         >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                         >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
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