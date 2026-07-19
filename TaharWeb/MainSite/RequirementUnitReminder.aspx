<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementUnitReminder.aspx.cs" Inherits="MainSite_RequirementUnitReminder" Theme="MainSite"%>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>תזכורות</title>
     <script src="../JSFunctions/EditorInit.js" language=javascript type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
      <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
             </asp:ToolkitScriptManager>
    <div>
       <asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
    <center>
     <table style="width:840px;height:100%;margin-top:0px;" border=0>
   
    <tr>
        <td align=left valign=top>
     
            <table cellpadding=0 cellspacing=0 style="height:60px;width:840px;"  border=0>
                <tr>
                    <td valign=top dir=rtl class="tdpanelClass">
                     <table width=810px cellpadding=1 cellspacing=1>
                            <tr align=right>
                                <td style="width:80px"><asp:Label ID=lblRequestNumber runat=server 
                                        CssClass=MapFather>מס' בקשה</asp:Label></td>
                                <td style="width:80px"><asp:Label ID=inpRequestNumber runat=server 
                                        CssClass=NewsHead></asp:Label></td>
                                <td style="width:30px">
                                    <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                </td>
                                <td dir=rtl style="width:100px">
                                    <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td style="width:80px">
                                    <asp:Label ID="lblRequester" runat="server" CssClass="MapFather">גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl style="width:220px">
                                    <asp:Label ID="inpRequester" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                                             
                                <td style="width:70px">
                                    <asp:Label ID="lblRequestDate" runat="server" CssClass="MapFather">ת. בקשה</asp:Label>
                                </td>
                                <td dir=rtl style="width:90px">
                                    <asp:Label ID="inpRequestDate" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               
                            </tr>
                             <tr align=right>
                                <td ><asp:Label ID="lblRequestStatus" runat=server CssClass=MapFather>סטטוס בקשה</asp:Label></td>
                                <td ><asp:Label ID="inpRequestStatus" runat=server CssClass=NewsHead></asp:Label></td>
                                <td >
                                    <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                </td>
                                <td dir=rtl >
                                    <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="lblUnit" runat="server" CssClass="MapFather" style="color:Black">יחידה</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpUnit" runat="server" CssClass="NewsHead"></asp:Label>
                                     <asp:TextBox ID=inpUnitMail runat=server style="display:none" ></asp:TextBox>
                                      <asp:TextBox ID=inpUnitFaxMail runat=server style="display:none" ></asp:TextBox>
                                </td>
                                                             
                                <td >
                                    <asp:Label ID="lblSignDate" runat="server" CssClass="MapFather">ת. חותמת</asp:Label>
                                </td>
                                <td >
                                    <asp:Label ID="inpSignDate" runat="server" CssClass="NewsHead"></asp:Label>
                                </td>
                               
                            </tr>
                        </table>
                        
 
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td valign=top   align=center>
          
             <table cellpadding=0 cellspacing=0 style="height:60px;width:840px;"  border=0>
                <tr>
                    <td align=right style="height:30px" ><asp:Label ID=lblRemindersList runat=server CssClass="NewsHead">רשימת תזכורות ליחידה </asp:Label></td>
                </tr>
                <tr id=trNoRowsMesage runat=server>
                     <td style="height:30px" valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין תזכורות</asp:Label></td>
                 </tr>
        
                 <tr>
                    <td align=right dir=rtl style="height:200px" valign=top>
                    <asp:GridView ID="grdReminders" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               
                onpageindexchanging="grdResult_PageIndexChanging" 
               DataKeyNames="RequirementID"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=422px  />
                    </asp:BoundField >
                       <asp:BoundField DataField="OrderFileDate" HeaderText="ת. הזמנת תיק" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >
                    
                       <asp:BoundField DataField="TizkoretDate" HeaderText="ת. תזכורת" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >
      
                
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
       
                    </td>
                </tr>
                </table>
            
         
        </td>
    </tr>
    <tr>
        <td valign=top   align=center>
          
             <table cellpadding=0 cellspacing=0 style="height:60px;width:840px;"  border=0>
                <tr>
                    <td align=right style="height:30px" ><asp:Label ID=lblReqirementsList runat=server CssClass="NewsHead">רשימת דרישות ליחידה </asp:Label></td>
                </tr>
                 <tr>
                    <td align=right dir=rtl style="height:180px" valign=top>
                          <asp:GridView ID="grdRequirements" runat="server" 
              AutoGenerateColumns="False"                
                onpageindexchanging="grdRequirements_PageIndexChanging" 
               DataKeyNames="RequirementID,RequirementMerukazID"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                         >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=430px  />
                    </asp:BoundField >
                       <asp:BoundField DataField="OrderFileDate" HeaderText="ת. הזמנת תיק" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >
                    <asp:BoundField DataField="OptionDesc" HeaderText="סוג הדפסה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px  />
                    </asp:BoundField >
                       <asp:BoundField DataField="ClientRecievingDate" HeaderText="ת. הגעה" 
                        ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=90px/>
                    </asp:BoundField >
                    
                   
                    <asp:TemplateField HeaderText="בחר">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkToRemind" runat="server" AutoPostBack="True" OnCheckedChanged="chkToRemind_CheckedChanged" />
                        </ItemTemplate>
                      <ItemStyle Width=60px HorizontalAlign=Center />  
                    </asp:TemplateField>
                    
                
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
            </asp:GridView>
       
                    </td>
                </tr>
                </table>
            
         
        </td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr >
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="window.close() " />
                           </td>
                    <td>
                        <asp:Button ID="btnSend" runat="server" CssClass="btnClassGreen" Text="שלח" 
                            Width="120px" onclick="btnSend_Click" />
                            </td>
                     <td>       
                       </td>
                    <td dir=rtl>  <asp:DropDownList ID=inpSendTypes runat=server 
                                                    Width="220px" 
    CssClass=InputTextClass ></asp:DropDownList>
                            </td>
                    
                    <td ><asp:Label ID="lblSendTypes" runat="server" CssClass="MapFather">צורת משלוח</asp:Label></td>
                    <td>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
        </table>
        </center>
        <div class=messageBox id=divMessage runat=server style="position:absolute;top:100px;left:300px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
        
      <asp:Literal ID=ltrJavascript runat=server></asp:Literal>
  </ContentTemplate>
  </asp:UpdatePanel> 
    </div>
    </form>
</body>
</html>
