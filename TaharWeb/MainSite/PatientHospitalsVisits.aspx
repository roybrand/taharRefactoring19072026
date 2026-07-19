<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientHospitalsVisits.aspx.cs" Inherits="MainSite_PatientHospitalsVisits" Theme="MainSite"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
  
  <table style="width:985px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת ביקורים של המבוטח</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=980px border=0>
                <tr>
                    <td class=tdpanelClass>
                        <table width=960px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" >
                                                                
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
                                   <td >
                                               <asp:Label ID="lblVisitType" runat="server" CssClass="MapFather">סוג ביקור</asp:Label></td>
                                           <td>

                                   <asp:DropDownList ID="inpVisitType" runat="server" Width=100px>
                                       <asp:ListItem Text="הכל" Value="0"/>
                                       <asp:ListItem Text="אשפוז" Value="1"/>
                                       <asp:ListItem Text="מיון" Value="2"/>
                                       <asp:ListItem Text="מרפאות חוץ" Value="3"/>
                                   </asp:DropDownList>
                                   </td>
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
       <tr id=trNoRowsMesage runat=server valign=top style="height:450px">
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו ביקורים בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td>
        <table width=980px border=0 id=tblResult runat=server>
            <tr>
                <td style="width:420px;height:400px" class="tdpanelClass" valign=top>
                <div style="width:420px;height:400px">
                     <asp:GridView ID="grdVisits" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                 Height="20px"  PageSize=15
                HorizontalAlign="Center" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                         DataKeyNames="VisitNumber,SystemCode" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   
                     <asp:TemplateField HeaderText="בחר">
                     <HeaderTemplate>
                        <span style="color:White">בחר</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     </HeaderTemplate>
                          <ItemTemplate>
                           <asp:CheckBox ID="chkChoose" runat="server" oncheckedchanged="chkChoose_CheckedChanged" AutoPostBack=true Checked='<%# Bind("isChoosen") %>'/>
                         </ItemTemplate>
                          <HeaderStyle   HorizontalAlign="Center"  ForeColor=White/>
                           <ItemStyle  HorizontalAlign="Center" Width=40px />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="מספר קבלה">
                         <ItemTemplate>
                             <asp:LinkButton ID="lnkVisits" runat="server" Text='<%# Bind("VisitNumber") %>' onclick="lnkVisits_Click"></asp:LinkButton>
                         </ItemTemplate>
                         <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                         <ItemStyle HorizontalAlign="Right" Width="80px" />
                     </asp:TemplateField>
                   
                     <asp:BoundField DataField="EntranceDate" HeaderText="ת. קבלה" 
                          DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=80px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ExitDate" HeaderText="ת. שחרור"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=80px  />
                    </asp:BoundField >
                    
                     <asp:BoundField HeaderText="סוג ביקור" DataField="SystemCodeDesc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=70px />
                        </asp:BoundField >
                   
                                                      
                  
                     <asp:TemplateField HeaderText="סמן לפרטים נוספים">
                     <HeaderTemplate>
                        <span style="color:White">סמן לפרטים נוספים</span>
                            <br />
                            <asp:CheckBox ID="chkisAllMoreChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllMoreChecked_CheckedChanged" />
                     </HeaderTemplate>
                         <ItemTemplate>
                            <asp:CheckBox ID="chkMoreData" runat="server"  oncheckedchanged="chkMoreData_CheckedChanged" AutoPostBack=true Checked='<%# Bind("isMoreData") %>' />
                         </ItemTemplate>
                           <HeaderStyle   HorizontalAlign="Center"  ForeColor=White/>
                           <ItemStyle  HorizontalAlign="Center" Width=70px />
                     </asp:TemplateField>
                                    
                                                      
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <SelectedRowStyle BackColor="#003399" ForeColor="white" />
            </asp:GridView>
            </div>
                </td>
                <td align=left valign=top class="tdpanelClass" style="width:530px;height:400px">
                 <div style="width:520px;overflow-X:scroll;height:430px">
                  <asp:GridView ID="grdUnits" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" Width=520px PageSize=10
                HorizontalAlign="Center"
                onpageindexchanging="grdUnits_PageIndexChanging" 
                         DataKeyNames="UnitCode,StateStatusCode,IvhunStatusCode,StateDate,IvhunDate,PlacementCode"                          >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה" Visible=false>
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                                     
                    <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px />
                    </asp:BoundField >
                   
                   
                  <asp:BoundField DataField="EntranceDate" HeaderText="ת. כניסה" 
                          DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=70px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ExitDate" HeaderText="ת. יציאה"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=70px  />
                    </asp:BoundField >
                       <asp:TemplateField HeaderText="מצב הגליון">
                         
                           <ItemTemplate>
                               <table border="0" cellpadding="0" cellspacing="0" width=100%>
                                   <tr>
                                       
                                       <td align=right> <asp:Label ID="lblStateStatus" runat="server" Text='<%# Bind("StateStatusName") %>'></asp:Label></td>
                                   </tr>
                                    <tr>
                                      
                                       <td align=right> <asp:Label ID="lblStateDate" runat="server" Text='<%# Bind("StateDate") %>'></asp:Label></td>
                                   </tr>
                               </table>
                              
                           </ItemTemplate>
                           <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                           <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="מצב איבחון">
                       
                        <ItemTemplate>
                             <table border="0" cellpadding="0" cellspacing="0" width=100%>
                                   <tr>
                                       
                                       <td align=right> <asp:Label ID="lblIvhunStatus" runat="server" Text='<%# Bind("IvhunStatusname") %>'></asp:Label></td>
                                   </tr>
                                    <tr>
                                      
                                       <td align=right> <asp:Label ID="lblIvhunDate" runat="server" Text='<%# Bind("IvhunDate") %>'></asp:Label></td>
                                   </tr>
                               </table>
                        </ItemTemplate>
                           <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                           <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:TemplateField>
                       <asp:BoundField  HeaderText="מיקום לוגי" DataField="PlacementName"        >
                          <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                           <ItemStyle HorizontalAlign="Right" Width="70px" />
                    </asp:BoundField >
                  
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
                  </div>
                </td>
            </tr>
        </table>
              
        </td>
      </tr>
       <tr>
        <td align=left>
         <asp:Button ID="btnCreatFullCase" runat="server"   CssClass="btnClassGreen" 
                Text="צור דרישת תיק מלא"  Width="120px"   TabIndex="19" 
                onclick="btnCreatFullCase_Click" /> 
            <asp:Button ID="btnViewMoreData" runat="server"   CssClass="btnClassGreen" 
                Text="הצג פרטים נוספים"  Width="120px"   TabIndex="19" 
                onclick="btnViewMoreData_Click" /> 
            <asp:Button runat=server id=btnCreate   Text="צור דרישות" Width=120px 
                CssClass=btnClassGreen    TabIndex="20" onclick="btnCreate_Click" />
                 <asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
                            CssClass=btnClassRed 
                            OnClientClick="if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide(); " />
        </td>
      </tr>
    </table>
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
        <div class=messageBox id=divYesNoFull  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblFullText runat=server> האם ברצונך לייצור דרישות לתיק מלא</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesFull Text="כן" Width=70px 
                            CssClass=btnClassGreen  OnClick="btnYesFull_Click" /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoFull value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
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
