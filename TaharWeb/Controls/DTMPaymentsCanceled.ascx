<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DTMPaymentsCanceled.ascx.cs" Inherits="Controls_DTMPaymentsCanceled" %>
<table width=830px style="background:white">
<tr>
    <td align=center><asp:Label ID="lblSearchResult" runat="server" CssClass="MapFatherBlue"></asp:Label></td>
</tr>
<tr>
    <td align=center style="height:400px" valign=top dir=ltr> 
       <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" 
               Width="800px" PageSize=10
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting" 
            DataKeyNames="RequirementID,DeleteReasonDesc"  AllowPaging="true" 
            >
                <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                 <asp:BoundField DataField="UserFullName" HeaderText="שם משתמש" 
                        SortExpression="UserFullName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                    <asp:BoundField DataField="CancelDate" HeaderText="ת. ביצוע" 
                        SortExpression="CancelDate" ReadOnly=true DataFormatString="{0:dd/MM/yyyy}">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=80px/>
                    </asp:BoundField >
                   <asp:BoundField DataField="RemainToPay" HeaderText="עלות סופית" 
                        SortExpression="RemainToPay" ReadOnly=true >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField >
                  <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                        SortExpression="FileTypeDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                         <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" 
                        SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=140px />
                    </asp:BoundField >
                               
                         <asp:BoundField DataField="FullPaceintName" HeaderText="שם מטופל" 
                        SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=100px  />
                    </asp:BoundField >
                    
                    
                 <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." 
                        SortExpression="FullTZNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >

                    <asp:BoundField DataField="CancelStatus" HeaderText="מצב" 
                        SortExpression="CancelStatus" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=40px  />
                    </asp:BoundField >
                    <asp:BoundField DataField="FullRequirementNumber" HeaderText="דרישה" 
                        SortExpression="FullRequirementNumber" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=80px />
                    </asp:BoundField >
                 
                    <asp:BoundField DataField="MosadName" HeaderText="מחוז" 
                        SortExpression="MosadName" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=90px />
                    </asp:BoundField >
                   

                </Columns>
             
                <AlternatingRowStyle BackColor="#d1dbf3" />
                
            </asp:GridView>
    </td>
   </tr>
    <tr>
<td align=center>
       
          <input type=button value="יציאה" onclick="javascript:CloseCanceledWin()" Class=btnClassRed style="Width:90px" />
   
       
    </td>
    
</tr>
</tr>
</table>