<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDUnitsPatientsList.aspx.cs" Inherits="FisrtDepartment_FDUnitsPatientsList" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" runat="Server">
    <link rel="stylesheet" href="../ControlsPics/StyleSheet.css" type="text/css" />

    <style>

        .tooltip .tooltiptext {
          visibility: hidden;
          background-color:cornflowerblue;
          color: #fff;
          border-radius: 8px;

          text-align:right;
          padding: 5px 15px 5px 15px;
          /* Position the tooltip */
          position:absolute ;
          z-index: 1;
        }

        .tooltip:hover .tooltiptext {
          visibility: visible;
        }
    </style>

    <script src="../JSFunctions/Requests.js" language="javascript" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>

    <asp:UpdatePanel ID="pnlMainUpdate" runat="server">
        <ContentTemplate>
            <table style="width: 100%; height: 100%;" border="0">
                <tr>
                    <td align="center">
                        <table style="width: 80%; height: 100%;" border="0">
                            <tr>
                                <td align="center" valign="middle" class="Hospital" colspan="2">
                                    <br />
                                    <asp:Label ID="lblRequestsListHeader" runat="server">רשימת מטופלים לפי מחלקה / ת.ז. </asp:Label>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <table width="100%" class="tdpanelClass">
                                        <tr>
                                            <td>
                                                <table width="100%" cellpadding="6" cellspacing="9" border="0">
                                                    <tr align="right">
                                                        <td width="7%" style="padding-bottom: 2px" align="center">
                                                            <asp:Label ID="lblClaimType" runat="server" CssClass="MapFather">סוג תביעה</asp:Label>
                                                        </td>
                                                        <td width="15%" align="left">
                                                            <asp:ComboBox ID="inpClaim" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" 
                                                                DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="160px" 
                                                                OnSelectedIndexChanged="inpClaim_SelectedIndexChanged" AutoPostBack="True" />
                                                        </td>
                                                        <td width="2%" style="padding-bottom: 6px" align="right" />
                                                        <td width="15%" style="padding-bottom: 1px" align="center"  dir="rtl">
                                                            <asp:Button ID="btnDownLoadClaimForm" CssClass="btnClassGreen" runat="server" 
                                                                ToolTip="הורדת טופס תביעה בהתאם לסוג הנבחר" ImageUrl="~/SitePics/pdf.png" 
                                                                OnClientClick="javascript:GetFilePath()" Text="הורדת טופס תביעה" />
                                                        </td>
                                                        <td width="3%" style="padding-bottom: 6px" align="right" />
                                                        <td width="5%" style="padding-bottom: 2px" align="center">
                                                            <asp:Label ID="lblUnit" runat="server" CssClass="MapFather">מחלקה</asp:Label>
                                                        </td>
                                                        <td width="15%" align="right">
                                                            <asp:ComboBox ID="inpUnit" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle" 
                                                                DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="180px" 
                                                                OnSelectedIndexChanged="inpUnit_SelectedIndexChanged" AutoPostBack="True" />
                                                        </td>
                                                        <td width="5%" style="padding-bottom: 6px" align="center">
                                                            <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                                        </td>
                                                        <td width="10%" style="padding-bottom: 6px">
                                                            <asp:TextBox ID="inpTZNumber" runat="server" AutoPostBack="True" CssClass="InputTextClass" MaxLength="10" onkeypress="validate(event)" OnTextChanged="inpTZNumber_TextChanged" TabIndex="3" Width="90px"></asp:TextBox>
                                                        </td>
                                                        <td width="10%" style="padding-bottom: 6px" align="right">
                                                            <asp:Label ID="lblPatient" runat="server" CssClass="MapFather"><br /></asp:Label>
                                                        </td>
                                                        <td width="10%" style="padding-bottom: 1px" align="center"  dir="rtl">
                                                            <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                                OnClick="btnClear_Click" Text="נקה שדות" Width="100" />
                                                        </td>

                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>

                                    </table>

                                </td>
                            </tr>
                            <tr>
                                <td align="right" colspan="2">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
                                </td>
                            </tr>
                            <tr id="trNoRowsMesage" runat="server">
                                <td style="height: 20px" valign="middle" align="center" colspan="2">
                                    <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td width="100%" align="center" valign="top" colspan="2" dir="rtl" style="height: 260px">
                                    <asp:Button ID="btnPaging" runat="server" Style="display: none" OnClick="btnPaging_Click" />
                                    <input type="hidden" id="hidClaimFormUrl" runat="server" value="" />
                                    <input type="hidden" id="hidClaimType" runat="server" value="" />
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
                                    </script>

                                    <div style="width: 100%; height: 500px; overflow-y: scroll; vertical-align: top" onscroll="saveScrollPos();" id="divScroll">

                                        <asp:GridView
                                            ID="gvBituachLeumiPatients" runat="server"
                                            AllowSorting="True" OnSorting="gvBituachLeumiPatients_OnSorting"
                                            DataKeyNames="Id_Num, Last_Name, First_Name, Admission_No"
                                            AutoGenerateColumns="False" HorizontalAlign="Center"
                                            Font-Size="14px" Width="98%" CssClass="MapFather"
                                            OnRowCommand="gvBituachLeumiPatients_RowCommand"
                                            OnRowDataBound="gvBituachLeumiPatients_RowDataBound" AllowPaging="True"
                                            OnPageIndexChanged="gvBituachLeumiPatients_PageIndexChanged" OnPageIndexChanging="gvBituachLeumiPatients_PageIndexChanging">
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
                                    </div>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 18px" align="left" dir="rtl" colspan="2">
                                    <table width="100%" cellpadding="0" cellspacing="0" dir="ltr" border="0" id="tblPaging" runat="server">
                                        <tr>
                                            <td style="width: 200px" align="right" class="MapFather">
                                                <asp:Label ID="lblPagesText" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" style="width: 160px" dir="rtl"></td>
                                            <td align="center" style="width: 200px" dir="rtl" class="MapFather">
                                                <asp:Label ID="lblResultMsg" Width="250px" runat="server" CssClass="subtitletext"></asp:Label></td>
                                            <td align="right" style="width: 400px" dir="rtl">
                                                <asp:Literal ID="ltrPages" runat="server"></asp:Literal></td>
                                        </tr>

                                    </table>
                                </td>
                            </tr>
                        </table>

                    </td>

                </tr>
            </table>
            <div class="messageBox" id="divMessage" runat="server" 
                style="position: absolute; top: 200px; left: 450px; display: none" 
                onclick="this.style.display='none'">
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
                <div class="messageBoxInside" style="width: 100px; height: 100px; background-color: white; border: 1px solid darkgreen" >
                    <caption>
                        <img src="../SitePics/indicator.gif" />
                    </caption>
                </div>
            </div>



            <script type="text/javascript" language="javascript">

                function GetFilePath() {
                    var fnm = document.getElementById("<%=hidClaimType.ClientID %>");
                    var fnmUrl = document.getElementById("<%=hidClaimFormUrl.ClientID %>"); //"http://mkwebt118/TaharwebDev/FDPDFForms/"

                    win = window
                        .open(fnmUrl.value + fnm.value + ".pdf", "PdfClaimFile", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=100,left=100,width=700px,height=700px");

                    win.focus();
                }

                function validate(evt) {
                    var theEvent = evt || window.event;

                    // Handle key press
                    var key = theEvent.keyCode || theEvent.which;
                    key = String.fromCharCode(key);
                    var regex = /[0-9]/;
                    if (!regex.test(key)) {
                        theEvent.returnValue = false;
                        if (theEvent.preventDefault) 
                            theEvent.preventDefault();
                    }
                }

                function SetPage(pageNumber) {
                    var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                    hidPage.value = pageNumber;
                    btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                    btnPage.click();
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
            </script>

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
