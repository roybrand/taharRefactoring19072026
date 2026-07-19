<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestCostInfo.ascx.cs" Inherits="Controls_RequestCostInfo" %>
 
<asp:UpdatePanel ID=pnlRequestsUpdate runat=server>
        <ContentTemplate>
    
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requests.js" language=javascript type="text/javascript"></script>
     <table style="width:920px;" border=0 dir=rtl>
    
        <tr>
         <td style="height:20px" valign=middle align=right >
            <table width=100% cellpadding=0 cellspacing=0 border=0 id=tblShippings runat=server >
                 <tr>
                            <td style="width:85px" dir=rtl align=right class="MapFather">
                                <asp:Label ID="lblHeader" runat="server" Text="">צורת משלוח</asp:Label>
                            </td>
                           <td style="width:100px" dir=rtl><span dir=rtl><asp:DropDownList ID="inpShippingTypes" 
                                    runat="server"  Width="100px" CssClass="InputTextClass" 
                                   AutoPostBack="True" 
                                   onselectedindexchanged="inpShippingTypes_SelectedIndexChanged" ></asp:DropDownList></span></td>
                            <td style="width:80px;padding-right:5px;padding-top:3px" align=right>
                                <asp:Label ID=lblTarifCost runat=server class="MapFather"></asp:Label>
                            </td>
                            <td style="width:190px"><span dir=rtl><asp:TextBox ID="inpComments" runat="server"  Text="" Width="190px" CssClass="InputTextClass" MaxLength=200></asp:TextBox></span></td>
                           
                            <td style="padding-right:5px;padding-top:3px" align=right>
                             <asp:ImageButton ID=btnAddShipping runat=server 
                           ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand; height: 18px;" onclick="btnAddStep_Click"  />
                            </td>
                           
                        </tr>
            </table>
         </td>
            <td></td>
            <td style="height:20px" valign=middle align=right ><asp:Label ID=lblRequestTarif CssClass=MapFatherBlue runat=server >עלויות נוספות לבקשה</asp:Label></td>
            <td></td>
            <td style="height:20px" valign=middle align=right ><asp:Label ID=lblRequirementsTarifs CssClass=MapFatherBlue runat=server >אין עלויות לדרישות</asp:Label></td>
        </tr>
        
        <tr>
            <td style="width:520px" valign=top dir=rtl>
            <div style="height:130px;border:solid 1px gray;;overflow-y:scroll;display:none">
                <asp:GridView ID="grdShippings" runat="server" 
                    AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                    HorizontalAlign="Right" 
                    onpageindexchanging="grdShippings_PageIndexChanging" 
                   PageSize=3
                    Width="96%" DataKeyNames="TarifPrice,RowID" 
                    onrowediting="grdShippings_RowEditing" 
                    onrowcancelingedit="grdShippings_RowCancelingEdit" 
                    onrowupdating="grdShippings_RowUpdating">
                    <HeaderStyle CssClass="headergrid" Height="20px" HorizontalAlign="Right" />
                    <Columns>
                      <asp:BoundField DataField="CreateDate" HeaderText="תאריך" 
                       DataFormatString="{0:dd/MM/yyyy}" ReadOnly=true>
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                
                        <asp:BoundField DataField="TarifName" HeaderText="סוג משלוח" ReadOnly=true>
                            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                            <ItemStyle HorizontalAlign="Right" Width="80px" Height=20px/>
                        </asp:BoundField>
                        
                         <asp:CommandField CancelText="בטל" EditText="עדכן" ShowEditButton="True" 
                            UpdateText="שמור">
                             <ItemStyle Width="60px" HorizontalAlign=Center/>
                        </asp:CommandField>
                        
                         <asp:TemplateField HeaderText="הערות">
                             <EditItemTemplate>
                                 <span dir=rtl><asp:TextBox ID="inpComments" runat="server" Text='<%# Bind("Comments") %>' MaxLength=200 Width=96%></asp:TextBox></span>
                             </EditItemTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblComments" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                             </ItemTemplate>
                             <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                             <ItemStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="TarifPrice" HeaderText="עלות משלוח" ReadOnly=true
                            >
                            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                            <ItemStyle HorizontalAlign="Right" Width="60px" />
                        </asp:BoundField>
                    </Columns>
                    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                    <AlternatingRowStyle BackColor="#d1dbf3" />
                    <SelectedRowStyle BackColor="#003399" ForeColor="white" />
                </asp:GridView>
                </div>
            </td>
            <td style="width:10px"></td>
            <td align=center valign=top style="width:180px" dir=rtl>
                <div style="height:130px;border:solid 1px gray;overflow-y:scroll">   
                                                                           
										<asp:GridView id="grdResult" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="TarifCode,DayNumbers,SourceCost,TarifCost"
							Height="20px"  HorizontalAlign="Right" AutoGenerateColumns="False" Width="160px" >
                            
							<HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								
								
								<asp:TemplateField>
                                   <ItemTemplate>
                                       <asp:CheckBox ID="chkExist" runat="server"  oncheckedchanged="chkExist_CheckedChanged" AutoPostBack=true/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
								
								
								<asp:BoundField DataField="TarifName" HeaderText="סוג תעריף" 
                                    SortExpression="DeliveryType">
									<HeaderStyle ForeColor="#FFFFFF" Width="60%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								
							  <asp:BoundField DataField="TarifCost" HeaderText="עלות"  >
									<HeaderStyle ForeColor="#FFFFFF" Width="30%"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
								
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
							</div>
            </td>
            <td style="width:10px"></td>
             <td align=right valign=top style="width:200px" dir=rtl>
             <div style="height:130px;border:solid 1px gray;overflow-y:scroll">
                <asp:GridView ID="grdRequirementsCost" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
              
                HorizontalAlign="Right" PageSize="3" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                DataKeyNames="CostAfterDiscount" Width="180px">
                <HeaderStyle CssClass="headergrid" Height="20px" HorizontalAlign="Right" />
                <Columns>
                  
                     <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Width=80px Height=20px/>
                    </asp:BoundField >
                                   
                     <asp:BoundField DataField="CostAfterDiscount" HeaderText="עלות הדרישה" 
                        >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                                       
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <SelectedRowStyle BackColor="#003399" ForeColor="white" />
            </asp:GridView>
                </div>
            </td>
        </tr>
        <tr>
            <td>
             <table width=100% cellpadding=0 cellspacing=0 style="display:none">
                    <tr>
                        <td class="MapFather" align=left><asp:Label ID=lblShippingTotal runat=server>סה"כ : </asp:Label></td>
                        <td class="MapFather" align=right style="width:85px">&nbsp;<asp:Label ID=inpShippingTotal runat=server>12.00</asp:Label>&nbsp;</td>
                    </tr>
                </table>
            </td>
            </td>
            <td style="width:10px"></td>
            <td>
            <table width=100% cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="MapFather" align=left><asp:Label ID=lblRequestTarifsTotal runat=server>סה"כ : </asp:Label></td>
                        <td class="MapFather" align=right style="width:65px">&nbsp;<asp:Label ID=inpRequestTarifsTotal runat=server>12.00</asp:Label>&nbsp;</td>
                    </tr>
                </table>
            </td>
            <td style="width:10px"></td>
            <td>
                <table width=100% cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="MapFather" align=right><asp:Label ID=lblRequirementsTotals runat=server>סה"כ לדרישות : </asp:Label></td>
                        <td class="MapFather" align=right style="width:110px">&nbsp;<asp:Label ID=inpRequirementsTotals runat=server>12.00</asp:Label>&nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan=6 style="font-size:1px;height:2px;background-color:gray"></td>
        </tr>
         <tr>
            <td></td>
            <td style="width:10px"></td>
            <td></td>
            <td style="width:10px"></td>
            <td>
             <table width=100% cellpadding=0 cellspacing=0>
                    <tr>
                        <td class="MapFather" align=right><asp:Label ID=lblRequestGrandTotal runat=server>סה"כ לבקשה : </asp:Label></td>
                        <td class="MapFather" align=right style="width:110px">&nbsp;<asp:Label ID=inpRequestGrandTotal runat=server>12.00</asp:Label>&nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        </table>
       
 
        </ContentTemplate>
        </asp:UpdatePanel>
        