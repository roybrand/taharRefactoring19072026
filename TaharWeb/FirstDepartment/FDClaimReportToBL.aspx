<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDClaimReportToBL.aspx.cs" Inherits="FirstDepartment_FDClaimReportToBL" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master"%>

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
      
        .header   {
         background-color:#3E3E3E;        
         font-family:Calibri;
         color:White;
         text-align:center;  
         line-height:25px;     
        }
        .rowstyle    {             
             font-family:Calibri;
             line-height:25px;
        }

        .lastRowStyle
        {
            font-size: 13px;
            font-weight:bold;
            color: black;
        }
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  <table id="pnlStatisticReports" style="width:980px;height:100%;" border=0>
    <tr>
        <td align=center valign=middle class="Hospital">
            <asp:Label ID=lblRequestsListHeader runat=server>דוח תביעות לביטוח לאומי</asp:Label>
        </td>
    </tr>  
    <tr>
        <td align=center>
            <asp:Panel ID="ReportPanel" runat="server" GroupingText="הפקת דוח חדש" CssClass="MapFather"  ForeColor="midnightblue">
                     <table width=980px class=tdpanelClass>                
                <tr>
                    <td valign="top" height="100%" align="right" >                        
                        <table  cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" border=0 >
                            <tr align="center">
                                <td width="10%">
                                    <asp:Label ID="lblReportType" runat="server" CssClass="MapFather">בחר מוסד</asp:Label>
                                </td>
                                <td width="20%" dir="rtl" align="right">
                                    <asp:DropDownList ID="inpMosadList" runat="server" CssClass="MapFather" 
                                        DataValueField="ReportType" DataTextField="ReportDesc" Enabled="true" Width="100%" AutoPostBack="True" TabIndex="1">
                                      <asp:ListItem Value="0" Text="כל המוסדות" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td width="10%">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                </td>
                                <td width="15%" dir="rtl" align="right">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnFromDate" 
                                        PopupPosition="BottomLeft" TargetControlID="inpFromDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="2" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnFromDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="3" />
                                </td>
                                <td width="10%">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                </td>
                                <td width="15%" dir="rtl"  align="right">
                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" 
                                        TargetControlID="inpToDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="4" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="5" />
                                </td>
                                <td width="45%" align="center">
                                      &nbsp;
                                    <asp:Button ID="btnListToExcel" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="7" Text="הפקת הדוח לביטוח לאומי" OnClick="btnListToExcel_Click"  />&nbsp;
                                    <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                onclick="btnClear_Click" TabIndex="8" Text="נקה תחום" />
                                </td>                                                               
                            </tr>
                        </table>
                    </td>
                </tr>

             </table>   
                </asp:Panel>
        </td>
        </tr>
      <tr>
        <td align=center valign=middle  style="height:10px">
          
        </td>
    </tr>  
      <tr>
        <td align=center>
             <asp:Panel ID="pnlReportmanage" runat="server" GroupingText="ניהול דוחות קיימים" CssClass="MapFather"  ForeColor="midnightblue">
                 <table width="100%" class="tdpanelClass">
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                                    <tr align="right">
                                                        <td width="8%">
                                                             <asp:Label ID="lblReportFileName" runat="server" CssClass="MapFather">שם קובץ</asp:Label>

                                                        </td>
                                                        <td width="35%"  colspan="4">
                                                            <asp:TextBox ID="inpReportFileName" runat="server" CssClass="InputTextClass" TabIndex="16" Width="320px"></asp:TextBox>
                                                        </td>
                                                       
                                                        <td width="15%" align="left">
                                                             <asp:Label ID="lblActivityType" runat="server" CssClass="MapFather">חיפוש לפי תאריך</asp:Label>

                                                        </td>
                                                        <td width="12%" style="padding-bottom:7px" colspan="2">
                                                            <asp:ComboBox ID="inpActivityType" runat="server" AutoCompleteMode="Suggest" AutoPostBack="False" CssClass="CustomComboBoxStyle" DataValueField="Title" DropDownStyle="DropDownList" TabIndex="18" Width="80px" >
                                                                <asp:ListItem Value="1" Text="הפקה" Selected="True"></asp:ListItem>
                                                                 <asp:ListItem Value="2" Text="שליחה"></asp:ListItem>
                                                                 <asp:ListItem Value="3" Text="קבלה ביעד"></asp:ListItem>
                                                                </asp:ComboBox>
                                                            
                                                        </td>
                                                       
                                                        
                                                            

                                                        <td width="15%" dir="rtl" align="left">
                                                            <asp:Label ID="lblFromDateSearch" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                                            <asp:CalendarExtender
                                                                ID="dataFromDateSearch" runat="server" TargetControlID="inpFromDateSearch" Format="dd/MM/yyyy"
                                                                PopupButtonID="btnFromDateSearch" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpFromDateSearch" runat="server" CssClass="InputTextClass" Width="65px"
                                                                onchange="ValidateDate(this)" TabIndex="8"></asp:TextBox>
                                                            <asp:ImageButton ID="btnFromDateSearch" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="9" />
                                                        </td>
                                                        <td align="left" width="7%">
                                                            <asp:Label ID="lblToDateSearch" runat="server" CssClass="MapFather">עד תאריך</asp:Label>

                                                        </td>
                                                        <td dir="rtl">
                                                            <asp:CalendarExtender ID="dataToDateSearch" runat="server" TargetControlID="inpToDateSearch" Format="dd/MM/yyyy" PopupButtonID="btnToDateSearch" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpToDateSearch" runat="server" CssClass="InputTextClass" Width="65px"
                                                                onchange="ValidateDate(this)" TabIndex="10"></asp:TextBox>
                                                            <asp:ImageButton ID="btnToDateSearch" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="11" />
                                                        </td>
                                                    </tr>
                                                    <tr align="right" valign="middle">
                                                        <td>
                                                             <asp:Label ID="lblCreatorsList" runat="server" CssClass="MapFather">הופק ע"י</asp:Label>

                                                        </td>
                                                        <td width="100px" style="padding-bottom:7px">
                                                            <asp:ComboBox ID="inpCreatorsList" runat="server" AutoCompleteMode="Suggest" AutoPostBack="False" CssClass="CustomComboBoxStyle" DataValueField="Title" DropDownStyle="DropDownList" Height="17px" TabIndex="15" Width="90px" />
                                                        </td>
                                                    
                                                        <td dir="rtl" align="left" width="80px">
                                                            <asp:Label ID="lblSendersList" runat="server" CssClass="MapFather">נשלח ע"י</asp:Label></td>
                                                        <td width="100px" style="padding-bottom:7px">
                                                            <asp:ComboBox ID="inpSendersList" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" DataTextField="Title" DataValueField="Id" DropDownStyle="DropDownList" Height="17px" TabIndex="19" Width="90px" />
                                                        </td>
                                                        <td dir="rtl">
                                                            </td>
                                                        <td>
                                                            </td>
                                                        <td colspan="2" dir="rtl">
                                                            </td>
                                                        <td  align="left" colspan="2">
                                                            <asp:Button ID="btnSearch" runat="server" Text="הצג דוחות" Width="150px"
                                                                CssClass="btnClassGreen" OnClick="btnSearch_Click" TabIndex="6" />
                                                        </td>
                                                        <td align="right">
                                                            <asp:Button ID="btnClearSearch" runat="server" Text="נקה" Width="90px"
                                                                CssClass="btnClassGreen"  TabIndex="7" OnClick="btnClearSearch_Click" />
                                                        </td>


                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table> 
            </asp:Panel>
        </td>
        </tr>
       <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center>
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו רשומות בתחום המבוקש</asp:Label></td>
        </tr>
          <tr>
              <td align=left valign=top  style="height:260px">
                               
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                   <asp:Button ID=btnCreateFinish runat=server OnClick="btnCreateFinish_Click" style="display:none"  />
           <input type=hidden id=hidPageCode runat=server value=0 />
            <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
                <div style="width: 100%; height: 500px; overflow-y: scroll; vertical-align: top" onscroll="saveScrollPos();" id="divScroll">           
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="13" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="ReportID,ReportFilePath,OTFileName,OT_GUID,UserName,SenderUserName">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                     <RowStyle  Height="20px" />
                <Columns> 
                     <asp:TemplateField HeaderText="שם סוג דוח" SortExpression="ReportDesc" >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkViewReport"  runat="server" ToolTip='<%# Bind("OTFileName") %>' Text='<%# Bind("ReportDesc") %>' OnClick="lnkViewReport_Click"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                     
                       <asp:BoundField DataField="FromDate" HeaderText="דוח מתאריך" 
                        SortExpression="FromDate" DataFormatString="{0:dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=80px/>
                    </asp:BoundField >
                   
                      <asp:BoundField DataField="ToDate" HeaderText="דוח עד תאריך" 
                        SortExpression="ToDate" DataFormatString="{0:dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=80px/>
                    </asp:BoundField >
                     
                       <asp:BoundField DataField="CreateDate" HeaderText="הופק בתאריך" 
                        SortExpression="CreateDate" DataFormatString="{0:HH:mm dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=110px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="CreatorFullName" HeaderText="שם המפיק" 
                        SortExpression="CreatorFullName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >  
                     
                     <asp:BoundField DataField="SendDate" HeaderText="נשלח בתאריך" 
                        SortExpression="SendDate" DataFormatString="{0:HH:mm dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=110px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="SenderFullName" HeaderText="שם שולח" 
                        SortExpression="SenderFullName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >  
                     
                    <asp:BoundField DataField="ReceivingDate" HeaderText="ת. קבלה בב''ל" 
                        SortExpression="ReceivingDate" DataFormatString="{0:HH:mm dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=110px/>
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="" >
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="left"  Width=130px/>
                        <ItemTemplate>
                           <asp:Button ID="btnSend" runat="server"   Visible='<%# isView(Eval("SenderUserName")) %>' Width="60" CssClass="btnClassGreen" Text="שלח" ToolTip="מבצע שליחה של הדוח לביטוח לאומי" OnClick="btnSend_Click"/>&nbsp;
                            <asp:Button ID="btnDelete" runat="server"  Visible='<%# isView(Eval("SenderUserName")) %>' Width="60" CssClass="btnClassRed" Text="מחק" ToolTip="מבצע מחיקה של הדוח" OnClick="btnDelete_Click"/>
                          
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                   
                  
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
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat="server">
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
       
              
        
        <tr>
            <asp:Panel id="pnlReport" runat="server" HorizontalAlign="Center" Width="100%">

            </asp:Panel>
        </tr>
    
        </table>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >דוח הופק בהצלחה</asp:Label> 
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
   
     <div class=messageBox id=divYesNo  
                style="position:absolute;width:500px;height:110px;display:none; top:300px;left:550px;" 
                runat=server >
                <div class="VEShadow" style="width:500px;height:110px"> </div>
                <div class=messageBoxInside style="width:500px;height:110px;">
                    <table width="100%">
                        <tr>
                            <td valign="middle" class="MapFather" align="center" colspan="2" style="height: 50px">
                                <asp:Label ID="lblSavemessage" runat="server">האם ברצונך להסיר קוד זה מרשומות?</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom" align="center">
                                <asp:Button runat="server" ID="btnYesSave" Text="כן" Width="70px"
                                    CssClass="btnClassGreen" OnClick="btnYesSave_Click" />
                            </td>
                            <td valign="bottom" align="center">
                                <input type="button" id="btnNoSave" value="לא" style="width: 70px"
                                    class="btnClassRed" onclick="javascript:viewYesNo(0)" />
                            </td>
                        </tr>
                    </table>
                </div>
        </div>
      <script>
          function viewYesNo(ActivityCode) {

              var divReject = document.getElementById("<%=divYesNo.ClientID %>");
           

              if (divReject.style.display == 'none')
                  divReject.style.display = 'inline';
              else
                  divReject.style.display = 'none';
          }
      </script>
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
        <script type="text/javascript" language="javascript">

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

    <script type="text/javascript" language="javascript">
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
            //  var ReportType=0;
            win = window.open("../ExcelReportsPages/FDClaimReportToBLForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
            win.focus();
            setTimeout(function () {
                btnCreateFinish = document.getElementById("<%=btnCreateFinish.ClientID %>");
                btnCreateFinish.click();
            
             }, 2000);

        }
        function GetExcelReport(ReportID) {
            
            win = window.open("../ExcelReportsPages/FDClaimReportToBLForExcel.aspx?ReportID="+ReportID, "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
            win.focus();

        }
        

        function SetPage(pageNumber) {
            var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
            hidPage.value = pageNumber;
            btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
           
    </script>              

    <asp:Literal ID="ltrMenuScript" runat="server"></asp:Literal>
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
