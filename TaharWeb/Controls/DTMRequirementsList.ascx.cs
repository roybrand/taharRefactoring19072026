using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using BLLibrary;
using System.Data;

public partial class Controls_DTMRequirementsList : System.Web.UI.UserControl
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
        if (Request["ParamsList"] != null)
        {
            char[] delimiter = new char[1] { ';' };
            string[] ParamsArray = Request["ParamsList"].Split(delimiter);
            long DTMID = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("dtmcode") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        DTMID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (DTMID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsListForDTM(DTMID).Tables[1]);
                vResult.Sort = "FullPaceintName";
                if (Session["MosadType"].ToString().Equals("1"))
                {
                    grdResult.Columns[8].HeaderText = "תיק מבוקש";
                }
                else
                    grdResult.Columns[8].HeaderText = "סוג תיק";
                grdResult.DataSource = vResult;
                grdResult.DataBind();
                decimal Totals = 0;
                lblFileNotExists.Visible = false;
                foreach (GridViewRow myRow in grdResult.Rows)
                {
                    Totals += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
                    if (grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1"))
                    {
                        lblFileNotExists.Visible = true;
                        myRow.Cells[8].Text += "<strong>**</strong> - " + grdResult.DataKeys[myRow.RowIndex].Values[2].ToString();
                    }
                }
                lblTotal.Text = Totals.ToString("N");
            }
        }

    }
}