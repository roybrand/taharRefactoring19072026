<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MainForm.aspx.cs" Inherits="BugSystem_Default" Theme="MainSite"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>ניהול משימות</title>
   <script src="../JSFunctions/BugSystem.js" type="text/javascript"></script>
     <script type="text/javascript">         var GB_ROOT_DIR = "./greybox/"; </script>
<script type="text/javascript" src="greybox/AJS.js"></script>
<script type="text/javascript" src="greybox/gb_scripts.js"></script>
<link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" />
<script type="text/javascript" src="../JSFunctions/GeneralFunctions.js"></script>
  <style type="text/css">
        .WrapperDiv
         {
            width:960px;height:450px;border: 1px solid #0066CC;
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

   <asp:UpdatePanel ID=pnlUpdate runat=server>
        <ContentTemplate>
          <asp:Timer ID="TimerRehresh" runat="server" Interval="600000" 
            ViewStateMode="Enabled">
        </asp:Timer>
<table style="width:960px" border=0>
    <tr>
        <td class=MapFatherBlue align=center style="height:25px" valign=middle>ניהול משימות לפרויקט</td>
    </tr>
    <tr>
       
        <td class=tdpanelClass>
            <table width=100%>
               <tr>
                    <td class=MapFather align=right style="width:80px">סוג מערכת</td>
                    <td dir=rtl align=right style="width:150px">
                        <asp:DropDownList ID="sltSystemType" runat="server" Width=90% 
                            DataTextField="ValueName" DataValueField="ValueCode" AutoPostBack="True" 
                            onselectedindexchanged="sltSystemType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td class=MapFather align=right style="width:80px">תוכניתן</td>
                    <td dir=rtl align=right style="width:150px">
                        <asp:DropDownList ID="sltProgrammers" runat="server" Width=90% 
                            DataTextField="UserName" DataValueField="UserLogin" AutoPostBack="True" 
                            onselectedindexchanged="sltProgrammers_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td class=MapFather class=MapFather align=right style="width:80px">משימה</td>
                    <td class=MapFather align=right >  <asp:TextBox ID=txtTaskNumber runat=server Width="89%" MaxLength="7"></asp:TextBox>
                    </td>
                    <td class=MapFather align=right colspan=2>
                    </td>
                    
                </tr>
                <tr>
                    <td class=MapFather align=right style="width:80px">סוג משימה</td>
                    <td dir=rtl align=right style="width:150px">
                        <asp:DropDownList ID="sltTypes" runat="server" Width=90% DataTextField="ValueName" DataValueField="ValueCode">
                        </asp:DropDownList>
                    </td>
                    <td class=MapFather align=right style="width:80px">רמת דחיפות</td>
                    <td dir=rtl align=right style="width:150px">
                        <asp:DropDownList ID="sltPriority" runat="server" Width=90% DataTextField="ValueName" DataValueField="ValueCode">
                        </asp:DropDownList>
                    </td>
                    <td class=MapFather align=right style="width:60px">סטטוס</td>
                    <td dir=rtl align=right style="width:150px">
                        <asp:DropDownList ID="sltStatus" runat="server" Width=90% DataTextField="ValueName" DataValueField="ValueCode">
                        </asp:DropDownList>
                    </td>
                    <td class=MapFather align=right style="width:60px">לפי מילה</td>
                    <td dir=rtl align=right style="width:190px">
                       <asp:TextBox ID=txtWordSearch runat=server Width=98%></asp:TextBox>
                    </td>
                    
                </tr>
                <tr>
                
                 <td align=right><asp:Label ID=lblFromDate runat=server CssClass=MapFather>מתאריך</asp:Label></td>
                                <td dir=rtl align=right>
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" TargetControlID=inpFromDate Format="dd/MM/yyyy" PopupButtonID=btnFromDate  PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpFromDate runat=server CssClass=InputTextClass Width=70 
                                         onchange="ValidateDate(this)" OnClientShowing="showDate"></asp:TextBox>
                                         <asp:ImageButton ID=btnFromDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                                        </td>
                                 <td align=right><asp:Label ID=lblToDate runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td dir=rtl align=right>
                                <asp:CalendarExtender ID="dataToDate" runat="server" TargetControlID=inpToDate Format="dd/MM/yyyy" PopupButtonID=btnToDate PopupPosition=BottomLeft OnClientShowing="showDate">
                                    </asp:CalendarExtender>
                                <asp:TextBox ID=inpToDate runat=server CssClass=InputTextClass Width=70 
                                       onchange="ValidateDate(this)"></asp:TextBox>
                      <asp:ImageButton ID=btnToDate ImageUrl="~/SitePics/Calendar.png" runat=server />
                 </td>
                 <td class=MapFather align=right >מבוטלים</td>
                    <td dir=rtl align=right >
                       <asp:CheckBox ID=chkIsdeleted runat=server Width=98% ></asp:CheckBox>
                    </td>
                 <td colspan=2 align=left style="padding-left:1px">
                  <asp:Button ID="btnSearch" runat="server" Text="הצג משימות" 
                                         CssClass=btnClassGreen Width=90px onclick="btnSearch_Click"/>
                                &nbsp;
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass=btnClassGreen 
                                        onclick="btnClear_Click" Width=90px />
                 </td>
               </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align=center style="height:20px" class=MapFather ><asp:Label ID=lblMessage runat=server></asp:Label></td>
    </tr>
    <tr>
        <td align=center>
            <table width=100%>
           <tr> 
         <td align=right><asp:HyperLink ID="lnkCreateRequest" runat="server" CssClass="lnkNewsHead" NavigateUrl="TaskProps.aspx?TaskID=0" onclick="return GB_showCenter('פרטי משימה', this.href,550,960)">צור משימה חדשה</asp:HyperLink></td>
         <td align=left>
             <asp:Button ID="btnUpdateVersion" runat="server" CssClass="btnClassGreen" 
                 onclick="btnUpdateVersion_Click" Text="מהדורה הותקנה" Width="100px" />
               </td>
    
   </tr>
        <tr>
            <td align=left valign=top colspan=2 dir=ltr style="height:260px">
            <!--<div id="divContainer0" style="height: 220px; width: 980px;" class="GridViewContainer" > -->
                       
                <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
           
               <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="940px" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" DataKeyNames="TaskID, TaskType,  TaskPriority,  TaskStatus,  CreateDate, UpdateDate, CreatorUserLogin, UserName,isdeleted"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                   <asp:TemplateField>
							    <ItemTemplate>
							        <asp:LinkButton ID=lnkDelete runat=server onclick="lnkDelete_Click" OnClientClick="return ConfirmDelete();" Text="מחק" CssClass=MapFatherBlue></asp:LinkButton>
							    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
							
                          <asp:BoundField DataField="StatusName" HeaderText="סטטוס" 
                        SortExpression="StatusName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >          
                      <asp:TemplateField  HeaderText="תשובה" 
                        SortExpression="Subject" >
							    <ItemTemplate>
							        <span dir=rtl><asp:Label ID=lblAnswer runat=server Text='<%# Bind("TaskAnswerShort") %>' CssClass=MapFather ToolTip='<%# Bind("TaskAnswer") %>'></asp:Label></span>
							    </ItemTemplate>
                                    <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=170px />
                                </asp:TemplateField>
                                      

                       <asp:TemplateField  HeaderText="נושא" 
                        SortExpression="Subject" >
							    <ItemTemplate>
							        <span dir=rtl><asp:Label ID=lblSubject runat=server Text='<%# Bind("Subject") %>' CssClass=MapFather ToolTip='<%# Bind("TaskDescriptionShort") %>'></asp:Label></span>
							    </ItemTemplate>
                                    <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=170px />
                                </asp:TemplateField>
                                      
                      <asp:BoundField DataField="PriorityName" HeaderText="עדיפות" 
                        SortExpression="PriorityName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                      <asp:BoundField DataField="UpdateDate" HeaderText="ת. עדכון" 
                        SortExpression="UpdateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="CreateDate" HeaderText="ת. יצירה" 
                        SortExpression="CreateDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="taskTypeName" HeaderText="סוג משימה" 
                        SortExpression="taskTypeName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                      <asp:BoundField DataField="UserName" HeaderText="שם יוצר משימה" 
                        SortExpression="UserName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px  />
                    </asp:BoundField >
                    <asp:TemplateField HeaderText="משימה" SortExpression="TaskID">
                        <HeaderStyle ForeColor=White HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                        <ItemTemplate>
           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" NavigateUrl='<%# Bind("TaskID","TaskProps.aspx?TaskID={0}") %>' Text='<%# Bind("TaskID") %>' Width=45px onclick="return GB_showCenter('פרטי דרישה', this.href,550,960)"></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
            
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
            <table width=960px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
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
        </td>
    </tr>
</table>
 <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
<div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=Label1 runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label>
                 </div>
            </div>
            <script type="text/javascript">
                function ValidateDate(objdate) {
                    var date = document.getElementById(objdate.id);
                    var box = document.getElementById("<%=divMessage.ClientID %>");
                    var message = document.getElementById("<%=lblMessage.ClientID %>");
                    Validate_Date(date, box, message);
                }
            </script>
            
          <script>
              function RefreshPage() {

                  btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                  btnRefresh1.click();
              }
              function ConfirmDelete() {
                  var r = confirm("האם ברצונך למחוק משימה");
                  return r;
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
           
     </script>
   </ContentTemplate>
   </asp:UpdatePanel>
    </form>
</body>
</html>

