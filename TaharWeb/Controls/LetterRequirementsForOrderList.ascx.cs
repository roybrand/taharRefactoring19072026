using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using BLLibrary;
using System.Data;

public partial class Controls_LetterRequirementsForOrderList : System.Web.UI.UserControl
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
            long RequirementID = 0;
            long RequirementMerukazID = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requirementid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequirementID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
                else if (ParamsArray[i].ToLower().IndexOf("requirementmerukazid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequirementMerukazID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (RequirementID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsForOrder(RequirementID).Tables[0]);
                if (Session["MosadType"].ToString().Equals("1"))
                {
                    grdResult.Columns[3].HeaderText = "תיק מבוקש";
                }
                else
                    grdResult.Columns[3].HeaderText = "סוג תיק";
                grdResult.DataSource = vResult;
                grdResult.DataBind();
            }
            else if (RequirementMerukazID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsFromNipukMerukaz(RequirementMerukazID).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
            }

        }

    }
}