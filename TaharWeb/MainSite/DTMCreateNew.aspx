<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DTMCreateNew.aspx.cs" Inherits="MainSite_DTMCreateNew" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite" %>

<%@ Register src="../Controls/RequirementAutoChangeStatus.ascx" tagname="RequirementAutoChangeStatus" tagprefix="uc1" %>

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
   <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server"/>
   <script type="text/javascript" language="javascript">
       Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
       function EndRequestHandler(sender, args) {
           setScrollPos();
       }
       function saveScrollPos() {
           var Scrollparam = document.getElementById("<%=ScrollPos%>");
           if (Scrollparam) {
               var divScroll = document.getElementById("divScroll");
               if (divScroll)
                   Scrollparam.value = divScroll.scrollTop;
           }
       }
       function setScrollPos() {
           var Scrollparam = document.getElementById("<%=ScrollPos%>");
           if (Scrollparam) {
               var divScroll = document.getElementById("divScroll");
               if (divScroll)
                   divScroll.scrollTop = Scrollparam.value;
           }
       }
</script> 
     <table style="width:980px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>שלבים ביצירת דת"מ</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=980px class=tdpanelClass id=tblSearchFields runat=server>
                <tr>
                    <td align=right>
                        <table width=960px cellpadding=1 cellspacing=1>                                                        
                              <tr align=right valign=middle>
                              <td style="width:80px">
                                  <asp:Label ID=lblRequesters runat=server CssClass=MapFather>גורם מבקש</asp:Label>
                              </td>
                               <td dir=rtl style="width:200px;" >
                                <asp:DropDownList ID=inpRequesters runat=server TabIndex=1 
                                        Width=200   AutoPostBack="True" 
                                       onselectedindexchanged="inpRequesters_SelectedIndexChanged" 
                                       DataTextField="RequesterName" DataValueField="RequesterRowID" ></asp:DropDownList>
                                </td>
                                <td style="width:120px;padding-left:10px" align=left>
                                    <asp:Label ID=lblCreator runat=server CssClass=MapFather>יוצר דרישת תשלום</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID=sltCreator runat=server TabIndex=1 
                                        Width=150   AutoPostBack="True"                                        
                                       DataTextField="CreatorFullName" DataValueField="CreatorUser" OnSelectedIndexChanged="sltCreator_SelectedIndexChanged" ></asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Button id="btnChoose" runat="server" CssClass="btnClassGreen" Text="בחר" OnClick="btnChoose_Click" />
                                </td>
                                <td align=left>
                                 <table cellpadding=2 cellspacing=0 dir=ltr >
                                    <tr>
                 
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
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות יצירת דת"ם</asp:Label></td>
        </tr>                
        <tr>
            <td align=left valign=top dir=ltr style="height:260px">
                                
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div style="width:980px;height:300px;overflow-y:scroll;vertical-align:top"  onscroll="saveScrollPos();" id="divScroll">             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="960px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="RequirementID,RemainToPay,InnerStatus,DTMNumber"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                   <asp:BoundField DataField="RemainToPay" HeaderText="עלות סופית" 
                        SortExpression="RemainToPay" ReadOnly=true DataFormatString="{0:N}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                     <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px  />
                    </asp:BoundField >
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=130px />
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
                    
                    <asp:TemplateField HeaderText="דרישה" SortExpression="RequirementID desc">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right"/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                        <ItemTemplate>
           
                           <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("RequirementID","../MainSite/RequirementMainForm.aspx?RequirementID={0}") %>' Text='<%# Bind("FullRequirementNumber") %>' Width=80px onclick="return GB_showCenter('פרטי דרישה', this.href,555,920)"></asp:HyperLink>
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
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                  <PagerSettings Visible="False" />
            </asp:GridView>
       
           </div> 
            
            </td>
        </tr>
        <tr>
             <td style="height:18px" align=left  dir=rtl>
            <table width=95% cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblTotal runat=server>
           <tr>
              <td align=right style="width:70px" Class="NewsHead">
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
                    <td align=left>
                        <table  cellpadding=1 cellspacing=1 >
                            <tr align=right>
                              <td>&nbsp;</td>
                               <td>
                        <asp:Button ID="btnCreateDTM" runat="server" CssClass="btnClassGreen" Text="צור דת&quot;מ" 
                            Width="120px" onclick="btnCreateDTM_Click" />&nbsp;
                             <asp:Button ID="btnChangeStatus" runat="server" CssClass="btnClassGreen" Text="שנה לתיק הגיע" 
                            Width="120px" onclick="btnChangeStatus_Click"  />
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
         <div class=messageBox id=divAutoCloseDTM runat=server style="position:absolute;top:200px;left:450px;width:400px;height:160px;display:none" >
          <div class="VEShadow" style="width:400px;height:160px"> </div>
                <div class=messageBoxInside style="width:400px;height:160px">
                    <uc1:RequirementAutoChangeStatus ID="ctrRequirementAutoChangeStatus" runat="server" />
                </div>
        </div> 
        <script language=javascript>

            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
           
            function RefreshPage()
            { }
            function CloseWinAutoClose()
            {
                var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");   
                Win.style.display = 'none';
            }
            function ViewWinAutoClose() {
                var Win = document.getElementById("<%=divAutoCloseDTM.ClientID %>");
                 Win.style.display = 'inline';
             }
     </script>
        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
