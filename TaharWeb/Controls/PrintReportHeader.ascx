<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintReportHeader.ascx.cs" Inherits="Controls_PrintReportHeader"  %>
 
<table width=100%>
    <tr>
        <td style="height:20px;" dir=rtl align=center class=SecureText colspan=2>לתשומת ליבך – הפקת הדוח ושימוש בו נועדה לשימוש פנימי בשרותי בריאות כללית. חל איסור לשלוח דוח זה בהודעת דואר אלקטרוני, או בכל תצורת שליחה אלקטרונית אחרת.  
            <br />
            על החתום – הממונה על הגנת המידע
            .</td>
    </tr>
<tr>
        <td style="height:20px;" align=left colspan=2>
            <a runat="server" id="lnkPrint" href="javascript:printFull()">
                <img runat="server" id="imgPrint" src="~/SitePics/printer.gif" class="print_button" style="border-style:none" />
            </a>
        &nbsp;&nbsp;
            <asp:HyperLink href="javascript:MakeExcel()" runat=server ID=lnkExcel><img runat="server" id="imgExcel" src="~/SitePics/excel.jpg" class="print_button" style="border-style:none" /></asp:HyperLink>
            &nbsp;&nbsp;
      <asp:HyperLink href="javascript:MakePDF()" runat=server ID=lnkPDF><img runat="server" id="imGPDF" src="~/SitePics/pdf.png" class="print_button" style="border-style:none" /></asp:HyperLink>
       </td>
    </tr>
<tr>
      
         <td align=right>  <asp:Label ID=lblSystem runat=server Font-Bold=true  CssClass="MapGrandfather">מערכת תע"ר</asp:Label></td>
        <td colspan=1 align=left>
        <asp:Image ImageUrl="~/SitePics/nClalit.jpg" runat=server Height=46px  style="border:none" id=imgLogo/>
      </td>
    </tr>
    <tr>
 <td align=right style="width:50%"> <asp:Label ID=lblMosadName runat=server  CssClass="MapFather">מוסד :</asp:Label>&nbsp;&nbsp;<asp:Label ID=inpMosadName runat=server  CssClass="MapFather">מוסד</asp:Label></td>
    <td align=left style="width:50%"> <asp:Label ID=lblPrintDate runat=server CssClass="MapFather">תאריך הדפסה :</asp:Label>&nbsp;&nbsp;<asp:Label ID=inpPrintDate runat=server  CssClass="MapFather">10/10/2010</asp:Label></td>
   
</tr>
<tr>
    <td align=left colspan=2> <asp:Label ID=lblUser runat=server  CssClass="MapFather">שם מדפיס :</asp:Label>&nbsp;&nbsp;<asp:Label ID=inpPrintUser runat=server  CssClass="MapFather">משתמש</asp:Label></td>
</tr>
<tr>
    <td align=center colspan=2>  <asp:Label ID=lblContent runat=server Font-Bold=true  CssClass="MapFather">מידע חסוי</asp:Label></td>
</tr>
</table>
<script>
    function printFull() {

        var prtContentFull;
        var prtTitle;
        var content;

        //prtTitle = document.getElementById("Page_title_print");
        prtContentFull = document.getElementById("DivMain");

        if (prtContentFull.innerHTML != "") {
            // document.getElementById("Grd").align = "center";
            content = "<html><head><link href=\"../App_Themes/PrintSite/StyleSheet.css\" type=\"text/css\" rel=\"stylesheet\" /><link href=\"../App_Themes/PrintingStyle/StyleSheet.css\" type=\"text/css\" rel=\"stylesheet\" /></head>";
            content += "<body dir=rtl><table align='center' border=0>";
            content += "<tr><td>" + prtContentFull.innerHTML + "</td></tr></table></body></html>";
            var WinPrint = window.open('', '', 'left=0,top=0,width=20,height=20,toolbar=0,scrollbars=0,status=0');

            WinPrint.document.write(content);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }

    }
    function printpr() {
        var OLECMDID = 7;
        /* OLECMDID values:    * 6 - print    * 7 - print preview    * 1 - open window    * 4 - Save As    */
        var PROMPT = 1; // 2 DONTPROMPTUSER
        var WebBrowser = '<OBJECT ID="WebBrowser1" WIDTH=0 HEIGHT=0 CLASSID="CLSID:8856F961-340A-11D0-A96B-00C04FD705A2"></OBJECT>';
        document.body.insertAdjacentHTML('beforeEnd', WebBrowser);
        WebBrowser1.ExecWB(OLECMDID, PROMPT);
        WebBrowser1.outerHTML = ""; 
    }
</script>
