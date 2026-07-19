<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LetterHeaderFooterMosad.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_LetterHeaderFooterMosad"  Theme="MainSite"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Namespace="AppControls"  tagprefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
        <td align=center valign=middle class="Hospital" >הגדרת ראש ותחתית של המכתב למוסד</td>
    </tr>
    <tr>
        <td>
            <table cellpadding=0 cellspacing=0 width=100%>
                <tr style="height:30px" valign=middle>
                    
                    <td align=right style="width:80px">&nbsp;</td>
                     <td align=right style="width:70px">&nbsp;</td>

                    <td align=right style="width:90px" >&nbsp;</td>
                     <td align=right style="width:70px">&nbsp;</td>

                      <td align=right dir=rtl >
                         <asp:DropDownList ID="sltMosadot" runat="server" AutoPostBack="True" 
                             Width="200px" DataTextField="MosadName" DataValueField="Mosad" 
                              onselectedindexchanged="sltMosadot_SelectedIndexChanged">
                         </asp:DropDownList>
                                </td>
                     <td align=right style="width:40px">מוסד</td>       
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align=center valign=middle class="Hospital">ראש מכתב</td>
    </tr>
    <tr>
        <td><cc1:HTMLEditor  Width="780px"  
        Height="250px"
        runat="server" ID=EditorHeader >
         
        </cc1:HTMLEditor></td>
    </tr>
    <tr>
        <td align=center valign=middle class="Hospital">תחתית מכתב</td>
    </tr>
    <tr>
        <td><cc1:HTMLEditor  Width="780px"  
        Height="250px"
        runat="server" ID=EditorFooter >
         
        </cc1:HTMLEditor></td>
    </tr>
    <tr>
        <td align=left>
            <table cellpadding=2 cellspacing=0 dir=ltr>
                <tr>
                    <td><asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed OnClientClick="javascript:window.close()" 
                            /></td>
                    <td><asp:Button runat=server id=btnUpdate Text="עדכן " Width=120px 
                            CssClass=btnClassGreen onclick="btnUpdate_Click"  /></td>
                    <td>&nbsp;</td>
                    <td style="width:180px" align=right>&nbsp;</td>
                    <td style="width:282px" align=right>&nbsp;</td>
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
            CustomOnLoad('<%=EditorHeader.ClientID %>');
            CustomOnLoad('<%=EditorFooter.ClientID %>'); 
        }

    </script>
    </form>
    
    
</body>
</html>

