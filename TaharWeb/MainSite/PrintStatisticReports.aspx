<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintStatisticReports.aspx.cs" Inherits="MainSite_PrintStatisticReports" Theme="PrintSite" %>

<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת בקשות</title>    

    <style>
    .lastRowStyle
        {
            font-size: 13px;
            font-weight:bold;
            color: black;
        }
    </style>
</head>



<body dir="rtl">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div id="DivMain">
            <table style="width:100%;height:100%;" border="0" id="divDoc" runat="server">
                <tr>
                    <td align="center" valign="middle" class="MapFather" dir="rtl">
                        <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
                    </td>
                </tr>
               <tr>
                    <td align="center" valign="middle" class="HospitalBlack"><asp:Label ID="Label1" runat="server">דוחות סטטיסטיים</asp:Label></td>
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
                                            <td width="5%">
                                                <asp:Label ID="lblReportType" runat="server" CssClass="MapFather">סוג דוח</asp:Label>
                                            </td>                                
                                            <td width="15%" dir="rtl" style="padding-bottom:6px">
                                                <asp:Label ID="inpReportType" runat="server" CssClass="MapGrandfather" Width="150px"></asp:Label>
                                            </td>
                                            <td width="5%">
                                                <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                            </td>
                                            <td width="10%" dir="rtl" style="padding-bottom:6px">
                                                <asp:Label ID="inpFromDate" runat="server" CssClass="MapGrandfather" Width="90px"></asp:Label>
                                            </td>
                                            <td width="5%">
                                                <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                            </td>
                                            <td width="10%" dir="rtl" style="padding-bottom:6px">
                                                <asp:Label ID="inpToDate" runat="server" CssClass="MapGrandfather" Width="90px"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
        
                <tr id=trNoRowsMesage runat=server>
                    <td style="height:30px" valign=middle align=center>
                        <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו רשומות בתחום המבוקש</asp:Label></td>
                </tr>
              
                <tr>          
                     <td align=left>
                         <asp:HyperLink ID=lnkPrint runat=server NavigateUrl="javascript:PrintReport()" Text="הפק דוח">
                             <img src="../SitePics/printer.gif" style="border:none"/>
                         </asp:HyperLink>
                     </td>    
                </tr>                
            </table>

            <asp:Panel id="pnlReport" runat="server" HorizontalAlign="Center" Width="100%">

            </asp:Panel>
        </div>
        <%--<asp:Button runat="server" Text="Button" style="display:none"  
            id="btnBuildExcel" onclick="btnBuildExcel_Click" />--%>
    </ContentTemplate>
    <%--<Triggers>
        <asp:PostBackTrigger ControlID="btnBuildExcel" />
    </Triggers>--%>
  </asp:UpdatePanel>
   <script>
       printFull();

       //function MakeExcel() {
       //    win = window.open("../ExcelReportsPages/RequestsManageForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
       //    win.focus();
       //}

    </script>
   
    </form>
</body>
</html>
