using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintRequesterPaymentTypes : System.Web.UI.UserControl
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
            long RequestID = 0;
            long DTMCode = 0;
            long PayReminderMerukazid = 0;
            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requestid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequestID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
                else if (ParamsArray[i].ToLower().IndexOf("dtmcode") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        DTMCode = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
                else if (ParamsArray[i].ToLower().IndexOf("payremindermerukazid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        PayReminderMerukazid = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }   
              
            }
            if (RequestID > 0)
            {
                blRequests objblRequests = new blRequests();
                DataView vResult = new DataView(objblRequests.GetPaymentTypesForLetter(RequestID,int.Parse(Session["UserMosad"].ToString())).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
              
            }
            else if (DTMCode>0)
            {
                blRequests objblRequests = new blRequests();
                DataView vResult = new DataView(objblRequests.GetPaymentTypesForLetterDTM(DTMCode).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
               
            }
            else if (PayReminderMerukazid > 0)
            {
                blRequests objblRequests = new blRequests();
                DataView vResult = new DataView(objblRequests.GetPaymentTypesForLetterpayRemind(PayReminderMerukazid).Tables[0]);
                grdResult.DataSource = vResult;
                grdResult.DataBind();
                
            }
        }

    }
}