<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentRemindersManage.aspx.cs" Inherits="MainSite_PaymentRemindersManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:980px;height:320px;border: 1px solid #0066CC;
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
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>יצירת תזכורת לדרישות תשלום בודדות</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=980px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=960px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                              <td style="width:80px"><asp:Label ID=lblRequesters runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                               <td dir=rtl style="width:200px;" >
                                <asp:DropDownList ID=inpRequesters runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       onselectedindexchanged="inpRequesters_SelectedIndexChanged" 
                                       DataTextField="RequesterName" DataValueField="RequesterRowID" ></asp:DropDownList>
                                </td>
                            <td style="width:80px;padding-right:20px"><asp:Label ID=lblPacientName runat=server CssClass=MapFather>שם מטופל</asp:Label>
                            <asp:Label ID=lblPayRequester runat=server CssClass=MapFather>גורם משלם</asp:Label>
                            </td>
                               <td dir=rtl style="width:200px;" >
                                <asp:DropDownList ID=inpPacients runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       
                                       DataTextField="FullPaceintName" DataValueField="TZnumber" 
                                       onselectedindexchanged="inpPacients_SelectedIndexChanged" ></asp:DropDownList>
                                       <asp:DropDownList ID=inpPayRequesters runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       
                                       DataTextField="PayRequesterName" DataValueField="PayRequesterRowID" 
                                       onselectedindexchanged="inpPayRequesters_SelectedIndexChanged" ></asp:DropDownList>
                                </td>
                                <td align=left>
                                 <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td>
                        <asp:Button ID="btnSendReminderSingle" runat="server" CssClass="btnClassGreen" Text="שלח תזכורת" 
                            Width="120px" onclick="btnSend_Click" />
                            </td>
                          
                     <td>       
                         &nbsp;</td>
                   
                    </td>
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
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות</asp:Label></td>
        </tr>
        
        
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="960px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,DTMNumber,InnerStatus"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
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
                   <asp:BoundField DataField="RemainToPay" HeaderText="סכום" 
                        SortExpression="RemainToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                      <asp:BoundField DataField="CreateDate" HeaderText="ת. דרישת תשלום" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=170px />
                    </asp:BoundField >
                      <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=160px  />
                    </asp:BoundField > 
                         <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >

                 
                    
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("FullRequirementNumber") %>' Width=80px onclick="return GB_showCenter('פרטי דרישה', this.href,555,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DTMNumberMosad" HeaderText="מס' דת''מ" 
                        SortExpression="DTMNumberMosad" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                    
                
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <PagerSettings Visible="False" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl>
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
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
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
         <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <script language=javascript>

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