<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintRequestThreatmentSteps.ascx.cs" Inherits="Controls_PrintRequestThreatmentSteps" %>
<table style="width:935px;" border=0>
    <tr>
                            <td colspan=7 style="height:10px;font-size:5px"></td>
                        </tr>
                        <tr>
                            <td colspan=7 align=right  class="HeaderPass" >שלבי טיפול</td>
                        </tr>
                        <tr>
                            <td colspan=7 style="height:5px;font-size:5px"></td>
                        </tr>
        
        <tr>
            <td  valign=middle align=right><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >אין בקשות נוספות</asp:Label></td>
        </tr>
        
        <tr>
            <td align=right valign=top dir=rtl>
           
               <asp:GridView ID="grdResult" runat="server"
                 AutoGenerateColumns="False" CssClass="MapFather" 
                  HorizontalAlign="Right" Width="935px" 
                DataKeyNames="RequirementID"  RowStyle-BorderStyle=Solid RowStyle-BorderColor=Black>
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
               
                 <asp:BoundField DataField="RequirementNumber" HeaderText="דרישה" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=80px  />
                    </asp:BoundField >
                   
                     <asp:BoundField DataField="StepDateTime" HeaderText="תאריך" 
                         DataFormatString="{0:dd/MM/yyyy hh:mm}">
                     <HeaderStyle   HorizontalAlign="Right"/>
                        <ItemStyle HorizontalAlign="Right" Width=100px />
                    </asp:BoundField >
                
                    <asp:BoundField DataField="UserFullName" HeaderText="שם משתמש" >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=70px />
                    </asp:BoundField >
                    
                    <asp:BoundField DataField="ActionDesc" HeaderText="פעולה" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle  HorizontalAlign="Right" Width=50px  />
                    </asp:BoundField >
                    
                     
                     <asp:BoundField DataField="RecieverNameManual" HeaderText="שם" 
                       >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=95px />
                    </asp:BoundField >
                
                    
                     <asp:BoundField DataField="SubjectDesc" HeaderText="נושא" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=120px />
                    </asp:BoundField >
                
                    
                    <asp:BoundField DataField="DeliveryDesc" HeaderText="אמצעי" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=50px  />
                    </asp:BoundField >
                    
                     <asp:BoundField DataField="Comments" HeaderText="הערות" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                <asp:BoundField DataField="isAutomaticDesc" HeaderText="סוג טיפול" 
                        >
                     <HeaderStyle   HorizontalAlign="Right" />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=60px />
                    </asp:BoundField >
                   
                </Columns>
             
            </asp:GridView>
            </td>
        </tr>
        </table>