<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementsSonsManagment.aspx.cs" Inherits="MainSite_RequirementsSonsManagment" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:980px;height:400px;border: 1px solid #0066CC;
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
         .style1
         {
             width: 109px;
         }
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:980px;height:100%;" border=0>
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2><asp:Label ID=lblRequestsListHeader runat=server>דוח תתי דרישות בעלי סטטוס שונה</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center colspan=2>
            <table width=980px class=tdpanelClass>
                <tr>
                    <td>
                        <table width=970px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" border=0>
                            <tr align=right>
                                
                                <td style="width:100px"><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px;padding-bottom:6px"><asp:ComboBox ID=inpRequesterGroup 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=105 AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" TabIndex=1></asp:ComboBox></td>
                                <td class="style1" ><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px;padding-bottom:6px" >
                                    <asp:ComboBox ID=inpRequester runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Append TabIndex=2 
                                        CssClass=CustomComboBoxStyle Width=105 Height="17px" AutoPostBack="True" 
                                        onselectedindexchanged="inpRequester_SelectedIndexChanged">
                                    </asp:ComboBox>

                                    <asp:Button ID="btnCheckRequester" runat="server" style="display:none;"  OnClick="btnCheckRequester_Click" />
                                    <!-- Requester Search -->                                                
                                    <asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=152px  
                                            TabIndex=2 AutoPostBack="true" OnTextChanged="inpRequesterSearch_TextChanged">
                                    </asp:TextBox>
                                    <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                        ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                            CompletionListCssClass="completionListElement" CompletionInterval="500"
                                        CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanelRequester" OnClientItemSelected="ClickButtonRequester">                                        
                                    </asp:AutoCompleteExtender>                                                                        
                                    <asp:Panel ID="autocompleteDropDownPanelRequester" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />                                
                                </td>
                                 <td ><asp:Label ID=lblNohal runat=server CssClass=MapFather>נוהל</asp:Label></td>
                                <td >
                                    <asp:ComboBox ID="inpNohal" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                         Width="80">
                                        <asp:ListItem Value="0">הכל</asp:ListItem>
                                        <asp:ListItem Value="1">רגיל</asp:ListItem>
                                        <asp:ListItem Value="2">נוהל 4</asp:ListItem>
                                        <asp:ListItem Value="3">נוהל 8</asp:ListItem>
                                    </asp:ComboBox>
                                  </td> 
                                  <td style="width:100px"></td>
                                    <td style="width:100px;padding-bottom:6px" valign=top>
                                
                                  </td>                       
                                <td style="width:100px">
                                    <asp:Label ID="lblClinic" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label>
                                </td>
                                 
                                 <td dir=rtl style="width:190px" >
                                    <asp:TextBox ID=inpClinic runat=server CssClass=InputTextClass Width=180  TabIndex=13></asp:TextBox>
                               <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/ClinicsAutoComplite.asmx" 
                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpClinic"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel">
                                        
                            </asp:AutoCompleteExtender>
                            <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White/>
                            
                                 </td>

                            </tr>
                              <tr align=right valign=middle>
                                <td >
                                    <asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                  </td>
                                <td valign=top>
                                    <asp:ComboBox ID="inpDateType" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                        TabIndex="0" Width="80">
                                        <asp:ListItem Value="1">לדרישה</asp:ListItem>
                                        <asp:ListItem Value="2">לבקשה</asp:ListItem>
                                    </asp:ComboBox>
                                  </td>
                                  <td ><asp:Label ID=lblFromDate runat=server CssClass=MapFather>מתאריך</asp:Label></td>
                                <td dir=rtl >
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID=inpFromDate Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=65 
                                        onchange="ValidateDate(this)"  TabIndex=8></asp:TextBox>
                                         <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=9  />
                                        </td>
                                 <td class="style1" ><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td dir=rtl >
                                <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=65 
                                        onchange="ValidateDate(this)" TabIndex=10></asp:TextBox>
                                         <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=11 />
                                        </td>
                                <td ><asp:Label ID=lblStatus runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                                <td dir=rtl style="padding-bottom:6px">
                                    <asp:ComboBox ID=inpStatus runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=105 AutoPostBack="True" Height="17px"  
                                        TabIndex=7 onselectedindexchanged="inpStatus_SelectedIndexChanged"></asp:ComboBox></td>
                                <td ><asp:Label ID=lblStatusInner runat=server CssClass=MapFather>סטטוס פנימי</asp:Label></td>
                               
                                <td  style="padding-bottom:3px">
                                    <asp:ComboBox ID="inpStatusInner" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="Simple" 
                                        Height="17px" TabIndex="8" Width="155px" 
                                        onselectedindexchanged="inpStatusInner_SelectedIndexChanged">
                                    </asp:ComboBox>
                                  </td>
                                 
                            </tr>
                              <tr align=right valign=middle>
                               
                                <td>
                                    <asp:Label ID="lblSortType" runat="server" CssClass="MapFather"  style="display:none">מיון </asp:Label>
                                </td>
                                <td dir=rtl style="display:none">
                                    <asp:ComboBox ID="inpSortType" runat="server" AutoCompleteMode="Suggest"  
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                        TabIndex="0" Width="80">
                                        <asp:ListItem Value="1">תאריך</asp:ListItem>
                                        <asp:ListItem Value="2">שם משפחה+ פרטי</asp:ListItem>
                                        <asp:ListItem Value="3">סטטוס</asp:ListItem>
                                    </asp:ComboBox>
                                </td>
                                 <td >
                                    <asp:Label ID="lblViewComment" runat="server" CssClass="MapFather"  style="display:none">הצג הערה</asp:Label>
                                  </td>
                                <td dir=rtl style="padding-bottom:6px;display:none" align=right>
                                    <asp:ComboBox ID="inpViewComment" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                        TabIndex="0" Width="100px">
                                        <asp:ListItem Value="0">ללא</asp:ListItem>
                                        <asp:ListItem Value="1">כללית</asp:ListItem>
                                        <asp:ListItem Value="2">ליחידה</asp:ListItem>
                                        <asp:ListItem Value="3">לגורם מבקש</asp:ListItem>
                                    </asp:ComboBox>
                                  </td>
                                     
                                </td>
                                <td >
                                            
                                </td>
                                <td>
                                            
                                </td>
                                <td>
                                            
                                </td>
                                <td dir=rtl >
                                  
                                </td>
                               
                               <td align=left>
                               
                                </td>
                                 <td colspan=3 align=left>
                                  <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" TabIndex=16/>
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג דרישות" 
                                         CssClass=btnClassGreen Width=150 onclick="btnSearch_Click" TabIndex=15/></td>
                               </tr>
                          </td>       
                       </tr>
                      </table>    
                </tr>
            </table>
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center colspan=2><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו תתי דרישות בתחום המבוקש</asp:Label></td>
        </tr>
        
         <tr> 
         
         <td align=left colspan=2  ><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenRequirementSonsPrint()" Text="הפק דוח"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
    
   </tr>
        <tr>
            <td align=left valign=top colspan=2 dir=ltr style="height:400px;">
             <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
               <div >             
               <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="false" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  
                HorizontalAlign="Center" Width="960px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                    
                   
                    <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="CreateDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי"  SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=130px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" Visible=false  SortExpression="StatusDesc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px  />
                    </asp:BoundField >
                        <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק"  SortExpression="FileTypeDesc"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"   />
                    </asp:BoundField >
                   
                
                  <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName" SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                   <asp:BoundField DataField="FULLTZNumber" HeaderText="ת.ז." SortExpression="TZNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=90px />
                    </asp:BoundField >
                    
                            <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName"  SortExpression="RequesterName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                      <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="דרישת אב" SortExpression="RequestID,RequirementParentID">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("FullFatherRequirementNumber") %>' Width=90px onclick=""></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                   <asp:BoundField  HeaderText="תת דרישה"  DataField="RequirementNumber"  SortExpression="RequirementNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <PagerSettings Visible="False" />
            </asp:GridView>

           </div> 
            
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl colspan=2>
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
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        <div class=messageBoxTip id=divComment style="position:absolute;display:none;right:20%" >
          <div class="VEShadowTip" > </div>
                <div class=messageBoxInsideTip>
                   <asp:Label ID=lblCommentRow runat=server CssClass=MapFather ></asp:Label> 
                </div>
        </div> 

        <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
</div>
 <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <script>
            function ononkeypress_global() {

                var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                if (key1 == 13) {

                    if (messagebox.style.display == 'inline')
                        messagebox.style.display = 'none';
                    else {
                        var button = document.getElementById("<%=btnSearch.ClientID %>");
                        button.click();
                    }
                }
            }
  </script>
        <script language=javascript>
            function RefreshPage() {

                btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                btnRefresh1.click();
            }
            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
            if (document.getElementById("<%=grdResult.ClientID %>") != null)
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
            var CurrentTitle = "";
            function EndRequest(sender, args) {
                if (document.getElementById("<%=grdResult.ClientID %>") != null)
                    FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
               

            }
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }
            function ViewComment(rowobj) {
                CurrentTitle = rowobj.title;
                if (rowobj.title > '') {

                    var div1 = document.getElementById("divComment");
                    var message = document.getElementById("<%=lblCommentRow.ClientID %>");

                    rowobj.title = "";
                    message.innerHTML = CurrentTitle;
                    ev = window.event;
                    div1.style.top = ev.clientY;
                    div1.style.display = "inline";
                }

            }
            function HideDiv(rowobj) {
                var div1 = document.getElementById("divComment");
                var message = document.getElementById("<%=lblCommentRow.ClientID %>");
                message.innerHTML = "";
                div1.style.display = "none";
                rowobj.title = CurrentTitle;
            }
     </script>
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
                 // make it invisible
                 updateProgressDiv.style.display = 'none';
             }

             function ClickButtonRequester(source, eventArgs) {
                 var btn = document.getElementById("<%=btnCheckRequester.ClientID %>");
                 btn.click();
             }
   </script>

      
    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
        </ContentTemplate>
        </asp:UpdatePanel>
        </asp:Content>
