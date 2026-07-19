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

public partial class Controls_PrintRequestRequirementListFather : System.Web.UI.UserControl
{
    private long _RequestID;

    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        if (_RequestID > 0)
        {
            ViewState["SortOrder"] = "RequirementNumber";
            ViewState["RequestNumber"] = _RequestID;
            GetData();
        }

    }

    private void GetData()
    {
        blRequirements objblRequirements = new blRequirements();
        DataSet dsResult=objblRequirements.GetRequirementsFatherListForRequest(long.Parse(ViewState["RequestNumber"].ToString()));
        ltrRows.Text = "";
        if (dsResult.Tables[0].Rows.Count > 0)
        {
            lblSearchResult.Text = dsResult.Tables[0].Rows.Count + " דרישות לבקשה ";
            foreach (DataRow FatherRow in dsResult.Tables[0].Rows)
            {
                ltrRows.Text += " <br><div> "+
		                "<table class=\"MapFather\" cellspacing=\"0\" align=\"Center\" border=\"1\" style=\"height:20px;width:100%;border-collapse:collapse;\"> "+
			            "<tr class=\"headergrid\" align=\"right\" style=\"height:35px;\">"+
				        "<th align=\"right\" scope=\"col\">דרישה</th><th align=\"right\" scope=\"col\">יחידה</th><th align=\"right\" scope=\"col\">סוג תיק</th>"+
                        "<th align=\"right\" scope=\"col\">סטטוס</th><th align=\"right\" scope=\"col\">סטטוס פנימי</th><th align=\"center\" scope=\"col\">ת. סטטוס</th>"+
                        "<th align=\"center\" scope=\"col\">ת. הזנה</th><th align=\"right\" scope=\"col\">מקליד</th></tr>"+
                        "<tr><td class=\"MapFather\" align=\"right\" style=\"width:50px;\">"+FatherRow["RequirementNumber"].ToString()+"</td>"+
                        "<td class=\"MapFather\" align=\"right\" style=\"width:180px;\">"+FatherRow["UnitDesc"].ToString()+"</td>"+
                        "<td class=\"MapFather\" align=\"right\" style=\"width:150px;\">"+FatherRow["FileTypeDesc"].ToString()+"</td>"+
                        "<td class=\"MapFather\" align=\"right\" style=\"width:80px;\">"+FatherRow["StatusDesc"].ToString()+"</td>"+
                        "<td class=\"MapFather\" align=\"right\" style=\"width:120px;\">"+FatherRow["InnerStatusDesc"].ToString()+"</td>"+
                        "<td class=\"MapFather\" align=\"center\" style=\"width:80px;\">"+DateTime.Parse(FatherRow["UpdateDate"].ToString()).ToString("dd/MM/yyyy")+"</td>"+
                        "<td class=\"MapFather\" align=\"center\" style=\"width:80px;\">"+DateTime.Parse(FatherRow["CreateDate"].ToString()).ToString("dd/MM/yyyy")+"</td>"+
                        "<td class=\"MapFather\" align=\"right\">" + FatherRow["UpdateUserName"].ToString() + "</td></tr></table></div>";
                DataRow[] ChildRows = dsResult.Tables[1].Select("RequirementParentID="+FatherRow["RequirementID"].ToString());
                if (ChildRows.Length > 0)
                {
                    ltrRows.Text += "<div class=\"HeaderPass\" style=\"font-size:14px\">תתי דרישות</div>";
                    ltrRows.Text += "<div> " +
                      "<table class=\"MapFather\" cellspacing=\"0\" align=\"Center\" border=\"1\" style=\"height:20px;width:100%;border-collapse:collapse;\"> " +
                      "<tr class=\"headergrid\" align=\"right\" style=\"height:35px;\">" +
                      "<th align=\"right\" scope=\"col\">דרישה</th><th align=\"right\" scope=\"col\">יחידה</th><th align=\"right\" scope=\"col\">סוגי מסמכים</th>" +
                        // "<th align=\"right\" scope=\"col\">גורם מטפל</th>
                      "<th align=\"center\" scope=\"col\">ת. כניסה</th>" +
                      "<th align=\"center\" scope=\"col\">ת. יציאה</th>";
                     // "<th align=\"right\" scope=\"col\">סטטוס פנימי</th><th align=\"right\" scope=\"col\">קבלה</th></tr>";
                    for (int i = 0; i < ChildRows.Length; i++)
                    {
                        DateTime FromDate, ToDate;
                        DateTime.TryParse(ChildRows[i]["FileFromDate"].ToString(),out FromDate);
                        DateTime.TryParse(ChildRows[i]["FileToDate"].ToString(),out ToDate);
                        string strFromdate,strToDate;
                        strFromdate=FromDate>DateTime.MinValue?FromDate.ToString("dd/MM/yyyy") :"";
                         strToDate=ToDate>DateTime.MinValue?ToDate.ToString("dd/MM/yyyy") :"";


                         ltrRows.Text += "<tr><td class=\"MapFather\" align=\"right\" style=\"width:50px;\">" + ChildRows[i]["RequirementNumber"].ToString() + "</td>" +
                       "<td class=\"MapFather\" align=\"right\" style=\"width:180px;\">" + ChildRows[i]["UnitDesc"].ToString() + "</td>" +
                       "<td class=\"MapFather\" align=\"right\" >" + ChildRows[i]["FullFileTypeDesc"].ToString() + "</td>" +
                             // "<td class=\"MapFather\" align=\"right\" style=\"width:80px;\">" + ChildRows[i]["WorkerName"].ToString() + "</td>" +

                       "<td class=\"MapFather\" align=\"center\" style=\"width:80px;\">" + strFromdate + "</td>" +
                       "<td class=\"MapFather\" align=\"center\" style=\"width:80px;\">" + strToDate + "</td>";
                    //   "<td class=\"MapFather\" align=\"right\" style=\"width:120px;\">" + ChildRows[i]["InnerStatusDesc"].ToString() + "</td>" +
                     //  "<td class=\"MapFather\" align=\"right\">" + ChildRows[i]["KabalNumber"].ToString() + "</td></tr>";
                    }
                    ltrRows.Text += "</table></div>";
                }
            }


        }
        else
        {
            lblSearchResult.Text = "אין דרישות לבקשה";

        }
    }
}