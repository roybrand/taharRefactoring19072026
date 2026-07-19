<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementsUndoneAUtoStat.aspx.cs" Inherits="MainSite_RequirementsUndoneAUtoStat" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:84%;height:400px;border: 1px solid #0066CC;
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
         
         .InputTextClass
         {}
         
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
    <table style="width:100%;height:100%;" border=0>
        <tr>
            <td align=center valign=middle class="Hospital" colspan=5>
                <asp:Label ID=lblRequestsListHeader runat=server>דרישות שלא השתנו אוטומטית לסגור  (בעקבות תשלום)</asp:Label>
            </td>
        </tr>  
        <tr>
            <td align=center colspan=2>
            <table width=70% class=tdpanelClass> 
                 <tr align="right">
                                <td>
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                </td>
                                <td dir="rtl">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnFromDate" 
                                        PopupPosition="BottomLeft" TargetControlID="inpFromDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="8" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnFromDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="9" />
                                </td>
                      <td >
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                </td>
                                <td dir="rtl" style="margin-right: 120px;width:100px" >
                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" 
                                        TargetControlID="inpToDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="10" Width="65px" ></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="11" />
                                </td>
                             <td >
                                    <asp:Label ID="lblViewed" runat="server" CssClass="MapFather">נקרא</asp:Label>
                                </td>
                                <td dir="rtl" style="margin-right: 120px;width:200px" >
                                  <asp:CheckBox ID="inpViewed" runat="server" Text=""  TabIndex="18"/>
                                </td>
                       <td align="center">                                    
                                                <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                                    onclick="btnSearch_Click" TabIndex="15" Text="הצג דרישות" />
                                            </td>                                                               
                                            <td align="center">
                                                <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                            onclick="btnClear_Click" TabIndex="16" Text="נקה תחום" />
                                            </td>
                            </tr>  
                
            </table>
            </td>
        </tr>
    </table>
    <table width="100%">        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center colspan=2>
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות בתחום המבוקש</asp:Label>
            </td>
        </tr>        
       <tr> 
         
         <td align=left colspan=2  style="padding-left:100px"><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenUndoneAutoStatPrint()" Text="הפק דוח"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
    
        </tr>
        <tr>
            <td align="center" valign=top colspan=2 dir=ltr style="width:100%">
             <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
               <div dir="rtl">             
               <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  
                HorizontalAlign="Center" Width="98%" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting"  AllowPaging="True" DataKeyNames="RequirementID,RowID,isFather,WasViewed" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>                    
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementID">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                        <ItemTemplate>           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("FullRequirementNumber") %>' onclick=""></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="בקשה" SortExpression="FullRequestNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequestID" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequestID","javascript:OpenRequestProps({0},1)") %>' Text='<%# Bind("FullRequestNumber") %>' Width=80px ></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="GroupDesc" HeaderText="קבוצת גורם"  ReadOnly=true SortExpression="GroupDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=15%/>
                    </asp:BoundField>     

                    <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName"  SortExpression="RequesterName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=18% />
                    </asp:BoundField>

                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=9% />
                    </asp:BoundField >

                    <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName" SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=12% />
                    </asp:BoundField >

                    <asp:BoundField DataField="CancelReason" HeaderText="סיבה"  SortExpression="CancelReason"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=15% />
                    </asp:BoundField >

                    <asp:BoundField DataField="CreateDate" HeaderText="תאריך תשלום" SortExpression="CreateDate" DataFormatString="{0:dd/MM/yyyy HH:mm}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=10%  />
                    </asp:BoundField >

                    <asp:TemplateField HeaderText="האם נצפה">
                      
                        <ItemTemplate>
                           <asp:DropDownList AutoPostBack="true" id="inpYesNo" runat="server" OnSelectedIndexChanged="inpYesNo_SelectedIndexChanged" Width="55px" DropDownStyle="DropDownList" CssClass=CustomComboBoxStyle>
                                <asp:ListItem Value="1" Text="כן" ></asp:ListItem>
                                 <asp:ListItem Value="0" Text="לא"></asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="6%" />
                    </asp:TemplateField>

                     
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <PagerSettings Visible="False" />
            </asp:GridView>                   
           </div> 
            
            </td>
        </tr>
        <tr>
            <td>
                 
                &nbsp;</td>
        </tr>
         <tr>
            <td style="height:18px" align="center"  dir=rtl colspan=2>
            <table width=80% cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
    </table>
   
    <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
        <div class="VEShadow" > </div>
            <div class=messageBoxInside>
                    <br />
                    <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
            </div>
        </div>      
       
    <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
     
        <script language=javascript>
            function RefreshPage() {

                btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                btnRefresh1.click();
            }
            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
            if (document.getElementById("<%=grdResult.ClientID %>") != null)
                 FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
            function FreezeGridViewHeader(gridID, wrapperDivCssClass) {
                var grid = document.getElementById(gridID);

                if (grid != null) {
                    grid.style.visibility = 'hidden';

                    var div = null;

                    if (grid.parentNode != null) {
                        //Find wrapper div output by GridView
                        div = grid.parentNode;
                        if (div.tagName == "DIV") {
                            div.className = wrapperDivCssClass;
                            div.style.overflow = "auto";
                        }
                    }
                    var tags = grid.getElementsByTagName('TBODY');
                    if (tags != null) {
                        var tbody = tags[0];
                        var trs = tbody.getElementsByTagName('TR');
                        var headerHeight = 8;
                        if (trs != null) {
                            headerHeight += trs[0].offsetHeight;
                            var headTR = tbody.removeChild(trs[0]);

                            var head = document.createElement('THEAD');
                            head.appendChild(headTR);
                            grid.insertBefore(head, grid.firstChild);
                        }
                        //Needed for Firefox
                        tbody.style.height =
                      (div.offsetHeight - headerHeight) + 'px';
                        tbody.style.overflowX = "hidden";
                        tbody.overflow = 'auto';
                        tbody.overflowX = 'hidden';
                    }
                    grid.style.visibility = 'visible';
                }
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(EndRequest);
            var CurrentTitle = "";
            function EndRequest(sender, args) {
                if (document.getElementById("<%=grdResult.ClientID %>") != null)
                    FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
              

            }
            function ValidateDate(objdate) {
              
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }

         
     </script>
      
    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
        </ContentTemplate>        

        </asp:UpdatePanel>
        </asp:Content>
