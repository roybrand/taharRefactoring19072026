<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BLOrdersGroupedRowsManage.aspx.cs" Inherits="MainSite_BLOrdersGroupedRowsManage"  Theme="MainSite" EnableEventValidation="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtool" %>
  <%@ Register src="~/Controls/BLOrderRowsList.ascx" tagname="BLOrderRowsList" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body dir=ltr style="margin:0px">
    <form id="form2" runat="server" >
  
      <ajaxtool:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
   </ajaxtool:ToolkitScriptManager>
        
   
 <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
<center>
     <table style="width:920px;" border=0 dir="rtl">
   
   <tr>
       <td >

           <uc1:BLOrderRowsList ID="BLOrderRowsListPanel" runat="server" />
       </td>
   </tr>
   <tr >
        <td style="height:20px">
            <table width=100% style="height:20px">
            <tr>
            
              <td  valign=top align="right" ><asp:Label ID=lblRequirements CssClass=MapFatherBlue runat=server >רשימת דרישות לשורת הזמנה במוסד </asp:Label></td>
             <td align="left" style="width:155px"><asp:Button runat=server id=btnCloseOrderRow Text="סיום טיפול בשורה" Width=120px ToolTip="סיום טיפול בשורת ההזמנה והעברת מידע לביטוח לאומי"
                            CssClass=btnClassGreen  TabIndex="15" Enabled="true" OnClick="btnCloseOrderRow_Click"   />
                  <asp:Label id="lblCloseMessage" runat="server" CssClass="MapFatherRed" Visible="false" Text="טיפול בשורה הסתיים"></asp:Label>
             </td>
            </table>
        </td>
            
        </tr>
      
        <tr>
            <td align=center valign=top>
            <asp:UpdatePanel ID=pnlGrid runat=server>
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
           
               <div style="width:920px;overflow-y:scroll;height:190px;vertical-align:top" onscroll="saveScrollPos();" id="divScroll">
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" PageSize="4" Width="98%" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" 
                       DataKeyNames="RequirementID, RequestID">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                   <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה" 
                        SortExpression="FullRequirementNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
              
                     <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=130px />
                    </asp:BoundField >
                
                     <asp:BoundField DataField="SystemDescription" HeaderText="סוג מערכת" 
                        SortExpression="SystemDescription" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"   />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" 
                        SortExpression="StatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                      <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" 
                        SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="StatusDate" HeaderText="ת. סטטוס" 
                        SortExpression="StatusDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField   HeaderText="עלות" DataField="CostAfterDiscount" DataFormatString="{0:#0.00}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=60px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                 
                     
                   
                   
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
             </div>
              </ContentTemplate>
            </asp:UpdatePanel>
            </td>
        </tr>
          <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed  OnClientClick="javascript:CloseWin()" 
                            TabIndex="18" OnClick="btnExit_Click" />
                           </td>
                    </tr>
                </table>
            </td>
              </tr>
        </table>
  </center>
     <div class=messageBox id=divYesNoClose  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לסיים טיפול בשורת ההזמנה  </asp:Label>  </td>
                   </tr>
                   <tr>      
                   
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNoClose()"/> </td>
                    <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        
                    </tr>
                  </table>
                </div>
        </div>
       <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <caption>
                         <br />
                         <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
                     </caption>
                </div>
        </div> 
    <script>
       function viewYesNoClose() {

                    var divReject = document.getElementById("<%=divYesNoClose.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
       }
   
        function CloseWin()
        {
            parent.parent.GB_hide();
        }


    </script>
    </ContentTemplate>
     </asp:UpdatePanel>
    </form>
</body>
</html>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    </form>
</body>
</html>
