function CustomOnLoad(EditorClientID) {
    //Find the instance of editor
    var editor = $find(EditorClientID);
    //Access the editor's toolbar 
    var toolbar = editor.get_changingToolbar();
    //Get an array of toolbar buttons 
    var toolbarButtons = toolbar.get_buttons();
    //Loop through the buttons array looking for the one we need 
    for (var i = 0; i < toolbarButtons.length; i++) {
        //If this button is the right to left direction button, then toggle
        if (toolbarButtons[i].get_buttonName() == "Rtl") {
            //first, make sure the button has an edit panel set 
            toolbarButtons[i].set_activeEditPanel(editor.get_editPanel());
            //Call the callMethod function (toggles the button) 
            toolbarButtons[i].callMethod();
        }
    }
}
function OpenPreviewLetter(LetterID) 
{
    win = window.open("../../MainSite/LetterForPrint.aspx?Letterid=" + LetterID+"&isTest=1", "LetterPrint", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
    win.focus();
}
function OpenLetter(LetterID, ParamsList) 
{
    win = window.open("../MainSite/LetterForPrint.aspx?Letterid=" + LetterID + "&ParamsList=" + ParamsList, "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=820px,height=700px");
    win.focus();
}


function OpenLetterMultiple(LetterID, ItemType)
{
    win = window.open("../MainSite/LetterForMultiplePrint.aspx?Letterid=" + LetterID + "&ItemType=" + ItemType+"&ismulti=1", "", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=100,width=200px,height=100px");
    win.focus();
}