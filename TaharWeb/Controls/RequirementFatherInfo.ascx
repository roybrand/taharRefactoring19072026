<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequirementFatherInfo.ascx.cs" Inherits="Controls_RequirementFatherInfo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="PaymentPanel.ascx" tagname="PaymentPanel" tagprefix="uc1" %>
<%@ Register src="ClinicsSeferNet.ascx" tagname="ClinicsSeferNet" tagprefix="uc2" %>
<%@ Register src="PatientFileLocation.ascx" tagname="PatientFileLocation" tagprefix="uc3" %>
<%@ Register src="VasarDeletedData.ascx" tagname="VasarDeletedData" tagprefix="uc11" %>

<asp:UpdatePanel runat=server ID=pnlGeneralData >
    <ContentTemplate>
     <style type="text/css">
        .WrapperDiv
         {
            width:870px;height:180px;border-bottom:solid 2px  #5078B3;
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
    <table style="width:890px;margin-top:0px" border=0 cellpadding=0 cellspacing=0 dir=ltr  >
   
    <tr>
        <td align=left valign=top style="padding:10px">
            <table cellpadding=0 cellspacing=0 style="width:890px;" dir=rtl >
                <tr>
                    <td valign=top>
                        <asp:TabContainer ID="Accordion" runat="server" Width=890px ActiveTabIndex="0" 
                Height=370px Visible=true  ForeColor="#003399" 
                CssClass="ajax__tab_yuitabview-theme" TabIndex="10">
            <asp:TabPanel ID="accGeneralInfo" runat="server" HeaderText="מידע כללי" ><HeaderTemplate>
<asp:Label ID=lblaccGeneralInfo runat=server > כלליים</asp:Label>
</HeaderTemplate>
<ContentTemplate>
           
            <asp:UpdatePanel runat=server ID=pnlRequirementData><ContentTemplate>
                <table cellpadding=0 cellspacing=0 width=100%>
                    <tr>
                        <td align=right class=MapGrandfather style="width:27%">
                            <asp:Label ID=lblGeneralInfo runat=server>כללי</asp:Label>
                        </td>
                        <td style="width:1%"></td>
                        <td align=right style="width:72%" class=MapGrandfather>
                            <asp:Label ID=lblAdditionalInfo runat=server>מידע נוסף</asp:Label>
                        </td>
                    </tr><tr style="height:130px;">
                        <td class=tdpanelClass valign=top >
                            <table width=100%>
                                <tr style="height: 22px">
                                    <td align="right" style="width: 40%">
                                        <asp:Label ID="lblRequirementNumber" runat="server" CssClass="MapFather">מס' דרישה</asp:Label>
                                    </td>
                                    <td align=right>
                                        <asp:Label ID="inpRequirementNumber" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 21px">
                                    <td align=right>
                                        <asp:Label ID="lblRequirementStatus" runat="server" CssClass="MapFather">סטטוס</asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:Label ID="inpRequirementStatus" runat="server" CssClass="MapFather"></asp:Label>
                                        &#160;&#160;&#160;&#160;
                                        <asp:Label ID="lblStatusDate" runat="server" CssClass="MapFather">ת. סטטוס</asp:Label>
                                        <asp:Label ID="inpStatusDate" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 21px">
                                    <td align=right>
                                        <asp:Label ID="lblTypingDate" runat="server" CssClass="MapFather">ת. הזנה</asp:Label>
                                    </td><td align="right">
                                        <asp:Label ID="inpTypingDate" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 21px">
                                    <td align=right>
                                        <asp:Label ID="lblTyperName" runat="server" CssClass="MapFather">שם מקליד</asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:Label ID="inpTyperName" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 21px">
                                    <td align=right>
                                        <asp:Label ID="lblInnerStatus" runat="server" CssClass="MapFather">סט' פנימי</asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:Label ID="inpInnerStatus" runat="server" CssClass="MapFather"></asp:Label>
                                        <asp:Label ID="inpInnerStatusCode" runat="server" CssClass="MapFather" style="display: none" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 21px">
                                    <td align=right>
                                        <asp:Label ID="lblInnerStatusDate" runat="server" CssClass="MapFather">ת. סטטוס פנימי</asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:Label ID="inpInnerStatusDate" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height:20px">
                                    <td align=right>
                                        <asp:Label ID="lblDeleteReasonDesc" runat="server" CssClass="MapFather" Visible="false">סיבת ביטול</asp:Label>
                                        <asp:Label ID="inpDeleteReasonCode" runat="server" CssClass="MapFather" style="display:none"></asp:Label>
                                    </td>                                            
                                    <td align=right>
                                        <asp:Label ID="inpDeleteReasonDesc" runat="server" CssClass="MapFather"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="height: 20px">
                                    <td align=right >
                                    </td>
                                    <td align="right"><%--<asp:Label ID="inpMerukazOrderNumber" runat="server" CssClass="MapFather"></asp:Label>
                                        <asp:HyperLink ID="lnkViewMerukazLetter" runat="server" CssClass="lnkNewsHead"></asp:HyperLink>--%>
                                    </td>
                                </tr>
                                <tr style="height: 20px">
                                    <td align="right">
                                    </td>
                                    <td align="right">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td></td>
                        <td class=tdpanelClass valign=top>
                            <table width=100%>
                                <tr>
                                    <td align="right">
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="right" style="width: 17%">
                                                    <asp:Label ID="lblSystemType" runat="server" CssClass="MapFather">סוג מערכת</asp:Label>
                                                </td>
                                                <td align="right" style="width: 20%">
                                                    <asp:DropDownList ID="inpSystemType" runat="server" AutoPostBack="True" CssClass="InputTextClass" onselectedindexchanged="inpSystemType_SelectedIndexChanged" TabIndex="1" Width="100%"></asp:DropDownList>
                                                </td>
                                                <td align="left" style="width: 10%; padding-left: 5px">
                                                    <asp:Label ID="lblFileType" runat="server" CssClass="MapFather">סוג תיק</asp:Label>
                                                </td>
                                                <td align="left" dir="rtl" style="width: 20%">
                                                    <asp:DropDownList ID="inpFileType" runat="server" CssClass="InputTextClass" TabIndex="2" Width="100%"></asp:DropDownList>
                                                </td>
                                                <td align="left" style="padding-left: 5px"></td>
                                                <td align="right" dir="rtl" style="width: 20%;"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="right" style="width: 17%">
                                                    <asp:Label ID="lblUnitCode" runat="server" style="display: none">יחידה קוד</asp:Label>
                                                    <asp:Label ID="lblUnit" runat="server" CssClass="MapFather">יחידה</asp:Label>
                                                </td>
                                                <td align="right" style="width: 50%; padding-right: 3px">
                                                    <asp:TextBox ID="inpUnitCode" runat="server" style="display: none"></asp:TextBox>
                                                    <asp:TextBox ID="inpUnitMail" runat="server" style="display: none"></asp:TextBox>
                                                    <asp:TextBox ID="inpUnitFaxMail" runat="server" style="display: none"></asp:TextBox>
                                                    <asp:TextBox ID="inpUnit" runat="server" CssClass="InputTextClass" TabIndex="4" Width="100%"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server" 
                                                            CompletionListCssClass="completionListElement" CompletionListElementID="autocompleteDropDownPanel" 
                                                            CompletionListHighlightedItemCssClass="highlightedListItem" 
                                                            CompletionListItemCssClass="listItem" CompletionSetCount="1000" 
                                                            MinimumPrefixLength="3" ServiceMethod="GetClinicsSearch" 
                                                            ServicePath="~/Services/ClinicsAutoComplite.asmx" TargetControlID="inpUnit" 
                                                            UseContextKey="True">
                                                    </asp:AutoCompleteExtender>
                                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" BackColor="White" Height="300px" ScrollBars="Vertical" />
                                                </td>
                                                <td>&#160;</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align=right>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="right" style="width: 17%">
                                                    <asp:Label ID="lblDeliveryTypes" runat="server" CssClass="MapFather">צורת הזמנה תיק</asp:Label>
                                                </td>
                                                <td align="right" style="width: 20%">
                                                    <asp:DropDownList ID="inpDeliveryTypes" runat="server" CssClass="InputTextClass" TabIndex="5" Width="100%"></asp:DropDownList>
                                                </td>
                                                <td align="left" style="width: 10%; padding-left: 5px">
                                                    <asp:Label ID="lblPrintOptions" runat="server" CssClass="MapFather">הופק ל</asp:Label>
                                                </td>
                                                <td align="left" dir="rtl" style="width: 20%">
                                                    <asp:DropDownList ID="inpPrintOptions" runat="server" CssClass="InputTextClass" TabIndex="6" Width="100%">
                                                    </asp:DropDownList>
                                                </td>
                                                <td align="left" style="padding-left: 5px">
                                                    <asp:Label ID="lblCopier" runat="server" CssClass="MapFather">מי צילם</asp:Label>
                                                </td>
                                                <td align="left" dir="rtl" style="width: 20%">
                                                    <asp:DropDownList ID="inpCopier" runat="server" CssClass="InputTextClass" TabIndex="7" Width="100%"></asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align=right>
                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                            <tr>
                                                <td align="right" style="width: 17%">
                                                    <asp:Label ID="lblTarifim" runat="server" CssClass="MapFather">תעריף</asp:Label>
                                                </td>
                                                <td align="right" style="width: 30%;">
                                                    <asp:DropDownList ID="inpTarifim" runat="server" AutoPostBack="True" CssClass="InputTextClass" onselectedindexchanged="inpTarifim_SelectedIndexChanged" TabIndex="11" Width="100%"></asp:DropDownList>
                                                </td>
                                                <td align="left" 
                            style="width: 13%; padding-left: 5px"><asp:Label ID="lblPageQty" runat="server" 
                                CssClass="MapFather">מס' דפים</asp:Label></td><td align="left" 
                            style="width: 7%"><asp:TextBox ID="inpPageQty" runat="server" 
                                AutoPostBack="True" CssClass="InputTextClass" 
                                ontextchanged="inpPageQty_TextChanged" TabIndex="12" Width="94%"></asp:TextBox></td><td 
                            align="left" style="padding-left: 5px"><asp:Label ID="lblUrgency" 
                                runat="server" CssClass="MapFather">דחיפות</asp:Label></td><td 
                            align="left" dir="rtl" style="width: 20%"><asp:DropDownList ID="inpUrgency" 
                                runat="server" AutoPostBack="True" CssClass="InputTextClass" 
                                onselectedindexchanged="inpUrgency_SelectedIndexChanged" TabIndex="13" 
                                Width="100%"></asp:DropDownList></td></tr></table></td></tr><tr><td align=right><table 
                        border="0" cellpadding="0" cellspacing="0" width="100%"><tr><td align="right" 
                            style="width: 17%; padding-left: 5px"><asp:Label ID="lblReceivingDate" 
                            runat="server" CssClass="MapFather">ת. הגעה</asp:Label></td><td 
                            align="right" style="width: 20%"><asp:TextBox ID="inpReceivingDate" 
                                runat="server" AutoPostBack="True" CssClass="InputTextClass" 
                                ontextchanged="inpReceivingDate_TextChanged" TabIndex="14" Width="75%"></asp:TextBox><asp:CalendarExtender 
                                ID="dateReceivingDate" runat="server" Format="dd/MM/yyyy" 
                                OnClientShowing="showDate" PopupButtonID="btnClinicReceiveDate" 
                                PopupPosition="BottomLeft" TargetControlID="inpReceivingDate"></asp:CalendarExtender><asp:ImageButton 
                                ID="btnClinicReceiveDate" runat="server" ImageUrl="~/SitePics/Calendar.png" /><asp:TextBox 
                                ID="inpClinicReceiveDate" runat="server" style="display: none"></asp:TextBox></td><td 
                            align="left" style="width: 23%; padding-left: 5px"><asp:Label 
                                ID="lblDaysQtyToReceive" runat="server" CssClass="MapFather">מס' ימי הגעה</asp:Label></td><td 
                            align="right" dir="rtl" style="width: 7%"><asp:TextBox ID="inpDaysQtyToReceive" 
                                runat="server" CssClass="InputTextClass" TabIndex="30" Width="94%"></asp:TextBox></td><td 
                            align="left" style="padding-left: 5px"><asp:Label ID="lblPaymentCost" 
                                runat="server" CssClass="MapFather">תעריף</asp:Label></td><td 
                            align="right" class="MapFather" style="width: 20%; font-size: 16px"><asp:Label 
                                ID="inpPaymentCost" runat="server"></asp:Label>&#160;ש&quot;ח</td></tr></table></td></tr><tr ><td align=right><table 
                        border="0" cellpadding="0" cellspacing="0" width="100%"><tr><td align="right" 
                            style="width: 17%"><asp:Label ID="lblChangeInnerStatus" runat="server" 
                            CssClass="MapFather">שנה מצב תיק</asp:Label></td><td align="right" 
                            style="width: 50%"><asp:DropDownList ID="inpChangeInnerStatus" runat="server" 
                                CssClass="InputTextClass" TabIndex="15" Width="100%" AutoPostBack=true
                                onselectedindexchanged="inpChangeInnerStatus_SelectedIndexChanged"></asp:DropDownList></td><td 
                            align="left" style="padding-left: 5px" colspan="2"><asp:Label ID=lblServices runat=server CssClass="MapFather" >111עלות שירותים נלווים</asp:Label>&nbsp;
                                     <asp:LinkButton ID="lnkServices" runat="server" Text="0.0" Enabled=false CssClass="lnkNewsHead" Font-Size=14px
                                                            onclick="lnkServices_Click"></asp:LinkButton>
                                                        <asp:Label Text="ש''ח" runat="server" CssClass="MapFather" ID=lblServiceCurrency/>
                                                                                                                           </td></tr></table></td></tr>
                                <tr><td align=right>
                                    <table 
                        cellpadding="0" cellspacing="0" width="100%"><tr><td align="right" 
                            class="MapFather" style="height: 18px; width:17%" valign="top"><asp:Label 
                            ID="lblComments" runat="server">הערות</asp:Label></td><td style="width: 50%""><asp:TextBox 
                                ID="inpComments" runat="server" CssClass="InputTextClass" Height="25px" 
                                TabIndex="16" TextMode="MultiLine" Width="99%"></asp:TextBox></td>

                             <td align="left" style="padding-left: 5px"><asp:Label ID="lblContactPerson" 
                                runat="server" CssClass="MapFather">איש קשר</asp:Label> </td>
                            <td  align="left" style="width: 20%"><asp:TextBox ID="inpContactPerson" 
                                runat="server" CssClass="InputTextClass" TabIndex="10" Width="97%"></asp:TextBox></td>
                                                                     </tr>

                                     </table></td></tr><tr><td><table 
                        border="0" cellpadding="0" cellspacing="0" width="100%"><tr><td align="right" 
                            style="width: 98px" valign="top"><asp:Label ID="lblLetterHistory" 
                            runat="server" CssClass="MapFather">22מכתבים שנשלחו</asp:Label></td><td 
                            align="right"><asp:HyperLink ID="inpLetterHistory" runat="server" 
                                CssClass="lnkNewsHead" NavigateUrl="javascript:void(0)" 
                                onclick="javascript:viewLetters()" Text="הצג מכתבים"></asp:HyperLink></td></tr></table></td></tr></table></td>
                <tr>
                    <td colspan="3" style="height:120px">
                    </td>
                </tr>
                <tr>
                    <td colspan="3" style="height:120px">
                    </td>
                </tr>
                </tr></table>
                                <asp:Label ID=inpRequesterCode  runat=server style="display:none"></asp:Label>
                                </ContentTemplate></asp:UpdatePanel>
</ContentTemplate>
</asp:TabPanel> 
               <asp:TabPanel ID="accRequirements" runat="server" HeaderText="מידע כללי" ><HeaderTemplate>
<asp:Label ID=lblSonsList runat=server  >תתי דרישות</asp:Label>
</HeaderTemplate>
<ContentTemplate>
<asp:UpdatePanel ID=pnlSons runat=server><ContentTemplate>
<table style="padding: 10px; text-align: right" width="100%" >
    <tr><td class="tdpanelClass" style="width: 230px">
        <table border="0" cellpadding="1" 
            cellspacing="6"><tr>
                <td style="width: 80px">
                    <asp:Label ID="lblSubRequirementNo" 
                runat="server" CssClass="MapFather">דרישה מס'</asp:Label></td>
                <td 
                style="width: 150px">
                    <asp:Label ID="inpSubRequirementNo" runat="server" 
                    CssClass="MapFather"></asp:Label></td></tr>
            <tr><td>
                <asp:Label ID="lblKabalaNumber" runat="server" CssClass="MapFather">מס' קבלה</asp:Label></td>
                <td>
                    <asp:Label ID="inpKabalaNumber" runat="server" CssClass="MapFather"></asp:Label></td></tr>
            <tr><td>
                <asp:Label ID="lblStatusGilayon" runat="server" CssClass="MapFather">מצב גליון</asp:Label></td><td>
                    <asp:Label ID="inpStatusGilayon" runat="server" CssClass="MapFather"></asp:Label></td></tr>
            <tr><td>
                <asp:Label ID="lblStatusIvhun" runat="server" CssClass="MapFather">מצב אבחנה</asp:Label></td><td>
                    <asp:Label ID="inpStatusIvhun" runat="server" CssClass="MapFather"></asp:Label></td></tr></table></td>
        <td style="width: 5px"></td><td class="tdpanelClass" style="width: 270px">
        <table 
            border="0" cellpadding="1" cellspacing="1">
            <tr><td style="width: 80px">
                <asp:Label ID="lblRequestedFileType" runat="server" CssClass="MapFather">תיק מבוקש</asp:Label></td>
                <td 
                    align="right" dir="rtl" style="width: 200px">
                    <span style="">
                    <asp:DropDownExtender 
                        ID="sltRequestedFileType" runat="server" DropDownControlID="pnlFileChoice" 
                        TargetControlID="inpRequestedFileTypeText"></asp:DropDownExtender></span>
                    <asp:TextBox ID="inpRequestedFileTypeText" runat="server" 
                        CssClass="InputTextClass" ReadOnly="true" TabIndex="3" Text="נבחרו 2 סוגים" 
                        Width="97%">    </asp:TextBox>
                    <asp:Panel ID="pnlFileChoice" runat="server" 
                        CssClass="messageBoxInside" Height="200px" ScrollBars="Auto" 
                        style="border: 1px solid darkgreen" Width="220px">
                        <asp:CheckBoxList ID="chkRequestedFileType" runat="server" CssClass="MapFather" 
                            Width="200px"></asp:CheckBoxList></asp:Panel></td></tr>
            <tr>
                <td align="right">
                <asp:Label ID="lblGoremMetapel" runat="server" CssClass="MapFather">גורם מטפל</asp:Label></td>
                <td 
                    align="right">
                    <asp:DropDownList ID="inpGoremMetapel" runat="server" CssClass="InputTextClass" 
                        TabIndex="2" Width="70%"></asp:DropDownList></td></tr>
            <tr style="display: none"><td align="right">
                <asp:Label ID="lblSubCopier" runat="server" CssClass="MapFather">מי צילם</asp:Label></td>
                <td align="right">
                    <asp:DropDownList ID="inpSubCopier" runat="server" CssClass="InputTextClass" 
                        TabIndex="1" Width="70%"></asp:DropDownList></td></tr>
            <tr style="display: none"><td align="right">
                <asp:Label ID="lblSubPageQty" runat="server" CssClass="MapFather">מס' דפים</asp:Label></td>
                <td align="right">
                    <asp:TextBox ID="inpSubPageQty" runat="server" CssClass="InputTextClass" 
                        TabIndex="3" Width="30%"></asp:TextBox></td></tr></table></td>
        <td style="width: 5px"></td><td class="tdpanelClass" style="width: 270px">
        <table 
            border="0" cellpadding="1" cellspacing="1">
            <tr><td style="width: 80px">
                <asp:Label ID="lblLogPlacement" runat="server" CssClass="MapFather">מיקום לוגי</asp:Label></td>
                <td style="width: 170px">
                    <asp:Label ID="inpLogPlacement" runat="server" 
                        CssClass="MapFather">מיקום לוגי</asp:Label></td></tr>
            <tr>
                <td align="right">
                <asp:Label ID="lblPhysPlacement" runat="server" CssClass="MapFather">סוג מיקום תיק</asp:Label></td>
                <td 
                    align="right">
                    <asp:DropDownList ID="inpPhysPlacement" runat="server" AutoPostBack="true" 
                        CssClass="InputTextClass" 
                        OnSelectedIndexChanged="inpPhysPlacement_SelectedIndexChanged" TabIndex="1" 
                        Width="70%"></asp:DropDownList></td></tr>
            <tr>
                <td align="right">
                <asp:Label ID="lblRealPhysPlacement" runat="server" CssClass="MapFather">מיקום פיזי</asp:Label></td>
                <td 
                    align="right">
                    <asp:DropDownList ID="inpRealPhysPlacement" runat="server" 
                        CssClass="InputSmallTextClass" TabIndex="1" Width="200px"></asp:DropDownList></td></tr>
            <tr>
                <td align="right">
                <asp:Label ID="lblSubInnerStatus" runat="server" CssClass="MapFather">שנה מצב תיק</asp:Label></td>
                <td 
                    align="right"><asp:DropDownList ID="inpSubInnerStatus" runat="server" 
                        CssClass="InputTextClass" TabIndex="15" Width="200px" ></asp:DropDownList></td></tr></table></td></tr>
    <tr><td align=left colspan="5">
        <table border="0" cellpadding="0" cellspacing="0" width="100%" ><tr>
                <td 
                align="right"><asp:DropDownList ID="inpGormimMetaplim" runat="server" CssClass="InputTextClass" 
                                                                           TabIndex="15" 
                Width="300px"></asp:DropDownList>
                <asp:Button ID="btnSendOrderSons" runat="server" CssClass="btnClassGreen" 
                OnClick="btnSendOrderSons_Click" TabIndex="27" Text="הזמנת תיקים" 
                ToolTip="שולח מכתב הזמנת תיק" Visible="False" Width="120px" /></td>
                <td 
                align="left">
                    <asp:Button ID="btnSave" runat="server" CssClass="btnClassGreen" 
                                                                        
                    onclick="btnSave_Click" TabIndex="19" 
                                                                        Text="שמירה" 
                    Width="120px" /></td></tr></table></td></table>
        <table cellpadding="0" cellspacing="0">
            <tr><td class=tdpanelClass dir="ltr" valign="top">
                <div 
                    style="float: left; margin-right: 5px">
                    <table align="Center" border="1" 
                    cellspacing="0" class="MapFather" rules="all" 
                    style="height: 20px; width: 99%; border-collapse: collapse;">
                        <tr align="right" 
                        class="headergrid" style="height: 35px;">
                            <th align="center" scope="col" 
                            style="color: White;">ת. שחרור</th>
                            <th align="center" scope="col" style="color: White; width: 77px">ת. כניסה</th><th 
                            align="right" scope="col" style="color: White; width: 140px">סטטוס פנימי</th>
                            <th align="right" scope="col" 
                            style="color: White; width: 36px; display: none">מס' דפים</th><th 
                            align="right" scope="col" style="color: White; width: 90px; display: none">מי מצלם</th>
                            <th align="right" scope="col" style="color: White; width: 90px">גורם מטפל</th><th 
                            align="right" scope="col" style="color: White; width: 125px">סוג מסמך</th>
                            <th align="right" scope="col" style="color: White; width: 170px">יחידה</th><th 
                            align="right" scope="col" style="color: White; width: 60px">קוד יחידה</th>
                            <th align="right" scope="col" style="color: White; width: 45px">דרישה</th>
                            <th  align="center" scope="col" style="color: White; width: 32px"> <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllChecked_CheckedChanged" /></th></tr></table></div><div 
                    style="width: 870px; height: 140px; border-bottom: solid 2px #5078B3; overflow-y: scroll; vertical-align: top"><asp:GridView 
                        ID="grdResult" runat="server" AutoGenerateColumns="False" CssClass="MapFather" 
                        DataKeyNames="RequirementID,RequirementParentID,UnitCode,RequirementNumber,CopierCode,ManageWorkerID,
                                                                                                     FileType,InnerStatus,PageQty,PlacementDesc,StatusGilaionDesc,StateDate,StatusHavhanotDesc,
                                                                                                     IvhunDate,KabalNumber,UpdateDate,ReqestedFileTypeDesc,PlacementCodePhysical,PhysicalPlaceSimul,hasExternalArchiveOption,isGoremMetapel,ConfidenceVisit" 
                        Height="20px" HorizontalAlign="Center" ShowHeader="false" Width="98%">
                        <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" /><Columns>

                            <asp:BoundField DataField="FileToDate" DataFormatString="{0:dd/MM/yyyy}" 
                                HeaderText="ת. שחרור" ReadOnly="true"><HeaderStyle ForeColor="White" 
                                HorizontalAlign="Center" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Center" Width="80px" /></asp:BoundField>
                            <asp:BoundField DataField="FileFromDate" DataFormatString="{0:dd/MM/yyyy}" 
                                HeaderText="ת. כניסה" ReadOnly="true"><HeaderStyle ForeColor="White" 
                                HorizontalAlign="Center" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Center" Width="80px" /></asp:BoundField>
                            <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="140px" /></asp:BoundField>
                            <asp:TemplateField HeaderText="מס' דפים" Visible="false">
                                <ItemTemplate><span dir="rtl">
                                    <asp:TextBox ID="inpPageQtySon" runat="server" AutoPostBack="true" 
                                        OnTextChanged="inpPageQtySon_TextChanged" Text='<%# Bind("PageQty") %>' 
                                        Width="30px"></asp:TextBox></span></ItemTemplate>
                                <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="40px" /></asp:TemplateField>
                            <asp:BoundField DataField="CopierName" HeaderText="מי מצלם" Visible="false"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                            <asp:BoundField DataField="WorkerName" HeaderText="גורם מטפל"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="100px" /></asp:BoundField>
                            <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג מסמך"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="120px" /></asp:BoundField>
                            <asp:BoundField DataField="UnitDesc" HeaderText="יחידה"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="170px" /></asp:BoundField>
                            <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה"><HeaderStyle 
                                ForeColor="White" HorizontalAlign="Right" /><ItemStyle CssClass="MapFather" 
                                HorizontalAlign="Right" Width="60px" /></asp:BoundField>
                            <asp:TemplateField HeaderText="דרישה">
                                <ItemTemplate><asp:LinkButton ID="lnkButton" runat="server" 
                                        onclick="lnkButton_Click" Text='<%# Bind("RequirementNumber") %>' Width="45px"></asp:LinkButton></ItemTemplate>
                                <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="30px" /></asp:TemplateField>
                            <asp:TemplateField >
                                             
                                <ItemTemplate><asp:CheckBox ID="chkSign" runat="server" Width="30px"></asp:CheckBox></ItemTemplate>
                                <HeaderStyle ForeColor="White" HorizontalAlign="Center" /><ItemStyle 
                                CssClass="MapFather" HorizontalAlign="Center" Width="30px" /></asp:TemplateField></Columns>
                        <AlternatingRowStyle BackColor="#d1dbf3" />
                        <SelectedRowStyle BackColor="#9CF1F5" /></asp:GridView></div></td></tr>
            <tr><td align=left style="height: 25px">
                <table border="0" cellpadding="0" 
                    cellspacing="0"><tr><td align="right" style="width: 200px">
                        <asp:DropDownList ID="inpExternalArchive" runat="server" 
                            CssClass="InputTextClass" TabIndex="15" Width="100%"></asp:DropDownList></td>
                        <td>
                            <asp:Button ID="btnExternalArchiveCreate" runat="server" 
                                CssClass="btnClassGreen" onclick="btnExternalArchiveCreate_Click" TabIndex="27" 
                                Text="העבר לארכיון חיצוני" ToolTip="יצירת דרישות לארכיון חיצוני" 
                                Width="120px" /></td>
                        <td style="width:40px"></td><td align="right">
                        <asp:Button ID="btnMoveToNewRequirement" runat="server" 
                            CssClass="btnClassGreen" onclick="btnMoveToNewRequirement_Click" TabIndex="27" 
                            Text="העבר לדרישה חדשה" 
                            ToolTip="העברת תתי דרישות עם סטטוס נשלחה בקשה ליחידה לדרישת אב חדשה " 
                            Width="120px" />&#160; &#160; &#160; 
                        <asp:DropDownList ID="inpSubInnerStatus1" runat="server" 
                            CssClass="InputTextClass" TabIndex="15" Width="130px"></asp:DropDownList></td>
                        <td align="right" style="width: 100px">
                            <asp:Button ID="btnChangeStatusSub" runat="server" CssClass="btnClassRed" 
                                onclick="btnChangeStatusSub1_Click" TabIndex="27" Text="שנה מצב תיק" 
                                ToolTip="משנה מצב תיק של דרישות הפנימיות באופן גורף" Visible="False" 
                                Width="120px" /></td><td>
                            <asp:Button ID="btnDeleteSubRequirements" runat="server" 
                            CssClass="btnClassRed" onclick="btnDeleteSubRequirements_Click" TabIndex="27" 
                            Text="מחק תת דרישות" ToolTip="מוחק דרישות פנימיות באופן גורף" Visible="False" 
                            Width="100px" /></td></tr></table></td></tr></table>
</ContentTemplate>
</asp:UpdatePanel>



</ContentTemplate>
</asp:TabPanel>
                    <asp:TabPanel ID="accArchiveFilesList" runat="server" HeaderText="מידע כללי" Visible="false" ><HeaderTemplate>
<asp:Label ID=lblArchiveList runat=server  >רשימת תיקים מארכיון פנימי</asp:Label>
</HeaderTemplate>
<ContentTemplate>
<uc3:PatientFileLocation ID="PatientFileLocation" runat="server" />
</ContentTemplate>
</asp:TabPanel>

                  <asp:TabPanel ID="accPayments" runat="server" HeaderText="מידע כללי" ><HeaderTemplate>
<asp:Label ID=lblPaymentHeader runat=server >תשלומים</asp:Label>
</HeaderTemplate>
<ContentTemplate>
<table width=100%><tr><td class=tdpanelClass valign=top  style="height:140px" ><div id=divPayments runat=server style="display:none"><uc1:PaymentPanel ID="PaymentPanel" runat="server" /></div><div id=divNewRequirement runat=server style="display:none">&nbsp;</div></td></tr><tr><td style="height:190px"></td></tr></table>
</ContentTemplate>
</asp:TabPanel>
            </asp:TabContainer>
      
                      </td>
                                                      
                  </tr>
                
            </table>
             </td>
          </tr>
          </table>
  
           <div class=messageBox id=divMessage runat=server style="position:absolute;top:50%;left:45%;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
           <div class=messageBoxNoHeight id=divLetters  style="position:absolute;width:400px;display:none;top:20%;left:40%;" runat=server>
                <div class="VEShadowNoHeight" style="width:400px" id=divLettersShadow runat=server> </div>
                <div class=messageBoxInsideNoHeight>
                <br />
                 <asp:GridView ID="grdLetters" runat="server" AutoGenerateColumns="False" 
                                    CssClass="MapFather" DataKeyNames="RowID,LetterFileName,OT_GUID" Height="20px" 
                                    HorizontalAlign="Center" PageSize="6" Width="390px" OnRowDataBound="grdLetters_RowDataBound">
                                    <HeaderStyle CssClass="headergrid" Height="20px" HorizontalAlign="Right" />
                                    <Columns>
                                        <asp:BoundField DataField="CreateDate" DataFormatString="{0:HH:mm dd/MM/yyyy}" 
                                            HeaderText="ת. יצירה" ReadOnly="true">
                                        <HeaderStyle ForeColor="White" HorizontalAlign="Center" />
                                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="120px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="LetterName" HeaderText="סוג מכתב">
                                        <HeaderStyle ForeColor="#FFFFFF" Width="150px" />
                                        <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="הדפס">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="lnkLetter" runat="server" CssClass="lnkNewsHead" Text="הדפס" ></asp:HyperLink>
                                            </ItemTemplate>
                                            <HeaderStyle ForeColor="White" Width="40px" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                                    <AlternatingRowStyle BackColor="#d1dbf3" />
                                </asp:GridView>
                            
                                                        <br />
                </div>
        </div>

         <div class=messageBoxNoHeight id=divClinics  style="position:absolute;width:770px;display:none;top:25%;left:10%;" runat=server>
                <div class="VEShadowNoHeight" style="width:770px" id=divClinicsShadow runat=server> </div>
                <div class=messageBoxInsideNoHeight>
                 <br />
                    <uc2:ClinicsSeferNet ID="ClinicsSeferNetList" runat="server" />         
                 <br />
                </div>
        </div>
        
          <div class=messageBox id=divYesNoDeleteSub  
                style="position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:100px"> </div>
                <div class=messageBoxInside style="width:400px;height:100px">
                <br />
                  <table width="390px" dir=ltr>
                    <tr>
                    <td valign=top class=MapFather align=center colspan=2><asp:Label ID=lblDeleteSub runat=server ForeColor=Black > פעולה זו תמחוק את הדרישות פנימיות לצמיתות.<br></br> ?האם ברצונך למחוק</asp:Label>  </td>
                   </tr>
                   <tr>      
                        <td valign=bottom align=center ><input type=button id=btnNoDeleteSub value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoDeleteSub()"/> </td>
                    <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesDeleteSub Text="כן" Width=70px 
                            CssClass=btnClassGreen OnClick="btnYesDeleteSub_Click"  /> </td>
                        
                    </tr>
                  </table>
                </div>
        </div>
        <asp:Button ID=btnRefresh runat=server onclick="btnRefresh_Click" style="display:none;" />


     <asp:HyperLink ID="lnkSubRequirementProps" runat="server"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupProps" runat="server" 
                    Drag="true"
                   TargetControlID="lnkSubRequirementProps"
                   PopupControlID="pnlSubRequirementProps" 
                   BackgroundCssClass="modalBackground"
                   PopupDragHandleControlID="pnlSubRequirementProps" >
</asp:ModalPopupExtender>
<asp:Panel ID="pnlSubRequirementProps" runat="server"  CssClass="PopUp" Width=370px Height=300px>
                
                <table width=350px style="padding:10px;text-align:right" >
                <tr>
                    <td colspan=2 ><asp:Label ID="lblServiceName" runat="server" CssClass="MapFather">שירותים נלווים לדרישה</asp:Label>
                   </td>
                </tr>
               
                <tr>
                
                                            <td align="right" dir="rtl" colspan=2 align=center >
                                         <asp:GridView id="grdServices" runat="server" CssClass="MapFather" 
                            AllowPaging="false" PageSize="15"
							Height="20px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="95%" 
                           
                            AllowSorting="True"  DataKeyNames="ServiceCode,isChecked,ServiceRowID,ServiceCost">
							<SelectedRowStyle BackColor=LightBlue></SelectedRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="35px" CssClass="headergrid"></HeaderStyle>
							<Columns>
								    <asp:TemplateField>
                  <HeaderTemplate>
                        <span style="color:White">בחר</span>
                            <br />
                            <asp:CheckBox ID="chkisAllServiceChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisAllServiceChecked_CheckedChanged" />
                     </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"   oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                       </asp:TemplateField>
                    <asp:BoundField DataField="ServiceName" HeaderText="שם שירות">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=220px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ServiceCost" HeaderText="עלות" DataFormatString="{0:N2}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
							
								
							
							
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />

						</asp:GridView>
                    </td>
                  
                </tr>
                 <tr dir=rtl>
                     <td align=left  style="padding-left:5px"> 
                                                        <asp:Label ID=lblTotalCostGrid runat=server CssClass="MapFather" >סך עלות:</asp:Label>
                                                    </td>
                                                  
                   <td align=right  style="width:30%;font-size:16px" class="MapFather"> 
                                                        <asp:Label ID=inpTotalCostGrid runat=server CssClass="MapFather" >0.00</asp:Label>
                                                        ש"ח
                                                   </td>
                                                
                                               </tr>
                    <tr>
                        <td colspan="2" style="height:35px" valign="bottom" align=center>
                            <asp:Button ID="btnExit" runat="server" CssClass="btnClassRed" 
                                onclick="btnServiceExit_Click" Text="יציאה" Width="120px" />
                        </td>
                    </tr>
                </table>
              
    </asp:Panel>


                <!-- vasar Delete panel-->    
    <asp:HyperLink ID="lnkModalVasarDelete" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeVasarDelete" runat="server"                   
                BehaviorID="modelPopupExtenderVasarDelete" 
                TargetControlID="lnkModalVasarDelete"
                PopupControlID="popUpPanelVasarDelete" 
                CancelControlID="btnCancelVasarDelete"
                BackgroundCssClass="modalBackground" 
       >
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelVasarDelete" runat="server"  CssClass="PopUp" style="width:830px;height:390px; display:none">
    <asp:Button ID="btnCancelVasarDelete" runat="server" style="display:none"/>
    
        <uc11:VasarDeletedData ID="ctrVasarDeletedData" runat="server" />
        
    </asp:Panel>  
    
      <script>
          //FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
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

                  grid.style.visibility = 'visible';
              }
          }

          //  var prm = Sys.WebForms.PageRequestManager.getInstance();

          // prm.add_endRequest(EndRequest);

          function EndRequest(sender, args) {
              FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');

          }
          function viewLetters() {
              var divL = document.getElementById("<%=divLetters.ClientID %>");
              var divShadow = document.getElementById("<%=divLettersShadow.ClientID %>");
              if (divL.style.display == 'none') {
                  divL.style.display = 'inline';
                  divShadow.style.height = divL.clientHeight;

              }
              else
                  divL.style.display = 'none';
          }
          //          var divL = document.getElementById("<%=divLetters.ClientID %>");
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
           function viewYesNoDeleteSub() {

               var divDelete = document.getElementById("<%=divYesNoDeleteSub.ClientID %>");

               if (divDelete.style.display == 'none')
                   divDelete.style.display = 'inline';
               else
                   divDelete.style.display = 'none';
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
 
     </ContentTemplate>
</asp:UpdatePanel>
    