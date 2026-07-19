<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestAddtionalRequests.ascx.cs" Inherits="Controls_PrintRequestAddtionalRequests" %>
<table style="width:935px;" border=0>
    <tr>
                            <td colspan=7 style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td colspan=7 align=right  class="HeaderPass" >בקשות נוספות למטופל</td>
                        </tr>
                        <tr>
                            <td colspan=7 style="height:5px;font-size:5px"></td>
                        </tr>
        
        <tr>
            <td  valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין בקשות נוספות</asp:Label></td>
        </tr>
        
        <tr>
            <td align=right valign=top>
           
               <asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" 
                  HorizontalAlign="Right" Width="850px" 
                DataKeyNames="RequestID" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:BoundField DataField="FullRequestNumber" HeaderText="בקשה" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=50px  />
                    </asp:BoundField >
                   
                     <asp:BoundField DataField="RequestCreateDate" HeaderText="תאריך" 
                         DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=160px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                         >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                
                    
                     <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
               
                   
                </Columns>
             
            </asp:GridView>
            </td>
        </tr>
        </table>