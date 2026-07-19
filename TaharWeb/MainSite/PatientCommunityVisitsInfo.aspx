<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientCommunityVisitsInfo.aspx.cs" Inherits="MainSite_PatientCommunityVisitsInfo" Theme="MainSite" EnableEventValidation="false" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../Controls/PsycoRestrictionMessage.ascx" TagName="PsycoRestrictionMessage" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body dir="rtl" style="margin: 0px">
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </asp:ToolkitScriptManager>
        <asp:UpdatePanel ID="pnlMainUpdate" runat="server">
            <ContentTemplate>
                <table style="width: 880px; height: 100%;" border="0">
                    <tr>
                        <td align="center" valign="middle" class="Hospital" colspan="2">
                            <asp:Label ID="lblRequestsListHeader" runat="server"> רשימת ביקורים בקהילה במחוז</asp:Label></td>
                    </tr>

                    <tr>
                        <td align="center" colspan="2">
                            <table width="880px">
                                <tr>
                                    <td class="tdpanelClass">
                                        <table width="870px" cellpadding="1" cellspacing="1" onkeypress="ononkeypress_global();" border="0">
                                            <tr>
                                                <td style="width: 30px" align="right">
                                                    <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                                </td>
                                                <td dir="rtl" style="width: 80px" align="right">
                                                    <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                                </td>
                                                <td style="width: 30px">
                                                    <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                                </td>
                                                <td dir="rtl" style="width: 130px" align="right">
                                                    <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                                </td>
                                                <td>&nbsp;</td>
                                                <td align="left" style="width: 10px">
                                                    <asp:Label ID="lblUnit" runat="server" CssClass="MapFather">יחידה</asp:Label></td>
                                                <td align="right" style="padding-right: 3px" colspan="3">
                                                    <asp:TextBox ID="inpUnitCode" runat="server" Style="display: none"></asp:TextBox>

                                                    <asp:TextBox ID="inpUnit" runat="server" Width="77%" CssClass="InputTextClass"
                                                        TabIndex="1"></asp:TextBox>

                                                    <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server"
                                                        ServicePath="~/Services/ClinicsAutoComplite.asmx"
                                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpUnit" UseContextKey="True"
                                                        MinimumPrefixLength="3" CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                        CompletionListCssClass="completionListElement"
                                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButton">
                                                    </asp:AutoCompleteExtender>
                                                    
                                                        <td align="right" style="width: 80px">
                                                        <asp:Label ID="lblSpecializationGroup" runat="server" CssClass="MapFather">קבוצת התמחות</asp:Label>
                                                    </td>
                                                    <td align="center" style="padding-right: 3px" colspan="2">
                                                        <asp:ListBox ID="lstSpecializationGroup" runat="server" Width="120%" SelectionMode="Multiple" DataTextField="description" DataValueField="code" CssClass="InputTextClass" AutoPostBack="True" OnSelectedIndexChanged="lstSpecializationGroup_SelectedIndexChanged" TabIndex="2" Height="60px"></asp:ListBox>


                                                    </td>
                                                        <td>&nbsp;</td>
                                                    

                                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor="White" />
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" align="right">
                                                    <asp:Label ID="lblProfession" runat="server" CssClass="MapFather">התמחות</asp:Label>
                                                    &nbsp;
                                     <asp:ListBox ID="inpProfesions"
                                         runat="server" Width="200px" SelectionMode="multiple" DataTextField="MiktzoaDesc" DataValueField="MiktzoaCode"
                                         CssClass="InputTextClass"
                                         TabIndex="2" Height="100px"></asp:ListBox>

                                                </td>

                                                <td style="width: 10px">&nbsp;</td>
                                                <td align="right">
                                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                                </td>
                                                <td dir="rtl">
                                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="inpFromDate" PopupButtonID="btnFromDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                    </asp:CalendarExtender>
                                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass"
                                                        Width="75" onchange="ValidateDate(this)" OnClientShowing="showDate" TabIndex="3"></asp:TextBox>
                                                    <asp:ImageButton ID="btnFromDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                                </td>
                                                <td dir="rtl">
                                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="inpToDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                    </asp:CalendarExtender>
                                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" Width="75" onchange="ValidateDate(this)" OnClientShowing="showDate" TabIndex="4"></asp:TextBox>
                                                    <asp:ImageButton ID="btnToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen"
                                                        OnClick="btnSearch_Click" Text="הצג ביקורים" Width="100" TabIndex="5" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen"
                                                        OnClick="btnClear_Click" Text="נקה תחום" TabIndex="6" />
                                                </td>
                                                <td>&nbsp;</td>
                                            </tr>

                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>


                    <tr id="trNoRowsMesage" runat="server">
                        <td style="height: 30px" valign="middle" align="center" colspan="2">
                            <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server">לא נמצאו ביקורים בתחום המבוקש</asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="2" align="right">
                            <asp:Label ID="lblOtherMosdot" runat="server" CssClass="NewsHeadUrgen"></asp:Label></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="filedchosen" runat="server" Style="font-weight: bold"></asp:Label></td>
                    </tr>
                    <tr>
                        <td style="height: 320px" valign="top" id="tdResult" runat="server">
                            <asp:GridView ID="grdResult" runat="server" AllowPaging="True"
                                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                                HorizontalAlign="Center" PageSize="8" Width="650px"
                                OnPageIndexChanging="grdResult_PageIndexChanging"
                                DataKeyNames="UnitCode,Mosad,RowNumber,DoctorFullName,DoctorProfessionDesc,isChecked,DoctorLicense,DoctorProfessionCode,MikumFileGroupDesc"
                                OnSelectedIndexChanged="grdResult_SelectedIndexChanged"
                                OnSorting="grdResult_Sorting">
                                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <span style="color: White">סמן</span>
                                            <br />
                                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True" OnCheckedChanged="chkisAllChecked_CheckedChanged" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True" OnCheckedChanged="chkisChecked_CheckedChanged" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="קוד יחידה">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="50px" />
                                        <ItemTemplate>

                                            <asp:LinkButton ID="lnkUnitCode" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("UnitCode") %>' Width="50px" OnClick="lnkUnitCode_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="UnitDesc" HeaderText="תאור יחידה" SortExpression="UnitDesc">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="140px" />
                                    </asp:BoundField>

                                    <asp:BoundField DataField="DoctorFullName" HeaderText="שם רופא" SortExpression="DoctorFullName">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="110px" />
                                    </asp:BoundField>


                                    <asp:BoundField DataField="DoctorProfessionDesc" HeaderText="התמחות" SortExpression="DoctorProfessionDesc">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="110px" />
                                    </asp:BoundField>

                                    <asp:BoundField DataField="MikumFileGroupDesc" HeaderText="סוג מע' תיעוד" SortExpression="MikumFileGroupDesc">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="105px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="MosadName" HeaderText="מוסד" SortExpression="MikumFileGroupDesc">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:BoundField>


                                </Columns>
                                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#d1dbf3" />
                                <SelectedRowStyle BackColor="#003399" ForeColor="white" />
                            </asp:GridView>

                        </td>
                        <td align="left" valign="top" style="width: 380px; height: 320px">
                            <asp:GridView ID="grdVisits" runat="server" AllowPaging="True"
                                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
                                Height="35px"
                                HorizontalAlign="Center" PageSize="13" GridLines="Both"
                                DataKeyNames="MainRowNumber"
                                OnPageIndexChanging="grdVisits_PageIndexChanging" Visible="true"
                                OnRowDataBound="grdVisits_RowDataBound">
                                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                                <Columns>
                                    <asp:BoundField DataField="VisitDate" HeaderText="תאריך ביקור" DataFormatString="{0:dd/MM/yyyy}">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="האם נעדר">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="50px" Height="20px" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblPatientAbsent" runat="server" Text='<%# Bind("PatientAbsent") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="VisitTypeDesc" HeaderText="סוג ביקור">
                                        <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                        <ItemStyle HorizontalAlign="Right" Width="150px" />
                                    </asp:BoundField>


                                </Columns>
                                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#d1dbf3" />

                            </asp:GridView>
                        </td>
                    </tr>

                    <tr>
                        <td align="center" colspan="2">
                            <table width="870px">
                                <tr>
                                    <td class="tdpanelClass">
                                        <table width="870px" cellpadding="1" cellspacing="1" onkeypress="ononkeypress_global();">

                                            <tr>
                                                <td style="width: 750px" align="right">

                                                    <uc1:PsycoRestrictionMessage ID="PsycoRestrictionMessage1" runat="server" />

                                                </td>
                                                <td>
                                                    <asp:Button ID="btnCreateRequirements" runat="server" CssClass="btnClassGreen"
                                                        Text="צור דרישות" OnClick="btnCreateRequirements_Click" />
                                                </td>
                                                <td style="width: 100px">
                                                    <asp:Button runat="server" ID="Button1" Text="יציאה" Width="80px"
                                                        CssClass="btnClassRed"
                                                        OnClientClick="if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide(); " />
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                </table>
                <asp:Button ID="btnCheckUnit" runat="server" Style="display: none;" OnClick="btnCheckUnit_Click" />
                <div class="messageBox" id="divMessage" runat="server" style="position: absolute; top: 200px; left: 450px; display: none;" onclick="this.style.display='none'">
                    <div class="VEShadow"></div>
                    <div class="messageBoxInside">
                        <br />
                        <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
                    </div>
                </div>
                <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px; position: absolute; top: 45%; left: 48%;">
                    <div class="VEShadow" style="width: 100px; height: 100px"></div>
                    <div class="messageBoxInside" style="width: 100px; height: 100px; background-color: white; border: 1px solid darkgreen">
                        <img src="../SitePics/indicator.gif" />
                    </div>
                </div>



                <div class="messageBox" id="divYesNo"
                    style="position: absolute; width: 400px; height: 110px; display: inline; top: 100px; left: 300px;"
                    runat="server">
                    <div class="VEShadow" style="width: 400px; height: 110px"></div>
                    <div class="messageBoxInside" style="width: 400px; height: 110px;">
                        <table width="100%">
                            <tr>
                                <td valign="middle" class="MapFather" align="center" colspan="2" style="height: 50px">
                                    <asp:Label ID="lblSavemessage" runat="server"> האם ברצונך לייצור דרישות אוטומטיות</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="bottom" align="center">
                                    <asp:Button runat="server" ID="btnYesSave" Text="כן" Width="70px"
                                        CssClass="btnClassGreen" OnClick="btnYesSave_Click" />
                                </td>
                                <td valign="bottom" align="center">
                                    <input type="button" id="btnNoSave" value="לא" style="width: 70px"
                                        class="btnClassRed" onclick="javascript:viewYesNo()" />
                                </td>


                            </tr>
                        </table>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
            <asp:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1"
                    runat="server"
                    TargetControlID="pnlMainUpdate"
                    BehaviorID="animation">
                    <Animations>
                    <OnUpdating>
                    <Parallel duration="0">
                    <ScriptAction Script="onUpdating();" />
                    <FadeOut minimumOpacity=".5" />
                    </Parallel>
                    </OnUpdating>
                    <OnUpdated>
                    <Parallel duration="0">
                    <FadeIn minimumOpacity=".5" />
                    <ScriptAction Script="onUpdated();" />
                    </Parallel>
                    </OnUpdated>
                    </Animations>
            </asp:UpdatePanelAnimationExtender>


        <script>
            function onUpdating() {
                // get the update progress div
                
                var updateProgressDiv = document.getElementById('updateProgressDiv');
                // make it visible
                updateProgressDiv.style.display = 'inline';
                //alert("11111");
            }

            function onUpdated() {
                // get the update progress div
                var updateProgressDiv = document.getElementById('updateProgressDiv');//$get('updateProgressDiv');
                updateProgressDiv.style.display = 'none';
            }
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
               var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }
            function viewYesNo() {

                var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                if (divReject.style.display == 'none')
                    divReject.style.display = 'inline';
                else
                    divReject.style.display = 'none';
            }

            function ononkeypress_global() {

                var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;

                if (key1 == 13) {

                    var button = document.getElementById("<%=btnSearch.ClientID %>");
                    button.click();
                }
            }
            function ClickButton(source, eventArgs) {
                var btn = document.getElementById("<%=btnCheckUnit.ClientID %>");
                btn.click();
            }
        </script>
    </form>
</body>
</html>

