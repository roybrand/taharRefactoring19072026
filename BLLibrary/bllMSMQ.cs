using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;

namespace BLLibrary
{
    public class bllMSMQ
    {
        private dlMSMQ objMSMQ;
        public bllMSMQ()
        {
            objMSMQ = new dlMSMQ();
        }
        public int GetLastSendNumberForRequirement(long RequirementID)
        {
            return objMSMQ.GetLastSendNumberForRequirement(RequirementID);
        }

        //add to msmqlog
        public void AddToMSMQLog(long RequirementID, int SendNumber,string FaxNumber, string Username, int LetterID, DateTime SendingDate)
        {
            objMSMQ.AddToMSMQLog(RequirementID, SendNumber,FaxNumber, Username, LetterID, SendingDate);
        }
    }
}
