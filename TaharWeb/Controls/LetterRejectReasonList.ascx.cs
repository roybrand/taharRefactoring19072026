using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;


public partial class Controls_LetterRejectReasonList : System.Web.UI.UserControl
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
            long RequiestID = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requestid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequiestID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (RequiestID > 0)
            {
                blRequests objblRequests = new blRequests();
                DataTable tblResult = objblRequests.GetResonsForLetter(RequiestID).Tables[0];
                foreach (DataRow myRow in tblResult.Rows)
                {
                    myRow["ReasonDescLetterHTML"] = HttpUtility.HtmlDecode(myRow["ReasonDescLetterHTML"].ToString());
                }

                DataView vResult = new DataView(tblResult);
               
                
                if (vResult.Count > 0)
                {
                    grdResult.DataSource = vResult;
                    grdResult.DataBind();                    
                }
            }
        }

    }
}