using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;

namespace DALLibrary
{
    public class dlMSMQ
    {

        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlMSMQ()
        {
            objConnect = new DBConnect();
        }

        //get last number for msmq send for requiremnt
        public int GetLastSendNumberForRequirement(long RequirementID)
        {
            DataSet dsResult;
            SQLComm = "exec spGetLastSendNumberForRequirement @RequirementID=" + RequirementID;
            dsResult= objConnect.GetProps(SQLComm);
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                return int.Parse(dsResult.Tables[0].Rows[0]["RequirementSendNumber"].ToString());
            }
            else return 0;
        }

        //add to msmqlog
        public void AddToMSMQLog(long RequirementID,int SendNumber, string FaxNumber, string Username, int LetterID,DateTime SendingDate)
        {
            SQLComm = "exec spAddToMSMQLog @RequirementID=" + RequirementID + ",@RequirementSendNumber=" + SendNumber + ",@SendingDate='" + SendingDate.ToString("MM/dd/yyyy hh:mm:ss") + "',@LetterID=" + LetterID +
                          ",@FaxNumber='" + FaxNumber.Replace("'", "''") + "',@SendUser='" + Username.Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
      
    }
}
