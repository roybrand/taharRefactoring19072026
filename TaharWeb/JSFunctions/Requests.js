function OpenRequestManagePrint() {
    win = window.open("PrintRequestsManage.aspx", "RequestManagePrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}
function PrintRequest(RequestID) {
    win = window.open("PrintRequestMainForm.aspx?RequestID=" + RequestID, "RequestPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}

function OpenRequesterManagePrint() {
    win = window.open("PrintManageRequesters.aspx", "RequestersManagePrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}
function OpenLetterFromHistory(LetterRowID) {
    win = window.open("../MainSite/LetterForPrintFromHistory.aspx?LetterRowID=" + LetterRowID, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
    win.focus();
}

function OpenLetterMerukazFromHistory(LetterRowID) {
    win = window.open("../MainSite/LetterForPrintFromHistory.aspx?LetterMerukazRowID=" + LetterRowID, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
    win.focus();
}

function OpenLetterMerukazimFromHistory(ItemID,ItemType) {
    win = window.open("../MainSite/LetterForPrintFromHistory.aspx?ItemID=" + ItemID+"&ItemType="+ItemType, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=720px,height=680px");
    win.focus();
}

function PrintDTMs(RequesterID,Status) {
    win = window.open("PrintDTmListForRequester.aspx?RequesterRowID=" + RequesterID + "&Status=" + Status, "DTMsPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=720px,height=680px");
    win.focus();
}
function PrintDTMsNew(PrintMode) {
    win = window.open("PrintDTmListForRequester.aspx?PrintMode="+PrintMode, "DTMsPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1000px,height=680px");
    win.focus();
}
function PrintRequestFather(RequestID) {
    win = window.open("PrintRequestMainFormFather.aspx?RequestID=" + RequestID, "RequestPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}

//function OpenRequestProps(RequestID,isWindow) {
//    win = window.open("../MainSite/RequestMainForm.aspx?RequestID=" + RequestID+"&isWindow="+isWindow, "RequestWindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=1000px,height=660px");
//    win.focus();
//}
function OpenRequestProps(RequestID, isWindow, onlineOrderNumber, requesterGroup) {
    var url = "../MainSite/RequestMainForm.aspx?RequestID=" + RequestID + "&isWindow=" + isWindow +
        "&RequesterGroup=" + encodeURIComponent(requesterGroup);

    if (onlineOrderNumber && !isNaN(onlineOrderNumber)) {
        url += "&OrderNumberManage=" + encodeURIComponent(onlineOrderNumber);
    }

    var win = window.open(url, "RequestWindow", "status=yes,menubar=no,toolbar=no,directories=no,scrollbars=yes,top=50,left=100,width=1000px,height=660px");
    win.focus();
}



function OpenLetterFromOTService(Filename, OT_GUID,TableCode) {
    win = window.open("../MainSite/ViewDocFileFromOT.ashx?Table=" + TableCode+"&FileName=" + Filename + "&OT_GUID=" + OT_GUID, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
    win.focus();
}