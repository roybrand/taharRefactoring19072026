using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequirementsDTMForPayHosp : System.Web.UI.UserControl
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
            divGrid.Visible = false;
        }
        else
        {
            divGrid.Visible = true;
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
            int RequestID = 0;
            long MerukazID = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requestid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequestID = int.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
                else
                    if (ParamsArray[i].ToLower().IndexOf("dtmcode") > -1)
                    {
                        string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                        try
                        {
                            MerukazID = long.Parse(ParamValue[1]);
                        }
                        catch
                        {

                        }
                    }
            }
            DataSet dsResult=new DataSet();
            blRequirements objblRequirements = new blRequirements();
            if (RequestID > 0)
            {
                dsResult = objblRequirements.GetRequirementsForDTMPaymentHosp(RequestID, int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString());
            }
            else if (MerukazID > 0)   // exists DTM
            {
                dsResult = objblRequirements.GetRequirementsForPaymentID(int.Parse(Session["UserMosad"].ToString()), MerukazID);
            }
           if (RequestID > 0 || MerukazID > 0)
           {
                DataView vResult = new DataView(dsResult.Tables[0]);
                // grdResult.Columns[6].Visible = dsResult.Tables[1].Rows[0]["PrintPageQty"].ToString().Equals("1");
                vResult.Sort = "FullPaceintName";
              
                grdResult.DataSource = vResult;
                grdResult.DataBind();

                decimal Totals = 0;
                lblFileNotExists.Visible = false;
                foreach (GridViewRow myRow in grdResult.Rows)
                {
                    Totals += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
                    //if (grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1") && dsResult.Tables[2].Rows[0]["isPayForNotExists"].ToString().Equals("1"))
                    //{
                    //    lblFileNotExists.Visible = true;
                    //    myRow.Cells[3].Text += "<strong>**</strong> - " + grdResult.DataKeys[myRow.RowIndex].Values[2].ToString();
                    //}
                }
                lblTotal.Text = Totals.ToString("N");

            }
        }

    }
}