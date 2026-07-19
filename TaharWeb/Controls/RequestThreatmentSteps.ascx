<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequestThreatmentSteps.ascx.cs" Inherits="Controls_RequestThreatmentSteps" %>
<table style="width:920px;height:100%;margin-top:5px" border=0>
  
    <tr>
        <td align=center valign=top>
            <table cellpadding=0 cellspacing=0 style="width:900px" dir=rtl>
            <tr>
                <td colspan=2>
                    <table cellpadding=0 cellspacing=0 width=900px id=tblNewRow runat=server>
                    <tr>
                            <td style="width:110px" dir=rtl align=right class="MapFather">
                                
                            </td>
                            <td style="width:145px" dir=rtl class="MapFather" align=right></td>
                            <td style="width:64px" dir=rtl class="MapFather" align=right>פעולה</td>
                            <td style="width:95px" class="MapFather" align=right>שם</td>
                            <td style="width:122px" class="MapFather" align=right>נושא</td>
                            <td style="width:54px" class="MapFather" align=right>אמצעי</td>
                            <td align=right class="MapFather">הערות</td>
                            <td style="width:60px" class="MapFather" align=right></td>
                            <td style="padding-right:5px;padding-top:3px" align=right>
                            
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td style="width:110px" dir=rtl align=right class="MapFather">
                                <asp:Label ID="lblHeader" runat="server" Text="">שלבי טיפול עבור : </asp:Label>
                            </td>
                            <td style="width:145px" dir=rtl class="MapGrandfather" align=right><asp:Label ID="lblCurrentRequirement" runat="server" Text=""></asp:Label></td>
                            <td style="width:64px" dir=rtl><span dir=rtl>
                                <asp:DropDownList ID="inpActionDesc" 
                                    runat="server"  Width="64px" CssClass="InputTextClass"></asp:DropDownList></span></td>
                            <td style="width:95px"><span dir=rtl><asp:TextBox ID="inpRecieverNameManual" runat="server"  Text="" Width="94px" CssClass="InputTextClass"></asp:TextBox></span></td>
                            <td style="width:156px"> <span dir=rtl>
                                <asp:DropDownList ID="inpSubjectDesc" 
                                    runat="server" Width="155px" CssClass="InputTextClass"></asp:DropDownList></span></td>
                            <td style="width:54px"><span dir=rtl>
                                <asp:DropDownList ID="inpDeliveryDesc" 
                                    runat="server" Width="54px" CssClass="InputTextClass"></asp:DropDownList></span></td>
                            <td align=right colspan=2 style="width:151px"> <span dir=rtl><asp:TextBox ID="inpComments" runat="server" Text='<%# Bind("Comments") %>' Width="151px" CssClass="InputTextClass"></asp:TextBox></span></td>
                          
                            <td style="width:20px;padding-right:5px;padding-top:3px" align=right>
                             <asp:ImageButton ID=btnAddStep runat=server 
                           ImageUrl= "~/SitePics/SearchArrow.gif" 
                           style="cursor: hand;" onclick="btnAddStep_Click"  />
                            </td>
                            <td style="width:90px" dir=ltr><asp:Button runat=server id=btnClear Text="בטל" Width=40px 
                            CssClass=btnClassRed onclick="btnExit_Click" />&nbsp;<asp:Button runat=server 
                                    id=btnFilter Text="חפש" Width=40px 
                            CssClass=btnClassRed onclick="btnFilter_Click" /></td>
                        </tr>
                        <tr>
                            <td style="font-size:1px;height:2px;background-color:#0066CC" colspan=10></td>
                        </tr>
                        <tr>
                            <td style="font-size:1px;height:5px;" colspan=9></td>
                        </tr>
                    </table>
                </td>
            </tr>
                <tr><td valign=top style="width:100px" align=right>
                        <asp:GridView id="grdRequirements" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="5"
							  HorizontalAlign="Right" AutoGenerateColumns="False" 
                            DataKeyNames="RequirementID,RequirementNumber" 
                           
                            AllowSorting="False" onpageindexchanging="grdRequirements_PageIndexChanging" 
                            >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="30px" CssClass="headergrid"></HeaderStyle>
							<Columns>
							    <asp:TemplateField HeaderText="" ShowHeader="False" 
                                    SortExpression="RequirementID">
                                    <ItemTemplate>
                                       <asp:LinkButton ID="lnkSelect" runat="server"  Text='<%# Bind("RequirementNumber") %>' onclick="lnkSelect_Click" Width=50px></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="White" Width="100%" />
                                    <ItemStyle HorizontalAlign="Right" Height=20px/>
                                    
                                </asp:TemplateField>
							
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
							<SelectedRowStyle BackColor="#003399" ForeColor="white" />
						</asp:GridView>
                    </td>
                    <td valign=top  style="width:820px">
                         <asp:UpdatePanel ID=pnlGrid runat=server>
                           <ContentTemplate>
                                <input type="hidden" id="scrollPosT" name="scrollPosT" value="0" runat="server"/>
                               <script type="text/javascript" language="javascript">
                                      Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
                               function EndRequestHandler(sender, args) {
                                             setScrollPosT();
                                    }
                                     function saveScrollPosT() {
                                    var Scrollparam = document.getElementById("<%=scrollPosT%>");
                                if (Scrollparam) {
                                var divScroll = document.getElementById("divScrollT");
                                   if (divScroll)
                                              Scrollparam.value = divScroll.scrollTop;
                                   }
                                         }
                                function setScrollPosT() {
                                 var Scrollparam = document.getElementById("<%=scrollPosT%>");
                                     if (Scrollparam) {
                                   var divScroll = document.getElementById("divScrollT");
                                         if (divScroll)
                                             divScroll.scrollTop = Scrollparam.value;
                                }
                           }
                       </script>
           
               <div style="width:830px;overflow-y:scroll;height:190px;vertical-align:top" onscroll="saveScrollPosT();" id="divScrollT">
                    <asp:GridView id="grdSteps" runat="server" CssClass="MapFather" 
                            AllowPaging="True" PageSize="8"
							Height="30px"  HorizontalAlign="Center" AutoGenerateColumns="False" Width="810px" 
                            DataKeyNames="StepID,UserName, RecieverNameManual, DeliveryType, Subject, Proccess, isAutomatic, Comments" 
                           
                            AllowSorting="True" onrowcancelingedit="grdSteps_RowCancelingEdit" 
                            onrowdeleting="grdSteps_RowDeleting" onrowediting="grdSteps_RowEditing" 
                            onrowupdating="grdSteps_RowUpdating" onsorting="grdSteps_Sorting" 
                            onpageindexchanging="grdSteps_PageIndexChanging" >
							<EditRowStyle HorizontalAlign="Right"></EditRowStyle>
							<HeaderStyle HorizontalAlign="Right" Height="30px" CssClass="headergrid"></HeaderStyle>
							<Columns>
							<asp:BoundField DataField="StepDateTime"  ReadOnly="True" HeaderText="תאריך ושעה" 
                                    SortExpression="StepDateTime" DataFormatString="{0:hh:mm dd/MM/yyyy}">
									<HeaderStyle ForeColor="#FFFFFF" Width="100px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right" Height=20px></ItemStyle>
								</asp:BoundField>
						    <asp:BoundField DataField="UserFullName" HeaderText="שם משתמש"  SortExpression="UserFullName" ReadOnly=true>
							       <HeaderStyle ForeColor="#FFFFFF" Width="70px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
								</asp:BoundField>
                                <asp:TemplateField HeaderText="פעולה" SortExpression="ActionDesc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActionDesc" runat="server" Text='<%# Bind("ActionDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <span dir=rtl><asp:DropDownList ID="inpActionDesc" runat="server"  Width="59px"></asp:DropDownList></span>
                                    </EditItemTemplate>
                                    <HeaderStyle ForeColor="#FFFFFF" Width="60px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="שם" SortExpression="RecieverNameManual">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRecieverNameManual" runat="server" Text='<%# Bind("RecieverNameManual") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                       <span dir=rtl><asp:TextBox ID="inpRecieverNameManual" runat="server" 
                                            Text='<%# Bind("RecieverNameManual") %>' Width="94px"></asp:TextBox></span> 
                                    </EditItemTemplate>
                                    <HeaderStyle ForeColor="#FFFFFF" Width="95px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="נושא" SortExpression="SubjectDesc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubjectDesc" runat="server" Text='<%# Bind("SubjectDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <span dir=rtl><asp:DropDownList ID="inpSubjectDesc" runat="server" Width="119px"></asp:DropDownList></span>
                                    </EditItemTemplate>
                                     <HeaderStyle ForeColor="#FFFFFF" Width="150px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="אמצעי" SortExpression="DeliveryDesc">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDeliveryDesc" runat="server" Text='<%# Bind("DeliveryDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <span dir=rtl><asp:DropDownList ID="inpDeliveryDesc" runat="server" Width="49px"></asp:DropDownList></span>
                                    </EditItemTemplate>
                                     <HeaderStyle ForeColor="#FFFFFF" Width="50px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="הערות" SortExpression="Comments">
                                    <ItemTemplate>
                                        <asp:Label ID="lblComments" runat="server" Text='<%# Bind("Comments") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <span dir=rtl><asp:TextBox ID="inpComments" runat="server" Text='<%# Bind("Comments") %>' Width="125px"></asp:TextBox></span>
                                    </EditItemTemplate>
                                     <HeaderStyle ForeColor="#FFFFFF" Width=155px></HeaderStyle>
									<ItemStyle HorizontalAlign="Right"></ItemStyle>
                                </asp:TemplateField>
                              
                                  <asp:CommandField CancelText="בטל" EditText="עדכן" ShowEditButton="True" 
                                    UpdateText="שמור" >
                                      <HeaderStyle ForeColor="#FFFFFF" Width="70px"></HeaderStyle>
									<ItemStyle HorizontalAlign="Center"></ItemStyle>
									 </asp:CommandField>	
                                <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" 
                                            CommandName="Delete" Text="מחק" OnClientClick="return ConfirmStepDelete()"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle ForeColor="White" Width="40px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
							  
							</Columns>
							<PagerStyle HorizontalAlign="Center" CssClass="pager" ></PagerStyle>
							<AlternatingRowStyle BackColor="#d1dbf3" />
							<SelectedRowStyle BackColor="#003399" ForeColor="white" />
						</asp:GridView>
                       </div>
                       </ContentTemplate>
                       </asp:UpdatePanel>
                    </td>
                </tr>
          </table>
      </td>
    </tr>
 </table> 
 <div class=messageBox id=divMessage runat=server style="position:absolute;top:200px;left:450px" onclick="this.style.display='none'">
          <div class="VEShadow" > </div>
                <div class=messageBoxInside>
                     <br />
                     <asp:Label ID=lblMessage runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
   <script>
       function ConfirmStepDelete() 
            {
                var r = confirm("האם ברצונך למחוק טיפול");
                return r;
            }
        </script>
                   