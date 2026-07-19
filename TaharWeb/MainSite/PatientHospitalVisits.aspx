<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientHospitalVisits.aspx.cs" Inherits="MainSite_PatientHospitalVisits" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="../Controls/PsycoRestrictionMessage.ascx" tagname="PsycoRestrictionMessage" tagprefix="uc1" %>

<%@ Register src="../Controls/HospitalMizurData.ascx" tagname="HospitalMizurData" tagprefix="uc2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../JSFunctions/EditorInit.js"></script>
     <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
         <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body dir=rtl style="margin:0px">
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" >
 </asp:ToolkitScriptManager >
             <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server"/>
<script type="text/javascript" language="javascript">
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        setScrollPos();
    }
    function saveScrollPos() {
        var Scrollparam = document.getElementById("<%=ScrollPos%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if (divScroll)
                Scrollparam.value=divScroll.scrollTop ;
        }
    }
    function setScrollPos() {
        var Scrollparam = document.getElementById("<%=ScrollPos%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if(divScroll)
                divScroll.scrollTop = Scrollparam.value;
        }
    }
</script> 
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
        <td valign=top>
        <table width=980px border=0 id=tblResult runat=server>
            <tr>
                <td style="width:970px" class="tdpanelClass" valign=top>
                <div style="width:960px;height:400px;overflow-y:scroll;vertical-align:top"  onscroll="saveScrollPos();" id="divScroll">
                     <asp:GridView ID="grdVisits" runat="server" AllowPaging="false" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                 Height="20px"  PageSize=10 Width=95% 
                HorizontalAlign="Center" 
                onpageindexchanging="grdResult_PageIndexChanging" OnSorting="grdVisits_Sorting"
                         DataKeyNames="VisitNumber,SystemCode,UnitCode,StateStatusCode,IvhunStatusCode,StateDate,IvhunDate,PlacementCode,DischargeStateCode,ConfidentialVisit,isAppeared,UnitNotExists" >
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
                    

                      <asp:BoundField DataField="VisitNumber" HeaderText="מספר קבלה" 
                        SortExpression="VisitNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                   
                     <asp:BoundField DataField="EntranceDate" HeaderText="ת. קבלה" 
                          DataFormatString="{0:dd/MM/yyyy}" SortExpression="EntranceDate"> 
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=80px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ExitDate" HeaderText="ת. שחרור"  DataFormatString="{0:dd/MM/yyyy}" SortExpression="ExitDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=80px  />
                    </asp:BoundField >
                    
                    <asp:TemplateField SortExpression="SystemCodeDesc"  HeaderText="סוג ביקור">
                       
                        <ItemTemplate>
                           <asp:Label ID="inpSystemCodeDesc" runat="server" Text='<%# Bind("SystemCodeDesc") %>'  ></asp:Label>
                           <asp:LinkButton ID="lnkSystemCodeDesc" runat="server" Text='<%# Eval("SystemCodeDesc", "**{0}")%>' CssClass="lnkNewsHead" ToolTip='קיים מידע מזעור '  OnClick="lnkSystemCodeDesc_Click"></asp:LinkButton>

                        </ItemTemplate>
                        <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=70px />
                    </asp:TemplateField>          

                    <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה" Visible=false>
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >

                    <asp:TemplateField SortExpression="UnitDesc"  HeaderText="שם יחידה">
                       
                        <ItemTemplate>
                           <asp:Label ID="inpUnitDesc" runat="server" Text='<%# Bind("UnitDesc") %>' ToolTip='<%# Eval("UnitCode", "קוד יחידה: {0}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px />
                    </asp:TemplateField>                                                                                               
                  <asp:BoundField DataField="EntranceDateUNit" HeaderText="ת. כניסה" 
                          DataFormatString="{0:dd/MM/yyyy}" SortExpression="EntranceDateUNit">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Center" Width=70px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ExitDateUNit" HeaderText="ת. יציאה"  DataFormatString="{0:dd/MM/yyyy}" SortExpression="ExitDateUNit">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=70px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="DischargeStateDesc" HeaderText="סיבת שחרור" SortExpression="DischargeStateDesc" >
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
                       <asp:BoundField  HeaderText="מיקום לוגי" DataField="PlacementName"     SortExpression="PlacementName"   >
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
            
            <table cellpadding="1" cellspacing="1" width="100%" border="0">
                <tr>
                     <td align="right"> <uc1:PsycoRestrictionMessage ID="PsycoRestrictionMessage1" runat="server" /></td>
                   
                    <td align="left"> 
                        <asp:Button ID="btnVisitsHospLetter" runat="server"   CssClass="btnClassGreen" 
                Text="מכתב ביקורים"  Width="120px"   TabIndex="19" OnClick="btnVisitsHospLetter_Click"
                 /> 
                        <asp:Button ID="btnCreatFullCase" runat="server"   CssClass="btnClassGreen" 
                Text="צור דרישת תיק מלא"  Width="120px"   TabIndex="19" 
                onclick="btnCreatFullCase_Click" /> 
            
            <asp:Button runat=server id=btnCreate   Text="צור דרישות" Width=120px 
                CssClass=btnClassGreen    TabIndex="20" onclick="btnCreate_Click" />
                 <asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
                            CssClass=btnClassRed 
                            OnClientClick="if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide(); " /></td>
               
                </tr>

            </table>
        
          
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
                            class=btnClassRed  onclick="javascript:viewYesNoVisits()"/> </td>
                    
                        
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
                            class=btnClassRed  onclick="javascript:viewYesNoFullVisits()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
     <div class=messageBox id=divYesNoLetterVisits  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblLetterText runat=server> האם ברצונך לייצור דרישות אוטומטית למכתב ביקורים</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesLetter Text="כן" Width=70px 
                            CssClass=btnClassGreen  OnClick="btnYesLetter_Click" /> </td>
                        <td valign=bottom align=center ><input type=button id=Button2 value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoLetterVisits()"/> </td>
                    
                        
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

     <asp:HyperLink ID="lnkMisurDataForVisit" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalHospitalMizurData" runat="server" 
                    Drag="true"
                   TargetControlID="lnkMisurDataForVisit"
                   PopupControlID="pnlMisurDataForVisit" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlMisurDataForVisit" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlMisurDataForVisit" runat="server"  CssClass="PopUp" Width=650px Height=300px>
<uc2:HospitalMizurData ID="ctrHospitalMizurData" runat="server" />

</asp:Panel>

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
                function viewYesNoFullVisits() {

                    var divReject = document.getElementById("<%=divYesNoFull.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
                }

                function viewYesNoVisits() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
                }
                
                function viewYesNoLetterVisits() {

                    var divReject = document.getElementById("<%=divYesNoLetterVisits.ClientID %>");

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
