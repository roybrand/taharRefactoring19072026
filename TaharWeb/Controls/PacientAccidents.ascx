<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PacientAccidents.ascx.cs" Inherits="Controls_PacientAccidents" %>
<br />
<center>
    <asp:Label runat=server id=lblMessage CssClass=NewsHeadUrgen >אין תאונות להצגה</asp:Label>
</center>
<asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 
                HorizontalAlign="Center" PageSize="6" Width="450px" DataKeyNames="AccidentID">
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                 <asp:BoundField DataField="AccidentDate" HeaderText="ת. תאונה" 
                       ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                  
                     <asp:BoundField DataField="TypeDesc" HeaderText="סוג תאונה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                              
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                       >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                      <asp:BoundField DataField="PoliceConfirm" HeaderText="אישור משטרה" 
                         >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=60px/>
                    </asp:BoundField >
                     
                     <asp:BoundField DataField="PoliceConfirm" HeaderText="הכרה ביטוח לאומי" 
                         >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=60px/>
                    </asp:BoundField >
                    <asp:BoundField DataField="PoliceConfirm" HeaderText="אישור ביטוח לאומי" 
                         >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=60px/>
                    </asp:BoundField >
                                    
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>

