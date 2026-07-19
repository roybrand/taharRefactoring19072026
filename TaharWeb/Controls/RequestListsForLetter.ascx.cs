using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;

public partial class Controls_RequestListsForLetter : System.Web.UI.UserControl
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
            int ReminderPackNumber = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("reminderpacknumber") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        ReminderPackNumber = int.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (ReminderPackNumber > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsFromRequirementReminders(ReminderPackNumber).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
            }
        }

    }
}
