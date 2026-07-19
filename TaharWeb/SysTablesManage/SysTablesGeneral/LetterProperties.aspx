<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LetterProperties.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_LetterProperties" Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Namespace="AppControls"  tagprefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>פרטי מכתב</title>
    <script src="../../JSFunctions/EditorInit.js" language=javascript></script>
    <script src="../../HTMLEditorData/functions.js" language=javascript></script>
</head>
<body style="margin:0">
    <form id="form1" runat="server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    <center>
    <div>
    <table style="width:780px;height:100%;" border=0 cellpadding=0 cellspacing=0>
    <tr>
        <td align=center valign=middle class="Hospital" ><asp:Label ID=lblLetterPageHeader runat=server>פרטי מכתב</asp:Label></td>
    </tr>
    <tr>
        <td>
            <table cellpadding=0 cellspacing=0 width=100%>
                <tr style="height:30px" valign=middle>
                    <td ></td>
                    <td align=right style="width:80px"><asp:Label ID=lblLetterPublishDate runat=server CssClass="NewsHead">01/02/10</asp:Label></td>
                     <td align=right style="width:80px"><asp:Label ID=lblPublishDate runat=server CssClass="MapFather">תאריך פרסום</asp:Label></td>

                    <td align=right style="width:90px" ><asp:Label ID=lblLetterUpdateDate runat=server CssClass="NewsHead">01/02/10</asp:Label></td>
                     <td align=right style="width:70px"><asp:Label ID=lblUpdateDate runat=server CssClass="MapFather">תאריך עדכון</asp:Label></td>

                     <td align=right style="width:90px" ><asp:Label ID=lblLetterCreateDate runat=server CssClass="NewsHead">01/02/10</asp:Label></td>
                     <td align=right style="width:70px"><asp:Label ID=lblCreateDate runat=server CssClass="MapFather">תאריך יצירה</asp:Label></td>
                            
                      <td align=right ><asp:TextBox ID=inpLetterName runat=server Width="97%" 
                              CssClass=InputTextClass MaxLength="50"></asp:TextBox></td>
                     <td align=right style="width:40px"><asp:Label ID=lblDesc runat=server CssClass="MapFather">תאור</asp:Label></td>       
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align=center><cc1:HTMLEditor  Width="780px"  
        Height="590px"
        runat="server" ID=EditorMain >
         
        </cc1:HTMLEditor></td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr>
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed OnClientClick="javascript:window.close()" 
                            /></td>
                    <td><asp:Button runat=server id=btnUpdate Text="עדכן מכתב" Width=120px 
                            CssClass=btnClassGreen onclick="btnUpdate_Click"  /></td>
                    <td><asp:Button runat=server id=btnPreView Text="תצוגה מקדימה" Width=120px 
                            CssClass=btnClassGreen onclick="btnPreView_Click"  /></td>
                    <td style="width:180px" align=right><asp:Button runat=server id=btnPublish Text="פרסם מכתב" Width=120px 
                            CssClass=btnClassRed onclick="btnPublish_Click" /></td>
                    <td style="width:282px" align=right><asp:Button runat=server id=btnReturnSource 
                            Text="שחזר מקור" Width=120px 
                            CssClass=btnClassRed onclick="btnReturnSource_Click"  /></td>
                </tr>
            </table>
        </td>
    </tr>
    </table>
    <asp:Literal ID=ltrJavascript runat=server></asp:Literal>
    </div>
    </center>
    <script>
        // Attach a handler to the load event.
        Sys.Application.add_load(CustomFunction);
        function CustomFunction() {
            //Setup myOnLoad to run AFTER the load event handlers have all completed
            window.setTimeout(SetEditor, 0);
        }
        function SetEditor() 
        {
            CustomOnLoad('<%=EditorMain.ClientID %>'); 
        }

    </script>
    </form>
    
    
</body>
</html>
