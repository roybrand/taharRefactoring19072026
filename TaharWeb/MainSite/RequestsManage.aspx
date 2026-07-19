<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestsManage.aspx.cs" Inherits="MainSite_RequestsManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requests.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:100%;height:270px;border: 1px solid #0066CC;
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
  
     <table style="width:98%;height:100%;" border=0>
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2><asp:Label ID=lblRequestsListHeader runat=server>רשימת בקשות</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center colspan=2>
            <table width=100% class=tdpanelClass>
                <tr>
                    <td>
                        <table width=100% cellpadding=1 cellspacing=0 onkeypress="ononkeypress_global();" border="0">
                            <tr align=right>                                
                                <td width="5%"><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td width="9%" dir=rtl style="padding-bottom:6px" valign="top"><asp:ComboBox ID=inpRequesterGroup 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=80px AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" 
                                        TabIndex=1></asp:ComboBox></td>
                                <td width="5%"><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td width="9%" dir=rtl style="padding-bottom:6px" >
                                    <asp:ComboBox ID=inpRequester runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Suggest TabIndex=2 
                                        CssClass=CustomComboBoxStyle Width=80px Height="17px">
                                    </asp:ComboBox>
                                    
                                     <asp:Button ID="btnCheckRequester" runat="server" style="display:none;"  OnClick="btnCheckRequester_Click" />
                                    <!-- Requester Search -->                                                
                                    <div style="padding-top:4px"><asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=100px  
                                            TabIndex=2 AutoPostBack="true" OnTextChanged="inpRequesterSearch_TextChanged">
                                    </asp:TextBox></div>
                                    <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                        ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                            CompletionListCssClass="completionListElement"  CompletionInterval="500"
                                        CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButtonRequester" OnClientPopulated="onListPopulated">                                        
                                    </asp:AutoCompleteExtender>                                                                        
                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px"  BackColor=White />                                
                                </td>
                                <td width="5%"><asp:Label ID="lblRequesterSimuhin" runat="server" CssClass="MapFather">אסמכתה</asp:Label></td>
                                <td width="9%" dir="rtl"><asp:TextBox ID="inpRequesterSimuhin" runat="server" CssClass="InputTextClass" Width="75px"  TabIndex="2"></asp:TextBox></td>                                                             

                                <td width="5%"><asp:Label ID=lblTZNumber runat=server CssClass=MapFather>ת.ז.</asp:Label></td>
                                <td width="9%" dir=rtl>
                                    <asp:TextBox ID=inpTZNumber runat=server CssClass=InputTextClass Width=65px  
                                        TabIndex=3 AutoPostBack="True" ontextchanged="inpTZNumber_TextChanged"></asp:TextBox>
                                 </td>
                                 <td width="6%"><asp:Label ID=lblLastName runat=server CssClass=MapFather>שם משפחה</asp:Label></td>
                                <td width="9%" dir=rtl><asp:TextBox ID=inpLastName runat=server CssClass=InputTextClass Width=95px  TabIndex=4></asp:TextBox></td>
                                 <td width="5%"><asp:Label ID=lblFirstName runat=server CssClass=MapFather>שם פרטי</asp:Label></td>
                                <td width="9%" dir=rtl><asp:TextBox ID=inpFirstName runat=server CssClass=InputTextClass Width=110px  TabIndex=5></asp:TextBox></td>
                            </tr>

                            <tr align=right valign=middle>
                                <td width="5%"><asp:Label ID="lblUrgency" runat="server" CssClass="MapFather">דחיפות</asp:Label></td>
                                <td width="9%" dir=rtl style="padding-bottom:6px"><asp:ComboBox ID="inpUrgency" 
                                        runat="server" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="80px" AutoPostBack="True" Height="17px"  
                                        TabIndex=6></asp:ComboBox></td>
                                <td width="6%"><asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label></td>
                                <td  width="9%" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpDateType" runat="server" 
                                        DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="80px" AutoPostBack="True" Height="17px"  
                                        TabIndex="7">                                            
                                            <asp:ListItem Value="1" Selected="True">תאריך הקלדה</asp:ListItem>
                                            <asp:ListItem Value="2">תאריך ביטול</asp:ListItem>
                                        </asp:ComboBox>
                                </td>
                                 <td width="5%"><asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מ-</asp:Label></td>
                                <td width="10%" dir="rtl">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition="BottomLeft" OnClientShowing="showDate" >
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=65px 
                                      onchange="ValidateDate(this)" TabIndex=8></asp:TextBox>
                                         <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=9  />
                                        </td>
                                 <td width="5%"><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד-</asp:Label></td>
                                <td width="9%" dir=rtl>
                                <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=65px
                                        onchange="ValidateDate(this)" TabIndex=10></asp:TextBox>
                                         <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=11 />
                                </td>
                                <td width="5%"><asp:Label ID=lblRequestFormType runat=server CssClass=MapFather>סוג טופס</asp:Label></td>
                                <td width="9%" dir=rtl style="padding-bottom:6px"><asp:ComboBox ID=inpRequestFormType 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=75px AutoPostBack="True" Height="17px"  
                                        TabIndex=12></asp:ComboBox></td>
                                <td width="6%"><asp:Label ID=lblRequestFormStatus runat=server CssClass=MapFather>סטטוס טופס</asp:Label></td>
                                <td  width="9%" style="padding-bottom:6px"><asp:ComboBox ID=inpRequestFormStatus runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=90px AutoPostBack="True" Height="17px"  
                                        TabIndex=13></asp:ComboBox></td>

                              <tr align=right valign=middle>
                                <td width="5%"><asp:Label ID=lblRequestStatus runat=server CssClass=MapFather>סטטוס בקשה</asp:Label></td>
                                <td width="9%" dir=rtl style="padding-bottom:6px">
                                    <asp:ComboBox ID=inpRequestStatus 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=80px AutoPostBack="True" Height="17px"  
                                        TabIndex=14 onselectedindexchanged="inpRequestStatus_SelectedIndexChanged"></asp:ComboBox></td>
                                <td width="6%"><asp:Label ID=lblRequestReason runat=server CssClass=MapFather>סיבת סטטוס</asp:Label></td>
                                <td width="9%" style="padding-bottom:6px"><asp:ComboBox ID=inpRequestReason runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=80px AutoPostBack="False" Height="17px"  
                                        TabIndex=15></asp:ComboBox></td>                                
                                <td width="5%"><asp:Label ID=lblRequestNo runat=server CssClass=MapFather>מס' בקשה</asp:Label></td>                                
                                <td width="9%"><asp:TextBox ID=inpRequestNo runat=server CssClass=InputTextClass Width=55  TabIndex=16></asp:TextBox></td>
                                 <td width="5%"><asp:Label ID="lblTransferedTo" runat="server" CssClass="MapFather">הועבר אל</asp:Label></td>
                                <td width="9%" dir="rtl" style="padding-bottom:6px" align="right">
                                    <asp:ComboBox ID="inpTransferedTo" 
                                        runat="server" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="75px" AutoPostBack="True" 
                                        Height="17px" TabIndex="17"></asp:ComboBox></td>
                                <td width="5%"><asp:Label ID="lblDept" runat="server" CssClass="MapFather">חוב</asp:Label></td>
                                <td width="9%"><asp:CheckBox ID="inpDept" runat="server" Text=""  TabIndex="18"/></td>
                                <td width="5%">
                                    <asp:Label ID="lblUserName" runat="server" CssClass="MapFather">משתמש</asp:Label>
                                    <asp:Label ID="lblMosad" runat="server" CssClass="MapFather" Visible="false">מוסד</asp:Label></td>
                                <td width="9%" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpUserName" 
                                        runat="server" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="90px" Height="17px" 
                                        TabIndex="19"></asp:ComboBox><asp:Label ID="lblMosadNumber" runat="server" CssClass="NewsHead" Visible="false">10000</asp:Label></td>                                
                            </tr>
                            <tr align=right valign=middle>                                
                                <!--
                                <td colspan=2 style="padding-bottom:3px"><asp:Label ID=lblReqestDateInterval runat=server CssClass=MapFatherBlue>טווח תאריכי בקשות :</asp:Label>
                                </td>
                                <td width="5%"><asp:Label ID="lblClinic" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label></td>
                                <td colspan="8">
                                    <table width=100% cellpadding="0" cellspacing="0">
                                        <tr>
                                            
                                            <td dir="rtl" style="width:280px">
                                            </td>
                                        </tr>
                                    </table>
                                </td>-->
                                 <td colspan="9" align="left">                                   <asp:Button ID="btnExcelExport" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="15" Text="יצוא דוח לאקסל" OnClick="btnExcelExport_Click" />
                               </td>
                                 <td colspan="2" align="left">
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג בקשות" 
                                         CssClass=btnClassGreen Width=75% onclick="btnSearch_Click" TabIndex=15/></td>
                                 
                                <td align="left">
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" TabIndex=16 Width="99%"/>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:20px" valign=middle align=center colspan=2><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו בקשות בתחום המבוקש</asp:Label></td>
        </tr>
        
         <tr> 
         <td align=right><asp:HyperLink ID="lnkCreateRequest" runat="server" CssClass="lnkNewsHead" NavigateUrl="RequestMainForm.aspx?RequestID=0">צור בקשה חדשה</asp:HyperLink>
         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="lnkOpenBlockedTZ" runat="server" CssClass="lnkNewsHead" NavigateUrl="~/MainSite/OpenBlockedTZ.aspx" onclick="return GB_showCenter('פתיחת ת.ז. חסומה', this.href,230,300)">פתיחה יזומה של ת.ז. חסומה</asp:HyperLink>
         </td>
         <td align=left><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenRequestManagePrint()"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
    
        </tr>
        <tr>
            <td width="100%" align=left valign=top colspan=2 dir=ltr style="height:260px">
            <!--<div id="divContainer0" style="height: 220px; width: 980px;" class="GridViewContainer" > -->
                       
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div>             
               <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                Width="98%"
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" 
                DataKeyNames="RequestID,TZNumber, RequesterSimuhin, ReceiveDate, RequestReasonDesc, FormStatusDesc, StatusDateTime, RejectReasons, VSRReasons, Indication, OnlineOrderNumber,GroupDesc"  
                AllowPaging="True" 
                onrowdatabound="grdResult_RowDataBound">
    <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
    <Columns>
        <asp:BoundField DataField="UrgentTaarifName" HeaderText="דחיפות" SortExpression="UrgentTaarifName">
            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
        </asp:BoundField>

        <asp:TemplateField HeaderText="סוג טופס" SortExpression="FormTypeDesc">
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="10%" />
            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
            <ItemTemplate>
                <div dir="rtl">
                    <asp:Label ID="lblFormType" runat="server" Text='<%# Bind("FormTypeDesc") %>'></asp:Label>
                </div>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="סטטוס בקשה" SortExpression="StatusDesc">
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="10%" />
            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
            <ItemTemplate>
                <div dir="rtl">
                    <asp:Label ID="lblStatusDesc" runat="server" Text='<%# Bind("StatusDesc") %>'></asp:Label>
                </div>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:BoundField DataField="FirstName" HeaderText="שם פרטי" SortExpression="FirstName">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
        </asp:BoundField>
        <asp:BoundField DataField="LastName" HeaderText="שם משפחה" SortExpression="LastName">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
        </asp:BoundField>
        <asp:BoundField DataField="TZNumber" HeaderText="ת.ז." SortExpression="TZnumber">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
        </asp:BoundField>

        <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="16%" />
            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
            <ItemTemplate>
                <div dir="rtl">
                    <asp:Label ID="lblRequesterName" runat="server" Text='<%# Bind("RequesterName") %>'></asp:Label>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם" SortExpression="TZnumber">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="16%" />
        </asp:BoundField>

        <asp:BoundField DataField="CreateDate" HeaderText="ת. הקלדה" SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
        </asp:BoundField>
                    
        <asp:TemplateField HeaderText="מס' בקשה" SortExpression="RequestID">
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
            <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
            <ItemTemplate>
                <asp:LinkButton ID="btnRequestNumber" runat="server" Text='<%# Bind("FullRequestNumber") %>' onclick="btnRequestNumber_Click" ToolTip='<%# Bind("RequirementQty", " {0} :מספר דרישות לבקשה") %>'>
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
        
        
        <asp:BoundField DataField="OnlineOrderNumber" HeaderText="OnlineOrderNumber" Visible="false" />
    </Columns>
    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
    <AlternatingRowStyle BackColor="#d1dbf3" />
    <PagerSettings Visible="False" />
</asp:GridView>


       
           </div> 
            
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl colspan=2>
            <table width=100% cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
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

        <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
</div>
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
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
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
             // for other panel width of extender 
             function onListPopulated() {

                 var completionList = $find("<%=inpRequesterSearchAutoCompleteExtender.ClientID%>").get_completionList();
                 completionList.style.width = '600';
             }
             function MakeExcel() {

                 win = window.open("../ExcelReportsPages/RequestsManageForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
                 win.focus();

             }
   </script>

      
    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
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
