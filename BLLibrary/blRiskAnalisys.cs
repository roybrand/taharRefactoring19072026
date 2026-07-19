using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using System.Data;

namespace BLLibrary
{
    public class blRiskAnalisys
    {
        private dlRiskAnalisys objRiskAnalysis;
        public blRiskAnalisys()
        {
            objRiskAnalysis = new dlRiskAnalisys();
        }
        public DataSet GetRiskAnalisysWrongData()
        {
            return objRiskAnalysis.GetRiskAnalisysWrongData();
        }

        public void UpdateData(DataTable tblResult)
        {
            objRiskAnalysis.UpdateData(tblResult);
        }
    }
}
