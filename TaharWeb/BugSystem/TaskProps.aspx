<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaskProps.aspx.cs" Inherits="BugSystem_TaskProps" Theme="MainSite"%>

<%@ Register src="BugAttachments.ascx" tagname="BugAttachments" tagprefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>פרטי משימה</title>
  
    <style type="text/css">
        .InputTextClass
        {}
    </style>
  
</head>
<body dir=rtl>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" >
             
 </asp:ToolkitScriptManager >
  
     <table style="width:940px;margin-top:0px;" border=0>
   
    <tr>
        <td align=center>
         
                    
                        <table cellpadding=0 cellspacing=0 width=100% >
                            <tr>
                                 <td align=right class=MapGrandfather>פרטי משימה מס'  <asp:Label ID=lblTaskID runat=server></asp:Label></td>
                                 <td style="width:1%"></td>
                  
                                <td style="width:30%" align=right class=MapGrandfather>מסמכים מצורפים</td>
                            </tr>
                            <tr >
                                <td class=tdpanelClass valign=top>
                                 <table width=100% border=0>
                                      <tr>
                                         <td align=right style="width:15%"><asp:Label ID=lblSystemName runat=server 
                                                 CssClass="MapFather">מערכת</asp:Label></td>
                                            <td align=right tyle="width:40%">
                                                <asp:Label ID="inpSystemName" runat="server" CssClass="MapFatherBlue"></asp:Label>
                                            </td>
                                              <td align=right style="width:20%"><asp:Label ID=lblProgrammerName runat=server 
                                                      CssClass="MapFather">תוכניתן</asp:Label></td>
                                            <td align=right ><asp:Label ID="inpProgrammerName" runat="server" CssClass="MapFatherBlue"></asp:Label></td>
                                        </tr>
                                        <tr>
                                         <td align=right style="width:15%"><asp:Label ID=lblCreateDate runat=server 
                                                 CssClass="MapFather">תאריך יצירה</asp:Label></td>
                                            <td align=right tyle="width:40%">
                                                <asp:Label ID="lblCreateDateValue" runat="server" CssClass="MapFather"></asp:Label>
                                            </td>
                                              <td align=right style="width:20%"><asp:Label ID=lblUpdateDate runat=server 
                                                      CssClass="MapFather">תאריך עדכון</asp:Label></td>
                                            <td align=right ><asp:Label ID="lblUpdateDateValue" runat="server" CssClass="MapFather"></asp:Label></td>
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblCreator runat=server CssClass="MapFather">שם יוצר</asp:Label></td>
                                            <td align=right >
                                                <asp:Label ID="lblCreatorValue" runat="server" CssClass="MapFather"></asp:Label>
                                            </td>
                                              <td align=right ><asp:Label ID=lblTaskType runat=server CssClass="MapFather">סוג משימה</asp:Label></td>
                                            <td align=right ><asp:DropDownList ID=sltTaskType runat=server Width=100% 
                                                    TabIndex=0 DataTextField="ValueName" DataValueField="ValueCode"></asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                         <td align=right ><asp:Label ID=lblPriority runat=server CssClass="MapFather">עדיפות</asp:Label></td>
                                            <td align=right >
                                                <asp:DropDownList ID="sltPriority" runat="server" 
                                                    TabIndex="1" 
                                                    Width="100%" DataTextField="ValueName" DataValueField="ValueCode">
                                                </asp:DropDownList>
                                            </td>
                                              <td align=right ><asp:Label ID=lblStatus runat=server CssClass="MapFather">סטטוס משימה</asp:Label></td>
                                            <td align=right ><asp:DropDownList ID=sltStatus runat=server Width=100% TabIndex=2 DataTextField="ValueName" DataValueField="ValueCode"></asp:DropDownList></td>
                                        </tr>
                                         <tr>
                                         <td align=right valign="top" ><asp:Label ID=lblSubject runat=server CssClass="MapFather">נושא</asp:Label></td>
                                            <td align=right colspan=3><asp:TextBox ID=inpSubject runat=server Width="99%" 
                                                    CssClass=InputTextClass BackColor=White TextMode="MultiLine" TabIndex=3></asp:TextBox></td>
                                         
                                        </tr>
                                        <tr>
                                         <td align=right valign="top" ><asp:Label ID=lblDescription runat=server CssClass="MapFather">תיאור</asp:Label></td>
                                            <td align=right colspan=3><asp:TextBox ID=txtDEscription runat=server Width="99%" 
                                                    CssClass=InputTextClass BackColor=White TextMode="MultiLine" 
                                                    Height="140px" TabIndex=4></asp:TextBox>
                                           </td>
                                        </tr>
                                         <tr>
                                         <td align=right valign="top" ><asp:Label ID=lblAnswer runat=server CssClass="MapFather">תשובה</asp:Label></td>
                                            <td align=right colspan=3>
                                                <asp:TextBox ID=txtAnswer runat=server Width="99%" 
                                                    CssClass=InputTextClass BackColor=White TextMode="MultiLine" 
                                                    Height="140px" TabIndex=5></asp:TextBox>
                                           </td>
                                        </tr>
                                    </table>
                                </td>
                                <td ></td>
                              
                                <td class=tdpanelClass valign=top align=right style="width:350px">
                                   
                                               <uc1:BugAttachments ID="BugAttachments" runat="server" />
                                               &nbsp;
                                               </td></tr>
                                               </table>
                                               </td></tr>
                                               
    <tr>
        <td align=left style="height:30px" valign=bottom>
         <table cellpadding=2 cellspacing=0 dir=ltr>
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed 
                            OnClientClick="RefreshParent()" /></td>
                    <td><asp:Button runat=server id=btnCreate Text="צור חדש" Width=120px 
                            CssClass=btnClassGreen  TabIndex="15" onclick="btnCreate_Click" /></td>
                    <td><asp:Button runat=server id=btnSave Text="שמירה" Width=120px 
                            CssClass=btnClassGreen onclick="btnSave_Click" TabIndex="14" /></td>
                  
                </tr>
            </table>
        </td>
    </tr>
    </table>
          <script type="text/javascript">
         function RefreshParent() {
             if (parent.parent != null) {
                 parent.parent.RefreshPage(); 
                 parent.parent.GB_hide();
             }
         }
         </script>                                   
                               
                                               

    </form>
</body>
</html>
