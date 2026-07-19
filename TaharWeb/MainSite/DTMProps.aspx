<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DTMProps.aspx.cs" Inherits="MainSite_DTMProps" Theme="MainSite"%>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<%@ Register src="~/Controls/GeneralPaymentPanell.ascx" tagname="GeneralPaymentPanel" tagprefix="uc1" %>\
<%@ Register src="~/Controls/DTMCancelWin.ascx" tagname="DTMCancelWin" tagprefix="uc10" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>פרטי DTM</title>
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
        <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:900px;height:250px;border: 1px solid #0066CC;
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
   
</head>
<body dir=rtl>
    <form id="form1" runat="server">
          <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" >
 </asp:ToolkitScriptManager >

  <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:910px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת דרישות לדת"מ</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center >
            <table width=900px  id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=880px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                              <td style="width:80px"><asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:200px;" >
                                    <asp:Label ID=inpRequester runat=server CssClass=NewsHead></asp:Label>
                                </td>
                               <td style="width:80px"><asp:Label ID=lblDtm runat=server CssClass=MapFather>מס' דת"מ</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:100px;" >
                                    <asp:Label ID=inpDtm runat=server CssClass=NewsHead></asp:Label>
                                </td>
                                 <td style="width:80px"><asp:Label ID=lblStatus runat=server CssClass=MapFather>סטטוס</asp:Label>&nbsp;</td>
                               <td dir=rtl style="width:200px;" >
                                    <asp:Label ID=inpStatus runat=server CssClass=NewsHead></asp:Label>
                                </td>
                               
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
   </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות בדת"מ</asp:Label></td>
        </tr>
        
        
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="880px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,ispayed,RemainToPay,CostAfterDiscount,InnerStatus,DTMNumber"  AllowPaging="false">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                <asp:BoundField DataField="isPayed" HeaderText="שולם" 
                        SortExpression="isPayed" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="30px"/>
                    </asp:BoundField >
                   <asp:BoundField DataField="RemainToPay" HeaderText="עלות סופית" 
                        SortExpression="RemainToPay" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px  />
                    </asp:BoundField >
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px />
                    </asp:BoundField >
                               
                         <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >

                    <asp:BoundField DataField="RequesterSimuhin" HeaderText="אסמכתא" 
                        SortExpression="RequesterSimuhin" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                    <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                    
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","javascript:OpenRequirementProps({0})") %>' Text='<%# Bind("FullRequirementNumber") %>' Width=80px ></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                    <HeaderTemplate>
                            <span style="color:White">סמן</span>
                            <br />
                            <asp:CheckBox ID="chkisAllChecked" runat="server" AutoPostBack="True"      oncheckedchanged="chkisAllChecked_CheckedChanged" />
                     
                    </HeaderTemplate>
                        <ItemTemplate>
                             <asp:CheckBox ID="chkisChecked" runat="server" AutoPostBack="True"    oncheckedchanged="chkisChecked_CheckedChanged" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign=Center />
                        <HeaderStyle HorizontalAlign=Center Width=60px/>
                    </asp:TemplateField>
                </Columns>
             
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
        <tr>
             <td style="height:18px" align=left  dir=rtl>
            <table width=95% cellpadding=0 cellspacing=0 dir=ltr border=0>
           <tr>
              <td align=right style="width:70px" Class="NewsHead">
                 <asp:Label ID="txtTotalSum" runat="server" CssClass="NewsHead"></asp:Label>
                   </td>
                <td align=center style="width:130px" dir=rtl class=MapFather>סה"כ לתשלום</td>
               <td align=right dir=rtl>
                <asp:Label ID=lblWarrning runat=server CssClass=MapFatherRed>*במקרה ויבוצע תשלום חלקי, על שאר הדרישות יווצר דת''ם חדש </asp:Label>
            </td>
        </tr>
            </table>
            </td>
        </tr>
         <tr>
            <td style="height:30px" align=left  dir=rtl>
            <table width=900px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server >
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
                                    <td class=tdpanelClass valign=top  style="height:48px">
                                       <div id=divPayments runat=server  style="display:inline"><uc1:GeneralPaymentPanel ID="PaymentPanel" runat="server" /></div>
                                       <div id=divblank runat=server>&nbsp;</div>
                                </td>
                                </tr>
       <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr width=700x>
                <tr>
                    <td>
                        <asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="ExitWin()"/>
                            
                            <asp:Button runat=server id=btnRepeatSend Text="שליחה חוזרת" Width=120px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click"  />

                              <asp:Button runat=server id=btnSendDTmUpdated 
                            Text="שליחת דת&quot;מ מעודכן" Width=140px 
                            CssClass=btnClassGreen onclick="btnSendDTmUpdated_Click"  />
                            
                        <asp:Button runat=server id=btnDTMReminder Text="תזכורת דת''מ" Width=100px 
                            CssClass=btnClassGreen onclick="btnDTMReminder_Click"  Visible=false/>
                            
                                <asp:Button ID="btnNonEqual" runat="server" CssClass="btnClassGreen" 
                                    Text="ללא התאמה" Width="120px" onclick="btnNonEqual_Click" Visible=false/>
                            
                            <asp:Button runat=server id=btnDelete Text="ביטול דרישת תשלום" Width=120px 
                            CssClass=btnClassRed TabIndex="13" onclick="btnDelete_Click" />
                                                <asp:Button runat=server id=btnPrint Text="הדפסה" Width=120px 
                            CssClass=btnClassGreen onclick="btnRepeatSend_Click" Visible=false />

                   
                    </td>
                </tr>
            </table>
        </td>
    </tr>
        </table>
        <asp:HyperLink ID="lnlModal" runat="server" style="display:none"></asp:HyperLink>
<asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" 
                   BehaviorID="modelPopupExtender" 
                   TargetControlID="lnlModal"
                   PopupControlID="popUpPanel" 
                   CancelControlID="btnCancel"
                   BackgroundCssClass="modalBackground" >
</asp:ModalPopupExtender>
<asp:Panel ID="popUpPanel" runat="server"  CssClass="PopUp" style="display:none">
<asp:Button ID=btnCancel runat=server style="display:none"/>
     <uc10:DTMCancelWin ID="DTMCancelWin" runat="server" />
     
    </asp:Panel>


        <asp:Button ID=btnPayment runat=server onclick="btnPayment_Click" style="display:none" />
        <asp:Button ID=btnRefresh runat=server onclick="btnRefresh_Click" style="display:none"  />
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        
        <script language=javascript>
            function RunPayment() {
                var btn = document.getElementById("<%=btnPayment.ClientID %>");
                btn.click();
            }

         function RefreshParent() {
             if (parent.parent.parent != null) {
                 parent.parent.parent.RefreshPage();
                 parent.parent.parent.GB_hide();
             }

         }
         function ExitWin() {
             if (parent.parent.parent != null) {
                 parent.parent.parent.RefreshPage();
                 parent.parent.parent.GB_hide();
             }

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
                var btn = document.getElementById("<%=btnRefresh.ClientID %>");
                btn.click();
                
            }
     </script>
          function CloseDeleteWin() {

           btnCancel = document.getElementById("<%= btnCancel.ClientID%>");
           btnCancel.click();
       }
     
   </script>
        </ContentTemplate>
        </asp:UpdatePanel>
    </form>
</body>
</html>
