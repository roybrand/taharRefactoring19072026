<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BLOrderRowsList.ascx.cs" Inherits="Controls_BLOrderRowsList" %>

     <table style="width:920px;height:130px" border=0 dir="rtl">
     <tr >
        <td style="height:20px">
            <table width=100% style="height:20px">
            <tr>
                 <td align="right">
                        <asp:Label ID="lblOrderNumberOnline" runat="server" CssClass="MapFatherBlue">מספר הזמנה און ליין : </asp:Label></td>
             <td  valign=top align="right" style="width:180px"><asp:Label ID=lblOrderIDClalit CssClass=MapFatherBlue runat=server > מספר הזמנה כללית : </asp:Label></td>
              <td  valign=top align="right" style="width:180px"><asp:Label ID=lblOrderProps CssClass=MapFatherBlue runat=server > מספר הזמנה ביטוח לאומי : </asp:Label></td>
              <td  valign=top align="right" style="width:180px"><asp:Label ID=lblOrderRowProps CssClass=MapFatherBlue runat=server >  </asp:Label></td>
                 <td align="right">
                         
                         </td>
                   <td align="left" style="width:170px"><asp:Button runat=server id=btnShareOrder Text="שיתף הזמנה" Width=120px 
                            CssClass=btnClassGreen  TabIndex="15" Enabled="true"  OnClick="btnShareOrder_Click" ToolTip="שיתוף מוסד אחר בטיפול בהזמנה"/>
                       <asp:Label id="lblShareMessage" runat="server" CssClass="MapFatherRed"></asp:Label>
                   </td></tr>
            </table>
        </td>
            
        </tr>
  
        <tr>
            <td align=center valign=top style="height:110px">
         <asp:UpdatePanel ID=pnlGrid runat=server>
            <ContentTemplate>
            <input type="hidden" id="scrollPos" name="ScrollPosOrders" value="0" runat="server"/>
<script type="text/javascript" language="javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandlerOrders);
    function EndRequestHandlerOrders(sender, args) {
        saveScrollPosOrders();
    }
    function saveScrollPosOrders() {
        var Scrollparam = document.getElementById("<%=ScrollPosOrders%>");
     
        if (Scrollparam) {
            var divScroll = document.getElementById("divScrollOrders");
            if (divScroll)
                Scrollparam.value = divScroll.scrollTop;
        }
    }
    function setScrollPosOrders() {
        var Scrollparam = document.getElementById("<%=ScrollPosOrders%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScrollOrders");
            if (divScroll)
                divScroll.scrollTop = Scrollparam.value;
        }
    }
</script>
           
               <div  onscroll="saveScrollPosOrders();" id="divScrollOrders" runat="server" style="width:100%;overflow-y:scroll;height:170px;vertical-align:top">
                 
                   <asp:GridView ID="grdOnlineOrders" runat="server"
                            AllowSorting="false" AutoGenerateColumns="False" CssClass="MapFather"
                            Height="20px"
                            HorizontalAlign="Center" Width="98%"
                            DataKeyNames="OrderRowNumber,OrderNumber">
                            <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                            <Columns>
                                <asp:TemplateField HeaderText="מס' הזמנה" SortExpression="OrderNumber">
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="70px" />
                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrderNumber" runat="server" CssClass="orderNumberText" Text='<%# Eval("OrderNumber") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:BoundField DataField="OrderDate" HeaderText="ת. הזמנה"
                                    SortExpression="OrderDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                    <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="130px" />
                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                    <ItemTemplate>
                                        <div dir="rtl">
                                            <asp:Label ID="lblRequesterName" runat="server" Text='<%# Eval("RequesterName") %>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="מספר שורה" SortExpression="OrderRowNumber">
                                    <HeaderStyle ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="40px" />
                                    <ItemTemplate>

                                        <asp:Label ID="lblOrderRowNumber" runat="server" Text='<%# Eval("OrderRowNumber") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="מומחיות" SortExpression="ClalitFileTypeDesc">
                                    <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="100px" />
                                    <ItemTemplate>
                                        <asp:Label ID="lblClalitFileTypeDesc" runat="server" Text='<%# Eval("ClalitFileTypeDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך"
                                    SortExpression="FileFromDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                    <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="FileToDate" HeaderText="עד תאריך"
                                    SortExpression="FileToDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                    <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="הערות לשורה">
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" />
                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <div dir="rtl">
                                            <asp:Label ID="lblComments" runat="server" Text='<%# Eval("Comments") %>' CssClass="MapFather"></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                            <AlternatingRowStyle BackColor="#d1dbf3" />
                            <SelectedRowStyle BackColor="#00FFCC" ForeColor="White" />
                        </asp:GridView>

                   
                   
                   
                   
                   <asp:GridView ID="grdOrderRows" runat="server" 
                AllowSorting="false" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center"  Width="98%" 
                       DataKeyNames="OrderRowID,OrderRowNumber,OrderBLNumber,RowComments" OnRowDataBound="grdOrderRows_RowDataBound"  >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                      <asp:TemplateField HeaderText="מס' הזמנה" SortExpression="OrderNumber">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="70px" />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                              <asp:LinkButton ID="lnkOrderRows" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("OrderBLNumber") %>' OnClick="lnkSelectOrder_Click" ></asp:LinkButton>
                          
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="OrderDate" HeaderText="ת. הזמנה" 
                        SortExpression="OrderDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px"/>
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="130px" />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblRequesterName" runat="server" Text='<%# Bind("RequesterName") %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                      
                     <asp:BoundField  DataField="GimlaDesc" HeaderText="גמלה"  SortExpression="GimlaDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="120px"/>
                    </asp:BoundField>
       
                  
                    <asp:TemplateField HeaderText="מספר שורה" SortExpression="OrderRowNumber">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=40px />
                        <ItemTemplate>
                             <asp:LinkButton ID="lnkSelect" runat="server"  Text='<%# Bind("OrderRowNumber") %>' onclick="lnkSelect_Click" Width=50px ></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:BoundField DataField="ClalitFileTypeDesc" HeaderText="מומחיות" 
                        SortExpression="ClalitFileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך" 
                        SortExpression="FileFromDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FileToDate" HeaderText=" עד תאריך" 
                        SortExpression="FileToDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
               
                    
                     <asp:BoundField DataField="OrderStatusDesc" HeaderText="סטטוס" 
                        SortExpression="OrderStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                     
                    
                     <asp:BoundField DataField="RequirementsQty" HeaderText="מספר דרישות" 
                        SortExpression="RequirementsQty" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=55px/>
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="הערות לשורה" >
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Center" />
                      <HeaderStyle ForeColor=White HorizontalAlign="Center"/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblView" runat="server" Text='הצג' CssClass="MapFather"></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:BoundField  HeaderText="הערות לשורה"  
                        SortExpression="RowComments"  Visible="false">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                             <AlternatingRowStyle BackColor="#d1dbf3" />
							<SelectedRowStyle BackColor="#00FFCC" ForeColor="White" />
            </asp:GridView>
             </div>
              </ContentTemplate>
            </asp:UpdatePanel>
            </td>
        </tr>
        </table>
   <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לשתף הזמנה זו עם מוסד אחר </asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoOrders()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
    <script>
       function viewYesNoOrders() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
       }
    </script>