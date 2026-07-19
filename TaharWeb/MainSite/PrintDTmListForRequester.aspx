<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintDTmListForRequester.aspx.cs" Inherits="MainSite_PrintDTmListForRequester" Theme="PrintSite" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc10" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>הדפסת בקשות</title>
      <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
</head>
<body dir=rtl>
    <form id="form1" runat="server" >
   <div id="DivMain" runat="server">
        <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
      <table style="width:680px;height:100%;" border=0>
      <tr>
                <td align=center>
                     <uc10:PrintReportHeader ID="PrintReportHeader1" runat="server" />
                </td>
            </tr>
   <tr>
    <td align=center valign=middle class="HospitalBlack" ><asp:Label ID=lblRequestsListHeader runat=server>רשימת דרישות תשלום</asp:Label></td>
   </tr>
   <tr>
    <td align=right>&nbsp;</td>
   </tr>
    <tr>
        <td align=center>
            <table width=100% class=tdpanelClassGray>
                <tr>
                    <td align=center>
                         <table width=920px dir=ltr cellpadding=2 >
                        <tr>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblAddressInfo runat=server>פרמטרים נוספים</asp:Label></td>
                            <td></td>
                            <td class=MapGrandfather align="right"><asp:Label ID=lblGeneralInfo runat=server>כללי</asp:Label></td>
                        </tr>
                        <tr>
                           
                        <td style="width:450px;height:120px" class=tdpanelClass valign=top>
                         <table width=440px cellpadding=2 cellspacing=0 border=0 dir=rtl>
                         <tr align=right>
                             <td width="14%">
                                        <asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                    </td>
                                    <td style="padding-bottom:6px" width="26%">
                                        <asp:Label ID="inpDateType" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                    <td width="3%">
                                        <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מ-</asp:Label>
                                    </td>
                                    <td dir="rtl" width="25%">
                                        <asp:Label ID="inpFromDate" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                    <td width="3%">
                                        <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד-</asp:Label>
                                    </td>
                                    <td dir="rtl" width="25%">
                                       <asp:Label ID="inpToDate" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                         </tr>
                          <tr align=right>
                             <td>
                                        <asp:Label ID="lblSumType" runat="server" CssClass="MapFather">סכום של</asp:Label>
                                    </td>
                                      <td style="padding-bottom:6px">
                                       <asp:Label ID="inpSumType" runat="server" CssClass="MapFather">סכום של</asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblSumFrom" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                    <td dir="rtl" >
                                        
                                         <asp:Label ID="inpSumFrom" runat="server" CssClass="MapFather"></asp:Label>
                                      
                                    </td>
                                    <td >
                                        <asp:Label ID="lblSumTo" runat="server" CssClass="MapFather">עד-</asp:Label>
                                    </td>
                                    <td dir="rtl" >
                                        
                                       <asp:Label ID="inpSumTo" runat="server" CssClass="MapFather"></asp:Label>
                                      
                                    </td>
                         </tr>
                         <tr align=right>
                             <td >
                                        <asp:Label ID="lblReportType" runat="server" CssClass="MapFather">סוג דוח</asp:Label>
                                    </td>
                                    <td dir="rtl" style="padding-bottom:6px" >
                                        <asp:Label ID="inpReportType" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                     <td align="left" colspan="2">
                                          
                                        </td>
                                        <td align="left" colspan="2">
                                           
                                        </td>
                                    
                         </tr>


                         </table>
                       </td>
                         <td style="width:10px"></td>
                         <td style="width:450px" class=tdpanelClass  valign=top>
                           <table width=440px cellpadding=2 cellspacing=0 border=0 dir=rtl>
                            <tr align=right>
                                     <td >
                                            <asp:Label ID="lblSearchBy" runat="server" CssClass="MapFather">איתור מדויק</asp:Label>
                                        </td>
                                        <td dir="rtl" style="padding-bottom:6px" >
                                             <asp:Label ID="inpSearchBy" runat="server" CssClass="MapFather"></asp:Label>
                                        </td>
                                        <td >
                                            <asp:Label ID="lblSearchValue" runat="server" CssClass="MapFather">מספר</asp:Label>
                                        </td>
                                        <td  >
                                               <asp:Label ID="inpSearchValue" runat="server" CssClass="MapFather">מספר</asp:Label>
                                    
                                        </td>
                                </tr>
                             <tr align=right>                                
                                <td width="20%"><asp:Label ID=lblPaymentSug runat=server CssClass=MapFather>סוג דרישה</asp:Label></td>
                                <td width="30%" dir=rtl style="padding-bottom:6px"><asp:Label ID=inpPaymentSug runat=server CssClass=MapFather></asp:Label></td>
                                <td width="20%"><asp:Label ID=lblDTmStatus runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                                <td width="30%" dir=rtl style="padding-bottom:6px" >
                                    <asp:Label ID=inpDTmStatus runat=server CssClass=MapFather></asp:Label>                

                                </td>
                                </tr> 
                                <tr align=right>                                
                                <td><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td  dir=rtl style="padding-bottom:6px"><asp:Label ID=inpRequesterGroup runat=server CssClass=MapFather></asp:Label>
                                  </td>
                                <td><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td dir=rtl style="padding-bottom:6px" >
                                 <asp:Label ID=inpRequesterDesc runat=server CssClass=MapFather></asp:Label>
                                </td>
                                </tr>
                           </table>
                           </td>
                 </tr>
            </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
           <tr >
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server ></asp:Label></td>
        </tr>
      
        <tr>
            <td align=center valign=top dir=ltr>
           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
                HorizontalAlign="Center" Width="860px"  DataKeyNames="TotalSumDebt"  >
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
               

                 <Columns>
                     <asp:BoundField DataField="DTMStatusDesc" HeaderText="סטטוס עדכני" 
                        >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      
                 <asp:BoundField DataField="TotalSumDebt" HeaderText="יתרת חוב" 
                         ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="TotalSumPayed" HeaderText="סכום שולם" 
                        ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                   <asp:BoundField DataField="TotalSumToPay" HeaderText="סכום לתשלום" 
                        ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                     <asp:BoundField DataField="DTMDevelopeDate" HeaderText="ת. דת''מ" 
                         ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                    </asp:BoundField >
                         <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                       >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="PaymentSug" HeaderText="סוג" 
                        >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                    
                   <asp:BoundField DataField="DTMNumberMosad" HeaderText="מס' דת''מ"   >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px/>
                    </asp:BoundField >
                
                </Columns>
              
            </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align=center>
                        <table width=650px cellpadding=1 cellspacing=1 border=0 al>
                            <tr align=left>
                                
                                <td  align=left><asp:Label ID=lblTotalPay runat=server CssClass=MapFather>סה"כ לתשלום:</asp:Label></td>
                                <td dir=rtl style="padding-right:5px" style="width:140px"><asp:Label ID=inpTotalPay runat=server 
                                        CssClass=MapGrandfather ></asp:Label></td>
                             
                                </tr>
                           
                        </table>
                    </td> 
        </tr>
        </table>
        </div>
          <asp:Button runat="server" Text="Button" style="display:none"  
            id="btnBuildExcel" onclick="btnBuildExcel_Click"
            />
         <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuidPDF onclick="btnBuidPDF_Click"  />
   <script>
       printFull();
       function MakeExcel() {
           var but = document.getElementById("<%=btnBuildExcel.ClientID %>");
           but.click();
       }
       function MakePDF() {
           var but = document.getElementById("<%=btnBuidPDF.ClientID %>");
           but.click();
       }
    </script>
    </form>
</body>
</html>

