<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestDeptsInfo.ascx.cs" Inherits="Controls_RequestDeptsInfo" %>
<asp:UpdatePanel ID=pnlRequestsUpdate runat=server>
        <ContentTemplate>
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
   
     <table style="width:920px;" border=0 dir=rtl>
    
        <tr>
            <td style="height:20px" valign=middle align=center ><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין חובות לגורם המבקש</asp:Label></td>
         </tr>
        
        <tr>
            <td align=right valign=top >
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="6" Width="850px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   
                     <asp:BoundField DataField="TizkoretDate" HeaderText="ת. דרישת תשלום" 
                        SortExpression="TizkoretDate"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("FullRequestNumber") %>' Width=45px onclick="return GB_showCenter('פרטי דרישה', this.href,555,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="FullPaceintName" HeaderText="מבוטח" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=180px />
                    </asp:BoundField >
                      <asp:BoundField DataField="PaymentDesc" HeaderText="סוג עלות" 
                        SortExpression="PaymentDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField  DataField="CostAfterDiscount" HeaderText="עלות" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                      <asp:BoundField  DataField="Payed" HeaderText="מקדמה" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                      <asp:BoundField DataField="RemainToPay"  HeaderText="לתשלום" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                     
                
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
            </td>
           
        </tr>
        </table>
       
         
        </ContentTemplate>
        </asp:UpdatePanel>