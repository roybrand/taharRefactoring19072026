<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequirementsManagment.aspx.cs" Inherits="MainSite_RequirementsManagment" Theme="MainSite" MasterPageFile="~/MainSite/MainSite.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="cntMain" ContentPlaceHolderID="mainForm" Runat="Server">
    <link href="../ControlsPics/StyleSheet.css" type="text/css" rel="stylesheet" />
    <script src="../JSFunctions/Requirements.js" language=javascript type="text/javascript"></script>
    <script src="../JSFunctions/GeneralFunctions.js" language=javascript type="text/javascript"></script>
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
         {}
         
    </style>
   

    <asp:UpdatePanel ID=pnlMainUpdate runat=server >
<ContentTemplate>
    <table style="width:100%;height:100%;" border=0>
        <tr>
            <td align=center valign=middle class="Hospital" colspan=5>
                <asp:Label ID=lblRequestsListHeader runat=server>דוח מעקב דרישות</asp:Label>
            </td>
        </tr>  
        <tr>
            <td align=center colspan=2>
            <table width=100% class=tdpanelClass>                
                <tr>
                    <td valign="top" height="100%" >                        
                        <table  cellpadding=1 cellspacing=1 onkeypress="ononkeypress_global();" border=0>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblMosad runat=server CssClass=MapFather>מוסד</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:ComboBox ID=inpMosad 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=120 AutoPostBack="True" Height="17px"
                                        TabIndex=1 onselectedindexchanged="inpMosad_SelectedIndexChanged" >
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblMinhelet runat=server CssClass=MapFather>מינהלת</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:ComboBox ID=inpMinhelet 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=120 AutoPostBack="True" Height="17px" 
                                        TabIndex=2 onselectedindexchanged="inpMinhelet_SelectedIndexChanged">
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblClinic" runat="server" CssClass="MapFather">יחידה/רופא</asp:Label>
                                </td>
                                 <td dir=rtl>
                                    <asp:TextBox ID=inpClinic runat=server CssClass=InputTextClass Width=140  
                                         TabIndex=3 ontextchanged="inpClinic_TextChanged" AutoPostBack="true">
                                    </asp:TextBox>
                                    <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/ClinicsAutoComplite.asmx" 
                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpClinic"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel" OnClientItemSelected="ClickButton">                                        
                                    </asp:AutoCompleteExtender>                                                                        
                                    <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />
                                     <asp:Button ID="btnCheckUnit" runat="server" style="display:none;"  OnClick="btnCheckUnit_Click" />
                                 </td>                                 
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID=lblRequesterGroup runat=server CssClass=MapFather>קב' גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:ComboBox ID=inpRequesterGroup 
                                        runat=server DropDownStyle=DropDownList AutoCompleteMode=Suggest 
                                        CssClass=CustomComboBoxStyle Width=120 AutoPostBack="True" Height="17px" 
                                        onselectedindexchanged="inpRequesterGroups_SelectedIndexChanged" TabIndex=4>
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td  >
                                    <asp:Label ID=lblRequester runat=server CssClass=MapFather>גורם מבקש</asp:Label>
                                </td>
                                <td dir=rtl>
                                    <asp:ComboBox ID=inpRequester runat=server 
                                        DropDownStyle=DropDownList AutoCompleteMode=Append TabIndex=5 
                                        CssClass=CustomComboBoxStyle Width=120 Height="17px" AutoPostBack="True" 
                                        onselectedindexchanged="inpRequester_SelectedIndexChanged" >
                                    </asp:ComboBox>
                                    
                                     <asp:Button ID="btnCheckRequester" runat="server" style="display:none;"  OnClick="btnCheckRequester_Click" />
                                    <!-- Requester Search -->                                                
                                    <asp:TextBox ID="inpRequesterSearch" runat="server" CssClass=InputTextClass Width=152px  
                                            TabIndex=5 AutoPostBack="true" OnTextChanged="inpRequesterSearch_TextChanged">
                                    </asp:TextBox>
                                    <asp:AutoCompleteExtender ID="inpRequesterSearchAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/RequestersAutoComplete.asmx" 
                                        ServiceMethod="GetRequestersSearch" TargetControlID="inpRequesterSearch"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                            CompletionListCssClass="completionListElement"  CompletionInterval="500"
                                        CompletionSetCount="10" CompletionListElementID="autocompleteDropDownPanelRequester" OnClientItemSelected="ClickButtonRequester" OnClientPopulated="onListPopulated">                                        
                                    </asp:AutoCompleteExtender>                                                                        
                                    <asp:Panel ID="autocompleteDropDownPanelRequester" runat="server" ScrollBars="Vertical" Height="300px" Width=400px BackColor=White />                               
                                </td>
                            </tr>
                              <tr>
                            <td dir=rtl >
                             <asp:Label ID=lblSugDeliveryRecieve runat=server CssClass="MapFather">כיצד התקבלה הבקשה</asp:Label>
                            </td>
      <td dir=rtl >
          <asp:ComboBox ID=inpSugDeliveryRecieve runat=server DropDownStyle=DropDownList AutoCompleteMode=Append CssClass=CustomComboBoxStyle Width=120 AutoPostBack="True" Height="17px"
             TabIndex=20></asp:ComboBox></td>     
                                   <%--onselectedindexchanged="inpSugDeliveryRecieve_SelectedIndexChanged"--%>
      <td></td>
      
  </tr>
                        </table>
                    </td>
                    <td valign="top" height="100%" >
                        <table width="100%" cellpadding="1" cellspacing="1">                      
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblTZNumber" runat="server" CssClass=MapFather>ת.ז</asp:Label>
                                </td>
                                <td> 
                                    <asp:TextBox ID="inpCheckNumber" runat="server" CssClass="InputTextClass" 
                                        Visible="false" AutoPostBack="True"></asp:TextBox>   
                                    <asp:TextBox ID="inpTZNumber" runat="server" CssClass=InputTextClass TabIndex=6 
                                        AutoPostBack="true" ontextchanged="inpTZNumber_TextChanged" Width="105px">
                                    </asp:TextBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblLastName" runat="server" CssClass=MapFather Width="60">שם משפחה</asp:Label>
                                </td>
                                <td>    
                                    <asp:TextBox ID="inpLastName" runat="server" CssClass=InputTextClass TabIndex=7 Width="105px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblFirstName" runat="server" CssClass=MapFather>שם פרטי</asp:Label>
                                </td>
                                <td>    
                                    <asp:TextBox ID="inpFirstName" runat="server" CssClass=InputTextClass TabIndex=8 Width="105px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td dir=rtl colspan="2"  align="right">
                                    <asp:Label ID="inpFileType" runat="server" Visible="false"></asp:Label>                                    
                                    <asp:Label ID="inpFileTypeDesc" runat="server" Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkRequirementFileTypes" runat="server" 
                                        CssClass="lnkNewsHead" onclick="lnkRequirementFileTypes_Click">סוג תיק </asp:LinkButton>                                    
                                    <asp:Label ID="inpFileTypeSelected" runat="server" CssClass="MapFather" Visible="false"></asp:Label>
                                </td>                                 
                            </tr>
                        </table>
                    </td>
          
                    <td valign="top" height="100%" >
                        <table width="90%" cellpadding="1" cellspacing="1">   
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblUrgency" runat="server" CssClass="MapFather">דחיפות</asp:Label>
                                </td>                                 
                                <td align="right">
                                    <asp:ComboBox ID="inpUrgency" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                         Width="110">                                        
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right" valign="middle">
                                <td>
                                    <asp:Label ID="lblDateType" runat="server" CssClass="MapFather" Width="50">סוג תאריך</asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="inpDateType" runat="server" 
                                         DropDownStyle="Simple" 
                                        TabIndex="0" Width="135" AutoPostBack="True" 
                                        onselectedindexchanged="inpDateType_SelectedIndexChanged">
                                        <asp:ListItem Value="1">תאריך הקלדת דרישה</asp:ListItem>
                                        <asp:ListItem Value="2">תאריך הגעה</asp:ListItem>
                                        <asp:ListItem Value="3">תאריך סטטוס פנימי של דרישה</asp:ListItem>
                                        <asp:ListItem Value="4">תאריך דרישת תשלום</asp:ListItem>
                                        <asp:ListItem Value="5">תאריך תשלום</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="MapFather">מתאריך</asp:Label>
                                </td>
                                <td dir="rtl">
                                    <asp:CalendarExtender ID="dateFromDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnFromDate" 
                                        PopupPosition="BottomLeft" TargetControlID="inpFromDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpFromDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="8" Width="65"></asp:TextBox>
                                    <asp:ImageButton ID="btnFromDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="9" />
                                </td>
                            </tr>
                            <tr align="right">
                                <td >
                                    <asp:Label ID="lblToDate" runat="server" CssClass="MapFather">עד תאריך</asp:Label>
                                </td>
                                <td dir="rtl" style="margin-right: 120px">
                                    <asp:CalendarExtender ID="dataToDate" runat="server" Format="dd/MM/yyyy" 
                                        OnClientShowing="showDate" PopupButtonID="btnToDate" PopupPosition="BottomLeft" 
                                        TargetControlID="inpToDate">
                                    </asp:CalendarExtender>
                                    <asp:TextBox ID="inpToDate" runat="server" CssClass="InputTextClass" 
                                        onchange="ValidateDate(this)" TabIndex="10" Width="65px" Height="22px"></asp:TextBox>
                                    <asp:ImageButton ID="btnToDate" runat="server" 
                                        ImageUrl="~/SitePics/Calendar.png" TabIndex="11" />
                                </td>
                            </tr>
                        </table>
                    </td>
            <td valign="top" height="100%" >
                        <table width="100%" cellpadding="1" cellspacing="1" border="0" >                        
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="MapFather" Width="60">סטטוס דרישה</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpStatus" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" onselectedindexchanged="inpStatus_SelectedIndexChanged" 
                                        TabIndex="7" Width="85">
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right">                                                                
                                <td dir=rtl colspan="2"  align="right">                                    
                                    <asp:Label ID="inpInnerStatus" runat="server" Visible="false"></asp:Label>                                    
                                    <asp:Label ID="inpInnerStatusDesc" runat="server" Visible="false"></asp:Label>
                                    <asp:LinkButton ID="lnkRequirementInnerStatuses" runat="server" 
                                        CssClass="lnkNewsHead" onclick="lnkRequirementInnerStatuses_Click">סטטוס פנימי </asp:LinkButton>                                   
                                    <asp:Label ID="inpInnerStatusSelected" runat="server" CssClass="MapFather" Visible="false"></asp:Label>
                                    
                                </td>
                            </tr>
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblRequirementNo" runat="server" CssClass=MapFather>מספר דרישה</asp:Label>
                                </td>
                                <td>    
                                    <asp:TextBox ID="inpRequirementNo" runat="server" CssClass=InputTextClass Width="105"></asp:TextBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblSugMirpaaMikumFileGroup" runat="server" CssClass="MapFather" Width="72">מערכת לתיעוד</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpSugMirpaaMikumFileGroup" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" 
                                        TabIndex="7" Width="85" 
                                        onselectedindexchanged="inpSugMirpaaMikumFileGroup_SelectedIndexChanged">
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr>
                               <td colspan="2" style="padding-top:12px;padding-left:30px" align="left" >
                                   <asp:Button ID="btnExcelExport" runat="server" CssClass="btnClassGreen"  
                                                    TabIndex="15" Text="יצוא דוח לאקסל" OnClick="btnExcelExport_Click" />
                               </td>

                            </tr>
                        </table>
                    </td>
            <td valign="top">
                        <table width="100%" cellpadding="1" cellspacing="1">
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblRequirementUpdateName" runat="server" CssClass="MapFather">שם מקליד</asp:Label>
                                </td>
                                <td dir="rtl" style="padding-bottom:6px">
                                    <asp:ComboBox ID="inpUpdateUserName" runat="server" AutoCompleteMode="Suggest" 
                                        AutoPostBack="True" CssClass="CustomComboBoxStyle" DropDownStyle="DropDownList" 
                                        Height="17px" 
                                        TabIndex="7" Width="95" 
                                        onselectedindexchanged="inpUpdateUserName_SelectedIndexChanged">
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    <asp:Label ID="lblViewType" runat="server" CssClass="MapFather">הצגת דוח</asp:Label>
                                </td>
                                <td dir="rtl">
                                    <asp:ComboBox ID="inpViewType" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                        TabIndex="0" Width="95">
                                        <asp:ListItem Value="1">מפורט</asp:ListItem>
                                        <asp:ListItem Value="2">סיכומי ליחידה</asp:ListItem>
                                        <asp:ListItem Value="3">סיכומי לגורם מבקש</asp:ListItem>
                                    </asp:ComboBox>
                                </td>
                            </tr>                            
                            <tr align="right">
                                <td>    
                                    <asp:Label ID="lblReceiptNo" runat="server" CssClass=MapFather Width="58">מספר קבלה</asp:Label>
                                </td>
                                <td>    
                                    <asp:TextBox ID="inpReceiptNo" runat="server" CssClass=InputTextClass Width="115px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr align="right">
                                <td>
                                    
                                    <asp:Label ID="lblViewComment" runat="server" CssClass="MapFather" style="display:none">הצג הערה</asp:Label>
                                </td>
                                <td align="right" dir="rtl" style="padding-bottom:6px;height:27px">
                                                                       
                                    <asp:ComboBox ID="inpViewComment" runat="server" AutoCompleteMode="Suggest" 
                                        CssClass="CustomComboBoxStyle" DropDownStyle="Simple" Height="17px" 
                                        TabIndex="0" Width="95" Visible="false">
                                        <asp:ListItem Value="0">ללא</asp:ListItem>
                                        <asp:ListItem Value="1">כללית</asp:ListItem>
                                        <asp:ListItem Value="2">ליחידה</asp:ListItem>
                                        <asp:ListItem Value="3">לגורם מבקש</asp:ListItem>
                                    </asp:ComboBox>
                                </td>
                            </tr>
                            <tr align="left">
                                <td colspan="2">
                                    <table>
                                        <tr>
                                            
                                            <td align="center">                                    
                                                <asp:Button ID="btnSearch" runat="server" CssClass="btnClassGreen" 
                                                    onclick="btnSearch_Click" TabIndex="15" Text="הצג דרישות" />
                                            </td>                                                               
                                            <td align="center">
                                                <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                                            onclick="btnClear_Click" TabIndex="16" Text="נקה תחום" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>                                  
                    </td>
                </tr>
            </table>
            </td>
        </tr>
    </table>
    <table width="90%">        
        <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center colspan=2>
                <asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו דרישות בתחום המבוקש</asp:Label>
            </td>
        </tr>        
        <tr>     
            <td align=left colspan=2  ><asp:HyperLink ID=lnkPrint runat=server 
                    NavigateUrl="javascript:OpenRequirementPrint()" Text="הפק דוח"><img src="../SitePics/printer.gif" style="border:none"/></asp:HyperLink>
                &nbsp
                <asp:HyperLink href="javascript:MakeExcel()" runat=server ID=lnkExcel><img runat="server" id="imgExcel" src="~/SitePics/excel.jpg" class="print_button" style="border-style:none" visible="false" /></asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td align=left valign=top colspan=2 dir=ltr style="width:100%">
             <asp:Button ID=btnPaging runat=server  style="display:none" OnClick="btnPaging_Click"/>
           <input type=hidden id=hidPageCode runat=server value=0 />
               <div dir="rtl">             
               <asp:GridView ID="grdResult" runat="server" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  
                HorizontalAlign="Right" Width="98%" 
                onpageindexchanging="grdResult_PageIndexChanging" 
                onsorting="grdResult_Sorting"  AllowPaging="True" OnRowDataBound="grdResult_RowDataBound" >
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>                    
                    <asp:TemplateField HeaderText="מספר דרישה" SortExpression="RequestID,RequirementID">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Left" Width=7% />
                        <ItemTemplate>           
                            <asp:HyperLink ID="lnkRequirement" runat="server" CssClass="lnkNewsHead" Text='<%# Bind("FullRequirementNumber") %>' onclick=""></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>

                       <asp:BoundField DataField="RequirementID" HeaderText="מזהה דרישה"  ReadOnly=true SortExpression="RequirementID">
    <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
       <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
   </asp:BoundField>
                                       
                    <asp:BoundField DataField="RequirementMosadName" HeaderText="מוסד"  ReadOnly=true SortExpression="RequirementMosadName">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField>

                    <asp:BoundField DataField="UnitDesc" HeaderText="יחידה" SortExpression="UnitDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" />
                    </asp:BoundField>                    

                    <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName"  SortExpression="RequesterName">
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                    </asp:BoundField>

                    <asp:TemplateField HeaderText="דחיפות" SortExpression="PaymentDesc">
                        <HeaderStyle ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                        <ItemTemplate>           
                            <asp:Label ID="lblPaymentDesc" runat="server" Text='<%# Bind("PaymentDesc") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:BoundField DataField="ClientRecievingDate" HeaderText="ת. הגעה"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="ClientRecievingDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >

                    <asp:BoundField DataField="FullTZNumber" HeaderText="ת.ז." SortExpression="TZNumber" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=7% />
                    </asp:BoundField >

                    <asp:BoundField  HeaderText="שם מטופל"  DataField="FullPaceintName" SortExpression="FullPaceintName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=7% />
                    </asp:BoundField >

                    <asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק"  SortExpression="FileTypeDesc"  >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=8% />
                    </asp:BoundField >
                     <asp:BoundField DataField="FileFromDate" HeaderText="מתאריך"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="FileFromDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >
                     <asp:BoundField DataField="FileToDate" HeaderText="עד תאריך"  ReadOnly=true DataFormatString="{0:dd/MM/yyyy}" SortExpression="FileToDate">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
                    </asp:BoundField >
                    <asp:BoundField DataField="SugMirpaaMikumFileGroupDesc" HeaderText="מערכת לתיעוד" SortExpression="SugMirpaaMikumFileGroup">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=5%  />
                    </asp:BoundField >

                    <asp:BoundField DataField="StatusDesc" HeaderText="סטטוס" SortExpression="StatusDesc">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=5%  />
                    </asp:BoundField >

                    <asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס פנימי"  SortExpression="InnerStatusDesc" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=5%/>
                    </asp:BoundField >

                    <asp:BoundField DataField="UpdateUserName" HeaderText="מקליד"  SortExpression="UpdateUserName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=White />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right"  Width=5%/>
                    </asp:BoundField >
                <asp:BoundField DataField="DeliveryTypeReceiveDesc" HeaderText="כיצד התקבלה הבקשה"  ReadOnly=true SortExpression="DeliveryTypeReceiveDesc">
 <HeaderStyle   HorizontalAlign="Center" ForeColor=White/>
    <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=7%/>
</asp:BoundField>
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <PagerSettings Visible="False" />
            </asp:GridView>                   
           </div> 
            
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="grdMerukaz" runat="server" 
                 AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px" 
                HorizontalAlign="Center" Width="300px" DataKeyNames="RowQty"
                onpageindexchanging="grdMerukaz_PageIndexChanging" 
                onsorting="grdResult_Sorting"  AllowPaging="True">
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                     <asp:BoundField  HeaderText="גורם מבקש"  DataField="RequesterName" >
                     <HeaderStyle   HorizontalAlign="Right" ForeColor=white />
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width=230px />
                    </asp:BoundField >
                    <asp:BoundField DataField="RowQty" HeaderText="מספר דרישות">
                     <HeaderStyle   HorizontalAlign="Center" ForeColor=white/>
                        <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width=70px  />
                    </asp:BoundField >                   
                </Columns>
               <PagerStyle CssClass="pager" HorizontalAlign="Center"  />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                <PagerSettings Visible="False" />
            </asp:GridView>
            </td>
        </tr>
         <tr>
            <td style="height:18px" align=left  dir=rtl colspan=2>
            <table width=980px cellpadding=0 cellspacing=0 dir=ltr border=0 id=tblPaging runat=server>
           <tr>
                <td style="width:200px" align=right class=MapFather><asp:Label ID=lblPagesText runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:160px" dir=rtl ></td>
                <td align=center style="width:200px" dir=rtl class=MapFather><asp:Label ID=lblResultMsg runat=server CssClass="subtitletext"></asp:Label></td>
                <td align=right style="width:400px" dir=rtl><asp:Literal ID=ltrPages runat=server ></asp:Literal></td>
            </tr>
            
            </table>
            </td>
        </tr>
    </table>
    <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px;display:none" onclick="this.style.display='none'">
        <div class="VEShadow" > </div>
            <div class=messageBoxInside>
                    <br />
                    <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
            </div>
        </div>                

       <asp:HyperLink ID="lnkModalRequirementFileTypes" runat="server" style="display:none"></asp:HyperLink>
        <asp:ModalPopupExtender ID="mpeRequirementFileTypes" runat="server"                   
                    BehaviorID="modelPopupExtenderRequirementFileTypes" 
                    TargetControlID="lnkModalRequirementFileTypes"
                    PopupControlID="popUpPanelRequirementFileTypes" 
                    CancelControlID="btnCancelRequirementFileTypes"
                    BackgroundCssClass="modalBackground">
        </asp:ModalPopupExtender>
        <asp:Panel ID="popUpPanelRequirementFileTypes" runat="server"  CssClass="PopUp" style="position:absolute;top:200px;left:550px;width:220px;height:415px;display:none">
        <asp:Button ID="btnCancelRequirementFileTypes" runat="server" style="display:none"/>
        
        <div class=messageBox id=divFileTypes style="position:relative;width:220px;height:395px;overflow-y:scroll" runat=server>                    
            <div class=messageBoxInside>
                <asp:GridView   id="grdFileTypes" 
                                runat="server" 
                                CssClass="MapFather" 
                                PageSize="6" 
                                DataKeyNames="FileType,FileTypeDesc,IsChecked"
							    Height="20px"  
                                HorizontalAlign="Center" 
                                AutoGenerateColumns="False" 
                                Width="200px">
                                                            
					<HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
					<Columns>                               								                                								
						<asp:TemplateField HeaderText="סמן">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkFileTypeExist" runat="server" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                                								
                                								
						<asp:BoundField DataField="FileTypeDesc" HeaderText="סוג תיק" 
                            >
							<HeaderStyle ForeColor="#FFFFFF" Width="80%"></HeaderStyle>
							<ItemStyle HorizontalAlign="Right"></ItemStyle>
						</asp:BoundField>
                                								
							                                                               								
					</Columns>
					<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
					<AlternatingRowStyle BackColor="#d1dbf3" />
				</asp:GridView>
            </div>
        </div>
        <div id="divFileTypesOK" style="position:relative;width:220px;display:inline" runat="server">
            <table width="100%" border="0" id="tblFileTypesButtons" name="tblFileTypesButtons" align="right">
                <tr class="MapFatherHeb">
                    <td>
                        <asp:button ID="btnFileTypesOK" runat="server" Text="אשר" Width="100px" CssClass="btnClassGreen"
                                            ToolTip="אשר" onclick="btnFileTypesOK_Click"   />                                                                                                        
                    </td>
                </tr>
            </table>                
        </div>
        </asp:Panel> 

        <!-- Inner Statuses Modal Popup Extender-->

        <asp:HyperLink ID="lnkModalRequirementInnerStatuses" runat="server" style="display:none"></asp:HyperLink>
        <asp:ModalPopupExtender ID="mpeRequirementInnerStatuses" runat="server"                   
                    BehaviorID="modelPopupExtenderRequirementInnerStatuses" 
                    TargetControlID="lnkModalRequirementInnerStatuses"
                    PopupControlID="popUpPanelRequirementInnerStatuses" 
                    CancelControlID="btnCancelRequirementInnerStatuses"
                    BackgroundCssClass="modalBackground">
        </asp:ModalPopupExtender>
        <asp:Panel ID="popUpPanelRequirementInnerStatuses" runat="server"  CssClass="PopUp" style="position:absolute;top:200px;left:550px;width:220px;height:415px;display:none">
        <asp:Button ID="btnCancelRequirementInnerStatuses" runat="server" style="display:none"/>
        <div class=messageBox id=divInnerStatuses  style="position:relative;width:220px;height:395px;overflow-y:scroll" runat=server>            
            <div class=messageBoxInside>
                <asp:GridView   id="grdInnerStatuses" 
                                runat="server" 
                                CssClass="MapFather" 
                                PageSize="6" 
                                DataKeyNames="InnerStatusCode,InnerStatusDesc,IsChecked"                                                                
							    Height="20px"  
                                HorizontalAlign="Center" 
                                AutoGenerateColumns="False" 
                                Width="200px">
                                                            
					<HeaderStyle HorizontalAlign="Right" Height="20px" CssClass="headergrid"></HeaderStyle>
					<Columns>                               								                                								
						<asp:TemplateField HeaderText="סמן">
                            <ItemTemplate>                                
                                <asp:CheckBox ID="chkInnerStatusExist" runat="server" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                                								
                                								
						<asp:BoundField DataField="InnerStatusDesc" HeaderText="סטטוס דרישה פנימי">
							<HeaderStyle ForeColor="#FFFFFF" Width="80%"></HeaderStyle>
							<ItemStyle HorizontalAlign="Right"></ItemStyle>
						</asp:BoundField>                                						                                                                     								                                                               								
					</Columns>
					<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
					<AlternatingRowStyle BackColor="#d1dbf3" />
				</asp:GridView>                            
            </div>                                                       
        </div>        
        <div id="divInnerStatusesOK" style="position:relative;width:220px" runat="server">
            <table width="100%" border="0" id="tblInnerStatusesButtons" name="tblInnerStatusesButtons" align="right">
                <tr class="MapFatherHeb">
                    <td>
                        <asp:button ID="btnInnerStatusesOK" runat="server" Text="אשר" Width="100px" CssClass="btnClassGreen"
                                            ToolTip="אשר" onclick="btnInnerStatusesOK_Click"   />                                                                                                        
                    </td>
                </tr>
            </table>                
        </div>
        </asp:Panel>  


        <div class=messageBoxTip id=divComment style="position:absolute;display:none;right:20%" >
          <div class="VEShadowTip" > </div>
                <div class=messageBoxInsideTip>
                   <asp:Label ID=lblCommentRow runat=server CssClass=MapFather ></asp:Label> 
                </div>
        </div> 

        <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
            <div class="VEShadow" style="width:100px;height:100px"> </div>
            <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
                <img src="../SitePics/indicator.gif" />
            </div>
        </div>
    <asp:Button ID=btnRefresh runat=server OnClick="btnRefresh_Click" style="display:none"/>
        <script>
            function ononkeypress_global() {

                var key1 = event.keyCode ? event.keyCode : event.which ? event.which : event.charCode;
                var messagebox = document.getElementById("<%=divMessage.ClientID %>");

                if (key1 == 13) {

                    if (messagebox.style.display == 'inline')
                        messagebox.style.display = 'none';
                    else {
                        var button = document.getElementById("<%=btnSearch.ClientID %>");
                        button.click();
                    }
                }
            }
  </script>
        <script language=javascript>
            function RefreshPage() {

                btnRefresh1 = document.getElementById("<%=btnRefresh.ClientID %>");
                btnRefresh1.click();
            }
            function SetPage(pageNumber) {
                var hidPage = document.getElementById("<%=hidPageCode.ClientID %>");
                hidPage.value = pageNumber;
                btnPage = document.getElementById("<%=btnPaging.ClientID %>");
                btnPage.click();
            }
            if (document.getElementById("<%=grdResult.ClientID %>") != null)
                FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
             else
                FreezeGridViewHeader('<%=grdMerukaz.ClientID %>', 'WrapperDiv');
            function FreezeGridViewHeader(gridID, wrapperDivCssClass) {
                var grid = document.getElementById(gridID);

                if (grid != null) {
                    grid.style.visibility = 'hidden';

                    var div = null;

                    if (grid.parentNode != null) {
                        //Find wrapper div output by GridView
                        div = grid.parentNode;
                        if (div.tagName == "DIV") {
                            div.className = wrapperDivCssClass;
                            div.style.overflow = "auto";
                        }
                    }
                    var tags = grid.getElementsByTagName('TBODY');
                    if (tags != null) {
                        var tbody = tags[0];
                        var trs = tbody.getElementsByTagName('TR');
                        var headerHeight = 8;
                        if (trs != null) {
                            headerHeight += trs[0].offsetHeight;
                            var headTR = tbody.removeChild(trs[0]);

                            var head = document.createElement('THEAD');
                            head.appendChild(headTR);
                            grid.insertBefore(head, grid.firstChild);
                        }
                        //Needed for Firefox
                        tbody.style.height =
                      (div.offsetHeight - headerHeight) + 'px';
                        tbody.style.overflowX = "hidden";
                        tbody.overflow = 'auto';
                        tbody.overflowX = 'hidden';
                    }
                    grid.style.visibility = 'visible';
                }
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();

            prm.add_endRequest(EndRequest);
            var CurrentTitle = "";
            function EndRequest(sender, args) {
                if (document.getElementById("<%=grdResult.ClientID %>") != null)
                    FreezeGridViewHeader('<%=grdResult.ClientID %>', 'WrapperDiv');
                else
                    FreezeGridViewHeader('<%=grdMerukaz.ClientID %>', 'WrapperDiv');

            }
            function ValidateDate(objdate) {
                var dateType = document.getElementById("<%=inpDateType.ClientID %>");                
                var date = document.getElementById(objdate.id);
                var box = document.getElementById("<%=divMessage.ClientID %>");
                var message = document.getElementById("<%=lblMessage.ClientID %>");
                Validate_DateType(dateType.options[dateType.selectedIndex].value, date, box, message);
            }

//            function viewFileTypes() {
//                var divR = document.getElementById("<%=divFileTypes.ClientID %>");
//                if (divR.style.display == 'none')
//                    divR.style.display = 'inline';
//                else
//                    divR.style.display = 'none';
//            }            

            function ViewComment(rowobj) {
                CurrentTitle = rowobj.title;
                if (rowobj.title > '') {

                    var div1 = document.getElementById("divComment");
                    var message = document.getElementById("<%=lblCommentRow.ClientID %>");
                    
                    rowobj.title = "";
                    message.innerHTML = CurrentTitle;
                    ev = window.event;
                    div1.style.top = ev.clientY;
                    div1.style.display = "inline";
                }
                
            }
            function HideDiv(rowobj) {
                var div1 = document.getElementById("divComment");
                var message = document.getElementById("<%=lblCommentRow.ClientID %>");
                message.innerHTML = "";
                div1.style.display = "none";
                rowobj.title = CurrentTitle;
            }
     </script>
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
                 // make it invisible
                 updateProgressDiv.style.display = 'none';
             }

             function ClickButton(source, eventArgs) {
                 var btn = document.getElementById("<%=btnCheckUnit.ClientID %>");
                 btn.click();
             }

             function ClickButtonRequester(source, eventArgs) {
                 var btn = document.getElementById("<%=btnCheckRequester.ClientID %>");
                 btn.click();
             }

             // for other panel width of extender 
             function onListPopulated() {

                 var completionList = $find("<%=inpRequesterSearchAutoCompleteExtender.ClientID%>").get_completionList();
                completionList.style.width = '600';
            }

             function MakeExcel()
             {
                
                 win = window.open("../ExcelReportsPages/RequirementsManageForExcel.aspx", "ExcelToPrint", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=0,left=0,width=30px,height=30px");
                 win.focus();
                
             }
   </script>
    <asp:Literal ID=ltrMenuScript runat=server></asp:Literal>
        </ContentTemplate>        

        </asp:UpdatePanel>


         <asp:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender" runat="server" TargetControlID=pnlMainUpdate BehaviorID="animation">
                                                 <Animations>
                                                        <OnUpdating>
                                                            <Parallel duration="0">
                                                                <%-- place the update progress div over the gridview control --%>
                                                                <ScriptAction Script="onUpdating();" />  
                                                                <%-- fade-out the GridView --%>
                                                                <FadeOut minimumOpacity=".5" />
                                                             </Parallel>
                                                        </OnUpdating>
                                                        <OnUpdated>
                                                            <Parallel duration="0">
                                                                <%-- fade back in the GridView --%>
                                                                <FadeIn minimumOpacity=".5" />
                                                                <%--find the update progress div and place it over the gridview control--%>
                                                                <ScriptAction Script="onUpdated();" /> 
                                                            </Parallel> 
                                                        </OnUpdated>
                                                    </Animations>

                                                </asp:UpdatePanelAnimationExtender>
        </asp:Content>
