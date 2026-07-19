function getPositionLeft(This) {
    var el = This; var pL = 0;
    while (el) { pL += el.offsetLeft; el = el.offsetParent; }
    return pL
}

// To find the top position, add this snippet to your code:

function getPositionTop(This) {
    var el = This; var pT = 0;
    while (el) { pT += el.offsetTop; el = el.offsetParent; }
    return pT
}
function Validate_Date(txtbox, messagebox, Messagetext) {
    var now = new Date();
    var currentDate = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    var strYear2Pos = String(now.getFullYear());
    strYear2Pos = strYear2Pos.substr(0, 2);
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
                year = strYear2Pos + a.substr(4, 2);
            }
            else {
                year = a.substr(4, 4);
            }
        }
        //if (year > now.getFullYear())
        //    year = (strYear2Pos) + year.substr(2, 2);
        if (valid == false) {
            Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
            returnval = false;
        }
        else {
            txtbox.value = day + seperator + month + seperator + year;
            var dayobj = new Date(year, month - 1, day)
            if (dayobj == null) {
                Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
                returnval = false;
            }
            else
                if ((dayobj.getMonth() + 1 != month) || (dayobj.getDate() != day) || (dayobj.getFullYear() != year)) {
                    returnval = false;
                    Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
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

function Validate_DateType(dateType, txtbox, messagebox, Messagetext) {
    var now = new Date();
    var currentDate = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    var strYear2Pos = String(now.getFullYear());
    strYear2Pos = strYear2Pos.substr(0, 2);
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
                year = strYear2Pos + a.substr(4, 2);
            }
            else {
                year = a.substr(4, 4);
            }
        }
        //if (year > now.getFullYear())
        //    year = (strYear2Pos) + year.substr(2, 2);
        if (valid == false) {
            Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
            returnval = false;
        }
        else {
            txtbox.value = day + seperator + month + seperator + year;
            var dayobj = new Date(year, month - 1, day)
            if (dayobj == null) {
                Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
                returnval = false;
            }
            else
                if ((dayobj.getMonth() + 1 != month) || (dayobj.getDate() != day) || (dayobj.getFullYear() != year)) {
                    returnval = false;
                    Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
                }
                else if (dateType != 2) 
                        if (dayobj > currentDate) {
                            returnval = false;
                            Messagetext.innerHTML = "תאריך שהוזן גדול מתאריך של היום";                
                            }
                        else
                            returnval = true;                                        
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

function Validate_Time(txtbox, messagebox, Messagetext) {

    var DateField = txtbox.value;
    
    var hours;
    var minutes;
    var returnval = false;
    TimeValue = txtbox.value;
    var a = TimeValue.split("/").join("");
    a = a.split(".").join("");
    a = a.split(":").join("");
    switch (a.length) {
        case 1: hours = a; a = "0" + hours + ":00";       
                break;
         case 2: hours = a; a = hours + ":00";
         break;
        case 3: hours=a.substring(0, 1); minutes=a.substring(1, 3);
            a = "0" + hours + ":" + minutes; 
        break;
        case 4: 
                 hours=a.substring(0, 2); minutes=a.substring(2, 4);
                 a = hours + ":" + minutes;
             
             break;
        default: a = ""; break;
    }
    if (hours < 0 || hours > 23 || minutes < 0 || minutes > 60) 
     {
        txtbox.value = "";
        txtbox.focus();
        messagebox.style.display = "inline";
        Messagetext.innerHTML = "הזמן שהזנת שגוי.יש להזין זמן תקין";
    } 
    else
    {
        txtbox.value = a;
        messagebox.style.display = "none";
    }


}
function Validate_Number(txtbox, messagebox, Messagetext) {

    var isNumber=true;
    if (isNaN(txtbox.value)) 
        isNumber = false;
    else if (txtbox.value != Math.round(txtbox.value))
        isNumber = false;
   
    if (!isNumber) {
        txtbox.value = "0";
        txtbox.focus();
        messagebox.style.display = "inline";
        Messagetext.innerHTML = "יש להזין מספר שלם";
    }
    else {
        messagebox.style.display = "none";
    }


}
function Validate_Decimal(txtbox, messagebox, Messagetext) {

    var isNumber = true;
    if (isNaN(txtbox.value))
        isNumber = false;
   
    if (!isNumber) {
        txtbox.value = "0";
        txtbox.focus();
        messagebox.style.display = "inline";
        Messagetext.innerHTML = "יש להזין ערך נומרי";
    }
    else {
        messagebox.style.display = "none";
    }


}
function showDate(sender, args) {
    if (sender._textbox.get_element().value == "") {
        var todayDate = new Date();
        sender._selectedDate = todayDate;
    }
}


function OpenBugSystem() {
    win = window.open("../BugSystem/MainForm.aspx", "BugSystem", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=700px");
    win.focus();
}


function Validate_CardValid(txtbox, messagebox, Messagetext) {

    var DateField = txtbox.value;
    var now = new Date();
    var month;
    var years;
    var returnval = false;
    TimeValue = txtbox.value;
    var a = TimeValue.split("/").join("");
    a = a.split(".").join("");
    a = a.split(":").join("");
    if (a.length != 4 || isNaN(a)) {
        txtbox.value = "";
        txtbox.focus();
        messagebox.style.display = "inline";
        Messagetext.innerHTML = "יש להזין 4 ספרות בפורמט MMYY";
    }
    else {
        month = a.substring(0, 2); years = a.substring(2, 4);
        a = month + "/" + years;

        if (month < 1 || month > 12 || (years < now.getFullYear().toString().substring(2, 4) || (years == now.getFullYear().toString().substring(2, 4) && month < now.getMonth() + 1))) {
            txtbox.value = "";
            txtbox.focus();
            messagebox.style.display = "inline";
            Messagetext.innerHTML = "יש להזין תוקף כרטיס תקין";
        }
        else {
            txtbox.value = a;
            messagebox.style.display = "none";
        }
    }



}

function Validate_AnyDate(txtbox, messagebox, Messagetext) {
    var now = new Date();
    var currentDate = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    var strYear2Pos = String(now.getFullYear());
    strYear2Pos = strYear2Pos.substr(0, 2);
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
                year = strYear2Pos + a.substr(4, 2);
            }
            else {
                year = a.substr(4, 4);
            }
        }
        //if (year > now.getFullYear())
        //    year = (strYear2Pos - 1) + year.substr(2, 2);
        if (valid == false) {
            Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
            returnval = false;
        }
        else {
            txtbox.value = day + seperator + month + seperator + year;
            var dayobj = new Date(year, month - 1, day)
            if (dayobj == null) {
                Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
                returnval = false;
            }
            else
                if ((dayobj.getMonth() + 1 != month) || (dayobj.getDate() != day) || (dayobj.getFullYear() != year)) {
                    returnval = false;
                    Messagetext.innerHTML = "<br/>" + "הוזן תאריך שגוי" + "<br/>" + "יש להזין תאריך תקין DD/MM/YYYY";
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
function stringToDate(_date, _delimiter) {
  
    var formatItems = _date.split(_delimiter);
    var dateItems = _date.split(_delimiter);    
    var month = parseInt(dateItems[1]);
    if (month == 0)
        month = parseInt(dateItems[1].substr(1,1));
    month -= 1;
    var formatedDate = new Date(dateItems[2], month, dateItems[0]);
    return formatedDate;   
}
