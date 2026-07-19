<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestDeptsInfo.ascx.cs" Inherits="Controls_PrintRequestDeptsInfo"  %>
<asp:UpdatePanel runat=server ID=pnlDebtsInfo>
<ContentTemplate>
 <table style="width:935px;height:100%;" border=0 cellpadding=0 cellspacing=0>
   
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="height:170px;width:935px" dir=rtl>
                <tr>
                    <td valign=top>
                        <table cellpadding=0 cellspacing=0 width=100% >
                        <tr>
                            <td  style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td align=right  class="HeaderPass" >חובות</td>
                        </tr>
                        <tr>
                            <td  style="height:5px;font-size:5px"></td>
                        </tr>
                           <tr>
            <td style="height:30px" valign=middle align=right ><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין חובות לגורם המבקש</asp:Label></td>
         </tr>
        
        <tr>
            <td align=right valign=top >
                 <asp:GridView ID="grdResult" runat="server"  AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" HorizontalAlign="Right" Width="935px">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   
                     <asp:BoundField DataField="TizkoretDate" HeaderText="ת. דרישת תשלום" 
                        SortExpression="TizkoretDate"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="FullPaceintName" HeaderText="מבוטח" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=160px />
                    </asp:BoundField >
                      <asp:BoundField DataField="PaymentDesc" HeaderText="סוג עלות" 
                        SortExpression="PaymentDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField  HeaderText="עלות" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                      <asp:BoundField  HeaderText="מקדמה" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                      <asp:BoundField  HeaderText="לתשלום" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                     
                
                   
                  
                </Columns>
              
            </asp:GridView>
            </td>
           
        </tr>
   
   
        </table>
        </ContentTemplate>
        </asp:UpdatePanel>