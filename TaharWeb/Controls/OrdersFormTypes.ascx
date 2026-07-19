<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OrdersFormTypes.ascx.cs" Inherits="Controls_OrdersFormTypes" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:UpdatePanel ID="pnlMainUpdate" runat="server">
<ContentTemplate>   
     <table width=95% dir="rtl">
                <tr>
                    <td class=tdpanelClass style="text-align:right">
                        <table style="width:65%;" cellpadding=1 cellspacing=1 >
                                <tr>
                                        <td style="width:80px" align="right">
                                       <asp:Label ID="lblOrderNumber" runat="server" CssClass="MapFather">מספר הזמנה</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:70px" align=right>
                                       <asp:Label ID="inpOrderNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                      <td style="width:40px" align="right">
                                       <asp:Label ID="lblTZNumber" runat="server" CssClass="MapFather">ת.ז.</asp:Label>
                                   </td>
                                   <td dir="rtl" style="width:80px" align=right>
                                       <asp:Label ID="inpTZNumber" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td>
                                   <td style="width:40px">
                                       <asp:Label ID="lblPacientName" runat="server" CssClass="MapFather">שם</asp:Label>
                                   </td>
                                    <td dir="rtl"  align=right>
                                       <asp:Label ID="inpPacientName" runat="server" CssClass="NewsHead"></asp:Label>
                                   </td> 
                                    </tr>
                           </table>
                        </td>
                   </tr>
      </table>   
    <table width="95%" dir="rtl" border="0">
    <tr>
        <td width="55%" valign="top">
            <table width="100%" dir="rtl" border="0">
                <tr>
                    <td align="right"><asp:CheckBox ID="chkPsychRestriction" runat="server" Text="אין למסור מידע פסיכיאטרי" CssClass="MapFatherRed" OnCheckedChanged="chkPsychRestriction_CheckedChanged" AutoPostBack="true" Visible="false"/></td>
                    
                </tr>
            <tr>
                <td width="100%" valign="top">
                <asp:GridView  ID="grdResult" style="width:100%;"
                        runat="server" 
                        AllowPaging="True" 
                        AllowSorting="True" 
                        AutoGenerateColumns="False" 
                        CssClass="MapFather" 
                        Height="20px" 
                        HorizontalAlign="Right"                         
                    DataKeyNames="OrderNumber, FormType, FormTypeDesc, FormStatus, FormStatusDesc, IsSelected" 
                    onrowdatabound="grdResult_RowDataBound">        
	                <HeaderStyle HorizontalAlign="Center" Height="35px" CssClass="headergrid"></HeaderStyle>
                    <EditRowStyle HorizontalAlign="Right"></EditRowStyle>		
		            <RowStyle BackColor="White" />
		            <Columns>
                        <asp:TemplateField>
                           <HeaderTemplate>
                                <asp:Label style="color:White" id="lblCheckFormType" runat="server" CssClass="">סמן</asp:Label>                                       
                            </HeaderTemplate>
                            <ItemTemplate>
                                    <asp:CheckBox ID="chkIsSelected" runat="server" AutoPostBack="True" Checked='<%# Eval("IsSelected").ToString().Equals("1")? true:false %>'  OnCheckedChanged="chkIsSelected_CheckedChanged"/>
                            </ItemTemplate>
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="10%" />
                            <HeaderStyle HorizontalAlign="Center" Width="60px"/>
                        </asp:TemplateField>            

                        <asp:TemplateField>
                           <HeaderTemplate>
                                <asp:Label style="color:White" id="lblFormType" runat="server">סוג טופס</asp:Label>                                       
                            </HeaderTemplate>
                            <ItemTemplate>
                                    <asp:Label ID="inpFormTypeID" class="MapFatherClass" runat="server" Text='<%# Bind("FormType") %>' style='display:none'></asp:Label>
                                    <asp:Label ID="lblFormTypeDesc" class="MapFatherClass" runat="server" Text='<%# Bind("FormTypeDesc") %>'></asp:Label>
                                    <asp:LinkButton ID="inpFormTypeDesc" class="MapFatherClass" runat="server" Text='<%# Bind("FormTypeDesc") %>' Visible="false" OnClick="inpFormTypeDesc_Click"></asp:LinkButton>                        
                            </ItemTemplate>
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="70%" />
                            <HeaderStyle HorizontalAlign="Center" Width="60px"/>
                        </asp:TemplateField>
            
                        <asp:TemplateField>
                           <HeaderTemplate>
                                <asp:Label style="color:White" id="lblFormStatus" runat="server">סטטוס טופס</asp:Label>                                       
                            </HeaderTemplate>
                            <ItemTemplate>
                                    <asp:Label ID="lblFormStatusDesc" class="MapFatherClass" runat="server" Text='<%# Bind("FormStatusDesc") %>' Visible="false"></asp:Label>
                                    <asp:DropDownList ID="inpFormStatus" runat="server" OnSelectedIndexChanged="inpFormStatus_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>                        
                            </ItemTemplate>
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Right" Width="20%" />
                            <HeaderStyle HorizontalAlign="Center" Width="60px"/>
                        </asp:TemplateField>

                        <asp:TemplateField>
                           <HeaderTemplate>
                                <asp:Label style="color:White" id="lblSelectedReasons" runat="server">סיבות שנבחרו</asp:Label>                                       
                            </HeaderTemplate>
                            <ItemTemplate>
                                    <asp:Label ID="inpSelectedReasons" class="MapFatherClass" runat="server" Text='<%# Bind("SelectedReasons") %>'></asp:Label>                                    
                            </ItemTemplate>
                            <ItemStyle CssClass="MapFather" HorizontalAlign="Center" Width="20%" />
                            <HeaderStyle HorizontalAlign="Center" Width="60px"/>
                        </asp:TemplateField>                                                
                    </Columns>							
                </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" border="0" id="tblButtons" name="tblButtons" align="right">
                        <tr class="MapFatherHeb">
                            <td>
                                <asp:button ID="btnOK" runat="server" Text="אשר" Width="100px" CssClass="btnClassGreen"
                                                  ToolTip="אשר" OnClick="btnOK_Click" TabIndex="10"/>                                                                                                        
                            </td>
                            <td><asp:Button runat=server id=btnExit Text="יציאה" Width=100px 
                            CssClass=btnClassRed 
                            TabIndex="11" OnClick="btnExit_Click" />
                           </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        </td>
        <td width="45%" valign="top">
            <table border="0" cellpadding="2" cellspacing="0" width="100%">
                <tr>
                 <td>&nbsp;</td>       
                </tr>

                <tr>
                    <td align="right" valign="top" width="65%">
                        <asp:Label ID="lblRequestFormTypeDesc" runat="server" CssClass="MapFather">סוג טופס:</asp:Label>
                        <asp:Label ID="inpRequestFormTypeDesc" runat="server" ReadOnly="true" CssClass="MapFather"></asp:Label>
                    </td>
                    <td align="right" valign="top" dir="rtl" width="35%">                            
                        <asp:Label ID="inpRequestReasonDesc" runat="server" Text="נבחרו 2 סוגים" Width="90%" CssClass="MapFather">  </asp:Label>                            
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="right">
                        <div id="divRequestedReasons" runat="server" style="overflow-y:scroll;width:100%;height:270px;border: 1px solid #0066CC" align="right">
                        <asp:CheckBoxList ID="chkRequestedReason" runat="server" Width="90%" height="100%"
                                CssClass="MapFather" AutoPostBack="True" 
                                onselectedindexchanged="chkRequestedReason_SelectedIndexChanged">                                                      
                        </asp:CheckBoxList>
                        </div>
                    </td>   
                </tr>
            </table>
        </td>
        </tr>
    </table>
     <div class=messageBox id=divYesNo  
                style="position:absolute;width:400px;height:110px;display:inline; top:100px;left:300px;" 
                runat=server >
                <div class="VEShadow" style="width:400px;height:110px"> </div>
                <div class=messageBoxInside style="width:400px;height:110px;">
                 <table width="100%" >
                    <tr>
                    <td valign=middle class=MapFather align=center colspan=2 style="height:50px"><asp:Label ID=lblSavemessage runat=server> קיים וס''ר עם החרגה פסיכיאטרית. האם ברוצנך להסיר את החרגה</asp:Label>  </td>
                   </tr>
                   <tr>      
                   <td valign=bottom align=center>
                        <asp:Button runat=server id=btnYesSave Text="כן" Width=70px 
                            CssClass=btnClassGreen onclick="btnYesSave_Click"   /> </td>
                        <td valign=bottom align=center ><input type=button id=btnNoSave value="לא" style="width:70px"
                            class=btnClassRed  onclick="javascript: viewYesNo()"/> </td>
                    
                        
                    </tr>
                  </table>
                </div>
        </div>
   <script>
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
