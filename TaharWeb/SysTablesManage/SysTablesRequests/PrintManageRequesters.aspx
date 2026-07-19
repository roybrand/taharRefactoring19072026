<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintManageRequesters.aspx.cs" Inherits="SysTablesManage_SysTablesRequests_PrintManageRequesters" Theme="PrintSite"%>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>הדפסת גורמים מבקשים</title>
</head>
<body dir=rtl >
    <form id="form1" runat="server" >
    <center>
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
             </asp:ToolkitScriptManager>
    <asp:UpdatePanel ID=pnlMainUpdate runat=server>
    <ContentTemplate>
      <table style="width:960px;height:100%;" border=0>
      <tr>
    <td align=left valign=middle class="MapFather" dir=rtl><asp:Label ID=lblPrintDate runat=server>תאריך הדפסה :</asp:Label>&nbsp;&nbsp;<asp:Label ID=inpPrintDate runat=server>10/10/2010</asp:Label></td>
   </tr>
   <tr>
    <td align=center valign=middle class="HospitalBlack" ><asp:Label ID=lblRequestsListHeader runat=server>רשימת גורמים</asp:Label></td>
   </tr>
   <tr>
    <td align=right>&nbsp;</td>
   </tr>
    <tr>
        <td align=center>
            <table width=100% class=tdpanelClassGray>
                <tr>
                    <td>
                        <table width=960px cellpadding=1 cellspacing=1>
                            <tr align=right>
                                <td style="width:100px"><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td style="width:135px"><asp:Label ID=inpRequesterGroup runat=server CssClass=MapGrandfather>10000</asp:Label></td>
                                <td style="width:100px"><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:110px"><asp:Label ID=inpRequester runat=server 
                                        CssClass=MapGrandfather></asp:Label></td>
                                <td style="width:50px"><asp:Label ID=lblDept runat=server CssClass=MapFather>חובות</asp:Label></td>
                                <td dir=rtl style="width:80px"><asp:Label ID=inpDept runat=server 
                                        CssClass=MapGrandfather ></asp:Label></td>
                                <td style="width:40px"><asp:Label ID=lblPermanent runat=server CssClass=MapFather>קבוע</asp:Label></td>
                                <td dir=rtl style="width:50px"><asp:Label ID=inpPermanent runat=server CssClass=MapGrandfather ></asp:Label></td>
                                 <td style="width:50px"><asp:Label ID=lblDeleted runat=server CssClass=MapFather>מבוטלים</asp:Label></td>
                                <td dir=rtl ><asp:Label ID=inpDeleted runat=server 
                                        CssClass=MapGrandfather ></asp:Label></td>
                             </tr>
                           
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFather runat=server >לא נמצאו גורמים מבקשים בתחום הנבחר</asp:Label></td>
        </tr>
        <tr>
            <td align=left>&nbsp;</td>
        </tr>
        <tr>
            <td align=center valign=top>
           
                 <asp:GridView ID="grdResult" runat="server" 
               AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:BoundField DataField="RequesterName" HeaderText="שם" 
                        SortExpression="RequesterCode" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=180px  />
                    </asp:BoundField >
                                    
                    <asp:BoundField DataField="RequesterCode" HeaderText="קוד גורם" 
                        SortExpression="RequesterCode" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="GroupDesc" HeaderText="קבוצה" 
                        SortExpression="GroupDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=160px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ContactPersonName" HeaderText="איש קשר" 
                        SortExpression="ContactPersonName" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                      <asp:BoundField DataField="EMail" HeaderText="ד. אלקטרוני"                >
                     <HeaderStyle   HorizontalAlign="Center"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=180px />
                    </asp:BoundField >
                    
                       <asp:BoundField DataField="Phone1Full" HeaderText="טלפון" 
                        SortExpression="Phone1Full" >
                     <HeaderStyle   HorizontalAlign="Center"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=90px />
                    </asp:BoundField >
                      <asp:BoundField DataField="isDebt" HeaderText="חוב" 
                        SortExpression="isDebt" >
                     <HeaderStyle   HorizontalAlign="Center"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=50px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="isPermanentDesc" HeaderText="קבוע" 
                        SortExpression="isPermanentDesc" >
                     <HeaderStyle   HorizontalAlign="Center"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=50px />
                    </asp:BoundField >
                    
                      <asp:BoundField  HeaderText="סוג תשלום"  >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                     
                   
                   
                  
                </Columns>
              
            </asp:GridView>
            </td>
        </tr>
        </table>
  </ContentTemplate>
  </asp:UpdatePanel>
  </center>
   <script>
        window.print();
    </script>
    </form>
</body>
</html>
