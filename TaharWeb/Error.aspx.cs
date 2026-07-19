   using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using BLLibrary;

public partial class SiteErrorPage : System.Web.UI.Page
{
   
    protected System.Web.UI.WebControls.Label lblErrorMessage;
    private void Page_Load(object sender, System.EventArgs e)
    {
        message.Text =  Application["SiteError"].ToString();
    }}
