<%@ Control Language="C#" AutoEventWireup="true" CodeFile="HospitalMizurData.ascx.cs" Inherits="Controls_HospitalMizurData" %>
<table  cellpadding=0 cellspacing=0 >
     <tr>
         <td align="center" style="height:35px" valign="middle" ><asp:Label ID="lblHeader" runat="server" CssClass="NewsHead" >מיקום תיק מזעור בארכיון תל בר</asp:Label></td>

     </tr>
            <tr>
                    <td valign=top dir=rtl  runat="server" id="tdMizurData" style="height:130px;vertical-align:top;" >
                     <table  cellpadding=0 cellspacing=0 style="width:100%" class="tdpanelClass">
                            <tr align=right style="height:30px">
                                 <td style="width:90px">
                                    <asp:Label ID="lblVisitNumber" runat="server" CssClass="MapFather">מספר קבלה:</asp:Label>
                                </td>
                                 <td dir=rtl style="width:140px">
                                    <asp:Label ID="inpVisitNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                 <td style="width:90px">
                                    <asp:Label ID="lblVisitDate" runat="server" CssClass="MapFather">תאריך קבלה:</asp:Label>
                                </td>
                                 <td dir=rtl style="width:100px">
                                    <asp:Label ID="inpVisitDate" runat="server" CssClass="NewsHead" ></asp:Label>
                                </td>
                                 <td style="width:100px">
                                    <asp:Label ID="lblTZNUmber" runat="server" CssClass="MapFather">ת.ז. מטופל</asp:Label>
                                </td>
                                <td dir=rtl style="width:120px">
                                    <asp:Label ID="inpTZNUmber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                              
                               
                               
                            </tr>
                         <tr style="height:30px">
                              <td >
                                    <asp:Label ID="lblName" runat="server" CssClass="MapFather">שם פרטי</asp:Label>
                                </td>
                               <td dir=rtl >
                                    <asp:Label ID="inpName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                 <td >
                                    <asp:Label ID="lblLastName" runat="server" CssClass="MapFather">שם משפחה:</asp:Label>
                                </td>
                                 <td dir=rtl >
                                    <asp:Label ID="inpLastName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                 <td >
                                    <asp:Label ID="lblFatherName" runat="server" CssClass="MapFather">שם אב:</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpFatherName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>

                         </tr>
                        <tr>
                              <td colspan="6" style="height:40px;background: #D3D9FA" >
                              
                                </td>

                         </tr>
                        <tr style="height:35px">
                              <td >
                                    <asp:Label ID="lblcassetteNumber" runat="server" CssClass="MapFather">מספר קסטה:</asp:Label>
                                </td>
                               <td dir=rtl >
                                    <asp:Label ID="inpcassetteNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                 <td >
                                    <asp:Label ID="lblMoneNumber" runat="server" CssClass="MapFather">מספר מונה:</asp:Label>
                                </td>
                                 <td dir=rtl >
                                    <asp:Label ID="inpMoneNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                 <td >
                                    <asp:Label ID="lblMizurMoneNumber" runat="server" CssClass="MapFather">מספר מונה מזוער:</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpMizurMoneNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>

                         </tr>
                       
                        </table>
                    </td>
                <td valign=top dir=rtl class="tdpanelClass" runat="server" id="tdNoDdata" style="height:150px"></td>
                </tr>
    
     <tr>
         <td align="center">
              <table cellpadding=0 cellspacing=0 dir=ltr width="300px">
        
                <tr>
                    <td style="height:70px;vertical-align:bottom"><asp:Button  id=btnExit style="width:120px" Text="סגור חלון" 
                            runat=server class="btnClassRed" 
                            onclick="btnExit_Click"      />
                           </td>
                  
                </tr>
                </table>

         </td>

     </tr>
        </table>