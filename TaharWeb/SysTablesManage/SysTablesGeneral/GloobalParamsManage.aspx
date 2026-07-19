<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GloobalParamsManage.aspx.cs" Inherits="SysTablesManage_SysTablesGeneral_GloobalParamsManage" MasterPageFile="~/MainSite/MainSite.master" Theme="MainSite"%>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <script language=javascript src="../../JSFunctions/SysTablesManage.js"></script>
<asp:UpdatePanel ID=pnlUpdate runat=server>
<ContentTemplate>
     <table style="width:850px;height:100%;margin-top:10px" border=0 cellpadding=0 cellspacing=0>
    <tr style="height:35px" valign=middle>
        <td  align=center>
        <asp:Button runat=server id=btnRefreshCache Text="רפרוש מטמון" Width=200px 
                            CssClass=btnClassGreen onclick="btnRefreshCache_Click" 
                TabIndex="11" />
        </td>
    </tr>        
          <tr style="height:35px;display:none" valign=middle >
        <td  align=center>
        <asp:Button runat=server id=Button1 Text="טסט" Width=200px 
                            CssClass=btnClassGreen 
                TabIndex="11" OnClick="Button1_Click" />
            <asp:Label runat="server" ID="lblerror" ></asp:Label>
        </td>
    </tr>        
    </table>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>