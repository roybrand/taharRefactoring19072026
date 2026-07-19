<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BLCheckClalitTZnumber.ascx.cs" Inherits="Controls_BLCheckClalitTZnumber" %>
  <table style="width:600px;height:400px" border=0 >
     <tr>
       <td  valign=top align="right" style="width:180px"><asp:Label ID=lblOrderProps CssClass=MapFatherBlue runat=server > </asp:Label></td>
     
            
        </tr>
   <tr>
          <td align=center>
                <table width=98% style="height:20px" border="0" dir="rtl">
            <tr>
              
              <td align=right style="width:120px" >
                                                <asp:Label ID=lblTZNumber runat=server CssClass="MapGrandfather">הזן ת.ז.</asp:Label>
                                            </td>
                                            <td align=right style="width:160px" >
                                                <asp:TextBox ID=inpCheckNumber runat=server Width="7%" CssClass=InputTextClass></asp:TextBox>
                                                <asp:TextBox ID=inpTZNumber runat=server Width="85%" 
                                                        CssClass=InputTextClass AutoPostBack="True" TabIndex=2
                                                        ontextchanged="inpTZNumber_TextChanged">
                                            </asp:TextBox>
                                            </td>                     
               <td align=right>&nbsp<asp:Label ID=lblErrorMessage runat=server CssClass="MapFatherRed">ת.ז. שגוי</asp:Label></td>
            </tr>
            </table>

          </td>
      </tr>
        <tr>
           <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="height:170px;width:600px" dir=rtl>
                <tr>
                    <td valign=top>
                        <table cellpadding=0 cellspacing=0 width=98% >
                            <tr>
                                
                                <td align=right class=MapGrandfather style="width:49%"><asp:Label ID=lblGeneralDemography runat=server>נתוני מטופל בביטוח לאומי</asp:Label></td>
                                <td style="width:1%"></td>
                                 <td align=right style="width:49%" class=MapGrandfather><asp:Label ID=lblDemographyAddress runat=server>נתוני מטופל בכללית</asp:Label></td>
                               
                            </tr>
                            <tr style="height:130px;">
                              
                            <td class=tdpanelClass valign=top>
                                 <table width=100%>                                        
                                        <tr>
                                         <td align=right style="width:50%" ><asp:Label ID=lblPatientLastNameBLHeb runat=server CssClass="MapFather">שם משפחה</asp:Label></td>
                                         <td  align=right style="width:50%" ><asp:TextBox ID=inpPatientLastNameBLHeb runat=server Width="97%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                        <tr>
                                         <td align="right" style="width:40%"><asp:Label ID="lblPatientNameBLHeb" runat=server CssClass="MapFather">שם פרטי</asp:Label></td>
                                         <td  align="right"><asp:TextBox ID="inpPatientNameBLHeb" runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                         <td align=right style="width:50%" ><asp:Label ID=lblPatientLastNameBL runat=server CssClass="MapFather">שם משפחה באנגלית</asp:Label></td>
                                         <td  align=right style="width:50%" ><asp:TextBox ID=inpPatienLastNameBL runat=server Width="97%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                        <tr>
                                         <td align="right" style="width:40%"><asp:Label ID="lblPatientNameBL" runat=server CssClass="MapFather">שם פרטי באנגלית</asp:Label></td>
                                         <td  align="right"><asp:TextBox ID="inpPatientNameBL" runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblFullTZNumberBL runat=server CssClass="MapFather">ת.ז. ב"ל</asp:Label></td>
                                         <td align=right ><asp:TextBox ID=inpFullTZNumberBL runat=server  CssClass=InputTextClass></asp:TextBox></td>                                                                                   
                                                                             
                                        </tr>
                                     <tr>
                                            <td align=right ><asp:Label ID=lblPassportBL runat=server CssClass="MapFather">מספר דרכון</asp:Label></td>
                                         <td align=right ><asp:TextBox ID=inpPassportBL runat=server CssClass=InputTextClass></asp:TextBox></td>      
                                     </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblCountryBL runat=server CssClass="MapFather">מדינה</asp:Label></td>
                                         <td  align=right ><asp:TextBox ID=inpCountryBL runat=server  CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                         <tr>
                                         <td align=right ><asp:Label ID=lblBirthDateBL runat=server CssClass="MapFather">תאריך לידה</asp:Label></td>
                                         <td  align=right ><asp:TextBox ID=inpBirthDateBL runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                       
                                        <tr>
                                         <td align=right ><asp:Label ID=lblDeathDateBL runat=server CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                         <td  align=right ><asp:TextBox ID=inpDeathDateBL runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>                                        
                                        
                                    </table>
                                </td>
                                <td ></td>
                                <td class=tdpanelClass valign=top>
                                  <table width=100%>                                        
                                        <tr>
                                         <td align=right style="width:50%" ><asp:Label ID=lblPatientLastName runat=server CssClass="MapFather">שם משפחה</asp:Label></td>
                                         <td  align=right style="width:50%" ><asp:TextBox ID=inpPatientLastName runat=server Width="97%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                        <tr>
                                         <td align="right" style="width:40%"><asp:Label ID="lblPatientName" runat=server CssClass="MapFather">שם פרטי</asp:Label></td>
                                         <td  align="right"><asp:TextBox ID="inpPatientName" runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>
                                        </tr>
                                       
                                     <tr style="display:none">
                                            <td align=right ><asp:Label ID=lblPassport runat=server CssClass="MapFather">מספר דרכון</asp:Label></td>
                                         <td align=right ><asp:TextBox ID=inpPassport runat=server CssClass=InputTextClass></asp:TextBox></td>      
                                     </tr>
                                       
                                         <tr>
                                         <td align=right ><asp:Label ID=lblBirthDate runat=server CssClass="MapFather">תאריך לידה</asp:Label></td>
                                         <td  align=right ><asp:TextBox ID=inpBirthDate runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>                                           
                                        </tr>
                                       
                                        <tr>
                                         <td align=right ><asp:Label ID=lblDeathDate runat=server CssClass="MapFather">תאריך פטירה</asp:Label></td>
                                         <td  align=right ><asp:TextBox ID=inpDeathDate runat=server Width="80%" CssClass=InputTextClass></asp:TextBox></td>                                           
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
      <tr>
          <td>
                <table width=100% style="height:20px" border="0">
            <tr>
               <td>&nbsp;</td>
             
                    <td align="left" style="width:105px"><asp:Button runat=server id=btnUpdateTZ Text="שיוך ת.ז." Width=120px 
                            CssClass=btnClassGreen  TabIndex="2" Enabled="false"  OnClick="btnUpdateTZ_Click" ToolTip="שייך ת.ז. להזמנה"/>
                   </td>
                 <td  valign=top align="left" style="width:120px">
                   <asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="3" />
          
                 
              
            </tr>
            </table>

          </td>
      </tr>
        </table>
   <div class=messageBox id=divYesNoTZ 
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:20px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך ללשייך ת.ז. להזמנה </asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoTZ()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
    <script>
       function viewYesNoTZ() {

                    var divReject = document.getElementById("<%=divYesNoTZ.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
       }
    </script>
