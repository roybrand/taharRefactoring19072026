<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FDDiagnoses.aspx.cs" Inherits="Diagnoses" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>אבחנות מאושפזים</title>
    <link rel="stylesheet" href="../ControlsPics/StyleSheet.css" type="text/css" />
    <link rel="stylesheet" href="../App_Themes/MainSite/StyleSheet.css" type="text/css" />
<link href="../greybox/gb_styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server" >
    <div>
    <br />
    <table width="100%" align="center" class="tdpanelClass" >
    
     <tr>
       <td dir="rtl" align="center" class="tdpanelClass">
          <asp:Label ID="Label1"  runat=server  CssClass="Hospital" Text="אבחנות למטופל" >
          </asp:Label>
       
       </td>
     </tr> 
     <tr>
        <td dir="rtl" class="tdpanelClass">
             <div style="width:98%;height:300px;overflow-y:scroll;vertical-align:top"   id="divScroll">  
         <asp:GridView ID="gvAllDiag" runat="server"   
                AutoGenerateColumns="False" Horizontalalign="Center" 
                Font-Size="14px"  Width="95%" CssClass="MapFather" >
               <HeaderStyle CssClass="headergrid" Height="35px" VerticalAlign=Top />
                <Columns>
                
<%--                <asp:TemplateField HeaderText="שם משפחה" >
                    <ItemTemplate>
                      <asp:Label ID="lblLastName" runat="server" Text='<%# Eval("Last_Name")%>'    />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center"  Width="100px"  />
                    <HeaderStyle Width="100px" />
               </asp:TemplateField>
               
                <asp:TemplateField HeaderText="שם פרטי" >
                    <ItemTemplate>
                      <asp:Label ID="lblFirstName" runat="server" Text='<%# Eval("First_Name")%>'    />
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center"  Width="100px"  />
                    <HeaderStyle Width="100px" />
               </asp:TemplateField>
               --%>
                
                <asp:TemplateField HeaderText=" קוד אבחנות" HeaderStyle-HorizontalAlign=Center>
                  <ItemTemplate> 
                    <asp:Label ID="lblICD9" runat="server" CssClass="MapFather"  Text='<%# Eval("ICD9")%>'    />
                  </ItemTemplate>
                  <HeaderStyle ForeColor=White HorizontalAlign=Center/>
                  <ItemStyle HorizontalAlign="Center" CssClass="MapFather"/>
                </asp:TemplateField>
                
                 <asp:TemplateField HeaderText="  אבחנות" HeaderStyle-HorizontalAlign=Center>
                  <ItemTemplate> 
                    <asp:Label ID="lblDESCRIPTION" runat="server" CssClass="MapFather"  Text='<%# Eval("DESCRIPTION")%>'    />
                  </ItemTemplate>
                  <HeaderStyle ForeColor=White HorizontalAlign=Center/>
                  <ItemStyle HorizontalAlign="Center" CssClass="MapFather"/>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText=" סוג אבחנות" HeaderStyle-HorizontalAlign=Center>
                  <ItemTemplate> 
                    <asp:Label ID="lblType" runat="server" CssClass="MapFather"  Text='<%# Eval("type")%>'    />
                  </ItemTemplate>
                  <HeaderStyle ForeColor=White HorizontalAlign=Center/>
                  <ItemStyle HorizontalAlign="Center" CssClass="MapFather"/>
                </asp:TemplateField>
                
              
             </Columns> 
            <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
            <AlternatingRowStyle BackColor="#d1dbf3" />
             <RowStyle BackColor="White" ForeColor="#284775"  CssClass="tblDataRow" />
           </asp:GridView>
                 </div>
        </td>
      </tr>
        </table>
        <table width="100%">
      <tr>
        <td align="left">
            <asp:Button runat=server id=btnExit Text="יציאה" Width=120px CssClass=btnClassRed OnClientClick="ExitWin();" TabIndex="18" />
        </td>
      </tr>
    </table>
    </div>
      <asp:HiddenField ID="hdnAdmissionNo" runat="server" />
<script type="text/javascript" language=javascript>
        function ExitWin() {
            parent.parent.GB_hide();
    }
</script>
    </form>
</body>

</html>
