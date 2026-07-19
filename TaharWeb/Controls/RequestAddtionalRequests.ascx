<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestAddtionalRequests.ascx.cs" Inherits="Controls_RequestAddtionalRequests" %>
 <asp:UpdatePanel ID=pnlRequestsUpdate runat=server>
        <ContentTemplate>
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requests.js" language=javascript type="text/javascript"></script>
     <table style="width:920px;" border=0 dir=rtl>
    
        <tr>
            <td style="height:20px" valign=middle align=center ><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין בקשות נוספות</asp:Label></td>
            <td></td>
            <td style="height:20px" valign=middle align=center ><asp:Label ID=lblSearchRequirements CssClass=MapFatherBlue runat=server >אין דרושות לבקשה</asp:Label></td>
        </tr>
        
        <tr>
            <td align=center valign=top style="width:450px">
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="6" Width="450px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequestID,hasRequirements" 
                     onselectedindexchanged="grdResult_SelectedIndexChanged">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                    <asp:TemplateField HeaderText="בקשה" SortExpression="RequestID">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequest" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequestID","javascript:PrintRequest({0})") %>' Text='<%# Bind("FullRequestNumber") %>'></asp:HyperLink>
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                     <asp:BoundField DataField="CreateDate" HeaderText="תאריך" 
                        SortExpression="CreateDate"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                        SortExpression="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=160px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                     
                   
                  
                    <asp:CommandField HeaderText="דרישות" SelectText="הצג דרישות" 
                        ShowSelectButton="True" ItemStyle-CssClass="MapFather"  
                        HeaderStyle-ForeColor=White>
                     
                   
                  
                        <HeaderStyle ForeColor="White" />
                        <ItemStyle CssClass="MapFather" />
                    </asp:CommandField>
                     
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <SelectedRowStyle BackColor="#003399" ForeColor="white" />
            </asp:GridView>
            </td>
            <td style="width:10px"></td>
             <td align=center valign=top style="width:460px">
                 <asp:GridView ID="grdRequirements" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="6" Width="460px" 
                onpageindexchanging="grdRequirements_PageIndexChanging" 
                onsorting="grdRequirements_Sorting" DataKeyNames="RequirementID, RequestID">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("RequirementNumber") %>' Width=45px onclick="return GB_showCenter('פרטי דרישה', this.href,555,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=195px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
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
