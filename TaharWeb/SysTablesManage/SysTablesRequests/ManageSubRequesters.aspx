<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageSubRequesters.aspx.cs" Inherits="ManageSubRequesters" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
  
      <style type="text/css">
        .WrapperDiv
         {
            width:980px;height:270px;border: 1px solid #0066CC;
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
          .auto-style1 {
              height: 20px;
          }
    </style>
   
    <asp:UpdatePanel ID=pnlMainUpdate runat=server>
<ContentTemplate>
     <table style="width:960px;height:100%;" border=0>
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2>
        <asp:Label ID=lblRequestersListHeader runat=server>ניהול תת גורמים מבקשים</asp:Label>
    </td>
   </tr>
   
   <tr>
            <td dir=rtl style="text-align:right">
                <table width="920px" dir="ltr" cellpadding="2">
                    <tr>                           
                    <td style="width:100%" class="tdpanelClass"  valign="top">
                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                        <tr>                            
                            <td dir="rtl" align="right" class="auto-style1"> 
                                <asp:Label ID="inpRequesterCode" runat="server" CssClass="NewsHead">10000</asp:Label>                                
                                <asp:Label ID="lblRequesterName" runat="server" Width="175px" TabIndex="2" CssClass="NewsHead"></asp:Label>                                                     
                            </td>
                            <td align="right" class="auto-style1">
                                <asp:Label ID="lblRequesterCode" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                            </td>
                            
                            <td dir="rtl" align="right" class="auto-style1">
                                <asp:Label ID="inpMosad" runat="server" CssClass="NewsHead">10000</asp:Label>&nbsp;
                                <asp:Label ID="inpMosadName" runat="server" CssClass="NewsHead"></asp:Label>
                            </td>
                            <td align="right" class="auto-style1">
                                <asp:Label ID="lblMosad" runat="server" CssClass="MapFather">מוסד</asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" class=tdpanelClass valign=top>
                         <table width="100%" cellpadding=2 cellspacing=0 border=0>
                            <tr>
                                <td colspan="6">
                                    &nbsp;
                                </td>
                                <td dir="rtl" align="right"> 
                                    <asp:TextBox ID="inpContactPersonName" runat="server" Width="175px" TabIndex="4" CssClass="InputTextClass" style="display:none"></asp:TextBox> 
                                </td>
                                <td dir="rtl" align=right width="120px">
                                    <asp:Label ID="lblContactPersonName" runat="server"  CssClass="MapFather" style="display:none">איש קשר</asp:Label>
                                </td>                                
                                <td dir="rtl" align="right"> 
                                    <asp:TextBox ID="inpRequesterSubName" runat="server" Width="175px" TabIndex=3 CssClass="InputTextClass"></asp:TextBox> 
                                </td>                            
                                <td dir="rtl" align=right>
                                    <asp:Label ID="lblRequesterSubName" runat="server" CssClass="MapFather">שם</asp:Label>
                                </td>                            
                                <!--td dir=rtl  align=right> 
                                    <asp:Label ID="lblSubRequesterCode" runat="server" CssClass=NewsHead>10000</asp:Label>
                                </!--td-->                            
                                <asp:Label ID=inpRequesterSubCode runat=server CssClass=MapFather Visible="false"></asp:Label>                            
                            </tr>
                             <tr>                                
                                <td dir=rtl  align=right>
                                    <asp:TextBox ID="inpTaDoar" runat="server" Width=60px TabIndex=17></asp:TextBox>  </td>
                                <td align=right Width="90px"><asp:Label ID=lblTaDoar runat=server 
                                    CssClass=MapFather>ת. דואר</asp:Label>
                                </td>
                                <td dir=rtl  align=right> 
                                    <asp:TextBox ID="inpZIP" runat="server" Width=60px TabIndex=16></asp:TextBox> </td>
                                <td align=right >
                                    <asp:Label ID=lblZIP runat=server CssClass=MapFather>מיקוד</asp:Label>
                                </td>                                
                                <td dir=rtl align=right> 
                                    <asp:TextBox ID="inpHouse" runat="server" Width=60px TabIndex=15></asp:TextBox> 
                                </td>
                                <td align=right >
                                    <asp:Label ID=lblHouse runat=server CssClass=MapFather>בית</asp:Label>
                                </td>
                                <td dir=rtl  align=right> 
                                    <asp:TextBox ID="inpStreet" runat="server" Width=170px TabIndex=14></asp:TextBox>      
                                </td>
                                <td align=right ><asp:Label ID=lblStreet runat=server CssClass=MapFather>רחוב</asp:Label></td>

                                <td dir=rtl align=right> 
                                    <asp:TextBox ID="inpCity" runat="server" Width=175px TabIndex=13></asp:TextBox>
                                    <asp:TextBox ID=inpCityCode runat=server CssClass=MapFather style="display:none" ></asp:TextBox>
                                    <asp:Label ID=lblCityCode runat=server CssClass=MapFather style="display:none" ></asp:Label>
                                      
                                    <asp:AutoCompleteExtender ID="inpCitiesAutoCompleteExtender" runat="server" 
                                        ServicePath="~/Services/CitiesAutoComplite.asmx" 
                                    ServiceMethod="GetCitiesSearch" TargetControlID="inpCity"  UseContextKey="False" 
                                        MinimumPrefixLength="2"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                        CompletionListCssClass="completionListElement" 
                                    CompletionSetCount="100" CompletionListElementID="autocompleteDropDownPanel">
                                        
                                    </asp:AutoCompleteExtender>
                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White/>
                                </td>
                                <td align=right style="width:80px;">
                                    <asp:Label ID=lblCity runat=server CssClass=MapFather>עיר</asp:Label>
                                </td>
                            </tr>
                            <tr>    
                                <%--<td align="right" colspan="10">
                                    <table>
                                        <tr>  --%>                                          
                                            <td dir=rtl  align=right>                                                                                                                                                                                                 
                                                <asp:TextBox ID="inpMail" runat="server" Width=160px TabIndex=24></asp:TextBox>&nbsp;
                                                
                                                <asp:ImageButton ID=btnAdd runat=server TabIndex=25 onclick="btnAdd_Click" ImageUrl= "~/SitePics/SearchArrow.gif" style="cursor: hand;" />
                                                
                                            </td>
                                            <td  width="100px" align=right >
                                                <asp:Label ID=lblMail runat=server CssClass=MapFather>ד. אלקטרוני</asp:Label>
                                            </td>

                                            <td dir=rtl  align=right colspan="3"> 
                                                <asp:TextBox ID="inpFax" runat="server" Width=80px 
                                                    TabIndex=23></asp:TextBox>
                                                <asp:DropDownList ID=inpFaxArea runat=server Width=50px TabIndex=22></asp:DropDownList>
                                                <asp:Label ID=lblFaxArea runat=server CssClassClass=MapFather style="display:none"></asp:Label> 
                                            </td>
                                            <td width="55px" align=right>
                                                <asp:Label ID=lblFax runat=server CssClass=MapFather>פקס</asp:Label>
                                            </td>

                                            <td dir=rtl  align=right><asp:TextBox ID="inpPhone2" runat="server" Width=80px 
                                                TabIndex=21></asp:TextBox>
                                                <asp:DropDownList ID=inpArea2 runat=server Width=50px TabIndex=20></asp:DropDownList>
                                                <asp:Label ID=lblArea2 runat=server CssClass=MapFather style="display:none"></asp:Label> 
                                            </td>
                                            <td align=right>
                                                <asp:Label ID=lblPhone2 runat=server CssClass=MapFather>טלפון 2</asp:Label>
                                            </td>

                                            <td dir=rtl align=right width="200px">
                                                <asp:TextBox ID="inpPhone1" runat="server" Width=80px 
                                                TabIndex=19></asp:TextBox>
                                                <asp:DropDownList ID=inpArea1 runat=server Width=50px TabIndex=18></asp:DropDownList> <asp:Label ID=lblArea1 runat=server 
                                                CssClass=MapFather style="display:none"></asp:Label>  
                                            </td>
                                            <td align=right width="60px">
                                                <asp:Label ID=lblPhone1 runat=server   CssClass=MapFather>טלפון 1</asp:Label>
                                            </td>
                                       <%-- </tr>
                                    </table>
                                </td>--%>
                            </tr>
                        </table>                        
                    </td>
                </tr>
              
         
           
    <tr>
        <td align="center" colspan="4">
            <table width="100%" class="tdpanelClass">
                <tr>
                    <td dir="rtl">
                        <table width=960px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();">
                            <tr align="right">                               
                                <td style="width:100px">
                                    <asp:Label ID="lblRequesterSubNameSearch" runat="server" CssClass="MapFather">שם גורם מבקש</asp:Label>
                                </td>
                                <td dir="rtl" style="width:110px">
                                    <asp:TextBox ID="inpRequesterSubNameSearch" runat="server" CssClass="InputTextClass" TabIndex="26" Width="100px"></asp:TextBox>
                                </td>                               
                                <td >
                                     <asp:Button ID="btnSearch" runat="server" Text="חפש תת גורם" 
                                         CssClass="btnClassGreen" Width="120px" TabIndex="27" onclick="btnSearch_Click"/>&nbsp;
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass="btnClassGreen" 
                                        TabIndex="28" onclick="btnClear_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr  id="trNoRowsMesage" runat="server">
            <td style="height:30px" valign="middle" align="center" colspan=4>
                <asp:Label ID="lblSearchResult" CssClass="MapFatherBlue" runat="server">לא נמצאו גורמים מבקשים בתחום</asp:Label>
            </td>
        </tr>
        
        
        <tr>
              <td align=left valign=top colspan=4 dir=ltr style="height:260px">
                               
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >            
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="13" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" 
                DataKeyNames="RequesterSubRowID,RequesterRowID,RequesterSubName,ContactPersonName,Street,House,City,CityName,
                              ZipCode,TaDoar,PhoneArea1,Phone1,Phone1Full,Phone2,Phone2Full,Fax,FaxFull,EMail,UpdateUser,UserFullName,UpdateDate,IsDeleted">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>                                        
                    <asp:BoundField DataField="IsDeletedDesc" HeaderText="סטטוס" SortExpression="IsDeleted" >
                        <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=90px />
                    </asp:BoundField>
                    <asp:BoundField DataField="FaxFull" HeaderText="פקס" SortExpression="FaxFull" >
                        <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=90px />
                    </asp:BoundField>  
                    <asp:BoundField DataField="Phone1Full" HeaderText="טלפון" SortExpression="Phone1Full" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=90px />
                    </asp:BoundField >  
                      <asp:TemplateField HeaderText="ד. אלקטרוני" SortExpression="EMail">
                        <HeaderStyle ForeColor=White HorizontalAlign=Center />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=180px />
                        <ItemTemplate>
                           <asp:HyperLink ID="lnkMail" runat="server"   Text='<%# Bind("EMail") %>' NavigateUrl='<%# Bind("EMail","mailto:{0}") %>'></asp:HyperLink>										
                        </ItemTemplate>
                    </asp:TemplateField>                    
                    <asp:BoundField  HeaderText="מספר בית" DataField="House" SortExpression="House" >
                        <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                    <asp:BoundField  HeaderText="רחוב" DataField="Street" SortExpression="Street" >
                        <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >                         
                    <asp:BoundField  HeaderText="עיר" DataField="CityName" SortExpression="CityName" >
                        <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                      <asp:BoundField DataField="ContactPersonName" HeaderText="איש קשר" SortExpression="ContactPersonName" Visible="false">
                        <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField>
                      <asp:BoundField DataField="RequesterSubRowID" HeaderText="קוד תת גורם" SortExpression="RequesterSubRowID" >
                        <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px  />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="שם" SortExpression="RequesterSubName">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=180px />
                        <ItemTemplate>
                           <asp:LinkButton ID="btnRequestSubName" runat="server"   Text='<%# Bind("RequesterSubName") %>' 
                               onclick="btnRequestSubName_Click">
							</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <PagerSettings Visible="False" />
            </asp:GridView>
            </div>
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl colspan=4>
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat="server">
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
            <td align="left">
                <asp:Button ID="btnExit" runat="server" Text="יציאה" CssClass="btnClassGreen" style="width: 100px" TabIndex="29" OnClick="btnExit_Click" />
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
         <script>
             function ononkeypress_global() {

                 var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                 var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                 if (key1 == 13) {
                         var button = document.getElementById("<%=btnSearch.ClientID %>");
                         button.click();
                     }
                 
             }
  </script>
          <!--<script language=javascript>

              function SetPage(pageNumber) {
                  var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                  hidPage.value = pageNumber;
                  btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                  btnPage.click();
              }

              var grdView = document.getElementById("<%=grdResult.ClientID %>");
              if (grdView != null)
                  FreezeGridViewHeader(grdView, 'WrapperDiv');
              function FreezeGridViewHeader(grid, wrapperDivCssClass) {
                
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
                      //Find DOM TBODY element and remove first TR tag from 
                      //it and add to a THEAD element instead so CSS styles
                      //can be applied properly in both IE and FireFox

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
                  var grdView = document.getElementById("<%=grdResult.ClientID %>");
                  if (grdView != null)
                      FreezeGridViewHeader(grdView, 'WrapperDiv');

              }

     </script>-->
        </ContentTemplate>
        </asp:UpdatePanel>
        </asp:Content>
