using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_RequirementAutoChangeStatus : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }

    private void FormInit()
    {
        
    }
    private void GetInnerStatuses()
    {
        blRequirements objblRequirements = new blRequirements();
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCasheManage.GetUnits();
        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
        vMosdot.RowFilter = "Mosad=" + Session["UserMosad"].ToString();
        string MosadType="מ";
        if (vMosdot.Count > 0)
        {
            MosadType = vMosdot[0]["MahozOrBeitHolim"].ToString();
        }
        BindDataUtils.BuildComboBoxWithOption(objblRequirements.GetRequirementInnerStatAutoChange(MosadType).Tables[0], inpChangeInnerStatus, "ToInnerStatus", "ToStatusDesc", "ToStatusDesc", "", "בחר מצב");
        if (inpChangeInnerStatus.Items.Count > 1)
        {
            lblChangeInnerStatus.Visible = true;
            inpChangeInnerStatus.Visible = true;
            if (MosadType.Equals("מ"))
            {
                try
                {
                    inpChangeInnerStatus.SelectedIndex = -1;
                    inpChangeInnerStatus.Items.FindByValue("103").Selected = true;
                }
                catch
                {
                   
                }
            }
           

        }
        else
        {
            lblChangeInnerStatus.Visible = false;
            inpChangeInnerStatus.Visible = false;
        }
    }

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        lblError.Visible = false;
        if (inpChangeInnerStatus.SelectedIndex == 0 && inpYesNo.SelectedValue.Equals("1"))
        {
            lblError.Visible = true;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ViewWin", "ViewWinAutoClose();", true);
            
        }
        else
        {
            blRequirements objReq = new blRequirements();
            objReq.UpdateDTMCloseStatus(int.Parse(inpYesNo.SelectedValue), int.Parse(inpChangeInnerStatus.SelectedValue), Session["UserName"].ToString(), int.Parse(ViewState["DTmCode"].ToString()));
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CloseWin", "CloseWinAutoClose();", true);
        }
    }
    public void SetDTMCode(int DTmCode)
    {
        GetInnerStatuses();
        ViewState["DTmCode"] = DTmCode;
    }
    public void SetDefaultIFExists(int AutoCloseStatus, int ChangeToAutoStatus)
    {
        if (AutoCloseStatus == 1)
            inpYesNo.SelectedIndex = 0;

        inpChangeInnerStatus.SelectedIndex = -1;
        try
        {
            inpChangeInnerStatus.Items.FindByValue(ChangeToAutoStatus.ToString()).Selected = true;
        }
        catch 
        {
            inpChangeInnerStatus.SelectedIndex = 0;
        }
        
    }
}