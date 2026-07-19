<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequestsManage.aspx.cs" Inherits="MainSite_RequestsManagePrint" Theme="PrintSite" %>


<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת בקשות</title>
</head>
<body dir="rtl">
    <form id="form1" runat="server">
     <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
   <asp:UpdatePanel ID="pnlMainUpdate" runat="server">
    <ContentTemplate>
   <div id="DivMain">
      <table style="width:100%;height:100%;" border="0" id="divDoc" runat="server">
      <tr>
    <td align="center" valign="middle" class="MapFather" dir="rtl">
        <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
</td>
   </tr>
   <tr>
    <td align="center" valign="middle" class="HospitalBlack"><asp:Label ID="lblRequestsListHeader" runat="server">רשימת בקשות</asp:Label></td>
   </tr>
   <tr>
    <td align="right">&nbsp;</td>
   </tr>
    <tr>
        <td align="center">
            <table width="100%" class="tdpanelClassGray">
                <tr>
                    <td>
                        <table width="95%" cellpadding="1" cellspacing="1" border="0" runat="server" id="tblParams">
                            <tr align="right">                                
                                <td width="5%"><asp:Label ID="lblRequesterGroup" runat="server" CssClass="MapFather">קב' גורם מבקש</asp:Label></td>                                
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpRequesterGroupDesc" runat="server" CssClass="MapGrandfather" Width="90px"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label></td>
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpRequesterDesc" runat="server" CssClass="MapGrandfather" Width="90px"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblRequesterSimuhin" runat="server" CssClass="MapFather">אסמכתה</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpRequesterSimuhin" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>                                                             
                                <td width="5%"><asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpTZNumber" runat="server" CssClass="MapGrandfather" Width="65px"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblLastName" runat="server" CssClass="MapFather">שם משפחה</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpLastName" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>
                                 <td width="5%"><asp:Label ID="lblFirstName" runat="server" CssClass="MapFather">שם פרטי</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpFirstName" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>
                            </tr>

                            <tr align="right" valign="middle">
                                <td width="5%"><asp:Label ID="lblUrgency" runat="server" CssClass="MapFather">דחיפות</asp:Label></td>
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpUrgencyDesc" runat="server" CssClass="MapGrandfather" Width="90px" Height="17px"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label></td>
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpDateTypeDesc" runat="server" CssClass="MapGrandfather" Width="90px" Height="17px"></asp:Label></td>                                
                                
                                
                                <td width="5%"><asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpFromDate" runat="server" CssClass="MapGrandfather" Width="65px"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpToDate" runat="server" CssClass="MapGrandfather" Width="65px"></asp:Label></td>                                                                                                 
                                <td width="5%"><asp:Label ID="lblRequestFormType" runat="server" CssClass="MapFather">סוג טופס</asp:Label></td>
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpRequestFormTypeDesc" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>                                
                                <td width="5%"><asp:Label ID="lblRequestFormStatus" runat="server" CssClass="MapFather">סטטוס טופס</asp:Label></td>
                                <td width="10%" dir="rtl" style="padding-bottom:6px"><asp:Label ID="inpRequestFormStatusDesc" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>                                
                              </tr>

                              <tr align="right" valign="middle">                                                                
                                <td width="5%"><asp:Label ID="lblRequestStatusDesc" runat="server" CssClass="MapFather">סטטוס</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpRequestStatusDesc" runat="server" CssClass="MapGrandfather"  Width="90px"></asp:Label></td>                                
                                <td width="5%"><asp:Label ID="lblReasonsDesc" runat="server" CssClass="MapFather">סיבות</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpReasonsDesc" runat="server" CssClass="MapGrandfather"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblRequestNo" runat="server" CssClass="MapFather">מס' בקשה</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpRequestNo" runat="server" CssClass="MapGrandfather"></asp:Label></td>
                                <td width="5%"><asp:Label ID="lblTransferedToDesc" runat="server" CssClass="MapFather">הועבר אל</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpTransferedToDesc" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label></td>                                                          
                                <td width="5%"><asp:Label ID="lblDeptDesc" runat="server" CssClass="MapFather">חוב</asp:Label></td>
                                <td width="10%" dir="rtl"><asp:Label ID="inpDeptDesc" runat="server" CssClass="MapGrandfather"></asp:Label></td>                                
                                <td width="5%">
                                        <asp:Label ID="lblUserFullName" runat="server" CssClass="MapFather">משתמש</asp:Label>
                                        <!--<asp:Label ID="lblMosad" runat="server" CssClass="MapFather" Visible="false">מוסד</asp:Label>-->
                                </td>
                                <td width="10%" style="padding-bottom:6px">
                                    <asp:Label ID="inpUserFullName" runat="server" CssClass="MapGrandfather" Width="75px"></asp:Label>
                                    <!--<asp:Label ID="lblMosadDesc" runat="server" CssClass="MapGrandfather" Visible="false">10000</asp:Label>-->
                                </td>                                
                            </tr>

                            <tr>
                                <td colspan="8">&nbsp;</td>
                               
                                <td width="5%" align="right"><asp:Label ID="lblSorting" runat="server" CssClass="MapFather">מיון לפי</asp:Label></td>
                                <td colspan="2" align="right"><asp:Label ID="inpSorting" runat="server" CssClass="MapFather"></asp:Label></td>
                            </tr>
                        </table>                       
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr>
            <td style="height:30px" valign="middle" align="center">
                <asp:Label ID="lblSearchResult" CssClass="MapFather" runat="server">לא נמצאו בקשות בתחום המבוקש</asp:Label>
            </td>
        </tr>
        <tr>
            <td align="left">&nbsp;</td>
        </tr>
        <tr>
            <td align="center" valign="top">
           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="False" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle="Solid" BorderColor="Black" GridLines="Both"
                HorizontalAlign="Center" Width="100%">
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:BoundField DataField="FullRequestNumber" HeaderText="מס' בקשה" 
                        SortExpression="RequestID">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                    </asp:BoundField >
                    
                   <asp:BoundField DataField="CreateDate" HeaderText="ת. הקלדה" 
                        SortExpression="CreateDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%"/>
                    </asp:BoundField >

                    <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם" 
                        SortExpression="TZnumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="16%" />
                    </asp:BoundField >

                    <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                        SortExpression="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="16%" />
                    </asp:BoundField >

                    <asp:BoundField DataField="TZNumber" HeaderText="ת.ז." 
                        SortExpression="TZnumber" >
                    <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                    </asp:BoundField >                    

                    <asp:BoundField DataField="LastName" HeaderText="שם משפחה" 
                        SortExpression="LastName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                    </asp:BoundField >

                    <asp:BoundField DataField="FirstName" HeaderText="שם פרטי" 
                        SortExpression="FirstName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="8%"/>
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס בקשה" 
                        SortExpression="StatusDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="10%"/>
                    </asp:BoundField >

                    <asp:BoundField DataField="FormTypeDesc" HeaderText="סוג טופס" 
                        SortExpression="FormTypeDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="10%"/>
                    </asp:BoundField >  

                    <asp:BoundField  DataField="UrgentTaarifName" HeaderText="דחיפות"  SortExpression="UrgentTaarifName">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width="8%"/>
                    </asp:BoundField>                   
                                        
                </Columns>
              
            </asp:GridView>
            </td>
        </tr>
        </table>
    </div>
        <asp:Button runat="server" Text="Button" style="display:none"  
            id="btnBuildExcel" onclick="btnBuildExcel_Click"
            />
  </ContentTemplate>
  <Triggers>
    <asp:PostBackTrigger ControlID="btnBuildExcel" />
</Triggers>
  </asp:UpdatePanel>
   <script>
       printFull();

       function MakeExcel() {
           win = window.open("../ExcelReportsPages/RequestsManageForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
           win.focus();
       }

    </script>
   
    </form>
</body>
</html>
