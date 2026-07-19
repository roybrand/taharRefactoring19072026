<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DTMManagment.aspx.cs" Inherits="MainSite_DTMManagment" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register src="~/Controls/GeneralPaymentPanell.ascx" tagname="GeneralPaymentPanel" tagprefix="uc1" %>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:720px;height:270px;border: 1px solid #0066CC;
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
        
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:980px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת דתמ"ים</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=880px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=860px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                               <td >
                                    <table width=100% cellpadding=2 cellspacing=0>
                                        <tr>
                                         <td style="width:60px" align=right><asp:Label ID=lblFilterType runat=server CssClass=MapFather>סוג סינון</asp:Label></td>
                                <td dir=rtl style="width:140px" ><asp:DropDownList ID=inpFilterType runat=server TabIndex=1 Width=120 
                                        AutoPostBack="True" 
                                        onselectedindexchanged="inpFilterType_SelectedIndexChanged"  >
                                    <asp:ListItem Selected="True" Value="1">לפי גורם מבקש</asp:ListItem>
                                    <asp:ListItem Value="2">לפי סטטוס</asp:ListItem>
                                    <asp:ListItem Value="3">לפי מס' דת"מ</asp:ListItem>
                                     <asp:ListItem Value="4">לפי מס' קבלה</asp:ListItem>
                                    </asp:DropDownList></td>
                                             <td style="width:80px" align=right><asp:Label ID=lblRequesters runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                               <td dir=rtl style="width:220px;" ><asp:DropDownList ID=inpRequesters runat=server 
                                         TabIndex=2              Width=200 AutoPostBack="True" 
                                       onselectedindexchanged="inpRequesters_SelectedIndexChanged" 
                                       DataTextField="RequesterName" DataValueField="RequesterRowID"  ></asp:DropDownList>
                                
                                </td>
                             
                                <td style="width:110px"><asp:Label ID=lblDatamNumber runat=server CssClass=MapFather>איתור לפי מס' דת"מ</asp:Label></td>
                                <td dir=rtl ><asp:TextBox ID=txtDatamNumber runat=server Width=70px TabIndex=4 ></asp:TextBox></td>
                                 <td style="width:100px" align=left valign=bottom>
                                     &nbsp;</td>
                                        </tr>
                                           <tr>
                                         <td  align=right></td>
                                <td dir=rtl  ></td>
                                            <td  align=right><asp:Label ID=lblStatus runat=server CssClass=MapFather>סטטוס דת"מ</asp:Label></td>
                                <td dir=rtl  ><asp:DropDownList ID=inpStatus runat=server TabIndex=3 Width=200 
                                        onselectedindexchanged="inpStatus_SelectedIndexChanged" 
                                        DataTextField="DTMStatusDesc" DataValueField="DTMStatus"  ></asp:DropDownList></td>
                               
                                <td ><asp:Label ID=lblClinicBill runat=server CssClass=MapFather>איתור לפי מס' קבלה</asp:Label></td>
                                <td dir=rtl ><asp:TextBox ID=inpClinicBill runat=server Width=70px TabIndex=4 ></asp:TextBox></td>
                                <td style="width:100px" align=left valign=bottom>
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג דת''מים" 
                                         CssClass=btnClassGreen Width=95% onclick="btnSearch_Click" TabIndex=4/></td>
                                        </tr>
                                    </table>
                                </td>
                                
                                                                
                               
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr >
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server ></asp:Label></td>
                   </tr>
        
        
        <tr>
            <td align=center valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                  <input type=hidden id=hidPageCode runat=server value=0 />
            
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="700px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="DTMCode, RequirementMerukazID,DTMStatus,TotalSumToPay"  AllowPaging="True" t>
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
               
                   <asp:BoundField DataField="TotalSumToPay" HeaderText="סכום" 
                        SortExpression="TotalSumToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                         <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                        SortExpression="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px />
                    </asp:BoundField >
                       <asp:BoundField DataField="DTMStatusDesc" HeaderText="סטטוס" 
                        SortExpression="DTMStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=160px />
                    </asp:BoundField >
                       <asp:BoundField DataField="DTMDevelopeDate" HeaderText="ת. דת''מ" 
                        SortExpression="DTMDevelopeDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=100px/>
                    </asp:BoundField >
                    
                    <asp:TemplateField HeaderText="מס' דת''מ" SortExpression="DTMCode">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkDTM" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("DTMCode","../MainSite/DTMRequirements.aspx?DTMCode={0}") %>' Text='<%# Bind("DTMNumberMosad") %>' Width=55px onclick="return GB_showCenter('פרטי דתמ', this.href,550,940)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True" 
         oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True" 
         oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                    
                
                </Columns>
                <PagerSettings Visible=false />
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
        <tr>
             <td style="height:18px" align=center  dir=rtl>
            <table width=700px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblTotals runat=server>
           <tr>
            <td align=right style="width:30px" dir=rtl class=MapFather>ש"ח</td>
                <td align=right style="width:80px" >
                 <asp:Label ID="txtTotalSum" runat="server" CssClass="NewsHead"></asp:Label>
                 </td>
                <td align=left  dir=rtl class=MapFather style="padding-left:10px">סה"כ לתשלום</td>
              
            </tr>
            
            </table>
        </tr>
         <tr>
            <td style="height:18px" align=center  dir=rtl>
            <table width=570px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
        <tr>
           <td>
             <table width=700px cellpadding=0 cellspacing=0 dir=rtl border=0 id=tblPaymentPanel runat=server>
           <tr>
              <td class=tdpanelClass valign=top  style="height:48px">
                                       <div id=divPayments runat=server style="display:inline"><uc1:GeneralPaymentPanel ID="PaymentPanel" runat="server" /></div>
                                       <div id=divblank runat=server>&nbsp;</div>
                                </td>
                                </tr>
              </table>
           </td>
                                 
         <tr>
        <td align=center>
            <table cellpadding=2 cellspacing=0 dir=ltr width=731px id=tblButtons runat=server>
                <tr>
                                            
                     <td align=left>       
                        <asp:Button runat=server id=btnDTMReminder Text="תזכורת דת''מ" Width=100px 
                            CssClass=btnClassGreen onclick="btnDTMReminder_Click"  /> 
                            <asp:Button runat=server id=btnRepeatSend Text="שליחה חוזרת" Width=100px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click"  />
                            
                                <asp:Button ID="btnNonEqual" runat="server" CssClass="btnClassGreen" 
                                    Text="ללא התאמה" Width="100px" onclick="btnNonEqual_Click" 
                             Visible="False" />
                            <asp:Button runat=server id=btnPrint Text="הדפסת רשימה דת''מ" Width=140px 
                            CssClass=btnClassGreen  />
                            </td>
                            
                 </tr>
            </table>
        </td>
    </tr>
        </table>
        <asp:Button ID=btnMakePayment runat=server onclick="btnMakePayment_Click" style="display:none" />
          <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        
        <script language=javascript>
            function RunPayment() {
                var btn = document.getElementById("<%=btnMakePayment.ClientID %>");
                btn.click();
             }

            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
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

            function EndRequest(sender, args) {
                FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');

            }
            function RefreshPage() {

                btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                btnRefresh1.click();
            }
           
     </script>
        </ContentTemplate>
        </asp:UpdatePanel>
        </asp:Content>
