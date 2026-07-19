<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestsManagePrint.aspx.cs" Inherits="MainSite_RequestsManagePrint" Theme="MainSite" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>הדפסת בקשות</title>
</head>
<body dir=rtl>
    <form id="form1" runat="server" >
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
             </asp:ToolkitScriptManager>
    <asp:UpdatePanel ID=pnlMainUpdate runat=server>
    <ContentTemplate>
      <table style="width:960px;height:100%;" border=0>
      <tr>
    <td align=left valign=middle class="MapFather" dir=rtl><asp:Label ID=lblPrintDate runat=server>תאריך הדפסה :</asp:Label>&nbsp;&nbsp;<asp:Label ID=inpPrintDate runat=server>10/10/2010</asp:Label></td>
   </tr>
   <tr>
    <td align=center valign=middle class="HospitalBlack" ><asp:Label ID=lblRequestsListHeader runat=server>רשימת בקשות</asp:Label></td>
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
                                <td style="width:60px"><asp:Label ID=lblMosad runat=server CssClass=MapFather>מוסד</asp:Label></td>
                                <td style="width:60px"><asp:Label ID=lblMosadNumber runat=server CssClass=MapGrandfather>10000</asp:Label></td>
                                <td style="width:61px"><asp:Label ID=lblRequesterGroupDesc runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px"><asp:Label ID=inpRequesterGroupDesc runat=server 
                                        CssClass=MapGrandfather></asp:Label></td>
                                <td style="width:70px"><asp:Label ID=lblRequestersDesc runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px"><asp:Label ID=inpRequestersDesc runat=server 
                                        CssClass=MapGrandfather ></asp:Label></td>
                                <td style="width:30px"><asp:Label ID=lblTZNumber runat=server CssClass=MapFather>ת.ז.</asp:Label></td>
                                <td dir=rtl style="width:70px"><asp:Label ID=inpTZNumber runat=server CssClass=MapGrandfather ></asp:Label></td>
                                <td style="width:70px"><asp:Label ID=lblLastName runat=server CssClass=MapFather>שם משפחה</asp:Label></td>
                                <td dir=rtl style="width:80px"><asp:Label ID=inpLastName runat=server CssClass=MapGrandfather ></asp:Label></td>
                                 <td style="width:60px"><asp:Label ID=lblFirstName runat=server CssClass=MapFather>שם פרטי</asp:Label></td>
                                <td dir=rtl style="width:80px"><asp:Label ID=inpFirstName runat=server CssClass=MapGrandfather></asp:Label></td>
                            </tr>
                              <tr align=right valign=middle>
                                <td ><asp:Label ID=lblRequestNo runat=server CssClass=MapFather>מס' בקשה</asp:Label></td>
                                <td ><asp:Label ID=inpRequestNo runat=server CssClass=MapGrandfather ></asp:Label></td>
                                <td ><asp:Label ID=lblRequestStatusDesc runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                                <td dir=rtl ><asp:Label ID=inpRequestStatusDesc runat=server 
                                        CssClass=MapGrandfather></asp:Label></td>
                                <td ><asp:Label ID=lblReasonsDesc runat=server CssClass=MapFather>סיבות</asp:Label></td>
                                <td dir=rtl ><asp:Label ID=inpReasonsDesc runat=server CssClass=MapGrandfather></asp:Label></td>
                                <td colspan=2 style=""><asp:Label ID=lblReqestDateInterval runat=server CssClass=MapFather>טווח תאריכי בקשות :</asp:Label></td>
                                 <td ><asp:Label ID=lblFromDate runat=server CssClass=MapFather>מתאריך</asp:Label></td>
                                <td dir=rtl >
                                <asp:Label ID=inpFromDate runat=server CssClass=MapGrandfather></asp:Label></td>
                                 <td ><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td dir=rtl >
                                <asp:Label ID=inpToDate runat=server CssClass=MapGrandfather></asp:Label></td>
                            </tr>
                              <tr align=right valign=middle>
                                <td ><asp:Label ID=lblDeptDesc runat=server CssClass=MapFather>חובות</asp:Label></td>
                                <td ><asp:Label ID=inpDeptDesc runat=server  CssClass=MapGrandfather/></td>
                                <td colspan=7>
                                    <table width=100% cellpadding=0 cellspacing=0>
                                        <tr>
                                             <td style="width:64px"><asp:Label ID=lblClinic runat=server CssClass=MapFather>יחידה/רופא</asp:Label></td>
                                <td dir=rtl style="width:290px"><asp:Label ID=inpClinic runat=server CssClass=MapGrandfather ></asp:Label>
                            
                               
                                </td>
                                <td style="width:69px"><asp:Label ID=lblTransferedToDesc runat=server CssClass=MapFather>הועבר אל</asp:Label></td>
                                <td dir=rtl ><asp:Label ID=inpTransferedToDesc runat=server 
                                        CssClass=MapGrandfather ></asp:Label></td>
                                        </tr>
                                    </table>
                                </td>
                               
                                 <td colspan=2>
                                     &nbsp;</td>
                                 
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFather runat=server >לא נמצאו בקשות בתחום המבוקש</asp:Label></td>
        </tr>
        <tr>
            <td align=left>&nbsp;</td>
        </tr>
        <tr>
            <td align=center valign=top>
           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
                HorizontalAlign="Center" Width="100%"    >
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>
                  <asp:BoundField DataField="FullRequestNumber" HeaderText="מס' בקשה"   >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px/>
                    </asp:BoundField >
                    
                      <asp:BoundField DataField="CreateDate" HeaderText="ת. בקשה" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז."   >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                     <asp:BoundField DataField="LastName" HeaderText="שם משפחה" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                      <asp:BoundField DataField="FirstName" HeaderText="שם פרטי"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=60px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="UnitName" HeaderText="יחידה"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=100px />
                    </asp:BoundField >
                      <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=60px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="ReasonDesc" HeaderText="סיבה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      <asp:BoundField  DataField="isDebt" HeaderText="חוב" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=40px/>
                    </asp:BoundField >
                      <asp:BoundField  HeaderText="הועבר אל" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=100px/>
                    </asp:BoundField >
                      <asp:BoundField  HeaderText="מקליד בקשה"  DataField="UpdateUserName"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                     
                   
                   
                  
                </Columns>
               
                
            </asp:GridView>
            </td>
        </tr>
        </table>
  </ContentTemplate>
  </asp:UpdatePanel>
   <script>
        window.print();
    </script>
    </form>
</body>
</html>
