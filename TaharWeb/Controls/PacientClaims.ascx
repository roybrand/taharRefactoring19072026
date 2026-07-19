<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PacientClaims.ascx.cs" Inherits="Controls_PacientClaims" %>
<br />
<center>
    <asp:Label runat="server" ID="lblMessage" CssClass="NewsHeadUrgen">אין היסטוריה סטטוסים להצגה</asp:Label>
</center>
<br />
<asp:GridView ID="grdResult" runat="server"
    AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather"
    HorizontalAlign="Center" PageSize="6" Width="410px" DataKeyNames="ClaimID">
    <HeaderStyle CssClass="headergrid" Height="25px" HorizontalAlign="Right" />
    <Columns>

        <asp:BoundField DataField="StatusDateTime" HeaderText="ת. סטטוס" 
            ReadOnly="true" DataFormatString="{0:HH:MM dd/MM/yyyy}">
            <HeaderStyle HorizontalAlign="Center" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="110px" />
        </asp:BoundField>

        <asp:BoundField DataField="ClaimStatusDesc" HeaderText="תאור סטטוס">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="170px" />
        </asp:BoundField>

        <asp:BoundField DataField="UserName" HeaderText="שם משתמש">
            <HeaderStyle HorizontalAlign="Right" ForeColor="White" />
            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="130px" />
        </asp:BoundField>

    </Columns>
    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
    <AlternatingRowStyle BackColor="#d1dbf3" />
</asp:GridView>

