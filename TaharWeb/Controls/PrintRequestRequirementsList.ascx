<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestRequirementsList.ascx.cs" Inherits="Controls_PrintRequestRequirementsList" %>
<table style="width:100%;" border=0>
    <tr>
                            <td  style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td align=right  class="HeaderPass" >רשימת דרישות</td>
                        </tr>
                        <tr>
                            <td  style="height:5px;font-size:5px"></td>
                        </tr>
        
        <tr>
            <td style="height:20px" valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין דרישות לבקשה</asp:Label></td>
        </tr>
        
        <tr>
            <td align=right valign=top>
           
                 <asp:GridView ID="grdResult" runat="server" 
                AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Right" Width="700px"  >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                   
                     <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=180px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" Visible=false
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                    
                      <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך" 
                        SortExpression="FileFromDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                   
                     <asp:BoundField DataField="FileToDate" HeaderText="עד תאריך" 
                        SortExpression="FileToDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" 
                        SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=120px/>
                    </asp:BoundField >
                       <asp:BoundField   HeaderText="" Visible=false>
                     <HeaderStyle   HorizontalAlign="Center"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=40px/>
                    </asp:BoundField >
                      <asp:BoundField  HeaderText="מקליד"  DataField="UpdateUserName" SortExpression="UpdateUserName" Visible=false>
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                     
                   
                   
                  
                </Columns>
               
            </asp:GridView>
            </td>
        </tr>
        </table>
