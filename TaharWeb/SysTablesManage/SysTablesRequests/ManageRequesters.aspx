<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ManageRequesters.aspx.cs" Inherits="ManageRequesters" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master"%>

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
    </style>
   
    <asp:UpdatePanel ID=pnlMainUpdate runat=server>
<ContentTemplate>
     <table style="width:960px;height:100%;" border=0>
   <tr>
    <td align=center valign=middle class="Hospital" colspan=2><asp:Label ID=lblRequestersListHeader runat=server>ניהול גורמים מבקשים</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center colspan=2>
            <table width=100% class=tdpanelClass>
                <tr>
                    <td>
                        <table width=960px cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();">
                            <tr align=right>
                               <td style="width:100px"><asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px">
                                    <asp:DropDownList ID=inpRequesterGroup 
                                        runat=server CssClass=InputTextClass Width=130 ></asp:DropDownList></td>
                                <td style="width:100px"><asp:Label ID=lblRequesterName runat=server CssClass=MapFather>שם גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:110px"><asp:TextBox ID=inpRequesterName runat=server 
                                        CssClass=InputTextClass Width=100px></asp:TextBox></td>
                               <td style="width: 50px" ><asp:Label ID=lblDept runat=server CssClass=MapFather>חובות</asp:Label></td>
                                <td style="width: 40px" ><asp:CheckBox ID=inpDept runat=server Text="" /></td>
                                <td style="width: 40px;display:none"  ><asp:Label ID=lblPermanent runat=server CssClass=MapFather>קבוע</asp:Label></td>
                                <td style="width: 40px;display:none" ><asp:CheckBox ID=inpPermanent runat=server Text="" /></td>
                                 <td style="width: 50px"><asp:Label ID=lblDeleted runat=server CssClass=MapFather>מבוטלים</asp:Label></td>
                                <td style="width: 120px"  align=right><asp:CheckBox ID=inpDeleted runat=server Text="" /></td>
                                <td >
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג גורמים" 
                                         CssClass=btnClassGreen Width=120px onclick="btnSearch_Click"/></td>
                                 
                                <td>
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" />
                                </td>
                            </tr>
                             
                            
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr  id=trNoRowsMesage runat=server >
            <td style="height:30px" valign=middle align=center colspan=2><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו גורמים מבקשים בתחום</asp:Label></td>
        </tr>
        
         <tr> 
         <td align=right><asp:HyperLink ID="lnkCreateRequester" runat="server" CssClass="lnkNewsHead" NavigateUrl="RequesterMainForm.aspx?RequesterRowID=0">צור גורם מבקש</asp:HyperLink>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="lnkClalMosdi" runat="server" CssClass="lnkNewsHead" NavigateUrl="RequesterMainForm.aspx?RequesterRowID=0&isClali=1"> צור גורם מבקש כלל מוסדי</asp:HyperLink></td>
         <!--<td align=left>
             <asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenRequesterManagePrint()">
             <img src="../../SitePics/printer.gif" style="border:none"/></asp:HyperLink>
             </td>-->    
       </tr>
        <tr>
              <td align=left valign=top colspan=2 dir=ltr style="height:260px">
                               
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >            
                 <asp:GridView ID="grdResult" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="13" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequesterRowID,Mosad">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                         
                      <asp:BoundField  HeaderText="סוג תשלום" DataField="PaymentAccordingDesc" SortExpression="PaymentAccordingDesc"  Visible="false">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
               
                      
                       <asp:BoundField DataField="isDebt" HeaderText="חוב" 
                        SortExpression="isDebt" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=30px/>
                    </asp:BoundField >
                   
                       <asp:BoundField DataField="FaxFull" HeaderText="פקס" 
                        SortExpression="FaxFull" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=80px />
                    </asp:BoundField >  
                        <asp:BoundField DataField="Phone1Full" HeaderText="טלפון" 
                        SortExpression="Phone1Full" >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=80px />
                    </asp:BoundField >  
                      <asp:TemplateField HeaderText="ד. אלקטרוני" SortExpression="EMail">
                        <HeaderStyle ForeColor=White HorizontalAlign=Center />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=160px />
                        <ItemTemplate>
                           <asp:HyperLink ID="lnkMail" runat="server"   Text='<%# Bind("EMail") %>' NavigateUrl='<%# Bind("EMail","mailto:{0}") %>'></asp:HyperLink>
										
                        </ItemTemplate>
                    </asp:TemplateField>
                       <asp:BoundField DataField="FullAddress" HeaderText="כתובת" 
                        SortExpression="FullAddress" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >  
                      <asp:BoundField DataField="ContactPersonName" HeaderText="איש קשר" 
                        SortExpression="ContactPersonName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                     <asp:BoundField DataField="GroupDesc" HeaderText="קבוצה" 
                        SortExpression="GroupDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     
                      <asp:BoundField DataField="RequesterCode" HeaderText="קוד גורם" 
                        SortExpression="RequesterCode" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px  />
                    </asp:BoundField >
                     <asp:TemplateField HeaderText="שם" SortExpression="RequesterName">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=160px />
                        <ItemTemplate>
                           <asp:LinkButton ID="btnRequestNumber" runat="server"   Text='<%# Bind("RequesterName") %>' onclick="btnRequestNumber_Click">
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
            <td style="height:18px" align=left  dir=rtl colspan=2>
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
          <script language=javascript>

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

     </script>
        </ContentTemplate>
        </asp:UpdatePanel>
        </asp:Content>
