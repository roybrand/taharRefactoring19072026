<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ClinicsSeferNet.ascx.cs" Inherits="Controls_ClinicsSeferNet" %>
<div dir=rtl>
<span style="text-align:right;color:Red;font-weight:bold" class="MapFather">לאחר החלפת המרפאה יש להקיש על מקש "שמור" בדרישה</span>
<br />
<center>
<asp:Label ID=lblMessage runat=server CssClass="MapFatherRed"></asp:Label>
</center>

<asp:GridView id="grdResult" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="15"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="750px" 
                            onpageindexchanging="grdResult_PageIndexChanging" DataKeyNames="UnitCode,UnitName">
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
			
								 <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=11%/>
                                        </asp:BoundField >
                                 <asp:BoundField DataField="UnitName" HeaderText="שם יחידה" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=25%/>
                                        </asp:BoundField >
                               <asp:BoundField DataField="Phone" HeaderText="טלפון" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=11% />
                                        </asp:BoundField >
							 <asp:BoundField DataField="Fax" HeaderText="פקס" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=11% />
                                        </asp:BoundField >
                             <asp:BoundField DataField="City" HeaderText="עיר" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=12% />
                                        </asp:BoundField >
								 <asp:BoundField DataField="Address" HeaderText="כתובת" >
                                  <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                                   <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=25% />
                                        </asp:BoundField >
							     <asp:TemplateField>
                                     <ItemTemplate>
                                               <asp:LinkButton ID="lnkChoose" runat="server"   NavigateUrl="" Text="החלף " onclick="lnkChoose_Click" ></asp:LinkButton>
                                     </ItemTemplate>
                                     <ItemStyle HorizontalAlign=Center ForeColor="darkblue"/>
                                 </asp:TemplateField>
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
						</asp:GridView>
                        </div>
                   