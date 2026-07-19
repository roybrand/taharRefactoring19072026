<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestGeneralInfo.ascx.cs" Inherits="Controls_RequestGeneralInfo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="~/Controls/RequestFormTypes.ascx" tagname="RequestFormTypes" tagprefix="uc1" %>

<asp:UpdatePanel ID=pnlMainUpdate runat=server>
<ContentTemplate>
 
    <table style="width:920px;height:100%;margin-top:5px" border=0>
  
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="height:270px;width:900px" dir=rtl>
                <tr>
                    <td valign=top colspan=2>
                        <table border="0" cellpadding=0 cellspacing=0 width=100% >
                            <tr>
                                <td align=right class=MapGrandfather style="width:55%"><asp:Label ID=lblGeneralForRequest runat=server>כללי</asp:Label></td>
                                <td style="width:1%"></td>
                                 <td align=right style="width:24%" class=MapGrandfather><asp:Label ID=lblRequesters runat=server>הבקשה הועברה ל</asp:Label></td>
                                 <td style="width:1%"></td>
                                <td style="width:21%" align=right  class=MapGrandfather><asp:Label ID=lblIndications runat=server>אינדיקציות</asp:Label></td>
                                <!--td style="width:1%"></td>
                                <td style="width:14%" align=right class=MapGrandfather></td-->
                            </tr>
                            <tr style="height:140px;">
                            <td class=tdpanelClass valign=top>
                            <table width=100% border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td width="98%">
                                     <table width=100% border="0">
                                            <tr>
                                                <td align=right style="width:25%"><asp:Label ID=lblSimuhin runat=server CssClass="MapFather">סימוכין</asp:Label></td>
                                                <td align=right >
                                                    <asp:TextBox ID=inpSimuhin runat=server Width="100%" CssClass=InputTextClass MaxLength="30"></asp:TextBox></td>
                                                <td align="right" width="15%" style="padding-right:8px"><asp:Label ID=lblRequestReason runat=server CssClass="MapFather"> בקשה</asp:Label></td>
                                                <td align="right" width="35%"><asp:DropDownList ID=inpRequestReason runat=server  Width="100%"></asp:DropDownList></td>                                                                   
                                            </tr>
                                            <tr>
                                                <td align=right style="width:25%">
                                                    <asp:Label ID=lblContactPerson runat=server CssClass="MapFather">איש קשר</asp:Label></td>
                                                <td align=right ><asp:TextBox ID=inpContactPerson runat=server Width="100%" 
                                                        CssClass=InputTextClass MaxLength="30"></asp:TextBox></td>
                                                <td align="right" width="15%" style="padding-right:8px"><asp:Label ID=lblUrgency runat=server CssClass="MapFather">דחיפות</asp:Label></td>                                                                                                                            
                                                <td align="right" width="35%">
                                                    <asp:DropDownList ID=inpUrgency runat=server Width="100%" 
                                                         AutoPostBack="True"></asp:DropDownList>
                                                </td>                                           
                                            </tr>                                            
                                            <tr>
                                                <td align=right ><asp:Label ID=lblSugPlaceWaitingCopy runat=server CssClass="MapFather">מיקום קבלת צילומים</asp:Label></td>
                                                <td align=right ><asp:DropDownList ID=inpSugPlaceWaitingCopy runat=server Width=100%></asp:DropDownList></td>                                                                                                                                                                                          
                                                
                                                
                                                
                                            </tr>
                                            <tr>
                                                <td align=right ><asp:Label ID=lblSugDeliveryRecieve runat=server CssClass="MapFather">כיצד התקבלה הבקשה</asp:Label></td>
                                                <td align=right ><asp:DropDownList ID=inpSugDeliveryRecieve runat=server Width=100% EnableViewState="true"></asp:DropDownList></td>                                           
                                                <td></td>
                                                
                                            </tr>
                                             <tr valign="top">
                                                <td align=right ><asp:Label ID=lblSugDeliverySend runat=server CssClass="MapFather">כיצד לשלוח צילומים</asp:Label></td>
                                                <td align=right ><asp:DropDownList ID=inpSugDeliverySend runat=server Width=100%></asp:DropDownList></td>
                                                <td></td>
                                                
                                            </tr>
                                             
                                             <tr>
                                                <td align=right valign="top">
                                                    <asp:LinkButton ID="lnkRequestFormTypes" runat="server" CssClass="lnkNewsHead" style="color:Red"
                                                        onclick="lnkRequestFormTypes_Click">סוגי טפסים</asp:LinkButton>
                                                </td>
                                                <td align="right" colspan="3">
                                                    <asp:TextBox ID="inpFormTypeDesc" runat="server" CssClass="InputTextClass" Width="75%"></asp:TextBox> 
                                                    <span style="text-align:left;border-style:solid;border-color:red;padding-left:10px;padding-right:10px" runat="server" id="spnVasarDeleted"><asp:Label ID="lblVasarDeleted" runat="server" CssClass="MapFather" ForeColor="Red">וס"ר בוטל</asp:Label></span>                                          
                                                </td>


                                                                                                                                      
                                            </tr>
                                            
                                        </table>
                                       </td>
                                    </tr>
                                </table>
                                </td>
                                <td ></td>
                                <td class="tdpanelClass" valign="top">
                                  <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                 <tr >
                                    <td style="height:15px;font-size:12px" ></td>
                                    <td style="Width:35%;font-size:11px" align=right class="MapFather" >תאריך העברה</td>
                                    <td style="Width:22%;font-size:11px" align=right class="MapFather">מס' דפים</td>
                                 </tr>
                                <tr>
                                    <td align=center style="width:100%" colspan=3>
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="False" PageSize="4" GridLines=Both 
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="98%" 
                            
                            onpageindexchanging="grdResult_PageIndexChanging" 
                            DataKeyNames="RequestTransferType,TransferToType,PagesQty" AllowSorting="True" ShowHeader="False"    >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<RowStyle BackColor="White" />
							<Columns>
								
							<%--							
								<asp:TemplateField>
                                     <ItemTemplate>
                                         <asp:CheckBox ID="chkistransfer" runat="server" AutoPostBack="True"  oncheckedchanged="chkistransfer_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
								--%>
														
								<asp:BoundField DataField="TransferName"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="DeliveryType">
									<HeaderStyle ForeColor="#FFFFFF" ></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="45%" Height=14px ></ItemStyle>
								</asp:BoundField>
								<asp:TemplateField>
                                     <ItemTemplate>
                                         <asp:TextBox ID="txtDate" runat="server"  Width=63px ToolTip="תאריך העברה"  onchange="ValidateDateTransferTo(this)" Text='<%# Bind("TransferDate","{0:dd/MM/yyyy}")%>' Height=14px />                    
                                    </ItemTemplate>
                                    <ItemStyle  Width=30% Height=14px/>
                                </asp:TemplateField>
								<asp:TemplateField>
                                     <ItemTemplate>
                                         <asp:TextBox ID="txtDays" runat="server"  Width=35px ToolTip="מספר דפים" Text='<%# Bind("PagesQty")%>'   onchange="ValidateNumber(this)" Height=14px />
                                    </ItemTemplate>
                                    <ItemStyle  Width=15% Height=14px/>
                                </asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" Height=15px></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                                         </td>
                                           
                                           
                                          
                                        </tr>
                                       
                                    </table>
                                </td>
                                <td > </td>
                                <td class=tdpanelClass valign=top>
                                 <table width=100% border=0>
                                        
                                        <tr style="height:22px;display:none"">
                                         <td align=right style="width:58%"><asp:Label ID=lblAdditionalRequest runat=server CssClass="MapFather">בקשות נוספות</asp:Label></td>
                                            <td align=right > <asp:CheckBox ID="inpAdditionalRequest" runat="server" Text=" " TextAlign=Left ForeColor=Black BackColor=white/>
                                                        <asp:Label ID=lblchkAdditionalRequest runat=server CssClass="MapGrandfather">1</asp:Label>
                                            </td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblZakaut  runat=server CssClass="MapFather">זכאות</asp:Label></td>
                                            <td align=right > 
                                              <asp:Label ID=inpZakaut runat=server CssClass="MapGrandfather"></asp:Label>
                                            </td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblZakautSince runat=server CssClass="MapFather">זכאי מתאריך</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpZakautSince runat=server Width="70px" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblPathientAge runat=server CssClass="MapFather">גיל מבוטח</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpPathientAge runat=server Width="70px" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblDeathDate runat=server CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpDeathDate runat=server Width="70px" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Button runat=server id=btnCheckDeathDate 
                                                 Text="בדיקת ת. פטירה" Width=100px   CssClass=btnClassGreen 
                                                 onclick="btnCheckDeathDate_Click" />
                                           <td align=right ><asp:TextBox ID=inpDeathCheckDate runat=server Width="70px" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>                                           
                                        </tr>
                                          <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblCheckDeathDate runat=server CssClass="MapFather">ת. פטירה</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpCheckDeathDate runat=server Width="70px" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top style="display:none">
                                     <table width=100%>
                                          <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblNalan runat=server CssClass="MapFather">דמוגרפיה</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpNalan" runat="server" Text=" "/>
                                            <asp:Label ID=lblchkNalan runat=server CssClass="MapGrandfather"></asp:Label>
                                            </td>
                                           
                                        </tr>
                                         <tr style="height:22px;display:none">
                                         <td align=right ><asp:Label ID=lblAutoLettersDevelop runat=server CssClass="MapFather">הפקת מכתבים אוטומטית</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpAutoLettersDevelop" runat="server" Text=" "/>
                                            <asp:Label ID=lblchkAutoLettersDevelop runat=server CssClass="MapGrandfather"></asp:Label>
                                            </td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblPrePaidRequired runat=server CssClass="MapFather">מחייב מקדמה</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpPrePaidRequired" runat="server" Text=" "/> 
                                            <asp:Label ID=lblchkPrePaidRequired runat=server CssClass="MapGrandfather"></asp:Label>
                                            </td>
                                           
                                        </tr>
                                        <tr style="height:22px">
                                         <td align=right style="width:85%" colspan=2>
                                         <asp:Label ID=lblPaymentToRequestRequirement style="display:none"
                                                 runat=server ></asp:Label>
                                             <asp:Label ID=inpPaymentToRequestRequirement 
                                                 runat=server CssClass="MapFather">ללא תשלום</asp:Label></td>
                                            
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right >
                                             <asp:Label ID=lblDebtExists 
                                                 runat=server CssClass="MapFather">קיים חוב </asp:Label></td>
                                            <td align=right >
                                                <asp:CheckBox ID="inpDebtExists" runat="server" Text=" "/>
                                                <asp:Label ID=lblchkDebtExists runat=server CssClass="MapGrandfather"></asp:Label></td>
                                           
                                        </tr>
                                        
                                       
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan=2 style="height:3px;font-size:3px" ></td>
                </tr>
                <tr >
                    <td valign="top"><asp:Label ID="lblRequestComments" runat="server" CssClass="MapFather">הערות לבקשה</asp:Label></td>
                    <td valign="top" style="width:90%" ><asp:TextBox ID="inpRequestComments" runat="server" 
                            Width="100%" CssClass="InputTextClass" TextMode="MultiLine" Rows=10 MaxLength="500"  Height=150px onkeypress="if (this.value.length >500) { this.value=this.value.slice(0, -1); }"></asp:TextBox></td>
                </tr>
            </table>
        </td>
    </tr>   
   </table>
   
    <!-- Request Form Types -->    
    <asp:HyperLink ID="lnkModalRequestFormTypes" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeRequestFormTypes" runat="server"                   
                BehaviorID="modelPopupExtenderRequestFormTypes" 
                TargetControlID="lnkModalRequestFormTypes"
                PopupControlID="popUpPanelRequestFormTypes" 
                CancelControlID="btnCancelRequestFormTypes"
                BackgroundCssClass="modalBackground">
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelRequestFormTypes" runat="server"  CssClass="PopUp" style="width:900px;height:300px; display:none">
    <asp:Button ID="btnCancelRequestFormTypes" runat="server" style="display:none"/>
    
    <uc1:RequestFormTypes ID="RequestFormTypes" runat="server">
    </uc1:RequestFormTypes>
    </asp:Panel>  


   <%--<script>
       function ValidateDate(objdate) {
           
           var date = document.getElementById(objdate.id);
           var box = document.getElementById("<%=divMessage.ClientID %>");
           var message = document.getElementById("<%=lblMessage.ClientID %>");
           Validate_Date(date, box, message);
       }
   </script>--%>

   
</ContentTemplate>
</asp:UpdatePanel>
  