using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using BLLibrary;
using System.Web.UI.WebControls;
using System.Data;

public partial class Controls_VasarDeletedData : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["VasarWasDeleted"] = 0;
    }
    private bool GetVasarDeletedInfo()
    {
        blRequests objblRequests = new blRequests();

        // check oracle connection 

        blRequests objOracle = new blRequests();

        DataTable tblResult = objOracle.GetPatientDataForVasar(ViewState["TZNUmber"].ToString()).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            DateTime EndDate;
            DateTime.TryParse(tblResult.Rows[0]["end_date"].ToString(), out EndDate);
            if(EndDate>DateTime.MinValue && EndDate<DateTime.Today)     //  check end date of vasar restriction 
                return false;

            inpName.Text = tblResult.Rows[0]["contact_name"].ToString();
            inpTZNUmber.Text = tblResult.Rows[0]["id_num"].ToString().Insert(tblResult.Rows[0]["id_num"].ToString().Trim().Length-1,"/");//
            grdResult.DataSource = tblResult;
            grdResult.DataBind();
            btnExit.Visible = tblResult.Rows.Count > 1;
            
            return true;
        }
        else
            return false;
       

    }
    public bool CheckVasarDeleted(string FullTZNumber,long RequestID,out int CheckCode,out string ErrorMessage)
    {
        ViewState["TZNUmber"] = FullTZNumber;
        ViewState["RequestID"] = RequestID;
        blRequests objVasar = new blRequests();
        ErrorMessage = "";
        CheckCode = objVasar.CheckVasarDeletedForRequest(RequestID);
        if (CheckCode == 0)
            return GetVasarDeletedInfo();
        else
        {
            if (CheckCode == 1)   // was deleted by use 
            {
                ErrorMessage = "לא ניתן להמשיך בעבודה הסדירה. הוס\"ר בטול. נא לבטל את כל הדרישות";
            }
            return false;
        }
        //return false;
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        blRequests objOracle = new blRequests();
        objOracle.DeleteVasarForRequest(long.Parse(ViewState["RequestID"].ToString()), Session["UserName"].ToString(), 0);
        Session["VasarWasDeleted"] = 2;
    }
    protected void btnVasarDelete_Click(object sender, EventArgs e)
    {
        blRequests objOracle = new blRequests();
        objOracle.DeleteVasarForRequest(long.Parse(ViewState["RequestID"].ToString()), Session["UserName"].ToString(), 1);
        Session["VasarWasDeleted"] = 1;
        
    }
  
}