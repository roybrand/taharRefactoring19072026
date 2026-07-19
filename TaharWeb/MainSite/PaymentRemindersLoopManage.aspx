<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentRemindersLoopManage.aspx.cs" Inherits="MainSite_PaymentRemindersLoopManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="sPaymentRemindersLoopManage.aspxpe="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:980px;height:320px;border: 1px solid #0066CC;
            overflow-y:scroll;
         }        
        .WrapperDiv TH {
            position:relative;
        }
        .WrapperDiv TR 
        {
	        /* Needed for IE */
            height:0px;
        } 
        
    </style>
   

  <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:980px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>הפקת מכתבים לחייבים בלולאה</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=980px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=960px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                                    <td  ><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td dir=rtl  ><asp:DropDownList ID=inpRequesterGroup 
                                        runat=server  
                                         Width=140px AutoPostBack="True"  DataTextField="GroupDesc" DataValueField="RequesterGroup" 
                                        OnSelectedIndexChanged="inpRequesterGroups_SelectedIndexChanged" 
                                        TabIndex=1></asp:DropDownList></td>
                              <td style="width:80px"><asp:Label ID=lblRequesters runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                               <td dir=rtl style="width:200px;" >
                                <asp:DropDownList ID=inpRequesters runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       
                                       DataTextField="RequesterName" DataValueField="RequesterRowID" OnSelectedIndexChanged="inpRequesters_SelectedIndexChanged" ></asp:DropDownList>
                                </td>
                            <td style="width:80px;padding-right:20px">
                            </td>
                               <td dir=rtl style="width:200px;" >
                                
                                </td>
                                <td align=left>
                                 <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td>
                         <asp:Button ID="btnSendRemindersInLoop" runat="server" CssClass="btnClassGreen" Text="שלח מכתבים בלולאה" 
                            Width="120px" OnClick="btnSendRemindersInLoop_Click"  />
                            </td>
                          
                     <td>       
                         &nbsp;</td>
                   
                    </td>
                </tr>
            </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות</asp:Label></td>
        </tr>
        
        
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="960px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,DTMNumber,InnerStatus,RequesterIDReal"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:TemplateField>
                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"      oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"    oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>

                    </asp:TemplateField>
                   <asp:BoundField DataField="RemainToPay" HeaderText="סכום" 
                        SortExpression="RemainToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                      <asp:BoundField DataField="CreateDate" HeaderText="ת. דרישת תשלום" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                      <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField > 
                         <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >

                 
                    
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("FullRequirementNumber") %>' Width=80px onclick="return GB_showCenter('פרטי דרישה', this.href,555,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DTMNumberMosad" HeaderText="מס' דת''מ" 
                        SortExpression="DTMNumberMosad" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                      <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                        SortExpression="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=180px />
                    </asp:BoundField >
                
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <PagerSettings Visible="False" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl>
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
     
        </table>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
     <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:none; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם לייצור מכתבים בלולאה</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
      <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
            <div class="VEShadow" style="width:100px;height:100px"> </div>
            <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
                <img src="../SitePics/indicator.gif" />
            </div>
        </div>
         <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <script language=javascript>

            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
            FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
            function FreezeGridViewHeader(gridID, wrapperDivCssClass) {
                var grid = document.getElementById(gridID);

                if (grid != null) {
                    grid.style.visibility = 'hidden';

                    var div = null;

                    if (grid.parentNode != null) {
                        //Find wrapper div output by GridView
                        div = grid.parentNode;
                        if (div.tagName == "DIV") {
                            div.className = wrapperDivCssClass;
                            div.style.overflow = "auto";
                        }
                    }
                    var tags = grid.getElementsByTagName('TBODY');
                    if (tags != null) {
                        var tbody = tags[0];
                        var trs = tbody.getElementsByTagName('TR');
                        var headerHeight = 8;
                        if (trs != null) {
                            headerHeight += trs[0].offsetHeight;
                            var headTR = tbody.removeChild(trs[0]);

                            var head = document.createElement('THEAD');
                            head.appendChild(headTR);
                            grid.insertBefore(head, grid.firstChild);
                        }
                        //Needed for Firefox
                        tbody.style.height =
                      (div.offsetHeight - headerHeight) + 'px';
                        tbody.style.overflowX = "hidden";
                        tbody.overflow = 'auto';
                        tbody.overflowX = 'hidden';
                    }
                    grid.style.visibility = 'visible';
                }
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(EndRequest);

            function EndRequest(sender, args) {
                FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');

            }
            function RefreshPage() {
                btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                btnRefresh1.click();

            }
            function viewYesNo() {

                var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                  if (divReject.style.display == 'none')
                      divReject.style.display = 'inline';
                  else
                      divReject.style.display = 'none';
            }
            function onUpdating() {
                // get the update progress div
                var updateProgressDiv = $get('updateProgressDiv');
                // make it visible
                updateProgressDiv.style.display = 'inline';

            }

            function onUpdated() {
                // get the update progress div
                var updateProgressDiv = $get('updateProgressDiv');
                // make it invisible
                updateProgressDiv.style.display = 'none';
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
</asp:Content>