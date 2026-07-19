<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AllPaymentsManagment.aspx.cs" Inherits="MainSite_AllPaymentsManagment" MasterPageFile="~/MainSite/MainSite.master"  Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="~/Controls/GeneralPaymentPanell.ascx" tagname="GeneralPaymentPanel" tagprefix="uc1" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requests.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:930px;height:270px;border: 1px solid #0066CC;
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
         .InputTextClass
         {}
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:98%;height:100%;" border=0>
       <tr>
            <td align=center valign=middle class="Hospital" colspan=2>
                <asp:Label ID=lblRequestsListHeader runat=server>ניהול דרישות תשלום</asp:Label>
            </td>
       </tr>  
        <tr>
            <td align=center colspan=2>
                <table width=920px dir=ltr cellpadding=2 >
                    <tr>
                        <td class=MapGrandfather align="right"><asp:Label ID=lblAddressInfo runat=server>פרמטרים נוספים</asp:Label></td>
                        <td></td>
                        <td class=MapGrandfather align="right"><asp:Label ID=lblGeneralInfo runat=server>כללי</asp:Label></td>
                    </tr>
                    <tr>                           
                        <td style="width:450px;height:120px" class=tdpanelClass valign=top>
                            <table width=440px cellpadding=2 cellspacing=0 border=0 dir=rtl>
                        <tr align=right>
                            <td width="14%">
                                    <asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                </td>
                                <td style="padding-bottom:6px" width="26%">
                                    <asp:ComboBox ID="inpDateType" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" TabIndex="7" Width="100px">
                                           
                                        <asp:ListItem  Value="1">תאריך דת''מ/ד.ת</asp:ListItem>
                                        <asp:ListItem Value="2">תאריך תשלום</asp:ListItem>
                                        <asp:ListItem Value="3">תאריך ביטול</asp:ListItem>
                                    </asp:ComboBox>
                                </td>
                                <td width="3%">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מ-</asp:Label>
                                </td>
                                <td dir="rtl" width="25%">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnFromDate" 
                                        PopupPosition="BottomLeft" TargetControlID="inpFromDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="8" Width="65px"></asp:TextBox>
                                    <asp:ImageButton ID="btnFromDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png"  />
                                </td>
                                <td width="3%">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד-</asp:Label>
                                </td>
                                <td dir="rtl" width="25%">
                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" 
                                        TargetControlID="inpToDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="9" Width="65px"></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" />
                                </td>
                        </tr>
                        <tr align=right>
                            <td>
                                    <asp:Label ID="lblSumType" runat="server" CssClass="MapFather">סכום של</asp:Label>
                                </td>
                                    <td style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpSumType" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" TabIndex="10" Width="100px">
                                           
                                    </asp:ComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblSumFrom" runat="server" CssClass="MapFather">מ-</asp:Label>
                                </td>
                                <td dir="rtl" >
                                        
                                    <asp:TextBox ID="inpSumFrom" runat="server" CssClass="InputTextClass" 
                                            TabIndex="13" Width="65px" MaxLength=7></asp:TextBox>
                                      
                                </td>
                                <td >
                                    <asp:Label ID="lblSumTo" runat="server" CssClass="MapFather">עד-</asp:Label>
                                </td>
                                <td dir="rtl" >
                                        
                                    <asp:TextBox ID="inpSumTo" runat="server" CssClass="InputTextClass" 
                                            TabIndex="14" Width="65px" MaxLength=7></asp:TextBox>
                                      
                                </td>
                        </tr>
                                <tr>
                                    <td colspan="4" style="height:40px"></td>
                                </tr>
                       <tr align=right>
                            <td >
                                        
                                </td>
                                <td dir="rtl" >
                                                                 <asp:Button ID="btnListToExcel" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="15" Text="יצוא רשימה לאקסל" OnClick="btnListToExcel_Click"  />
                
                                </td>
                                    <td align="left" colspan="2">
                                        <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                            onclick="btnSearch_Click" TabIndex="15" Text="הצג דרישות תשלום" Width="100%" />
                                    </td>
                                    <td align="left" colspan="2">
                                        <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                            onclick="btnClear_Click" TabIndex="16" Text="נקה תחום" Width="99%" />
                                    </td>
                                    
                        </tr>

                        </table>
                        </td>
                        <td style="width:10px"></td>
                        <td style="width:450px" class=tdpanelClass  valign=top>
                            <table width=440px cellpadding=2 cellspacing=0 border=0 dir=rtl>
                        <tr align=right>
                                    <td >
                                        <asp:Label ID="lblSearchBy" runat="server" CssClass="MapFather">איתור מדויק</asp:Label>
                                    </td>
                                    <td dir="rtl" style="padding-bottom:6px" >
                                        <asp:ComboBox ID="inpSearchBy" runat="server" AutoCompleteMode="Suggest" 
                                            AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                            Height="17px" TabIndex="14" Width="110px" 
                                            onselectedindexchanged="inpSearchBy_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="0">כללי</asp:ListItem>
                                                <asp:ListItem Selected="True" Value="1">מס' דת"מ/ד.ת</asp:ListItem>
                                        <asp:ListItem Value="2">מס' קבלה</asp:ListItem>
                                        <asp:ListItem Value="3">אסמכתא</asp:ListItem>
                                        <asp:ListItem Value="4">ת.ז.</asp:ListItem>
                                        </asp:ComboBox>
                                    </td>
                                    <td >
                                        <asp:Label ID="lblSearchValue" runat="server" CssClass="MapFather">מספר</asp:Label>
                                    </td>
                                    <td  >
                                                <asp:TextBox ID="inpSearchValue" runat="server" CssClass="InputTextClass" 
                                        TabIndex="4" Width="130px" MaxLength=10 Enabled="False"></asp:TextBox>
                                    
                                    </td>
                            </tr>
                            <tr align=right>                                
                            <td width="20%"><asp:Label ID=lblPaymentSug runat=server CssClass=MapFather>סוג דרישה</asp:Label></td>
                            <td width="30%" dir=rtl style="padding-bottom:6px"><asp:ComboBox ID=inpPaymentSug 
                                    runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                    CssClass=CustomComboBoxStyle Width=110px AutoPostBack="True" Height="17px" 
                                        TabIndex=1>
                                        <asp:ListItem Selected="True" Value="0">הכל</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="2">דת''מ</asp:ListItem>
                                        <asp:ListItem Value="1">דרישת תשלום</asp:ListItem>
                                            
                                        </asp:ComboBox></td>
                            <td width="20%"><asp:Label ID=lblDTmStatus runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                            <td width="30%" dir=rtl style="padding-bottom:6px" >
                                <asp:ComboBox ID=inpDTmStatus runat=server 
                                    DropDownStyle=DropDownList AutoCompleteMode=Suggest TabIndex=2 
                                    CssClass=CustomComboBoxStyle Width=110px Height="17px" 
                                    ></asp:ComboBox>                                

                            </td>
                            </tr> 
                            <tr align=right>                                
                            <td><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                            <td  dir=rtl style="padding-bottom:6px" valign="top" >
                                <asp:ComboBox ID=inpRequesterGroup 
                                    runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                    CssClass=CustomComboBoxStyle Width=110px AutoPostBack="True" Height="17px" 
                                    onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" 
                                    TabIndex=3>
                                </asp:ComboBox>
                            </td>
                            <td><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                            <td dir=rtl style="padding-bottom:6px" >
                                <asp:ComboBox ID=inpRequester runat=server 
                                    DropDownStyle=DropDownList AutoCompleteMode=Suggest TabIndex=4 
                                    CssClass=CustomComboBoxStyle Width=110px Height="17px">
                                </asp:ComboBox>

                                <asp:Button ID="btnCheckRequester" runat="server" style="display:none;"  OnClick="btnCheckRequester_Click" />
                                <!-- Requester Search -->                                                
                                <asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=152px  
                                        TabIndex=4 AutoPostBack="false" OnTextChanged="inpRequesterSearch_TextChanged">
                                </asp:TextBox>  
                                <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                        ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                    ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                        MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                        CompletionListCssClass="completionListElement" CompletionInterval="500"
                                    CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButtonRequester" OnClientPopulated="onListPopulated">                                        
                                </asp:AutoCompleteExtender>                                                                        
                                <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />
                            </td>
                            </tr>
                                <tr>
                                    <td colspan="4" align="right">
                                         <asp:Label ID="lblReportType" runat="server" CssClass="MapFather">צורת יצוא לאקסל</asp:Label>
                        <asp:ComboBox ID="inpReportType" runat="server" AutoCompleteMode="Suggest" 
                            AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                            Height="17px" TabIndex="50" Width="107px" 
                            onselectedindexchanged="inpReportType_SelectedIndexChanged">
                            <asp:ListItem Selected="True" Value="1">דרישות תשלום/דת''מ</asp:ListItem>
                            <asp:ListItem Value="2">פירוט דרישות</asp:ListItem>
                        </asp:ComboBox>
                         <asp:Button ID="btnExcelExport" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="15" Text="יצוא דוח לאקסל" OnClick="btnExcelExport_Click" />
                <asp:HyperLink href="javascript:MakeExcel()" runat=server ID=lnkExcel><img runat="server" id="imgExcel" src="~/SitePics/excel.jpg" class="print_button" style="border-style:none"  visible="false"/></asp:HyperLink>
                         &nbsp

                                    </td>

                                </tr>
                        </table>
                        </td>
                    </tr>
                </table>           
            </td>
        </tr>
         <tr>
             <td colspan="2" dir="rtl">
                 <table width="920px">
                     <tr>
                       
                         <td>
                            
                         </td>
                           
                     </tr>
                 </table>
                    
             </td>

         </tr>
        <tr ID="trNoRowsMesage" runat="server">
            <td align="center" colspan="2" style="height:20px" valign="middle">
                <asp:Label ID="lblSearchResult" runat="server" CssClass="MapFatherBlue" >לא נמצאו דרישות תשלום בתחום המבוקש</asp:Label>
            </td>
        </tr>                 
        <tr>
            <td align=center valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                  <input type=hidden id=hidPageCode runat=server value=0 />
            
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="900px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="DTMCode, RequirementMerukazID,DTMStatus,TotalSumToPay,TotalSumDebt"  AllowPaging="True" >
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                     <asp:BoundField DataField="DTMStatusDesc" HeaderText="סטטוס עדכני" 
                        SortExpression="DTMStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      
                 <asp:BoundField DataField="TotalSumDebt" HeaderText="יתרת חוב" 
                        SortExpression="TotalSumDebt" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="TotalSumPayed" HeaderText="סכום שולם" 
                        SortExpression="TotalSumPayed" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                   <asp:BoundField DataField="TotalSumToPay" HeaderText="סכום לתשלום" 
                        SortExpression="TotalSumToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                     <asp:BoundField DataField="DTMDevelopeDate" HeaderText="ת. דת''מ" 
                        SortExpression="DTMDevelopeDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                    </asp:BoundField >
                         

                    <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=250px />
                        <ItemTemplate>           
                            <asp:Label ID="lblRequester" runat="server" CssClass="MapFather" Text='<%# "(" + Eval("RequesterName") + " (" + Eval("RequesterCode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>


                     <asp:BoundField DataField="PaymentSug" HeaderText="סוג" 
                        SortExpression="PaymentSug" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                    
                    <asp:TemplateField HeaderText="מס' דת''מ" SortExpression="DTMCode">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkDTM" runat="server" CssClass="lnkNewsHead" ToolTip='<%# Bind("GeneralComment") %>' NavigateUrl='<%# String.Format("../MainSite/DTMRequirements.aspx?DTMCode={0}&DTMStatus={1}", Eval("DTMCode"), Eval("DTMStatus")) %>' Text='<%# Bind("DTMNumberMosad") %>' Width=55px onclick="return GB_showCenter('פרטי דתמ', this.href,620,950)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True" 
         oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True" 
         oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center Width="40px"/>
                        <HeaderStyle HorizontalAlign=Center Width="40px"/>
                    </asp:TemplateField>
                    
                
                </Columns>
                <PagerSettings Visible=false />
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
      
        <tr>            
             <td style="height:18px" align=center  dir=rtl>
                <table width=700px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblTotals runat=server>
                   <tr>
                        <td align=right style="width:30px" dir=rtl class=MapFather>ש"ח</td>
                        <td align=right style="width:80px" >
                            <asp:Label ID="txtTotalSum" runat="server" CssClass="NewsHead"></asp:Label>
                        </td>
                        <td align=left  dir=rtl class=MapFather style="padding-left:10px">סה"כ לתשלום</td>              
                    </tr>            
                </table>
            </td>
        </tr>
        <tr>
            <td style="height:18px" align=center  dir=rtl>
                <table width=570px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
                   <tr>
                        <td style="width:200px" align=right class=MapFather>
                            <asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label>
                        </td>
                        <td align=right style="width:160px" dir=rtl ></td>
                        <td align=center style="width:200px" dir=rtl class=MapFather>
                            <asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label>
                        </td>
                        <td align=right style="width:400px" dir=rtl>
                            <asp:Literal ID=ltrPages runat=server ></asp:Literal>
                        </td>
                    </tr>            
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width=700px cellpadding=0 cellspacing=0 dir=rtl border=0 id=tblPaymentPanel runat=server>
                    <tr>
                        <td class=tdpanelClass valign=top  style="height:48px">
                            <div id=divPayments runat=server style="display:inline"><uc1:GeneralPaymentPanel ID="PaymentPanel" runat="server" /></div>
                            <div id=divblank runat=server></div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>                                             
        <tr>
        <td align=center>            
            <table cellpadding=2 cellspacing=0 dir=ltr width=731px id=tblButtons runat=server style="display:none">
                <tr>                                            
                    <td align=left>       
                        <asp:Button runat=server id=btnDTMReminder Text="תזכורת דת''מ" Width=100px 
                            CssClass=btnClassGreen onclick="btnDTMReminder_Click" Visible="false" /> 
                        <asp:Button runat=server id=btnRepeatSend Text="שליחה חוזרת" Width=100px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click"  />
                            
                        <asp:Button ID="btnNonEqual" runat="server" CssClass="btnClassGreen" 
                            Text="ללא התאמה" Width="100px" onclick="btnNonEqual_Click" 
                            Visible="False" />
                    </td>
                    <td align="left" style="padding-right:17px">  
                       <asp:Button runat=server id=btnPrintDTM Text="הדפסת תוצאות הדוח" Width=140px 
                            CssClass=btnClassGreen OnClientClick="javascript:PrintDTMsNew(2)" />
                    </td>        
                    <td align="right" dir=rtl style="padding-bottom:6px">                       
                       <asp:Button runat=server id=btnPrint Text="הדפסת שורות מסומנות" Width=140px 
                            CssClass=btnClassGreen OnClientClick="javascript:PrintDTMsNew(1)"/>
                       
                    </td>
                                        
                </tr>
            </table>
        </td>
    </tr>
       
       </table>
        <asp:Button ID=btnMakePayment runat=server onclick="btnMakePayment_Click" style="display:none" />
          <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        
        <script language=javascript>
            function RunPayment() {
                var btn = document.getElementById("<%=btnMakePayment.ClientID %>");
                btn.click();
            }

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
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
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
              //  var ReportType=0;
                win = window.open("../ExcelReportsPages/DTMsManageForExcel.aspx?ReportType=0", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
                win.focus();

            }
     </script>
        </ContentTemplate>
        </asp:UpdatePanel>

        </asp:Content>
