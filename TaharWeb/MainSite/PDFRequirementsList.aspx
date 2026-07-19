<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PDFRequirementsList.aspx.cs" Inherits="MainSite_PDFRequirementsList" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="../Controls/RequirementInfo.ascx" tagname="RequirementInfo" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>פרטי דרישה</title>
  
    <script src="../JSFunctions/EditorInit.js"></script>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
     <script src="../JSFunctions/Requirements.js" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:855px;height:95px;border: 1px solid #0066CC;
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
<body dir=ltr style="margin:0px">
    
<div id="pageBlocker"
     style="display:none; position:fixed; top:0; left:0;
            width:100%; height:100%; background-color:rgba(0,0,0,0.01);
            z-index:998;">
</div>

    <form id="form1" runat="server" defaultbutton="btnFake">
  
      <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
              </asp:ToolkitScriptManager>
        
   
 <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
<center>
     <table style="width:855px;height:100%;margin-top:0px;" border=0 onkeypress="onkeypress_global()" id=tblSubMain name=tblSubMain>
   
    <tr>
        <td align=left >
            <table cellpadding=0 cellspacing=0 style="height:95px;width:855px;"  border=0>
                <tr>
                    <td valign=top  class="tdpanelClass">
                     <div >             
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="835px" 
                DataKeyNames="RequirementID,InnerStatusDesc,UnitDesc,RequestSignDate,OrderRowID,RequesterGroup"  AllowPaging="True" PageSize="200">
                <HeaderStyle CssClass="headergrid" Height="20px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="OptionDesc" HeaderText="הופק ל" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px />
                    </asp:BoundField >
                  <asp:BoundField DataField="PaymentDesc" HeaderText="תעריף" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                  <asp:BoundField DataField="PDFContactPerson" HeaderText="איש קשר"          >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                   
                    <asp:BoundField DataField="RequesterName" HeaderText="גורם מבקש"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=140px/>

                    </asp:BoundField >
                      <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה"     >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=130px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק"     >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=110px/>
                    </asp:BoundField >
                      <asp:TemplateField HeaderText="דרישות" ShowHeader="False" >
                                    <ItemTemplate>
                                       <asp:LinkButton ID="lnkSelect" runat="server"  Text='<%# Bind("FullRequirementNumber") %>' onclick="lnkSelect_Click" Width=75px CssClass="lnkNewsHead"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="White" Width="80px" HorizontalAlign=Right/>
                                    <ItemStyle HorizontalAlign="Right" Height=20px/>
                                    
                                </asp:TemplateField>
                     <asp:BoundField  DataField="CreateDate"   HeaderText="ת. יצירת דרישה"  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                               
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <SelectedRowStyle BackColor="#003399" ForeColor="White"  />
                <PagerSettings Visible="False" />
            </asp:GridView>
       
           </div> 
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td dir=rtl style="text-align:center;height:430px" align=center>
           <div id="divReqInfo" runat="server" style="display:none">
            <uc1:RequirementInfo ID="RequirementInfo" runat="server" />
            
         </div>
        </td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="RefreshParent()"/>
                           </td>
                    <td>
                        <asp:Button ID="btnSave" runat="server" CssClass="btnClassGreen" Text="שמירה" 
                            Width="120px" onclick="btnSave_Click" OnClientClick="return CheckSave()" Visible="false" />
                            </td>
                          
                     <td>       
                         &nbsp;</td>
                    <td>&nbsp;</td>
                    
                    <td>&nbsp;</td>
                     <td>&nbsp;</td>
                       <td> &nbsp;</td>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
        </table>
        </center>
        <div class="messageBox" id="divMessage" runat="server"
     style="position:absolute;top:100px;left:300px;display:none;z-index:1000">
    <div class="VEShadow"></div>
    <div class="messageBoxInside">
        <br />
        <asp:HiddenField ID="prvntCloseWin" runat="server" Value="0" />
        <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label>
        <br /><br />
        <button type="button" onclick="onMessageOK()">OK</button>
    </div>
</div>

        <asp:HiddenField ID=hidNewStatus runat=server />
      <asp:Literal ID=ltrJavascript runat=server></asp:Literal>
    
   <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;z-index:999;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
</div>
         <script>
             function onkeypress_global() {

                 var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                 var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                 if (key1 == 13) {

                     if (messagebox.style.display == 'inline')
                         messagebox.style.display = 'none';

                 }
             }
         </script>
       
       <script>
           function onSubUpdating() {
               // get the update progress div
               var updateProgressDiv = $get('updateProgressDiv');
               var blocker = document.getElementById('pageBlocker');
               // make it visible
               updateProgressDiv.style.display = 'inline';
               blocker.style.display = 'block';
           }

           function onSubUpdated() {
               // get the update progress div
               var updateProgressDiv = $get('updateProgressDiv');
               var blocker = document.getElementById('pageBlocker');
               var messagebox = $get("<%=divMessage.ClientID %>");

               if (messagebox.style.display == 'inline') {
                   var updatetbl = $get('tblSubMain');
                   updatetbl.focus();
               }

               // make it invisible
               updateProgressDiv.style.display = 'none';
               blocker.style.display = 'none';
           }
       </script>
     <script language=javascript>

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
         function UpdateStatus(value) {
             var Status = document.getElementById("<%=hidNewStatus.ClientID %>");
             Status.value = value;
         }
         function CheckSave() {
             var Status = document.getElementById("<%=hidNewStatus.ClientID %>");
             if (Status.value == 4 || Status.value == 7 || Status.value == 13) {
                 var r = confirm("האם ברצונך לשייך דרישה לקובץ ולסיים טיפול");
                 if (r) {
                     onSubUpdating();//open loader
                 }
                 return r;
             }
             else {
                onSubUpdating();//open loader
                return true;
             }
                 

         }
         function RefreshParent() {
             if (window.opener != null) {
                 window.opener.RefreshPage();
                 window.close();
             }
             else
                 if (parent.parent.parent != null) {
                     parent.parent.parent.RefreshPage();
                     parent.parent.GB_hide();
                 }

         }
     </script>
   <asp:LinkButton ID="btnFake" runat="server" style="display:none" OnClientClick="return false;" ></asp:LinkButton>   
    </ContentTemplate>
</asp:UpdatePanel>
         <script>
             function RefreshParent() {
                 if (parent.parent != null) {
                     parent.parent.RefreshPage();
                     parent.parent.GB_hide();
                 }

             }
             function onMessageOK() {
                 document.getElementById('<%= divMessage.ClientID %>').style.display = 'none';
                 if (prvntCloseWin.value == "0")
                     RefreshParent(); // your existing close/refresh logic
                 else//==1
                     prvntCloseWin.value = "0"
             }
             function showMessage() {
                 var div = document.getElementById('<%= divMessage.ClientID %>');
                 if (div) div.style.display = 'block';
             }


             function hideMessage() {
                 var div = document.getElementById('<%= divMessage.ClientID %>');
             if (div) div.style.display = 'none';
         }



    
     function ValidateDate(objdate) {
         var date = document.getElementById(objdate.id);
         var box = document.getElementById("<%=divMessage.ClientID %>");
         var message = document.getElementById("<%=lblMessage.ClientID %>");
                 Validate_Date(date, box, message);
             }

         </script>
    </form>
</body>
</html>
