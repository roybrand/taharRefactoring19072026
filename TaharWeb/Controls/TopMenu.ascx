<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TopMenu.ascx.cs" Inherits="Controls_TopMenu" %>
<style type="text/css">
     a img, a:link img, a:visited img, a:hover img, a:active img { border:0 !important; }

</style>

   
<table style="width:100%" cellpadding="0" cellspacing="0" border=0>
    <tr>
    <td align="right" valign=bottom class="TopMenuRight">
          <div style="padding-top:20px;padding-right:140px">
              <asp:HyperLink NavigateUrl="http://homenew.clalit.org.il/sites/Hospitals/hativabateyholim/Medicine/Records/Pages/Homepage.aspx" Target="_blank" BorderStyle="None" ImageUrl="~/SitePics/icon_portal.png" ToolTip="רשומות רפואיות באתר כללינט" runat="server" BorderColor="White" ID="lnkRashunot" Visible="false"></asp:HyperLink>
            &nbsp;  <asp:Label ID=lblMahoz runat=server CssClass="MapFather" style="font-size:14px"  ></asp:Label>
          </div>
            </td>
         <td align="center" style="width:500px;padding-left:140px;" class="MainHeader">
           מערכת תיעוד רפואי   <span class="MapFather" style="font-size:20px;color:red;text-align:left;width:140px;float:left"> <asp:Label ID="lblSviva" runat="server"></asp:Label> </span>
           
           <div class="MapFather" style="font-size:20px;padding-right:70px">חסוי אישי</div>
           
        </td>
               <td  align="left" style="padding-left: 25px;" valign=middle>
          
            <asp:HyperLink ID=lnkHomepage NavigateUrl="Default.aspx" runat=server >  <asp:Image ImageUrl="~/SitePics/nClalit.jpg" runat=server Height=46px  style="border:none" id=imgLogo/></asp:HyperLink>
        </td>
    </tr>
    <tr>
        <td colspan=3 class="TopMenuBar" align=right >
      
        <asp:Menu ID="mainMenu" runat="server"
            StaticMenuItemStyle-CssClass="MenuItem"
            StaticHoverStyle-CssClass="MenuItemHover"
            StaticSelectedStyle-CssClass="MenuItemSelected"
            DynamicMenuItemStyle-CssClass="MenuDynamicItemHover"
            DynamicHoverStyle-CssClass="MenuItemHover"
            StaticSubMenuIndent="0"
            StaticDisplayLevels="1" Orientation="Horizontal" 
                DynamicPopOutImageUrl="~/SitePics/blue-but.gif" 
                StaticPopOutImageUrl="~/SitePics/blue-but.gif" 
                onprerender="mainMenu_PreRender"  >
             <DataBindings>
                <asp:MenuItemBinding DataMember="MenuItem" NavigateUrlField="NavigateUrl"
                TextField="Text" />
            </DataBindings>

            <StaticSelectedStyle CssClass="MenuItemSelected" />
            <StaticMenuItemStyle CssClass="MenuItem" />
            <DynamicHoverStyle CssClass="MenuDynamicItemHover" />
            <DynamicMenuItemStyle CssClass="DynamicMenuItem" />
            <StaticHoverStyle CssClass="MenuItemHover" />
           
        </asp:Menu>
            
   
            </td>
    </tr>
</table > 
<asp:XmlDataSource ID="xmlDataSource" runat="server" XPath="MenuItems/MenuItem"/> 

      <script>
        
          function addClickBehavior(menuTable) {
              alert(menuTable);
              var tbody = menuTable.getElementsByTagName("TBODY")[0];
              var tr = tbody.getElementsByTagName("TR")[0];

              for (var i = 0; i < tr.childNodes.length; i++) {
                  var td = tr.childNodes[i];
                  if (td.tagName && td.tagName.toLowerCase() == 'td') {
                      var anchor = td.getElementsByTagName("A")[0];
                      if (anchor) {

                          var onClick = td.onmouseover;
                          td.onclick =
(function (el, method) {
    return function (evt) {
        method.call(el);
        if (window.event) {
            evt = window.event
        }
        evt.cancelBubble = true;
    };
})(td, onClick);
                          td.onmouseover =
(function (el) {
    return function () {
        Menu_HoverRoot(el);
    };
})(td);
                          //add cursor style
                          anchor.style.cursor = "default";
                          anchor.onclick = function () { return false; };
                          //td.onmouseout = null;
                      }
                  }
              }
          }
          function WebForm_RemoveClassName(element, className) {
              var current = element.className;
              var oldLength = -1;

              if (current) {
                  while (oldLength != current.length) {
                      if (current.substring
(current.length - className.length - 1,
current.length) == ' ' + className) {
                          element.className =
current.substring
(0, current.length - className.length - 1);
                          oldLength = current.length;
                          current = element.className;
                          continue;
                      }
                      if (current == className) {
                          element.className = "";
                          oldLength = current.length;
                          current = element.className;
                          continue;
                      }
                      var index = current.indexOf(' ' + className + ' ');
                      if (index != -1) {
                          element.className =
current.substring
(0, index) +
current.substring
(index + className.length + 2, current.length);
                          oldLength = current.length;
                          current = element.className;
                          continue;
                      }
                      if (current.substring
(0, className.length) == className + ' ') {
                          element.className =
current.substring
(className.length + 1, current.length);
                      }
                      current = element.className;
                      oldLength = current.length;
                  }
              }
          }
          function Menu_HoverRoot(item) {
              var node = (item.tagName.toLowerCase() == "td") ?
item :
item.cells[0];
              var data = Menu_GetData(item);
              if (!data) {
                  return null;
              }
              var nodeTable = WebForm_GetElementByTagName(node, "table");
              if (data.staticHoverClass) {
                  //avoids adding the same class twice

                  nodeTable.hoverClass = data.staticHoverClass;
                  WebForm_AppendToClassName(nodeTable, data.staticHoverClass);

              }
              node = nodeTable.rows[0].cells[0].childNodes[0];
              if (data.staticHoverHyperLinkClass) {

                  node.hoverHyperLinkClass = data.staticHoverHyperLinkClass;
                  WebForm_AppendToClassName
(node, data.staticHoverHyperLinkClass);

              }
              return node;
          }

</script>  