using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequirementsListForPay : System.Web.UI.UserControl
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
            long RequestID = 0, PaymentID = 0;
            int RequesterRowID = 0;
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
                if (ParamsArray[i].ToLower().IndexOf("requesterid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequesterRowID = int.Parse(ParamValue[1]);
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

            blRequirements objblRequirements = new blRequirements();
            DataSet dsResult = new DataSet();
            
            if (RequestID > 0)
            {
               
                dsResult = objblRequirements.GetRequirementsForPaymentSingle(RequestID, int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString());

                if (Session["isCreateDTM"].ToString().Equals("1"))
                {
                    Session["isCreateDTM"] = 0;
                    string RequirementsIncludedXML = "<Requirements>";

                    foreach (DataRow myRow in dsResult.Tables[0].Rows)
                    {
                        RequirementsIncludedXML += "<Requirement RequirementID='" + myRow["RequirementID"].ToString() + "' />";
                    }

                    RequirementsIncludedXML += "</Requirements>";

                    if (dsResult.Tables[0].Rows.Count > 0)
                    {


                        MerukazID = objblRequirements.CreateDTM(int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString(), RequirementsIncludedXML, RequesterRowID, 1);
                        Session["CurrentAutoCloseDTM"] = MerukazID;
                        Session["CurrentDTMCode"] = MerukazID;
                        if (Session["DTMComments"] != null)
                        {
                            objblRequirements.UpdateDTMGeneralComments((int)MerukazID, Session["DTMComments"].ToString());
                            Session["DTMComments"] = null;
                        }

                    }
                }
            }
            else if (MerukazID > 0)   // exists DTM
            {
                dsResult = objblRequirements.GetRequirementsForPaymentID( int.Parse(Session["UserMosad"].ToString()), MerukazID);
            }
            if (RequestID > 0 || MerukazID > 0)
            {
                DataView vResult = new DataView(dsResult.Tables[0]);
                grdResult.Columns[9].Visible = dsResult.Tables[1].Rows[0]["PrintPageQty"].ToString().Equals("1");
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
                lblFileNotExists.Visible = false;
                foreach (GridViewRow myRow in grdResult.Rows)
                {
                    Totals += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
                    if (grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1") && dsResult.Tables[2].Rows[0]["isPayForNotExists"].ToString().Equals("1"))
                    {
                        lblFileNotExists.Visible = true;
                        myRow.Cells[5].Text += "<strong>**</strong> - " + grdResult.DataKeys[myRow.RowIndex].Values[2].ToString();
                    }
                }
                lblTotal.Text = Totals.ToString("N");
               
            }
        }

    }
}