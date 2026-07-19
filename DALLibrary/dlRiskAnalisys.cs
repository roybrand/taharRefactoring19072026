using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary.DataSets;
using System.Data;

namespace DALLibrary
{
   public  class dlRiskAnalisys
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlRiskAnalisys()
        {
            objConnect = new DBConnect();
        }
        //get Wrong tz
        public DataSet GetRiskAnalisysWrongData()
        {
            SQLComm = "exec spGetRiskAnalisysWrongData";
            return objConnect.GetProps(SQLComm);
        }

        public void UpdateData(DataTable tblResult)
        {
            SQLComm = "";
            foreach (DataRow myRow in tblResult.Rows)
            {
                SQLComm += " update RiskAnalisysWrongIvhun set DemoMotherUnitName='" + myRow["DemoMotherUnitName"].ToString().Replace("'", "''") + "',DemoMahozName='" + myRow["DemoMahozName"].ToString().Replace("'", "''") +
                                     "',DemoToveaName='" + myRow["DemoToveaName"].ToString().Replace("'", "''") + "',DemoToveaLastName='" + myRow["DemoToveaLastName"].ToString().Replace("'", "''") +
                                     "',DemoMinhalaName='" + myRow["DemoMinhalaName"].ToString().Replace("'", "''") + "' where ToveaTZ=" + myRow["ToveaTZ"].ToString() + " ; ";
            }
            if (SQLComm.Length > 0)
                objConnect.NonQuery(SQLComm);
        }
    }

}
