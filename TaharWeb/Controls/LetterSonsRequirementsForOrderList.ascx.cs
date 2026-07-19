using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_LetterSonsRequirementsForOrderList : System.Web.UI.UserControl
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
            int GoremType = 0;
            int GoremCode = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requirementparentid") > -1)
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
                if (ParamsArray[i].ToLower().IndexOf("goremtype") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        GoremType = int.Parse(ParamValue[1]);

                    }
                    catch
                    {

                    }
                }
                if (ParamsArray[i].ToLower().IndexOf("goremcode") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        GoremCode = int.Parse(ParamValue[1]);

                    }
                    catch
                    {

                    }
                }
            }
            if (RequirementID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsSonsForOrder(RequirementID,GoremType,GoremCode).Tables[0]);
              
                grdResult.DataSource = vResult;
                grdResult.DataBind();
            }
            else if (RequirementMerukazID > 0)  //  need to change for sons requirements
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsFromNipukMerukaz(RequirementMerukazID).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
            }

        }

    }
}