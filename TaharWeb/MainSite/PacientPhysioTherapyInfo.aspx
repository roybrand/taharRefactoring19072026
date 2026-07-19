<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PacientPhysioTherapyInfo.aspx.cs" Inherits="MainSite_PacientPhysioTherapyInfo"  Theme="MainSite"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="../Controls/PsycoRestrictionMessage.ascx" tagname="PsycoRestrictionMessage" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
         <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body dir=rtl style="margin:0px">
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" >
             </asp:ToolkitScriptManager >
       <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  <table style="width:880px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת טיפולי פיזיותרפיה של מבוטח</asp:Label></td>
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
                                   <td dir="rtl" style="width:90px" align=right>
                                       <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:30px">
                                       <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:150px" align=right>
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
                                   <td align=left>
                                       <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnSearch_Click" Text="הצג ביקורים" Width="100" />
                                   </td>
                                   <td>
                                       <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnClear_Click" Text="נקה תחום" />
                                   </td>
                                
                               </tr>
                       
                        </table>
                    </td>
                </tr>
            </table>
        </td>
      </tr>
       <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו טיפולים בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td>
         <table width=100%>
            <tr>
        <td colspan=2 align=right><asp:Label ID=lblOtherMosdot runat=server CssClass="NewsHeadUrgen"></asp:Label></td>
      </tr>
            <tr>
                <td style="width:700px;height:400px" valign=top id=tdResult runat=server>
                  <asp:GridView ID="grdUnits" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  Width="650px"
                HorizontalAlign="Center" PageSize="15"
                onpageindexchanging="grdResult_PageIndexChanging" DataKeyNames="UnitCode,Mosad,isChecked,VisitNumber,UnitDesc,MosadName,MikumFileGroupDesc" 
                onselectedindexchanged="grdUnits_SelectedIndexChanged" 
                onsorting="grdUnits_Sorting" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                    <asp:TemplateField HeaderText="">
                     <HeaderTemplate>
                       <span style="color:White">סמן</span>
                            
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkCheckForRequirement" runat="server" OnCheckedChanged="chkisChecked_CheckedChanged" AutoPostBack=true/>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center />
                    </asp:TemplateField>
              
                    <asp:TemplateField HeaderText="קוד יחידה" SortExpression="UnitCode">
                        <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                        <ItemTemplate>           
                            <asp:LinkButton ID="lnkUnitCode" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("UnitCode") %>' Width=90px onclick="lnkUnitCode_Click" ></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>         
                    <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה" 
                        SortExpression="UnitDesc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=280px />
                    </asp:BoundField >
                      <asp:BoundField DataField="MosadName" HeaderText="מחוז" 
                        SortExpression="MosadName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                    <asp:BoundField DataField="MikumFileGroupDesc" HeaderText="סוג מע' תיעוד" SortExpression="MikumFileGroupDesc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor="White"/>
                        <ItemStyle  HorizontalAlign="Right" Width="150px" />
                    </asp:BoundField >
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <SelectedRowStyle BackColor="#003399" ForeColor="white" />
            </asp:GridView>
            </td>
            <td valign=top align=left>
                  <asp:GridView ID="grdVisits" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  Width="150px"
                HorizontalAlign="Center" PageSize="15"  GridLines=Both
                onpageindexchanging="grdVisits_PageIndexChanging" 
                      DataKeyNames="VisitNumber,UnitCode" Visible=true>
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                                   
                  <asp:BoundField DataField="EntranceDate" HeaderText="תאריך ביקור" 
                          DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=150px Height=20px/>
                    </asp:BoundField >
                
                    
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 </asp:GridView>
            </td>
            </tr>
            </table>
        </td>
      </tr>
       <tr>
        <td align=center>
            <table width=880px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=870px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" >
                                                                
                               <tr>
                                   <td style="width:750px" align="right">
                                      
                                       <uc1:PsycoRestrictionMessage ID="PsycoRestrictionMessage1" runat="server" />
                                      
                                   </td>
                                   <td>
                                       <asp:Button ID="btnCreateRequirements" runat="server" CssClass="btnClassGreen" 
                                            Text="צור דרישות" onclick="btnCreateRequirements_Click" />
                                   </td>
                                   <td style="width:100px"><asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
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

     <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לייצור דרישות אוטומטיות</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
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
                function viewYesNo() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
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
