using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using DALLibrary;
using System.Web;

    public class PageBuilding:Page
    {
       
        /// <summary>
        /// Bind data from sys tables to dropdown lists and list boxes
        /// </summary>
        /// <param name="CurrentPage"></param>
        /// <param name="mDS"></param>
        public static void BindCombosAndListsToPage(UpdatePanel CurrentPage, DataSet mDS)
        {
            foreach (DataTable DptTable in mDS.Tables)
            {
                object Tempobj = CurrentPage.ContentTemplateContainer.FindControl("inp" + DptTable.TableName);
                if (Tempobj != null)
                {
                    switch (Tempobj.GetType().ToString())
                    {
                        case "System.Web.UI.WebControls.DropDownList":
                            DropDownList TempDrop = (DropDownList)Tempobj;
                            
                                TempDrop.Items.Clear();
                                if (DptTable.Rows.Count > 0)
                                {
                                    if (DptTable.Rows[0]["isChoice"].ToString().Equals("1"))
                                        BindDataUtils.BuildComboBoxWithOption(DptTable, TempDrop, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "", DptTable.Rows[0]["ChooseWord"].ToString());
                                    else
                                        BindDataUtils.BuildComboBox(DptTable, TempDrop, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "");
                                }
                            
                            break;
                        case "System.Web.UI.WebControls.ListBox":
                            ListBox TempList = (ListBox)Tempobj;
                           
                                TempList.Items.Clear();
                                if (DptTable.Rows.Count > 0)
                                {
                                    if (DptTable.Rows[0]["isChoice"].ToString().Equals("1"))
                                        BindDataUtils.BuildListWithOption(DptTable, TempList, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "", DptTable.Rows[0]["ChooseWord"].ToString());
                                    else
                                        BindDataUtils.BuildListBox(DptTable, TempList, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "");
                                }
                            
                            break;
                        case "AjaxControlToolkit.ComboBox":
                            AjaxControlToolkit.ComboBox TempCombo = (AjaxControlToolkit.ComboBox)Tempobj;

                            TempCombo.Items.Clear();
                            if (DptTable.Rows.Count > 0)
                            {
                                if (DptTable.Rows[0]["isChoice"].ToString().Equals("1"))
                                    BindDataUtils.BuildAjaxComboBoxWithOption(DptTable, TempCombo, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "", DptTable.Rows[0]["ChooseWord"].ToString());
                                else
                                    BindDataUtils.BuildAjaxComboBox(DptTable, TempCombo, DptTable.Columns[0].ColumnName, DptTable.Columns[1].ColumnName, "", "");
                            }

                            break;
                        default: break;
                    }
                }
            }
        }
        /// <summary>
        /// Bind Data to fields from tables
        /// </summary>
        /// <param name="CurrentPage"></param>
        /// <param name="PageName"></param>
        /// <param name="isRowExists"></param>
        /// <param name="isWritable"></param>
        /// <param name="dsResult"></param>

        public static void SetFieldsDataOnPage(UpdatePanel CurrentPage, string PageName, bool isRowExists, bool isWritable, DataRow DataResultRow)
        {
            DataTable FieldsToPage = GetFieldsForPage(PageName);
            if (FieldsToPage.Rows.Count > 0)
            {
                for (int i = 0; i < FieldsToPage.Rows.Count; i++)
                {
                    object TemplblObj = CurrentPage.FindControl("lbl" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    object TempInputObj = CurrentPage.FindControl("inp" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    //if field label exists
                    #region Field Title
                    if (TemplblObj != null)
                    {
                        Label TempLbl = (Label)TemplblObj;
                        if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                        {
                            TempLbl.Visible = true;
                            TempLbl.Text = FieldsToPage.Rows[i]["FieldName"].ToString();

                           
                            TempLbl.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                            if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1"))
                                TempLbl.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                            TempLbl.Visible = false;
                    }
                    #endregion
                    //check type of input field
                    if (TempInputObj != null)
                    {

                        switch (TempInputObj.GetType().ToString())
                        {
                            // for text input field
                            #region TextBox
                            case "System.Web.UI.WebControls.TextBox":
                                TextBox TempTxt = (TextBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempTxt.ReadOnly = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("1") || !isWritable;
                                    TempTxt.Visible = true;
                                    try
                                    {
                                        TempTxt.Text = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim();
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                TempTxt.Text = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();

                                                if (TempTxt.Text.Length > 10)
                                                {
                                                    //format if date
                                                    DateTime Result;
                                                    DateTime.TryParse(TempTxt.Text, out Result);
                                                    if (Result != DateTime.MinValue)
                                                        TempTxt.Text = Result.ToString("dd/MM/yyyy");
                                                }
                                                TempTxt.ReadOnly = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 0 || !isWritable;
                                            }
                                        }
                                        
                                    }
                                    catch
                                    { TempTxt.Text = ""; }
                                    TempTxt.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    if (TemplblObj == null)
                                        TempTxt.ReadOnly = true;
                                }
                                else 
                                    TempTxt.Visible = false;
                                
                                break;
                            #endregion
                            //for check box
                            #region CheckBox
                            case "System.Web.UI.WebControls.CheckBox":
                                CheckBox TempChk = (CheckBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempChk.Visible = true;
                                    TempChk.Text = "";
                                    TempChk.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    TempChk.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    try
                                    {
                                        TempChk.Checked = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Equals("1") ? true : false;
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                string strCheck = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                TempChk.Checked = strCheck.Equals("1") ? true : false;
                                                TempChk.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1 && isWritable;
                                            }
                                        }
                                        if (!TempChk.Enabled)   // chenge to lable 
                                        {
                                            object objchkLable = CurrentPage.FindControl("lblchk" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                                            Label chkLable = (Label)objchkLable;
                                            if (chkLable != null)
                                            {
                                                TempChk.Visible = false;
                                                chkLable.Text = TempChk.Checked ? "√" : "";
                                            }

                                        }
                                    }
                                    catch
                                    { TempChk.Visible = false; }

                                }
                                else
                                    TempChk.Visible = false;
                               
                                break;
                            #endregion
                            //for drop down list
                            #region DropDownList
                            case "System.Web.UI.WebControls.DropDownList":
                                DropDownList TempDrop = (DropDownList)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempDrop.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempDrop.Visible = true;
                                    TempDrop.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempDrop.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempDrop.SelectedIndex = -1;
                                                try
                                                {
                                                    TempDrop.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempDrop.SelectedIndex = 0;
                                                }
                                               
                                            }
                                            if (isRowExists)
                                            {
                                                if(DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempDrop.SelectedIndex = -1;
                                                        try
                                                        {
                                                            if(TempDrop.Items.FindByValue(strValue)!=null)
                                                                TempDrop.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempDrop.SelectedIndex = 0;
                                                        }

                                                    }
                                                    TempDrop.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1 && isWritable;
                                                }
                                            }
                                        }
                                        
                                    }
                                    catch
                                    { TempDrop.Visible = false; }
                                }
                                else
                                    TempDrop.Visible = false;
                                
                                break;
                            #endregion
                            //for list box
                            #region ListBox
                            case "System.Web.UI.WebControls.ListBox":
                                ListBox TempList = (ListBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempList.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempList.Visible = true;
                                    TempList.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempList.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempList.SelectedIndex = -1;
                                                try
                                                {
                                                    TempList.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempList.SelectedIndex = 0;
                                                }
                                                
                                            }
                                            if (isRowExists)
                                            {
                                                if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempList.SelectedIndex = -1;
                                                        try
                                                        {
                                                            TempList.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempList.SelectedIndex = 0;
                                                        }


                                                    }
                                                    TempList.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1 && isWritable;
                                                }
                                            }
                                        }
                                                                             
                                    }
                                    catch
                                    { TempList.Visible = false; }
                                }
                                else
                                    TempList.Visible = false;
                               
                                break;
                            #endregion
                            #region AjaxControlToolkit.ComboBox
                            case "AjaxControlToolkit.ComboBox":
                                AjaxControlToolkit.ComboBox TempList1 = (AjaxControlToolkit.ComboBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempList1.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempList1.Visible = true;
                                    TempList1.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempList1.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempList1.SelectedIndex = -1;
                                                try
                                                {
                                                    TempList1.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempList1.SelectedIndex = 0;
                                                }

                                            }
                                            if (isRowExists)
                                            {
                                                if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempList1.SelectedIndex = -1;
                                                        try
                                                        {
                                                            TempList1.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempList1.SelectedIndex = 0;
                                                        }


                                                    }
                                                    TempList1.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1 && isWritable;
                                                }
                                            }
                                        }

                                    }
                                    catch
                                    { TempList1.Visible = false; }
                                }
                                else
                                    TempList1.Visible = false;

                                break;
                            #endregion
                            //for readonly text
                            #region Label for Readonly
                            case "System.Web.UI.WebControls.Label":
                                Label Templbl = (Label)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    Templbl.Visible = true;
                                    Templbl.Text = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim();
                                    try
                                    {
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                Templbl.Text = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                //format if date
                                                if (Templbl.Text.Length > 10)
                                                {
                                                    DateTime Result;

                                                    DateTime.TryParse(Templbl.Text, out Result);
                                                    if (Result != DateTime.MinValue)
                                                        Templbl.Text = Result.ToString("dd/MM/yyyy");
                                                }
                                            }
                                          

                                        }
                                        
                                    }
                                    catch
                                    {  }
                                    Templbl.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();

                                }
                                else
                                    Templbl.Visible = false;
                                break;
                            #endregion
                            default: break;
                        }

                    }
                }

            }
        }
        /// <summary>
        /// get fields list from general fields table
        /// </summary>
        /// <param name="PageName"></param>
        
        /// <returns></returns>
        private static DataTable GetFieldsForPage(string PageName)
        {
            dlSysTablesGeneral objSysTablesGeneral = new dlSysTablesGeneral();
            return objSysTablesGeneral.GetFieldsForPage(PageName).Tables[0];

        }


        public static void SetFieldsDataOnPage(Page CurrentPage, string PageName, bool isRowExists, bool isWritable, DataRow DataResultRow)
        {
            DataTable FieldsToPage = GetFieldsForPage(PageName);
            if (FieldsToPage.Rows.Count > 0)
            {
                for (int i = 0; i < FieldsToPage.Rows.Count; i++)
                {
                    object TemplblObj = CurrentPage.FindControl("lbl" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    object TempInputObj = CurrentPage.FindControl("inp" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    //if field label exists
                    #region Field Title
                    if (TemplblObj != null)
                    {
                        Label TempLbl = (Label)TemplblObj;
                        if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                        {
                            TempLbl.Visible = true;
                            TempLbl.Text = FieldsToPage.Rows[i]["FieldName"].ToString();


                            TempLbl.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                            if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1"))
                                TempLbl.ForeColor = System.Drawing.Color.Red;
                        }
                        else
                            TempLbl.Visible = false;
                    }
                    #endregion
                    //check type of input field
                    if (TempInputObj != null)
                    {

                        switch (TempInputObj.GetType().ToString())
                        {
                            // for text input field
                            #region TextBox
                            case "System.Web.UI.WebControls.TextBox":
                                TextBox TempTxt = (TextBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempTxt.ReadOnly = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("1") || !isWritable;
                                    TempTxt.Visible = true;
                                    try
                                    {
                                        TempTxt.Text = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim();
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                TempTxt.Text = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();

                                                if (TempTxt.Text.Length > 10)
                                                {
                                                    //format if date
                                                    DateTime Result;
                                                    DateTime.TryParse(TempTxt.Text, out Result);
                                                    if (Result != DateTime.MinValue)
                                                        TempTxt.Text = Result.ToString("dd/MM/yyyy");
                                                }
                                                TempTxt.ReadOnly = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 0;
                                            }
                                        }

                                    }
                                    catch
                                    { TempTxt.Text = ""; }
                                    TempTxt.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    if (TemplblObj == null)
                                        TempTxt.ReadOnly = true;
                                }
                                else
                                    TempTxt.Visible = false;

                                break;
                            #endregion
                            //for check box
                            #region CheckBox
                            case "System.Web.UI.WebControls.CheckBox":
                                CheckBox TempChk = (CheckBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempChk.Visible = true;
                                    TempChk.Text = "";
                                    TempChk.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    TempChk.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    try
                                    {
                                        TempChk.Checked = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Equals("1") ? true : false;
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                string strCheck = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                TempChk.Checked = strCheck.Equals("1") ? true : false;
                                                TempChk.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1;
                                            }
                                        }
                                        if (!TempChk.Enabled)   // chenge to lable 
                                        {
                                            object objchkLable = CurrentPage.FindControl("lblchk" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                                            Label chkLable = (Label)objchkLable;
                                            if (chkLable != null)
                                            {
                                                TempChk.Visible = false;
                                                chkLable.Text = TempChk.Checked ? "√" : "";
                                            }

                                        }
                                    }
                                    catch
                                    { TempChk.Visible = false; }

                                }
                                else
                                    TempChk.Visible = false;

                                break;
                            #endregion
                            //for drop down list
                            #region DropDownList
                            case "System.Web.UI.WebControls.DropDownList":
                                DropDownList TempDrop = (DropDownList)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempDrop.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempDrop.Visible = true;
                                    TempDrop.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempDrop.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempDrop.SelectedIndex = -1;
                                                try
                                                {
                                                    TempDrop.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempDrop.SelectedIndex = 0;
                                                }

                                            }
                                            if (isRowExists)
                                            {
                                                if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempDrop.SelectedIndex = -1;
                                                        try
                                                        {
                                                            TempDrop.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempDrop.SelectedIndex = 0;
                                                        }

                                                    }
                                                    TempDrop.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1;
                                                }
                                            }
                                        }

                                    }
                                    catch
                                    { TempDrop.Visible = false; }
                                }
                                else
                                    TempDrop.Visible = false;

                                break;
                            #endregion
                            //for list box
                            #region ListBox
                            case "System.Web.UI.WebControls.ListBox":
                                ListBox TempList = (ListBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempList.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempList.Visible = true;
                                    TempList.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempList.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempList.SelectedIndex = -1;
                                                try
                                                {
                                                    TempList.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempList.SelectedIndex = 0;
                                                }

                                            }
                                            if (isRowExists)
                                            {
                                                if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempList.SelectedIndex = -1;
                                                        try
                                                        {
                                                            TempList.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempList.SelectedIndex = 0;
                                                        }


                                                    }
                                                    TempList.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1;
                                                }
                                            }
                                        }

                                    }
                                    catch
                                    { TempList.Visible = false; }
                                }
                                else
                                    TempList.Visible = false;

                                break;
                            #endregion
                            #region AjaxControlToolkit.ComboBox
                            case "AjaxControlToolkit.ComboBox":
                                AjaxControlToolkit.ComboBox TempList1 = (AjaxControlToolkit.ComboBox)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    TempList1.Enabled = FieldsToPage.Rows[i]["isReadOnly"].ToString().Equals("0") && isWritable;
                                    TempList1.Visible = true;
                                    TempList1.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();
                                    try
                                    {
                                        if (TempList1.Items.Count > 0)
                                        {
                                            if (FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim().Length > 0)
                                            {
                                                TempList1.SelectedIndex = -1;
                                                try
                                                {
                                                    TempList1.Items.FindByValue(FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim()).Selected = true;
                                                }
                                                catch
                                                {
                                                    TempList1.SelectedIndex = 0;
                                                }

                                            }
                                            if (isRowExists)
                                            {
                                                if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                                {
                                                    string strValue = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                    if (strValue.Trim().Length > 0)
                                                    {
                                                        TempList1.SelectedIndex = -1;
                                                        try
                                                        {
                                                            TempList1.Items.FindByValue(strValue).Selected = true;
                                                        }
                                                        catch
                                                        {
                                                            TempList1.SelectedIndex = 0;
                                                        }


                                                    }
                                                    TempList1.Enabled = int.Parse(FieldsToPage.Rows[i]["isWritableAfterUpdate"].ToString()) == 1;
                                                }
                                            }
                                        }

                                    }
                                    catch
                                    { TempList1.Visible = false; }
                                }
                                else
                                    TempList1.Visible = false;

                                break;
                            #endregion
                            //for readonly text
                            #region Label for Readonly
                            case "System.Web.UI.WebControls.Label":
                                Label Templbl = (Label)TempInputObj;
                                if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                {
                                    Templbl.Visible = true;
                                    Templbl.Text = FieldsToPage.Rows[i]["DefaultValue"].ToString().Trim();
                                    try
                                    {
                                        if (isRowExists)
                                        {
                                            if (DataResultRow.Table.Columns.Contains(FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()))
                                            {
                                                Templbl.Text = DataResultRow[FieldsToPage.Rows[i]["RealFieldName"].ToString().Trim()].ToString().Trim();
                                                //format if date
                                                if (Templbl.Text.Length > 10)
                                                {
                                                    DateTime Result;

                                                    DateTime.TryParse(Templbl.Text, out Result);
                                                    if (Result != DateTime.MinValue)
                                                        Templbl.Text = Result.ToString("dd/MM/yyyy");
                                                }
                                            }


                                        }

                                    }
                                    catch
                                    { }
                                    Templbl.ToolTip = FieldsToPage.Rows[i]["ToolTip"].ToString();

                                }
                                else
                                    Templbl.Visible = false;
                                break;
                            #endregion
                            default: break;
                        }

                    }
                }

            }
        }
        /// <summary>
        /// Check Fields on Page before db update 
        /// </summary>
        /// <param name="CurrentPage"></param>
        /// <param name="PageName"></param>
        
        /// <param name="tmpTargetRow"></param>
        /// <returns></returns>
        ///
        public static string CheckFieldsForPage(UpdatePanel CurrentPage, string PageName, DataRow tmpTargetRow)
        {
            string ErrorMessage = "";
            DataTable FieldsToPage = GetFieldsForPage(PageName);
            if (FieldsToPage.Rows.Count > 0)
            {
                for (int i = 0; i < FieldsToPage.Rows.Count; i++)
                {
                    object TmpInputObj = CurrentPage.FindControl("inp" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    object TempLblObj = CurrentPage.FindControl("lbl" + FieldsToPage.Rows[i]["FieldCode"].ToString());
                    bool isError = false;
                    //check type of input field
                    if (TmpInputObj != null)
                    {
                        switch (TmpInputObj.GetType().ToString())
                        {
                            // for text input field
                            #region Check TextBox
                            case "System.Web.UI.WebControls.TextBox":
                                TextBox TempTxt = (TextBox)TmpInputObj;
                                Label TemptxtLabel = (Label)TempLblObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1"))
                                {
                                    if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                    {
                                        if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1") || isRequiredFromField(FieldsToPage.Rows[i], CurrentPage))
                                        {
                                            if (TempTxt.Text.Trim().Length == 0 && TempTxt.Enabled)
                                            {
                                                isError = true;
                                                if (TemptxtLabel != null)
                                                    ErrorMessage += " לא הוזן ערך לשדה חובה בשם: " + TemptxtLabel.Text.Trim()+"<br/>";
                                                else
                                                    ErrorMessage += "חסר תאור שדה" +"<br/>";
                                            }
                                        }

                                        //if not legal value for the field
                                        if (!isError)
                                        {
                                            if (!SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), TempTxt.Text, TempTxt.MaxLength, tmpTargetRow))
                                            {
                                                if (TemptxtLabel != null)
                                                    ErrorMessage += "  הוזן ערך לא חוקי לשדה בשם: " + TemptxtLabel.Text.Trim() + "<br/>";
                                                else
                                                    ErrorMessage += "  הוזן ערך לא חוקי : " + "<br/>";
                                            }
                                        }
                                    }
                                }
                                    break;
                                
                            #endregion
                            //for check box
                            #region Check CheckBox
                            case "System.Web.UI.WebControls.CheckBox":
                                CheckBox TempChk = (CheckBox)TmpInputObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1"))
                                {
                                    string txtValue = TempChk.Checked ? "1" : "0";
                                    SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), txtValue, 0, tmpTargetRow);
                                }
                                break;
                            #endregion
                            // for text input field
                            #region DropDown
                            case "System.Web.UI.WebControls.DropDownList":
                                DropDownList TempDrop = (DropDownList)TmpInputObj;
                                Label TempDropLabel = (Label)TempLblObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1") )
                                {
                                    if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                        if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1") || isRequiredFromField(FieldsToPage.Rows[i], CurrentPage))
                                        {
                                            if ((TempDrop.SelectedValue.Trim().Equals("0") || TempDrop.SelectedValue.Trim().Equals(";")) && TempDrop.Enabled)
                                            {
                                                ErrorMessage += " לא נבחר ערך לשדה חובה בשם: " + TempDropLabel.Text.Trim() + "<br/>";
                                                isError = true;
                                            }
                                        }
                                    if (!isError)
                                    {
                                        if(TempDrop.Items.Count>0)
                                            SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), TempDrop.SelectedValue.Trim(), 0, tmpTargetRow);
                                        else
                                            SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), "0", 0, tmpTargetRow);
                                    }
                                }
                                break;
                            #endregion 
                            //list box 
                            #region ListBox
                            case "System.Web.UI.WebControls.ListBox":
                                ListBox TempList = (ListBox)TmpInputObj;
                                Label TempListLabel = (Label)TempLblObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1") )
                                {
                                    if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                        if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1") || isRequiredFromField(FieldsToPage.Rows[i], CurrentPage))
                                        {
                                            if ((TempList.SelectedValue.Trim().Equals("0") || TempList.SelectedValue.Trim().Equals(";")) && TempList.Enabled)
                                            {
                                                ErrorMessage += " לא נבחר ערך לשדה חובה בשם: " + TempListLabel.Text.Trim() + "<br/>";
                                                isError = true;
                                            }
                                        }
                                    if (TempList.Items.Count > 0)
                                        SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), TempList.SelectedValue.Trim(), 0, tmpTargetRow);
                                    else
                                        SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), "0", 0, tmpTargetRow);
                                }
                                break;
                            #endregion
                            //AjaxControlToolkit.ComboBox
                            #region AjaxControlToolkit.ComboBox
                            case "AjaxControlToolkit.ComboBox":
                                AjaxControlToolkit.ComboBox TempList1 = (AjaxControlToolkit.ComboBox)TmpInputObj;
                                Label TempListLabel1 = (Label)TempLblObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1"))
                                {
                                    if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                        if (FieldsToPage.Rows[i]["isRequired"].ToString().Equals("1") || isRequiredFromField(FieldsToPage.Rows[i], CurrentPage))
                                        {
                                            if ((TempList1.SelectedValue.Trim().Equals("0") || TempList1.SelectedValue.Trim().Equals(";")) && TempList1.Enabled)
                                            {
                                                ErrorMessage += " לא נבחר ערך לשדה חובה בשם: " + TempListLabel1.Text.Trim() + "<br/>";
                                                isError = true;
                                            }
                                        }
                                    if (TempList1.Items.Count > 0)
                                        SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), TempList1.SelectedValue.Trim(), 0, tmpTargetRow);
                                    else
                                        SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), "0", 0, tmpTargetRow);
                                }
                                break;
                            #endregion
                            //for readonly text
                            #region Label for Readonly
                            case "System.Web.UI.WebControls.Label":
                                Label Templbl = (Label)TmpInputObj;
                                if (FieldsToPage.Rows[i]["isForUpdate"].ToString().Equals("1"))
                                {
                                    if (FieldsToPage.Rows[i]["isActive"].ToString().Equals("1"))
                                    {
                                        SetParam(FieldsToPage.Rows[i]["UpdateFieldName"].ToString().Trim(), Templbl.Text, 12, tmpTargetRow);
                                    }
                                }
                                break;
                            #endregion
                            default: break;
                        }
                        
                    }

                }
            }


            return ErrorMessage;
        }
        /// <summary>
        /// Check if field is required
        /// </summary>
        /// <param name="FieldData"></param>
        /// <param name="CurrentPage"></param>
        /// <returns></returns>
        private static bool isRequiredFromField(DataRow FieldData, UpdatePanel CurrentPage)
        {
            object TmpInputObj = CurrentPage.FindControl("inp" + FieldData["FieldNameRequired"].ToString().Trim());
            if (TmpInputObj == null)
                return false;
            else
            {
                switch (TmpInputObj.GetType().ToString())
                {
                    // for text input field
                    case "System.Web.UI.WebControls.TextBox":
                        TextBox TempTxt = (TextBox)TmpInputObj;
                        if (TempTxt.Text.Trim().Equals(FieldData["FieldValueRequired"].ToString().Trim()) || FieldData["FieldValueRequired"].ToString().Trim().Equals("*"))
                            return true;
                        break;
                    //for check box
                    case "System.Web.UI.WebControls.CheckBox":
                        CheckBox TempChk = (CheckBox)TmpInputObj;
                        string txtValue = TempChk.Checked ? "1" : "0";
                        if (txtValue.Equals(FieldData["FieldValueRequired"].ToString().Trim()))
                            return true;
                        break;
                    // for text input field
                    case "System.Web.UI.WebControls.DropDownList":
                        DropDownList TempDrop = (DropDownList)TmpInputObj;
                        if (TempDrop.SelectedValue.Trim().Equals(FieldData["FieldValueRequired"].ToString().Trim()))
                            return true;
                        break;
                    case "System.Web.UI.WebControls.ListBox":
                        ListBox TempList = (ListBox)TmpInputObj;
                        if (TempList.SelectedValue.Trim().Equals(FieldData["FieldValueRequired"].ToString().Trim()))
                            return true;
                        break;

                    case "AjaxControlToolkit.ComboBox":
                        AjaxControlToolkit.ComboBox TempList1 = (AjaxControlToolkit.ComboBox)TmpInputObj;
                        if (TempList1.SelectedValue.Trim().Equals(FieldData["FieldValueRequired"].ToString().Trim()))
                            return true;
                        break;
                    default: return false;
                }
            }
            return false;
        }
        /// <summary>
        /// Set Value to data row before db Update
        /// </summary>
        /// <param name="FieldCode"></param>
        /// <param name="FieldValue"></param>
        /// <param name="MaxLength"></param>
        /// <param name="tmpRow"></param>
        /// <returns></returns>
        private static bool SetParam(string FieldCode, string FieldValue, int MaxLength,DataRow tmpRow)
        {
            //if combo box has value choose
            FieldValue = FieldValue.Replace("choose", "");
            try
            {
            if (FieldCode.Length>0 && tmpRow.Table.Columns.IndexOf(FieldCode)>-1)
                switch (tmpRow.Table.Columns[FieldCode].DataType.ToString())
                {
                    case "System.Int16": tmpRow[FieldCode] = Convert.ToInt16(FieldValue.Trim().Length > 0 ? FieldValue.Trim() : "0");
                        break;
                    case "System.Int32": tmpRow[FieldCode] = Convert.ToInt32(FieldValue.Trim().Length > 0 ? FieldValue.Trim() : "0");
                        break;
                    case "System.Int64": tmpRow[FieldCode] = Convert.ToInt64(FieldValue.Trim().Length > 0 ? FieldValue.Trim() : "0");
                        break;
                    case "System.String": tmpRow[FieldCode] = FieldValue.Trim();
                        break;
                    case "System.DateTime": tmpRow[FieldCode] = FieldValue.Trim().Length>0?Convert.ToDateTime(FieldValue.Trim()):DateTime.MinValue;
                        break;
                    case "System.Byte": tmpRow[FieldCode] = Convert.ToByte(FieldValue.Trim().Length > 0 ? FieldValue.Trim() : "0");
                        break;
                    case "System.Decimal":
                        int WholeNumberLeght = FieldValue.IndexOf(".") > -1 ? FieldValue.IndexOf(".") - 1 : FieldValue.Trim().Length;
                        //check length of whole part
                        if (MaxLength - WholeNumberLeght < 4)
                            return false;
                        else
                            tmpRow[FieldCode] = Convert.ToDecimal(FieldValue.Trim().Length > 0 ? FieldValue.Trim() : "0.0");
                        break;
                    default:
                        break;


                }

            }
            catch
            {
                return false;
            }

            return true;
        }
        public static string CheckTimeField(string Time)
        {
            string Message = "";
            DateTime tmpDate = DateTime.MinValue;
            DateTime.TryParse(Time, out tmpDate);
            if (tmpDate == DateTime.MinValue)
                Message = "הוזן ערך לא חוקי לשדה זמן";
            return Message;
        }

    }
