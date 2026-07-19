<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestStatusHistory.ascx.cs" Inherits="Controls_RequestStatusHistory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %> 

<asp:UpdatePanel ID=pnlRequiestStatusUpdate runat=server>
        <ContentTemplate>
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />

     <table style="width:920px;" border=0 dir=rtl>
        
        <tr>
            <td style="height:20px" valign=middle align=center ><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין היסטורית סטטוסים לבקשה</asp:Label>
            </td>
            <td></td>
            <td style="height:20px" valign=middle align=center ><asp:Label ID=lblSearchRequirements CssClass=MapFatherBlue runat=server >אין היסטורית סטטוסים לדרישות</asp:Label><asp:LinkButton ID=btnViewREquestStatus runat=server CssClass="lnkNewsHead" 
                    Text="הצג היסטוריה של הבקשה" onclick="btnViewREquestStatus_Click" 
                    Visible="False"></asp:LinkButton></td>
        </tr>
        <tr>
            <td class="MapGrandfather">
                <asp:Label ID="lblRequestStatusesHeader" runat="server">סטטוסי בקשה</asp:Label>&nbsp;                
            </td>
            <td>&nbsp;</td>
            <td class="MapGrandfather">
                <asp:Label ID="lblRequirementStatusesHeader" runat="server">סטטוסי דרישות</asp:Label>
                <asp:ImageButton ID="btnZoom" runat="server" ImageUrl="../SitePics/search.gif" OnClick="btnZoom_Click"></asp:ImageButton>
            </td>
        </tr>
        <tr>
            <td align=center valign=top style="width:440px;;border :2px solid darkblue;height:140px">
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="3" Width="440px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="HistoryRowID">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   
                     <asp:BoundField DataField="StatusDateTime" HeaderText="תאריך שינוי" 
                        SortExpression="StatusDateTime"  DataFormatString="{0:HH:mm dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=110px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="" HeaderText="סיבה">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                                     
                    <asp:BoundField DataField="UserFullName" HeaderText="שם משתמש" 
                        SortExpression="UserFullName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
              <asp:GridView ID="grdRequirementsSons" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="4" Width="440px" 
                 DataKeyNames="RequirementID" 
                     onpageindexchanging="grdRequirementsSons_PageIndexChanging" 
                     onsorting="grdRequirementsSons_Sorting" Visible="False">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="StatusDateTime" HeaderText="ת. סטטוס" 
                        SortExpression="StatusDateTime" ReadOnly=true DataFormatString="{0:HH:mm dd/MM/yyyy }">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=120px/>
                    </asp:BoundField >
                      <asp:BoundField HeaderText="דרישה" SortExpression="RequirementNumber,StatusDateTime desc" DataField="RequirementNumber">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=40px/>
                    </asp:BoundField >
                   
                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                      <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" 
                        SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=120px/>
                    </asp:BoundField >
                    
                    <asp:BoundField  HeaderText="שם משתמש"  DataField="UserFullName" SortExpression="UserFullName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                     
                   
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
            </td>
            <td style="width:10px"></td>
             <td align=center valign=top style="width:480px;border :2px solid darkblue;height:140px">
                 <asp:GridView ID="grdRequirements" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="3" Width="440px" 
                onpageindexchanging="grdRequirements_PageIndexChanging" 
                onsorting="grdRequirements_Sorting" DataKeyNames="RequirementID,isFather,RequirementNumber">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="StatusDateTime" HeaderText="ת. סטטוס" 
                        SortExpression="StatusDateTime" ReadOnly=true DataFormatString="{0:HH:mm dd/MM/yyyy }">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=110px/>
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber,StatusDateTime desc">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=30px Height=20px />
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("RequirementNumber") %>' Width=45px onclick="return GB_showCenter('פרטי דרישה', this.href,540,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                      <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" 
                        SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >
                    
                    <asp:BoundField  HeaderText="שם משתמש"  DataField="UserFullName" SortExpression="UserFullName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                     
                    <asp:TemplateField HeaderText="תת" SortExpression="RequirementNumber,StatusDateTime desc">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=30px Height=20px />
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkRequirementSons" runat="server" CssClass="lnkNewsHead" 
                Width=25px Text="תת" onclick="lnkRequirementSons_Click"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
            </td>
        </tr>
        </table>
       
        <asp:HyperLink ID="lnkModalStatusHistoryZoom" runat="server" style="display:none"></asp:HyperLink>
        <asp:ModalPopupExtender ID="mpeStatusHistoryZoom" runat="server" 
                       BehaviorID="modelPopupExtenderStatusHistoryZoom" 
                       TargetControlID="lnkModalStatusHistoryZoom"
                       PopupControlID="popupPanelStatusHistoryZoom" 
                       CancelControlID="btnCancelStatusHistoryZoom"
                       BackgroundCssClass="modalBackground" >
        </asp:ModalPopupExtender>
        <asp:Panel ID="popupPanelStatusHistoryZoom" runat="server"  CssClass="PopUp" style="position:absolute;top:50px;left:20px;width:520px;height:520px;display:none">
        <asp:Button ID="btnCancelStatusHistoryZoom" runat="server" style="display:none"/>
            <div style="width:460px; height:500px; overflow:auto ;border:1px solid; margin: 0px 0px 5px 0px">
             <asp:GridView ID="grdRequirementsZoom" runat="server" AllowPaging="False" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="3" Width="440px"                 
                onsorting="grdRequirementsZoom_Sorting" DataKeyNames="RequirementID,isFather,RequirementNumber">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="StatusDateTime" HeaderText="ת. סטטוס" 
                        SortExpression="StatusDateTime" ReadOnly=true DataFormatString="{0:HH:mm dd/MM/yyyy }">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=110px/>
                    </asp:BoundField >
                    <%--<asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber,StatusDateTime desc">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=30px Height=20px />
                        <ItemTemplate>
                            <asp:Label runat="server" CssClass="MapFather" Text='<%# Bind("RequirementNumber") %>' Width=45px></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                   
                     <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" 
                         SortExpression="RequirementNumber,StatusDateTime desc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                      <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" 
                        SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >
                    
                    <asp:BoundField  HeaderText="שם משתמש"  DataField="UserFullName" SortExpression="UserFullName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >                                        
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
            </div>
            <asp:Button runat=server id=btnClose Text="סגור" Width=120px 
                        CssClass=btnClassRed OnClick="btnClose_Click" TabIndex="1" />        
        </asp:Panel>

        </ContentTemplate>
        </asp:UpdatePanel>