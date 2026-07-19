<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Logs.aspx.cs" Inherits="MainSite_LogServices" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" runat="Server">
    <style type="text/css">
    .Grid * {
        color: black;
        font-family: sans-serif;
    }

    .Grid td, .Grid th {
        border: 1px solid gray;
    }

    .noRecords {
        font-size: large;
        font-family: sans-serif;
        margin: auto;
        padding: 70px;
    }

    img {
        height: 25px;
        width: 25px;
    }

    tr.details td {
        text-align: left;
        max-width: 1000px;
        overflow: auto;
        direction:ltr;
    }

    b {
        text-decoration: underline;
    }

    b + div {
        padding-bottom: 0.5em;
    }

    .Grid input[type="image"] {
        display: block;
        width: 25px;
    }

  </style>

    <div>
        <div class="Hospital">
            <asp:Label ID="lblListHeader" runat="server">דוח מעקב לוגים</asp:Label>
        </div>

        <div id="parameterWarpper" style="text-align: right">
            <table class="tdpanelClass">
                <tr>
                    <td class="MapFather">מוסד</td>
                    <td>
                        <asp:DropDownList ID="inpMosadList" runat="server" CssClass="MapFather" DataValueField="UnitCode" DataTextField="UnitDesc">
                        </asp:DropDownList>
                    </td>
                    <td class="MapFather">ת.ז.</td>
                    <td>
                        <asp:TextBox ID="inpTZ" runat="server"></asp:TextBox></td>
                    <td>
                        <asp:CheckBox CssClass="MapFather" Text="הצג XML" runat="server" Checked="true" ID="displayAsXML" />
                    </td>
                </tr>
                <tr>
                    <td class="MapFather">שם שירות</td>
                    <td>
                        <asp:DropDownList ID="DDLServiceHeb" runat="server" CssClass="MapFather" DataValueField="UnitCode" DataTextField="UnitDesc">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label></td>
                    <td dir="rtl">
                        <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy" PopupButtonID="btnFromDate" PopupPosition="BottomLeft" OnClientShowing="showDate"></asp:CalendarExtender>
                        <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" Width="65px" onchange="ValidateDate(this)" TabIndex="8"></asp:TextBox>
                        <asp:ImageButton ID="btnFromDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="9" />
                    </td>
                    <td>
                        <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label></td>
                    <td dir="rtl">
                        <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID="inpToDate" Format="dd/MM/yyyy" PopupButtonID="btnToDate" PopupPosition="BottomLeft" OnClientShowing="showDate"></asp:CalendarExtender>
                        <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" Width="65px" onchange="ValidateDate(this)" TabIndex="10"></asp:TextBox>
                        <asp:ImageButton ID="btnToDate" ImageUrl="~/SitePics/Calendar.png" runat="server" TabIndex="11" />
                    </td>

                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="הצג לוגים" CssClass="btnClassGreen" Width="120px" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnClear" runat="server" Text="נקה" CssClass="btnClassGreen" OnClick="btnClear_Click" />
                    </td>
                </tr>

            </table>
        </div>


        <div id="resultWarpper" style="text-align: center">
            <div class="divResultLog" id="divResultLog" runat="server" visible="false">
                <table style="border: 1px" class="Grid">
                    <tr>
                        <td align="right" valign="top" colspan="2" dir="rtl" style="height: 400px;">
                            <div>
                                <table>
                                    <tr>
                                        <th></th>
                                        <th>שירות
                                        </th>
                                        <th>תיאור שירות
                                        </th>
                                        <th>תאריך
                                        </th>
                                        <th>משתמש
                                        </th>
                                        <th>IP
                                        </th>
                                        <th>סטטוס
                                        </th>
                                        <th>שגיאה
                                        </th>
                                        <th>הודעה
                                        </th>
                                        <th>ת.ז.
                                        </th>
                                        <th>מוסד
                                        </th>
                                    </tr>

                                    <asp:Repeater ID="drRepeater" runat="server" ItemType="System.Data.DataRow">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="ImageButton2" runat="server" CommandArgument='<%# Item["Id"].ToString() %>' CommandName="plus" OnClick="InitPlusdetails" ImageUrl="~/SitePics/plus.png" />
                                                    <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%# Item["Id"].ToString() %>' CommandName="info" OnClick="InitPlusdetails" ImageUrl="~/SitePics/Info-icon.png" />
                                                </td>
                                                <td><%# Item["HebService"].ToString() %>&nbsp;</td>
                                                <td><%# Item["shortService"].ToString() %>&nbsp;</td>
                                                <td><%# Item["Date"].ToString() %>&nbsp;</td>
                                                <td><%# Item["CurrentUser"].ToString() %>&nbsp;</td>
                                                <td><%# Item["IP"].ToString() %>&nbsp;</td>
                                                <td>
                                                    <img src='<%# Item["IsSuccess"].ToString() == "True"? "../SitePics/success.png":"../SitePics/error.png" %>' alt="" />
                                                </td>
                                                <td><%# Item["ErrorDesc"].ToString() %>&nbsp;</td>
                                                <td><%# Item["UserMessage"].ToString() %>&nbsp;</td>
                                                <td><%# Item["TZnumber"].ToString() %>&nbsp;</td>
                                                <td><%# Item["Mosad"].ToString() %>&nbsp;</td>

                                            </tr>
                                            <tr style="display: none;" id="plus<%# Item["Id"] %>" class="details">
                                                <td colspan='11'><div class="wrapper"></div></td>
                                            </tr>
                                            <tr style="display: none;" id="info<%# Item["Id"] %>" class="details">
                                                 <td colspan='11'><div class="wrapper"></div></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </table>

                                <asp:Label ID="noRecords" runat="server" Visible="false" CssClass="noRecords">לא נמצאו רשומות</asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    <script type="text/javascript">

                function ValidateDate(objdate) {
         //var toDate = document.getElementById("<%=inpToDate.ClientID %>");
         //var fromDate = document.getElementById("<%=inpFromDate.ClientID %>");
                    //if (toDate <= fromDate)
                    //    alert("טווח התאריכים לא תקין");
        }

        function initLogDetails(id, el) {
            var tr = document.getElementById(id);
            if (tr.style.display == "none") {
                tr.style.display = "table-row";
                tr.getElementsByClassName('wrapper')[0].innerHTML = el;
            } else
                tr.style.display = "none";
        }
    </script>
</asp:Content>
