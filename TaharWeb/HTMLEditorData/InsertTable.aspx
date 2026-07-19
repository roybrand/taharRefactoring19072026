<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>InsertTable</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<LINK href="../Includes/Styles.css" type="text/css" rel="stylesheet">
		<script language="JavaScript" type="text/javascript">
<!--
function AddTable() {
	var widthType = (document.tableForm.widthType.value == "pixels") ? "" : "%";
	var html = '<table border=0 style="BORDER-RIGHT: black '+ document.tableForm.border.value + 'px solid;'+
			' BORDER-TOP: black ' + document.tableForm.border.value + 'px solid;'+
			'  BORDER-LEFT: black ' + document.tableForm.border.value + 'px solid;'+
			' BORDER-BOTTOM: black ' + document.tableForm.border.value + 'px solid '+
			' cellpadding="' + document.tableForm.padding.value + '" ';
	
	html += 'cellspacing="' + document.tableForm.spacing.value + '" width="' + document.tableForm.width.value + widthType + '">\n';
	for (var rows = 0; rows < document.tableForm.rows.value; rows++) {
		html += "<tr>\n";
		for (cols = 0; cols < document.tableForm.columns.value; cols++) {
			html += '<td style="BORDER-RIGHT: black '+ document.tableForm.border.value + 'px solid; BORDER-TOP: black ' + document.tableForm.border.value + 'px solid;">&nbsp;</td>\n';
		}
		html+= "</tr>\n";
	}
	html += "</table>\n";
	window.returnValue=html;
	window.close();
	
	}
//-->
		</script>
	</HEAD>
	<body style="BACKGROUND: #ffffff; MARGIN: 10px">
		<form name="tableForm">
			<table cellpadding="4" cellspacing="0" border="0" class="InputTextClassEng" >
				<tr>
					<td align="right">Rows:</td>
					<td><input name="rows" type="text" id="rows" value="2" size="4" class="InputTextClassEng" maxlength="3"></td>
					<td align="left">Columns:</td>
					<td><input name="columns" type="text" id="columns" value="2" size="4" class="InputTextClassEng"
							maxlength="3"></td>
				</tr>
				<tr>
					<td align="right">Table width:</td>
					<td><input name="width" type="text" id="width" value="100" size="4" class="InputTextClassEng"
							maxlength="3"></td>
					<td align="left" colspan="2">
						<select name="widthType" id="widthType" class="InputTextClassEng" style="WIDTH: 70px">
							<option value="pixels" >pixels</option>
							
						</select>
					</td>
				</tr>
				<tr>
					<td align="right">Border thickness:</td>
					<td><input name="border" type="text" id="border" value="1" size="4" class="InputTextClassEng"
							maxlength="3"></td>
					<td align="left" colspan="2">pixels</td>
				</tr>
				<tr>
					<td align="right">Cell padding:</td>
					<td><input name="padding" type="text" id="padding" value="0" size="4" class="InputTextClassEng"
							maxlength="3"></td>
					<td>Cell spacing:
					</td>
					<td><input name="spacing" type="text" id="0" value="0" size="4" class="InputTextClassEng" maxlength="3"></td>
				</tr>
				<tr>
					<td colspan="4" align="center">
						<input type="button" value="Insert Table" onClick="AddTable();" class="btnBNF"> <input type="button" value="Cancel" onClick="window.close();" class="btnBNF">
					</td>
				</tr>
			</table>
			<input type=hidden id=tablehtml name=tablehtml>
		</form>
	</body>
</HTML>
