<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintRequirementManage.aspx.cs" Inherits="MainSite_PrintRequirementManage" Theme="PrintSite"  EnableEventValidation = "false"%>


<%@ Register src="../Controls/PrintReportHeader.ascx" tagname="PrintReportHeader" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>דוח מעקב דרישות</title>
</head>
<body dir=rtl>
   <form id="form1" runat="server" >
         <asp:ScriptManager ID="ToolkitScriptManager1" runat="server" EnableScriptGlobalization="true" EnableScriptLocalization="true" ></asp:ScriptManager >
    <asp:UpdatePanel id=pnlMainUpdate runat=server>
    <ContentTemplate>
   <div id="DivMain" runat="server">
        <link href="../App_Themes/PrintSite/StyleSheet.css" type="text/css" rel="stylesheet" />
      <table style="width:100%;height:90%;" border=0>
      <tr>
    <td align=left valign=middle class="MapFather" dir=rtl>
    <uc1:PrintReportHeader ID="PrintReportHeader1" runat="server" />
    </td>
   </tr>
   <tr>
    <td align=center valign=middle class="HospitalBlack" >דוח מעקב דרישות</td>
   </tr>
   <tr>
    <td align=right>&nbsp;</td>
   </tr>
    <tr>
        <td align=center>
            <table width=100% id="tblParams" class=tdpanelClassGray>
                 <tr>
                    <td valign="top" height="100%" class="style2">                        
                        <table width=100% cellpadding=1 cellspacing=1 border=0  runat=server>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblMosad runat=server CssClass=MapFather>מוסד</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:Label ID=inpMosadDesc runat=server  CssClass=MapFather></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblMinhelet runat=server CssClass=MapFather>מינהלת</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:Label ID=inpMinheletDesc runat=server CssClass=MapFather></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblClinic" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label>
                                </td>
                                 <td dir=rtl>
                                    <asp:Label ID=inpClinicDesc runat=server CssClass="MapFather"></asp:Label>                                                                
                                 </td>                                 
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:Label ID=inpRequesterGroupDesc runat=server CssClass=MapFather></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td class="style1" >
                                    <asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:Label ID=inpRequesterDesc runat=server CssClass=MapFather></asp:Label>                                
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" height="100%" class="style2">
                        <table id="Table1" width=100% cellpadding=1 cellspacing=1 border=0  runat=server>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblTZNumber" runat="server" CssClass=MapFather>ת.ז</asp:Label>
                                </td>
                                <td>    
                                    <asp:Label ID="inpTZNumber" runat="server" CssClass=MapFather TabIndex=6></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblLastName" runat="server" CssClass=MapFather>שם משפחה</asp:Label>
                                </td>
                                <td>    
                                    <asp:Label ID="inpLastName" runat="server" CssClass=MapFather TabIndex=7></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblFirstName" runat="server" CssClass=MapFather>שם פרטי</asp:Label>
                                </td>
                                <td>    
                                    <asp:Label ID="inpFirstName" runat="server" CssClass=MapFather TabIndex=8></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td dir=rtl class="style1">
                                    <asp:Label ID="lblFileType" runat="server" CssClass="MapFather">סוג תיק</asp:Label>
                                </td>
                                <td dir=rtl class="style1">
                                    <asp:Label ID="inpFileTypeDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>                                
                            </tr>                            
                        </table>
                    </td>
                    <td valign="top" height="100%" class="style2">
                        <table id="Table2" width=100% cellpadding=1 cellspacing=1 border=0  runat=server>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblUrgency" runat="server" CssClass="MapFather">דחיפות</asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="inpUrgencyDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>
                            <tr align="right" valign="middle">
                                <td>
                                    <asp:Label ID="lblDateType" runat="server" CssClass="MapFather">סוג תאריך</asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="inpDateTypeDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                </td>
                                <td dir="rtl">                                    
                                    <asp:Label ID="inpFromDate" runat="server" CssClass="MapFather"></asp:Label>                                    
                                </td>
                            </tr>
                            <tr align="right">
                                <td class="style1">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                </td>
                                <td dir="rtl">                                    
                                    <asp:Label ID="inpToDate" runat="server" CssClass="MapFather"></asp:Label>                                    
                                </td>
                            </tr>                            
                        </table>
                    </td>

                    <td valign="top" height="100%" class="style2">
                        <table id="Table3" width=100% cellpadding=1 cellspacing=1 border=0  runat=server>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="MapFather">סטטוס דרישה</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:Label ID="inpStatusDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">                                
                                <td dir=rtl class="style1">                                    
                                    <asp:Label ID="lblStatusInner" runat="server" CssClass="MapFather">סטטוס דרישה פנימי</asp:Label>
                                </td>
                                <td dir=rtl class="style1">                                    
                                    <asp:Label ID="inpStatusInnerDesc" runat="server" CssClass="MapFather" TextMode="Multiline" Wrap="true"></asp:Label>                                  
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblRequirementNo" runat="server" CssClass=MapFather>מספר דרישה</asp:Label>
                                </td>
                                <td>    
                                    <asp:Label ID="inpRequirementNo" runat="server" CssClass=InputTextClass></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblSugMirpaaMikumFileGroup" runat="server" CssClass="MapFather">מערכת לתיעוד</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:Label ID="inpSugMirpaaMikumFileGroupDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>                            
                        </table>
                    </td>
                    <td valign="top">
                        <table id="Table4" width=100% cellpadding=1 cellspacing=1 border=0 runat=server>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblUpdateUserName" runat="server" CssClass="MapFather">שם מקליד</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:Label ID="inpUpdateUserNameDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblViewType" runat="server" CssClass="MapFather">הצגת דוח</asp:Label>
                                </td>
                                <td dir="rtl">
                                    <asp:Label ID="inpViewTypeDesc" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
                            </tr>                            
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblReceiptNo" runat="server" CssClass=MapFather>מספר קבלה</asp:Label>
                                </td>
                                <td>    
                                    <asp:Label ID="inpReceiptNo" runat="server" CssClass=InputTextClass></asp:Label>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblViewComment" runat="server" CssClass="MapFather">הצג הערה</asp:Label>
                                </td>
                                <td align="right" dir="rtl" style="padding-bottom:6px">
                                    <asp:Label ID="inpViewComment" runat="server" CssClass="MapFather"></asp:Label>
                                </td>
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
            <td align=center valign=top dir=rtl>
           
                 <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
                HorizontalAlign="Center" Width="97%" EnableViewState="False"    >
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>                    
                    <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                    </asp:BoundField>

                     <asp:BoundField DataField="RequirementID" HeaderText="מזהה דרישה">
                      <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                      </asp:BoundField>

                    <asp:BoundField DataField="RequirementMosadName" HeaderText="מוסד">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8%/>
                    </asp:BoundField>

                    <asp:BoundField DataField="UnitDesc" HeaderText="יחידה">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField>

                    <asp:BoundField  HeaderText="קבוצת גורם מבקש"  DataField="GroupDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField>

                    <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField>

                    <asp:BoundField  HeaderText="דחיפות"  DataField="PaymentDesc">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                    </asp:BoundField>

                    <asp:BoundField DataField="ClientRecievingDate" HeaderText="ת. הגעה" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >

                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז.">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=7% />
                    </asp:BoundField >

                    <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField >

                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                    </asp:BoundField >

                     <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >


                     <asp:BoundField DataField="FileToDate" HeaderText="עד תאריך" DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >



                    <asp:BoundField DataField="SugMirpaaMikumFileGroupDesc" HeaderText="מערכת לתיעוד" Visible=false>
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7%  />
                    </asp:BoundField >

                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" Visible=false>
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7%  />
                    </asp:BoundField >

                    <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=7%/>
                    </asp:BoundField >

                    <asp:BoundField DataField="UpdateUserName" HeaderText="מקליד">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  />
                    </asp:BoundField >
                     <asp:BoundField DataField="DeliveryTypeReceiveDesc" HeaderText="כיצד התקבלה הבקשה" >
                    <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                         <ItemStyle CssClass="MapFather" HorizontalAlign="Right"/>
                    </asp:BoundField>
                </Columns>
              
            </asp:GridView>
               <asp:GridView ID="grdMerukaz" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
                 Height="20px" BorderStyle=Solid BorderColor=Black GridLines=Both
                HorizontalAlign="Center" Width="300px"   DataKeyNames="RowQty" EnableViewState="False" >
              
                <HeaderStyle CssClass="headergridgray" Height="35px" HorizontalAlign="Right" />
                <Columns>
          
          
                        <asp:BoundField DataField="RowQty" HeaderText="מספר דרישות"  >
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=Black/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center"  Width=70px  />
                    </asp:BoundField >
                   
                     <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=Black />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=230px />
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
           <asp:Button runat="server" Text="Button" style="display:none"  
            id=btnBuidPDF onclick="btnBuidPDF_Click"  />
    </ContentTemplate>
     <Triggers>
    <asp:PostBackTrigger ControlID="btnBuildExcel" />
           <asp:PostBackTrigger ControlID="btnBuidPDF" />
</Triggers>
    </asp:UpdatePanel>
     <script>
         printFull();
         function MakeExcel() {

             win = window.open("../ExcelReportsPages/ExcelRequirementsManage.aspx", "ExcelPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
             win.focus();

         }
         function MakePDF() {
             var but = document.getElementById("<%=btnBuidPDF.ClientID %>");
               but.click();
           }
        ///* function MakeExcel() {
           //  var but = document.getElementById("btnBuildExcel.ClientID");
           //  but.click();
        // } */

     </script>
   
    </form>
</body>
</html>
