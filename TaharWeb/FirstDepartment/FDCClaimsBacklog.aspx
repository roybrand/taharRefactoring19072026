<%@ Page ViewStateMode="Enabled" Title="" Culture="he-IL" Language="C#" MasterPageFile="~/MainSite/MainSite.master" AutoEventWireup="true" CodeFile="FDCClaimsBacklog.aspx.cs" Inherits="FirstDepartment_FDCClaimsBacklog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainForm" runat="Server">

    <link href="../ControlsPics/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/MainSite/StyleSheet.css" rel="stylesheet" type="text/css" />
    <%-- <asp:Button CssClass="btnClassGreen" ID="Button2" Text="הצג\הסתר הוספת מסמך" runat="server" OnClientClick="ShowHide()" />--%>
    <table style="width: 100%">
        <tr>
            <td>
                <table cellspacing="5"  border="0" runat="server" id="FileUploadSection" style="text-align: right; width: 42%;">
                    <tr>
                         <td  >
                            <asp:Label  runat="server" ID="claimold" Text="מסמכי תביעה"></asp:Label></td>
                        <td >
                            <asp:DropDownList AutoPostBack="True" OnSelectedIndexChanged="OldClaims_SelectedIndexChanged" ID="OldClaims" runat="server"></asp:DropDownList></td>
                        <td rowspan="2"> <asp:FileUpload     Language="he" Accept="application/pdf"    ID="FileUpload1" runat="server" /></td>
                    </tr>
                    <tr>
                         <td>
                            <asp:Label runat="server" ID="claimnew" Text="מסמך חדש"></asp:Label></td>
                        <td>
                            <asp:TextBox AutoPostBack="True" OnTextChanged="FileNameToSave_TextChanged" placeholder="שם הקובץ" runat="server" ID="FileNameToSave"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>
                          
                            </td>
                        <td><asp:Button CssClass="btnClassGreen" ID="Upload" runat="server" OnClick="btnUpload_Click" Text="שמור מסמך" /></td>
                       
                    </tr>
                </table>

                
               
            </td>
        </tr>

        

        <tr>
            <td><%=UploadSucceedMessage %></td>
        </tr>

    </table>
    </td>
              
    

         
        <tr>
            <td align="center" valign="middle" class="Hospital">
                <asp:Label ID="lblLetterManagePageHeader" runat="server">טפסי תביעה</asp:Label>
            </td>
        </tr>
    <tr>
        <td>
            <asp:GridView ID="gvClaimsListBacklog" runat="server" AllowSorting="True"
                AutoGenerateColumns="False" HorizontalAlign="Center" Font-Size="14px" Width="98%" CssClass="MapFather"
                OnRowDataBound="gvClaimsListBacklog_RowDataBound"
                AllowPaging="True" OnSorting="gvClaimsListBacklog_Sorting"
                OnPageIndexChanging="gvClaimsListBacklog_PageIndexChanging">
                <HeaderStyle CssClass="headergrid" Height="35px" />
                <Columns>
                    <asp:TemplateField Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblFormType" runat="server" Text='<%# Eval("FormType")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblBLClaimCode" runat="server" Text='<%# Eval("BlClameCode")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>

                    <asp:TemplateField Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblPreviousForm" runat="server" Text='<%# Eval("PreviousForm")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>
                    <asp:TemplateField Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblFormClaimTYpe" runat="server" Text='<%# Eval("FormClaimTYpe")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>
                    <asp:TemplateField SortExpression="FormTypeDesc" HeaderText="תיאור מסמך">
                        <ItemTemplate>
                            <asp:Label ID="lblFormTypeDesc" runat="server" Text='<%# Eval("FormTypeDesc")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>


                    <asp:TemplateField SortExpression="FormPath" HeaderText="שם  מסמך">
                        <ItemTemplate>
                            <asp:Label ID="lblFormPath" runat="server" Text='<%# Eval("FormPath")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>


                    <asp:TemplateField SortExpression="UserName" HeaderText="יוצר המסמך">
                        <ItemTemplate>
                            <asp:Label ID="lblUserName" runat="server" Text='<%# Eval("UserName")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>


                    <asp:TemplateField SortExpression="DateCreated" HeaderText="תאריך עדכון אחרון">
                        <ItemTemplate>
                            <asp:Label ID="lblDateCreated" runat="server" Text='<%# Eval("DateCreated","{0:HH:mm:ss dd/MM/yyyy }")%>' />
                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="הורדה">
                        <ItemTemplate>

                            <asp:Button CssClass="btnClassGreen" ID="DownloadButton" Text="לחץ להורדה" runat="server" OnCommand="Download_Command" CommandArgument='<%# Eval("FormType") + "+" + Eval("FormPath")+"+"+Eval("FormClaimTYpe")%>' />

                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="מחיקה">
                        <ItemTemplate>

                            <asp:Button CssClass="btnClassGreen" ID="DeleteButton" Text="מחיקה" runat="server" OnCommand="Delete_Command" CommandArgument='<%# Eval("Id")%>' />

                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="פעולות">
                        <ItemTemplate>

                            <asp:Button CssClass="btnClassGreen" ID="PreviousButton" Text="חזרה למסמך קודם" runat="server" OnCommand="Previous_Command" CommandArgument='<%# Eval("FormType") + "+" + Eval("BlClameCode") %>' />

                        </ItemTemplate>
                        <HeaderStyle ForeColor="White" HorizontalAlign="Right" />
                        <ItemStyle HorizontalAlign="Right" CssClass="MapFather" />
                    </asp:TemplateField>



                </Columns>
                <AlternatingRowStyle BackColor="#D1DBF3" />
                <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                <PagerSettings Visible="False" />
            </asp:GridView>
        </td>
    </tr>
    </table>




    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>

    <script type="text/javascript" language="javascript"> 
        $(document).ready(function () {
           
            // Find the label element associated with the file input
            var label = $('label[for="' + $('#ctl00_mainForm_FileUpload1').attr('id') + '"]');

            // Replace the default text with the Hebrew translation
            label.text('לא נבחרו מסמכים');
        });



        //var table = document.getElementById("ctl00_mainForm_FileUploadSection");
        //table.style.display = 'none';
        //function confirm1() {
        //    showModalDialog(' download  בממחשב המקומי שלך האם מאשר?', function () {
        //        return true;
        //    }, function () {
        //            return false;
        //            even.preventDefault();
        //            // Code to execute when user clicks Cancel
        //    });



        //}

        //function showModalDialog(message, onOK, onCancel) {
        //    // Create the dialog element
        //    var dialog = document.createElement('div');
        //    dialog.classList.add('modal-dialog');

        //    // Create the message element
        //    var messageElem = document.createElement('p');
        //    messageElem.innerText = message;

        //    // Create the OK button element
        //    var okButton = document.createElement('button');
        //    okButton.innerText = 'OK';
        //    okButton.addEventListener('click', function () {
        //        onOK();
        //        dialog.remove();
        //    });

        //    // Create the Cancel button element
        //    var cancelButton = document.createElement('button');
        //    cancelButton.innerText = 'Cancel';
        //    cancelButton.addEventListener('click', function () {
        //        onCancel();
        //        dialog.remove();
        //    });

        //    // Add the elements to the dialog
        //    dialog.appendChild(messageElem);
        //    dialog.appendChild(okButton);
        //    dialog.appendChild(cancelButton);

        //    // Add the dialog to the page
        //    document.body.appendChild(dialog);
        //}



        function ShowHide() {
            var table = document.getElementById("ctl00_mainForm_FileUploadSection");
            if (table.style.display === 'none') {
                table.style.display = 'block';
            }
            else {
                table.style.display = 'none';
            }

            event.preventDefault()
        }

        function OpenModalWindow() {
            var url = "AddClaim.aspx"
            var left = (screen.width / 2) - (320 / 2)
            var top = (screen.height / 2) - (240 / 2)
            var dialog = window.open('../FirstDepartment/AddClaim.aspx', 'modal_dialog', 'width=320,height=240,left=' + left + ',top=' + top + ',scrollbars=no');
            dialog.focus();
        }

            //function GetFilePath() {

            //    //alert(filepath);
            //    var filepath = '2.pdf';
            //    win = window.open("http://mkwebt118/TaharwebDev/FDPDFForms/" + filepath, "PdfClaimFile", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=100,left=100,width=700px,height=700px");
            //        //.open(fnmUrl.value + fnm.value, "PdfClaimFile", "status=no,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=no,top=100,left=100,width=700px,height=700px");



            //    win.focus();
            //}
    </script>
</asp:Content>

