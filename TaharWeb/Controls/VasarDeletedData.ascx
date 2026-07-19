<%@ Control Language="C#" AutoEventWireup="true" CodeFile="VasarDeletedData.ascx.cs" Inherits="Controls_VasarDeletedData" %>
<style>
.closeButton {
    position: absolute;
    top: 10px;
    right: 10px;
    cursor: pointer;
    font-size: 20px;
    background-color: transparent;
    border: none;
    color: red;
}
</style>

 <table width=820px >
     <tr>
        <td align="center" style="height:25px" valign="middle" >
            <button id="closeButton" class="closeButton" onclick="ClosePopup()">X</button>
           
        </td>
    </tr>

     <tr>
         <td align="center" style="height:25px" valign="middle" ><asp:Label ID="lblHeader" runat="server" CssClass="NewsHead" ForeColor="Red">שימו לב, קיימות חסימות וס''ר למטופל</asp:Label></td>

     </tr>
            <tr>
                    <td valign=top dir=rtl class="tdpanelClass">
                     <table width=800px cellpadding=2 cellspacing=2>
                            <tr align=right>
                                 <td style="width:80px">
                                    <asp:Label ID="lblTZNUmber" runat="server" CssClass="MapFather">ת.ז. מטופל</asp:Label>
                                </td>
                                <td dir=rtl style="width:110px">
                                    <asp:Label ID="inpTZNUmber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               <td style="width:80px">
                                    <asp:Label ID="lblName" runat="server" CssClass="MapFather">שם מטופל</asp:Label>
                                </td>
                                <td dir=rtl style="width:130px">
                                    <asp:Label ID="inpName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td >
                                    
                                </td>
                               
                               
                            </tr>
                       
                        </table>
                    </td>
                </tr>
     <tr>
         <td valign="top" style="height:270px">
             
<asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 
                HorizontalAlign="Center" PageSize="6" Width="800px" >
                <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
                <Columns>
                
                  
                     <asp:BoundField DataField="BLOCK_TYPE" HeaderText="סוג חסימה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                       <asp:BoundField DataField="START_DATE" HeaderText="ת. התחלת חסימה" 
                       ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >        
                      <asp:BoundField DataField="END_DATE" HeaderText="ת. סיום חסימה" 
                       ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >        
                     <asp:BoundField DataField="AUTHORIZED_NAME" HeaderText="שם גורם מורשה"  >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                      <asp:BoundField DataField="AUTHORIZED_ADDRESS" HeaderText="כתובת גורם מורשה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=120px/>
                    </asp:BoundField >
                     
                     <asp:BoundField DataField="COMMENTS" HeaderText="הערה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                    <asp:BoundField DataField="REQUESTOR_ID" HeaderText="ת.ז. גורם מבקש"   >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=90px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="REQUESTOE_NAME" HeaderText="שם גורם מבקש" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=90px/>
                    </asp:BoundField >
                                    
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>

         </td>

     </tr>
     <tr>
         <td align="center">
              <table cellpadding=2 cellspacing=2 dir=ltr width="300px">
        
                <tr>
                    <td><asp:Button  id=btnExit style="width:120px" Text="אין צורך לבטל וס''ר" 
                            runat=server class="btnClassRed" 
                            onclick="btnExit_Click"      />
                           </td>
                    <td>
                             <asp:Button runat=server id=btnVasarDelete Text="ביטול וס''ר" Width=120px 
                            CssClass=btnClassGreen OnClientClick="return CheckDelete()"
                            TabIndex="1" OnClick="btnVasarDelete_Click"  />
                            </td>
                   
                </tr>
                </table>

         </td>

     </tr>
        </table>

<script>
    function CheckDelete() {
       
             var r = confirm("האם ברצונך לבטל את הוס''ר");
             return r;

     }
    function ClosePopup() {
        var newWindow = window.open('', '_self');
        newWindow.close();
    }

</script>
