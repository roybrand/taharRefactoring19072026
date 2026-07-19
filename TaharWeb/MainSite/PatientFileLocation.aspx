<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientFileLocation.aspx.cs" Inherits="MainSite_PatientFileLocation" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
         <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body dir=rtl>
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" >
             </asp:ToolkitScriptManager >
      <asp:UpdatePanel ID=pnlMainUpdate runat=server >
        <ContentTemplate>
  
  <table style="width:860px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital">
    <asp:Label ID=lblRequestsListHeader runat=server>רשימת תיקים מארכיון פנימי</asp:Label>
    </td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=860px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=860px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" >
                                                                
                               <tr>
                                   <td style="width:20px">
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
                                   <td style="width:10px" align=right>
                                        </td>
                                   <td style="width:50px" align=right>
                                      <asp:Label ID="lblFileTypes" runat="server" CssClass="MapFather">סוג קובץ</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:100px" align=right>
                                       <asp:DropDownList ID=inpFileTypes runat=server Width=110px>
                                        
                                       </asp:DropDownList>
                                   </td>
                                     <td style="width:40px" align=right>
                                      <asp:Label ID="lblArchive" runat="server" CssClass="MapFather"></asp:Label>
                                   </td>
                                   <td dir="rtl">
                                       <asp:DropDownList ID=inpArchive runat=server Width=130px Visible=false>
                                        
                                       </asp:DropDownList>
                                   </td>
                                   <td>
                                       <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnSearch_Click" Text="הצג תיקים" Width="80" />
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
            <td style="height:30px" valign=middle align=center>
            <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו ביקורים תיקים המבוקש</asp:Label>
            </td>
        </tr>
      <tr>
        <td  valign=top style="border:2px solid darkblue;height:350px">
               <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                
                HorizontalAlign="Center" PageSize="15" Width="860px" 
                onpageindexchanging="grdResult_PageIndexChanging" DataKeyNames="FileType,ArchiveCode,SiteCode,isChecked">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                 <asp:TemplateField>
                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllChecked_CheckedChanged" />
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ArchiveCode" HeaderText="קוד ארכיון" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle HorizontalAlign="Right" Width=70px Height=20px/>
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="ArchiveDesc" HeaderText="שם ארכיון"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px  />
                    </asp:BoundField >
                       <asp:BoundField DataField="SiteCode" HeaderText="קוד אתר" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=40px />
                    </asp:BoundField >
                       <asp:BoundField DataField="SiteDesc" HeaderText="שם אתר" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" />
                    </asp:BoundField >
                    
                                     
                    <asp:BoundField DataField="LocationCode" HeaderText="קוד מיקום" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                    <asp:BoundField DataField="LocationDesc" HeaderText="מיקום תאור" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ReasonFileNotInPlaceDesc" HeaderText="סיבת העדרות" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                 
                  
                    
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
        </td>
      </tr>
         <tr>
        <td align=center>
            <table width=860px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=850px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" >
                                                                
                               <tr>
                                   <td style="width:750px">
                                      
                                   </td>
                                   <td>
                                       <asp:Button ID="btnCreateRequirements" runat="server" CssClass="btnClassGreen" 
                                            Text="שלח הזמנה" onclick="btnCreateRequirements_Click" />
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
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לשלוח הזמנה לתיקים</asp:Label>  </td>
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

