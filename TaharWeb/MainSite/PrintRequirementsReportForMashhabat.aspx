<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsReportForMashhabat.aspx.cs" Inherits="MainSite_PrintRequirementManage" Theme="PrintSite"  EnableEventValidation = "false"%>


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
            <td align=center valign=middle class="HospitalBlack" >דוח דרישות לגורמים</td>
        </tr>
        <tr>
            <td align=right>&nbsp;</td>
        </tr>
        <tr>
        <td align=center>
            <table width=99% id="tblParams" class=tdpanelClassGray>
                 <tr align="center"> 
                    <td>
                        <table width=100% dir="rtl">
                            <tr>
                                 <td align="left" width="10%">
                                   <asp:Label ID=lblRequesterGroupDesc runat=server CssClass=MapFather>קב' גורם מבקש </asp:Label>:
                                </td>
                                  <td  align="right" width="17%">
                                    <asp:Label ID=inpRequesterGroupDesc runat=server  CssClass=MapFather></asp:Label>
                                </td> 
                                   <td align="left" width="12%">
                                   <asp:Label ID=lblRequesterDesc runat=server CssClass=MapFather>גורם מבקש</asp:Label>:
                                </td>     
                                                             
                                  <td  align="right" width="20%">
                                    <asp:Label ID=inpRequesterDesc  runat=server  CssClass=MapFather></asp:Label>
                                </td>
                              
                                 <td align="left" width="7%">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>:
                                </td>
                                  <td  align="right" width="10%">
                                    <asp:Label ID=inpFromDate runat=server  CssClass=MapFather></asp:Label>
                                </td> 
                                   <td align="left" width="10%">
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
            <asp:Label ID="lblSearchResult" CssClass="MapFather" runat="server">לא נמצאו בקשות בתחום המבוקש</asp:Label>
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
            HorizontalAlign="Center" Width="99%"    >
              
            <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Center" />
            <Columns>                    
                <asp:TemplateField HeaderText="מספר דת''מ">
                    <HeaderStyle ForeColor=Black />
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    <ItemTemplate>           
                        <asp:Label ID="lblDTMNumber" runat="server" Text='<%# Convert.ToInt32(Eval("DTMNumber")) > 0 ? Eval("DTMNumber") : String.Empty %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה">
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=11%/>
                </asp:BoundField>

                <asp:BoundField DataField="TZNumber" HeaderText="ת.ז.">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=7% />
                </asp:BoundField >
                <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                </asp:BoundField >
                <asp:BoundField DataField="BirthDate" HeaderText="ת. לידה"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                </asp:BoundField >
                <asp:BoundField DataField="ReceiveDate" HeaderText="תאריך פניה"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                </asp:BoundField >
                <asp:BoundField DataField="RequesterSimuhin" HeaderText="מספר פניה">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                </asp:BoundField>
                <asp:BoundField DataField="RequestSignDate" HeaderText="תאריך חותמת"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                </asp:BoundField >
                <asp:BoundField DataField="ClinicName" HeaderText="שם מרפאה">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=12% />
                </asp:BoundField>
                <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק נדרש">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=10% />
                </asp:BoundField>
                <asp:BoundField DataField="DoctorName" HeaderText="שם רופא">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                </asp:BoundField>
                <asp:BoundField  DataField="StatusInnerDescMashhabat" HeaderText="סטטוס">
                    <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=11% />
                </asp:BoundField>                     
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
