<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDClaimsList.aspx.cs" Inherits="FisrtDepartment_FDClaimsList" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Controls/FDCreateClaimPanel.ascx" TagPrefix="uc1" TagName="FDCreateClaimPanel" %>




<asp:Content ID="cntMain"  ContentPlaceHolderID="mainForm" runat="Server">
   


    <script src="../JSFunctions/Requests.js" language="javascript" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">


        function test()
        {
            debugger
            document.getElementById("ctl00_mainForm_gvBituachLeumiPatients").style.display="none";
        }



        function validate(evt) {
            var theEvent = evt || window.event;

            var key = theEvent.keyCode || theEvent.which;
            key = String.fromCharCode(key);
            var regex = /[0-9]/;
            if (!regex.test(key)) {
                theEvent.returnValue = false;
                if (theEvent.preventDefault) theEvent.preventDefault();
            }
        }

        function SetPage(pageNumber) {
            var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
            hidPage.value = pageNumber;
            btnPage = document.getElementById("<%=btnPaging.ClientID %>");
            btnPage.click();
        }

    </script>

    <asp:UpdatePanel ID="pnlMainUpdate" runat="server">
        <ContentTemplate>

            <link href="../ControlsPics/StyleSheet.css" rel="stylesheet" type="text/css" />
            <link href="../App_Themes/MainSite/StyleSheet.css" rel="stylesheet" type="text/css" />
            

            <table style="width: 100%; height: 100%;" border="0">
                <tr>
                    <td align="center">
                        <table style="width: 80%; height: 100%;" border="0">
                            <tr>
                                <td align="center" valign="middle" class="Hospital" colspan="2">
                                    <br />
                                    <asp:Label ID="lblRequestsListHeader" runat="server">רשימת תביעות </asp:Label>
                                    <br />
                                </td>
                            </tr>
                            
                            <tr>
                                <td align="right">
                                        <asp:Button ID="btnClaimCreate" runat="server" 
                                            CssClass="btnClaimClassGreen" Text="יצירת תביעה חדשה" 
                                            Height="24px" Width="200px"  
                                            OnClick="btnClaimCreate_Click"
                                            Visible="true"/>

                                    <asp:Panel ID="ClaimPanel" runat="server" GroupingText="יצירת תביעה חדשה" CssClass="MapFather" Visible="false" ForeColor="midnightblue">
                                        <uc1:FDCreateClaimPanel 
                                            ID="FDCreateClaimPanel" runat="server"  
                                            Visible="false"/>
                                    </asp:Panel>
                                </td>
                               
                            </tr>
                             <tr>
                                    <%-- <div style="width: 100%; height: 500px; overflow-y: scroll; vertical-align: top" onscroll="saveScrollPos();" id="divScroll">--%>
                                 <td>  
                                 <asp:GridView
                                            ID="gvBituachLeumiPatients" runat="server"
                                            AllowSorting="True"
                                             DataKeyNames="Id_Num, Last_Name, First_Name, Admission_No"
                                            OnSorting="gvBituachLeumiPatients_OnSorting"
                                            OnRowDataBound="gvBituachLeumiPatients_RowDataBound" AllowPaging="false"
                                            AutoGenerateColumns="False" HorizontalAlign="Center"
                                             Font-Size="14px" Width="98%" CssClass="MapFather"
                                            OnRowCommand="gvBituachLeumiPatients_RowCommand"
                                            OnPageIndexChanged="gvBituachLeumiPatients_PageIndexChanged" OnPageIndexChanging="gvBituachLeumiPatients_PageIndexChanging"
                                            
                                            >
                                            <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign="Top" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="תעודת זהות <br />ללא ס. ביקורת" SortExpression="Id_Num" ControlStyle-Width="80px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIDCard" runat="server" ToolTip='<%# float.Parse( Eval("AgeYearFloat").ToString()).ToString("N2")  %>'
                                                            Text='<%# Eval("Id_Num")%>'
                                                            BackColor='<%# setBackColor(Eval("BackGroundDiagnoses"), Eval("HospitalDiagnoses"))%>'
                                                            ForeColor='<%# getColor(Eval("BackGroundDiagnoses"), Eval("HospitalDiagnoses"))%>' />
                                                        <asp:Label ID="lblCurrentAge" runat="server" CssClass="MapFather" Text='<%# Eval("AgeYearFloat")%>' Visible="false" />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="שם משפחה" SortExpression="Last_Name">

                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLastName" runat="server" CssClass="MapFather" Text='<%# Eval("Last_Name")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="שם פרטי" SortExpression="First_Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFirstName" runat="server" CssClass="MapFather" Text='<%# Eval("First_Name")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="גיל" SortExpression="AgeYearFloat" ControlStyle-Width="40px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPatientAge" runat="server" CssClass="MapFather" Text='<%# float.Parse( Eval("AgeYearFloat").ToString()).ToString("N2")  %>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="מספר קבלה" SortExpression="Admission_No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAdmissionNo" runat="server" ToolTip='<%#"ת. אשפוז: " + DateTime.Parse(Eval("Admission_Date").ToString()).ToString("d") %>' CssClass="MapFather" Text='<%# Eval("Admission_No")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ימי אשפוז">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDaysEnc" runat="server" CssClass="MapFather" Text='<%# Eval("Num_days")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="מחלקה" HeaderStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUnit" runat="server" CssClass="MapFather" Text='<%# Eval("UnitName")%>' />
                                                        <asp:Label ID="lblUnitCode" runat="server" Text='<%# Eval("Unit")%>' Visible="false" />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Right" Width="150px" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="חדר" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRoom" runat="server" CssClass="MapFather" Text='<%# Eval("Room_Name")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="עוס" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSW" runat="server" CssClass="MapFather"
                                                            BackColor='<%# setSWBackColor(Eval("SW_Contact").ToString() )%>'
                                                            Text='<%# getSW(Eval("SW_Contact").ToString())%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="אבחנות רקע" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBkDiag" runat="server" CssClass="MapFather" Text='<%# showDiag(Eval("BackGroundDiagnoses"))%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="אבחנת קבלה/אשפוז" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHospDiag" runat="server" CssClass="MapFather" Text='<%# showDiag(Eval("HospitalDiagnoses"))%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" CssClass="MapFather" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="אבחנות באשפוז " HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="lnkDiagnosInfo" runat="server" onclick="return GB_showCenter('אבחנות למטופל', this.href,450,650)" NavigateUrl='<%# Bind("Admission_No","FDDiagnoses.aspx?time=345&AdmNo={0}") %>'> <asp:Image ToolTip='<%# Eval("cDiagnoses") +" אבחנות " %>' Height="18px" Width="18px" runat="server"  ImageUrl="../SitePics/Info-icon.png" /></asp:HyperLink>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="קיימת תביעה">
                                                    <ItemTemplate>
                                                        <asp:Literal ID="LiteralClaims2" runat="server"></asp:Literal>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="פתיחת תביעה">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="lnkOpenClaim" runat="server">
                                                            <asp:ImageButton ID="btnOpenClaim"
                                                                runat="server" ImageUrl="~/SitePics/SearchArrow.gif"
                                                                CausesValidation="false" />
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" Width="50px" HorizontalAlign="Right" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" CssClass="MapFather" />
                                                </asp:TemplateField>

                                            </Columns>
                                            <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                            <AlternatingRowStyle BackColor="#d1dbf3" />
                                            <PagerSettings Visible="False" />
                                        </asp:GridView>
                                  </td>

                             </tr>


                            <tr>
                                <td style="height: 18px" align="left" dir="rtl" colspan="2">
                                    <table width="100%" cellpadding="0" cellspacing="0" dir="ltr" border="0" id="tblPaging1" runat="server">
                                        <tr>
                                            <td style="width: 200px" align="right" class="MapFather">
                                                <asp:Label ID="lblPagesText1" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" style="width: 160px" dir="rtl"></td>
                                            <td align="center" style="width: 200px" dir="rtl" class="MapFather">
                                                <asp:Label ID="lblResultMsg1" Width="250px" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" style="width: 400px" dir="rtl">
                                                <asp:Literal ID="ltrPages1" runat="server"></asp:Literal></td>
                                        </tr>

                                    </table>
                                </td>
                            </tr>


                             <tr>
                                <td align="right" colspan="2">&nbsp;</td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    <table width="100%" class="tdpanelClass">
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="6" cellspacing="0" border="0">
                                                    <tr align="right">
                                                        <td width="6%">
                                                            <asp:Label ID="lblClaimTypes" runat="server" CssClass="MapFather">סוג תביעה</asp:Label></td>
                                                        <td width="9%" style="padding-bottom: 6px">
                                                            <asp:ComboBox ID="inpClaimTypes" runat="server" DataValueField="Title"
                                                                DropDownStyle="DropDownList" AutoCompleteMode="Suggest"
                                                                Width="80px" AutoPostBack="False" Height="17px"
                                                                CssClass="CustomComboBoxStyle" TabIndex="15" />
                                                        </td>
                                                        <td width="6%">
                                                            <asp:Label ID="lblClaimersList" runat="server" CssClass="MapFather">נוצרה ע"י</asp:Label></td>
                                                        <td width="9%" style="padding-bottom: 6px">
                                                            <asp:ComboBox
                                                                ID="inpClaimersList" runat="server" DataValueField="Id" DataTextField="Title"
                                                                DropDownStyle="DropDownList" AutoCompleteMode="Suggest"
                                                                CssClass="CustomComboBoxStyle" Width="90px"
                                                                Height="17px" TabIndex="19" />
                                                        </td>
                                                        <td width="8%">
                                                            <asp:Label ID="lblClaimNo" runat="server" CssClass="MapFather">מס' תביעה</asp:Label></td>
                                                        <td width="8%">
                                                            <asp:TextBox ID="inpClaimNo" runat="server" CssClass="InputTextClass" Width="95px" TabIndex="16"></asp:TextBox></td>
                                                        <td width="9%">
                                                            <asp:Label ID="lblIsClaimAggrevated" runat="server" CssClass="MapFather">תביעת החמרה</asp:Label>
                                                        </td>
                                                        <td width="2%">
                                                            <asp:CheckBox ID="inpIsClaimAggravated" runat="server" Text="" TabIndex="20" /></td>
                                                        <td width="9%" align="left">
                                                            <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label></td>
                                                        <td width="9%" dir="rtl">
                                                            <asp:CalendarExtender
                                                                ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy"
                                                                PopupButtonID="btnFromDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" Width="65px"
                                                                onchange="ValidateDate(this)" TabIndex="8"></asp:TextBox>
                                                            <asp:ImageButton ID="btnFromDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="9" />
                                                        </td>
                                                        <td width="9%" align="left">
                                                            <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label></td>
                                                        <td width="9%" dir="rtl">
                                                            <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID="inpToDate" Format="dd/MM/yyyy" PopupButtonID="btnToDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                            </asp:CalendarExtender>
                                                            <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" Width="65px"
                                                                onchange="ValidateDate(this)" TabIndex="10"></asp:TextBox>
                                                            <asp:ImageButton ID="btnToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="11" />
                                                        </td>
                                                    </tr>
                                                    <tr align="right" valign="middle">
                                                        <td>
                                                            <asp:Label ID="lblClaimeStatus" runat="server" CssClass="MapFather">סטטוס</asp:Label></td>
                                                        <td style="padding-bottom: 6px">
                                                            <asp:ComboBox
                                                                ID="inpClaimeStatus" runat="server" DropDownStyle="DropDownList"
                                                                AutoCompleteMode="Suggest" DataValueField="Title"
                                                                CssClass="CustomComboBoxStyle" Width="80px"
                                                                AutoPostBack="False" Height="17px" TabIndex="18" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label></td>
                                                        <td dir="rtl">
                                                            <asp:TextBox ID="inpTZNumber" runat="server" CssClass="InputTextClass" Width="85px"
                                                                TabIndex="3" AutoPostBack="True" OnTextChanged="inpTZNumber_TextChanged" /></td>
                                                        <td>
                                                            <asp:Label ID="lblLastName" runat="server" CssClass="MapFather">שם משפחה</asp:Label></td>
                                                        <td dir="rtl">
                                                            <asp:TextBox ID="inpLastName" runat="server" CssClass="InputTextClass" Width="95px" TabIndex="4" /></td>
                                                        <td>
                                                            <asp:Label ID="lblFirstName" runat="server" CssClass="MapFather">שם פרטי</asp:Label></td>
                                                        <td colspan="2" width="9%" dir="rtl">
                                                            <asp:TextBox ID="inpFirstName" runat="server" CssClass="InputTextClass" Width="110px" TabIndex="5" /></td>
                                                        <td colspan="2" align="left">
                                                            <asp:Button ID="btnSearch" runat="server" Text="הצג תביעות" Width="100px"
                                                                CssClass="btnClassGreen" OnClick="btnSearch_Click" TabIndex="6" />
                                                        </td>
                                                        <td colspan="2" align="right">
                                                            <asp:Button ID="btnClear" runat="server" Text="נקה" Width="100px"
                                                                CssClass="btnClassGreen" OnClick="btnClear_Click" TabIndex="7" />
                                                        </td>


                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>

                            </tr>
                           
                            <tr>
                                <td align="right" colspan="2">&nbsp;</td>
                            </tr>
                            <tr id="trNoRowsMesage" runat="server">
                                <td style="height: 20px" valign="middle" colspan="2" align="center">
                                    <br />
                                    <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server"><br /></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td width="100%" align="center" valign="top" colspan="2" dir="rtl" style="height: 260px">
                                    <asp:Button ID="btnPaging" runat="server" Style="display: none" OnClick="btnPaging_Click" />
                                    <input type="hidden" id="hidClaimType" runat="server" value="0" />
                                    <input type="hidden" id="hidPageCode" runat="server" value="0" />
                                    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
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
                                        function GetFilePath(fnm, fnmUrl) {
                                            
                                           
                                            win = window
                                                .open(fnmUrl + fnm + ".pdf?v=" + new Date().getTime(), "PdfClaimFile", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=100,left=100,width=700px,height=700px,cache=no,hardreload=yes");
                                           
                                            location.reload(true);

                                            win.focus();
                                        }

                                    </script>
                                    <div id="divScroll" onscroll="saveScrollPos();"
                                        style="width: 100%; height: 500px; overflow-y: scroll; vertical-align: top; padding-left:5px;" >
                                        <asp:GridView ID="gvClaimsList" runat="server" AllowSorting="True" OnSorting="gvClaimsList_OnSorting"
                                            AutoGenerateColumns="False" HorizontalAlign="Center" Font-Size="14px" Width="98%" CssClass="MapFather"
                                            DataKeyNames="TZNumber, LastNamePatient, FirstNamePatient, FormTypeDesc, UserName, ClaimStatusDesc, Attachments, ClaimDate, BLProcessDate, BLReceivingDate"
                                            OnRowDataBound="gvClaimsList_RowDataBound" AllowPaging="True"
                                            OnPageIndexChanged="gvClaimsList_PageIndexChanged" OnPageIndexChanging="gvClaimsList_PageIndexChanging">
                                            <HeaderStyle CssClass="headergrid" Height="35px" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="תעודת זהות <br />ללא סיפרת ביקורת" SortExpression="TZNumber">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTZNumber" runat="server" Text='<%# Eval("TZNumber")%>' />
                                                        <asp:Label ID="lblClaimID" runat="server" Text='<%# Eval("ClaimID")%>' Visible="false" />
                                                        <asp:Label ID="lblFormType" runat="server" Text='<%# Eval("FormType")%>' Visible="false" />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="שם משפחה" SortExpression="LastNamePatient">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLastName2" runat="server" Text='<%# Eval("LastNamePatient")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="שם פרטי" SortExpression="FirstNamePatient">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFirstName2" runat="server" Text='<%# Eval("FirstNamePatient")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="סוג תביעה" SortExpression="FormTypeDesc">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClaimType" runat="server" Text='<%# Eval("FormTypeDesc")%>' ToolTip='<%# "נוצרה ע\"י \n" + Eval("UserName")%>' />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="UserName" HeaderText='נוצרה ע"י' HeaderStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White"
                                                    ItemStyle-HorizontalAlign="Center" ItemStyle-CssClass="MapFather" SortExpression="UserName" />

                                                <asp:TemplateField HeaderText="סטטוס" HeaderStyle-HorizontalAlign="Center" SortExpression="ClaimStatusDesc">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("ClaimStatusDesc")%>' />
                                                        <asp:Label ID="lblClaimStatus" runat="server" Text='<%# Eval("ClaimStatus")%>' Visible="false" />
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="מסמכים<br>נילווים" SortExpression="Attachments">
                                                    <ItemTemplate>
                                                        <div dir="ltr">
                                                            <asp:Label ID="lblAttachments" runat="server" Text='<%# Eval("Attachments") %>' />
                                                        </div>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="תאריך תביעה" SortExpression="ClaimDate">
                                                    <ItemTemplate>
                                                        <div dir="ltr">
                                                            <asp:Label ID="lblClaimDate" runat="server" Text='<%# String.Format("{00:dd/MM/yyyy HH:mm}", Eval("ClaimDate")) %>' />
                                                        </div>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="תאריך קליטה  <br>בביטוח לאומי" SortExpression="BLReceivingDate">
                                                    <ItemTemplate>
                                                        <div dir="ltr">
                                                            <asp:Label ID="lblBLProcessDate" runat="server" Text='<%# String.Format("{00:dd/MM/yyyy HH:mm}", Eval("BLReceivingDate")) %>' />
                                                        </div>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Center" VerticalAlign="Middle" Font-Size="12px" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="פרטי התביעה">
                                                    <ItemTemplate>
                                                        <asp:HyperLink ID="lnkOpenClaim" runat="server">
                                                            <asp:ImageButton ID="btnDtls" ToolTip="פרטי התביעה" runat="server"
                                                                ImageUrl="~/SitePics/edit_pencil.png" CausesValidation="false" />
                                                        </asp:HyperLink>
                                                    </ItemTemplate>
                                                    <HeaderStyle ForeColor="White" HorizontalAlign="Right" VerticalAlign="Middle" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" CssClass="MapFather" Width="50px" />
                                                </asp:TemplateField>

                                            </Columns>
                                            <AlternatingRowStyle BackColor="#D1DBF3" />
                                            <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                            <PagerSettings Visible="False" />
                                        </asp:GridView>



                                    </div>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 18px" align="left" dir="rtl" colspan="2">
                                    <table width="100%" cellpadding="0" cellspacing="0" dir="ltr" border="0" id="tblPaging" runat="server">
                                        <tr>
                                            <td align="center" class="MapFather">
                                                <asp:Label ID="lblPagesText" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" dir="rtl" class="MapFather">
                                                <asp:Label ID="lblResultMsg" Width="250px" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" dir="rtl">
                                                <asp:Literal ID="ltrPages" runat="server"></asp:Literal></td>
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

            <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px; position: absolute; top: 45%; left: 48%;">
                <div class="VEShadow" style="width: 100px; height: 100px"></div>
                <div class="messageBoxInside" style="width: 100px; height: 100px; background-color: white; border: 1px solid darkgreen">
                    <caption>
                        <img src="../SitePics/indicator.gif" />
                    </caption>
                </div>
            </div>


            <script language="javascript">

                function ononkeypress_global() {

                    var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                    var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                    if (key1 == 13) {

                        if (messagebox.style.display == 'inline')
                            messagebox.style.display = 'none';
                        else {
                            ///var button = document.getElementById("< %= btnSearch.ClientID %>");
                            ///button.click();
                        }
                    }
                }
                function viewYesNoCreate() {

                    //var divReject = document.getElementById("< %=divYesNo.ClientID %>");
                    /*
                        if (divReject.style.display == 'none')
                            divReject.style.display = 'inline';
                        else
                        divReject.style.display = 'none';
                    */
                }
            </script>
            <script language="javascript">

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

             //function SetSelectedRow(obj)
             //{
                 //var table = document.getElementById("< %=grdResult.ClientID%>");
                /*
                for (var i = 1, row; row = table.rows[i]; i++) {
        
                    table.rows[i].style.backgroundColor = "white";
                }
           
                //if(RowPrev!=null)

                //    RowPrev.style.backgroundColor = "white";

                var row = obj.parentNode.parentNode;
                row.style.backgroundColor = 'Aqua';
                RowPrev = row;
                */
             //}


            </script>
            <%--<script type="text/javascript" language="javascript">
                // Generate a random number to add to the URL to force a hard reload
                var randomNumber = Math.floor(Math.random() * 1000000);
                // Set the URL of the current page with the random number appended to it
                var currentUrl = window.location.href + '?v=' + randomNumber;
                // Force a hard reload of the page with the new URL
                alert('1');
                alert(currentUrl);
                window.location.replace(currentUrl);
            </script>--%>

            <asp:Literal ID="ltrMenuScript" runat="server"></asp:Literal>



            <asp:HyperLink ID="lnkDiagnoses" runat="server" Style="display: none"></asp:HyperLink>
            <asp:ModalPopupExtender ID="mpeDiagnoses" runat="server"
                BehaviorID="modalPopupExtenderDiagnoses"
                TargetControlID="lnkDiagnoses"
                PopupControlID="popUpPanelDiagnoses"
                CancelControlID="btnCancelDiagnoses"
                BackgroundCssClass="modalBackground">
            </asp:ModalPopupExtender>
            <asp:Panel ID="popUpPanelDiagnoses" runat="server" CssClass="PopUp" Style="width: 700px; height: 400px; display: none" ScrollBars="Auto">
                <iframe id="Iframe1" runat="server" width="680px" height="360px" src="" scrolling="auto"></iframe>
                <br />
                <asp:Button ID="btnDiagnoses" Text="סגור" runat="server" Width="100px" Style="display: flex" />
            </asp:Panel>
            <%--  --%>
        </ContentTemplate>
    </asp:UpdatePanel>


    <asp:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender" runat="server" TargetControlID="pnlMainUpdate" BehaviorID="animation">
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
