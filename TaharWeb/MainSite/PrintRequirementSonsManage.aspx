<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementSonsManage.aspx.cs" Inherits="MainSite_PrintRequirementSonsManage"  Theme="PrintSite"  EnableEventValidation = "false"%>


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
    <td align=center valign=middle class="HospitalBlack" >דוח תתי דרישות בעלי סטטוס שונה</td>
   </tr>
   <tr>
    <td align=right>&nbsp;</td>
   </tr>
    <tr>
        <td align=center>
            <table width=100% >
                <tr>
                    <td>
                        <table width=100% cellpadding=1 cellspacing=1 border=0 class=tdpanelClassGray  runat=server id=tblParams>
                            <tr align=right>
                                <td style="width:80px"><asp:Label ID=lblRequesterGroupDesc runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label></td>
                                <td style="width:110px;"><asp:Label ID=inpRequesterGroupDesc runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label>
                                   </td>
                                <td style="width:80px"><asp:Label ID=lblRequesterDesc runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td dir=rtl style="width:135px;"> <asp:Label ID=inpRequesterDesc runat=server CssClass=MapFather>גורם מבקש</asp:Label></td>
                                <td class="style1" style="width:100px"><asp:Label ID=lblNohalDesc runat=server CssClass=MapFather>נוהל</asp:Label></td>
                                <td dir=rtl style="width:135px;" > <asp:Label ID=inpNohalDesc runat=server CssClass=MapFather>נוהל</asp:Label>
                                   
                                </td>
                                 <td style="width:70px"></td>
                                <td style="width:100px">
                                  
                                  </td>                             
                                <td style="width:100px">
                                    <asp:Label ID="lblClinicDesc" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label>
                                </td>
                                 <td dir=rtl style="width:190px" >
                                     <asp:Label ID="inpClinicDesc" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label>
                            
                                 </td>
                            </tr>
                              <tr align=right valign=middle>
                                <td >
                                    <asp:Label ID="lblDateTypeDesc" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                  </td>
                                <td >
                                    <asp:Label ID="inpDateTypeDesc" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                  </td>
                                  <td ><asp:Label ID=lblFromDateDesc runat=server CssClass=MapFather>מתאריך</asp:Label></td>
                                <td dir=rtl >
                                   <asp:Label ID=inpFromDateDesc runat=server CssClass=MapFather>מתאריך</asp:Label>
                                        </td>
                                 <td class="style1" ><asp:Label ID=lblToDateDesc runat=server CssClass=MapFather>עד תאריך</asp:Label></td>
                                <td dir=rtl >
                               <asp:Label ID=inpToDateDesc runat=server CssClass=MapFather>עד תאריך</asp:Label>
                                        </td>
                                <td ><asp:Label ID=lblStatusDesc runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                                <td dir=rtl style="padding-bottom:6px"><asp:Label ID=inpStatusDesc runat=server CssClass=MapFather>סטטוס</asp:Label></td>
                                <td ><asp:Label ID=lblStatusInnerDesc runat=server CssClass=MapFather>סטטוס פנימי</asp:Label></td>
                               
                                <td >
                                    <asp:Label ID=inpStatusInnerDesc runat=server CssClass=MapFather>סטטוס פנימי</asp:Label>
                                  </td>
                                 
                            </tr>
                              <tr align=right valign=middle>
                               
                                 <td >
                                                 <asp:Label ID="lblSortTypeDesc" runat="server" CssClass="MapFather"  style="display:none">מיון </asp:Label>
                                             </td>
                                <td dir=rtl >
                                   <asp:Label ID="inpSortTypeDesc" runat="server" CssClass="MapFather"  style="display:none">מיון </asp:Label>
                                </td>
                                 <td >
                                                 
                                             </td>
                                <td dir=rtl >
                                     
                                </td>
                                <td >&nbsp;</td>
                                <td dir=rtl  align=right>&nbsp;</td>
                                     
                             
                               <td align=left>
                               
                                </td>
                                 <td colspan=3 align=left>
                                     &nbsp;</td>
                               </tr>
                        </table>
                        </td>
                        </tr>
                        </table>
         
        </td>    
   
        </tr>
        
        <tr>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFather runat=server >לא נמצאו בקשות בתחום המבוקש</asp:Label></td>
        </tr>
        <tr>
            <td align=left>&nbsp;</td>
        </tr>
        <tr>
            <td align=center valign=top dir=ltr>
           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
                HorizontalAlign="Center" Width="100%"    >
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>
          
                            
                     
                    <asp:BoundField DataField="CreateDate" HeaderText="ת. הזנה"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                       <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=120px/>
                    </asp:BoundField >
                     <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" Visible=false >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                        <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק"    >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px  />
                    </asp:BoundField >
                   <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                        <asp:BoundField DataField="FULLTZNumber" HeaderText="ת.ז."  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=70px  />
                    </asp:BoundField >
                   
                     <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                      <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                     <asp:BoundField DataField="FullFatherRequirementNumber" HeaderText="דרישה אב"   >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px/>
                    </asp:BoundField >
                    
                  <asp:BoundField  HeaderText="תת דרישה"  DataField="RequirementNumber"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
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
