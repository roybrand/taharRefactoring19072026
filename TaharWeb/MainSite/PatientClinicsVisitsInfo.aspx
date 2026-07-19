<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PatientClinicsVisitsInfo.aspx.cs" Inherits="MainSite_PatientClinicsVisitsInfo" Theme="MainSite"%>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../JSFunctions/Requests.js" type="text/javascript"></script>
         <script src="../JSFunctions/GeneralFunctions.js" type="text/javascript"></script>
</head>
<body dir=rtl style="margin:0px">
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" >
             </asp:ToolkitScriptManager >
       <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
  <table style="width:680px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>רשימת מרפאות אם של המבוטח</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=660px >
                <tr>
                    <td class=tdpanelClass align=center>
                        <table width=660px cellpadding=1 cellspacing=1 >
                                                                
                               <tr>
                                   <td style="width:30px">
                                       <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:90px" align=right>
                                       <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:30px">
                                       <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:150px" align=right>
                                       <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                  
                               </tr>
                       
                        </table>
                    </td>
                </tr>
            </table>
        </td>
      </tr>
       <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult 
                    CssClass=MapFatherBlue runat=server Font-Bold="True" ForeColor="Red" >לא נמצאו מרפאות בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td>
         <table width=100%>
            <tr>
                <td style="width:660px;height:400px" valign=top id=tdResult runat=server>
                  <asp:GridView ID="grdUnits" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  Width="660px"
                HorizontalAlign="Center" PageSize="15"
                onpageindexchanging="grdResult_PageIndexChanging" DataKeyNames="UnitCode,Mosad,EnterDate"  >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                      <asp:BoundField DataField="EnterDate" HeaderText="ת. רישום" 
                        SortExpression=""  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=90px />
                    </asp:BoundField >
                <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                                     
                    <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=250px />
                    </asp:BoundField >
                      <asp:BoundField DataField="MosadName" HeaderText="מחוז" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                     <asp:BoundField DataField="DoctorCode" HeaderText="קוד רופא" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                  <asp:BoundField DataField="DoctorName" HeaderText="שם רופא" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=130px />
                    </asp:BoundField >
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />

            </asp:GridView>
            </td>
            <td valign=top align=left>
                  &nbsp;</td>
            </tr>
            </table>
        </td>
      </tr>
       <tr>
        <td align=center>
            <table width=660px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=660px cellpadding=1 cellspacing=1  >
                                                                
                               <tr>
                                 
                                   <td  align=left><asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
                            CssClass=btnClassRed 
                            
                                            OnClientClick="if(parent.parent!=null) parent.parent.GB_hide(); " 
                                             />
                           </td>
                               </tr>
                       
                        </table>
                    </td>
                </tr>
            </table>
        </td>
      </tr>
    </table>
    
    <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
    </div>

  
            <script>
                function onUpdating() {
                    // get the update progress div
                    var updateProgressDiv = $get('updateProgressDiv');
                    // make it visible
                    updateProgressDiv.style.display = 'inline';

                }

                function onUpdated() {
                    // get the update progress div
                    var updateProgressDiv = $get('updateProgressDiv');
                    updateProgressDiv.style.display = 'none';
                }

            </script>
    </ContentTemplate>
    </asp:UpdatePanel> 
 
      
   
    </form>
</body>
</html>
