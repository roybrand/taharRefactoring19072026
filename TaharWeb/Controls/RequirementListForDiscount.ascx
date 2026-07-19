<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequirementListForDiscount.ascx.cs" Inherits="Controls_RequirementListForDiscount" %>
<input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server"/>
<script type="text/javascript" language="javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
   function EndRequestHandler(sender, args) {
       setScrollPos();
   }
    function saveScrollPos() {
        var Scrollparam = document.getElementById("<%=ScrollPos%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if (divScroll)
                Scrollparam.value = divScroll.scrollTop;
        }
    }
    function setScrollPos() {
        var Scrollparam = document.getElementById("<%=ScrollPos%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if (divScroll)
                divScroll.scrollTop = Scrollparam.value;
        }
    }
    function viewYesNo() {

        var divReject = document.getElementById("<%=divYesNo.ClientID %>");

         if (divReject.style.display == 'none')
             divReject.style.display = 'inline';
         else
             divReject.style.display = 'none';
     }
</script> 
  <asp:UpdatePanel ID=pnlRequirementUpdate runat=server>
        <ContentTemplate>
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <table style="width:800px;" border=0>
   
   <tr>
    <td>
        <table width=800 dir=ltr>
            <tr>
                    <td valign=top dir=rtl class="tdpanelClass">
                     <table width=800px cellpadding=1 cellspacing=1>
                            <tr align=right>
                               <td style="width:50px">
                                    <asp:Label ID="lblName" runat="server" CssClass="MapFather">שם</asp:Label>
                                </td>
                                <td dir=rtl style="width:130px">
                                    <asp:Label ID="inpName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td style="width:80px">
                                    <asp:Label ID="lblAge" runat="server" CssClass="MapFather">גיל מבוטח</asp:Label>
                                </td>
                                <td dir=rtl style="width:50px">
                                    <asp:Label ID="inpAge" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               
                                <td style="width:80px">
                                    <asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl style="width:240px">
                                    <asp:Label ID="inpRequester" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                                             
                                <td style="width:130px">
                                    <asp:Label ID="lblRequirementQty" runat="server" CssClass="MapFather" Visible=false>מס' דרישות לתשלום</asp:Label>
                                </td>
                                <td dir=rtl >
                                    <asp:Label ID="inpRequirementQty" runat="server" CssClass="NewsHead" Visible=false></asp:Label>
                                </td>
                               
                            </tr>
                       
                        </table>
                    </td>
                </tr>
        </table>
        </td>
   </tr>
   
        <tr>
            <td style="height:20px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין דרישות לתשלום</asp:Label></td>
        </tr>
        <tr>
            <td align=center valign=top style="height:210px" dir="rtl">
             <asp:UpdatePanel ID=pnlGrid runat=server>
            <ContentTemplate>
            <div style="width:100%;overflow-y:scroll;height:270px;vertical-align:top" onscroll="saveScrollPos();" id="divScroll">
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="false" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="7" Width="800" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID, RequestID,isCheckedForPayment,CostAfterDiscount,PaymentType">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:TemplateField>
                        <HeaderTemplate>
                            <span style="color:White">לתשלום</span><br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllChecked_CheckedChanged" />
                        </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True" 
                                        oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                    
                   <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" 
                        SortExpression="RequirementNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                     <asp:BoundField DataField="SystemDescription" HeaderText="סוג מערכת" 
                        SortExpression="SystemDescription" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=160px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=190px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="PageQty" HeaderText="מס' דפים/ דיסקים" 
                        SortExpression="PageQty" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                      <asp:BoundField DataField="MainTarifCost" HeaderText="עלות בסיסית" 
                        SortExpression="MainTarifCost" DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="CostAfterDiscount" HeaderText="לאחר הנחה" 
                        SortExpression="CostAfterDiscount" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                   <asp:BoundField DataField="RemainToPay" HeaderText="יתרה לתשלום" 
                        SortExpression="RemainToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
            </div>
            </ContentTemplate>
            </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
          <td>
             <table cellpadding=2 cellspacing=0 dir=ltr style="float:left;margin-left:8px" class="tdpanelClass">
             <tr id=trTotalpagesCost runat=server>
                <td dir=rtl style="width:80px">
                                    <asp:Label ID="inpTotalPagesCost" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                   <td style="width:100px" align=left>
                                    <asp:Label ID="lblTotalPagesCost" runat="server" CssClass="MapFather">סה"כ עלות דפים</asp:Label>
                                </td>
             </tr>
              <tr>
            <td dir=rtl style="width:80px">
                                    <asp:Label ID="inpForPayment" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                   <td style="width:100px" align=left>
                                    <asp:Label ID="lblForPayment" runat="server" CssClass="MapFather">סה"כ לתשלום</asp:Label>
                                </td>
                              
                </tr>
                </table>
          </td>
        </tr>
        </table>
     
         <table cellpadding=2 cellspacing=0 dir=ltr style="float:left;margin-left:8px;border-top-style: solid ;border-top-color:#0066CC" width="800">
        
                <tr>
                    <td valign="bottom"><asp:Button  id=btnExit style="width:120px" Text="יציאה" 
                            runat=server class="btnClassRed" 
                            onclick="btnExit_Click"      />
                           </td>
                    <td valign="bottom">
                             <asp:Button runat=server id=btnMerukazPayRequest Text="ד. תשלום מרוכזת" Width=120px 
                            CssClass=btnClassGreen onclick="btnMerukazPayRequest_Click" 
                            TabIndex="23"  />
                            </td>
                    
                    <td valign="bottom"><asp:Button runat=server id=btnPayRequest Text="דרישת תשלום" Width=120px 
                            CssClass=btnClassGreen onclick="btnPayRequest_Click" TabIndex="24" />
                            </td>
                          
                   <td align="right" style="width:470px">
                      <asp:TextBox runat="server" ID="inpComments" MaxLength="500" Width="450px" Rows="2" TextMode="MultiLine" CssClass="InputTextClass"></asp:TextBox> 
                   </td>
                    <td style="width:70px" align="right" valign="top"><asp:Label ID="lblComments" runat="server" CssClass="MapFather">:הערה כללית</asp:Label></td>
                </tr>
                </table>
            <div class=messageBox id=divMessage runat=server style="position:absolute;top:50%;left:45%;display:none;height:70px" onclick="this.style.display='none'">
          <div class="VEShadow" style="height:70px"> </div>
                <div class=messageBoxInside style="height:70px">
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen ></asp:Label> 
                </div>
        </div> 
             <div class=messageBox id=divYesNo  
                style="position:absolute;top:50%;left:45%;display:none;height:200px;width:400px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:200px"> </div>
                <div class=messageBoxInside style="width:400px;height:200px;">
                 <table width="100%" >
                      <tr>
                    <td valign="bottom" class=MapFather align=center colspan=2 style="height:80px"><asp:Image ID="imgAttantion" ImageUrl="~/SitePics/Icon_attention.png" Width="70px" Height="70px" runat="server" /></td>
                   </tr>
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server CssClass="MapFatherRed"> בבקשה זו יחויבו יותר מ-3 תיקים!!! האם לחייב בכל זאת</asp:Label> </td>
                   </tr>
                   <tr>      
                         <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNo()"/> </td>
                    
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                      
                        
                    </tr>
                  </table>
                </div>
        </div>
        </ContentTemplate>
        </asp:UpdatePanel>
