<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UnlockUser.aspx.cs" Inherits="UnlockUser" Theme="MainSite" MasterPageFile="MainSite/MainSite.master"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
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

<table style="width:400px;height:100px;margin-top:30px">
   <tr>
     <td align=right valign=middle class=SecureText>
         הנך נמצא במסך לפתיחת נעילה של משתמש במערכת תע"ר. <br />
יש להזדהות ולהזין תאור קצר לפעולות אחרונות במערכת שגרמו לתעופה ונעילה.<br />
     </td>
   </tr>
</table>

<table style="width:400px;height:300px;margin-top:20px;background-image:url(SitePics/mainPic.jpg) " border=0 onkeypress="ononkeypress_global();">
<tr>
    <td align=center valign=middle>
    
        <table cellpadding=4 class=tdpanelClass>
             <tr id=trUserName   runat=server>
        <td align=right valign=middle style="padding-right:10px;width:100px" class=MapGrandfather>שם משתמש</td>
        <td align=right valign=middle>
            <asp:TextBox ID="txtUserName" runat="server" CssClass=InputTextClassEng 
                ></asp:TextBox></td>
    </tr>
              <tr id=trUserPass   runat=server>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>סיסמא</td>
        <td align=right valign=middle ><asp:TextBox ID="txtPass" runat="server" TextMode=Password CssClass=InputTextClassEng></asp:TextBox></td>
    </tr>
     <tr >
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather colspan="2"> הזן תמונת מצב לפני נעילה</td>
       
    </tr>
<tr>
     <td align=right valign=middle colspan="2"><asp:TextBox ID="inpFailerBeforLock" runat="server" CssClass=InputTextClassEng MaxLength="1000" TextMode="MultiLine" Rows="10" Width="97%"></asp:TextBox></td>

</tr>
   
      <tr id=trCapchaCode runat=server visible=false>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>הזן קוד שלמטה</td>
        <td align=right valign=middle ><asp:TextBox ID="txtCapcha" runat="server" CssClass=InputTextClassEng></asp:TextBox></td>
    </tr>
     <tr id=trCapchaimg runat=server visible=false>
        <td align=right valign=middle style="padding-right:10px" class=MapGrandfather>קוד אבטחה</td>
        <td align=right valign=middle ><asp:Image ID="imgCaptcha" ImageUrl="~/Controls/Captcha.ashx" runat="server" /></td>
    </tr>
   
    <tr>
        <td align=center valign=middle colspan=2><asp:Button runat=server 
                ID=BtnEnter Text="פתיחת נעילה" 
                onclick="BtnEnter_Click" CssClass="btnClassGreen"/>
               
                
                &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button runat=server 
                        ID=btnExit Text="יציאה" 
                OnClientClick="window.close()" CssClass="btnClassRed" /></td>
    </tr>
        </table>
    </td>
</tr>
   
</table>

<script>
  
        function ononkeypress_global() {

            var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
            if (key1 == 13) {

                var button = document.getElementById("<%=BtnEnter.ClientID %>");
              
               
               if(button.style.display=='none')
                   button1.click(); 
                 else
                     button.click();
            }   
        }
        
  </script>
</asp:Content>
<asp:Content ID="Content1" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .InputTextClassEng {}
    </style>
</asp:Content>

