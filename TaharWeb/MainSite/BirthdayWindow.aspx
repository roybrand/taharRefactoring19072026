<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BirthdayWindow.aspx.cs" Inherits="MainSite_BirthdayWindow" Theme="MainSite" %>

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
  <table style="width:620px;height:100%;" border=0 >
   <tr>
    <td align=center valign=middle class="Hospital"><asp:Label ID=lblRequestsListHeader runat=server>יצרת מכתבי לידה</asp:Label></td>
   </tr>
  
    <tr>
        <td align=center>
            <table width=750px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=730px cellpadding=1 cellspacing=1  >
                                <tr>
                                   <td style="width:70px" align=right>
                                       <asp:Label ID="lblRequesterType" runat="server" CssClass="MapFather">סוג מבקש</asp:Label>
                                   </td>
                                   <td dir="rtl"  align=right>
                                      <asp:DropDownList id=sltrequesterType runat=server AutoPostBack="True" 
                                           onselectedindexchanged="sltrequesterType_SelectedIndexChanged">
                                           <asp:ListItem Value=0 Selected=True Text="בחר סוג"></asp:ListItem>
                                      <asp:ListItem Value=1  Text="אם מבקשת"></asp:ListItem>
                                       <asp:ListItem Value=2  Text="ילד מבקש"></asp:ListItem>
                                      </asp:DropDownList>
                                   </td>
                                   <td colspan=5>
                                       </td>
                            </tr>                                 
                               <tr>
                                   <td style="width:70px" align=right>
                                       <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז. מבקש</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:110px" align=right><asp:Label ID="inpTZCheckNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                       <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:70px" align=right>
                                       <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם מבקש</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:160px" align=right>
                                       <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td> </td>
                                    <td> </td>
                                     <td> </td>
                            </tr>
                            <tr>
                                  <td  align=right>
                                       <asp:Label ID="lblMotherTZ" runat="server" CssClass="MapFather">ת.ז. אם</asp:Label>
                                   </td>
                                   <td dir="rtl"  align=right><asp:TextBox ID=inpMotherCheckNumber runat=server Width="11%" 
                                                    CssClass=InputTextClass ReadOnly=true></asp:TextBox>
                                       <asp:TextBox ID=inpMotherTZ runat=server CssClass=InputTextClass Width="75%" 
                                           TabIndex=1 MaxLength=10 AutoPostBack="True" 
                                           ontextchanged="inpMotherTZ_TextChanged"></asp:TextBox>
                                   </td>
                                   <td  align=right >
                                       <asp:Label ID="lblMotherName" runat="server" CssClass="MapFather">שם אם</asp:Label>
                                   </td>
                                   <td dir="rtl"  align=right>
                                       <asp:TextBox ID="inpMotherName" runat="server" CssClass="InputTextClass"  Width="95%"  ReadOnly=true></asp:TextBox>
                                   </td>
                                   <td dir="ltr"  align=right colspan=2>
                                       <asp:CheckBox ID="chkNoMotherTZ" runat="server" Text="אין ת.ז אמא" CssClass="MapFatherRed" />
                                   </td>
                                     <td  align=left >
                                       
                                         <asp:Button ID="btnClear" runat="server" CssClass="btnClassGreen" 
                                             onclick="btnClear_Click" Text="נקה שדות" Width="100" />
                                       
                                   </td>
                                  
                                
                               </tr>
                            <tr>
                                  <td  align=right>
                                       <asp:Label ID="lblTZChild" runat="server" CssClass="MapFather">ת.ז. ילד</asp:Label>
                                   </td>
                                   <td dir="rtl"  align=right><asp:TextBox ID=inpCheckNumber runat=server Width="11%" 
                                                    CssClass=InputTextClass ReadOnly=true></asp:TextBox>
                                       <asp:TextBox ID=inpTZChild runat=server CssClass=InputTextClass Width="75%" 
                                           TabIndex=1 MaxLength=10 AutoPostBack="True" 
                                           ontextchanged="inpTZChild_TextChanged"></asp:TextBox>
                                   </td>
                                   <td  align=right >
                                       <asp:Label ID="lblChildName" runat="server" CssClass="MapFather">שם ילד</asp:Label>
                                   </td>
                                   <td dir="rtl"  align=right>
                                       <asp:TextBox ID="inpChildName" runat="server" CssClass="InputTextClass"  Width="95%"  ReadOnly=true></asp:TextBox>
                                   </td>
                                     <td  align=right style="width:70px">
                                       <asp:Label ID="lblMotherNameDemo" runat="server" CssClass="MapFather" >שם האם</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:130px" align=right >
                                       <asp:TextBox ID="inpMotherNameDemo" runat="server" CssClass="InputTextClass" ReadOnly=true Width="95%"></asp:TextBox>
                                   </td>
                                   <td align=left >
                                       <asp:Button ID="btnAdd" runat="server" CssClass="btnClassGreen" 
                                            Text="הוסף לרשימה" Width="100" onclick="btnAdd_Click" />
                                   </td>
                                  
                                
                               </tr>
                       
                        </table>
                    </td>
                </tr>
            </table>
        </td>
      </tr>
       <tr id=trNoRowsMesage runat=server>
            <td style="height:30px" valign=middle align=center><asp:Label ID=lblSearchResult CssClass=MapFatherBlue runat=server >לא נמצאו טיפולים בתחום המבוקש</asp:Label></td>
        </tr>
      <tr>
        <td align=center>
         <table width=100%>
            <tr>
                <td style="height:300px" valign=top id=tdResult runat=server align=center>
                  <asp:GridView ID="grdChild" runat="server" AllowPaging="True" 
                AllowSorting="True" AutoGenerateColumns="False" CssClass="MapFather" 
                 Height="20px"  Width="550px"
                HorizontalAlign="Center" PageSize="15"
                onpageindexchanging="grdChild_PageIndexChanging" DataKeyNames="TZNUmber" 
                        onrowdeleting="grdChild_RowDeleting"> 
                   
                <HeaderStyle CssClass="headergrid" Height="35px" HorizontalAlign="Right" />
                <Columns>
                  
                <asp:BoundField DataField="TZNUmber" HeaderText="ת.ז.">
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=110px />
                    </asp:BoundField >
                                     
                    <asp:BoundField DataField="ChildFullName" HeaderText="שם הילד" 
                        SortExpression="" >
                     <HeaderStyle   HorizontalAlign="Right"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Right" Width=200px />
                    </asp:BoundField >
                      <asp:BoundField DataField="BithDate" HeaderText="תאריך לידה" SortExpression="" DataFormatString="{0:dd/MM/yyyy}" >
                     <HeaderStyle   HorizontalAlign="Center"  ForeColor=White/>
                        <ItemStyle  HorizontalAlign="Center" Width=110px />
                    </asp:BoundField >
              
                  
                    <asp:CommandField DeleteText="הסר מרשימה" ShowDeleteButton="True" ItemStyle-HorizontalAlign=Center/>
              
                  
                </Columns>
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="#d1dbf3" />
                 <SelectedRowStyle BackColor="#003399" ForeColor="white" />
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
            <table width=620px >
                <tr>
                    <td class=tdpanelClass>
                        <table width=730px cellpadding=1 cellspacing=1>
                                                                
                               <tr>
                                   <td style="width:80px" align=right>
                                       <asp:Label ID=lblUnitCode runat=server style="display:none">יחידה קוד</asp:Label>
                                         <asp:Label ID=lblUnit runat=server CssClass="MapFather">יחידה</asp:Label></td>
                                          
                                  
                                     <td align=right style="width:520px;padding-right:3px">
                                            <asp:TextBox ID=inpUnitCode runat=server style="display:none" ></asp:TextBox>
                                            <asp:TextBox ID=inpUnit runat=server Width="80%" CssClass=InputTextClass TabIndex=4></asp:TextBox>
                                            
                                                   <asp:AutoCompleteExtender ID="inpClinicAutoCompleteExtender" runat="server" 
                                            ServicePath="~/Services/ClinicsAutoComplite.asmx" 
                                        ServiceMethod="GetClinicsSearch" TargetControlID="inpUnit"  UseContextKey="True" 
                                            MinimumPrefixLength="3"  CompletionListItemCssClass="listItem" CompletionListHighlightedItemCssClass="highlightedListItem"
                                           CompletionListCssClass="completionListElement" 
                                        CompletionSetCount="1000" CompletionListElementID="autocompleteDropDownPanel">
                                        
                            </asp:AutoCompleteExtender>
                            <asp:Panel ID="autocompleteDropDownPanel" runat="server" ScrollBars="Vertical" Height="300px" BackColor=White style="display:none"/>
                                   </td>
                                   <td>
                                       <asp:Button ID="btnCreateRequirements" runat="server" CssClass="btnClassGreen" 
                                            Text="צור דרישות" onclick="btnCreateRequirements_Click" />
                                   </td>
                                   <td style="width:100px"><asp:Button runat=server id=btnExit Text="יציאה" Width=80px 
                            CssClass=btnClassRed 
                            
                                            OnClientClick="if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide(); " 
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
      <div class=messageBox id=divMessage runat=server style="position:absolute;top:100px;left:100px;display:none;" onclick="this.style.display='none'" >
          <div class="VEShadow" > </div>
                <div class=messageBoxInside >
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label>
                 </div>
            </div>
    <div id="updateProgressDiv" style="display: none; height: 100px; width: 100px;position:absolute;top:45%;left:48%;">
   <div class="VEShadow" style="width:100px;height:100px"> </div>
                <div class=messageBoxInside style="width:100px;height:100px;background-color:white;border:1px solid darkgreen">
    <img src="../SitePics/indicator.gif" />
    </div>
    </div>

     <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:none; top:100px;left:100px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> האם ברצונך לייצור דרישות אוטומטיות</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript:viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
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
                function ValidateDate(objdate) {
                    var date = document.getElementById(objdate.id);
                    var box = document.getElementById("<%=divMessage.ClientID %>");
                    var message = document.getElementById("<%=lblMessage.ClientID %>");
                    Validate_Date(date, box, message);
                }
                function viewYesNo() {

                    var divReject = document.getElementById("<%=divYesNo.ClientID %>");

                    if (divReject.style.display == 'none')
                        divReject.style.display = 'inline';
                    else
                        divReject.style.display = 'none';
                }
            </script>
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
         
      
   
    </form>
</body>
</html>
