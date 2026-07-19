<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OpenBlockedTZ.aspx.cs" Inherits="MainSite_OpenBlockedTZ" Theme="MainSite"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table border="0" cellpadding="0" cellspacing="0" width=280px>
            <tr>
                 
                                            <td align=right style="width:185px">
                                            <asp:TextBox ID=inpTZNumber runat=server Width="86%" 
                                                    CssClass=InputTextClass AutoPostBack="True" TabIndex=1
                                                    ontextchanged="inpTZNumber_TextChanged"></asp:TextBox>
                                            <asp:TextBox ID=inpCheckNumber runat=server Width="7%" 
                                                    CssClass=InputTextClass ReadOnly=true></asp:TextBox>
                                             
                                                    
                                                    </td>
                                                    <td align=right style="width:80px"><asp:Label ID=lblTZNumber runat=server CssClass="MapFather">הזן ת.ז</asp:Label></td>
            </tr>
            <tr>
                <td colspan=2 style="height:20px" align=center><asp:Label ID=lblErrorMessage runat=server CssClass="MapFatherRed"></asp:Label></td>
            </tr>
                            <tr >

                            <td class=tdpanelClass valign=top colspan=2>
                                 <table width=100%>
                                        
                                        <tr>
                                        
                                            <td align=right ><asp:TextBox ID=inpPathientName runat=server Width="97%" CssClass=InputTextClass ReadOnly=true></asp:TextBox></td>
                                            <td align=right style="width:80px" ><asp:Label ID=lblPathientName runat=server CssClass="MapFather">שם מלא</asp:Label></td>
                                        </tr>
                                         <tr>
                                         
                                            <td align=right ><asp:TextBox ID=inpClinicDemo runat=server Width="97%" CssClass=InputTextClass  ReadOnly=true></asp:TextBox></td>
                                            <td align=right ><asp:Label ID=lblClinicDemo runat=server 
                                                 CssClass="MapFather">מרפאת אם</asp:Label></td>
                                           
                                        </tr>
                                         <tr>
                                         
                                            <td align=right ><asp:TextBox ID=inpMahozClinic runat=server Width="97%" CssClass=InputTextClass  ReadOnly=true></asp:TextBox></td>
                                           <td align=right ><asp:Label ID=lblMahozClinic runat=server 
                                                 CssClass="MapFather">מחוז</asp:Label></td>
                                        </tr>
                                    </table>
                                </td>
                               
                            </tr>
                  <tr>
                <td colspan=2 style="height:20px" align=center><asp:Label ID=lblMessage runat=server CssClass="MapFatherRed">האם ברצונך לפתוח את הת.ז. החסומה</asp:Label></td>
                </tr>
                <tr>
                <td colspan=2 style="height:40px" align=center><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="RefreshParent()" TabIndex="18" />&nbsp;&nbsp;
                            <asp:Button runat=server id=btnOpenTZ Text="פתיחת ת.ז. החסומה" Width=120px 
                            CssClass=btnClassGreen onclick="btnOpenTZ_Click" TabIndex="2" 
                            Enabled=false/></td>
            </tr>

        </table>
    </div>
     <script>
         function RefreshParent() {
             if (window.opener != null) {
                  window.close();
             }
             else
             if (parent.parent.parent != null) {
                   parent.parent.GB_hide();
             }

         }
      </script>
    </form>
</body>
</html>
