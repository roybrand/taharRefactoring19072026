using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

   public class BindDataUtils
    {
    /// <summary>
    /// Build Combo box with data from table with order and filter optiona
    /// </summary>
    public static void BuildComboBox(DataTable tblResult, DropDownList sltTarget, string ValueName, string TextName, string SortString, string FilterOption)
    {
        sltTarget.Items.Clear();
        sltTarget.DataSource = null;
        DataView vResult = new DataView(tblResult);
        if (SortString.Trim().Length > 0) try { vResult.Sort = SortString; } catch { }
        if (FilterOption.Trim().Length > 0) try { vResult.RowFilter = FilterOption; } catch { }

        sltTarget.DataTextField = TextName;
        sltTarget.DataValueField = ValueName;
        sltTarget.DataSource = vResult;
        sltTarget.DataBind();
    }
        /// <summary>
        /// Build Combo box with data from table with sorting option and additional option to add choose option or all item option 
        /// </summary>
        public static void BuildComboBoxWithOption(DataTable tblResult, DropDownList sltTarget, string ValueName, string TextName, string SortString,string FilterOption,string OptionName)
        {
           // sltTarget.SelectedIndex = -1;
            BuildComboBox(tblResult, sltTarget, ValueName, TextName, SortString,FilterOption);
            ListItem tmpItem = new ListItem(OptionName, "0");
            sltTarget.Items.Insert(0,tmpItem);
        }
    /// <summary>
    /// Build List box with data from table with sorting option 
    /// </summary>
    public static void BuildListBox(DataTable tblResult, ListBox sltTarget, string ValueName, string TextName, string SortString, string FilterOption)
    {
        sltTarget.Items.Clear();
        sltTarget.DataSource = null;
        DataView vResult = new DataView(tblResult);
        if (SortString.Trim().Length > 0) try { vResult.Sort = SortString; } catch { }
        if (FilterOption.Trim().Length > 0) try { vResult.RowFilter = FilterOption; } catch { }

        sltTarget.DataTextField = TextName;
        sltTarget.DataValueField = ValueName;
        sltTarget.DataSource = vResult;
        sltTarget.DataBind();
    }
        /// <summary>
        /// Build list box with data from table with sorting option and additional option to add choose option or all item option 
        /// </summary>
        public static void BuildListWithOption(DataTable tblResult, ListBox sltTarget, string ValueName, string TextName, string SortString,string FilterOption, string OptionName)
        {
            //sltTarget.SelectedIndex = -1;
            BuildListBox(tblResult, sltTarget, ValueName, TextName, SortString,FilterOption);
            ListItem tmpItem = new ListItem(OptionName, "0");
            sltTarget.Items.Insert(0, tmpItem);
        }
        /// <summary>
        /// build grid view from table with sort and filter options
        /// </summary>
        public static void BuildGridView(DataTable tblResult, GridView grdTarget, string SortString, string FilterOption)
        {
            DataView vResult = new DataView(tblResult);
            if (SortString.Trim().Length > 0) try { vResult.Sort = SortString; } catch { }
            if (FilterOption.Trim().Length > 0) try { vResult.RowFilter = FilterOption; } catch { }

            grdTarget.DataSource = vResult;
            grdTarget.DataBind();
        }
        /// <summary>
        /// build data list from table with sort and filter options
        /// </summary>
        public static void BuildDataList(DataTable tblResult, DataList dtlTarget, string SortString, string FilterOption)
        {
            DataView vResult = new DataView(tblResult);
            if (SortString.Trim().Length > 0) try { vResult.Sort = SortString; }  catch { }
            if (FilterOption.Trim().Length > 0) try { vResult.RowFilter = FilterOption; } catch { }

            dtlTarget.DataSource = vResult;
            dtlTarget.DataBind();
        }
        /// <summary>
        /// set sorting filed and direction
        /// </summary>
        /// <param name="PrevSortValue"></param>
        /// <param name="NewSortValue"></param>
        /// <returns></returns>
        public static string SetSortString(string PrevSortValue, string NewSortValue)
        {
            char [] delimiter=new char[1]{','};
            string[] PrevSortArray = PrevSortValue.Split(delimiter);
            string[] NewSortArray = NewSortValue.Split(delimiter);
            string ReturnSort = "";
            string Sort="";
            for (int i = 0; i < 1; i++)
                {
                    string ClearSortString = PrevSortArray[i].Replace(" desc", "").Trim();
                    Sort = PrevSortArray[i].Replace(NewSortArray[i], "").Trim();
                    if (ClearSortString.Equals(NewSortArray[i])) //same field
                    {

                        if (Sort.IndexOf("desc") > -1)
                            Sort = NewSortArray[i];
                        else
                            Sort = NewSortArray[i] + " desc";
                    }
                    else
                        Sort = NewSortArray[i];
                    ReturnSort += ReturnSort.Length > 0 ? "," + Sort : Sort;

                }
            if (NewSortArray.Length > 1)
                ReturnSort += "," + NewSortArray[1];
            return ReturnSort;

        }

        public static string GetSortColumnName(GridView CustomersGridView,string NewSort,string SortWithDir)
        {

            // Iterate through the Columns collection to determine the index
            // of the column being sorted.
            string HeaderText = "";
            foreach (DataControlField field in CustomersGridView.Columns)
            {
                if (field.SortExpression.ToLower().Equals(NewSort.ToLower()))
                {
                    HeaderText=CustomersGridView.Columns[CustomersGridView.Columns.IndexOf(field)].HeaderText;
                    if (SortWithDir.ToLower().IndexOf(" desc")>-1)
                        HeaderText += " בסדר יורד ";
                    else
                        HeaderText += " בסדר עולה ";
                    return HeaderText;
                }
            }

            return HeaderText;
        }


        public static void RefreshSessions()
        { 
            

        }
        /// Build Combo box with data from table with order and filter optiona
        /// </summary>
        public static void BuildAjaxComboBox(DataTable tblResult, AjaxControlToolkit.ComboBox sltTarget, string ValueName, string TextName, string SortString, string FilterOption)
        {

            sltTarget.Items.Clear();
            sltTarget.DataSource = null;
            //sltTarget.SelectedIndex = -1;
            DataView vResult = new DataView(tblResult);
            if (SortString.Trim().Length > 0) try { vResult.Sort = SortString; }
                catch { }
            if (FilterOption.Trim().Length > 0) try { vResult.RowFilter = FilterOption; }
                catch { }

            sltTarget.DataTextField = TextName;
            sltTarget.DataValueField = ValueName;
            sltTarget.DataSource = vResult;
            sltTarget.DataBind();
        }
    /// <summary>
    /// Build Combo box with data from table with sorting option and additional option to add choose option or all item option 
    /// </summary>
    public static void BuildAjaxComboBoxWithOption(DataTable tblResult, AjaxControlToolkit.ComboBox sltTarget, string ValueName, string TextName, string SortString, string FilterOption, string OptionName)
    {
        //sltTarget.Items.Clear();
        int CuurentIndex = sltTarget.SelectedIndex;
        sltTarget.SelectedIndex = -1;
        BuildAjaxComboBox(tblResult, sltTarget, ValueName, TextName, SortString, FilterOption);
        ListItem tmpItem = new ListItem(OptionName, "0");
        sltTarget.Items.Insert(0, tmpItem);
        try
        {

        }
        catch 
        {
            sltTarget.SelectedIndex = CuurentIndex;


        }
    }
    }

