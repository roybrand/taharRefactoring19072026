<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StatisticReports.aspx.cs" Inherits="MainSite_StatisticReports" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master" %>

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
            <asp:Label ID=lblRequestsListHeader runat=server>דוחות סטטיסטיים</asp:Label>
        </td>
    </tr>  
    <tr>
        <td align=center>
            <table width=980px class=tdpanelClass>                
                <tr>
                    <td valign="top" height="100%" align="right" >                        
                        <table  cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" border=0 >
                            <tr align="center">
                                <td width="10%">
                                    <asp:Label ID="lblReportType" runat="server" CssClass="MapFather">סוג דוח</asp:Label>
                                </td>
                                <td width="20%" dir="rtl" align="right">
                                    <asp:DropDownList ID="inpReportType" runat="server" CssClass="MapFather" 
                                        DataValueField="ReportType" DataTextField="ReportDesc" Enabled="true" Width="100%" AutoPostBack="True" TabIndex="1">
                                        <asp:ListItem Value="1">בקשות</asp:ListItem>                                                        
                                        <asp:ListItem Value="2">הכנסות</asp:ListItem>                                                        
                                        <asp:ListItem Value="3">תפוקות משתמשים</asp:ListItem>                                                        
                                                                                  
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
                                      <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                        onclick="btnSearch_Click" TabIndex="6" Text="הצג"  Width="100px"/>&nbsp;
                                    <asp:Button ID="btnListToExcel" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="7" Text="יצוא לאקסל" OnClick="btnListToExcel_Click"  />&nbsp;
                                    <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                onclick="btnClear_Click" TabIndex="8" Text="נקה תחום" />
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
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו רשומות בתחום המבוקש</asp:Label></td>
        </tr>
              
         <tr>          
         <td align=left>
             <asp:HyperLink ID=lnkPrint runat=server NavigateUrl="javascript:OpenStatisticReportsPrint()" Text="הפק דוח">
                 <img src="../SitePics/printer.gif" style="border:none"/>
             </asp:HyperLink>
         </td>    
        </tr>
        <tr>
            <asp:Panel id="pnlReport" runat="server" HorizontalAlign="Center" Width="100%">

            </asp:Panel>
        </tr>
        </tr>
        <tr>
        <td align="left" width="35%">
            <asp:Button ID="btnExit" runat="server" CssClass="btnClassGreen" OnClick="btnExit_Click" TabIndex="5" Text="יציאה" />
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

            //function PrintPage() {
            //    var printContent = document.getElementById('pnlStatisticReports');
            //    var printWindow = window.open("All Records", "Print Panel", 'left=50000,top=50000,width=0,height=0');
            //    printWindow.document.write(printContent.innerHTML);
            //    printWindow.document.close();
            //    printWindow.focus();
            //    printWindow.print();
            //}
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
        function MakeExcel(ReportType) {
            //  var ReportType=0;
            win = window.open("../ExcelReportsPages/StatisticReportsForExcel.aspx?ReportType="+ReportType, "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
            win.focus();

        }
    </script>              

    <asp:Literal ID="ltrMenuScript" runat="server"></asp:Literal>
    </ContentTemplate>                
    </asp:UpdatePanel>
</asp:Content>
