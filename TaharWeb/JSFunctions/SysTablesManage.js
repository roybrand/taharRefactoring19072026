function OpenLetterProp(Letterid) {
    win = window.open("LetterProperties.aspx?Letterid=" + Letterid, "Letter", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=840px,height=680px");
    win.focus();
}
function OpenHeaderProp() {
    win = window.open("LetterHeaderFooterMosad.aspx", "Letter", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=840px,height=680px");
    win.focus();
}
function OpenVATManagePrint() {
    win = window.open("PrintVATManage.aspx", "PrintVATManage", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");    
    win.focus();
}
