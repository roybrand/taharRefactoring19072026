<%@ Page Title="" Language="C#" MasterPageFile="~/MainSite/MainSite.master" AutoEventWireup="true" CodeFile="OnlineManage.aspx.cs" Inherits="MainSite_OnlineManage" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Controls/OrdersFormTypes.ascx" TagName="OrderFormTypes" TagPrefix="uc1" %>
<%@ Register Src="~/Controls/BLCheckClalitTZnumber.ascx" TagName="CheckClalitTZnumber" TagPrefix="uc2" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" runat="Server">
    <link href="../App_Themes/MainSite/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requests.js" language="javascript" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
    <style type="text/css">
        .btnClassRedDisabled {
            background-color: #d9534f; /* Dim the red color */
            opacity: 0.6;
            cursor: not-allowed;
        }

        .btnClassGreenDisabled {
            background-color: #5cb85c; /* Dim the green color */
            opacity: 0.6;
            cursor: not-allowed;
        }

            .btnClassRedDisabled:hover,
            .btnClassGreenDisabled:hover {
                background-color: #d9534f; /* Prevent hover effects */
                cursor: not-allowed;
            }

        .messageBox {
            display: none; /* Hide by default */
            position: absolute;
            width: 400px;
            height: 110px;
            top: 300px;
            left: 400px;
        }

        .WrapperDiv {
            width: 100%;
            height: 270px;
            border: 1px solid #0066CC;
            overflow-y: scroll;
        }

            .WrapperDiv th {
                position: relative;
            }

            .WrapperDiv tr {
                /* Needed for IE */
                height: 0px;
            }

        #loader {
            display: none; /* Hide the loader initially */
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(255, 255, 255, 0.8);
            z-index: 9999;
        }

            #loader img {
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
            }

        .gridContainer {
            width: 100%;
            overflow-x: auto; /* Enable horizontal scrolling if needed */
            box-sizing: border-box; /* Ensure padding/border are included in width calculation */
        }

            .gridContainer table {
                width: 100%;
                border-collapse: collapse;
            }

            .gridContainer th, .gridContainer td {
                padding: 8px;
                text-align: left;
            }

            .gridContainer th {
                background-color: #f2f2f2;
            }

            .gridContainer td {
                border: 1px solid #ddd;
            }

        .headergrid th {
            text-align: center !important; /* Ensure alignment is centered */
        }
    </style>
    <%--<script type="text/javascript" language="javascript">
        function showLoader() {
            document.getElementById('loader').style.display = 'block';
        }

        function hideLoader() {
            document.getElementById('loader').style.display = 'none';
        }
    </script>--%>
    <script type="text/javascript">
        function showLoader() {
            document.getElementById('ctl00_mainForm_loader').style.display = 'block';
        }

        function hideLoader() {
            document.getElementById('ctl00_mainForm_loader').style.display = 'none';
        }
    </script>

    <asp:UpdatePanel ID="pnlMainUpdate" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="eyal" style="display: none">eyal</div>
            <div id="loader" runat="server" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(255, 255, 255, 0.8); z-index: 9999;">
                <div style="position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%);">
                    <img src="../SitePics/indicator.gif" alt="Loading...">
                </div>
            </div>

            <table style="width: 100%; height: 100%;" border="1">
                <tr>
                    <td align="center">
                        <table style="width: 80%; height: 100%;" border="0">
                            <tr>
                                <td align="center" valign="middle" class="Hospital" colspan="2">
                                    <asp:Label ID="lblRequestsListHeader" runat="server">רשימת הזמנות און ליין</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <table width="100%" class="tdpanelClass">
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="1" cellspacing="0" onkeypress="ononkeypress_global();" border="0">
                                                    <tr align="right">
                                                        <td width="7%">
                                                            <asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                                                        </td>
                                                        <td width="11%" dir="rtl" style="padding-bottom: 6px" valign="top">
                                                            <asp:ComboBox ID="inpRequester" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="100px">
                                                            </asp:ComboBox>
                                                        </td>
                                                        <td width="5%">
                                                            <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                                        </td>
                                                        <td width="13%" dir="rtl" style="padding-bottom: 6px">
                                                            <asp:TextBox ID="inpTZNumber" runat="server" AutoPostBack="True" CssClass="InputTextClass" TabIndex="3" Width="90px"></asp:TextBox>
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
                                                        <td width="9%" dir="rtl">
                                                            <asp:TextBox ID="inpFirstName" runat="server" CssClass="InputTextClass" TabIndex="5" Width="110px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr align="right" valign="middle">
                                                        <td>
                                                            <asp:Label ID="lblOrderStatus" runat="server" CssClass="MapFather">סטטוס שורת הזמנה</asp:Label>
                                                        </td>
                                                        <td dir="rtl" style="padding-bottom: 6px">
                                                            <asp:ComboBox ID="inpOrderStatus" runat="server" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" Width="100px" AutoPostBack="False" Height="17px" TabIndex="14">
                                                            </asp:ComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblOrderNo" runat="server" CssClass="MapFather">מס&#39; בקשה</asp:Label>
                                                        </td>
                                                        <td style="padding-bottom: 6px">
                                                            <asp:TextBox ID="inpOrderNo" runat="server" CssClass="InputTextClass" TabIndex="16" Width="90px"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                                        </td>
                                                        <td dir="rtl">
                                                            <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy" PopupButtonID="btnFromDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" Width="65px" onchange="ValidateDate(this)" TabIndex="8"></asp:TextBox>
                                                            <asp:ImageButton ID="btnFromDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="9" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                                        </td>
                                                        <td dir="rtl">
                                                            <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID="inpToDate" Format="dd/MM/yyyy" PopupButtonID="btnToDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" Width="65px" onchange="ValidateDate(this)" TabIndex="10"></asp:TextBox>
                                                            <asp:ImageButton ID="btnToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="11" />
                                                            <asp:CheckBox ID="inpByOrderDate" runat="server" Text="" ToolTip="הצגת הזמנות לפי תאריך יצירה" />
                                                        </td>
                                                    </tr>
                                                    <tr align="right" valign="middle">
                                                        <td colspan="6" align="left">
                                                            <asp:Button ID="btnExcelExport" runat="server" CssClass="btnClassGreen" TabIndex="15" Text="יצוא דוח לאקסל" OnClick="btnExcelExport_Click" Visible="false" />
                                                        </td>
                                                        <td colspan="1" align="left">
                                                            <asp:Button ID="btnSearch" runat="server" Text="הצג הזמנות" CssClass="btnClassGreen" Width="75%" OnClick="btnSearch_Click" TabIndex="15" />
                                                        </td>
                                                        <td align="left">
                                                            <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass="btnClassGreen" OnClick="btnClear_Click" TabIndex="16" Width="60%" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="trNoRowsMesage" runat="server">
                                <td style="height: 20px" valign="middle" align="center" colspan="2">
                                    <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server">לא נמצאו הזמנות בתחום המבוקש</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                <td align="left">
                                    <asp:HyperLink ID="lnkPrint" runat="server" NavigateUrl="javascript:OpenRequestManagePrint()"><img src="../SitePics/printer.gif" style="border:none" /></asp:HyperLink>
                                </td>
                            </tr>
                            <tr>
                                <td width="100%" align="left" valign="top" colspan="2" dir="ltr" style="height: 260px">
                                    <div class="gridContainer">
                                        <asp:Button ID="btnPaging" runat="server" Style="display: none" OnClick="btnPaging_Click" />
                                        <input type="hidden" id="hidPageCode" runat="server" value="0" />
                                        <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
                                        <div style="width: 100%; overflow-y: scroll; height: 300px; vertical-align: top" onscroll="saveScrollPos();" id="divScroll">

                                            <asp:GridView ID="grdResult" runat="server" AllowSorting="True" AutoGenerateColumns="False" Width="100%"
                                                OnPageIndexChanging="grdResult_PageIndexChanging" OnSorting="grdResult_Sorting"
                                                DataKeyNames="OrderNumber, OrderDate, TZnumber, FirstName, LastName, MiktzoaDesc, RequesterGroup, SifratBikoretClalit, Rownumfiletype, FromDate, ToDate, MiktzoaCode, Comments, MosadName,RequestNumberYear"
                                                AllowPaging="True" OnRowDataBound="grdResult_RowDataBound">
                                                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign="Top" ForeColor="Black" HorizontalAlign="Center" />
                                                <Columns>

                                                    <asp:TemplateField HeaderText="פעולות">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnDelete" runat="server" Text="מחיקה" CssClass="btnClassRed"
                                                                CommandName="DeleteOrder" CommandArgument='<%# Eval("OrderNumber") %>' OnClick="btnDelete_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="בקשות">
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                        <HeaderStyle ForeColor="Black" HorizontalAlign="Center" />
                                                        <ItemTemplate>
                                                            <span dir="rtl">
                                                                <table style="width: 100%">
                                                                    <tr>
                                                                        <div id="wrapperddlRequestNumberYear" runat="server">
                                                                            <td style="width: 50%">

                                                                                <asp:DropDownList ID="ddlRequestNumberYear" runat="server" CssClass="CustomDropdown"
                                                                                    Width="100px" AutoPostBack="True"
                                                                                    OnSelectedIndexChanged="ddlRequestNumberYear_SelectedIndexChanged">
                                                                                </asp:DropDownList>


                                                                            </td>
                                                                        </div>
                                                                        <td style="width: 50%">
                                                                            <asp:Button ID="btnCreateUpdateRequest" runat="server" Text="צור בקשה" CssClass="btnClassGreen" Width="96%" TabIndex="15" OnClick="btnCreateUpdateRequest_Click" Enabled="false" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </span>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="הערה" SortExpression="Comments">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                        <ItemTemplate>
                                                            <div title='<%# Eval("Comments") %>'>
                                                                <%# Eval("Comments").ToString().Length > 15 ? Eval("Comments").ToString().Substring(0, 15) + "..." : Eval("Comments") %>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="MosadName" HeaderText="מחוז" SortExpression="MosadName">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="ReceivingDocuments" HeaderText="אופן שליחת תיעוד הרפואי" SortExpression="ReceivingDocuments">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="ToDate" HeaderText="עד תאריך מבוקש" SortExpression="ToDate" DataFormatString="{0:dd/MM/yyyy}">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="FromDate" HeaderText="מתאריך מבוקש" SortExpression="FromDate" DataFormatString="{0:dd/MM/yyyy}">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="MiktzoaDesc" HeaderText="סוג תיק" SortExpression="MiktzoaDesc">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="FirstName" HeaderText="שם פרטי" SortExpression="FirstName">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="LastName" HeaderText="שם משפחה" SortExpression="LastName">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="TZnumber" HeaderText="תעודת זהות" SortExpression="TZnumber">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="OrderDate" HeaderText="ת. הזמנה" SortExpression="OrderDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
                                                    </asp:BoundField>

                                                    <asp:BoundField DataField="OrderNumber" HeaderText="מס' הזמנה אונליין" SortExpression="OrderNumber" ReadOnly="true">
                                                        <HeaderStyle HorizontalAlign="Center" ForeColor="Black" />
                                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="8%" />
                                                    </asp:BoundField>


                                                    <asp:BoundField DataField="RequesterGroup" HeaderText="RequesterGroup" Visible="false" />

                                                </Columns>
                                                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                                <SelectedRowStyle BackColor="Aqua" />
                                                <PagerSettings Visible="False" />
                                            </asp:GridView>










                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 18px" align="left" dir="rtl" colspan="2">
                                    <table width="100%" cellpadding="0" cellspacing="0" dir="ltr" border="0" id="tblPaging" runat="server">
                                        <tr>
                                            <td style="width: 200px" align="right" class="MapFather">
                                                <asp:Label ID="lblPagesText" runat="server" CssClass="subtitletext"></asp:Label>
                                            </td>
                                            <td align="right" style="width: 160px" dir="rtl"></td>
                                            <td align="center" style="width: 200px" dir="rtl" class="MapFather">
                                                <asp:Label ID="lblResultMsg" runat="server" CssClass="subtitletext"></asp:Label>
                                            </td>
                                            <td align="right" style="width: 400px" dir="rtl">
                                                <asp:Literal ID="ltrPages" runat="server"></asp:Literal>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <div class="messageBox" id="divMessage" runat="server" style="position: absolute; top: 200px; left: 450px; display: none" onclick="this.style.display='none'">
                <div class="VEShadow"></div>
                <div class="messageBoxInside">
                    <caption>
                        <br />
                        <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
                    </caption>
                </div>
            </div>
            <div class="messageBox" id="divYesNo" style="position: absolute; display: block" runat="server">
                <div class="VEShadow" style="width: 400px; height: 110px;"></div>
                <div class="messageBoxInside" style="width: 400px; height: 110px;">
                    <table width="100%">
                        <tr>
                            <td valign="middle" class="MapFather" align="center" colspan="2" style="height: 50px">
                                <asp:Label ID="lblSavemessage" runat="server"> האם ברצונך לייצור בקשה חדשה להזמנה</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom" align="center">
                                <asp:Button runat="server" ID="btnYesSave" Text="כן" Width="70px" CssClass="btnClassGreen" OnClick="btnYesSave_Click" OnClientClick="showLoader();" />
                            </td>
                            <td valign="bottom" align="center">
                                <input type="button" id="btnNoSave" value="לא" style="width: 70px" class="btnClassRed" onclick="javascript: viewYesNoCreate()" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>

            <script language="javascript">

                function viewYesNoCreate() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
                }


                function SetPage(pageNumber) {
                    var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                    hidPage.value = pageNumber;
                    btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                    btnPage.click();
                }

                function ValidateDate(objdate) {
                    var date = document.getElementById(objdate.id);
                    var box = document.getElementById("<%=divMessage.ClientID %>");
                    var message = document.getElementById("<%=lblMessage.ClientID %>");
                    Validate_Date(date, box, message);
                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
