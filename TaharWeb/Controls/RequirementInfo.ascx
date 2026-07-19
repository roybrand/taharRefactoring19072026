<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequirementInfo.ascx.cs" Inherits="Controls_RequirementInfo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="PaymentPanel.ascx" tagname="PaymentPanel" tagprefix="uc1" %>
<%@ Register src="ClinicsSeferNet.ascx" tagname="ClinicsSeferNet" tagprefix="uc2" %>
<%@ Register src="VasarDeletedData.ascx" tagname="VasarDeletedData" tagprefix="uc11" %>

<asp:UpdatePanel runat=server ID=pnlRequirementData>

    <ContentTemplate>

        <table style="width: 880px; margin-top: 0px" border="0" cellpadding="0" cellspacing="0" dir="ltr">

            <tr>
                <td align="left" valign="top">
                    <table cellpadding="0" cellspacing="0" style="width: 870px" dir="rtl">
                        <tr>
                            <td valign="top">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td align="right" class="MapGrandfather" style="width: 27%">
                                            <asp:Label ID="lblGeneralInfo" runat="server">כללי</asp:Label></td>
                                        <td style="width: 1%"></td>
                                        <td align="right" style="width: 72%" class="MapGrandfather">
                                            <asp:Label ID="lblAdditionalInfo" runat="server">מידע נוסף</asp:Label></td>
                                        <%--  <td style="width:1%"></td>
                                <td style="width:15%" align=right  class=MapGrandfather><asp:Label ID=lblIndications runat=server>אידניקציות</asp:Label></td>--%>
                                    </tr>
                                    <tr style="height: 130px;">
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%" border="0">
                                                <tr style="height: 22px">
                                                    <td align="right" style="width: 40%">
                                                        <asp:Label ID="lblRequirementNumber" runat="server"
                                                            CssClass="MapFather">מס' דרישה</asp:Label></td>
                                                    <td align="right">
                                                        <asp:Label ID="inpRequirementNumber" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr style="height: 21px">
                                                    <td align="right">
                                                        <asp:Label ID="lblRequirementStatus" runat="server" CssClass="MapFather">סטטוס</asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="inpRequirementStatusCode" runat="server" CssClass="MapFather" Style="display: none"></asp:Label><!--br /-->
                                                        <asp:Label ID="inpRequirementStatus" runat="server" CssClass="MapFather"></asp:Label><!--br /-->
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="lblStatusDate" runat="server" CssClass="MapFather" Style="display: none">ת. סטטוס</asp:Label>
                                                        <asp:Label ID="inpStatusDate" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr style="height: 21px">
                                                    <td align="right">
                                                        <asp:Label ID="lblTyperName" runat="server" CssClass="MapFather">שם מקליד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:Label ID="inpTyperName" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>

                                                    <td align="right">
                                                        <asp:Label ID="lblTypingDate" runat="server" CssClass="MapFather" Style="display: none">ת. הזנה</asp:Label>
                                                        <!--/td>
                                            <td align=right -->
                                                        <asp:Label ID="inpTypingDate" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>

                                                    <!--/tr>
                                          <tr style="height:21px"-->


                                                </tr>
                                                <tr style="height: 21px">
                                                    <td align="right">
                                                        <asp:Label ID="lblInnerStatus" runat="server" CssClass="MapFather">סט' פנימי</asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="inpInnerStatus" runat="server" CssClass="MapFather"></asp:Label>
                                                        <asp:Label ID="inpInnerStatusCode" runat="server" CssClass="MapFather" Visible="false" Style="display: none"></asp:Label>
                                                    </td>
                                                    <!--/tr-->
                                                    <!--tr style="height:21px"-->
                                                    <td align="right">
                                                        <asp:Label ID="lblInnerStatusDate" runat="server" CssClass="MapFather" Style="display: none">ת. סטטוס פנימי</asp:Label>
                                                        <!--/td-->
                                                        <!--td align=right -->
                                                        <asp:Label ID="inpInnerStatusDate" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr style="height: 20px">
                                                    <td align="right">
                                                        <asp:Label ID="lblDeleteReasonDesc" runat="server" CssClass="MapFather" Visible="false">סיבת ביטול</asp:Label>
                                                        <asp:Label ID="inpDeleteReasonCode" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="inpDeleteReasonDesc" runat="server" CssClass="MapFather"></asp:Label>
                                                    </td>
                                                </tr>
                                                <div id="UnitProperties" runat="server">
                                                    <tr>
                                                        <td colspan="3" align="right">
                                                            <asp:Label ID="lblRequesterSimuhin" runat="server" CssClass="MapFather" Style="display: none">אסמכתא</asp:Label>
                                                            <asp:Label ID="inpRequesterSimuhin" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="inpUnitMosadName" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="inpAdministrationDesc" runat="server" CssClass="MapFather" Style="display: none">מינהלת</asp:Label>
                                                            <asp:Label ID="lblOldSimul" runat="server" CssClass="MapFather" Style="display: none">קוד ישן</asp:Label>
                                                            <asp:Label ID="inpOldSimul" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="inpDoctorLicenseNo" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="inpDoctorDetails" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="inpProfessionDesc" runat="server" CssClass="MapFather" Style="display: none"></asp:Label>
                                                            <asp:Label ID="lblUnitDetails" runat="server" CssClass="MapFather" Style="display: inline"></asp:Label>
                                                        </td>
                                                    </tr>

                                                </div>




                                            </table>
                                        </td>
                                        <td></td>
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%">
                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr>

                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblSystemType" runat="server" CssClass="MapFather">סוג מערכת</asp:Label></td>
                                                                <td align="right" style="width: 20%">
                                                                    <asp:DropDownList ID="inpSystemType" runat="server" Width="100%"
                                                                        CssClass="InputTextClass" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="inpSystemType_SelectedIndexChanged" TabIndex="1">
                                                                    </asp:DropDownList></td>
                                                                <td align="left" style="width: 10%; padding-left: 5px">
                                                                    <asp:Label ID="lblFileType" runat="server" CssClass="MapFather">סוג תיק</asp:Label></td>
                                                                <td align="left" dir="rtl" style="width: 20%">
                                                                    <asp:DropDownList ID="inpFileType"
                                                                        runat="server" Width="100%"
                                                                        CssClass="InputTextClass" TabIndex="2" AutoPostBack="true"
                                                                        OnSelectedIndexChanged="inpFileType_SelectedIndexChanged">
                                                                    </asp:DropDownList></td>
                                                                <td align="left" style="padding-left: 5px">
                                                                    <asp:Label ID="lblRequestedFileType" runat="server" CssClass="MapFatherRed">תיק מבוקש</asp:Label></td>
                                                                <td align="right" dir="rtl" style="width: 20%;">
                                                                    <asp:DropDownList ID="inpRequestedFileType"
                                                                        runat="server" Width="100%"
                                                                        CssClass="InputTextClass" TabIndex="4" AutoPostBack="false" Visible="false" DataTextField="FileTypeDesc" DataValueField="FileType">
                                                                    </asp:DropDownList>
                                                                    <div id="divRequestedFileTypes" runat="server" style="display: inline">


                                                                        <span style="">
                                                                            <asp:DropDownExtender ID="sltRequestedFileType" runat="server" TargetControlID="inpRequestedFileTypeText"
                                                                                DropDownControlID="pnlFileChoice">
                                                                            </asp:DropDownExtender>
                                                                        </span>
                                                                        <asp:TextBox ID="inpRequestedFileTypeText" runat="server" Text="נבחרו 2 סוגים" ReadOnly="true" Width="97%" CssClass="InputTextClass" TabIndex="3">  </asp:TextBox>
                                                                        <asp:Panel ID="pnlFileChoice" runat="server" Width="220px" ScrollBars="Auto" Height="400px" CssClass="messageBoxInside" Style="border: 1px solid darkgreen">
                                                                            <asp:CheckBoxList ID="chkRequestedFileType" runat="server" Width="200px" CssClass="MapFather">
                                                                            </asp:CheckBoxList>
                                                                        </asp:Panel>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr>
                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblUnitCode" runat="server" Style="display: none">יחידה קוד</asp:Label>
                                                                    <asp:Label ID="lblUnit" runat="server" CssClass="MapFather">יחידה</asp:Label></td>
                                                                <td align="right" style="width: 50%; padding-right: 3px" colspan="3">
                                                                    <asp:TextBox ID="inpUnitCode" runat="server" Style="display: none"></asp:TextBox>
                                                                    <asp:TextBox ID="inpUnitMail" runat="server" Style="display: none"></asp:TextBox>
                                                                    <asp:TextBox ID="inpUnitFaxMail" runat="server" Style="display: none"></asp:TextBox>
                                                                    <asp:TextBox ID="inpUnit" runat="server" Width="100%" CssClass="InputTextClass"
                                                                        TabIndex="4" AutoPostBack="false" OnTextChanged="inpUnit_TextChanged"></asp:TextBox>

                                                                    <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server"
                                                                        ServicePath="~/Services/ClinicsAutoComplite.asmx"
                                                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpUnit" UseContextKey="True"
                                                                        MinimumPrefixLength="3" CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                                        CompletionListCssClass="completionListElement"
                                                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButton">
                                                                    </asp:AutoCompleteExtender>

                                                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor="White" />
                                                                </td>
                                                                <td align="right" colspan="2" style="padding-right: 15px" valign="top">
                                                                    <table id="tblMahozotForExSupplier" runat="server" width="100%" cellpadding="0" cellspacing="0">
                                                                        <tr>
                                                                            <td align="right">
                                                                                <asp:Label ID="lblMahozotForExSupplier" runat="server" CssClass="MapFatherRed">בחר מחוז</asp:Label></td>
                                                                            <td align="right" style="width: 70%">
                                                                                <asp:DropDownList ID="inpMahozotForExSupplier" runat="server" CssClass="InputTextClass"
                                                                                    Width="100%" TabIndex="6" OnSelectedIndexChanged="inpMahozotForExSupplier_SelectedIndexChanged" AutoPostBack="true">
                                                                                </asp:DropDownList></td>

                                                                        </tr>
                                                                    </table>
                                                                    <asp:HyperLink ID="lnkClinics" NavigateUrl="javascript:void(0)" onclick="javascript:viewClinics()" Text="הצג מרפאות לרופא לשם החלפה" CssClass="lnkNewsHead" runat="server"></asp:HyperLink></td>
                                                            </tr>

                                                        </table>
                                                </tr>


                                                <%--     <tr>
                                         <td align=right style="width:22%">
                                         <asp:Label ID=lblDoctorCode runat=server style="display:none">רופא קוד</asp:Label>
                                         <asp:Label ID=lblDoctor runat=server CssClass="MapFather">רופא</asp:Label></td>
                                            <td align=right >
                                            <asp:TextBox ID=inpDoctorCode runat=server style="display:none" ></asp:TextBox>
                                            <asp:TextBox ID=inpDoctor runat=server Width="97%" CssClass=InputTextClass 
                                                    TabIndex="2"></asp:TextBox>
                                            
                                                   <asp:AutoCompleteExtender ID="inpDoctorAutoExtender" runat="server" 
                                            ServicePath="~/Services/DoctorsAutoComlete.asmx" 
                                        ServiceMethod="GetDoctorsSearch" TargetControlID="inpDoctor"  UseContextKey="false" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel1">
                                        
                            </asp:AutoCompleteExtender>
                            <asp:Panel ID="autocompleteDropDownPanel1" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White/>
                                            </td>
                                           
                                        </tr>--%>


                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="1" cellspacing="0" width="100%" border="0">
                                                            <tr>
                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblSugMirpaaMikumFileGroup" runat="server" CssClass="MapFather">סוג מערכת לתיעוד</asp:Label>
                                                                </td>
                                                                <td align="right" style="width: 20%">
                                                                    <asp:DropDownList ID="inpSugMirpaaMikumFileGroup" runat="server"
                                                                        Width="100%" CssClass="InputTextClass" TabIndex="5" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="inpSugMirpaaMikumFileGroup_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td align="left" style="width: 12%; padding-left: 5px">
                                                                    <asp:Label ID="lblIsOriginalFile" runat="server" CssClass="MapFather" Style="display: inline">תיק מקורי?</asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="inpIsOriginalFile" runat="server" CssClass="MapFather"
                                                                        Style="display: inline" OnCheckedChanged="inpIsOriginalFile_CheckedChanged"></asp:CheckBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblDeliveryTypes" runat="server" CssClass="MapFather">צורת הזמנה תיק</asp:Label></td>
                                                                <td align="right" style="width: 20%">
                                                                    <asp:DropDownList ID="inpDeliveryTypes" runat="server"
                                                                        Width="100%" CssClass="InputTextClass" TabIndex="5">
                                                                    </asp:DropDownList></td>
                                                                <td align="left" style="width: 10%; padding-left: 5px">
                                                                    <asp:Label ID="lblPrintOptions" runat="server" CssClass="MapFather">הופק ל</asp:Label></td>
                                                                <td align="left" dir="rtl" style="width: 20%">
                                                                    <asp:DropDownList ID="inpPrintOptions" runat="server" CssClass="InputTextClass"
                                                                        Width="100%" TabIndex="6">
                                                                    </asp:DropDownList></td>
                                                                <td align="left" style="padding-left: 5px">
                                                                    <asp:Label ID="lblCopier" runat="server" CssClass="MapFather">מי צילם</asp:Label></td>
                                                                <td align="left" dir="rtl" style="width: 20%">
                                                                    <asp:DropDownList ID="inpCopier" runat="server" CssClass="InputTextClass"
                                                                        Width="100%" TabIndex="7">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="0" cellspacing="0" width="100%">
                                                            <tr>
                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblFileFromDate" runat="server"
                                                                        CssClass="MapFather">מתאריך</asp:Label></td>
                                                                <td align="right" style="width: 20%">
                                                                    <asp:CalendarExtender ID="dateFileFromDate" runat="server"
                                                                        TargetControlID="inpFileFromDate" Format="dd/MM/yyyy" PopupButtonID="btnFileFromDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                                    </asp:CalendarExtender>
                                                                    <asp:TextBox ID="inpFileFromDate" runat="server" CssClass="InputTextClass" AutoPostBack="true"
                                                                        Width="75%" onchange="ValidateDate(this)" TabIndex="8" OnTextChanged="inpFileFromDate_TextChanged"></asp:TextBox>
                                                                    <asp:ImageButton ID="btnFileFromDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
                                                                </td>
                                                                <td align="left" style="width: 10%; padding-left: 5px">
                                                                    <asp:Label ID="lblFileToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label></td>
                                                                <td align="left" style="width: 20%">
                                                                    <asp:CalendarExtender ID="dateFileToDate" runat="server"
                                                                        TargetControlID="inpFileToDate" Format="dd/MM/yyyy" PopupButtonID="btnFileToDate" PopupPosition="BottomLeft" OnClientShowing="showDate">
                                                                    </asp:CalendarExtender>
                                                                    <asp:TextBox ID="inpFileToDate" runat="server" CssClass="InputTextClass"
                                                                        Width="75%" onchange="ValidateDate(this)" TabIndex="9"></asp:TextBox>
                                                                    <asp:ImageButton ID="btnFileToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
                                                                </td>
                                                                <td align="left" style="padding-left: 5px">
                                                                    <asp:Label ID="lblContactPerson" runat="server"
                                                                        CssClass="MapFather">איש קשר</asp:Label></td>
                                                                <td align="left" style="width: 20%">
                                                                    <asp:TextBox ID="inpContactPerson" runat="server" Width="97%" CssClass="InputTextClass" TabIndex="10"></asp:TextBox></td>

                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr>

                                                                <td align="right" style="width: 17%">
                                                                    <asp:Label ID="lblTarifim" runat="server" CssClass="MapFather">תעריף</asp:Label></td>
                                                                <td align="right" style="width: 30%;">
                                                                    <asp:DropDownList ID="inpTarifim"
                                                                        runat="server" Width="100%"
                                                                        CssClass="InputTextClass" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="inpTarifim_SelectedIndexChanged" TabIndex="11">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td align="left" style="width: 13%; padding-left: 5px">
                                                                    <asp:Label ID="lblPageQty" runat="server" CssClass="MapFather">מס&#39; דפים</asp:Label>
                                                                    <asp:Label ID="lblDiskQty" runat="server" CssClass="MapFather">מס&#39; דיסקים</asp:Label>
                                                                </td>
                                                                <td align="left" style="width: 7%">
                                                                    <asp:TextBox ID="inpPageQty" runat="server"
                                                                        CssClass="InputTextClass" Width="94%" AutoPostBack="True"
                                                                        OnTextChanged="inpPageQty_TextChanged" TabIndex="12"></asp:TextBox>
                                                                    <asp:TextBox ID="inpDiskQty" runat="server"
                                                                        CssClass="InputTextClass" Width="94%" AutoPostBack="True"
                                                                        TabIndex="12" OnTextChanged="inpDiskQty_TextChanged"></asp:TextBox>
                                                                </td>
                                                                <td align="left" style="padding-left: 5px">
                                                                    <asp:Label ID="lblUrgency" runat="server" CssClass="MapFather">דחיפות</asp:Label></td>
                                                                <td align="left" dir="rtl" style="width: 20%">
                                                                    <asp:DropDownList ID="inpUrgency"
                                                                        runat="server" Width="100%"
                                                                        CssClass="InputTextClass" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="inpUrgency_SelectedIndexChanged" TabIndex="13">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                        </table>

                                                    </td>

                                                </tr>

                                                <tr>
                                                    <td align="right">
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr>

                                                                <td align="right" style="width: 17%; padding-left: 5px">
                                                                    <asp:Label ID="lblReceivingDate" runat="server" CssClass="MapFather">ת. הגעה</asp:Label>
                                                                </td>
                                                                <td align="right" style="width: 20%">
                                                                    <asp:TextBox ID="inpReceivingDate" runat="server" AutoPostBack="True"
                                                                        CssClass="InputTextClass" OnTextChanged="inpReceivingDate_TextChanged"
                                                                        TabIndex="14" Width="75%">
                                                                    </asp:TextBox>
                                                                    <asp:CalendarExtender ID="dateReceivingDate" runat="server" Format="dd/MM/yyyy"
                                                                        OnClientShowing="showDate" TargetControlID="inpReceivingDate" PopupButtonID="btnClinicReceiveDate" PopupPosition="BottomLeft">
                                                                    </asp:CalendarExtender>
                                                                    <asp:ImageButton ID="btnClinicReceiveDate" ImageUrl="~/SitePics/Calendar.png" runat="server" />
                                                                    <asp:TextBox ID="inpClinicReceiveDate" runat="server" Style="display: none"></asp:TextBox>
                                                                </td>
                                                                <td align="left" style="width: 23%; padding-left: 5px">
                                                                    <asp:Label ID="lblDaysQtyToReceive" runat="server" CssClass="MapFather">מס&#39; ימי הגעה</asp:Label></td>
                                                                <td align="right" dir="rtl" style="width: 7%">
                                                                    <asp:TextBox ID="inpDaysQtyToReceive" runat="server" CssClass="InputTextClass"
                                                                        TabIndex="30" Width="94%"></asp:TextBox>
                                                                </td>
                                                                <td align="left" style="padding-left: 5px">
                                                                    <asp:Label ID="lblPaymentCost" runat="server" CssClass="MapFather">תעריף</asp:Label>
                                                                </td>
                                                                <td align="right" style="width: 20%; font-size: 16px" class="MapFather">
                                                                    <asp:Label ID="inpPaymentCost" runat="server"></asp:Label>
                                                                    ש"ח
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <!--td colspan=3 align=right>
                                            <table cellpadding=0 cellspacing=0 width="100%" border=0>
                                                <tr-->

                                                                <td align="right">
                                                                    <asp:Label ID="lblChangeInnerStatus" runat="server" CssClass="MapFather">שנה מצב תיק</asp:Label></td>
                                                                <td align="right">
                                                                    <asp:DropDownList ID="inpChangeInnerStatus" runat="server" Width="100%"
                                                                        CssClass="InputTextClass"
                                                                        TabIndex="15" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="inpChangeInnerStatus_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <!--td></td-->
                                                                <!--/tr>
                                           </table>
                                           </td-->
                                                                <td align="left" style="padding-left: 5px" colspan="3">
                                                                    <asp:Label ID="lblServices" runat="server" CssClass="MapFather">עלות שירותים נלווים</asp:Label>
                                                                </td>
                                                                <td align="right" style="width: 20%; font-size: 16px" class="MapFather">
                                                                    <asp:LinkButton ID="lnkServices" runat="server" Text="0.0" Enabled="false" CssClass="lnkNewsHead" Font-Size="14px"
                                                                        OnClick="lnkServices_Click"></asp:LinkButton>
                                                                    <asp:Label Text="ש''ח" runat="server" CssClass="MapFather" ID="lblServiceCurrency" />
                                                                </td>

                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td>

                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%" id="tblAttachPDF" runat="server">
                                                            <tr>
                                                                <td align="right" style="width: 102px">
                                                                    <asp:Label ID="lblAddPDFFile" runat="server" CssClass="MapFather">צרף מידע רפואי</asp:Label></td>
                                                                <td style="width: 183px" dir="rtl" align="right">
                                                                    <asp:FileUpload ID="uldAttachment" runat="server" Width="183px" ToolTip="צירוף קובץ PDF עבור תיק רפואי המבוקש" />

                                                                </td>

                                                                <td style="width: 30px;" dir="rtl" align="center">
                                                                    <asp:ImageButton ID="btnAddAttachment" runat="server"
                                                                        ImageUrl="~/SitePics/SearchArrow.gif"
                                                                        Style="cursor: hand;" OnClick="btnAddAttachment_Click" ToolTip="צרף קובץ" OnClientClick="return CheckSave()" /></td>
                                                                <td dir="rtl" align="right">&nbsp;
                                                                    <asp:RegularExpressionValidator ID="rexAttach" runat="server" ControlToValidate="uldAttachment" ErrorMessage="מותר לצרף קבצי PDF בלבד"
                                                                        ValidationExpression="(.*\.([Pp][Dd][Ff])|$)" CssClass="MapFatherRed"></asp:RegularExpressionValidator></td>

                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                            <tr>


                                                                <td align="left">
                                                                    <asp:HyperLink ID="lnkChangeTaarifCost" NavigateUrl="javascript:void(0)" onclick="javascript:viewTaarifs()" Text="היסטוריה תעריפים" CssClass="lnkNewsHead" runat="server"></asp:HyperLink>
                                                                </td>
                                                                <td align="left" id="tblServices" runat="server">
                                                                    <asp:CheckBox ID="chkIsDemografyLetterForServices" runat="server"
                                                                        Text="כולל מכתב דמוגרפיה" AutoPostBack="true" CssClass="lnkNewsHeadNoLine"
                                                                        OnCheckedChanged="chkIsDemografyLetterForServices_CheckedChanged"
                                                                        TextAlign="Left" /></td>
                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>


                                            </table>
                                        </td>
                                        <%--<td ></td>
                                <td  valign=top class=tdpanelClass style="width:15%">
                               <table width=100% id=tblIndications runat=server>
                                        
                                        <tr style="height:19px">
                                         <td align=right ><asp:Label ID=lblDebt runat=server CssClass="MapFather">חוב</asp:Label></td>
                                            <td align=right >
                                                <asp:Label ID="inpDebt" runat="server" CssClass="MapFather"></asp:Label>
                                            </td>
                                           
                                        </tr>
                                        
                                        <tr>
                                            <td colspan=2 style="border-top: 2px solid #C0C0C0;font-size:3px"></td>
                                        </tr>
                                          <tr style="height:17px">
                                         <td align=right ><asp:Label ID=lblSendFromUnitDate runat=server 
                                                 CssClass="MapFather">ת. שליחת בקשה מיחידה</asp:Label></td>
                                            <td align=right >
                                                <asp:Label ID="inpSendFromUnitDate" runat="server" CssClass="MapFather"></asp:Label>
                                              </td>
                                           
                                        </tr>
                                         <tr style="height:20px">
                                         <td align=right ><asp:Label ID=lblPaymentRequestDate runat=server 
                                                 CssClass="MapFather">ת. דרישת תשלום</asp:Label></td>
                                            <td align=right >
                                                <asp:Label ID="inpPaymentRequestDate" runat="server" CssClass="MapFather"></asp:Label>
                                             </td>
                                           
                                        </tr>
                                        
                                         
                                    </table>
                                    
                                </td>--%>
                                    </tr>
                                    <tr>
                                        <td colspan="3" style="font-size: 5px"></td>
                                    </tr>
                                    <tr>
                                        <td class="tdpanelClass" valign="top" align="right">
                                            <table width="100%" border="0">
                                                <tr>
                                                    <td align="right" valign="top">
                                                        <asp:Label ID="lblLetterHistory" runat="server" CssClass="MapFather">מכתבים שנשלחו</asp:Label></td>
                                                    <td align="right">
                                                                <asp:HyperLink runat="server" ID="lnkLetterHistory" NavigateUrl="../MainSite/LettersForRequest.aspx" CssClass="lnkNewsHead" Text="הצג מכתבים" Width="45px" onclick="return GB_showCenter('מכתבים', this.href,250,350)"></asp:HyperLink>
                                                        <asp:Label ID="lblNoLetterHistory" runat="server"  Text="אין מכתבים" CssClass="MapFather"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" valign="top">
                                                        <asp:Label ID="Label1" runat="server" CssClass="MapFather">צרופות</asp:Label></td>
                                                    <td align="right">
                                                        <asp:LinkButton ID="lnkAttachments"
                                                            runat="server"
                                                            CssClass="lnkNewsHead"
                                                            Text="הצג"                                                                                                                      
                                                            >
                                                        </asp:LinkButton>
                                                        <asp:Button ID="btnCancelAttach"
                                                            runat="server"
                                                            CssClass="btnCancelAttach"
                                                            onclick="cancelPdfAssignment"
                                                            OnClientClick="showGlobalLoading('מבטל שיוך...');" 
                                                            Text="בטל שיוך">
                                                        </asp:Button>

                                                        <asp:Label ID="lblNoAttachments" runat="server"
                                                            Text="אין צרופות"
                                                            CssClass="MapFather"
                                                           
                                                            >
                                                        </asp:Label>
                                                    </td>
                                                </tr>
                                                <tr ID="rowForPageCount" runat="server">
                                                    <td align="right" valign="top">
                                                        <asp:Label ID="lblForPageCount" runat="server" CssClass="MapFather">מס' עמודים בצרופה</asp:Label></td>
                                                    <td align="right">


                                                        <asp:Label ID="lblPageCount" runat="server"
                                                            Text=""
                                                            CssClass="MapFather">
                                                        </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>

                                        <td></td>
                                        <td align="right" valign="top" dir="rtl" class="tdpanelClass" style="height: 60px">
                                            <table width="100%" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td align="right" class="MapFather" valign="top" style="height: 18px; width: 98px">
                                                        <asp:Label ID="lblComments" runat="server">הערות</asp:Label></td>
                                                    <td>
                                                        <asp:TextBox ID="inpComments" runat="server" CssClass="InputTextClass"
                                                            Width="99%" TextMode="MultiLine" Height="16px" TabIndex="16"></asp:TextBox></td>
                                                </tr>

                                                <tr>
                                                    <td align="right" class="MapFather" valign="top" style="height: 18px">
                                                        <asp:Label ID="lblCommentToUnit" runat="server">הערה ליחידה</asp:Label></td>
                                                    <td>
                                                        <asp:TextBox ID="inpCommentToUnit" runat="server" CssClass="InputTextClass"
                                                            Width="99%" TextMode="MultiLine" Height="16px" TabIndex="17"></asp:TextBox></td>
                                                </tr>

                                                <tr>
                                                    <td align="right" class="MapFather" valign="top" style="height: 18px">
                                                        <asp:Label ID="lblCommentToRequester" runat="server">הערה למבקש</asp:Label></td>
                                                    <td>
                                                        <asp:TextBox ID="inpCommentToRequester" runat="server" CssClass="InputTextClass"
                                                            Width="99%" TextMode="MultiLine" Height="16px" TabIndex="18"></asp:TextBox></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <%-- <td align=right class=MapGrandfather style="width:199px" valign=bottom><asp:Label ID=lblPayments runat=server>תעריפים</asp:Label></td>
                                        <td style="width:10px"></td>--%>
                                        <td colspan="3" align="right" class="MapGrandfather" style="height: 20px"
                                            valign="bottom">
                                            <asp:Label ID="lblPaymentHeader" runat="server">תשלומים</asp:Label>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdpanelClass" valign="top" style="height: 70px" colspan="3">
                                            <div id="divPayments" runat="server" style="display: none">
                                                <uc1:PaymentPanel ID="PaymentPanel" runat="server" />
                                            </div>
                                            <div id="divNewRequirement" runat="server" style="display: none"></div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td align="right" class="MapGrandfather"></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <asp:Label ID="inpRequesterCode" runat="server" Style="display: none"></asp:Label>
        <div class="messageBox" id="divMessage" runat="server" style="position: absolute; top: 50%; left: 45%; display: none" onclick="this.style.display='none'">
            <div class="VEShadow"></div>
            <div class="messageBoxInside">
                <br />
                <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
            </div>
        </div>
        <div class="messageBoxNoHeight" id="divTaarifs" style="position: absolute; width: 330px; display: none; top: 40%; left: 25%;" runat="server">
            <div class="VEShadowNoHeight" style="width: 330px" id="divTaarifsShadow" runat="server"></div>
            <div class="messageBoxInsideNoHeight">
                <br />
                <asp:GridView ID="grdTaarifs" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="TotalCost"
                    Height="20px" HorizontalAlign="Center" AutoGenerateColumns="False" Width="300px">

                    <HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
                    <Columns>
                        <asp:BoundField DataField="TotalCost" HeaderText="עלות">
                            <HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Right"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField DataField="ValidSince" HeaderText="תקף מתאריך"
                            ReadOnly="true" DataFormatString="{0:HH:mm dd/MM/yyyy}">
                            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="120px" />
                        </asp:BoundField>


                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnChangeTaarif" runat="server" Text="החלף עלות" CssClass="lnkNewsHead" OnClick="btnChangeTaarif_Click"></asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle ForeColor="White" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>



                    </Columns>
                    <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
                    <AlternatingRowStyle BackColor="#d1dbf3" />
                </asp:GridView>
                <br />
            </div>
        </div>
        <div class="messageBoxNoHeight" id="divClinics" style="position: absolute; width: 770px; display: none; top: 25%; left: 10%;" runat="server">
            <div class="VEShadowNoHeight" style="width: 770px" id="divClinicsShadow" runat="server"></div>
            <div class="messageBoxInsideNoHeight">
                <br />
                <uc2:ClinicsSeferNet ID="ClinicsSeferNetList" runat="server" />
                <br />
            </div>
        </div>
        <asp:Button ID="btnRefresh" runat="server" OnClick="btnRefresh_Click" Style="display: none;" />
        <asp:Button ID="btnCheckUnit" runat="server" Style="display: none;" OnClick="btnCheckUnit_Click" />


        <asp:HyperLink ID="lnkSubRequirementProps" runat="server"></asp:HyperLink>
        <asp:ModalPopupExtender ID="ModalPopupProps" runat="server"
            Drag="true"
            TargetControlID="lnkSubRequirementProps"
            PopupControlID="pnlSubRequirementProps"
            BackgroundCssClass="modalBackground"
            PopupDragHandleControlID="pnlSubRequirementProps">
        </asp:ModalPopupExtender>
        <asp:Panel ID="pnlSubRequirementProps" runat="server" CssClass="PopUp" Width="370px" Height="300px">

            <table width="350px" style="padding: 10px; text-align: right">
                <tr>
                    <td colspan="2">
                        <asp:Label ID="lblServiceName" runat="server" CssClass="MapFather">שירותים נלווים לדרישה</asp:Label>
                    </td>
                </tr>

                <tr>

                    <td align="right" dir="rtl" colspan="2" align="center">
                        <asp:GridView ID="grdServices" runat="server" CssClass="MapFather"
                            AllowPaging="false" PageSize="15"
                            Height="20px" HorizontalAlign="Center" AutoGenerateColumns="False" Width="95%"
                            AllowSorting="True" DataKeyNames="ServiceCode,isChecked,ServiceRowID,ServiceCost">
                            <SelectedRowStyle BackColor="LightBlue"></SelectedRowStyle>
                            <HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <span style="color: White">בחר</span>
                                        <br />
                                        <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True" OnCheckedChanged="chkisAllChecked_CheckedChanged" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True" OnCheckedChanged="chkisChecked_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ServiceName" HeaderText="שם שירות">
                                    <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                    <ItemStyle HorizontalAlign="Right" Width="220px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ServiceCost" HeaderText="עלות" DataFormatString="{0:N2}">
                                    <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
                                    <ItemStyle HorizontalAlign="Right" Width="100px" />
                                </asp:BoundField>




                            </Columns>
                            <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
                            <AlternatingRowStyle BackColor="#d1dbf3" />

                        </asp:GridView>
                    </td>

                </tr>
                <tr dir="rtl">
                    <td align="left" style="padding-left: 5px">
                        <asp:Label ID="lblTotalCostGrid" runat="server" CssClass="MapFather">סך עלות:</asp:Label>
                    </td>

                    <td align="right" style="width: 30%; font-size: 16px" class="MapFather">
                        <asp:Label ID="inpTotalCostGrid" runat="server" CssClass="MapFather">0.00</asp:Label>
                        ש"ח
                    </td>

                </tr>
                <tr>
                    <td colspan="2" style="height: 35px" valign="bottom" align="center">
                        <asp:Button ID="btnExit" runat="server" CssClass="btnClassRed"
                            OnClick="btnServiceExit_Click" Text="יציאה" Width="120px" />
                    </td>
                </tr>
            </table>

        </asp:Panel>

        <!-- vasar Delete panel-->
        <asp:HyperLink ID="lnkModalVasarDelete" runat="server" Style="display: none"></asp:HyperLink>
        <asp:ModalPopupExtender ID="mpeVasarDelete" runat="server"
            BehaviorID="modelPopupExtenderVasarDelete"
            TargetControlID="lnkModalVasarDelete"
            PopupControlID="popUpPanelVasarDelete"
            CancelControlID="btnCancelVasarDelete"
            BackgroundCssClass="modalBackground">
        </asp:ModalPopupExtender>
        <asp:Panel ID="popUpPanelVasarDelete" runat="server" CssClass="PopUp" Style="width: 830px; height: 390px; display: none">
            <asp:Button ID="btnCancelVasarDelete" runat="server" Style="display: none" />

            <uc11:VasarDeletedData ID="ctrVasarDeletedData" runat="server" />

        </asp:Panel>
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

        <script>

            function viewClinics() {

                var divL = document.getElementById("<%=divClinics.ClientID %>");
                var divShadow = document.getElementById("<%=divClinicsShadow.ClientID %>");
                if (divL.style.display == 'none') {
                    divL.style.display = 'inline';
                    divShadow.style.height = divL.clientHeight;

                }
                else
                    divL.style.display = 'none';
            }

            function viewTaarifs() {
                var divL = document.getElementById("<%=divTaarifs.ClientID %>");
                var divShadow = document.getElementById("<%=divTaarifsShadow.ClientID %>");
                if (divL.style.display == 'none') {
                    divL.style.display = 'inline';
                    divShadow.style.height = divL.clientHeight;

                }
                else
                    divL.style.display = 'none';
            }
//          var pos = document.getElementById("<%=inpComments.ClientID %>");
            //          divL.style.left = getPositionLeft(pos) + 100;
            //          divL.style.top = getPositionTop(pos) - 30;
        </script>
        <script>
            function UpdateparentStatus() {

                var Value = document.getElementById("<%= inpChangeInnerStatus.ClientID%>").value;
                UpdateStatus(Value);
            }
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
                return box.style.display == 'none';

            }
            function ValidateNumber(number) {

                var number = document.getElementById(number.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Number(number, box, message);
            }
            function ValidateDecimal(number) {
                var number = document.getElementById(number.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Decimal(number, box, message);
            }

        </script>
        <script>
            function Refresh() {
                var btn = document.getElementById("<%=btnRefresh.ClientID %>");
                btn.click();
            }

            function BuildUNitProps() {

                var btn = document.getElementById("<%=btnCheckUnit.ClientID %>");
                btn.click();
            }
            function sltRequestedFileType_pageLoad() {
//               $find('<%=sltRequestedFileType.ClientID %>').unhover = doNothing;
//               $find('<%=sltRequestedFileType.ClientID %>')._dropWrapperHoverBehavior_onhover();

            }


            var DDE;
            function pageLoad() {
                DDE = $find('<%= sltRequestedFileType.ClientID %>');
                // DDE._dropWrapperHoverBehavior_onhover();
                if (DDE._dropDownControl) {
                    $common.removeHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
                }
                DDE._dropDownControl$delegates = {
                    click: Function.createDelegate(DDE, ShowMe),
                    contextmenu: Function.createDelegate(DDE, DDE._dropDownControl_oncontextmenu)
                }
                $addHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
            }

            function ShowMe() {
                DDE._wasClicked = true;
            }
            function doNothing() { }

            // Sys.Application.add_load(pageLoad);
            function ViewPanel(panelID) {

                alert(panelID);
                panelID.style.display = "inline";
                panelID.style.visible = "true";
            }
            function ClickButton(source, eventArgs) {
                var btn = document.getElementById("<%=btnCheckUnit.ClientID %>");
                btn.click();
            }
            function CheckSave() {

                var r = confirm("האם ברצונך לשייך דרישה לקובץ שצרפת ולסיים טיפול");
                return r;


            }
        </script>
        <script>
            function Refresh() {
                var btn = document.getElementById("<%=btnRefresh.ClientID %>");
                btn.click();
            }

            var DDE;
            function pageLoad() {
                DDE = $find('<%= sltRequestedFileType.ClientID %>');
                // DDE._dropWrapperHoverBehavior_onhover();
                if (DDE._dropDownControl) {
                    $common.removeHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
                }
                DDE._dropDownControl$delegates = {
                    click: Function.createDelegate(DDE, ShowMe),
                    contextmenu: Function.createDelegate(DDE, DDE._dropDownControl_oncontextmenu)
                }
                $addHandlers(DDE._dropDownControl, DDE._dropDownControl$delegates);
            }

            function ShowMe() {
                DDE._wasClicked = true;
            }
            function doNothing() { }

            Sys.Application.add_load(pageLoad);


            function ViewPanel(panelID) {

                alert(panelID);
                panelID.style.display = "inline";
                panelID.style.visible = "true";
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

        <script>
            function showGlobalLoading(message) {
                var overlay = document.getElementById("globalLoadingOverlay");
                var text = document.getElementById("globalLoadingText");

                if (text) {
                    text.innerText = message || "טוען...";
                }

                if (overlay) {
                    overlay.style.display = "flex";
                }
            }


            function hideGlobalLoading() {
                var overlay = document.getElementById("globalLoadingOverlay");

                if (overlay) {
                    overlay.style.display = "none";
                }
            }

        </script>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="inpFileFromDate" />
        <asp:PostBackTrigger ControlID="btnAddAttachment" />
    </Triggers>
</asp:UpdatePanel>

<div id="globalLoadingOverlay" style="display:none;">
    <div class="globalLoading-box">
        <div class="globalSpinner"></div>
        <div id="globalLoadingText" class="globalLoading-text">
            טוען...
        </div>
    </div>
</div>

