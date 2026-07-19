<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientFileLocation.ascx.cs" Inherits="Controls_PatientFileLocation" %>
   
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
   <asp:UpdatePanel ID=pnlMainUpdate runat=server >
        <ContentTemplate>
  
  <table style="width:860px;height:100%;" border=0 dir=rtl>
   
    <tr>
        <td align=center>
            <table width=860px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=860px cellpadding=1 cellspacing=1 >
                                                                
                               <tr>
                                   
                                  <%-- <td style="width:70px" align=right>
                                      <asp:Label ID="lblFileTypes" runat="server" CssClass="MapFather">סוג קובץ</asp:Label>
                                   </td>--%>
                                   <td dir="rtl" style="width:100px" align=right>
                                     <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnSearch_Click" Text="הצג תיקים" Width="80" />
                                     <%--  <asp:DropDownList ID=inpFileTypes runat=server Width=110px>
                                        
                                       </asp:DropDownList>--%>
                                   </td>
                                   <td style="width:600px" align=right dir=rtl>
                                   <asp:Label ID=lblOtherArchives runat=server CssClass="MapFatherRed"></asp:Label>
                                   </td>
                                  
                                   <td>
                                       <asp:Button ID="btnCreateRequirements" runat="server" CssClass="btnClassGreen" 
                                           onclick="btnCreateRequirements_Click" Text="שלח הזמנה" />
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
            <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו ביקורים לתיקים המבוקשים</asp:Label>
            </td>
        </tr>
      <tr >
        <td  valign=top style="border:2px solid darkblue;height:130px" id=tdGrid runat=server>
               <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                
                HorizontalAlign="Center" PageSize="5" Width="860px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                   DataKeyNames="FileType,ArchiveCode,SiteCode,isChecked" 
                   style="margin-bottom: 0px">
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
                     <asp:TemplateField HeaderText="קוד ארכיון">
                         <ItemTemplate>
                             <asp:LinkButton ID="lnkbArchiveCode" runat="server"  Text='<%# Bind("ArchiveCode") %>' onclick="lnkbArchiveCode_Click"></asp:LinkButton>
                         </ItemTemplate>
                         <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                         <ItemStyle Height="20px" HorizontalAlign="Right" Width="70px" />
                    </asp:TemplateField>
                
                    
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
                  <SelectedRowStyle BackColor="#9CF1F5" />
            </asp:GridView>
             
        </td>
      </tr>
      <tr >
        <td  valign=top style="border:2px solid darkblue;height:110px" dir=ltr>
            <div style="float:left;margin-right:5px">
                                                                 <table class="MapFather" cellspacing="0" align="Center" rules="all" border="1" style="height:20px;width:860px;border-collapse:collapse;">
							<tr class="headergrid" align="right" style="height:35px;">
								<th align="center" scope="col" style="color:White;width:100px">ת. שחרור</th>
                                <th align="center" scope="col" style="color:White;width:77px">ת. כניסה</th>
                                <th align="right" scope="col" style="color:White;">יחידה</th>
                                <th align="right" scope="col" style="color:White;width:80px">קוד יחידה</th>
                               <th align="right" scope="col" style="color:White;width:100px">מס קבלה</th>
                                <th align="right" scope="col" style="color:White;width:45px">דרישה</th>
                                <th align="center" scope="col" style="color:White;width:50px"><asp:CheckBox ID="chkisAllReqChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllReqChecked_CheckedChanged" /></th>
							</tr>
                            </table>
                                                            </div>
                                                           
                                                            <div style="width:860px;height:80px;border-bottom:solid 2px  #5078B3;overflow-y:scroll;" >
                                                                 <asp:GridView ID="grdSubRequirements" runat="server" AutoGenerateColumns="False" CssClass="MapFather" 
                                                             Height="20px"  ShowHeader="false"
                                                            HorizontalAlign="Center" Width="98%"   DataKeyNames="RequirementID,RequirementParentID,MosadArchive,UnitCode">
                                                            <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                                                            <Columns>
                                                             
                                                                  <asp:BoundField DataField="FileToDate" HeaderText="ת. שחרור"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                                                                 <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                                                                </asp:BoundField >
                                                                 <asp:BoundField DataField="FileFromDate" HeaderText="ת. כניסה" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                                                                 <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                                                                </asp:BoundField >
                                                                
                                                              
                                                                   <asp:BoundField DataField="UnitDesc" HeaderText="יחידה"   >
                                                                 <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                                                                </asp:BoundField >
                                                                  <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה"   >
                                                                 <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                                                                </asp:BoundField >
                                                                   <asp:BoundField DataField="KabalNumber" HeaderText="קבלה"   >
                                                                 <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                                                                </asp:BoundField >
                                                                  <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה"   >
                                                                 <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                                                                </asp:BoundField >
                                                                 
                                                                <asp:TemplateField HeaderText="סמן">
                                                                       <ItemTemplate>
                                                                         <asp:CheckBox ID="chkSign" runat="server"  Width=30px AutoPostBack=true   oncheckedchanged="chkSign_CheckedChanged"></asp:CheckBox>
                                                                      </ItemTemplate>
                                                                      <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                                      <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="30px" />
                                                                  </asp:TemplateField>
                                                            </Columns>
                                                           
                                                            <AlternatingRowStyle BackColor="#d1dbf3" />
                                                            <SelectedRowStyle BackColor="#9CF1F5" />
                                                        </asp:GridView> 

                                                            </div>  
                                                             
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

      <div class=messageBox id=divYesNoFile  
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
                            class=btnClassRed  onclick="javascript:viewYesNoFile()"/> </td>
                    
                        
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
                function viewYesNoFile() {

                    var divReject = document.getElementById("<%=divYesNoFile.ClientID %>");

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
    