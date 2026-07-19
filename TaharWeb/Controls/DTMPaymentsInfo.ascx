<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DTMPaymentsInfo.ascx.cs" Inherits="Controls_DTMPaymentsInfo" %>
<table width=850px style="background:white">
<tr>
    <td align=center><asp:Label ID="lblSearchResult" runat="server" CssClass="MapFatherBlue"></asp:Label></td>
</tr>
<tr>
    <td align=center style="height:400px" valign=top>
        <asp:GridView id="grdPayments" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="PaymentRowID"
					  Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="630px" >                                                            
			<HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
			<Columns>
                                                              
				<asp:BoundField DataField="TypeDesc" HeaderText="סוג" ReadOnly=true>
					<HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
					<ItemStyle HorizontalAlign="Right"></ItemStyle>
				</asp:BoundField>

                    <asp:BoundField DataField="ClinicBill" HeaderText="מספר קבלה" ReadOnly=true>
					<HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
					<ItemStyle HorizontalAlign="Right"></ItemStyle>
				</asp:BoundField>

                <asp:BoundField DataField="InvoiceNo" HeaderText="מספר חשבונית" ReadOnly=true>
					<HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
					<ItemStyle HorizontalAlign="Right"></ItemStyle>
				</asp:BoundField>
				<asp:BoundField DataField="InvoiceDate" HeaderText="תאריך חשבונית" 
                    ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                </asp:BoundField >
								                                
				<asp:TemplateField HeaderText="סכום ששולם">
                                                                      
                    <ItemTemplate>
                        <span   dir="ltr"   > <asp:Label ID="lblPayedSum" runat="server" Text='<%# Bind("Sum") %>'></asp:Label></span>
                    </ItemTemplate>
                    <HeaderStyle ForeColor="White" Width="100px" />
                    <ItemStyle HorizontalAlign="Right" />
                </asp:TemplateField>
                    <asp:BoundField DataField="CreateDate"  HeaderText="תאריך תשלום" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
					<HeaderStyle ForeColor="#FFFFFF" Width="100px" HorizontalAlign="Center" ></HeaderStyle>
					<ItemStyle HorizontalAlign="Center"></ItemStyle>
				</asp:BoundField> 
                <asp:TemplateField HeaderText="סכום דת''מ/דרישת תשלום בחשבונית">                                                                     
                    <ItemTemplate>
                        <span   dir="ltr"   > <asp:Label ID="lblInvoiceSum" runat="server" Text='<%# Bind("InvoiceSum") %>'></asp:Label></span>
                    </ItemTemplate>
                    <HeaderStyle ForeColor="White" Width="120px" />
                    <ItemStyle HorizontalAlign="Right" />
                </asp:TemplateField>
							                                    
							                                  
							                                  
							                                                               								
			</Columns>
			<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
			<AlternatingRowStyle BackColor="#d1dbf3" />
		</asp:GridView>
    </td>
    </tr>
    <tr>
<td  align=center>
       
          <input type=button value="יציאה" onclick="javascript:ClosePaymentWin()" Class=btnClassRed style="Width:90px" />
   
       
    </td>
    
</tr>
</tr>
</table>
