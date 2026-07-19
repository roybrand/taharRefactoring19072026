<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsUndoneAUtoStat.aspx.cs" Inherits="MainSite_PrintRequirementsUndoneAUtoStat" %>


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
            <td align=center valign=middle class="HospitalBlack" >דוח דרישות שלא השתנו אוטומטית לסגור  (בעקבות תשלום)</td>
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
            <asp:Label ID="lblSearchResult" CssClass="MapFather" runat="server">לא נמצאו דרישות בתחום המבוקש</asp:Label>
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

                     <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה"  ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField>     
                    <asp:BoundField DataField="FullRequestNumber" HeaderText="בקשה"  ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField> 
                    <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם"  ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=14%/>
                    </asp:BoundField>     

                    <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=18% />
                    </asp:BoundField>

                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז."  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=9% />
                    </asp:BoundField >

                    <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=12% />
                    </asp:BoundField >

                    <asp:BoundField DataField="CancelReason" HeaderText="סיבה"   >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=14% />
                    </asp:BoundField >

                    <asp:BoundField DataField="CreateDate" HeaderText="תאריך תשלום" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor="Black"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"   />
                    </asp:BoundField >

                    <asp:TemplateField HeaderText="האם נצפה"   >
                        <HeaderStyle ForeColor="Black" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblifViewed" runat="server" Text='<%# Convert.ToInt32(Eval("WasViewed")) > 0 ? "כן" : "לא" %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>   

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
