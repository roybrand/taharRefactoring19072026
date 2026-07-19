using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Controls_PsycoRestrictionMessage : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["isPsycRestriction"] != null)
        //    lblMessagePsyc.Visible = Session["isPsycRestriction"].ToString().Equals("1");
        //else
        //    lblMessagePsyc.Visible = false;
    }
    public void SetisPsyhoRestriction(bool isPsycho)
    {
        lblMessagePsyc.Visible = isPsycho;
    }
}