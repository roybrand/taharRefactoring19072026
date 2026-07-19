<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequestMainFormFather.aspx.cs" Inherits="PrintRequestMainFormFather" Theme="PrintSite" EnableEventValidation="false" %>

<%@ Register src="~/Controls/PrintRequestRequirementListFather.ascx" tagname="PrintRequestRequirementsList" tagprefix="uc6" %>



<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc10" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת בקשה</title>
</head>
<body dir=rtl>
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
      </asp:ToolkitScriptManager>
        
   <table style="width:935px;height:100%;margin-top:0px" border=0 cellpadding=0 cellspacing=0>
    <tr>
        <td align=center>
       
        <asp:UpdatePanel ID=pnlUpdate runat=server>
        <ContentTemplate>
            <div id="DivMain" runat="server">
                 <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
            <table cellpadding=0 cellspacing=0 style="height:165px;width:90%">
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
                    <td valign=top align=right>
                  
                     <table cellpadding=0 cellspacing=0 width=40% runat=server id=tblParams >
                            
                             <tr style="height:130px;">
                                <td class=tdpanelClass valign=top align=right>
                                 <table width=350px cellpadding=0 cellspacing=5 >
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
                  
                       <tr>
                        <td align=right>
                            <uc6:PrintRequestRequirementsList ID="PrintRequestRequirementsList" runat="server" />
                                 <br />
                         </td>
                     </tr>
                  
                      
                   
                    </table>
                </div>
                      <asp:Button runat="server" Text="Button" style="display:none"  id=btnBuildExcel onclick="btnBuildExcel_Click"  />
              <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuidPDF onclick="btnBuidPDF_Click"  />
                    </ContentTemplate>
                      <Triggers>
                     <asp:PostBackTrigger ControlID="btnBuildExcel" />
                            <asp:PostBackTrigger ControlID="btnBuidPDF" />
                     </Triggers>
                    </asp:UpdatePanel>
                     </td>
        </tr>
        </table>
    
    
     <script>
         window.print();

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
