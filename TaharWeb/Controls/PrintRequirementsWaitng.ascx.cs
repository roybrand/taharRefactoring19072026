using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequirementsWaitng : System.Web.UI.UserControl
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
            long RequestID = 0, RequesterRowID = 0;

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
            }
            if(Session["RequestIDUpdateDTmMor"]!=null && RequestID==0)
            {
                long.TryParse(Session["RequestIDUpdateDTmMor"].ToString(),out RequestID);
                Session["RequestIDUpdateDTmMor"] = 0;
            }
            if (RequestID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataSet dsResult = objblRequirements.GetRequirementsWaitgForFiles(RequestID);

                DataView vResult = new DataView(dsResult.Tables[0]);
                vResult.Sort = "FullPaceintName";
                //if (Session["MosadType"].ToString().Equals("1"))
                //{
                //    grdResult.Columns[3].HeaderText = "תיק מבוקש";
                //}
                //else
                //    grdResult.Columns[3].HeaderText = "סוג תיק";
                grdResult.DataSource = vResult;
                grdResult.DataBind();
                if (grdResult.Rows.Count > 0)
                {
                    lblFileNotExists.Visible = true;
                    lblFooter.Visible = true;
                }

                


            }
        }
    }
}