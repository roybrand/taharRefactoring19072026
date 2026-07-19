<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestGeneralInfo.ascx.cs" Inherits="Controls_PrintRequestGeneralInfo" %>
<asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
 <table style="width:935px;height:100%;margin-top:5px" border=0>
  
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="height:170px;width:935px" dir=rtl>
                <tr>
                    <td valign=top colspan=2>
                        <table cellpadding=0 cellspacing=0 width=100% >
                            <tr>
                                <td align=right class=MapGrandfather style="width:30%"><asp:Label ID=lblGeneralForRequest runat=server>כללי</asp:Label></td>
                                <td style="width:1%"></td>
                                 <td align=right style="width:26%" class=MapGrandfather><asp:Label ID=lblRequesters runat=server>הבקשה הועברה ל</asp:Label></td>
                                 <td style="width:1%"></td>
                                <td style="width:21" align=right  class=MapGrandfather><asp:Label ID=lblIndications runat=server>אינדיקציות</asp:Label></td>
                                <td style="width:1%"></td>
                                <td style="width:20%" align=right class=MapGrandfather></td>
                            </tr>
                            <tr style="height:130px;">
                            <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                        <tr>
                                         <td align=right style="width:50%"><asp:Label ID=lblSimuhin runat=server CssClass="MapFather">סימוכין</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSimuhin runat=server CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblSugPlaceWaitingCopy runat=server CssClass="MapFather">מיקום קבלת צילומים</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSugPlaceWaitingCopy runat=server CssClass="MapFather" ></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblSugDeliveryRecieve runat=server CssClass="MapFather">כיצד התקבלה הבקשה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSugDeliveryRecieve runat=server CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblSugDeliverySend runat=server CssClass="MapFather">כיצד לשלוח צילומים</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSugDeliverySend runat=server CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=inpDefaultForm runat=server Width="97%" CssClass="MapFather"></asp:Label><asp:Label ID=lblDefaultForm runat=server CssClass="MapFather" style="display:none"></asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestFormStatus runat=server CssClass="MapFather"></asp:Label><asp:Label ID=lblRequestFormStatus runat=server CssClass="MapFather" style="display:none"></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                        <tr>
                                         <td align=center style="width:100%">
                    
                        <asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="False" PageSize="4" GridLines=None 
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="95%" 
                           ShowHeader="False"    >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<RowStyle BackColor="White" />
							<Columns>
							
								<asp:BoundField DataField="TransferName"  ReadOnly="True" HeaderText="קוד " 
                                    SortExpression="DeliveryType">
									<HeaderStyle ForeColor="#FFFFFF" ></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Width="80%" Height=22px></ItemStyle>
								</asp:BoundField>
								
								
							</Columns>
						
						</asp:GridView>
                                         </td>
                                           
                                          
                                        </tr>
                                       
                                    </table>
                                </td>
                                <td > </td>
                                <td class=tdpanelClass valign=top>
                                <table width=100% border=0>
                                        
                                        <tr style="height:22px">
                                         <td align=right style="width:58%"><asp:Label ID=lblAdditionalRequest runat=server CssClass="MapFather">בקשות נוספות</asp:Label></td>
                                            <td align=right > <asp:CheckBox ID="inpAdditionalRequest" runat="server" Text=" " TextAlign=Left ForeColor=Black BackColor=white/></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblZakaut  runat=server CssClass="MapFather">זכאות</asp:Label></td>
                                            <td align=right > <asp:CheckBox ID="inpZakaut" runat="server" /></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblZakautSince runat=server CssClass="MapFather">זכאי מתאריך</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpZakautSince runat=server  CssClass=MapFather ReadOnly=true BackColor=White></asp:Label></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblPathientAge runat=server CssClass="MapFather">גיל מבוטח</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpPathientAge runat=server  CssClass=MapFather ReadOnly=true BackColor=White></asp:Label></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblDeathDate runat=server CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpDeathDate runat=server  CssClass=MapFather ReadOnly=true BackColor=White></asp:Label></td>                                           
                                        </tr>
                                        <tr style="height:22px">
                                            <td align=right ><asp:Label ID=lblUrgentTaarifName runat=server CssClass="MapFather">עדיפות</asp:Label></td>                                                                                                                            
                                            <td align=right ><asp:Label ID=inpUrgentTaarifName runat=server Width=100%></asp:Label></td>                                           
                                        </tr>                                        

                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                     <table width=100%>
                                        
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
                                                <asp:CheckBox ID="inpDebtExists" runat="server" Text=" "/></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblPrePaidRequired runat=server CssClass="MapFather">מחייב מקדמה</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpPrePaidRequired" runat="server" Text=" "/> </td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblNalan runat=server CssClass="MapFather">נל"ן</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpNalan" runat="server" Text=" "/></td>
                                           
                                        </tr>
                                         <tr style="height:22px">
                                         <td align=right ><asp:Label ID=lblAutoLettersDevelop runat=server CssClass="MapFather">הפקת מכתבים אוטומטית</asp:Label></td>
                                            <td align=right ><asp:CheckBox ID="inpAutoLettersDevelop" runat="server" Text=" "/></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan=2 style="height:10px;font-size:3px" ></td>
                </tr>
                <tr >
                    <td valign=top align=right><asp:Label ID=lblRequestComments runat=server CssClass="MapFather">הערות לבקשה</asp:Label></td>
                    <td valign=top style="width:90%" align=right><asp:Label ID=inpRequestComments runat=server 
                          CssClass="MapFather" ></asp:Label></td>
                </tr>
            </table>
        </td>
    </tr>
   
   </table>
   </ContentTemplate>
   </asp:UpdatePanel>