<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequestMainForm.aspx.cs" Inherits="MainSite_PrintRequestMainForm" Theme="PrintSite"  EnableEventValidation = "false"%>

<%@ Register src="../Controls/PrintRequestGeneralInfo.ascx" tagname="PrintRequestGeneralInfo" tagprefix="uc1" %>

<%@ Register src="../Controls/PrintRequestDemographyInfo.ascx" tagname="PrintRequestDemographyInfo" tagprefix="uc2" %>

<%@ Register src="../Controls/PrintRequestAddtionalRequests.ascx" tagname="PrintRequestAddtionalRequests" tagprefix="uc3" %>
<%@ Register src="../Controls/PrintRequestDeptsInfo.ascx" tagname="PrintRequestDeptsInfo" tagprefix="uc4" %>
<%@ Register src="../Controls/PrintRequestOtherInformation.ascx" tagname="PrintRequestOtherInformation" tagprefix="uc5" %>
<%@ Register src="../Controls/PrintRequestRequirementsList.ascx" tagname="PrintRequestRequirementsList" tagprefix="uc6" %>
<%@ Register src="../Controls/PrintRequestStatusHistory.ascx" tagname="PrintRequestStatusHistory" tagprefix="uc7" %>
<%@ Register src="../Controls/PrintRequestThreatmentSteps.ascx" tagname="PrintRequestThreatmentSteps" tagprefix="uc8" %>



<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register src="../Controls/PrintRequestAttachments.ascx" tagname="PrintRequestAttachments" tagprefix="uc9" %>
<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc10" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>הדפסת בקשה</title>
</head>
<body dir=rtl>
    <form id="form1" runat="server">
  
  
        <div id="DivMain" runat="server" style="text-align:center">
             <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
            <table cellpadding=0 cellspacing=0 style="height:165px;width:90%" >
            <tr>
                <td align=center>
                     <uc10:PrintReportHeader ID="PrintReportHeader1" runat="server" />
                </td>
            </tr>
             <tr>
                <td align=center>
                    <span class="MapFather" style="font-weight:bold">הדפסת פרטי בקשה</span>
                </td>
            </tr>
                    <tr>
                    <td valign=top align=right >
                  
                   <table cellpadding=0 cellspacing=0 width=40% runat=server id=tblParams >
                            
                             <tr style="height:130px;" align=right>
                                <td class=tdpanelClass valign=top align="center">
                                 <table width=90% cellpadding=0 cellspacing=5 >
                                       <tr>
                                         <td align=right style="width:30%"><asp:Label ID=Label1 runat=server CssClass="MapFather">מספר בקשה</asp:Label></td>
                                            <td align=right style="width:70%"><asp:Label ID=inpRequestNumber runat=server Width="50%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequesterGroup runat=server CssClass="MapFather">קבוצת גורם מבקש</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequesterGroup runat=server CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequester runat=server CssClass="MapFather">גורם מבקש</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequester runat=server  CssClass="MapFather"></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblTZNumber runat=server CssClass="MapFather">ת. ז.</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpCheckNumber runat=server 
                                                    CssClass=MapFather ></asp:Label>-<asp:Label ID=inpTZNumber runat=server Width="88%" CssClass=MapFather ></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblLastName runat=server CssClass="MapFather">שם</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpLastName runat=server  CssClass=MapFather ></asp:Label>&nbsp;<asp:Label ID=inpFirstName runat=server  CssClass=MapFather ></asp:Label></td>
                                           
                                        </tr>
                                          <tr>
                                         <td align=right style="width:40%"><asp:Label ID=lblSimuhin runat=server CssClass="MapFather">אסמכתא</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSimuhin runat=server Width="74%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                              
                                </tr>
                             
                            </table>
                        </td>
                    </tr>
                   <%-- <tr>
                        <td align=right runat=server id=trPrintRequestGeneralInfo >
                            <uc1:PrintRequestGeneralInfo ID="PrintRequestGeneralInfo" runat="server" />
                         </td>
                     </tr>--%>
                       <tr>
                        <td align=right>
                            <uc6:PrintRequestRequirementsList ID="PrintRequestRequirementsList" runat="server" />
                                 <br />
                         </td>
                     </tr>
                    <%--   <tr>
                        <td align=right>
                           <uc8:PrintRequestThreatmentSteps ID="PrintRequestThreatmentSteps" runat="server" />
                         </td>
                     </tr>
                     --%>
                   <%--  <tr>
                        <td align=right>
                            <uc2:PrintRequestDemographyInfo ID="PrintRequestDemographyInfo" runat="server" />
                         </td>
                     </tr>--%>
                    
                     <%-- <tr>
                        <td align=right style="display:none">
                            <uc4:PrintRequestDeptsInfo ID="PrintRequestDeptsInfo" runat="server" />
                         </td>
                     </tr>--%>
                      <%--<tr>
                        <td align=right>
                            <uc3:PrintRequestAddtionalRequests ID="PrintRequestAddtionalRequests"  runat="server" />
                         </td>
                     </tr>--%>
                     <%-- <tr>
                        <td align=right>
                           <uc7:PrintRequestStatusHistory ID="PrintRequestStatusHistory" runat="server" />
                         </td>
                     </tr>
                      <tr>
                        <td align=right>
                           
                            <uc9:PrintRequestAttachments ID="PrintRequestAttachments" runat="server" />
                         </td>
                     </tr>
                      <tr>
                        <td align=right>
                            <uc5:PrintRequestOtherInformation ID="PrintRequestOtherInformation" runat="server" />
                         </td>
                     </tr>
                     --%>
                      
                   
                    </table>
        </div>
                     <asp:Button runat="server" Text="Button" style="display:none"  id=btnBuildExcel onclick="btnBuildExcel_Click"  />
         <asp:Button runat="server" Text="Button" style="display:none"     id=btnBuidPDF onclick="btnBuidPDF_Click"
            />
                   
                 
      
   <script>
       printFull();

       function MakeExcel() {
           var but = document.getElementById("<%=btnBuildExcel.ClientID %>");
           but.click();
       }
       function printpr() {
           var OLECMDID = 7;
           /* OLECMDID values:    * 6 - print    * 7 - print preview    * 1 - open window    * 4 - Save As    */
           var PROMPT = 1; // 2 DONTPROMPTUSER
           var WebBrowser = '<OBJECT ID="WebBrowser1" WIDTH=0 HEIGHT=0 CLASSID="CLSID:8856F961-340A-11D0-A96B-00C04FD705A2"></OBJECT>';
           document.body.insertAdjacentHTML('beforeEnd', WebBrowser);
           WebBrowser1.ExecWB(OLECMDID, PROMPT);
           WebBrowser1.outerHTML = ""; return false;
       }
       function MakePDF() {
           var but = document.getElementById("<%=btnBuidPDF.ClientID %>");
             but.click();
         }
    </script>
    
   
    
   
   
  
   
    
    
    
    </form>
</body>
</html>
