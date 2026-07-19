using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequirementsListForPayReminder : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        bool isPreview = Request["isTest"] != null ? true : false;
        if (isPreview)
        {
            tblTest.Visible = true;
            grdResult.Visible = false;
        }
        else
        {
            tblTest.Visible = false;
            BuildData();
        }

    }
    private void BuildData()
    {
        if (Request["ParamsList"] != null || Request["ismulti"] != null)
        {
            char[] delimiter = new char[1] { ';' };
            string[] ParamsArray;
             if(Request["ismulti"]!=null)
                ParamsArray = Session["ParamsListMulti"].ToString().Split(delimiter);
            else
                 ParamsArray = Request["ParamsList"].Split(delimiter);
            int PayReminderMerukazID = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("payremindermerukazid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        PayReminderMerukazID = int.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (PayReminderMerukazID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataSet dsResult = objblRequirements.GetRequirementsForPaymentReminder(PayReminderMerukazID,int.Parse(Session["UserMosad"].ToString()));
                DataView vResult = new DataView(dsResult.Tables[0]);
                vResult.Sort = "FullPaceintName";

                if (Session["MosadType"].ToString().Equals("1"))
                {
                    grdResult.Columns[5].HeaderText = "תיק מבוקש";
                }
                else
                    grdResult.Columns[5].HeaderText = "סוג תיק";
                grdResult.DataSource = vResult;
                grdResult.DataBind();
                decimal Totals = 0;

                foreach (GridViewRow myRow in grdResult.Rows)
                {
                    Totals += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
                }
                lblTotal.Text = Totals.ToString("N");
            }
        }

    }
}