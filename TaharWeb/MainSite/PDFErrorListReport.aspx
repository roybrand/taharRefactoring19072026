<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PDFErrorListReport.aspx.cs" Inherits="MainSite_PDFErrorListReport" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" /><script src="../JSFunctions/Requests.js" language=javascript type="text/javascript"></script><script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script><style type="text/css">
        .WrapperDiv
         {
            width:1110px;height:370px;border: 1px solid #0066CC;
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
    </style><asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:1100px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2>
        <asp:Label ID=lblPDFListHeader runat=server>רשימת קבצי PDF שגוים</asp:Label></td>
   </tr>

     <tr>
        <td align=center colspan=2>
            <table width=1100px class=tdpanelClass>
                <tr>
                    <td>
                        <table width=1100px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" border=0>
                            <tr align=right>

                                 <td style="width:90px"><asp:Label ID=lblFromDate runat=server CssClass=MapFather>מתאריך טעינה</asp:Label></td>
                                <td dir=rtl style="width:115px;padding-bottom:6px">
                                     <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID="inpFromDate" Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition="BottomLeft" OnClientShowing="showDate" >
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=65px 
                                      onchange="ValidateDate(this)" TabIndex=8></asp:TextBox>
                                         <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=1  />
                                </td>
                                <td style="width:90px"><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td dir=rtl style="width:115px;padding-bottom:6px" >
                                 <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=65px
                                        onchange="ValidateDate(this)" TabIndex=10></asp:TextBox>
                                         <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server TabIndex=2 />
                                </td>
                              <td style="width:30px"><asp:Label ID=lblTZNumber runat=server CssClass=MapFather>ת.ז.</asp:Label></td>
                                <td dir=rtl style="width:80px"><asp:TextBox ID=inpTZNumber runat=server CssClass=InputTextClass Width=65  TabIndex=3></asp:TextBox></td>

                              <td width="70px"><asp:Label ID="lblErrorType" runat="server" CssClass="MapFather">סוג שגיאה</asp:Label></td>
                                <td  width="180px" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpErrorType" runat="server" 
                                        DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="80px" AutoPostBack="True" Height="17px"  
                                        TabIndex="7" DataTextField="CodeDesc" DataValueField="Code">                                            
                                           
                                        </asp:ComboBox>
                                </td>
                                   <td align="left" >
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג" 
                                         CssClass=btnClassGreen Width=100px onclick="btnSearch_Click" TabIndex=15/></td>
                                 
                                <td align="left">
                                <asp:Button ID="btnClear" runat="server" Text="נקה" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" TabIndex=16 Width=100px />
                                </td>
                            </tr>
                            
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
    <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center colspan=2><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו קבצים שגוים</asp:Label></td>
        </tr>
        
    
        <tr>
            <td align=left valign=top colspan=2 dir=ltr style="height:260px">
            <!--<div id="divContainer0" style="height: 220px; width: 980px;" class="GridViewContainer" > -->
               
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="1090px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RowID,UploadRowID,isForDelete"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                  
                     <asp:TemplateField HeaderText="למחיקה" >
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=50px />
                      <HeaderStyle ForeColor=White HorizontalAlign="Center"/>
                        <ItemTemplate>
                        
                           <asp:CheckBox ID="chkisDelete" runat="server" AutoPostBack="true" OnCheckedChanged="chkisDelete_CheckedChanged" />

                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="קבצי PDF" Visible="false">
                      <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=50px />
                      <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                        <ItemTemplate>
                           <asp:HyperLink ID="lnkFile" runat="server"   Text="הצג" Target="_blank" >
										</asp:HyperLink>
                        </ItemTemplate>

                    </asp:TemplateField>
                     <asp:BoundField DataField="StatusDesc" HeaderText="סוג שגיאה" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=100px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="PDFFileName" HeaderText="שם קובץ PDF" 
                        SortExpression="PDFFileName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                      <asp:BoundField DataField="ApplicationDesc" HeaderText="מערכת" 
                        SortExpression="ApplicationDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=90px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="ApplicationCode" HeaderText="אפלי קציה" 
                        SortExpression="ApplicationCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=40px/>
                    </asp:BoundField >
                         <asp:BoundField DataField="UnitDesc" HeaderText="מרפאה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=100px/>
                    </asp:BoundField >
                     
                   
                       <asp:BoundField  DataField="FileCreateDateTime"   HeaderText="ת. יצירת הקובץ"  SortExpression="FileCreateDateTime" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                       <asp:BoundField  DataField="CreateDate"   HeaderText="ת. טעינת הקובץ"  SortExpression="CreateDate" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                 
                       <asp:BoundField DataField="FullNameDemog" HeaderText="שם" 
                        SortExpression="FullNameDemog" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                     <asp:BoundField DataField="ClientID" HeaderText="ת.ז." 
                        SortExpression="ClientID" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                               
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <PagerSettings Visible="False" />
            </asp:GridView>
       
           </div> 
               
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl colspan=2>
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl > </td>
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
        <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
         <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
                   
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
        <script>
            function ononkeypress_global() {

                var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                var messagebox = document.getElementById("<%=divMessage.ClientID %>");


            }
             
              function RefreshPage() {

                  btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                  btnRefresh1.click();
              }
       
  </script>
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
            function ValidateDate(objdate) {
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_Date(date, box, message);
            }

     </script>
     <script>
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
   </script>

    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
        </ContentTemplate>
        </asp:UpdatePanel>


        </asp:Content>

