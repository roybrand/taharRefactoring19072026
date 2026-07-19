<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDClaimForm.aspx.cs" Inherits="FDClaimForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../Controls/PacientClaims.ascx" TagName="PacientClaims" TagPrefix="uc1" %>
<%@ Register Src="~/Controls/RequestThreatmentSteps.ascx" TagPrefix="uc1" TagName="RequestThreatmentSteps" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>פרטי תביעה</title>
    <link rel="stylesheet" href="../App_Themes/MainSite/StyleSheet.css" type="text/css" />
    <link rel="stylesheet" href="../MainSite/greybox/gb_styles.css" type="text/css" />



    <style type="text/css">
        .auto-style1 {
            height: 25px;
        }
        .auto-style2 {
            width: 13%;
        }


/* The Modal (background) */
.modal {
  display: none; /* Hidden by default */
  position: fixed; /* Stay in place */
  z-index: 1; /* Sit on top */
  padding-top: 130px; /* Location of the box */
  left: 0;
  top: 0;
  width: 100%; /* Full width */
  height: 100%; /* Full height */
  overflow: auto; /* Enable scroll if needed */
  background-color: rgba(200, 54, 54, 0.5); /* Fallback color */
  background-color: #999999; /* Black w/ opacity */
-moz-opacity: 0.950;
  opacity:.95;
  filter: alpha(opacity=95);
}


/* Modal Content */
.modal-content {
     border-radius: 25px;
  background-color: #e6f0ff;
  margin: auto;
  padding: 20px;
  margin-top:20%;
  border: 1px solid #888;
  width: 40%;
  height: 40%;
  -moz-opacity: 1;
  opacity:1;
  filter: alpha(opacity=100);
  
}
.modal-content p{
    text-align:right;
    direction:rtl;
    margin-bottom:10px;
}

/* The Close Button */
.close {
  color: #aaaaaa;
  float: right;
  font-size: 28px;
  font-weight: bold;
  margin-top:-6px;
}

.close:hover,
.close:focus {
  color: #000;
  text-decoration: none;
  cursor: pointer;
}

        .auto-style1 {
            height: 25px;
        }
        .auto-style2 {
            width: 13%;
        }


       





    </style>


</head>
<body class="BODY_N" onkeydown="cancelBack()">
    <div id="myModal" class="modal">

        <!-- Modal content -->
        <div class="modal-content">
            <span class="close">×</span>
            <div style="text-align: center; margin-top: 30%; direction: rtl;"><span style="text-align: center; color: red; font-size: 30px; margin-top: 10px; direction: rtl;">יש לצרף טופס תביעה ידני </span></div>


        </div>

    </div>

    <%-- <div id="floatdiv" style="width:10%;height:10%;background-color:red;position:absolute;margin-left:50%;margin-top:40%;<%=displayDivError %>" >יש לצרף טופס תביעה</div>--%>
    <form id="form1" runat="server" dir="rtl" >
      <%--<asp:Button ID="btnPostBack" runat="server" style="display:none" OnClientClick="return false;" />--%>

        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </asp:ToolkitScriptManager>
        <asp:UpdatePanel ID="pnlFormUpdate" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSaveFiles" />
            </Triggers>
            <ContentTemplate>
                <div dir="rtl">

                    <br />
                    <table width="980px" align="center" border="0" style="border-collapse: collapse" runat="server" id="tblMainForm">

                        <tr>
                            <td align="center">
                                <asp:Label ID="lblContent" runat="server" Text="פרטי תביעה" CssClass="Hospital"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="ExtraDetails" runat="server" CssClass="Hospital"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="height: 20px">
                                <asp:Label ID="lblMessage" runat="server" CssClass="MapFatherRed" Text="אנא מלא את שדות החובה" Visible="false"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <table border="0" width="100%" style="border-collapse: collapse;">
                                    <tr>
                                        <td style="height: 25px" class="MapGrandfather">כללי
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%" border="0" style="border-color: Maroon">
                                                <tr>
                                                    <td align="right" class="MapFather" style="width: 65px">סוג תביעה
                                                    </td>
                                                    <td align="right" style="width: 120px">
                                                        <asp:DropDownList ID="ddlFormType" runat="server"
                                                            onmousewheel="return(false)"
                                                            DataTextField="FormTypeDesc" DataValueField="FormType" Enabled="False" Width="110px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="cbAggravation" runat="server" OnCheckedChanged="cbAggravation_CheckedChanged" AutoPostBack="true" Text="החמרה" ForeColor="Green" CssClass="MapFather" />
                                                    </td>
                                                    <td align="left" class="MapFather" style="width: 90px">
                                                        <asp:Button ID="btnDownLoadClaimForm" CssClass="btnClassGreen" runat="server"
                                                            ToolTip="הורדת טופס החמרה לסיעוד" Width="90px"
                                                            OnClientClick="javascript:GetFilePath()" Text="הורדת טופס" Enabled="false" />
                                                    </td>
                                                    <td align="right" class="MapFather" style="width: 40px">סטטוס
                                                    </td>
                                                    <td align="right" style="width: 170px">
                                                        <asp:DropDownList ID="ddlClaimStatus" runat="server"
                                                            onmousewheel="return(false)" Font-Size="12px"
                                                            DataTextField="ClaimStatusDesc" DataValueField="ClaimStatus" Width="170px">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td align="left" class="MapFather" style="width: 80px">תאריך אירוע
                                                    </td>
                                                    <td align="right">
                                                        <asp:TextBox ID="txtEventDate" runat="server" MaxLength="10" SkinID="dd/MM/yyyy" Width="90px" />
                                                    </td>
                                                    <td align="left" class="MapFather" style="width: 80px">תאריך תביעה
                                                    </td>
                                                    <td align="right">
                                                        <asp:TextBox ID="txtClaimDate" runat="server" MaxLength="10" SkinID="dd/MM/yyyy" Width="90px" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="MapFather" runat="server" id="tdClaimCreatorUserName" visible="false">תביעה נוצרה ע"י 
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblClaimCreatorUserName" runat="server" CssClass="MapFatherBlue" Visible="false" />

                                                        <asp:Label ID="lblMosadDesc" runat="server" CssClass="MapFatherBlue" />
                                                    </td>
                                                    <td align="right" style="height: 15px" colspan="2">
                                                        <asp:LinkButton ID="lblAllClimesLink" runat="server"
                                                            CssClass="lnkNewsHead" Text="הצגת היסטוריית סטטוסים "
                                                            OnClick="lblAllClimesLink_Click"></asp:LinkButton></td>
                                                    <td colspan="3" align="right">
                                                        <asp:HyperLink ID="inpPBSendHistory" NavigateUrl="javascript:void(0)" onclick="javascript:viewPBSendHistory()" Text="הצג היסטוריית שליחות טופס חכם" CssClass="lnkNewsHead" runat="server"></asp:HyperLink></td>
                                                    <td></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 25px" class="MapGrandfather">פרטי מקבל הגמלה
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdpanelClass" valign="top">
                                            <table width="100%" border="0">
                                                <tr class="MapFather">
                                                    <td align="right" class="MapFather" style="width: 7%">ת.זהות 
                                                    </td>
                                                    <td class="auto-style2">
                                                        <asp:Label ID="lblIDCardPatient" runat="server" CssClass="MapFatherBlue" />
                                                    </td>

                                                    <td align="left" class="MapFather" style="width: 10%">שם משפחה
                                                    </td>
                                                    <td style="width: 14%">
                                                        <asp:TextBox ID="txtLastNamePatient" runat="server" ReadOnly="true" BackColor="#CCCCCC" />
                                                    </td>

                                                    <td align="left" class="MapFather" style="width: 10%">שם פרטי 
                                                    </td>
                                                    <td style="width: 14%">
                                                        <asp:TextBox ID="txtFirstNamePatient" runat="server" ReadOnly="true" BackColor="#CCCCCC" />
                                                    </td>
                                                    <td align="left" class="MapFather" style="width: 8%">גיל
                                                    </td>
                                                    <td align="right" class="MapFatherBlue">
                                                        <asp:Label ID="lblAge" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr class="MapFather">
                                                    <td align="right" class="MapFather">מחוז 
                                                    </td>
                                                    <td align="right" class="auto-style2">

                                                        <asp:Label ID="lblMirpMahoz" CssClass="MapFatherBlue" runat="server" />
                                                    </td>

                                                    <td align="left" class="MapFather" style="padding-left: 5px">מרפאת אם   
                                                    </td>
                                                    <td colspan="2" align="right">
                                                        <asp:Label ID="lblMotherClinic" runat="server" CssClass="MapFatherBlue" />
                                                    </td>

                                                    <td align="left" colspan="3"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="8"></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr id="Age18b" runat="server">

                                        <td>
                                            <table width="100%" border="0">
                                                <tr class="MapFather">
                                                    <td style="height: 25px; width: 50%" class="MapGrandfather" align="right">פרטי מגיש התביעה
                                                    </td>
                                                    <td id="Age18a" runat="server">
                                                        <asp:Label ID="lblParent" runat="server" Text="**כאשר התביעה לילד עד גיל 18 תעודת זהות הורה" CssClass="MapFatherBlue" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdpanelClass" valign="top">
                                <table width="100%" border="0">
                                    <tr id="Age18c" runat="server">
                                        <td align="right" class="MapFather" style="width: 7%">ת. זהות&nbsp;
                                        </td>
                                        <td colspan="2">
                                            <asp:TextBox ID="txtSBikoret" runat="server" Width="10px" ReadOnly="true" CssClass="InputTextClass" />
                                            <span style="padding-right: 5px">
                                                <asp:TextBox ID="txtTZNumberClaimBy" onkeypress="validate(event)" runat="server" Width="100px" AutoPostBack="True" CssClass="InputTextClass" MaxLength="10" OnTextChanged="txtTZNumberClaimBy_TextChanged" />
                                            </span>
                                        </td>

                                        <td align="left" class="MapFather" style="width: 10%">שם משפחה
                                        </td>
                                        <td style="width: 12%" align="right">
                                            <asp:TextBox ID="txtLastNameClaimBy" runat="server" />
                                        </td>
                                        <td align="left" class="MapFather" style="width: 10%">שם פרטי
                                        </td>
                                        <td style="width: 12%" align="right">
                                            <asp:TextBox ID="txtFirstNameClaimBy" runat="server" />
                                        </td>
                                        <td align="left" class="MapFather">קרבה למקבל הגמלה
                                        </td>
                                        <td colspan="2" align="left">
                                            <asp:DropDownList ID="ddlRelationship" runat="server"
                                                onmousewheel="return(false)"
                                                DataTextField="RelationshipDesc" DataValueField="RelationshipCode" Width="130px">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="10"></td>
                                    </tr>
                                    <tr>
                                        <td class="MapFather" align="right" style="width: 6%">מספר נייד 
                                        </td>
                                        <td colspan="2" width="20%">
                                            <asp:TextBox ID="txtPhoneNumPatient1" runat="server" MaxLength="15" />
                                        </td>
                                        <td class="MapFather" align="left">טלפון נוסף 
                                        </td>
                                        <td colspan="2" width="20%">
                                            <asp:TextBox ID="txtPhoneNumPatient2" runat="server" MaxLength="15" />
                                        </td>
                                        <td class="MapFather" align="left" dir="ltr">דואר אלקטרוני 
                                        </td>
                                        <td colspan="3" align="right" width="30%">
                                            <asp:TextBox ID="txtEmail" runat="server" Width="99%" onblur="validateMail(this)" MaxLength="30" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdpanelClass" valign="top">
                                <table width="100%" border="0">

                                    <tr>

                                        <td class="MapFather" align="right" width="6%">רחוב 
                                        </td>
                                        <td width="20%">
                                            <%--<asp:TextBox ID="txtAddress" runat="server" Width="90%" />--%>
                                            <asp:TextBox ID="txtStreet" runat="server" Width="150px" MaxLength="50" />
                                        </td>
                                        <td class="MapFather" align="right" style="padding-left: 3px" width="6%">מספר
                                        </td>
                                        <td>
                                           <asp:TextBox ID="txtHouse" runat="server" Width="50px" MaxLength="20" />
                                        </td>
                                        <td class="MapFather" align="right" style="padding-left: 3px" width="6%">ישוב
                                        </td>
                                        <td align="right">
                                            <asp:DropDownList ID="ddlCities" runat="server"
                                                onmousewheel="return(false)"
                                                DataTextField="CityName" DataValueField="CityCode" Width="160px">
                                            </asp:DropDownList>
                                        </td>
                                        <td class="MapFather" align="left">מיקוד
                                        </td>
                                        <td width="10%" align="left">
                                            <asp:TextBox ID="txtZipCode" runat="server" Width="70px" MaxLength="9" />
                                        </td>

                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr>
                            <td align="center" style="height: 20px">
                                <asp:Label ID="Label1" runat="server" Text="הוסף טופס תביעה / מסמך רפואי לשליחה" CssClass="MapGrandfather" />
                            </td>
                        </tr>
                        <tr>
                            <td class="tdpanelClass" style="height: 60px" valign="middle" align="center" runat="server" id="tbltdUploadDocs">
                                <asp:Label ID="lblCreatCalimFirst" runat="server" Text="לצורך העלאת מסמכים, יש ליצור קודם את התביעה " CssClass="MapFatherRed" />
                                <table align="right" style="width: 100%; display: inline" runat="server" id="tblUploadDocs">
                                    <tr>
                                        <td class="MapFather" align="right" style="background-color: aquamarine; width: 90px;">טופס תביעה ידני
                                        </td>
                                        <td>
                                            <asp:FileUpload ID="FileUpload1" runat="server" Width="200px" />
                                            <asp:Button ID="btnCancelUploadClaim" runat="server" Text=" בטל" OnClick="btnCancelUploadClaim_Click" class="btnClassGreen" Width="38px" ToolTip="מבטל בחירת הקובץ לעליה " />
                                        </td>
                                        <td class="MapFather" align="right" style="background-color: lightskyblue">מסמכים נלווים
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddlDocumentsType" runat="server"
                                                onmousewheel="return(false)"
                                                DataTextField="DocumentCodeDesc" DataValueField="DocumentCode" Width="140px">
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:FileUpload ID="FileUpload2" runat="server" />
                                            <asp:Button ID="CancelUploadDoc" runat="server" Text=" בטל" OnClick="CancelUploadDoc_Click" class="btnClassGreen" Width="38px" ToolTip="מבטל בחירת הקובץ לעליה " />
                                        </td>
                                        <td align="left">
                                            <asp:Button ID="btnSaveFiles" runat="server" Text=" שמור קבצים  " OnClick="btnSaveFiles_Click" class="btnClassGreen" Width="85px" />
                                        </td>
                                    </tr>
                                    <tr runat="server" id="trSpecDocs">
                                        <td colspan="6">
                                            <table align="right" style="width: 100%;" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td class="MapFather" align="right" style="background-color: lightskyblue; width: 90px; height: 25px" valign="middle">מסמכים מיוחדים:</td>
                                                    <td style="width: 210px" align="left" valign="bottom">
                                                        <asp:Button ID="btnGetBioSummaryLetter" runat="server" BackColor="#336699" CssClass="btnClassGreen" Height="20px" Text="צירוף מידע ביופסיכוסוציאלי" Width="200px" OnClick="btnGetBioSummaryLetter_Click" />
                                                    </td>
                                                    <td style="width: 50px"></td>
                                                    <td align="right" valign="bottom">
                                                        <input type="button" id="btnOpenSendWin" visible="True" runat="server" class="btnClassGreen" onclick="javascript:viewSendWindow()" value="שליחת טופס תביעה ממוחשב למטופל" style="width: 220px; height: 20px" />
                                                    </td>
                                                </tr>
                                            </table>

                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr>
                            <td style="height: 20px" align="center">
                                <asp:Label ID="lblInfo" runat="server" Text="רשימת מסמכים לשליחה" CssClass="MapGrandfather" />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div style="width: 100%; height: 230px; overflow-y: scroll; vertical-align: top" id="divScroll2" runat="server">
                                    <asp:GridView ID="gvReqDocuments" runat="server" AutoGenerateColumns="False"
                                        HorizontalAlign="Center" Font-Size="14px" Width="97%" DataKeyNames="DocumentCodeType,SendingStatus,OT_GUID"
                                        OnRowCommand="gvReqDocuments_RowCommand"
                                        OnRowDataBound="gvReqDocuments_RowDataBound">
                                        <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign="Top" />
                                        <Columns>
                                            <%--                            <asp:TemplateField HeaderText="מס קובץ" HeaderStyle-HorizontalAlign="Center" Visible="false">
                                <ItemTemplate>
                                    <div dir="ltr" >
                                    </div>
                                </ItemTemplate>
                                <HeaderStyle Width="52px" ForeColor="White" HorizontalAlign="Right"/>
                                <ItemStyle HorizontalAlign="Center" CssClass="MapFather" />
                            </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="סוג" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <div dir="ltr" id="DocI" runat="server">
                                                        <asp:Label ID="lblDocumentType" runat="server" ToolTip='<%# Eval("DocumentID").ToString()+"-"+Eval("DocumentCodeType").ToString() %>' Text='<%# Eval("DocumentCodeDesc").ToString() %>' />
                                                        <asp:Label ID="lblDocumentName" runat="server" Text='<%# Eval("DocumentName").ToString() %>' Visible="false" />
                                                        <asp:Label ID="lblDocumentNumber" runat="server" Text='<%# Eval("DocumentID").ToString() %>' Visible="false" />
                                                        <asp:Label ID="lblDocumentCodeType" runat="server" Text='<%# Eval("DocumentCodeType").ToString() %>' Visible="false" />
                                                    </div>
                                                </ItemTemplate>
                                                <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                                                <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                                            </asp:TemplateField>

                                          <asp:TemplateField HeaderText="הצג">
                                             <ItemTemplate>
                                             <asp:HyperLink ID="lnkShowPdf" runat="server" Target="_blank" ToolTip="הצג PDF">
                                             <img src="../SitePics/Info-icon.png" border="0" width="17px" height="17px" alt="" />
                                             </asp:HyperLink>
                                             <asp:ImageButton ID="btnShowOT" runat="server" ImageUrl="~/SitePics/Info-icon.png"
                                                        Visible="false" CausesValidation="false" border="0" width="17px" height="17px" alt="" />


                                             </ItemTemplate>
                                             <HeaderStyle Width="28px" ForeColor="White" HorizontalAlign="Right" />
                                             <ItemStyle Width="28px" HorizontalAlign="Center" CssClass="MapFather" />
                                            </asp:TemplateField>
 

                                            <asp:TemplateField HeaderText="שם קובץ לביטוח לאומי" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <div dir="ltr">
                                                        <asp:Label ID="lblDocumentNameBL" runat="server" Text='<%# Eval("OutputFileName") %>' />
                                                    </div>
                                                </ItemTemplate>
                                                <HeaderStyle Width="320px" ForeColor="White" HorizontalAlign="Right" />
                                                <ItemStyle Width="320px" HorizontalAlign="Center" CssClass="MapFather" />
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="AddingDate" HeaderText="תאריך יצירה" ItemStyle-CssClass="MapFather"
                                                ItemStyle-HorizontalAlign="Center" DataFormatString="{0:HH:mm dd/MM/yyyy}" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:BoundField DataField="SendingDate" HeaderText="תאריך שליחה" ItemStyle-CssClass="MapFather"
                                                ItemStyle-HorizontalAlign="Center" DataFormatString="{0:HH:mm dd/MM/yyyy}" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:TemplateField HeaderText="סטטוס שליחה" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("SendingStatus") %>' Visible="false" />
                                                    <asp:Label ID="lblStatusTxt" runat="server"
                                                        Text='<%# isAbsorbed(Eval("SendingStatus"), Eval("SendDocDesc"), Eval("BLReceivingDate")) %>' />

                                                </ItemTemplate>
                                                <HeaderStyle Width="140px" ForeColor="White" HorizontalAlign="Right" />
                                                <ItemStyle Width="140px" HorizontalAlign="Center" CssClass="MapFather" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="מחק" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="~/SitePics/trash.png"
                                                        Visible='<%# isDeletable(Eval("SendingStatus"),Eval("UserName")) %>'
                                                        CausesValidation="false" CommandName="DeleteFile" />
                                               </ItemTemplate>
                                                <HeaderStyle Width="70px" ForeColor="White" HorizontalAlign="Right" />
                                                <ItemStyle Width="70px" HorizontalAlign="Center" CssClass="MapFather" />
                                            </asp:TemplateField>

                                        </Columns>
                                        <%--                        <HeaderStyle CssClass="tblGridRowHeader" />
                        <RowStyle BackColor="White" ForeColor="#284775" CssClass="tblDataRow" />--%>
                                        <AlternatingRowStyle BackColor="#d1dbf3" />
                                    </asp:GridView>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="left"></td>
                        </tr>


                    </table>
                    <table width="980px" align="center" border="0">
                        <tr>
                            <td class="tdpanelClass">
                                <table width="100%">
                                    <tr>
                                        <td align="right" width="140px" class="auto-style1">
                                            <asp:Button ID="btnSave" runat="server" BackColor="#336699" Width="130px"
                                                Height="25px" Text="צור תביעה  " CssClass="btnClassGreen" OnClick="btnSave_Click" />
                                        </td>
                                        <td align="right" style="padding-left: 10px" class="auto-style1">
                                            <asp:Button OnClientClick="return CheckManualclaimform(event);" ID="btnSendFiles" runat="server" BackColor="#336699" Width="250px"
                                                Height="25px" Text="שליחת מסמכי תביעה לביטוח לאומי"
                                                CssClass="btnClassGreen" OnClick="btnSendFiles_Click" Enabled="true" />
                                        </td>
                                        <td align="left" class="auto-style1">
                                            <asp:Button runat="server" ID="btnExit" Width="130px"
                                                Height="25px" Text="יציאה" CssClass="btnClassRed" OnClientClick="ExitWin();" TabIndex="18" />
                                        </td>
                                    </tr>
                                </table>
                            </td>

                        </tr>
                    </table>
                </div>
                <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px; position: absolute; top: 45%; left: 48%;">
                    <div class="VEShadow" style="width: 100px; height: 100px"></div>
                    <div class="messageBoxInside" style="width: 100px; height: 100px; background-color: white; border: 1px solid darkgreen">
                        <caption>
                            <img src="../SitePics/indicator.gif" />
                        </caption>
                    </div>
                </div>
                <div class="messageBox" id="divMessage" runat="server" style="position: absolute; top: 200px; left: 450px; display: none;" onclick="this.style.display='none'">
                    <div class="VEShadow"></div>
                    <div class="messageBoxInside">
                        <br />
                        <asp:Label ID="lblError" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
                    </div>
                </div>

                <div class="messageBox" id="divClaims" runat="server" style="position: absolute; width: 460px; top: 150px; height: 300px; left: 200px">
                    <div class="VEShadow" style="width: 460px; height: 300px"></div>
                    <div class="messageBoxInside" style="height: 300px">
                        <table width="450px">
                            <tr>
                                <td align="right"></td>
                            </tr>
                            <tr>
                                <td>
                                    <uc1:RequestThreatmentSteps runat="server" ID="RequestThreatmentSteps" />
                                    <uc1:PacientClaims ID="PacientClaims" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

                <div class="messageBox" id="divSendWin" style="position: absolute; width: 500px; height: 170px; display: none; right: 100px; top: 200px"
                    runat="server">
                    <div class="VEShadow" style="width: 500px; height: 170px"></div>
                    <div class="messageBoxInside" style="width: 500px; height: 170px">

                        <table width="480px">
                            <tr>
                                <td colspan="3" class="Hospital" align="top" style="height: 30px">
                                    <asp:Label ID="lblSendWin" runat="server">שליחת טופס למטופל</asp:Label></td>
                            </tr>
                            <tr id="trChooseFormType" runat="server">
                                <td class="MapFather" align="right">
                                    <asp:Label ID="lblChooseFormType" runat="server">בחר סוג טופס</asp:Label>
                                </td>
                                <td align="right" colspan="2">
                                    <asp:RadioButtonList ID="rdoChooseFormType" runat="server" CssClass="MapFatherBlue" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="טופס רגיל" Value="3" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="טופס החמרה" Value="5" ></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td class="MapFather" align="right">
                                    <asp:Label ID="lblReceipData" runat="server">בחר יעד לשליחה</asp:Label>
                                </td>

                                <td align="right">
                                    <asp:DropDownList ID="sltReceipData" runat="server"
                                        DataTextField="ReceipNumberText" DataValueField="ReceipNumber" Width="250px">
                                    </asp:DropDownList>
                                </td>
                                <td valign="bottom">
                                    <asp:Button runat="server" ID="btnSendFormtoPB" Text="שלח טופס" Width="90px"
                                        CssClass="btnClassGreen" Visible="true" OnClick="btnSendFormtoPB_Click" />

                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" style="height: 40px" valign="middle" align="center">
                                    <asp:Label ID="lblSendMessage" runat="server" CssClass="MapFatherBlue"></asp:Label>
                                </td>
                            </tr>
                            <tr>

                                <td valign="bottom" colspan="3">
                                    <input type="button" id="btnCancel" value="יציאה" style="width: 60px"
                                        class="btnClassRed" onclick="javascript:viewSendWindow()" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="messageBoxNoHeight" id="divPBSendForms" style="position: absolute; width: 720px; display: none; left: 10px; top: 150px" runat="server">
                    <div class="VEShadowNoHeight" style="width: 720px" id="divPBSendFormsShadow" runat="server"></div>
                    <div class="messageBoxInsideNoHeight">
                        <br />
                        <asp:GridView ID="grdPBSendForms" runat="server" CssClass="MapFather" PageSize="6" DataKeyNames="LogRowID,FormStatus"
                            Height="20px" HorizontalAlign="Center" AutoGenerateColumns="False" Width="710px">

                            <HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
                            <Columns>
                                <asp:BoundField DataField="SendDate" HeaderText="ת. שליחה"
                                    ReadOnly="true" DataFormatString="{0:HH:mm dd/MM/yyyy}">
                                    <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="FormTypeDesc" HeaderText="סוג טופס">
                                    <HeaderStyle ForeColor="#FFFFFF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Right" Width="100px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="ReceipTypeInfo" HeaderText="יעד שליחה">
                                    <HeaderStyle ForeColor="#FFFFFF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="FullSenderName" HeaderText="שם שולח">
                                    <HeaderStyle ForeColor="#FFFFFF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Right" Width="100px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="SendStatus" HeaderText="סטטוס שליחה">
                                    <HeaderStyle ForeColor="#FFFFFF"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Right" Width="140px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="ReceiveFormDate" HeaderText="ת. קבלת תשובה" DataFormatString="{0:HH:mm dd/MM/yyyy}">
                                    <HeaderStyle ForeColor="#FFFFFF" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                                </asp:BoundField>
                            </Columns>
                            <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
                            <AlternatingRowStyle BackColor="#d1dbf3" />
                        </asp:GridView>
                        <br />
                    </div>
                </div>
                <asp:HiddenField ID="hdnClaimID" runat="server" />
                <asp:HiddenField ID="hdnPatientID" runat="server" />
                <asp:HiddenField ID="hdnUserName" runat="server" />
                <asp:HiddenField ID="hdnClaimType" runat="server" />
                <asp:HiddenField ID="hdnClaimStatus" runat="server" Value="0" />
                <asp:HiddenField ID="hdnBLClaimCode" runat="server" />
                <asp:HiddenField ID="hdnAdmissionNo" runat="server" />
                <asp:HiddenField ID="hdnUnitCodeCam" runat="server" />
                <asp:HiddenField ID="hdnUnitNameCam" runat="server" />
                <asp:HiddenField ID="hdnAggravation" runat="server" />
                <asp:HiddenField ID="hdnHasManualClaimForm" runat="server" Value="0" />

                <input type="hidden" id="hidClaimFormUrl" runat="server" value="" />
                <input type="hidden" id="hidClaimForm" runat="server" value="" />
                <input type="hidden" id="FormSaved" name="FormSaved" value="0" runat="server" />



                <script type="text/javascript" language="javascript">

                    window.onclick = function (event) {
                        
                        var modal = document.getElementById("myModal");
                        if (modal != undefined) {
                            if (event.target == modal) {
                                modal.style.display = "none";
                            }
                        }
                    }

                    function CheckManualclaimform(event) {

                        
                        var modal = document.getElementById("myModal");
                        //var span = document.getElementsByClassName("close")[0];
                        var span = document.querySelectorAll('.close')[0]
                        var uploadelem = document.getElementById("FileUpload1")
                        span.onclick = function () {
                            modal.style.display = "none";
                        }
                        if (!hdnHasManualClaimForm) {

                            if (event.preventDefault) {
                                event.preventDefault();
                            }
                            else {
                                event.returnValue = false;
                            }
                            modal.style.display = "block";
                            // When the user clicks on <span> (x), close the modal

                        }

                    }

                    function OpenLetterBeforeSend(FilenamePath) {
                        //alert(FilenamePath);
                        
                        win = window.open(FilenamePath, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
                        win.focus();
                    }

                    function OpenLetterFromOTService(Filename, OT_GUID, TableCode) {
                        
                        win = window.open("../MainSite/ViewDocFileFromOT.ashx?Table=" + TableCode + "&FileName=" + Filename + "&OT_GUID=" + OT_GUID, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
                        win.focus();
                    }


                    function validateMail(mail) {
                        
                        var EMAIL_REGEX = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;

                        if (mail.value.length > 0) {

                            if (!EMAIL_REGEX.test(mail.value)) {
                                mail.value = '';
                                mail.focus();
                  
                   var message = document.getElementById("<%=lblError.ClientID %>");
                                
                                message.value = 'כתובת המייל אינה תקינה' + '\n' + 'יש להקליד כתובת תקינה בפורמט user@domain.com';
                                // box.style.display = 'inline';
                                alert(message.value);

                            }
                            ;
                        }
                    }

                    function validate(evt) {
                        
                        var theEvent = evt || window.event;

                        // Handle paste  // onpaste='validate(event)'
                        /* if (theEvent.type === 'paste') {
                             alert(window.event.clipboardData.getData());
                             //alert(theEvent.clipboardData.getData('text/plain'));
              
                             theEvent.returnValue = false;
                             return;
                             //key = '';event.clipboardData.getData('text/plain');
                         } else {*/
                        // Handle key press
                        var key = theEvent.keyCode || theEvent.which;
                        key = String.fromCharCode(key);
                        //}
                        var regex = /[0-9]/;
                        if (!regex.test(key)) {
                            theEvent.returnValue = false;
                            if (theEvent.preventDefault) theEvent.preventDefault();
                        }
                    }

                    function cancelBack() {
                        //alert(event.keyCode + '\n' + event.srcElement.readOnly + '\n' + event.srcElement.disabled + '\n' + event.srcElement.form);
                        
                        if (event.keyCode == 8 && (event.srcElement.form == null || event.srcElement.readOnly || event.srcElement.disabled)
                            //&&
                            //(event.srcElement.form == null || event.srcElement.isTextEdit == false)
                        ) {
                            event.cancelBubble = true;
                            event.returnValue = false;
                        }
                    }

                </script>



                <script type="text/javascript" language="javascript">

                   <%-- window.onload = function () {
                        // Replace 'btnPostBack' with the actual ID of your button control
                        var btnPostBack = document.getElementById('<%= btnPostBack.ClientID %>');
                        __doPostBack(btnPostBack.id, ''); // Trigger the postback
                    };--%>
                    function ExitWin() {
                        //parent.parent.GB_hide();
                        
                        var FormSavedparam = document.getElementById('FormSaved');
                        
                        if (FormSavedparam.value == '1') {
                            // Get the current URL
                            var currentUrl = window.location.href;

                            // Remove the current file name from the URL
                            var baseUrl = currentUrl.substring(0, currentUrl.lastIndexOf("?") + 1);
                            var baseUrl2 = baseUrl.substring(0, baseUrl.lastIndexOf("/") + 1);
                            // Set the new URL with the new file name
                            parent.parent.location.href = baseUrl2 + 'FDClaimsList.aspx';

                            parent.parent.GB_hide();
                            //parent.parent.test();

                            
                        }
                        else {
                            parent.parent.GB_hide();
                            //parent.parent.location.reload();
                        }

                        
                    }

                 

                 

                    function onUpdating() {
                        // get the update progress div
                        
                        var updateProgressDiv = $get('updateProgressDiv');
                        // make it visible
                        updateProgressDiv.style.display = 'inline';

                    }

                    function onUpdated() {
                        // get the update progress div
                        
                        var updateProgressDiv = $get('updateProgressDiv');
                        // make it invisible
                        updateProgressDiv.style.display = 'none';
                    }
                    function GetFilePath() {
                        
                        var fnm = document.getElementById("<%=hidClaimForm.ClientID %>");
                           var fnmUrl = document.getElementById("<%=hidClaimFormUrl.ClientID %>");
                           win = window
                               .open(fnmUrl.value + fnm.value, "PdfClaimFile", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=100,left=100,width=700px,height=700px");

                           win.focus();
                    }
                    function viewSendWindow() {

                        
                        var divSend = document.getElementById("<%=divSendWin.ClientID %>");
                        var SendMessage = document.getElementById("<%=lblSendMessage.ClientID %>");
                        SendMessage.innerText = ""; 
                        if (divSend.style.display == 'none')
                            divSend.style.display = 'inline';
                         else
                            divSend.style.display = 'none';
                    }
                    function viewPBSendHistory() {
                        
                        var divL = document.getElementById("<%=divPBSendForms.ClientID %>");
                        var divShadow = document.getElementById("<%=divPBSendFormsShadow.ClientID %>");
                        if (divL.style.display == 'none') {
                            divL.style.display = 'inline';
                            divShadow.style.height = divL.clientHeight;

                        }
                        else
                            divL.style.display = 'none';
                    }
                </script>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender" runat="server" TargetControlID="pnlFormUpdate" BehaviorID="animation">

            <Animations>
<OnUpdating>
<Parallel duration="0">
<%-- place the update progress div over the gridview control --%>
<ScriptAction Script="onUpdating();" /> 
<%-- fade-out the GridView --%>
<FadeOut minimumOpacity=".5" />
</Parallel>
</OnUpdating>
<OnUpdated>
<Parallel duration="0">
<%-- fade back in the GridView --%>
<FadeIn minimumOpacity=".5" />
<%--find the update progress div and place it over the gridview control--%>
<ScriptAction Script="onUpdated();" />
</Parallel>
</OnUpdated>
            </Animations>

        </asp:UpdatePanelAnimationExtender>
    </form>
</body>
</html>
