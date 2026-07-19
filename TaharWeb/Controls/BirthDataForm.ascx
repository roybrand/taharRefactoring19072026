<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BirthDataForm.ascx.cs" Inherits="Controls_BirthDataForm" %>

<%--<asp:UpdatePanel runat=server ID=pnlBirthData>
    <ContentTemplate>--%>
<table width=300px class="tdpanelClass" dir=rtl>
       <tr>
       <td class="tdpanelClass" align=center style="padding-top:10px;padding-bottom:10px">
 <table width=250px  dir=rtl>
         <tr>
            <td align=right style="width:80px"><asp:Label ID=Label1 runat=server CssClass="MapFather">ת. ז. אם</asp:Label></td>
            <td align=right ><asp:TextBox ID=inpMotherCheckNUmber runat=server Width="7%" 
                    CssClass=InputTextClass ></asp:TextBox><asp:TextBox ID=inpMotherTZ 
                    runat=server Width="88%" 
                    CssClass=InputTextClass TabIndex=1 ReadOnly="True"></asp:TextBox>
                                             
                                                    
                    </td>
                                           
        </tr>
       <tr>
            <td align=right style="width:80px"><asp:Label ID=lblTZNumber runat=server CssClass="MapFather">ת. ז. ילד</asp:Label></td>
            <td align=right ><asp:TextBox ID=inpCheckNumber runat=server Width="7%" 
                    CssClass=InputTextClass ></asp:TextBox><asp:TextBox ID=inpTZNumber 
                    runat=server Width="88%" 
                    CssClass=InputTextClass TabIndex=1 ReadOnly="True"></asp:TextBox>
                                             
                                                    
                    </td>
                                           
        </tr>
            <tr>
            <td align=right ><asp:Label ID=lblLastName runat=server CssClass="MapFather">שם משפחה</asp:Label></td>
            <td align=right ><asp:TextBox ID=inpLastName runat=server Width="97%" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                           
        </tr>
            <tr>
            <td align=right ><asp:Label ID=lblFirstName runat=server CssClass="MapFather">שם פרטי</asp:Label></td>
            <td align=right ><asp:TextBox ID=inpFirstName runat=server Width="97%" CssClass=InputTextClass ReadOnly=true BackColor=White></asp:TextBox></td>
                                         
        </tr>
    
                <tr>
                <td align=right ><asp:Label ID=lblBirthDateDemo runat=server CssClass="MapFather">תאריך לידה</asp:Label></td>
                <td align=right ><asp:TextBox ID=inpBirthDateDemo runat=server Width="70%" CssClass=InputTextClass></asp:TextBox></td>
                                           
            </tr>
              <tr>
                <td align=right ><asp:Label ID=lblBirthTime runat=server CssClass="MapFather">שעת לידה</asp:Label></td>
                <td align=right ><asp:TextBox ID=inpBirthTime runat=server Width="70%" CssClass=InputTextClass TabIndex=2 onchange="ValidateTime(this)"></asp:TextBox></td>
                                           
            </tr>
             <tr>
                <td align=right ><asp:Label ID=lblBirthWeight runat=server CssClass="MapFather">משקל</asp:Label></td>
                <td align=right  class="MapFather"><asp:TextBox ID=inpBirthWeight runat=server Width="70%" CssClass=InputTextClass TabIndex=3></asp:TextBox>&nbsp;גר'</td>
                                           
            </tr>
              <tr>
                <td align=right ><asp:Label ID=lblBirthHeight runat=server CssClass="MapFather">גובה</asp:Label></td>
                <td align=right class="MapFather"><asp:TextBox ID=inpBirthHeight runat=server Width="70%" CssClass=InputTextClass TabIndex=4></asp:TextBox>&nbsp;ס"מ</td>
                                           
            </tr>
        

 </table>
 </td>
 
       </tr>
       <tr>
        <td align=center>
          <asp:Button runat=server id=btnBirthDateLetter Text="הפקת מכתב" 
                            Width=120px CssClass=btnClassGreen OnClick="btnDemographyLetter_Click" TabIndex="10" />
                              &nbsp; &nbsp;
    <asp:Button runat=server id=btnExit Text="יציאה" Width=120px 
                            CssClass=btnClassRed onclick="btnExit_Click" TabIndex="11" />
                          
  
 </td>
       </tr>
   
       </table>
        <div class=messageBox id=divMessage1 runat=server style="position:absolute;top:50px;left:30px;display:none;width:250px;height:80px" onclick="this.style.display='none'">
          <div class="VEShadow" style="width:250px;height:80px"> </div>
                <div class=messageBoxInside style="width:250px;height:80px">
                     <br />
                     <asp:Label ID=lblMessage1 runat=server CssClass=NewsHeadUrgen >הודעה</asp:Label> 
                </div>
        </div> 
       <script>
           function ValidateTime(objdate) {
               var date = document.getElementById(objdate.id);
               var box = document.getElementById("<%=divMessage1.ClientID %>");
               var message = document.getElementById("<%=lblMessage1.ClientID %>");
               Validate_Time(date, box, message);
           }
       </script>
 <%--   </ContentTemplate>
    </asp:UpdatePanel>  --%>