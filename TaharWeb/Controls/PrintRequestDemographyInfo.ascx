<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestDemographyInfo.ascx.cs" Inherits="Controls_PrintRequestDemographyInfo" %>
<asp:UpdatePanel runat=server ID=pnlDemography>
<ContentTemplate>
 <table style="width:935px;height:100%;" border=0 cellpadding=0 cellspacing=0>
   
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="height:170px;width:935px" dir=rtl>
                <tr>
                    <td valign=top>
                        <table cellpadding=0 cellspacing=0 width=100% >
                        <tr>
                            <td colspan=7 style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td colspan=7 align=right  class="HeaderPass" >נתוני דמוגרפיה</td>
                        </tr>
                        <tr>
                            <td colspan=7 style="height:5px;font-size:5px"></td>
                        </tr>
                            <tr>
                                <td align=right class=MapGrandfather style="width:24%"><asp:Label ID=lblGeneralDemography runat=server>כללי</asp:Label></td>
                                <td style="width:1%"></td>
                                 <td align=right style="width:24%" class=MapGrandfather><asp:Label ID=lblDemographyAddress runat=server>כתובת מדמוגרפיה</asp:Label></td>
                                 <td style="width:1%"></td>
                                <td style="width:24%" align=right  class=MapGrandfather><asp:Label ID=lblSendAddress runat=server>כתובת למשלוח</asp:Label></td>
                                <td style="width:1%"></td>
                                <td style="width:25%" align=right class=MapGrandfather>מרפאת אם נוכחית</td>
                            </tr>
                            <tr style="height:130px;">
                            <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                      
                                        <tr>
                                         <td align=right style="width:40%"><asp:Label ID=lblPathientName runat=server CssClass="MapFather">שם מלא</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpPathientName runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                          <tr>
                                         <td align=right ><asp:Label ID=lblFatherDemo runat=server CssClass="MapFather">שם אב</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpFatherDemo runat=server Width="60%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblSexDemo runat=server CssClass="MapFather">מין</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpSexDemo runat=server Width="30%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblBirthDateDemo runat=server CssClass="MapFather">תאריך לידה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpBirthDateDemo runat=server Width="60%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                          <tr>
                                         <td align=right ><asp:Label ID=lblBirthCountry runat=server CssClass="MapFather">ארץ לידה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpBirthCountry runat=server CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblImmigrationDate runat=server CssClass="MapFather">תאריך עליה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpImmigrationDate runat=server Width="60%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblDeathDateDemo runat=server CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpDeathDateDemo runat=server Width="60%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                 <table width=100%>
                                        <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblStreetDemo runat=server 
                                                 CssClass="MapFather">רחוב</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpStreetDemo runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblHouseDemo runat=server CssClass="MapFather">בית</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpHouseDemo runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblCityDemo runat=server CssClass="MapFather">ישוב</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpCityDemo runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblZipCodeDemo runat=server CssClass="MapFather">מיקוד</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpZipCodeDemo runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                          <tr>
                                         <td align=right ><asp:Label ID=lblPhoneDemo runat=server CssClass="MapFather">טלפון בית</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpPhoneDemo runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr  style="display:none">
                                         <td align=right ><asp:Label ID=lblMobileDemo runat=server CssClass="MapFather">טלפון נייד</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpMobileDemo runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                  <table width=100%>
                                        <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblRequestRecieverName runat=server 
                                                 CssClass="MapFather">שם נמען</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverName runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblRequestRecieverStreet runat=server 
                                                 CssClass="MapFather">רחוב</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverStreet runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverHouse runat=server CssClass="MapFather">בית</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverHouse runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverCity runat=server CssClass="MapFather">ישוב</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverCity runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverZipCode runat=server CssClass="MapFather">מיקוד</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverZipCode runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                          <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverPhone runat=server CssClass="MapFather">טלפון בית</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverPhone runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblRequestRecieverMobile runat=server CssClass="MapFather">טלפון נייד</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpRequestRecieverMobile runat=server Width="70%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                                <td  valign=top>
                                <table cellpadding=0 cellspacing=0 width=100%>
                                    <tr>
                                        <td class=tdpanelClass valign=top>
                                            <table width=100%>
                                        <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblZakautDemo runat=server 
                                                 CssClass="MapFather">סוג זכאות</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpZakautDemo runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblClinicDemo runat=server 
                                                 CssClass="MapFather">מרפאת אם</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpClinicDemo runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         <td align=right style="width:35%"><asp:Label ID=lblMahozClinic runat=server 
                                                 CssClass="MapFather">מחוז</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpMahozClinic runat=server CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblDoctorDemo runat=server CssClass="MapFather">שם רופא</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpDoctorDemo runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
                                        </tr>
                                    </table>
                                        </td>
                                    </tr>
                                   <tr>
                                    <td style="height:23px"></td>
                                   </tr>
                                    <tr>
                                        <td class=tdpanelClass valign=top>
                                            <table width=100%>
                                        <tr>
                                         <td align=right style="width:60%"><asp:Label ID=lblLastAccidentDate runat=server 
                                                 CssClass="MapFather">תאריך תאונה אחרון</asp:Label></td>
                                            <td align=right ><asp:Label ID=inpLastAccidentDate runat=server Width="97%" CssClass=MapFather></asp:Label></td>
                                           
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
        </ContentTemplate>
        </asp:UpdatePanel>