<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestRequirementsList.ascx.cs" Inherits="Controls_RequestRequirementsList" %>

<%@ Register Src="BLOrderRowsList.ascx" TagName="BLOrderRowsList" TagPrefix="uc1" %>
<asp:HiddenField ID="hdnScrollPos" runat="server" />

<asp:UpdatePanel ID="pnlRequirementUpdate" runat="server">
    <ContentTemplate>
        <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
        <script src="../JSFunctions/Requirements.js" language="javascript" type="text/javascript"></script>
        <script src="../JSFunctions/EditorInit.js" type="text/javascript"></script>
        <table style="width: 920px;" border="0">
            <tr>
                <td>

                    <uc1:BLOrderRowsList ID="BLOrderRowsListPanel" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" dir="ltr" runat="server" id="tblCreateLinks">
                        <tr>
                            <td align="right">

                                <asp:HyperLink ID="lnkBirthDay" runat="server" CssClass="lnkNewsHead" Text="מכתבי לידה" NavigateUrl="../MainSite/BirthdayWindow.aspx"
                                    Width="110px" onclick="return GB_showCenter('מכתבי לידה', this.href,550,790)">מכתבי לידה</asp:HyperLink>
                            </td>
                            <td align="right" style="width: 110px" id="tdRentgen" runat="server">
                                <asp:HyperLink ID="lnkRentgen" runat="server" CssClass="lnkNewsHead" Text="רנטגן" NavigateUrl="../MainSite/PatientRentgenVisitsInfo.aspx"
                                    Width="110px" onclick="return GB_showCenter('רנטגן', this.href,540,920)">רנטגן</asp:HyperLink>
                            </td>
                            <td align="right" style="width: 110px" id="tdClicksKehila" runat="server">
                                <asp:HyperLink ID="lnkClicksKehila" runat="server" CssClass="lnkNewsHead" Text="קליקס קהילה" NavigateUrl="../MainSite/PatientCommunityVisitsInfo.aspx"
                                    Width="110px" onclick="return GB_showCenter('קליקס קהילה', this.href,540,920)">קליקס קהילה</asp:HyperLink>
                            </td>

                            <td align="right" style="width: 130px" id="tdPhysio" runat="server">
                                <asp:HyperLink ID="lnkPhisio" runat="server" CssClass="lnkNewsHead" Text="טיפולי פיזיוטרפיה" NavigateUrl="../MainSite/PacientPhysioTherapyInfo.aspx"
                                    Width="120px" onclick="return GB_showCenter('קליקס פיזיוטרפיה', this.href,540,920)">קליקס פיזיוטרפיה</asp:HyperLink>
                            </td>


                            <td align="right" style="width: 190px" id="tdHospitalArchive" runat="server">
                                <asp:HyperLink ID="lnkArchive" runat="server" CssClass="lnkNewsHead" NavigateUrl="../MainSite/PatientFileLocation.aspx"
                                    Width="190px" onclick="return GB_showCenter('ארכיון פנימי', this.href,540,920)">רשימת תיקים מארכיון פנימי</asp:HyperLink>
                            </td>

                            <td align="right" style="width: 250px">
                                <asp:HyperLink ID="lnkCreateRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl="../MainSite/RequirementMainForm.aspx?RequestID=0&Internal=0" onclick="return GB_showCenter('פרטי דרישה', this.href,600,990)">צור דרישה חדשה</asp:HyperLink>&nbsp;
             <asp:HyperLink ID="lnkCreateRequirementServices" runat="server" CssClass="lnkNewsHead" NavigateUrl="../MainSite/RequirementMainForm.aspx?RequestID=0&Internal=0&isServices=1" onclick="return GB_showCenter('פרטי דרישה', this.href,600,990)">צור דרישה לשירות נלווה</asp:HyperLink>
                            </td>

                            <td align="right" style="width: 110px" id="tdHospitalVisits" runat="server">
                                <asp:HyperLink ID="lnkHospitals" runat="server" CssClass="lnkNewsHead" Text="ביקורים" NavigateUrl="../MainSite/PatientHospitalsVisits.aspx"
                                    Width="110px" onclick="return GB_showCenter('רשימת ביקורים', this.href,570,990)">רשימת ביקורים</asp:HyperLink>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td>
                    <table width="100%">
                        <tr>
                            <td align="right">
                                <input type="button" id="btnOpenReceiveDataConfirm" value="מכתב אישור קבלת מסמכים ביד" style="width: 180px"
                                    class="btnClassGreen" tabindex="15" onclick="javascript: viewReceiveDataConfirm()" runat="server" />
                                &nbsp;
                <input type="button" id="btnOpenEndTreatmentLetter" value="מכתב סיום טיפול" style="width: 110px"
                    class="btnClassGreen" tabindex="15" onclick="javascript: viewEndTreatment()" runat="server" />

                            </td>
                            <td valign="middle" align="left">
                                <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server">אין דרישות לבקשה</asp:Label></td>
                            <td align="left">
                                <asp:Button runat="server" ID="lblSubInnerStatus" Text="שנה מצב תיקים גורף" Width="200px"
                                    CssClass="btnClassGreen" TabIndex="15" Enabled="False"
                                    OnClick="lblSubInnerStatus_Click" />
                            </td>
                            <td align="left" style="width: 170px">
                                <asp:DropDownList ID="inpSubInnerStatus"
                                    runat="server" CssClass="InputTextClass" TabIndex="14" Width="170px"
                                    Enabled="False">
                                </asp:DropDownList>
                        </tr>
                    </table>
                </td>

            </tr>
            <tr>
                <td align="center" valign="top">
                    <asp:UpdatePanel ID="pnlGrid" runat="server">
                        <ContentTemplate>
                            <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
                            <script type="text/javascript" language="javascript">
                                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
                                function EndRequestHandler(sender, args) {
                                    setScrollPos();
                                }
                                function saveScrollPos() {
                                    var Scrollparam = document.getElementById("<%=hdnScrollPos.ClientID%>");

                                    if (Scrollparam) {
                                        var divScroll = document.getElementById("divScroll");
                                        if (divScroll)
                                            Scrollparam.value = divScroll.scrollTop;
                                    }
                                }
                                function setScrollPos() {
                                    var Scrollparam = document.getElementById("<%=hdnScrollPos.ClientID%>");
                                    if (Scrollparam) {
                                        var divScroll = document.getElementById("divScroll");
                                        if (divScroll)
                                            divScroll.scrollTop = Scrollparam.value;
                                    }
                                }

                                // Save scroll position *just before* any postback
                                window.addEventListener('submit', function () {
                                    saveScrollPos();
                                });
                                // Restore scroll after AJAX update
                                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                                    setScrollPos();
                                });

                            </script>

                            <div onscroll="saveScrollPos();" id="divScroll" runat="server">
                                <asp:GridView ID="grdResult" runat="server"
                                    AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                                    Height="20px"
                                    HorizontalAlign="Center" PageSize="4" Width="98%"
                                    OnPageIndexChanging="grdResult_PageIndexChanging"
                                    OnSorting="grdResult_Sorting"
                                    DataKeyNames="RequirementID, RequestID,isFather,RequirementNumber,InnerStatus,isSameStatus,PaymentType,UrgenTaarifType,RequirementIDBasicPay,DiskPageQty,SystemCode,OrderRowID,OTFileName,OT_GUID,Status" OnRowDataBound="grdResult_RowDataBound">
                                    <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="סימון">
                                            <HeaderStyle ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="30px" />
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectAll_CheckedChanged" />
                                                <asp:Label ID="lblHeaderText" runat="server" Text="סמן הכל"></asp:Label>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSign" runat="server" Width="30px" AutoPostBack="true" OnCheckedChanged="chkSign_CheckedChanged"></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                                            <HeaderStyle ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="40px" />
                                            <ItemTemplate>

                                                <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("RequirementNumber") %>' Width="45px" onclick="" ToolTip='<%#"ID: " +  Eval("RequirementID") %>'></asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="UnitDesc" HeaderText="יחידה"
                                            SortExpression="UnitDesc">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="130px" />
                                        </asp:BoundField>

                                        <asp:BoundField DataField="SystemDescription" HeaderText="סוג מערכת"
                                            SortExpression="SystemDescription">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                                        </asp:BoundField>

                                        <asp:TemplateField HeaderText="סוג תיק" SortExpression="FileTypeDesc">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="lnkViewMedInfoFromOT" runat="server" Text='<%# Bind("FileTypeDesc") %>' CssClass="MapFather" Visible="false"></asp:HyperLink>
                                                <asp:Label ID="lblFileTypeDesc" runat="server" Text='<%# Bind("FileTypeDesc") %>' CssClass="MapFather" Visible="true"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle ForeColor="White" Width="140px" />
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="מכתבים">

                                            <HeaderStyle ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="40px" />
                                            <ItemTemplate>
                                                <asp:HyperLink ID="lnkLetterHistory" NavigateUrl='<%# Bind("RequirementID","../MainSite/LettersForRequest.aspx?RequirementID={0}") %>' runat="server" CssClass="lnkNewsHead" Text="הצג" Width="45px" onclick="return GB_showCenter('מכתבים', this.href,250,400)"></asp:HyperLink>
                                                <asp:Label ID="lblNoLetterHistory" runat="server" Text="אין מכתבים" CssClass="MapFather"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="צרופות">
                                            <HeaderStyle ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="60px" />
                                            <ItemTemplate>
                                                <asp:LinkButton ID="tblLnkAttachments"
                                                    runat="server"
                                                    CssClass="lnkNewsHead"
                                                    Text="הצג"
                                                    OnClientClick='<%# "showAttachments(\"" + Eval("OT_GUID") + "\"); return false;" %>'>
                                                </asp:LinkButton>                                                

                                                <asp:Label ID="tblLblNoAttachments" runat="server"
                                                    Text="אין צרופות"
                                                    CssClass="MapFather">
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס"
                                            SortExpression="StatusDesc">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="70px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי"
                                            SortExpression="InnerStatusDesc">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="110px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="StatusDate" HeaderText="ת. סטטוס"
                                            SortExpression="StatusDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="עלות" DataField="CostAfterDiscount" DataFormatString="{0:#0.00}">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="60px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה"
                                            SortExpression="CreateDate" ReadOnly="true" DataFormatString="{0:dd/MM/yyyy}">
                                            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="80px" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="מס' דפים/דיסקים">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPageQty" runat="server" Text='<%# Bind("DiskPageQty") %>' OnTextChanged="txtPageQty_TextChanged" Width="50px" AutoPostBack="true"></asp:TextBox>
                                            </ItemTemplate>

                                            <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="40px" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="מקליד" DataField="UpdateUserName" SortExpression="UpdateUserName" Visible="false">
                                            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                                        </asp:BoundField>




                                    </Columns>
                                    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                    <AlternatingRowStyle BackColor="#d1dbf3" />
                                </asp:GridView>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <div class="messageBox" id="divMessage" runat="server" style="position: absolute; top: 200px; left: 450px; display: none" onclick="this.style.display='none'">
            <div class="VEShadow"></div>
            <div class="messageBoxInside">
                <br />
                <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
            </div>
        </div>
        <div class="messageBox" id="divEndTreatmentComment"
            style="position: absolute; width: 500px; height: 100px; display: none; right: 450px; top: 350px"
            runat="server">
            <div class="VEShadow" style="width: 500px; height: 100px"></div>
            <div class="messageBoxInside" style="width: 500px; height: 100px">
                <br />
                <table width="500px">
                    <tr>
                        <td valign="top" class="MapFather">
                            <asp:Label ID="lblEndTreatmentComments" runat="server"> הזן הערה לסיום טיפול</asp:Label>
                        </td>

                        <td>
                            <asp:TextBox ID="inpEndTreatmentComments" runat="server" CssClass="InputTextClass" TextMode="MultiLine" Rows="3" Width="250px" MaxLength="300"></asp:TextBox>
                        </td>
                        <td valign="bottom">
                            <asp:Button runat="server" ID="btnEndThreatment" Text="שלח" Width="60px"
                                CssClass="btnClassGreen" OnClick="btnEndThreatment_Click" />
                        </td>
                        <td valign="bottom">
                            <input type="button" id="btnEndTreatmentCancel" value="בטל" style="width: 60px"
                                class="btnClassRed" onclick="javascript: viewEndTreatment()" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="messageBox" id="divReceiveDataConfirm"
            style="position: absolute; width: 520px; height: 130px; display: none; right: 450px; top: 350px"
            runat="server">
            <div class="VEShadow" style="width: 520px; height: 130px"></div>
            <div class="messageBoxInside" style="width: 520px; height: 130px">
                <br />
                <table width="500px">
                    <tr>
                        <td valign="top" class="MapFather" colspan="2" align="center" style="height: 16px">
                            <asp:Label ID="lblReceiveDataError" runat="server" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" class="MapFather" align="right">
                            <asp:Label ID="lblPagesQty" runat="server" ForeColor="Red"> הזן מספר דפים</asp:Label>
                        </td>

                        <td align="right">
                            <asp:TextBox ID="inpPagesQty" runat="server" CssClass="InputTextClass" Width="50px" MaxLength="4"></asp:TextBox>
                        </td>
                        <tr>
                            <td valign="top" class="MapFather" align="right">
                                <asp:Label ID="lblReceiveDataConfirm" runat="server"> הזן הערה למכתב</asp:Label>
                            </td>

                            <td align="right">
                                <asp:TextBox ID="inpReceiveDataConfirm" runat="server" CssClass="InputTextClass" TextMode="MultiLine" Rows="3" Width="250px" MaxLength="300"></asp:TextBox>
                            </td>
                            <td valign="bottom">
                                <asp:Button runat="server" ID="btnReceiveDataConfirm" Text="שלח" Width="60px"
                                    CssClass="btnClassGreen" OnClick="btnReceiveDataConfirm_Click" />
                            </td>
                            <td valign="bottom">
                                <input type="button" id="btnReceiveDataConfirmCancel" value="בטל" style="width: 60px"
                                    class="btnClassRed" onclick="javascript: viewReceiveDataConfirm()" />
                            </td>
                        </tr>
                </table>
            </div>
        </div>
        <div class="messageBox" id="divClicksDataError" runat="server" style="position: absolute; top: 100px; left: 300px; display: none" onclick="this.style.display='none'">
            <div class="VEShadow"></div>
            <div class="messageBoxInside">
                <br />
                <asp:Label ID="lblClicksErrorMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
            </div>
        </div>

        <div class="messageBox" id="wrpAttachPopup" runat="server"
            onclick="this.style.display='none'">

            <div class="VEShadow"></div>

            <div class="messageBoxInside" onclick="event.stopPropagation();">

                <!-- loader -->

                <div id="loaderOverlay">
                    <div class="loaderCenter">
                        <div class="loaderSpinner"></div>
                        <div>טוען...</div>
                    </div>
                </div>


                <!-- כפתור סגירה -->
                <div style="text-align: left;">
                    <button onclick="closeAttachments()">✖</button>
                </div>

                <!-- קונטיינר -->
                <div id="attachmentsContainer"
                    style="width: 100%; height: 95%;">
                </div>

            </div>
        </div>
        <script type="text/javascript">
            function viewEndTreatment() {

                var divEndTreatment = document.getElementById("<%=divEndTreatmentComment.ClientID %>");

                if (divEndTreatment.style.display == 'none')
                    divEndTreatment.style.display = 'inline';
                else
                    divEndTreatment.style.display = 'none';
            }
            function toggleAllCheckboxes(source) {
                var grid = document.getElementById('<%= grdResult.ClientID %>');
                var checkboxes = grid.getElementsByTagName("input");

                for (var i = 0; i < checkboxes.length; i++) {
                    if (checkboxes[i].type == "checkbox" && checkboxes[i] !== source) {
                        if (checkboxes[i].id.includes('chkSign')) {
                            checkboxes[i].checked = source.checked;
                        }
                    }
                }
            }
            function viewReceiveDataConfirm() {

                var divReceiveDataConfirm = document.getElementById("<%=divReceiveDataConfirm.ClientID %>");

                if (divReceiveDataConfirm.style.display == 'none')
                    divReceiveDataConfirm.style.display = 'inline';
                else
                    divReceiveDataConfirm.style.display = 'none';
            }
        </script>
        <script type="text/javascript">
            var isLoadingFile = false; //  חוסם לחיצות כפולות

            function showAttachments(guid) {

                //  אם כבר טוען – לא מאפשר לחיצה נוספת
                if (isLoadingFile) return;

                isLoadingFile = true;

                var div = document.getElementById("<%= wrpAttachPopup.ClientID %>");
                var container = document.getElementById("attachmentsContainer");
                var loader = document.getElementById("loaderOverlay");

                container.innerHTML = "";
                loader.style.display = "block";
                div.style.display = "block";

                fetch("<%= ResolveUrl("~/MainSite/PdfHandlers/OpenTextHandler.ashx") %>?OT_GUID=" + guid)
                    .then(function (res) {

                        if (res.status === 401) {
                            window.location = "/MainSite/Login.aspx";
                            throw new Error("Unauthorized");
                        }


                        if (!res.ok) {
                            throw new Error("Server error");
                        }


                        return res.blob();
                    })
                    .then(function (blob) {

                        var url = URL.createObjectURL(blob);

                        container.innerHTML =
                            '<iframe src="' + url + '" ' +                            
                            'style="width:100%; height:100%; border:none;"></iframe>';

                        loader.style.display = "none";
                        isLoadingFile = false;
                    })
                    .catch(function () {
                        loader.style.display = "none";
                        isLoadingFile = false;
                        alert("שגיאה בטעינת הקובץ");
                    });
            } 
            function closeAttachments() {
                var div = document.getElementById("<%= wrpAttachPopup.ClientID %>");
                var container = document.getElementById("attachmentsContainer");
                var loader = document.getElementById("loaderOverlay");

                container.innerHTML = "";
                loader.style.display = "none";
                isLoadingFile = false;

                div.style.display = "none";
            }
        </script>
    </ContentTemplate>
</asp:UpdatePanel>
<script type="text/javascript">
    window.onload = function () {
        setScrollPos(); // restore scroll on full postbacks too
    };
</script>
