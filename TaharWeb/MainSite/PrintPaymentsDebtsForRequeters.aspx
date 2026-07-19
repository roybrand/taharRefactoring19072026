<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintPaymentsDebtsForRequeters.aspx.cs" Inherits="MainSite_PrintPaymentsDebtsForRequeters" %>


<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת בקשות</title>
</head>
<body dir=rtl>
   <form id="form1" runat="server" >
         <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
    <asp:UpdatePanel id=pnlMainUpdate runat=server>
    <ContentTemplate>
   <div id="DivMain" runat="server">
       <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
    <table style="width:100%;height:100%;" border=0>
        <tr>
            <td align=left valign=middle class="MapFather" dir=rtl>
                <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
            </td>
        </tr>
        <tr>
            <td align=center valign=middle class="HospitalBlack" >דוח חובות לקוחות לפי קבוצת ותק החוב</td>
        </tr>
        <tr>
            <td align=right>&nbsp;</td>
        </tr>
        <tr>
        <td align=center>
            <table width=92% id="tblParams" class=tdpanelClassGray>
                 <tr align="center"> 
                    <td>
                        <table width=80% dir="rtl">
                            <tr>
                                 <td align="left" width="15%">
                                   <asp:Label ID=lblRequesterGroupDesc runat=server CssClass=MapFather>קב' גורם מבקש </asp:Label>:
                                </td>
                                  <td  align="right" width="18%">
                                    <asp:Label ID=inpRequesterGroupDesc runat=server  CssClass=MapFather></asp:Label>
                                </td> 
                                   <td align="left" width="10%">
                                   <asp:Label ID=lblRequesterDesc runat=server CssClass=MapFather>גורם מבקש</asp:Label>:
                                </td>     
                                                             
                                  <td  align="right" width="30%">
                                    <asp:Label ID=inpRequesterDesc  runat=server  CssClass=MapFather></asp:Label>
                                </td>
                              
                                 <td align="left" width="7%">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>:
                                </td>
                                  <td  align="right" width="10%">
                                    <asp:Label ID=inpFromDate runat=server  CssClass=MapFather></asp:Label>
                                </td> 
                                   <td align="left" width="15%">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>:
                                </td>     

                                  <td  align="right">
                                    <asp:Label ID=inpToDate runat=server  CssClass=MapFather></asp:Label>
                                </td>
                              
                               
                                                     
                              
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td style="height:30px" valign=middle align=center>
            <asp:Label ID="lblSearchResult" CssClass="MapFather" runat="server">לא נמצאו לקוחות בתחום המבוקש</asp:Label>
        </td>
    </tr>
    <tr>
        <td align=left>&nbsp;</td>
    </tr>
    <tr>
        <td align=center valign=top dir=rtl>
           
                <asp:GridView ID="grdResult" runat="server" 
            AllowSorting="True" AutoGenerateColumns="False" 
                Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
            HorizontalAlign="Center" Width="92%"    >
              
            <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Center" />
       <Columns>       
                     <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם" 
                        SortExpression="GroupDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="9%" />
                    </asp:BoundField >     
                      <asp:BoundField DataField="RequesterCode" HeaderText="קוד גורם" 
                        SortExpression="RequesterCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="6%" />
                    </asp:BoundField >                            
                    <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                      <HeaderStyle ForeColor="Black" HorizontalAlign=Right/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblRequesterName" runat="server" Text='<%# Bind("RequesterName") %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:BoundField DataField="DTMCode" HeaderText="דרישת תשלום" SortExpression="DTMCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField>
                      <asp:BoundField DataField="DTMDevelopeDate" HeaderText="ת. דרישת תשלום"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="DTMDevelopeDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=9%/>
                    </asp:BoundField >
                  
                    <asp:TemplateField HeaderText="0-30 יום" SortExpression="IntervalSum1"  >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum1" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum1")) > 0 ? Eval("IntervalSum1","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>          
                   
                    <asp:TemplateField HeaderText="31-60 יום" SortExpression="IntervalSum2"  >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum2" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum2")) > 0 ? Eval("IntervalSum2","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>       
                     <asp:TemplateField HeaderText="61-90 יום" SortExpression="IntervalSum3"  >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum3" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum3")) > 0 ? Eval("IntervalSum3","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>       
                     <asp:TemplateField HeaderText="91-120 יום" SortExpression="IntervalSum4"  >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum4" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum4")) > 0 ? Eval("IntervalSum4","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>       
                     <asp:TemplateField HeaderText="מעל 120 יום" SortExpression="IntervalSum5"  >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum5" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum5")) > 0 ? Eval("IntervalSum5","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>   
                <asp:BoundField DataField="GeneralComment" HeaderText="הערה" 
                        SortExpression="GeneralComment" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="13%" />
                    </asp:BoundField >         
                </Columns> 
        </asp:GridView>               
        </td>
    </tr>
    </table>
     </div>   
         <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuildExcel onclick="btnBuildExcel_Click"
            />
         <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuidPDF onclick="btnBuidPDF_Click"
            />
    </ContentTemplate>
     <Triggers>
    <asp:PostBackTrigger ControlID="btnBuildExcel" />
         <asp:PostBackTrigger ControlID="btnBuidPDF" />
</Triggers>
    </asp:UpdatePanel>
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
