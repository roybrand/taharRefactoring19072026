   <%@ Control Language="C#" AutoEventWireup="true" CodeFile="MorServicesRequester.ascx.cs" Inherits="Controls_MorServicesRequester" %>
  <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
   <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
           
  <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
      <table style="width:920px;height:500px;"  border=0 runat=server id=tblServicesMain visible=false class="tdpanelClass" >
       <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestersListHeader runat=server>הסכמים מיוחדים</asp:Label></td>
   </tr>
 <tr>
 <td align=center ><asp:Label ID="lblError" runat=server CssClass="NoteFather" ForeColor=Red></asp:Label></td>
 </tr>
    <tr>
        <td style="" align=center valign=top dir=rtl>
            <table width=100% cellpadding=0 cellspacing=0 >
            
                <tr>
                    <td align=right style="width:25%" valign=top class="tdpanelClass">
                         <table width=100%>
                             <tr>
                            
                <td align="right" style="width:120px"><asp:Label ID=lblServices runat=server CssClass="newsIn">סך שירותים </asp:Label></td>
                   
                </tr>
               
                        </table>
                    </td>
                    <td align=right style="width:45%" valign=top class="tdpanelClass">
                    <table width=100%>
                             <tr>
                            
                <td align="right" style="width:50px"><asp:Label ID=lblTaarifim runat=server CssClass="newsIn">תעריפים</asp:Label></td>
                    
                      <td  style="width:65px" align="left"><asp:Label ID=lblValidSince runat=server CssClass="newsIn">בתוקף מ</asp:Label></td>
                       <td  style="width:100px" align="right"><asp:CalendarExtender ID="dateRequestDate" runat="server" 
                                            TargetControlID=inpValidSince Format="dd/MM/yyyy" PopupButtonID=btnValidSince PopupPosition=BottomLeft  OnClientShowing="showDate">
                                    </asp:CalendarExtender>    
                                                <asp:TextBox ID=inpValidSince runat=server Width="65%" 
                                                    CssClass=InputTextClass TabIndex=4
                                                     onchange="ValidateDate(this)"></asp:TextBox>
                                                    <asp:ImageButton ID=btnValidSince ImageUrl="~/SitePics/Calendar.png" runat=server /></td>
                        <td  style="width:40px" align="right"><asp:Label ID=lblCost runat=server CssClass="newsIn">עלות</asp:Label></td>
                    <td  style="width:70px" align="right">
                        <asp:TextBox ID="inpCost" 
                            runat="server" Width="97%" CssClass=InputTextClass TabIndex=5></asp:TextBox></td>
                          
                   
                   <td style="width:40px"><asp:ImageButton ID=btnAdd runat=server 
                            onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;"  /></td>
                </tr>
                  
                        </table>
                    </td>
                    <td align=right valign=top class="tdpanelClass">
                       <table width=100%>
                             <tr>
                            
                <td align="right" style="width:120px"><asp:Label ID=lblMahozot runat=server CssClass="newsIn">מחוזות </asp:Label></td>
                   
                </tr>
             
                        </table>
                    </td>
                </tr>
              
                <tr>
                    <td  style="height:180px" valign=top align=center>
                    
                        <asp:GridView id="grdServices" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="15"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="95%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            AllowSorting="True"  DataKeyNames="ServiceCode,isChecked,ServiceName">
							<SelectedRowStyle BackColor=Yellow></SelectedRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								    <asp:TemplateField>
                  
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisChecked_CheckedChanged" Enabled=false />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="שם שירות">
                                      
                                        <ItemTemplate>
                                            
                                            <asp:LinkButton ID="lnkServiceButton" runat="server" Text='<%# Bind("ServiceName") %>' onclick="lnkServiceButton_Click" Width=100%></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                        <ItemStyle HorizontalAlign="Right" Width="120px" />
                                    </asp:TemplateField>
							
								
							
								 <asp:TemplateField HeaderText="היסטוריה">
                                                                       <ItemTemplate>
                                                                         <asp:LinkButton ID="lnkButton" runat="server" Text='הצג ' onclick="lnkButton_Click" Width=100%></asp:LinkButton>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="20%" />
                                                                  </asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />

						</asp:GridView>
                    </td>
                     <td  style="height:180px" valign=top align=center>
                    
                        <asp:GridView id="grdServicesForRequester" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="15"
							Height="41px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="99%" 
                            onpageindexchanging="grdServicesForRequester_PageIndexChanging"                             
                            AllowSorting="True"  DataKeyNames="RowID,InUse">                            
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								 <asp:BoundField DataField="Cost" HeaderText="עלות">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ValidSince" HeaderText="תחילת תוקף" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                     <asp:BoundField DataField="CreateDate" HeaderText="תאריך הזנה" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      <asp:BoundField DataField="UserFullName" HeaderText="שם מקליד" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
							
								
								 <asp:TemplateField HeaderText="מחק">
                                                                       <ItemTemplate>
                                                                         <asp:LinkButton ID="lnkDelete" runat="server" Text='מחק' onclick="lnkDelete_Click" Width=100%></asp:LinkButton>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="20%" />
                                                                  </asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                    </td>
                     <td  style="height:180px" valign=top align=center>
                    
                         <asp:GridView id="grdMahozot" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="10"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="95%" 
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            AllowSorting="True"  DataKeyNames="Mosad,hasHistory,isChecked,MosadName">                             
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								    <asp:TemplateField>
                  
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisCheckedMahozot_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                    <asp:BoundField DataField="MosadName" HeaderText="שם מחוז">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
							
								
							
								 <asp:TemplateField HeaderText="היסטוריה">
                                                                       <ItemTemplate>
                                                                         <asp:LinkButton ID="lnkButtonMahozot" runat="server" Text='הצג ' onclick="lnkButtonMahozot_Click" Width=100%></asp:LinkButton>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="20%" />
                                                                  </asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                    </td>
                </tr>
                
            </table>
        </td>
       
    </tr>
    <tr>
     <td style="" align=left valign=top dir=rtl>
                             <asp:Button ID="btnSave" runat="server" 
    CssClass="btnClassGreen" Text="שמירה" 
                            Width="120px" onclick="btnSave_Click" Visible=false
    TabIndex="19" />
                            
     </td>
    </tr>
</table>
  <asp:HyperLink ID="lnkSubRequirementProps" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupProps" runat="server" 
                    Drag="true"
                   TargetControlID="lnkSubRequirementProps"
                   PopupControlID="pnlSubRequirementProps" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlSubRequirementProps" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlSubRequirementProps" runat="server"  CssClass="PopUp" Width=420px Height=400px>
                
                <table width=400px style="padding:10px;text-align:right" >
                <tr>
                    <td style="width:80px" ><asp:Label ID="lblServiceName" runat="server" CssClass="MapFather">שם שירות</asp:Label></td>
                    <td style="width:320px" align=right ><asp:Label ID="inpServiceName" runat="server" CssClass="MapFather"></asp:Label></td>
                </tr>
                <tr id="trFileTypes" runat=server>
               
                    <td colspan=2 align=center>
                        <asp:Label ID="lblFileTypes" runat="server" CssClass="MapFather">היסטוריה שינוים</asp:Label>
                    </td>
                   
                    </tr>
                <tr>
                
                                            <td align="right" dir="rtl" colspan=2 align=center >
                                              <asp:GridView id="grdUserFileTypes" runat="server" CssClass="MapFather" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" 
                            
                           >
						
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								
								
							    <asp:BoundField HeaderText="תאריך פעולה" DataField="UpdateDate" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                                <ItemStyle Width="130px"  />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="פעולה" DataField="IsActiveDesc">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="שם המבצע" DataField="UserFullName">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>   
                    </td>
                  
                </tr>
                    <tr>
                        <td colspan="2" style="height:35px" valign="bottom" align=center>
                            <asp:Button ID="btnExit" runat="server" CssClass="btnClassRed" 
                                onclick="btnExit_Click" Text="יציאה" Width="120px" />
                        </td>
                    </tr>
                </table>
              
    </asp:Panel>




     <asp:HyperLink ID="lnkMahozotHistory" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupExtenderMahozot" runat="server" 
                    Drag="true"
                   TargetControlID="lnkMahozotHistory"
                   PopupControlID="pnlMahozotHistory" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlMahozotHistory" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlMahozotHistory" runat="server"  CssClass="PopUp" Width=420px Height=400px>
                
                <table width=400px style="padding:10px;text-align:right" >
                <tr>
                    <td style="width:80px" ><asp:Label ID="lblServiceNameMahoz" runat="server" CssClass="MapFather">שם שירות:</asp:Label></td>
                    <td style="width:160px" align=right ><asp:Label ID="inpServiceNameMahoz" runat="server" CssClass="MapFather"></asp:Label></td>
                     <td style="width:80px" ><asp:Label ID="lblMahozName" runat="server" CssClass="MapFather">שם מוסד:</asp:Label></td>
                    <td style="width:160px" align=right ><asp:Label ID="inpMahozName" runat="server" CssClass="MapFather"></asp:Label></td>
                </tr>
                <tr id="tr1" runat=server>
               
                    <td colspan=4 align=center>
                        <asp:Label ID="Label3" runat="server" CssClass="MapFather">היסטוריה שינוים</asp:Label>
                    </td>
                   
                    </tr>
                <tr>
                
                                            <td align="right" dir="rtl" colspan=4 align=center >
                                              <asp:GridView id="grdMahozotHistory" runat="server" CssClass="MapFather" PageSize="20"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="100%" >				
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								
								
							    <asp:BoundField HeaderText="תאריך פעולה" DataField="UpdateDate" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                                <ItemStyle Width="130px"  />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="פעולה" DataField="IsActiveDesc">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="שם המבצע" DataField="UserFullName">
                                <ItemStyle Width="130px" />
                                </asp:BoundField>
                                
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>   
                    </td>
                  
                </tr>
                    <tr>
                        <td colspan="4" style="height:35px" valign="bottom" align=center>
                            <asp:Button ID="btnMahozotExit" runat="server" CssClass="btnClassRed" 
                                onclick="btnMahozotExit_Click" Text="יציאה" Width="120px" />
                        </td>
                    </tr>
                </table>
              
    </asp:Panel>
     <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none;" onclick="this.style.display='none'" >
          <div class="VEShadow" > </div>
                <div class=messageBoxInside >
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label>
                 </div>
            </div>


  <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:40%;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> </asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>

    <script type="text/javascript">
        function ValidateDate(objdate) {
            var date = document.getElementById(objdate.id);
            var box = document.getElementById("<%=divMessage.ClientID %>");
            var message = document.getElementById("<%=lblMessage.ClientID %>");
            // Validate_AnyDate(date, box, message);
            Validate_DateType(2, date, box, message);
        }
        function viewYesNo() {

            var divReject = document.getElementById("<%=divYesNo.ClientID %>");

            if (divReject.style.display == 'none')
                divReject.style.display = 'inline';
            else
                divReject.style.display = 'none';
        }
    </script>
    </ContentTemplate>
    </asp:UpdatePanel>