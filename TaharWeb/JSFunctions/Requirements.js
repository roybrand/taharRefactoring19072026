function OpenUnitReminderWin(UnitCode, RequestID, RequirementID)
{
    win = window.open("../MainSite/RequirementUnitReminder.aspx?UnitCode=" + UnitCode + "&RequestID=" + RequestID+"&RequirementID="+RequirementID, "ReminderWindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=880px,height=600px");
    win.focus();

}
function OpenRequirementProps(RequirementID)
 {
     win = window.open("../MainSite/RequirementMainForm.aspx?RequirementID=" + RequirementID, "RequirementWindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=910px,height=560px");
     win.focus();
}

function OpenPaymentWin(RequestID) {
    win = window.open("../MainSite/RequirementPaymentWin.aspx?RequestID=" + RequestID , "PaymentWindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=950px,height=600px");
    win.focus();

}

function OpenRequirementPrint() {
    win = window.open("PrintRequirementManage.aspx", "RequirementManagePrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1100px,height=780px");
    win.focus();
}

function OpenMerukazOrderPrint() {
    win = window.open("PrintRequirementsNipukMerukaz.aspx", "RequirementsNipukMerukazPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}

function OpenRequirementSonsPrint() {
    win = window.open("PrintRequirementSonsManage.aspx", "RequirementSonsManagePrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}

function OpenRequirementsForMashhabatPrint() {
    win = window.open("PrintRequirementsReportForMashhabat.aspx", "RequirementManagePrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}

function OpenDTMPropsWin(DtmID,DTMStatus) {
    win = window.open("DTMRequirements.aspx?fromReq=1&DTMCode=" + DtmID + "&DTMStatus=" + DTMStatus, "DTMWindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=950px,height=660px");
    win.focus();

}

function OpenStatisticReportsPrint(ReportType, ReportTypeDesc) {
    win = window.open("PrintStatisticReports.aspx?fromReq=1&ReportType=" + ReportType + "&ReportTypeDesc=" + ReportTypeDesc, "StatisticReportWindow","status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=50,left=100,width=950px,height=600px");
    win.focus();
}

function OpenPaymentsDebtsPrint() {
    win = window.open("PrintPaymentsDebtsForRequeters.aspx", "PaymentsDebtsForRequetersPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}
function OpenUndoneAutoStatPrint() {
    win = window.open("PrintRequirementsUndoneAUtoStat.aspx", "RequirementsUndoneAUtoStat", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=1010px,height=680px");
    win.focus();
}
