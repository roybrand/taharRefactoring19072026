<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClinicBillManage.aspx.cs" Inherits="MainSite_ClinicBillManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>
<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
 <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:880px;height:320px;border: 1px solid #0066CC;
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
  
     <table style="width:880px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>ניהול קבלות לדת"מים</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=880px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=860px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                              <td style="width:80px"><asp:Label ID=lblRequesters runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                               <td dir=rtl style="width:200px;" >
                                <asp:DropDownList ID=inpRequesters runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       onselectedindexchanged="inpRequesters_SelectedIndexChanged" 
                                       DataTextField="RequesterName" DataValueField="RequesterRowID" ></asp:DropDownList>
                                </td>
                            
                                <td>  
                                       </td>
                                <td align=left>
                                 <table width=460px>
                                    <tr>
                                        <td ><asp:Label ID=lblСlinicBill runat=server CssClass=MapFather>איתור קבלה</asp:Label></td>
                                        <td style="width:100px"><asp:TextBox    ID="inpСlinicBill"  runat="server"   
                                                Width=97% CssClass="InputTextClass" TabIndex=2 MaxLength="20"></asp:TextBox></td>
                                        <td style="width:85px"><asp:Button ID="btnSearch" runat="server" Text="אתר קבלה" 
                                         CssClass=btnClassGreen Width=80px onclick="btnSearch_Click" TabIndex=15/></td>
                                         <td  style="width:85px"><asp:Button ID="btnClear" runat="server" Text="נקה" 
                                         CssClass=btnClassGreen Width=80px onclick="btnClear_Click" TabIndex=15/></td>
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
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו תשלומים לדת"מים</asp:Label></td>
        </tr>
        
        
        <tr>
            <td align=center valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >       
                     
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="850px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="PaymentType ,PayNumber,BankNumber,BranchNumber,TotalSum,RequesterName"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש" 
                        SortExpression="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=150px />
                    </asp:BoundField >
                    <asp:BoundField DataField="TotalSum" HeaderText="סכום" 
                        SortExpression="TotalSum" DataFormatString="{0:N2}">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                       <asp:BoundField DataField="BranchNumber" HeaderText="מס' סניף" 
                        SortExpression="BranchNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                        <asp:BoundField DataField="BankNumber" HeaderText="מס' בנק" 
                        SortExpression="BankNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=170px />
                    </asp:BoundField >
                      <asp:BoundField DataField="PayNumber" HeaderText="מס' צ'ק/אישור" 
                        SortExpression="PayNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                   <asp:BoundField DataField="PaymentDesc" HeaderText="סוג תשלום" 
                        SortExpression="PaymentDesc" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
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
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
        <tr>
             <td style="height:18px" align=left  dir=rtl>
            <table width=95% cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblTotal runat=server>
           <tr >
         
              <td align=right style="width:90px" Class="NewsHead">
                 <asp:Label ID="txtTotalSum" runat="server" CssClass="NewsHead"></asp:Label>
                   </td>
                <td align=center style="width:130px" dir=rtl class=MapFather>סה"כ לתשלום</td>
                 <td align=right dir=rtl>
               &nbsp;
            </td>
        </tr>
            </table>
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl>
            <table width=730px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
              
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
               <tr id=trPanel runat=server>
        <td align=center colspan=2>
            <table width=730px class=tdpanelClass>
                <tr>
                    <td align=left>
                        <table  cellpadding=1 cellspacing=1 >
                            <tr align=right>
                                <td align=left class=MapFather>הזן מספר קבלה</td>
                               
                 <td align=right dir=rtl style="width:100px"><asp:TextBox    ID="txtClinicBill"  runat="server"   
                                                Width=97% CssClass="InputTextClass" TabIndex=2 MaxLength="20"></asp:TextBox></td>
               
                               <td>
                              <asp:Button ID="btnUpdateClinicBill" runat="server" CssClass="btnClassGreen" Text="עדכן קבלה" 
                            Width="120px" onclick="btnUpdateClinicBill_Click" />
                            </td>
                          
                                 
                            </tr>
                          
                        </table>
                    </td>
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
            function RefreshPage()
            { }
     </script>
        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
