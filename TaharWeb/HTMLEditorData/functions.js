  function StartAction(event1,winObject) 
   {
    winObject.focus();
    winObject.document.execCommand(event1,"true");
    winObject.focus();
    }      

 
 function Show(check1,winObject)
        {
            var htmtext;
			
			if(check1) {
                htmtext=winObject.document.body.innerHTML;
                winObject.document.body.innerText=htmtext;
				
            }
            else {
                htmtext=winObject.document.body.innerText;
                winObject.document.body.innerHTML=htmtext;
            }

        }    

 
 function PutLink(winObject)
    {
	//	vReturnValue=window.open("../Admin/MonographChoise.aspx", "Monowindow", "status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=5,left=20,width="+(screen.width*0.6)+",height="+(screen.height*0.6));
     vReturnValue=showModalDialog("../TechnologyManage/TechChooseLink.aspx", "Linkwindow", "dialogLeft:10px;dialogTop:10px;dialogWidth:750px;dialogHeight:450px;help:no;status:yes;");

      if(vReturnValue>"") 
		winObject.document.execCommand("CreateLink", false, vReturnValue);
    } 
 function pickColor(winObject)
    {
      vReturnValue=showModalDialog("../EditorData/selectColor.aspx", "window", "dialogLeft:10px;dialogTop:10px;dialogWidth:280px;dialogHeight:160px;help:no;status:no;");
       winObject.document.execCommand("ForeColor", false, vReturnValue);
    } 

	 function BKpickColor()
    {
      vReturnValue=showModalDialog("../EditorData/selectColor.aspx", "window", "dialogLeft:10px;dialogTop:10px;dialogWidth:280px;dialogHeight:160px;help:no;status:no;");
       win.document.execCommand("BackColor", false, vReturnValue);
    } 
     function clearText(winObject)
    {		
		var strInput=winObject.document.selection.createRange().text;
		winObject.document.selection.createRange().text=strInput;
    } 
    
     function setUpperCase(winObject)
    {
		var strInput=winObject.document.selection.createRange().text;
		winObject.document.selection.createRange().text=strInput.toUpperCase();
    }
      function setLowCase(winObject)
    {
		var strInput=winObject.document.selection.createRange().text;

		winObject.document.selection.createRange().text=strInput.toLowerCase();
    }
    function InsertTable(winObject) {
	//function to open/close insert table dialog
	//save current values
		vReturnValue=showModalDialog("../../HTMLEditorData/InsertTable.aspx", "InsertTable", "dialogLeft:10px;dialogTop:10px;dialogWidth:400px;dialogHeight:200px;help:no;status:no;");	
		winObject.document.selection.createRange().pasteHTML(vReturnValue);
	}
	