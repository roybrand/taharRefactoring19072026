<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UsersManage.aspx.cs" Inherits="SysTablesManage_Security_UsersManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">    
    <link href="../../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />    
    <script language=javascript src="../../JSFunctions/SysTablesManage.js"></script>
    <script src="../../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
    <style type="text/css">
        .WrapperDiv
         {
            width:100%;height:300px;border: 1px solid #0066CC;
            overflow-y:scroll;
         }
                 
         .WrapperDivHistory
         {
            width:100%;height:170px;border: 1px solid #0066CC;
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
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>   
     <table style="width:1100px;height:100%;margin-top:10px" border=0 cellpadding=1 cellspacing=1>
        <tr>
            <td align=center valign=middle class="Hospital">
                <asp:Label ID=lblLetterManagePageHeader runat=server>ניהול משתמשים במוסד</asp:Label>
            </td>
        </tr>              
        <tr><td></td></tr> 
        <tr> 
            <td align="right" width="100%">
            <div id="divNewUser" runat="server">
                <table cellspacing="1" cellpadding="1" border="0" align="right" width="92%">                            
                    <tr>
                        <td align="right" width="7%">
                            <asp:Label ID="lblNewUserName" runat="server" CssClass="newsIn">שם משתמש</asp:Label>
                        </td>
                        <td align="right" width="9%">
                            <asp:TextBox ID="inpNewUserName" runat="server" AutoPostBack="True" 
                                CssClass="MapFather" OnTextChanged="inpNewUserName_TextChanged" Width="100%">
                            </asp:TextBox>
                        </td>
                        <td align="center" width="7%">
                            <asp:Label ID="lblNewUserFirstName" runat="server" CssClass="newsIn">שם פרטי</asp:Label>
                        </td>
                        <td align="right" width="8%">
                            <asp:TextBox ID="inpNewUserFirstName" runat="server" CssClass="MapFather" 
                                ReadOnly="true" Width="100%"></asp:TextBox>
                        </td>
                        <td align="center" width="7%">
                            <asp:Label ID="lblNewUserLastName" runat="server" CssClass="newsIn">שם משפחה</asp:Label>
                        </td>
                        <td align="right" width="8%">
                            <asp:TextBox ID="inpNewUserLastName" runat="server" CssClass="MapFather" 
                                ReadOnly="true" Width="100%"></asp:TextBox>
                        </td>

                        <td align="center" width="7%">
                            <asp:Label ID="lblNewUserPhoneNo" runat="server" CssClass="newsIn">טלפון</asp:Label>
                        </td>
                        <td align="right" width="8%">
                            <asp:TextBox ID="inpNewUserPhoneNo" runat="server" CssClass="MapFather" 
                                Enabled="true" Width="100%"></asp:TextBox>
                        </td>
                        <td align="right" width="6%">
                            <asp:DropDownList ID="inpNewUserPhonePrefix" runat="server" CssClass="MapFather" 
                                DataValueField="PhoneAreaCode" DataTextField="PhoneAreaCode" Enabled="true"
                                Width="100%">
                            </asp:DropDownList>
                        </td>

                        <td align="center" width="7%">
                            <asp:Label ID="lblNewUserRightType" runat="server" CssClass="newsIn">סוג הרשאה</asp:Label>
                        </td>
                        <td align="right" width="16%">
                            <asp:DropDownList ID="inpNewUserRightType" runat="server" CssClass="MapFather" 
                                DataValueField="PermissionType" DataTextField="PermissionDesc" Enabled="false"
                                Width="100%">
                            </asp:DropDownList>
                        </td>
                        <td class="MapFather" align="center">
                            <asp:Label ID="lblAttachment" runat="server" Visible="false" CssClass="newsIn"> מסמך</asp:Label>
                        </td>
                        <td dir="rtl">
                            <asp:FileUpload ID="uldAttachment" runat="server" Visible="false" />
                        </td>
                        <td>
                            <asp:ImageButton ID="btnCreateUser" runat=server 
                                onclick="btnCreateUser_Click" ImageUrl= "~/SitePics/SearchArrow.gif"  Enabled="false" style="cursor: hand; height: 18px;" />                            
                        </td>
                        <td align="right">
                            <asp:Button ID="btnClearlNewUser" runat="server" CssClass="btnClassGreen" 
                                onclick="btnClearNewUser_Click" Text="נקה" />
                        </td>                        
                    </tr>
                </table>
                </div>
            </td>
        </tr>                                
        <tr id="trNoRowsMesage" runat="server">
            <td style="height:20px" valign=middle align=center colspan=2>
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו משתמשים בתחום המבוקש</asp:Label>
            </td>
        </tr>        
        <tr><td></td></tr>
        <tr>
            <td width="57%">
                <table cellspacing="0" cellpadding="0" border="0" align="right" width="90%">                    
                     <tr width="100%">
                        <td class="MapFather" align="right" width="58%" valign=top>
                            <div>
                            <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%"> 
                                <tr>
                                    <td align="right" width="100%">
                                        <table cellspacing="1" cellpadding="1" border="0" align="center" width="100%">
                                            <tr>
                                                <td align="right" width="5%">
                                                    <asp:label id="lblMosad" runat="server" CssClass="newsIn">מוסד</asp:label>
                                                </td>
                                                <td align="right" width="15%">
                                                    <asp:label id="inpMosad" runat="server" CssClass="MapFather"></asp:label>
                                                </td>
                                                <td align="right" width="9%">
                                                    <asp:Label ID="lblViewType" runat="server" CssClass="newsIn">סוג תצוגה</asp:Label>
                                                </td>
                                                <td align="right" width="16%">
                                                    <asp:DropDownList ID="inpViewType" runat="server" CssClass="MapFather" 
                                                        DataValueField="ViewType" DataTextField="ViewDesc" Enabled="true" Width="100%" OnSelectedIndexChanged="inpViewType_SelectedIndexChanged" AutoPostBack="True">
                                                        <asp:ListItem Value="0">לא פעילים</asp:ListItem>                                                        
                                                        <asp:ListItem Value="1" Selected="True">פעילים</asp:ListItem>                                                        
                                                    </asp:DropDownList>
                                                </td>                                                
                                                <td align="right" width="10%">
                                                    <asp:HyperLink ID="lnkPrint" runat="server" 
                                                        NavigateUrl="javascript:OpenUserManagePrint()" Visible="false">
                                                    <img src="../../SitePics/printer.gif" style="border:none"/>
                                                    </asp:HyperLink>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>                                                              
                                <tr>
                                    <td width="100%" align="right">                                    
                                        
                                        <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
                                        <input type=hidden id=hidPageCode runat=server value=0 />                           
                                        <asp:GridView id="grdUsers" runat="server" CssClass="MapFather" 
                                            AllowSorting="True"
					                        Height="30px"  HorizontalAlign="Right" AutoGenerateColumns="False" Width="97%"
                                            onpageindexchanging="grdUsers_PageIndexChanging" 
                                            onsorting="grdUsers_Sorting" 
                                            DataKeyNames="UserName,UserFullName,PermissionType,LastEntrance,IsActive,SessionID,LoginFailures,PhoneNo" 
                                            onrowdatabound="grdUsers_RowDataBound"  AllowPaging="false">
					                        <EditRowStyle HorizontalAlign="Right"></EditRowStyle>
					                        <HeaderStyle HorizontalAlign="Center" Height="30px" CssClass="headergrid"></HeaderStyle>
					                        <Columns>                                    
						                        <asp:BoundField DataField="UserName" HeaderText="שם משתמש">
							                        <HeaderStyle ForeColor="#FFFFFF"></HeaderStyle>
							                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
						                        </asp:BoundField>

                                                <asp:TemplateField HeaderText="שם מלא" SortExpression="UserFullName">
                                                  <HeaderStyle ForeColor="#FFFFFF" Width="180px"></HeaderStyle>
							                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    <ItemTemplate>
                                                        <div align="right">
                                                            <asp:LinkButton ID="lnkRights" runat="server" Text='<%# Bind("UserFullName") %>' OnClick="lnkUserFullName_Click"></asp:LinkButton>                                                        
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                
                                                <asp:BoundField DataField="PhoneNo" HeaderText="טלפון">
							                        <HeaderStyle ForeColor="#FFFFFF" Width="160px"></HeaderStyle>
							                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
						                        </asp:BoundField>

                                                <asp:TemplateField HeaderText="סוג הרשאה" SortExpression="PermissionType">
                                                  <ItemStyle CssClass="MapFather" HorizontalAlign="Left" Width="140px" />
                                                  <HeaderStyle ForeColor="White"/>
                                                    <ItemTemplate>
                                                        <span align="left">
                                                        <asp:Label ID="lblPermissionType" runat="server" Text='<%# Bind("PermissionType") %>'></asp:Label>
                                                        </span>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                                       
						                        <asp:BoundField DataField="LastEntrance"  ReadOnly="True" HeaderText="תאריך כניסה אחרונה" 
                                                        DataFormatString="{0:HH:mm dd/MM/yyyy}">
							                        <HeaderStyle ForeColor="#FFFFFF" Width="90px"></HeaderStyle>
							                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                        </asp:BoundField>
                                                
                                                <asp:BoundField DataField="LoginFailures" HeaderText="כשלונות התחברות">
							                        <HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
							                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                        </asp:BoundField>
                                                	
                                                <asp:TemplateField HeaderText="איפוס משתמש" Visible="false">
                                                  <ItemStyle CssClass="MapFather" Width="10%"/>
                                                  <HeaderStyle ForeColor=White />
                                                    <ItemTemplate>
                                                        <div align="center">                                                            
                                                            <asp:LinkButton ID="lnkResetUser" runat="server" Text="אפס" Onclick="lnkResetUser_Click"></asp:LinkButton>                                    
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
					                        </Columns>
					                        <PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
                                            <PagerSettings Visible=false />
					                        <AlternatingRowStyle BackColor="#d1dbf3" />							
				                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                           </div>
                        </td>
                        <td width="1px"></td>
                        <td align="right" width="42%" valign="top">                                                        
                                <asp:TabContainer ID="TabMain" runat="server" Width="100%" ActiveTabIndex="0" 
                                    Height="290px" Visible="false" ForeColor="#003399" 
                                    CssClass="ajax__tab_yuitabview-theme" TabIndex="2">
                                    <asp:TabPanel ID="TabPermissions" runat="server" HeaderText="הרשאות" >
                                        <HeaderTemplate>הרשאות</HeaderTemplate>
                                        <ContentTemplate>
                                            <table cellspacing="2" cellpadding="2" border="0" align="right" width="100%">                                
                                                <tr >
                                                    <td class="Hospital" align="right">
                                                        <asp:Label ID="lblUserFullNameHeader" runat="server" >שם משתמש</asp:Label>
                                                    </td>
                                                    <td class="MapFather">
                                                        <asp:LinkButton ID="lnkCreateRight" runat="server" Text='הרשאה חדשה' OnClick="lnkCreateRight_Click"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                                <tr align="right">
                                                    <td colspan="2" class="MapFather" align="right"  width="100%"> 
                                                    <div>                                                                                                                                            
                                                        <asp:GridView id="grdPermissions" runat="server" CssClass="MapFather" 
                                                            AllowPaging="False" PageSize="8"
					                                        Height="30px"  HorizontalAlign="Right" AutoGenerateColumns="False" Width="97%" 
                                                            DataKeyNames="RightId,UserName,CreateDate,Status,CreateUserName,PermissionType,PermissionDesc" 
                                                            onrowdatabound="grdPermissions_RowDataBound">
					                                        <EditRowStyle HorizontalAlign="Right"></EditRowStyle>
					                                        <HeaderStyle HorizontalAlign="Center" Height="30px" CssClass="headergrid"></HeaderStyle>
					                                        <Columns>					
						                                        <asp:BoundField DataField="CreateDate" HeaderText="תאריך">
							                                        <HeaderStyle ForeColor="#FFFFFF" Width="170px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                                        </asp:BoundField>
                                                                <asp:BoundField DataField="PermissionDesc" HeaderText="הרשאה">
							                                        <HeaderStyle ForeColor="#FFFFFF" Width="140px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
						                                        </asp:BoundField>                        
                                                                <asp:TemplateField HeaderText="סטטוס" SortExpression="Status">
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="45px" />
                                                                    <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                                                                    <ItemTemplate>
                                                                        <div>
                                                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="CreateUserName" HeaderText="משתמש מגדיר">
							                                        <HeaderStyle ForeColor="#FFFFFF" Width="90px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                                        </asp:BoundField>
                                                                <asp:TemplateField HeaderText="פעולות">
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="45px" />
                                                                    <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                                                                    <ItemTemplate>
                                                                        <div align="center">
                                                                            <asp:LinkButton ID="lnkCancelRight" runat="server" Text='בטל' OnClick="lnkCancelRight_Click"></asp:LinkButton>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>                                                
					                                        </Columns>
					                                        <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
					                                        <AlternatingRowStyle BackColor="#d1dbf3" />							
				                                        </asp:GridView>                                                                                                         
                                                    </div>   
                                                    </td>            
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                    <asp:TabPanel ID="TabHistory" runat="server" HeaderText="היסטוריה">
                                        <HeaderTemplate>היסטוריה</HeaderTemplate>
                                        <ContentTemplate>
                                             <table cellspacing="2" cellpadding="2" border="0" align="right" width="100%"> 
                                                  <tr align="right">
                                                    <td colspan="2" class="MapFather" align="right" width="100%"> 
                                                    <div>
                                                        <asp:GridView id="grdHistory" runat="server" CssClass="MapFather" 
                                                            AllowPaging="False" PageSize="8"
					                                        Height="30px"  HorizontalAlign="Right" AutoGenerateColumns="False" Width="95%" 
                                                            DataKeyNames="RightId,UserName,CreateDate,Status,CreateUserName,PermissionType,PermissionDesc" 
                                                            onrowdatabound="grdHistory_RowDataBound">
					                                        <EditRowStyle HorizontalAlign="Right"></EditRowStyle>
					                                        <HeaderStyle HorizontalAlign="Center" Height="30px" CssClass="headergrid"></HeaderStyle>
					                                        <Columns>					
						                                        <asp:BoundField DataField="CreateDate" HeaderText="תאריך">
							                                        <HeaderStyle ForeColor="White" Width="170px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                                        </asp:BoundField>
                                                                <asp:BoundField DataField="PermissionDesc" HeaderText="הרשאה">
							                                        <HeaderStyle ForeColor="White" Width="140px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
						                                        </asp:BoundField>                        
                                                                <asp:TemplateField HeaderText="סטטוס" SortExpression="Status">
                                                                    <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="45px" />
                                                                    <HeaderStyle ForeColor=White HorizontalAlign=Right/>
                                                                    <ItemTemplate>
                                                                        <div>
                                                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="CreateUserName" HeaderText="משתמש מגדיר">
							                                        <HeaderStyle ForeColor="White" Width="90px"></HeaderStyle>
							                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
						                                        </asp:BoundField>                                                                                            
					                                        </Columns>
					                                        <PagerStyle HorizontalAlign="Center" CssClass="pager"></PagerStyle>
					                                        <AlternatingRowStyle BackColor="#D1DBF3" />							
				                                        </asp:GridView>                                                                                                         
                                                    </div>                                                                                                                               
                                                    </td>            
                                                </tr>
                                             </table>                                            
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>                            
                            
                        </td>                        
                    </tr>
                    <tr>
                        <td style="height:18px;display:none" align="left" dir="rtl" >
                            <table width="100%" cellpadding="0" cellspacing="0" dir="ltr" border="0" id="tblPaging" runat="server">
                               <tr>
                                    <td style="width:200px" align="right" class="MapFather">
                                        <asp:Label ID="lblPagesText" runat="server" CssClass="subtitletext"></asp:Label>
                                    </td>
                                    <td align="right" style="width:160px" dir="rtl"></td>
                                    <td align="center" style="width:200px" dir="rtl" class="MapFather">
                                        <asp:Label ID="lblResultMsg" runat="server" CssClass="subtitletext"></asp:Label>
                                    </td>
                                    <td align="right" style="width:400px" dir="rtl">
                                        <asp:Literal ID="ltrPages" runat="server" ></asp:Literal>
                                    </td>
                                </tr>            
                            </table>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>        
                </table>
            </td>  
        </tr>                                                                                                                     
    </table>

    
       <div class="messageBox" id="divMessage" runat="server" style="position:absolute;top:50px;left:50px;display:none;" onclick="this.style.display='none'">
          <div class="VEShadow"> </div>
            <div class="messageBoxInside">
                <br />
                <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label> 
            </div>
        </div>
    <asp:HyperLink ID="lnkModalCreateUserRight" runat="server" style="display:none"></asp:HyperLink>
    <asp:ModalPopupExtender ID="mpeCreateUserRight" runat="server"                   
                BehaviorID="modelPopupExtenderCreateUserRight" 
                TargetControlID="lnkModalCreateUserRight"
                PopupControlID="popUpPanelCreateUserRight" 
                CancelControlID="btnCancelCreateUserRight"
                BackgroundCssClass="modalBackground">
    </asp:ModalPopupExtender>
    <asp:Panel ID="popUpPanelCreateUserRight" runat="server"  CssClass="PopUp" style="width:300px;height:200px; display:none">
    <asp:Button ID="btnCancelCreateUserRight" runat="server" style="display:none"/>    
        <table cellspacing="0" cellpadding="0" border="0" align="center" width="80%">
            <tr>
                <td colspan="2" align="right">
                    <asp:Label ID="lblUserRight" runat="server" class="Hospital">הרשאה חדשה</asp:Label>
                </td>
            </tr>    
            <tr><td colspan="2"></td></tr>                                           
            <tr>
                <td align="right" width="40%">
                    <asp:Label ID="lblUserName" runat="server" CssClass="MapFather">שם משתמש</asp:Label>
                </td>                                
                <td align="right">
                    <asp:Label id="inpUserName" runat="server" CssClass="MapFather" Width="100%"></asp:Label>
                </td>
            </tr> 
            <tr>
                <td align="right">
                    <asp:Label ID="lblFirstName" runat="server" CssClass="MapFather">שם פרטי</asp:Label>
                </td>                                
                <td align="right">
                    <asp:Label ID="inpFirstName" runat="server" ReadOnly="true"  CssClass="MapFather" Width="100%"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblLastName" runat="server" CssClass="MapFather">שם משפחה</asp:Label>
                </td>                                
                <td align="right">
                    <asp:Label ID="inpLastName" runat="server" ReadOnly="true" CssClass="MapFather" Width="100%"></asp:Label>
                </td>
            </tr>                 
            <tr>
                <td align="right" width="40%">                    
                    <asp:Label ID="lblUserRightType" runat="server" CssClass="MapFather">סוג הרשאה</asp:Label>
                </td>                                                
                <td align="right" width="40%">
                    <asp:DropDownList ID="inpUserRightType" runat="server"  CssClass="MapFather" 
                        Width="100%" DataValueField="PermissionType" 
                        DataTextField="PermissionDesc" 
                        onselectedindexchanged="inpUserRightType_SelectedIndexChanged" 
                        AutoPostBack="True">
                    </asp:DropDownList>                    
                </td>
            </tr>                  
            <tr align="right">
                <td style="width:100px" class="MapFather">
                    <asp:Label ID="lblUserAttachment" runat="server" Visible="false"> מסמך</asp:Label>
                </td>
                <td style="width:250px" dir="rtl">
                    <asp:FileUpload ID="inpUserAttachment" runat="server"  Visible="false" Width="250px" />                                
                </td>
            </tr>                
            <tr><td colspan="2"></td></tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnCreateUserRight" runat="server" CssClass="btnClassGreen" 
                        Text="הוסף הרשאה" onclick="btnCreateUserRight_Click" Width="130px" Enabled="false"></asp:Button>                
                    <asp:Button ID="btnExitUserRight" runat="server" CssClass="btnClassGreen" Text="יציאה" 
                        onclick="btnExitUserRight_Click"  Width="130px"></asp:Button>
                </td>                                                    
            </tr>            
        </table>  
        
        <div class="messageBox" id="div1" runat="server" style="position:absolute;top:50px;left:50px;display:none;" onclick="this.style.display='none'">
          <div class="VEShadow"> </div>
            <div class="messageBoxInside">
                <br />
                <asp:Label ID="Label9" runat="server" CssClass="NewsHeadUrgen">הודעה</asp:Label> 
            </div>
        </div>
       </div>              
    </asp:Panel>
      
    <script>
        function SetPage(pageNumber) {
            var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
            hidPage.value = pageNumber;
            btnPage = document.getElementById("<%=btnPaging.ClientID %>");
            btnPage.click();
        }

        FreezeGridViewHeader('<%=grdUsers.ClientID %>', 'WrapperDiv');
        FreezeGridViewHeader('<%=grdHistory.ClientID %>', 'WrapperDiv');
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
                     
                        /*tbody.style.overflowX = "hidden";
                        tbody.overflow = 'auto';
                        tbody.overflowX = 'hidden';*/
                    }
                    grid.style.visibility = 'visible';
                }
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(EndRequest);

            function EndRequest(sender, args) {
                FreezeGridViewHeader('<%=grdUsers.ClientID %>', 'WrapperDiv');
                FreezeGridViewHeader('<%=grdHistory.ClientID %>', 'WrapperDiv');
            }

    </script>
   
          
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
