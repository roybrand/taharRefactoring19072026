<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FileToMedintech.aspx.cs" Inherits="MainSite_FileToMedintech" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:980px;height:400px;border: 1px solid #0066CC;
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
         .style1
         {
             width: 109px;
         }
    </style>
   

    <asp:UpdatePanel ID="pnlMainUpdate" runat="server">
        <ContentTemplate>
            <table style="width:980px;height:100%;" border=0>
                <tr>
                    <td align=center valign=middle class="Hospital" colspan=2>
                        <asp:Label ID=lblRequestsListHeader runat=server>קובץ למדינטק</asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align=center valign=middle class="Hospital" colspan=2>
                        
                    </td>
                </tr>
                <tr>
                    <td align=center colspan=2>
                        <table width=980px class=tdpanelClass>
                            <tr>
                                <td>
                                    <asp:Label ID=lblFromDate runat=server CssClass=MapFather>מתאריך</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID=inpFromDate Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition=BottomLeft OnClientShowing="showDate" >
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=65 
                                            onchange="ValidateDate(this)"  TabIndex=1></asp:TextBox>
                                    <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=1  />
                                </td>
                                <td dir="rtl">
                                    <asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label>
                                </td>
                                <td dir="rtl">
                                    <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate"></asp:CalendarExtender>
                                    <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=65 
                                            onchange="ValidateDate(this)" TabIndex=2></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="2" />
                                </td>
                                <td>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="MapFather">סוג אוכלוסיה</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">                                    
                                    <asp:DropDownList ID="inpPopulationType" runat="server" 
                                        CssClass="InputTextClass" TabIndex="3">
                                        <asp:ListItem Value="1">חייבים</asp:ListItem>                                
                                        <asp:ListItem Value="2">כולם ללא מבוטלים</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnBuildExcel" runat="server" Text="צור קובץ" CssClass=btnClassGreen 
                                        onclick="btnBuildExcel_Click" TabIndex=16 Width="10%"/>                        
                    </td>
                </tr>
                <tr>
                     <td style="height:20px;" dir=rtl align=center class=SecureTextRegular colspan=2>לתשומת ליבך – הפקת הדוח ושימוש בו נועדה לשימוש פנימי בשרותי בריאות כללית. חל איסור לשלוח דוח זה בהודעת דואר אלקטרוני, או בכל תצורת שליחה אלקטרונית אחרת.  
            <br />
            על החתום – הממונה על הגנת המידע
            .</td>
                </tr>
            </table>

            <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
                <div class="VEShadow" > </div>
                    <div class=messageBoxInside>
                         <br />
                         <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                    </div>
            </div>

            <script language=javascript>
                function ValidateDate(objdate) {
                    var date = document.getElementById(objdate.id);
                    var box = document.getElementById("<%=divMessage.ClientID %>");
                    var message = document.getElementById("<%=lblMessage.ClientID %>");
                    Validate_Date(date, box, message);
                }
            </script>

        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnBuildExcel" />
        </Triggers>  
    </asp:UpdatePanel>
</asp:Content>

