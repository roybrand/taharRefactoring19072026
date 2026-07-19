<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintPatientClinicsVisitsInfo.ascx.cs" Inherits="Controls_PrintPatientClinicsVisitsInfo" %>
 <table style="width:690px;" border=0 >
   
       <tr id=trNoRowsMesage runat=server>
            <td  valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו מרפאות בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td>
         <table >
            <tr>
                <td style="width:690px;" valign=top  align=right>
                  <asp:GridView ID="grdUnits" runat="server" AllowPaging="false" 
               AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  Width="690px"
                HorizontalAlign="Center" 
               DataKeyNames="UnitCode,Mosad,EnterDate" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                      <asp:BoundField DataField="EnterDate" HeaderText="ת. רישום" 
                        SortExpression=""  DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" />
                        <ItemStyle  HorizontalAlign="Center" Width=90px />
                    </asp:BoundField >
                <asp:BoundField DataField="UnitCode" HeaderText="קוד יחידה">
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                                     
                    <asp:BoundField DataField="UnitDesc" HeaderText="שם יחידה" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle  HorizontalAlign="Right" Width=230px />
                    </asp:BoundField >
                      <asp:BoundField DataField="MosadName" HeaderText="מחוז" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle  HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                   <asp:BoundField DataField="DoctorCode" HeaderText="קוד רופא" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                  <asp:BoundField DataField="DoctorName" HeaderText="שם רופא" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  />
                        <ItemStyle  HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
               
                </Columns>
             
            </asp:GridView>
            </td>
            <td valign=top align=left>
                  &nbsp;</td>
            </tr>
            </table>
        </td>
      </tr>
   
    </table>