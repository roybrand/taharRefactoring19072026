using System;
using BLLibrary;
using System.Data;

public partial class Controls_PacientClaims : System.Web.UI.UserControl
{
    public string claimId { get; set; }


    protected void Page_Load(object sender, EventArgs e)
    {
    }


    public void GetClimesHistory(string claimId)
    {
        
        var bl = new blFDClaimsManage();

        DataView vResult = 
            new DataView(bl.GetStatusHistoryByClaimId(claimId));

        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.Rows.Count == 0)
        {
            lblMessage.CssClass = "NewsHeadUrgen";
            lblMessage.Text = "אין היסטוריה סטטוסים להצגה";
        }
        else
        {
            lblMessage.CssClass = "NewsHead";
            lblMessage.Text = " היסטוריה סטטוסים של תביעה  " + claimId;

        }
       
    }

}
