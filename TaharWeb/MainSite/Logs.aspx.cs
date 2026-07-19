using BLLibrary;
using DALLibrary.DataSets;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

public partial class MainSite_LogServices : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserName"] == null)
                lblListHeader.Text = "תוקף פג, יש להתחבר מחדש";
            else
            {
                inpFromDate.Text = DateTime.Now.AddDays(-3).ToString("dd/MM/yyyy");
                inpToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                DataTable tblHebService = new DataTable();
                blLogUtility objLogUtility = new blLogUtility();
                tblHebService = objLogUtility.GetHebServices();
                DDLServiceHeb.DataValueField = "RowId";
                DDLServiceHeb.DataTextField = "HebService";
                DDLServiceHeb.DataSource = tblHebService;
                DDLServiceHeb.DataBind();

                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable t = objblSysTablesGeneral.GetUnitForUser(Session["UserName"].ToString()).Tables[0];
                Session["mosadDt"] = t;
                var row = t.NewRow();
                row["UnitDesc"] = "הכל";
                row["UnitCode"] = 0;
                t.Rows.InsertAt(row, 0);
                inpMosadList.DataSource = t;
                inpMosadList.DataBind();

            }
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetData();
        EnableControls(false);
    }

    private void EnableControls(bool v)
    {
        DDLServiceHeb.Enabled = v;
        inpMosadList.Enabled = v;
        inpTZ.Enabled = v;
        dataToDate.Enabled = v;
        dateFromDate.Enabled = v;
        btnSearch.Enabled = v;
        displayAsXML.Enabled = v;
        divResultLog.Visible = !v;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        EnableControls(true);
        inpTZ.Text = string.Empty;
        inpFromDate.Text = DateTime.Now.AddDays(-3).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        inpMosadList.SelectedIndex = -1;
        DDLServiceHeb.SelectedIndex = -1;
    }
    private void GetData()
    {
        blLogUtility objLogUtility = new blLogUtility();

        var LogParams = new DALLibrary.VLogParams() { tz = inpTZ.Text, dateFrom = inpFromDate.Text, dateTo = inpToDate.Text, mosad = inpMosadList.SelectedValue, HebService = IsNotEmpty(DDLServiceHeb.SelectedItem) };

        var dt = objLogUtility.GetvLog(LogParams);

        if (dt.Rows.Count > 0)
        {
            dt.Columns.Add(MosadCol);

            foreach (DataRow dr in dt.Rows)
            {
                try
                {
                    if (inpMosadList.SelectedValue == "0" && dr["MosadCode"] != null)
                        dr["Mosad"] = ((DataTable)Session["mosadDt"]).Select("Mosad=" + dr["MosadCode"])[0].Field<string>("UnitDesc");
                }
                catch { }
            }
            drRepeater.DataSource = dt.AsEnumerable().ToList();
            drRepeater.DataBind();
        }
        else
            noRecords.Visible = true;
    }
    private string ConvertToXML(string json)
    {
        if (displayAsXML.Checked && json != null)
        {
            try
            {
                var xml = XDocument.Load(JsonReaderWriterFactory.CreateJsonReader(
                    Encoding.ASCII.GetBytes(json), new XmlDictionaryReaderQuotas()));
                return SecurityElement.Escape(xml.ToString());
            }
            catch {}
        } 
        return null; 
    }

    private string IsNotEmpty(ListItem selectedItem)
    {
        if (selectedItem.Value == "0" || selectedItem.Value == "")
            return "";
        return selectedItem.Text;
    }
    public DataColumn MosadCol
    {
        get
        {
            var col = new DataColumn("Mosad", typeof(string));
            col.DefaultValue = inpMosadList.SelectedValue == "0" ? "" : inpMosadList.SelectedItem.Text;
            return col;
        }
        set { }
    }


    protected void InitPlusdetails(object sender, ImageClickEventArgs e)
    {
        try
        {
            string id = ((ImageButton)sender).CommandArgument.ToString();

            bool isDeatails = ((ImageButton)sender).CommandName == "plus";

            var dr = new blLogUtility().GetLogDetailsById(int.Parse(id), isDeatails);

            string html = isDeatails ? string.Format(
                @"<b>Source</b><div>{0}</div><b>ErrorCode</b><div>{1}</div><b>Message</b><div>{2}</div><b>TechnicalMessage</b><div>{3}</div><b>TargetSite</b><div>{4}</div><b>StackTrace</b><div>{5}</div>",
            dr["Source"].ToString(),
            dr["ErrorCode"].ToString(),
            dr["Message"].ToString(),
            dr["TechnicalMessage"].ToString(),
            dr["TargetSite"].ToString(),
            dr["StackTrace"].ToString()
            ) :
            string.Format(
                @"<b>Service</b><div>{0}</div><b>Request</b><div>{1}</div><b>Response</b><div>{2}</div>",
            dr["Service"].ToString(),
            ConvertToXML(dr["Request"].ToString()).Replace("\r\n", "<br>"),
            ConvertToXML(dr["Response"].ToString()).Replace("\r\n", "<br>")
            );
            ScriptManager.RegisterStartupScript(this, GetType(), id, string.Format("initLogDetails('{0}','{1}');", ((ImageButton)sender).CommandName +id, html), true);

            //WebBrowser webBrowser = new WebBrowser();
            //HtmlDocument document = webBrowser.Document;
            //document.GetElementById("plus" + id).InnerHtml = html;
        }
        catch(Exception ex)
        {
            
        }
    }
}