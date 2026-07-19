<%@ Page  Language="C#"  AutoEventWireup="true" CodeFile="ServicesList.aspx.cs" MasterPageFile="~/MainSite/MainSite.master"   Inherits="MainSite_LogServices" Theme="MainSite"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="CntMainServices" ContentPlaceHolderID="mainForm" Runat="Server">
       <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language="javascript" type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language="javascript" type="text/javascript"></script>
     <style type="text/css">
        .WrapperDiv
         {
            width:100%;height:400px;border: 1px solid #0066CC;
            overflow-y:scroll;
         }        
        .WrapperDiv TH {
            position:relative;
        }
        .WrapperDiv TR 
        {
	        /* Needed for IE */
            height:0px;
        } 
         
         .InputTextClass
         {
             width:98%;
         }
         .CustomComboBoxStyle
         .CustomComboBoxStyle table
         .CustomComboBoxStyle .ajax__combobox_textboxcontainer
         .CustomComboBoxStyle input[type=text] {
             width:100%;
             background-color:yellow;
         }
          .CustomComboBoxStyle.ajax__combobox_itemlist{
             width:17%;
             color:forestgreen;
         }
          .btnUpdateGreen{
              background-color:green;
              color:white;
          }
          .btnCancelRed{
              background-color:orangered;
               color:white;
          }
          
  

          
   
    </style>
      
    <div class="Hospital" style="width:98%;height:100%;text-align:center;align-items:center">
        <asp:Label ID="lblRequestsListHeader" runat="server">רשימת שירותי אינטגרציה</asp:Label>
        
    <div>
        
         <table class="tdpanelClass" style="width:90%;height:100%;"   cellpadding="1" cellspacing="1" onkeypress="ononkeypress_global();" border="0">
            <tr align="right">
                                <td style="width:5%;text-align:left">    
                                    <asp:Label ID="lblSearchService" runat="server" CssClass="MapFather" Width="58">שירות</asp:Label>
                                </td>
                                <td style="width:20%;text-align:right">    
                                    <asp:TextBox ID="txtSearchService" runat="server" CssClass="InputTextClass" ></asp:TextBox>
                                </td>
                 <td style="width:5%;text-align:left">    
                                    <asp:Label ID="lblSearchHebService" runat="server" CssClass="MapFather" Width="58">שם עברי</asp:Label>
                                </td>
                                 <td style="width:20%;text-align:right;"> 
                                     <asp:ComboBox ID="cmbSearchHebService" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle"  Height="17px" AutoPostBack="False"  
                                         DropDownStyle="Simple"  TabIndex="0" Width="295" 
                                          onselectedindexchanged="cmbSearchHebService_SelectedIndexChanged">
                                        <%--<asp:ListItem Value="1">מפורט</asp:ListItem>
                                        <asp:ListItem Value="2">סיכומי ליחידה</asp:ListItem>
                                        <asp:ListItem Value="3">סיכומי לגורם מבקש</asp:ListItem>--%>
                                    </asp:ComboBox>

                                     <%-- <asp:ComboBox ID="inpUpdateUserName" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" 
                                        TabIndex="7" Width="95" 
                                        onselectedindexchanged="inpUpdateUserName_SelectedIndexChanged">--%>
                                </td>
                </tr>
             <tr>
                   <td style="width:7%;text-align:left"> 
                                    <asp:Label ID="lblSearchMessage" runat="server" CssClass="MapFather">הודעה למשתמש</asp:Label>
                                </td>
                                 <td style="width:18%;text-align:right" dir="rtl">
                                     <%-- <asp:ComboBox ID="inpRequesterGroup"
                                        runat="serve" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="120" AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" TabIndex="4">
                                    </asp:ComboBox>--%>
                                     <asp:TextBox ID="txtSearchMessage" runat="server" CssClass="InputTextClass" ></asp:TextBox>

                                 </td>


                                   <td style="width:7%;text-align:left"> 
                                    <asp:Label ID="lblSearcFreeText" runat="server" CssClass="MapFather">טקסט חופשי</asp:Label>
                                </td>
                                 <td style="width:18%;text-align:right" dir="rtl">
                                     <%-- <asp:ComboBox ID="inpRequesterGroup"
                                        runat="serve" DropDownStyle="DropDownList" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" Width="120" AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" TabIndex="4">
                                    </asp:ComboBox>--%>
                                     <asp:TextBox ID="txtSearcFreeText" runat="server" CssClass="InputTextClass" ></asp:TextBox>

                                   
                                   
                                </td>
                            </tr>
              <tr style="height:18px;"><td colspan="4"></td></tr>
             <tr>
                  <td colspan="2"></td>
                  <td colspan="2" style="width:50%;text-align:center;padding-left:5%" dir="rtl">
                                     <asp:Button ID="btnSearch" runat="server" Text="הצג שירותים" 
                                         CssClass="btnClassGreen" Width="120px" onclick="btnSearch_Click"/>
                                 
                               
                                <asp:Button ID="btnClear" runat="server" Text="נקה תחום" CssClass="btnClassGreen" 
                                        onclick="btnClear_Click" />
                                </td>
             </tr>
            
             </table>
              <div class="messageBox" id="divMessage" runat="server" style="display:none;position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" style="display:none"> </div>
                <div class="messageBoxInside" style="display:none">
                     <br />
                     <asp:Label ID="lblMessage" runat="server" CssClass="NewsHeadUrgen" >הודעה</asp:Label> 
                </div>
        </div> 
         <script type="text/javascript">
             function ononkeypress_global() {

                 var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                 var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                 if (key1 == 13) {
                         var button = document.getElementById("<%=btnSearch.ClientID %>");
                         button.click();
                     }
                 
             }
         </script>
        <table style="width:90%;height:100%;"  border="0">
            <tr style="height:18px;"><td colspan="4"></td></tr>
            <tr ><td colspan="4">
 <div id="scrolledGridView">
        <asp:GridView ID="GridResult" runat="server" AutoGenerateColumns="False" CellPadding="6" OnRowCancelingEdit="GridView1_RowCancelingEdit"   
  
OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating"
            CssClass="MapFather" 
                 Height="20px"  
                HorizontalAlign="Right" Width="100%" >  
            <Columns>  
                <asp:TemplateField> 
                    <HeaderStyle CssClass="pinned colFirst"  HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="pinned colFirst MapFather" HorizontalAlign="Center" Width="10%" />
                    <ItemTemplate>  
                        <asp:Button ID="btn_Edit" runat="server" Text="ערוך"  CssClass="btnClassGreen" CommandName="Edit" />  
                    </ItemTemplate>  
                    <EditItemTemplate>  
                        <asp:Button ID="btn_Update" runat="server" Text="עדכן"  CssClass="btnUpdateGreen" CommandName="Update"/>  
                        <asp:Button ID="btn_Cancel" runat="server" Text="בטל"  CssClass="btnCancelRed" CommandName="Cancel"/>  
                    </EditItemTemplate>  
                </asp:TemplateField>  
                <asp:TemplateField HeaderText="Id" Visible="false">  
                    <ItemTemplate>  
                        <asp:Label ID="lbl_Id" runat="server" Text='<%#Eval("RowID") %>'></asp:Label>  
                    </ItemTemplate>  
                </asp:TemplateField>
                    <asp:TemplateField HeaderText="שם עברי">
                     <HeaderStyle CssClass="pinned colSecond"   HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="pinned colSecond MapFather"  HorizontalAlign="Right" Width="40%"  />
                    <ItemTemplate>  
                        <asp:Label ID="lbl_HebService" runat="server" width="98%" Text='<%#Eval("HebService") %>'></asp:Label>  
                    </ItemTemplate>  
                  <%--  <EditItemTemplate>  
                        <asp:TextBox ID="txt_HebService" runat="server" width="98%" Text='<%#Eval("HebService") %>'></asp:TextBox>  
                    </EditItemTemplate>  --%>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="שירות">
                     <HeaderStyle CssClass="scrolled"  HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="scrolled MapFather" HorizontalAlign="Left" Width="20%"/>
                    <ItemTemplate>  
                        <asp:Label ID="lbl_Service" runat="server" Text='<%#Eval("Service") %>'  style="word-break:break-all"></asp:Label>  
                    </ItemTemplate>  
                   <%-- <EditItemTemplate>  
                        <asp:TextBox ID="txt_Service" style="text-align:left" runat="server" width="98%" Text='<%#Eval("Service") %>'></asp:TextBox>  
                    </EditItemTemplate>  --%>
                </asp:TemplateField>  
            
                 <asp:TemplateField HeaderText="שגיאה למשתמש"> 
                      <HeaderStyle CssClass="scrolled"  HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="scrolled MapFather" HorizontalAlign="Right" Width="30%"/>
                    <ItemTemplate>  
                        <asp:Label ID="lbl_Description" runat="server" Text='<%#Eval("ErrorDesc") %>'></asp:Label>  
                    </ItemTemplate>  
                  <%--  <EditItemTemplate>  
                        <asp:TextBox ID="txt_Description" runat="server" width="98%" Text='<%#Eval("ErrorDesc") %>'></asp:TextBox>  
                    </EditItemTemplate> --%> 
                </asp:TemplateField> 

                 <asp:TemplateField HeaderText="הודעה למשתמש">
                      <HeaderStyle  CssClass="scrolled" HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="scrolled MapFather" HorizontalAlign="Right" Width="30%"/>
                    <ItemTemplate>  
                        <asp:Label ID="lbl_UserMessage" runat="server"  Text='<%#Eval("UserMessage") %>'></asp:Label>  
                    </ItemTemplate>  
                    <EditItemTemplate>  
                        <asp:TextBox ID="txt_UserMessage" runat="server" width="98%" Text='<%#Eval("UserMessage") %>'></asp:TextBox>  
                    </EditItemTemplate>  
                </asp:TemplateField>

                  <asp:TemplateField HeaderText="עודכן על ידי" Visible="true">  
                     <HeaderStyle CssClass="scrolled"  HorizontalAlign="Center" ForeColor="White"/>
                        <ItemStyle CssClass="scrolled MapFather" HorizontalAlign="Right" Width="5%"/>
                      <ItemTemplate>  
                        <asp:Label ID="lbl_UpdateUser" runat="server" Text='<%#Eval("UpdateUser") %>'></asp:Label>  
                    </ItemTemplate>  
                </asp:TemplateField>
            </Columns>  
            <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Center" />
           <%-- <RowStyle BackColor="#e7ceb6"/>--%>
             <AlternatingRowStyle BackColor="#d1dbf3" />
        </asp:GridView> 
     </div>
            </td></tr>
        </table>
     
    </div>  

    </div>
 
</asp:Content>

