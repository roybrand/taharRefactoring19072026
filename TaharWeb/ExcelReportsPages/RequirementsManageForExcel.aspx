<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementsManageForExcel.aspx.cs" Inherits="ExcelReportsPages_RequirementsManageForExcel" Theme="MainSite" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Label runat="server" Visible="false" ID="lblMessage" Text="נמצאו מס' גדול של  רשומות, שנה סינון ונסה שוב"></asp:Label>
        
    <div style="width:100%;text-align:center">
     <asp:HyperLink ID="lnkAttachment" runat="server" CssClass="lnkNewsHead" NavigateUrl="aa"  Text="יצוא לאקסל הסתיים בהצלחה. להצגת נתונים יש ללחוץ על הקישור " Visible="false" ></asp:HyperLink>
    </div>
    <asp:Button CssClass="btnClassRed" ID="btnClose" runat="server" Text="סגור" OnClientClick="return closePopup();" UseSubmitBehavior="false" />
    </form>
   <script>
       document.body.onclick = function (e) {
           e = e || event;
           var from = findParent('a', e.target || e.srcElement);
           if (from) {
               window.setTimeout("window.close();", 200);
               
           }
       }
       function closePopup() {
           // Make it more compatible with some browsers
           window.close();
           return false; // prevent postback/navigation
       }
       //find first parent with tagName [tagname]
       function findParent(tagname, el) {
           if ((el.nodeName || el.tagName).toLowerCase() === tagname.toLowerCase()) {
               return el;
           }
           while (el = el.parentNode) {
               if ((el.nodeName || el.tagName).toLowerCase() === tagname.toLowerCase()) {
                   return el;
               }
           }
           return null;
       }

   </script>
</body>
</html>
