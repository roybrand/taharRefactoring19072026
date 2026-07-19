using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_LetterBirthDayData : System.Web.UI.UserControl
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
            ltrLettterData.Text = "";
        }
        else
        {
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
            }
            ltrLettterData.Text = "";
            if (RequirementID > 0)
            {
                blRequirements objblRequirements = new blRequirements();
                DataTable tblResult = objblRequirements.GetBirthData(RequirementID).Tables[0];
                if (tblResult.Rows.Count > 0)
                {
                    ltrLettterData.Text = "<table width=230px>";
                    ltrLettterData.Text += "<tr><td style=\"width:15px;font-size:25px;font-weight:bold\" valign=bottom >*</td>" +
                                          "<td style=\"height:30px;width:70px\" valign=middle class=\"MapFather\">תאריך לידה:</td>" +
                                          "<td valign=middle  class=\"MapFather\">"+DateTime.Parse(tblResult.Rows[0]["BirthDate"].ToString()).ToString("dd/MM/yyyy")+"</td></tr>";
          
                    string Height = tblResult.Rows[0]["Height"].ToString();
                    string BirthTime = tblResult.Rows[0]["FullBirthTime"].ToString().Length > 6 ? DateTime.Parse(tblResult.Rows[0]["FullBirthTime"].ToString()).ToString("HH:mm") : "";
                    string Weight = tblResult.Rows[0]["Weight"].ToString();

                    if (Height.Length > 1 && Utils.IsDecimal(Height))
                        ltrLettterData.Text += "<tr><td style=\"width:15px;font-size:25px;font-weight:bold\" valign=bottom >*</td>" +
                                          "<td style=\"height:30px;\" valign=middle class=\"MapFather\">גובה:</td>" +
                                          "<td valign=middle  class=\"MapFather\">"+Height+" ס''מ </td></tr>";
          
                    if (Weight.Length > 1 && Utils.IsDecimal(Weight))
                        ltrLettterData.Text += "<tr><td style=\"width:15px;font-size:25px;font-weight:bold\" valign=bottom >*</td>" +
                                          "<td style=\"height:30px;\" valign=middle class=\"MapFather\">משקל:</td>" +
                                          "<td valign=middle  class=\"MapFather\">"+Weight+" גר' </td></tr>";

                    if (BirthTime.Length > 0)
                        ltrLettterData.Text += "<tr><td style=\"width:15px;font-size:25px;font-weight:bold\" valign=bottom >*</td>" +
                                          "<td style=\"height:30px;\" valign=middle class=\"MapFather\">שעת לידה:</td>" +
                                          "<td valign=middle  class=\"MapFather\">"+BirthTime+"</td></tr>";

                    ltrLettterData.Text += "</table>";
                }
       
                
            }
        }

    }
  
}