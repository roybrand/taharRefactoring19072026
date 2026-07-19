<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementsNipukMerukaz.aspx.cs" Inherits="MainSite_PrintRequirementsNipukMerukaz" %>


<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>הדפסת בקשות</title>
</head>
<body dir=rtl>
   <form id="form1" runat="server" >
         <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
    <asp:UpdatePanel id=pnlMainUpdate runat=server>
    <ContentTemplate>
   <div id="DivMain">
      <table style="width:100%;height:100%;" border=0>
      <tr>
    <td align=left valign=middle class="MapFather" dir=rtl>
    <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
    </td>
   </tr>
   <tr>
    <td align=center valign=middle class="HospitalBlack" >הדפסת דרישות להזמנה מרוכזת</td>
   </tr>
   <tr>
    <td align=right>&nbsp;</td>
   </tr>
    <tr>
        <td align=right>
            <table width=100% >
                <tr>
                    <td>
                        <table width=30% cellpadding=1 cellspacing=1 border=0 class=tdpanelClassGray  runat=server id=tblParams>
                            <tr align=right>
                                <td style="width:80px"><asp:Label ID=lblUnit runat=server 
                                        CssClass=MapFather>יחידה</asp:Label></td>
                                <td style="width:180px;">
                                    <asp:Label ID=inpUnit runat=server 
                                        CssClass=MapFather>שם יחידה</asp:Label></td>
                               
                               </tr>
                        </table>
                        </td>
                        </tr>
                        </table>
         
        </td>    
   
        </tr>
        
        <tr>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFather runat=server >לא נמצאו דרישות בתחום המבוקש</asp:Label></td>
        </tr>
        <tr>
            <td align=left>&nbsp;</td>
        </tr>
        <tr>
            <td align=center valign=top dir=rtl>
           
                  <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="false" AutoGenerateColumns="False" 
               Width="960px" 
                AllowPaging="false" BorderStyle=Solid BorderColor=Black GridLines=Both>
                 <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>
             
                       <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה" 
                        DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="RequestCreateDate" HeaderText="ת. הקלדה" 
                         DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                      <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" 
                        SortExpression="FullRequestNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=40px />
                    </asp:BoundField >
                       <asp:BoundField DataField="FullRequestNumber" HeaderText="מס' בקשה" 
                        SortExpression="FullRequestNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=110px  />
                    </asp:BoundField >
                      <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=200px  />
                    </asp:BoundField >
                     <asp:BoundField DataField="CommentToUnit" HeaderText="הערות" 
                        SortExpression="CommentToUnit" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                
                </Columns>
               
               
            </asp:GridView>
            </td>
        </tr>
        </table>
     </div>   
         <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuildExcel onclick="btnBuildExcel_Click"
            />
    </ContentTemplate>
     <Triggers>
    <asp:PostBackTrigger ControlID="btnBuildExcel" />
</Triggers>
    </asp:UpdatePanel>
     <script>
         printFull();

         function MakeExcel() {
             var but = document.getElementById("<%=btnBuildExcel.ClientID %>");
             but.click();
         }

    </script>
   
    </form>
</body>
</html>
