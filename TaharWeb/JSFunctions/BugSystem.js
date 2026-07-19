function showDate(sender, args) {
    if (sender._textbox.get_element().value == "") {
        var todayDate = new Date();
        sender._selectedDate = todayDate;
    }
}
function Validate_Date(txtbox, messagebox, Messagetext) {
    var now = new Date();
    var currentDate = new Date(now.getYear(), now.getMonth(), now.getDate())

    var DateField = txtbox.value;
    var DateValue = "";
    var DateTemp = "";
    var seperator = "/";
    var day;
    var month;
    var year;
    var returnval = false
    DateValue = txtbox.value;
    var a = DateValue.split("/").join("");
    a = a.split(".").join("");
    var valid = true;

    if (a.length > 0) {
        if (a.length != 6 && a.length != 8) {
            valid = false;
        }
        else {
            var day = a.substr(0, 2);
            var month = a.substr(2, 2);
            var year;
            if (a.length == 6) {
                year = '20' + a.substr(4, 2);
            }
            else {
                year = a.substr(4, 4);
            }
        }

        if (valid == false) {
            Messagetext.innerHTML = "הוזן תאריך שגוי .יש להזין תאריך תקין";
            returnval = false;
        }
        else {
            txtbox.value = day + seperator + month + seperator + year;
            var dayobj = new Date(year, month - 1, day)
            if (dayobj == null) {
                Messagetext.innerHTML = "הוזן תאריך שגוי .יש להזין תאריך תקין";
                returnval = false;
            }
            else
                if ((dayobj.getMonth() + 1 != month) || (dayobj.getDate() != day) || (dayobj.getFullYear() != year)) {
                    returnval = false;
                    Messagetext.innerHTML = "הוזן תאריך שגוי .יש להזין תאריך תקין";
                }
                else if (dayobj > currentDate) {
                    returnval = false;
                    Messagetext.innerHTML = "תאריך שהוזן גדול מתאריך של היום";
                }
                else
                    returnval = true;
        }
        if (returnval == false) {
            txtbox.value = "";
            txtbox.focus();
            messagebox.style.display = "inline";
        }
        else
            messagebox.style.display = "none";
    }

}