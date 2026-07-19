<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FDCreateClaimPanel.ascx.cs" Inherits="Controls_FDCreateClaimPanel" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<link rel="stylesheet" href="../ControlsPics/StyleSheet.css" type="text/css" />
<link href="../App_Themes/MainSite/StyleSheet.css" rel="stylesheet" type="text/css" />

<style type="text/css">

        .tooltip .tooltiptext 
        {
                visibility: hidden;
                background-colo : cornflowerblue;
                color: #fff;            border-radius: 8px;
                text-align:right;
                padding: 5px 15px 5px 15px;
                position:absolute;
                z-index: 1;
          
         }

        .tooltip:hover .tooltiptext 
        {
          visibility: visible;
        }


   .tdpanelClass
    {
     width:100%;
    }

  #ctl00_mainForm_FDCreateClaimPanel_chkList label {
        display: inline-block;
        margin-right: 10px; /* Adjust spacing between items */
        white-space: nowrap; /* Prevent wrapping to the next line */
    }





    </style>



<script src="../JSFunctions/Requests.js" language="javascript" type="text/javascript"></script>
<script src="../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>



<asp:UpdatePanel ID="pnlCreateClims" runat="server">
    <ContentTemplate>
        <script type="text/javascript" lang="javascript">
           
           
                function validate(evt) {
                    var theEvent = evt || window.event;

                    // Handle key press
                    var key = theEvent.keyCode || theEvent.which;
                    key = String.fromCharCode(key);
                    var regex = /[0-9]/;
                    if (!regex.test(key)) {
                        theEvent.returnValue = false;
                        if (theEvent.preventDefault)
                            theEvent.preventDefault();
                    }
                }
        </script>
        <input type="hidden" id="hidClaimFormUrl" runat="server" value="" />
        <input type="hidden" id="hidClaimType" runat="server" value="" />
<table class="tdpanelClass" id="checkboxtable"  runat="server">
    <tr>
        <td>
            <asp:CheckBoxList ID="chkList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkList_SelectedIndexChanged" RepeatDirection="Horizontal">
                            
            </asp:CheckBoxList>
            <%--<asp:CheckBoxList ID="chkList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkList_SelectedIndexChanged" RepeatDirection="Horizontal">
                <asp:ListItem Text="התפתחות הילד" Value="childdevelop"></asp:ListItem>
                <asp:ListItem Text="בריאות הנפש" Value="mentalhealth"></asp:ListItem>
                <asp:ListItem Text="יחידות להמשך טיפול" Value="unitfortreatment"></asp:ListItem>
                <asp:ListItem Text="מרפאות גריאטריות" Value="gariatricclinics"></asp:ListItem>
                <asp:ListItem Text="מרפאות ראשוניות" Value="primaryclinics"></asp:ListItem>
                <asp:ListItem Text="מרכז בריאות הילד" Value="childhealthcenter"></asp:ListItem>
                <asp:ListItem Text="מרכז בריאות האשה" Value="womanhealthcenter"></asp:ListItem>
                <asp:ListItem Text="מרכז רפואי בקהילה" Value="professionalclinic"></asp:ListItem>
            </asp:CheckBoxList>--%>
        </td>
    </tr>
</table>


        <table style="width: 100%; height: 100%;" border="0" dir="rtl" class="tdpanelClass">



            <tr align="right" style="padding-bottom: 10px">

                <td width="5%" align="center">
                    <asp:Label ID="lblClaimType" runat="server" CssClass="MapFather">סוג תביעה</asp:Label>
                </td>

                <td width="13%" style="padding-bottom: 6px" align="left">
                    <asp:ComboBox ID="inpClaim" runat="server" AutoCompleteMode="Suggest"
                        CssClass="CustomComboBoxStyle"
                        DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="130px"
                        OnSelectedIndexChanged="inpClaim_SelectedIndexChanged"
                        AutoPostBack="True" />
                </td>

                <td width="14%" align="left" dir="rtl">
                    <asp:Button
                    ID="btnDownLoadClaimForm"
                    runat="server"
                    CssClass="btnClassGreen"
                    ToolTip="הורדת טופס תביעה בהתאם לסוג הנבחר"
                    ImageUrl="~/SitePics/pdf.png"
                    Text="הורדת טופס תביעה"
                    OnClick="btnDownLoadClaimForm_Click" />


                </td>
                <!--added eyal 25.06.2023-->

                <td width="3%" style="padding-bottom: 6px" align="right" />
                <td width="5%" style="padding-bottom: 2px" align="center">
                    <asp:Label ID="lblUnit" runat="server" CssClass="MapFather">מחלקה</asp:Label>
                </td>
                <td width="15%" align="right">
                    <asp:DropDownList ID="inpUnit" runat="server" AutoCompleteMode="Suggest" CssClass="CustomComboBoxStyle"
                        DropDownStyle="DropDownList" Height="17px" TabIndex="2" Width="180px"
                        OnSelectedIndexChanged="inpUnit_SelectedIndexChanged" AutoPostBack="True" />
                </td>

                <!--end added eyal 25.06.2023-->

                <td width="5%" align="left">
                    <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                </td>

                <td width="7%">
                    <asp:TextBox ID="inpTZNumber" runat="server"
                        AutoPostBack="True"
                        CssClass="InputTextClass" MaxLength="10"
                        onkeypress="validate(event)"
                        OnTextChanged="inpTZNumber_TextChanged"
                        TabIndex="3" Width="90px" />
                </td>

                <td width="16%" align="right">
                    <asp:Label ID="lblPatient" CssClass="MapFather" runat="server" />
                </td>

                <td width="16%" align="right">
                    <asp:Literal ID="LiteralClaims" runat="server" />
                </td>

                <td width="14%" align="left">
                    <asp:HyperLink ID="lnkOpenClaim" runat="server"    >
                        <asp:Button  ID="btnOpenClaim" runat="server" Width="100px"
                            CssClass="btnClaimClassGreen" Text="צור תביעה" CausesValidation="false"
                            Visible="true" />
                    </asp:HyperLink>
                </td>

                <td align="right" dir="rtl">
                    <asp:Button
                        ID="btnClear" runat="server"
                        CssClass="btnClassGreen" Width="100px"
                        OnClick="btnClear_Click"
                        Text="נקה שדות" />
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server" />
                </td>
            </tr>
        </table>
        

    </ContentTemplate>

</asp:UpdatePanel>


