using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;
using System.Configuration;


namespace BLLibrary
{
    public class blFirstDepartment
    {

        private dlFirstDepartment objFirstDep;
        
        public blFirstDepartment()
        {
            objFirstDep = new dlFirstDepartment();
           
        }
    }
}
