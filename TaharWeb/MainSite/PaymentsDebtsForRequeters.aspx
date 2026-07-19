<%@ Page Language="C#" AutoEventWireup="true" CodeFile="~/MainSite/PaymentsDebtsForRequeters.aspx.cs" Inherits="MainSite_PaymentsDebtsForRequeters" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:100%;height:400px;border: 1px solid #0066CC;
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
  <table style="width:980px;height:100%;" border=0>
    <tr>
        <td align=center valign=middle class="Hospital" colspan=2>
            <asp:Label ID=lblRequestsListHeader runat=server>דוח חובות לקוח לפי קבוצת ותק החוב</asp:Label>
        </td>
    </tr>  
    <tr>
        <td align=center colspan=2>
            <table width=980px class=tdpanelClass>                
                <tr>
                    <td valign="top" height="100%" align="right" >                        
                        <table  cellpadding=0 cellspacing=0 onkeypress="ononkeypress_global();" border=0 width="100%">
                            <tr>
                                <td colspan="3" style="height:12px">&nbsp;</td>
                                <td colspan="7" align="right"><asp:Label ID=lblFullPatientName runat=server CssClass=MapFather></asp:Label></td>
                            </tr>
                            <tr align="center" >
                                 <td width="10%" ><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td width="15%" dir=rtl style="padding-bottom:6px" valign="top"><asp:ComboBox ID=inpRequesterGroup 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=100px AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" 
                                        TabIndex=1></asp:ComboBox></td>
                                <td width="10%"><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label>
                                    <asp:Label ID=lblTZNumber runat=server CssClass=MapFather>הזן ת.ז.</asp:Label>
                                </td>
                                <td width="12%" dir=rtl style="padding-bottom:1px" valign="bottom">
                                    <asp:TextBox ID=inpTZNumber runat=server CssClass=InputTextClass Width=95%  
                                        TabIndex=3 AutoPostBack="True" ontextchanged="inpTZNumber_TextChanged"></asp:TextBox>
                                    <asp:ComboBox ID=inpRequester runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Suggest TabIndex=2 
                                        CssClass=CustomComboBoxStyle Width=100px Height="17px">
                                    </asp:ComboBox>
                                    
                                     <asp:Button ID="btnCheckRequester" runat="server" style="display:none;"  OnClick="btnCheckRequester_Click" />
                                    <!-- Requester Search -->                                                
                                    <div style="padding-top:4px"><asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=120px  
                                            TabIndex=2 AutoPostBack="true" OnTextChanged="inpRequesterSearch_TextChanged">
                                    </asp:TextBox></div>
                                    <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                        ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                            CompletionListCssClass="completionListElement" CompletionInterval="500"
                                        CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButtonRequester" OnClientPopulated="onListPopulated">                                        
                                    </asp:AutoCompleteExtender>                                                                        
                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px"  BackColor=White />                                
                                </td>
                                <td width="5%">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                </td>
                                <td width="11%" dir="rtl" align="right">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnFromDate" 
                                        PopupPosition="BottomLeft" TargetControlID="inpFromDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="3" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnFromDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="5" />
                                </td>
                                <td width="7%">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                </td>
                                <td width="10%" dir="rtl"  align="right">
                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" 
                                        TargetControlID="inpToDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="4" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="6" />
                                </td>
                                <td  align="center">
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                                 TabIndex="5" Text="הצג דרישות" OnClick="btnSearch_Click" />
                                      
                                    <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                onclick="btnClear_Click" TabIndex="6" Text="נקה תחום" />
                                                                                                    
                                  
                                </td>                                                               
                            </tr>
                        </table>
                    </td>
                </tr>
             </table>    
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center colspan=2>
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות תשלום בתחום המבוקש</asp:Label></td>
        </tr>
        
         <tr> 
         
         <td align=left colspan=2  ><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenPaymentsDebtsPrint()" Text="הפק דוח"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
    
        </tr>
        <tr>
            <td align=left valign=top colspan=2 dir=ltr style="width:100%">
             <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
               <div dir="rtl">             
               <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  
                HorizontalAlign="Right" Width="98%" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting"  AllowPaging="True" 
                onrowdatabound="grdResult_RowDataBound">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>       
                     <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם" 
                        SortExpression="GroupDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="9%" />
                    </asp:BoundField >     
                      <asp:BoundField DataField="RequesterCode" HeaderText="קוד גורם" 
                        SortExpression="RequesterCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                    </asp:BoundField >                            
                    <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblRequesterName" runat="server" Text='<%# Bind("RequesterName") %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:BoundField DataField="DTMCode" HeaderText="דרישת תשלום" SortExpression="DTMCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField>
                      <asp:BoundField DataField="DTMDevelopeDate" HeaderText="ת. דרישת תשלום"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="DTMDevelopeDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=9%/>
                    </asp:BoundField >
                  
                    <asp:TemplateField HeaderText="0-30 יום" SortExpression="IntervalSum1"  >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum1" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum1")) > 0 ? Eval("IntervalSum1","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>          
                   
                    <asp:TemplateField HeaderText="31-60 יום" SortExpression="IntervalSum2"  >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum2" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum2")) > 0 ? Eval("IntervalSum2","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>       
                     <asp:TemplateField HeaderText="61-90 יום" SortExpression="IntervalSum3"  >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum3" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum3")) > 0 ? Eval("IntervalSum3","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>       
                     <asp:TemplateField HeaderText="91-120 יום" SortExpression="IntervalSum4"  >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum4" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum4")) > 0 ? Eval("IntervalSum4","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>         
                     <asp:TemplateField HeaderText="מעל 120 יום" SortExpression="IntervalSum5"  >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                        <ItemTemplate >           
                            <asp:Label ID="lblIntervalSum5" runat="server" Text='<%# Convert.ToInt32(Eval("IntervalSum5")) > 0 ? Eval("IntervalSum5","{0:N}") : String.Empty %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>   
                    <asp:BoundField DataField="GeneralComment" HeaderText="הערה" 
                        SortExpression="GeneralComment" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="13%" />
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
             // for other panel width of extender 
             function onListPopulated() {

                 var completionList = $find("<%=inpRequesterSearchAutoCompleteExtender.ClientID%>").get_completionList();
                 completionList.style.width = '600';
             }

   </script>

    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
        </ContentTemplate>        
      
        </asp:UpdatePanel>
        </asp:Content>
