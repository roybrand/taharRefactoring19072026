<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginPage.aspx.cs" Inherits="MainSite_LoginPage" Theme="MainSite" MasterPageFile="MainSite.master"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <%--<div>version:11.03.2026</div>--%>
    <br />
<table>
    <tr>
        <td style="height:20px" align=center><asp:Label ID=lblError runat=server CssClass=NewsHeadUrgen ></asp:Label></td>
        <td><asp:Label ID=lblDefaultPage runat=server CssClass=NewsHeadUrgen></asp:Label></td>
    </tr>
    <tr>
        <td style="height:20px" align=center colspan="2"><asp:Label ID=lblBadLogins runat=server CssClass=NewsHeadUrgen></asp:Label></td>
    </tr>
   
</table>

<table class="centeredTable"  style="width:400px;height:300px;margin:20px auto;background-image:url(../SitePics/mainPic.jpg) " border=0 onkeypress="ononkeypress_global();">
   
<tr>
    <td align=center valign=middle>
    
        <table cellpadding=10 class=tdpanelClass>
             <tr id=trUserName   runat=server>
        <td align=right valign=middle style="padding-right:10px;width:100px" class=MapGrandfather>שם משתמש</td>
        <td align=right valign=middle>
            <asp:TextBox ID="txtUserName" runat="server" CssClass=InputTextClassEng 
                ></asp:TextBox></td>
    </tr>
    <tr id=trSystem runat=server >
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather> מודול </td>
        <td align=right valign=middle ><asp:DropDownList ID=sltSystems runat=server DataTextField="SystemName" DataValueField="TaharSystemCode" Width=130px></asp:DropDownList></td>
    </tr>
     <tr id=trMahoz runat=server >
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather> מוסד</td>
        <td align=right valign=middle ><asp:DropDownList ID=sltUnits runat=server DataTextField="UnitDesc" DataValueField="UnitCode"  Width=130px></asp:DropDownList></td>
    </tr>
     <tr id=trUserPass   runat=server>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>סיסמא</td>
        <td align=right valign=middle ><asp:TextBox ID="txtPass" runat="server" TextMode=Password CssClass=InputTextClassEng></asp:TextBox></td>
    </tr>
      <tr id=trCapchaCode runat=server visible=false>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>הזן קוד שלמטה</td>
        <td align="right" valign="middle" ><asp:TextBox ID="txtCapcha" runat="server" CssClass="InputTextClassEng" autocomplete="off"></asp:TextBox></td>
    </tr>
     <tr id=trCapchaimg runat=server visible=false>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>קוד אבטחה</td>
        <td align=right valign=middle ><asp:Image ID="imgCaptcha" ImageUrl="~/Controls/Captcha.ashx" runat="server" /></td>
    </tr>
   
    <tr>
        <td align=center valign=middle colspan=2><asp:Button runat=server 
                ID=BtnEnter Text="כניסה" 
                onclick="BtnEnter_Click" CssClass="btnClassGreen"/>
                <asp:Button runat=server 
                ID=btnEnterAfterPass Text="כניסה" 
                CssClass="btnClassGreen" onclick="btnEnterAfterPass_Click"/>
                
                
                &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button runat="server"
                        ID="btnExit" Text="יציאה" 
                OnClientClick="window.close()" CssClass="btnClassRed" /></td>
    </tr>
        </table>
    </td>
</tr>
   
</table>
<table style="width:400px;height:100px;margin: 20px auto;">
      <tr>
        <td align="right" >  <asp:HyperLink ID="lnkUnlockUser" runat="server" CssClass="lnkNewsHead" Text="שחרור משתמש מנעילה" NavigateUrl="~/UnlockUser.aspx" 
                            Width="200px" ToolTip="העברה למסך שחרור משתמש מנעילה במערכת תע''ר"></asp:HyperLink></td>

    </tr>
    <tr>
        <td style="height:30px"></td>
    </tr>
   <tr >
     <td align=right valign=middle class=SecureText >
         הנך מתחבר למערכת מידע ממנה עולה מידע אישי רגיש. <br />
נא הקפד שאין סביבך אנשים שאינם מורשים לראות המידע.<br />
העברת מידע רגיש לבלתי מורשים מנוגדת לדבר החוק בנושא שמירת הפרטיות, ולמדיניות אבטחת המידע בכללית.

     </td>
   </tr>
</table>
    <input type="hidden" runat="server" id="ScreenResolution" />
<script>
  
        function ononkeypress_global() {

            var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
            if (key1 == 13) {

                var button = document.getElementById("<%=BtnEnter.ClientID %>");
                var button1 = document.getElementById("<%=btnEnterAfterPass.ClientID %>");
               
               if(button.style.display=='none')
                   button1.click(); 
                 else
                     button.click();
            }   
        }
        if (window.opener != null) {
            window.opener.SetSessionInactive();
            window.close();
        }
        var resolution = document.getElementById("<%=ScreenResolution.ClientID %>");
        resolution.value = window.screen.availWidth + 'X' + window.screen.availHeight;
  </script>
</asp:Content>
