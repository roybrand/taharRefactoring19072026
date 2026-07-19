<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestDemographyInfo.ascx.cs" Inherits="Controls_RequestDemographyInfo" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="PacientAccidents.ascx" TagName="PacientAccidents" TagPrefix="uc1" %>
<%@ Register Src="RequesterAdditionalAddresses.ascx" TagName="RequesterAdditionalAddresses" TagPrefix="uc1" %>
<asp:UpdatePanel runat="server" ID="pnlDemography">
    <ContentTemplate>
        <table style="width: 920px; height: 100%; margin-top: 5px" border="0">

            <tr>
                <td align="center" valign="top">
                    <table cellpadding="0" cellspacing="0" style="height: 170px; width: 900px" dir="rtl">
                        <tr>
                            <td valign="top">
                                <table cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td align="right" class="MapGrandfather" style="width: 24%">
                                            <asp:Label ID="lblGeneralDemography" runat="server">כללי</asp:Label></td>
                                        <td style="width: 1%"></td>
                                        <td align="right" style="width: 24%" class="MapGrandfather">
                                            <asp:Label ID="lblDemographyAddress" runat="server">כתובת מדמוגרפיה</asp:Label></td>
                                        <td style="width: 1%"></td>
                                        <td style="width: 24%" align="right" class="MapGrandfather">
                                            <asp:Label ID="lblSendAddress" runat="server">כתובת למשלוח</asp:Label></td>
                                        <td style="width: 1%"></td>
                                        <td style="width: 25%" align="right" class="MapGrandfather">מרפאת אם נוכחית</td>
                                    </tr>
                                    <tr style="height: 130px;">
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%">
                                                <tr>
                                                    <td align="right" style="width: 50%">
                                                        <asp:Label ID="lblPathientName" runat="server" CssClass="MapFather">שם מלא</asp:Label></td>
                                                    <td colspan="3" align="right" style="width: 50%">
                                                        <asp:TextBox ID="inpPathientName" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 40%">
                                                        <asp:Label ID="lblLastNamePrevious" runat="server" CssClass="MapFather">שם קודם</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpLastNamePrevious" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>

                                                    <td align="right">
                                                        <asp:Label ID="lblSexDemo" runat="server" Width="30px" CssClass="MapFather">מין</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpSexDemo" runat="server" Width="15px" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblBirthDateDemo" runat="server" CssClass="MapFather">תאריך לידה</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpBirthDateDemo" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblBirthCountry" runat="server" CssClass="MapFather">ארץ לידה</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpBirthCountry" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblImmigrationDate" runat="server" CssClass="MapFather">תאריך עליה</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpImmigrationDate" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>

                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblJoinDate" runat="server" CssClass="MapFather">ת. הצטרפות לכללית</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpClalitJoiningDate" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>

                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblFatherDemo" runat="server" CssClass="MapFather">שם אב</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpFatherDemo" runat="server" Width="50px" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>

                                                    <td align="right">
                                                        <asp:Label ID="lblFatherId" runat="server" CssClass="MapFather"> ת.ז. אב</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpFatherId" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>

                                                <tr>

                                                    <td align="right">
                                                        <asp:Label ID="lblMotherDemo" runat="server" CssClass="MapFather">שם אם</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpMotherDemo" runat="server" Width="50px" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblMotherId" runat="server" CssClass="MapFather"> ת.ז. אם</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpMotherId" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>


                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblIsClassified" runat="server" CssClass="MapFather">  האם חסוי </asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpIsClassified" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblDeathDateDemo" runat="server" CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpDeathDateDemo" runat="server" Text="22/12/2022" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>

                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblPassportId" runat="server" CssClass="MapFather">מס דרכון</asp:Label></td>
                                                    <td colspan="3" align="right">
                                                        <asp:TextBox ID="inpPassportId" runat="server" Width="80%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td></td>
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%">
                                                <tr>
                                                    <td align="right" style="width: 35%">
                                                        <asp:Label ID="lblStreetDemo" runat="server" CssClass="MapFather">רחוב</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpStreetDemo" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblHouseDemo" runat="server" CssClass="MapFather">בית</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpHouseDemo" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblCityDemo" runat="server" CssClass="MapFather">ישוב</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpCityDemo" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblZipCodeDemo" runat="server" CssClass="MapFather">מיקוד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpZipCodeDemo" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblPhoneDemo" runat="server" CssClass="MapFather">טלפון בית</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpPhoneDemo" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblMobileDemo" runat="server" CssClass="MapFather">טלפון נייד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpMobileDemo" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>

                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblEmailDemo" runat="server" CssClass="MapFather">Email</asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:HyperLink ID="lnkEmailDemo" runat="server" style="font-weight: bold;font-size: 12px;color: #3268c8;font-family: Arial;text-decoration: underline;" CssClass="InputTextClass"></asp:HyperLink>
    
    
    
     
                                                    </td>
                                                </tr>

                                            </table>
                                        </td>
                                        <td></td>
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%">
                                                <tr>
                                                    <td align="right" style="width: 35%">
                                                        <asp:Label ID="lblRequestRecieverName" runat="server"
                                                            CssClass="MapFather">שם נמען</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverName" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 35%">
                                                        <asp:Label ID="lblRequestRecieverStreet" runat="server"
                                                            CssClass="MapFather">רחוב</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverStreet" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverHouse" runat="server" CssClass="MapFather">בית</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverHouse" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverTaDoar" runat="server" CssClass="MapFather">ת.ד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverTaDoar" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverCity" runat="server" CssClass="MapFather">ישוב</asp:Label>
                                                        <asp:Label ID="lblRequestRecieverCityDesc" runat="server" Style="display: none">ישוב</asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverCity" runat="server" Width="97%" Style="display: none"></asp:TextBox>
                                                        <asp:TextBox ID="inpRequestRecieverCityDesc" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox>
                                                        <asp:AutoCompleteExtender ID="inpCitiesAutoCompleteExtender" runat="server"
                                                            ServicePath="~/Services/CitiesAutoComplite.asmx"
                                                            ServiceMethod="GetCitiesSearch" TargetControlID="inpRequestRecieverCityDesc" UseContextKey="False"
                                                            MinimumPrefixLength="2" CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                            CompletionListCssClass="completionListElement"
                                                            CompletionSetCount="100" CompletionListElementID="autocompleteDropDownPanel">
                                                        </asp:AutoCompleteExtender>
                                                        <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor="White" />
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverZipCode" runat="server" CssClass="MapFather">מיקוד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverZipCode" runat="server" Width="60%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverPhone" runat="server" CssClass="MapFather">טלפון בית</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverPhone" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lblRequestRecieverMobile" runat="server" CssClass="MapFather">טלפון נייד</asp:Label></td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequestRecieverMobile" runat="server" Width="70%" CssClass="InputTextClass"></asp:TextBox></td>

                                                </tr>
                                                <tr>
                                                    <td align="right" style="margin-right: 80px">
                                                        <asp:Label ID="lblRequesterSubRowID" runat="server" CssClass="MapFather" Style="display: none">תת גורם</asp:Label>
                                                        <asp:Label ID="lblRequesterSubName" runat="server" CssClass="MapFather" Style="display: none">תת גורם</asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <asp:TextBox ID="inpRequesterSubRowID" runat="server" Width="97%" Style="display: none"></asp:TextBox>
                                                        <asp:TextBox ID="inpRequesterSubName" runat="server" Width="97%" CssClass="InputTextClass" Style="display: none" AutoPostBack="True" OnTextChanged="inpRequesterSubName_TextChanged"></asp:TextBox>
                                                        <asp:AutoCompleteExtender ID="inpRequesterSubAutoCompleteExtender" runat="server"
                                                            ServicePath="~/Services/RequestersSubAutoComplete.asmx"
                                                            ServiceMethod="GetRequestersSubSearch" TargetControlID="inpRequesterSubName" UseContextKey="True"
                                                            MinimumPrefixLength="3" CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                                            CompletionListCssClass="completionListElement" OnClientPopulated="onRequesterSubListPopulated"
                                                            CompletionSetCount="100" CompletionListElementID="autocompleteDropDownPanelRequesterSub">
                                                        </asp:AutoCompleteExtender>
                                                        <asp:Panel ID="autocompleteDropDownPanelRequesterSub" runat="server" ScrollBars="Vertical" Height="300px" BackColor="White" />
                                                    </td>
                                                </tr>


                                                <%--  <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverMobile runat=server CssClass="MapFather">טלפון נייד</asp:Label></td>
                                            <td align=right style="height:22px;border:solid 2px black" valign=middle ><asp:TextBox ID=inpRequestRecieverMobile runat=server Width="60%" CssClass=InputTextClass></asp:TextBox><asp:ImageButton
                                                    ImageUrl="~/SitePics/addAddress.gif" runat="server" style="padding-right:3px;padding-top:4px" /></td>
                                           
                                        </tr>--%>
                                                <tr id="trAddAddresses" runat="server">
                                                    <td align="right">
                                                        <asp:Label ID="lblAddAddress" runat="server" CssClass="MapFather">נוספים</asp:Label></td>
                                                    <td align="right">

                                                        <asp:DropDownExtender ID="sltAddAddresses" runat="server" TargetControlID="inpAddAddressesText"
                                                            DropDownControlID="pnlFileChoice">
                                                        </asp:DropDownExtender>
                                                        </span> 
                                                                    <asp:TextBox ID="inpAddAddressesText" runat="server" Text="קיימות 10 רשומות" ReadOnly="true" Width="97%" CssClass="InputTextClass" TabIndex="3">  </asp:TextBox>
                                                        <asp:Panel ID="pnlFileChoice" runat="server" Width="800px" ScrollBars="None" Height="370px" CssClass="messageBoxInside" Style="border: 1px solid darkgreen; text-align: center; display: none">

                                                            <uc1:RequesterAdditionalAddresses ID="RequesterAdditionalAddresses"
                                                                runat="server" />
                                                        </asp:Panel>

                                                    </td>

                                                </tr>

                                            </table>
                                        </td>
                                        <td></td>
                                        <td valign="top">
                                            <table cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td class="tdpanelClass" valign="top">
                                                        <table width="100%">
                                                            <tr>
                                                                <td align="right" style="width: 35%">
                                                                    <asp:Label ID="lblZakautDemo" runat="server"
                                                                        CssClass="MapFather">סוג זכאות</asp:Label></td>
                                                                <td align="right">
                                                                    <asp:TextBox ID="inpZakautDemo" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 35%">
                                                                    <asp:Label ID="lblClinicDemo" runat="server"
                                                                        CssClass="MapFather">מרפאת אם</asp:Label></td>
                                                                <td align="right">
                                                                    <asp:TextBox ID="inpClinicDemo" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 35%">
                                                                    <asp:Label ID="lblMahozClinic" runat="server"
                                                                        CssClass="MapFather">מחוז</asp:Label></td>
                                                                <td align="right">
                                                                    <asp:TextBox ID="inpMahozClinic" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lblDoctorDemo" runat="server" CssClass="MapFather">שם רופא</asp:Label></td>
                                                                <td align="right">
                                                                    <asp:TextBox ID="inpDoctorDemo" runat="server" Width="97%" CssClass="InputTextClass"></asp:TextBox></td>

                                                            </tr>
                                                            <tr>
                                                                <td align="right" colspan="2">
                                                                    <asp:HyperLink ID="lblAllClinics" runat="server"
                                                                        CssClass="lnkNewsHead" NavigateUrl="../MainSite/PatientClinicsVisitsInfo.aspx"
                                                                        Width="120px" onclick="return GB_showCenter('רשימת מרפאות אם', this.href,660,700)">רשימת מרפאות אם</asp:HyperLink></td>

                                                            </tr>

                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 3px; font-size: 2px"></td>
                                                </tr>
                                                <tr id="trAccident" runat="server">
                                                    <td class="tdpanelClass" valign="top">
                                                        <table width="100%">
                                                            <%--<tr>
                                         <td align=right style="width:60%;height:16px"><asp:Label ID=lblLastAccidentDate runat=server 
                                                 CssClass="MapFather">תאריך תאונה אחרון</asp:Label></td>
                                            <td align=right ><asp:TextBox ID=inpLastAccidentDate runat=server Width="97%" CssClass=InputTextClass></asp:TextBox></td>
                                           
                                        </tr>--%>
                                                            <tr>
                                                                <td align="right" style="height: 15px">
                                                                    <asp:LinkButton ID="lblAllAccidentLink" runat="server"
                                                                        CssClass="lnkNewsHead" Text="הצגת התאונות"
                                                                        OnClick="lblAllAccidentLink_Click"></asp:LinkButton></td>

                                                            </tr>

                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>

                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                </td>
            </tr>


        </table>
        <div class="messageBox" id="divAccidents" runat="server" style="position: absolute; width: 460px; top: 100px; height: 300px; left: 200px">
            <div class="VEShadow" style="width: 460px; height: 300px"></div>
            <div class="messageBoxInside" style="height: 300px">
                <table width="450px">
                    <tr>
                        <td align="right">
                            <asp:CheckBox ID="chkAllAccidents" runat="server" Text="כולל תאונות דרכים"
                                CssClass="MapFather" AutoPostBack="True"
                                OnCheckedChanged="chkAllAccidents_CheckedChanged" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <uc1:PacientAccidents ID="PacientAccidents" runat="server" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <script>

            function getPositionLeft(This) {
                var el = This; var pL = 0;
                while (el) { pL += el.offsetLeft; el = el.offsetParent; }
                return pL
            }

            // To find the top position, add this snippet to your code:

            function getPositionTop(This) {
                var el = This; var pT = 0;
                while (el) { pT += el.offsetTop; el = el.offsetParent; }
                return pT
            }
            var pos = document.getElementById("<%=inpDoctorDemo.ClientID %>");
          // var divAccidents = document.getElementById("<%=divAccidents.ClientID %>");
            //if (divAccidents != null) {
            //   divAccidents.style.left = getPositionLeft(pos)-20;
            //  divAccidents.style.top = getPositionTop(pos) -300;
            // }
            //           Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            //           Sys.Application.add_load(pageLoad);
            function ShowMe() {
                DDE._wasClicked = true;
            }
            function doNothing() { }

            function onRequesterSubListPopulated() {

                var completionList = $find("<%= inpRequesterSubAutoCompleteExtender.ClientID%>").get_completionList();
                completionList.style.width = '400';
            }
        </script>
    </ContentTemplate>
</asp:UpdatePanel>


