<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClicksKehilaInfo.aspx.cs" Inherits="MainSite_ClicksKehilaInfo" Theme="MainSite" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
         <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body  dir=rtl>
   <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" >
             </asp:ToolkitScriptManager >
       <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  <table style="width:880px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת ביקורים בקהילה</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=880px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=870px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" >
                                                                
                               <tr>
                                   <td style="width:30px">
                                       <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:80px" align=right>
                                       <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:30px">
                                       <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:130px" align=right>
                                       <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:10px">
                                       &nbsp;</td>
                                   <td>
                                       <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                   </td>
                                   <td dir="rtl">
                                     <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                           TargetControlID="inpFromDate" PopupButtonID=btnFromDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                       </asp:CalendarExtender>
                                       <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                           Width="75" onchange="ValidateDate(this)" OnClientShowing="showDate"></asp:TextBox>
                                           <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                                   </td>
                                   <td>
                                       <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                   </td>
                                   <td dir="rtl">
                                      <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                           TargetControlID="inpToDate"  PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                       </asp:CalendarExtender>
                                       <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" Width="75"  onchange="ValidateDate(this)" OnClientShowing="showDate"></asp:TextBox>
                                        <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                                   </td>
                                   <td>
                                       <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnSearch_Click" Text="הצג טיפולים" Width="100" />
                                   </td>
                                   <td>
                                       <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnClear_Click" Text="נקה תחום" />
                                   </td>
                                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
                            CssClass=btnClassRed 
                            
                                            OnClientClick="if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide(); " 
                                             />
                           </td>
                               </tr>
                       
                        </table>
                    </td>
                </tr>
            </table>
        </td>
      </tr>
       <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו ביקורים בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td>
         <table width=100%>
            <tr>
                <td style="width:600px" valign=top>
                    &nbsp;</td>
            <td valign=top align=left>
                  &nbsp;</td>
            </tr>
            </table>
        </td>
      </tr>
    </table>
      <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none;" onclick="this.style.display='none'" >
          <div class="VEShadow" > </div>
                <div class=messageBoxInside >
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label>
                 </div>
            </div>
    <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
    </div>
            <script>
                function onUpdating() {
                    // get the update progress div
                    var updateProgressDiv = $get('updateProgressDiv');
                    // make it visible
                    updateProgressDiv.style.display = 'inline';

                }

                function onUpdated() {
                    // get the update progress div
                    var updateProgressDiv = $get('updateProgressDiv');
                    updateProgressDiv.style.display = 'none';
                }
                function ValidateDate(objdate) {
                    var date = document.getElementById(objdate.id);
                    var box = document.getElementById("<%=divMessage.ClientID %>");
                    var message = document.getElementById("<%=lblMessage.ClientID %>");
                    Validate_Date(date, box, message);
                }
                
            </script>
    </ContentTemplate>
    </asp:UpdatePanel> 
        <asp:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender" runat="server" TargetControlID=pnlMainUpdate BehaviorID="animation">
                                                 <Animations>
                                                        <OnUpdating>
                                                            <Parallel duration="0">
                                                                <%-- place the update progress div over the gridview control --%>
                                                                <ScriptAction Script="onUpdating();" />  
                                                                <%-- fade-out the GridView --%>
                                                                <FadeOut minimumOpacity=".5" />
                                                             </Parallel>
                                                        </OnUpdating>
                                                        <OnUpdated>
                                                            <Parallel duration="0">
                                                                <%-- fade back in the GridView --%>
                                                                <FadeIn minimumOpacity=".5" />
                                                                <%--find the update progress div and place it over the gridview control--%>
                                                                <ScriptAction Script="onUpdated();" /> 
                                                            </Parallel> 
                                                        </OnUpdated>
                                                    </Animations>

                                                </asp:UpdatePanelAnimationExtender>
         
      
     <script>
         function ononkeypress_global() {

             var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;

             if (key1 == 13) {

                 var button = document.getElementById("<%=btnSearch.ClientID %>");
                 button.click();
             }
         }
  </script>
    </form>
</body>
</html>
