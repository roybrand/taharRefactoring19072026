<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementsNipukMerukaz.aspx.cs" Inherits="MainSite_RequirementsNipukMerukaz" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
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
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  
     <table style="width:980px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת דרישות לשליחת בקשה מרוכזת</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=980px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=960px cellpadding=1 cellspacing=1>
                           
                             
                              <tr align=right valign=middle>
                               <td >
                                    <table width=100% cellpadding=0 cellspacing=0>
                                        <tr>
                                             <td style="width:64px"><asp:Label ID=lblClinic runat=server CssClass=MapFather>יחידה/רופא</asp:Label></td>
                                <td dir=rtl style="width:290px"><asp:DropDownList ID=inpClinic runat=server CssClass=InputTextClass Width=280></asp:DropDownList>
                                </td>
                                <td style="width:69px"><asp:Label ID=lblDeliveryType runat=server CssClass=MapFather>צורת משלוח</asp:Label></td>
                                <td dir=rtl ><asp:DropDownList ID=inpDeliveryType runat=server CssClass=InputTextClass Width=165></asp:DropDownList></td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="width:100px">
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג דרישות" 
                                         CssClass=btnClassGreen Width=99% onclick="btnSearch_Click"/></td>
                                
                                 
                               
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
        </tr>
        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות בתחום המבוקש</asp:Label></td>
        </tr>
         <tr> 
       
         <td align=left><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenMerukazOrderPrint()"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink></td>
        
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
            <!--<div id="divContainer0" style="height: 220px; width: 980px;" class="GridViewContainer" > -->
                       
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="960px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,InnerStatus,DTMNumber"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="CommentToUnit" HeaderText="הערות" 
                        SortExpression="CommentToUnit" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px  />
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
                    
                 <asp:BoundField DataField="FullRequestNumber" HeaderText="מס' בקשה" 
                        SortExpression="FullRequestNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementNumber">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=40px />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("RequirementNumber") %>' Width=45px onclick="return GB_showCenter('פרטי דרישה', this.href,540,920)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                            <asp:BoundField DataField="RequestCreateDate" HeaderText="ת. הקלדה" 
                        SortExpression="RequestCreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                    
                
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
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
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
           <tr>
        <td align=center colspan=2>
            <table width=980px class=tdpanelClass>
                <tr>
                    <td>
                        <table width=970px cellpadding=1 cellspacing=1 >
                            <tr align=right>
                              <td>&nbsp;</td>
                              <td style="width:100px">
                                 <asp:Button ID="btnMakeOrder" runat="server" Text="בצע הזמנה" 
                                         CssClass=btnClassGreen Width=99% onclick="btnMakeOrder_Click" /></td>
                                <td style="width:100px">
                                    <asp:Button runat=server id=btnExit Text="יציאה" Width=100px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="11" /></td>
                                 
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
            
            function EndRequest(sender, args)
            {
                FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
             
           }
           function RefreshPage()
           { }
     </script>
        </ContentTemplate>
        </asp:UpdatePanel>
        </asp:Content>
