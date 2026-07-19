<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BLOrdersGroupedManage.aspx.cs" Inherits="MainSite_BLOrdersGroupedManage"  MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="~/Controls/OrdersFormTypes.ascx" tagname="OrderFormTypes" tagprefix="uc1" %>
<%@ Register src="~/Controls/BLCheckClalitTZnumber.ascx" tagname="CheckClalitTZnumber" tagprefix="uc2" %>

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
  
     <table style="width:100%;height:100%;" border=0 >
         <tr>
             <td align="center">
                  <table style="width:80%;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2><asp:Label ID=lblRequestsListHeader runat=server>רשימת הזמנות ביטוח לאומי</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center colspan=2>
            <table width=100% class=tdpanelClass>
                <tr>
                    <td>
                        <table width=100% cellpadding=1 cellspacing=0 onkeypress="ononkeypress_global();" border="0">
                            <tr align=right>                                
                                <td width="7%">
                                    <asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                                </td>
                                <td width="11%" dir=rtl style="padding-bottom:6px" valign="top">
                                    <asp:ComboBox ID="inpRequester" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="100px">
                                    </asp:ComboBox>
                                </td>
                                <td width="5%">
                                    <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                </td>
                                <td width="13%" dir=rtl style="padding-bottom:6px" >
                                    <asp:TextBox ID="inpTZNumber" runat="server" AutoPostBack="True" CssClass="InputTextClass"  TabIndex="3" Width="90px"></asp:TextBox>
                                                                  
                                </td>
                                <td width="7%">
                                    <asp:Label ID="lblLastName" runat="server" CssClass="MapFather">שם משפחה</asp:Label>
                                </td>
                                <td width="9%" dir="rtl">
                                    <asp:TextBox ID="inpLastName" runat="server" CssClass="InputTextClass" TabIndex="4" Width="95px"></asp:TextBox>
                                </td>                                                             

                                <td width="9%">
                                    <asp:Label ID="lblFirstName" runat="server" CssClass="MapFather">שם פרטי</asp:Label>
                                </td>
                                <td width="9%" dir=rtl>
                                    <asp:TextBox ID="inpFirstName" runat="server" CssClass="InputTextClass" TabIndex="5" Width="110px"></asp:TextBox>
                                 </td>
                             
                            </tr>

                            <tr align=right valign=middle>
                                <td ><asp:Label ID=lblOrderStatus runat=server CssClass=MapFather>סטטוס שורת הזמנה</asp:Label></td>
                                <td dir=rtl style="padding-bottom:6px"><asp:ComboBox ID=inpOrderStatus 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=100px AutoPostBack="False" Height="17px"  
                                        TabIndex=14 ></asp:ComboBox></td>
                                <td >
                                    <asp:Label ID="lblOrderNo" runat="server" CssClass="MapFather">מס&#39; בקשה</asp:Label>
                                </td>
                                <td   style="padding-bottom:6px">
                                   <asp:ComboBox ID="inpOrderNumberType" runat="server" AutoCompleteMode="Suggest"  CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="12" Width="40px">
                                        
                                        <asp:ListItem Value="1">ב"ל</asp:ListItem>
                                        <asp:ListItem Value="2">כללית</asp:ListItem>
                                    </asp:ComboBox>
                                    <asp:TextBox ID="inpOrderNo" runat="server" CssClass="InputTextClass" TabIndex="16" Width="90px"></asp:TextBox>
                                   
                                </td>
                                 <td ><asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label></td>
                                <td  dir="rtl">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition="BottomLeft" OnClientShowing="showDate" >
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=65px 
                                      onchange="ValidateDate(this)" TabIndex=8></asp:TextBox>
                                         <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=9  />
                                        </td>
                                 <td ><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td  dir=rtl>
                                    
                                <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=65px
                                        onchange="ValidateDate(this)" TabIndex=10></asp:TextBox>
                                         <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=11 />
                                    <asp:CheckBox ID="inpByOrderDate" runat="server" Text="" ToolTip="הצגת הזמנות לפי תאריך יצירה"/>
                                </td>
                              
                              <tr align=right valign=middle>
                                <td >
                                    <asp:Label ID="lblVasarStatus" runat="server" CssClass="MapFather"> סטטוס וס"ר</asp:Label>
                                  </td>
                                <td  dir=rtl style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpVasarStatus" runat="server" AutoCompleteMode="Suggest" AutoPostBack="False" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="15" Width="100px">
                                    </asp:ComboBox>
                                    </td>
                                <td >
                                    <asp:Label ID="lblGimla" runat="server" CssClass="MapFather">גמלה</asp:Label>
                                  </td>
                                <td  style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpGimla" runat="server" AutoCompleteMode="Suggest" AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="17" Width="140px">
                                    </asp:ComboBox>
                                  </td>                                
                                <td >
                                    <asp:Label ID="lblAnyMosad" runat="server" CssClass="MapFather">בין מוסדי</asp:Label>
                                  </td>                                
                                <td >
                                    <asp:ComboBox ID="inpAnyMosad" runat="server" AutoCompleteMode="Suggest" AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="12" Width="75px">
                                        <asp:ListItem Value="-1">הכל</asp:ListItem>
                                        <asp:ListItem Value="0">לא</asp:ListItem>
                                        <asp:ListItem Value="1">כן</asp:ListItem>
                                    </asp:ComboBox>
                                  </td>
                                 <td >
                                     <asp:Label ID="lblUploadDate" runat="server" CssClass="MapFather">ת. קליטת קובץ</asp:Label>
                                  </td>
                                <td  dir="rtl" style="padding-bottom:6px" align="right"> 
                                    
                                     <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=ImageButton1 PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpUploadDate runat=server CssClass=InputTextClass Width=65px
                                        onchange="ValidateDate(this)" TabIndex=10></asp:TextBox>
                                         <asp:ImageButton ID=ImageButton1 ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=11 />
                                    <asp:CheckBox ID="inpByUploadDate" runat="server" Text="" ToolTip="הצגת הזמנות לפי תאריך קליטת הקובץ"/>
                                </td>
                                   
                            </tr>
                            <tr align=right valign=middle>                                
                             
                                 <td colspan="6" align="left">                                   <asp:Button ID="btnExcelExport" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="15" Text="יצוא דוח לאקסל" OnClick="btnExcelExport_Click" Visible="false" />
                               </td>
                                 <td colspan="1" align="left">
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג הזמנות" 
                                         CssClass=btnClassGreen Width=75% onclick="btnSearch_Click" TabIndex=15/>
                                 </td>
                                <td align="left">
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" TabIndex=16 Width="60%"/>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:20px" valign=middle align=center colspan=2><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו הזמנות בתחום המבוקש</asp:Label></td>
        </tr>
        
         <tr> 
         <td align=right>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
         <td align=left><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenRequestManagePrint()"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
    
        </tr>
        <tr>
            <td width="100%" align=left valign=top colspan=2 dir=ltr style="height:260px">
            <!--<div id="divContainer0" style="height: 220px; width: 980px;" class="GridViewContainer" > -->
                       
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                <input type=hidden id=hidPageCode runat=server value=0 />
                 <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server"/>
           <script type="text/javascript" language="javascript">
             

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        setScrollPos();
    }
    function saveScrollPos() {
       
        var Scrollparam = document.getElementById("<%=scrollPos.ClientID%>");
     
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if (divScroll)
                Scrollparam.value = divScroll.scrollTop;
        }
    }
               function setScrollPos() {
                  
        var Scrollparam = document.getElementById("<%=scrollPos.ClientID%>");
        if (Scrollparam) {
            var divScroll = document.getElementById("divScroll");
            if (divScroll)
                divScroll.scrollTop = Scrollparam.value;
        }
    }
            
</script>
                <div style="width:100%;overflow-y:scroll;height:300px;vertical-align:top" onscroll="saveScrollPos();" id="divScroll">           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                Width="98%"
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="OrderNumber,RequesterRowID,TZNumber,VasarStatus,RequestQty,UploadTime,OrderDate,VasarFileName,VasarAttachmentType,
                        LastNameHeb, FirstNameHeb,FullTZnumber,MorRequesterRowID,DeathDate,Mosad,TZNumberClalit,SifratBikoretClalit,DeathDateClalit,FullTZnumberClalit,StatusUpdateUserName,StatusUpdateDate,BLOrderNumbers"  AllowPaging="True" 
                       onrowdatabound="grdResult_RowDataBound" >
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                       <asp:TemplateField HeaderText="בקשות"  >
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                        <span dir=rtl >
                            <table style="width:100%">
                                <tr>
                                    <td style="width:50%">  <asp:DropDownList ID="sltStatus" runat="server" Width=100% AutoPostBack=true 
                                       onselectedindexchanged="sltStatus_SelectedIndexChanged" DataTextField="FullRequestNumber" DataValueField="requestID" >
                                        
                            </asp:DropDownList></td>
                                    <td style="width:50%"> <asp:Button ID="btnCreateUpdateRequest" runat="server" Text="צור בקשה" 
                                         CssClass=btnClassGreen Width=96%  TabIndex=15 OnClick="btnCreateUpdateRequest_Click"/></td>
                                </tr>
                         </table>
                           
                        </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="סטטוס וס''ר" SortExpression="VasarStatusDesc" >
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="7%" />
                      <HeaderStyle ForeColor=White HorizontalAlign="Center"/>
                        <ItemTemplate>
                           <asp:LinkButton ID="lnkOrderFormTypes" runat="server" Text='<%# Bind("VasarStatusDesc") %>' OnClick="lnkOrderFormTypes_Click" ToolTip="טיפול במסמך וס''ר להזמנה" >
										</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="וס''ר" >
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width="4%"/>
                      <HeaderStyle ForeColor=White HorizontalAlign="Center"/>
                     <ItemTemplate>
                           <asp:HyperLink ID="lnkFile" runat="server"   Text="הצג" Target="_blank" onclick="SetSelectedRow(this)">
										</asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                     <asp:BoundField  DataField="GimlaDesc" HeaderText="גמלה"  SortExpression="GimlaDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="11%"/>
                    </asp:BoundField>
       
                      <asp:BoundField DataField="FirstNameHeb" HeaderText="שם פרטי" 
                        SortExpression="FirstNameHeb" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width="8%"/>
                    </asp:BoundField >
                       <asp:BoundField DataField="LastNameHeb" HeaderText="שם משפחה" 
                        SortExpression="LastNameHeb" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="ת.ז." SortExpression="FullTZnumber">
                      <ItemStyle  HorizontalAlign="Right" Width="8%" />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblFullTZnumber" runat="server" Text='<%# Bind("FullTZnumber") %>' CssClass="MapFather"></asp:Label>
                                 <asp:LinkButton ID="lnkTouristTZNumber" runat="server" Text='<%# Eval("FullTZnumber","{0}**") %>' onclick="lnkTouristTZNumber_Click" ToolTip="תושב זר. יש לבחור ת.ז. של כללית" CssClass="MapFatherBlue" Visible="false">
										</asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                     <asp:TemplateField HeaderText="גורם מבקש" SortExpression="RequesterName">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="12%" />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                            <div dir="rtl">
                            <asp:Label ID="lblRequesterName" runat="server" Text='<%# Bind("RequesterName") %>'></asp:Label>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                      <asp:BoundField DataField="BLOrderNumbers" HeaderText="הזמנות ב''ל" 
                        SortExpression="BLOrderNumbers" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="12%"/>
                    </asp:BoundField >
                      <asp:BoundField DataField="OrderDate" HeaderText="ת. הזמנה" 
                        SortExpression="OrderDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%"/>
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="מס' הזמנה כללית" SortExpression="OrderNumber">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                              <asp:HyperLink ID="lnkOrderRows" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("OrderNumber") %>' onclick="" ToolTip='<%# Bind("RequestQty"," {0} :מספר בקשות להזמנה") %>'></asp:HyperLink>
                          
                        </ItemTemplate>
                    </asp:TemplateField>
            
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                
                <SelectedRowStyle BackColor="Aqua" />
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

             </td>

         </tr>
    </table>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <caption>
                         <br />
                         <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
                     </caption>
                </div>
        </div> 

        <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
                    <caption>
                        <img src="../SitePics/indicator.gif" />
                    </caption>
    </div>
</div>

     <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לייצור בקשה חדשה להזמנה</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoCreate()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
        <script language=javascript>
         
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
            function viewYesNoCreate() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");
                
                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
                }
  </script>
        <script language=javascript>

            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
       <%--  //   FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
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

            }--%>
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }

     </script>
         <script>
             var RowPrev;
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

             
             
             function MakeExcel() {

                 win = window.open("../ExcelReportsPages/RequestsManageForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
                 win.focus();

             }
             function setScrollFromCache() {
                 setTimeout(function () {

                     var Scrollparam = document.getElementById("<%=scrollPos.ClientID%>");
                     if (Scrollparam.value > 0) {
                         if (Scrollparam) {
                             var divScroll = document.getElementById("divScroll");
                             if (divScroll) {

                                 divScroll.scrollTop = Scrollparam.value;
                             }
                         }
                     }
                 }, 500);
             }
          
             function SetSelectedRow(obj)
             {
                 var table = document.getElementById("<%=grdResult.ClientID%>");
                 for (var i = 1, row; row = table.rows[i]; i++) {
            
                     table.rows[i].style.backgroundColor = "white";
                 }
               
                 //if(RowPrev!=null)

                 //    RowPrev.style.backgroundColor = "white";

                 var row = obj.parentNode.parentNode;
                 row.style.backgroundColor = 'Aqua';
                 RowPrev = row;
             }

    
   </script>

      
    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>

     <!-- Order Form Types -->    
    <asp:HyperLink ID="lnkModalOrderFormTypes" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeOrderFormTypes" runat="server"                   
                BehaviorID="modelPopupExtenderOrderFormTypes" 
                TargetControlID="lnkModalOrderFormTypes"
                PopupControlID="popUpPanelOrderFormTypes" 
                CancelControlID="btnCancelOrderFormTypes"
                BackgroundCssClass="modalBackground">
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelOrderFormTypes" runat="server"  CssClass="PopUp" style="width:900px;height:350px; display:none">
    <asp:Button ID="btnCancelOrderFormTypes" runat="server" style="display:none"/>
    
    <uc1:OrderFormTypes ID="OrderFormTypes" runat="server">  </uc1:OrderFormTypes>
    </asp:Panel>  
  
   
       <asp:HyperLink ID="lnkModalCheckClalitTZnumber" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeCheckClalitTZnumber" runat="server"                   
                BehaviorID="modelPopupExtenderCheckClalitTZnumber" 
                TargetControlID="lnkModalCheckClalitTZnumber"
                PopupControlID="popUpPanelCheckClalitTZnumber" 
                CancelControlID="btnCancelCheckClalitTZnumber"
                BackgroundCssClass="modalBackground" >
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelCheckClalitTZnumber" runat="server"  CssClass="PopUp" style="width:600px;height:400px; display:none">
    <asp:Button ID="btnCheckClalitTZnumber" runat="server" style="display:none"/>
    
    <uc2:CheckClalitTZnumber ID="CheckClalitTZnumber" runat="server">  </uc2:CheckClalitTZnumber>
    </asp:Panel>  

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
