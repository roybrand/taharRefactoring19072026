using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Messaging;
using System.Threading;
using System.Configuration;
using BLLibrary;
using System.Xml;
using System.IO;
using BLLibrary;


/// <summary>
/// Summary description for SendMSMQ
/// </summary>
public class SendMSMQ
{
    MessageQueue mq;
	public SendMSMQ()
	{
        string MSMQPath = ConfigurationManager.AppSettings["MSMQPath"];
        if (MessageQueue.Exists(MSMQPath))
            mq = new System.Messaging.MessageQueue(MSMQPath);

	}
    public void SendMessage(string MessageBody, int FacilityCode, long RequirementID, string FaxNumber,string Subject,string Username,int LetterID)
    {
        if (mq != null)
        {
            try
            {
                MessageBody = "<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\" /></head><body style=\"margin:0px\">" +
                             "<table style=\"width:670px;height:100%;\" border=0 cellpadding=0 cellspacing=0><tr> " +
                             "<td  valign=top >" + MessageBody +
                             "</td></tr></table></body></html>";

                string encodedBodyData = Utils.Base64Encoding(MessageBody);

                //string result = Utils.Base64Decoding(encodedBodyData);

                string XMLFile =Utils.GetXmlString(ConfigurationManager.AppSettings["MSMQXMLFilePath"]);

                bllMSMQ objMSMQ = new bllMSMQ();
                int SendNumber = objMSMQ.GetLastSendNumberForRequirement(RequirementID);
                SendNumber++;
                DateTime SendDate = DateTime.Now;
               XMLFile= XMLFile.Replace("paramFacilityCode", FacilityCode.ToString()).Replace("paramMessageID", RequirementID.ToString() + "-" + SendNumber.ToString());
               XMLFile= XMLFile.Replace("paramSendDateTime", SendDate.ToString("yyyy-MM-ddTHH:mm:ss")).Replace("paramFaxNumber", Utils.replaceDangerousXMLCharacters(FaxNumber));
               XMLFile=  XMLFile.Replace("paramSubject", Subject).Replace("paramBody", encodedBodyData).Replace(" - ","");

                objMSMQ.AddToMSMQLog(RequirementID, SendNumber, FaxNumber, Username, LetterID, SendDate);

                Message mm = new Message();
                mm.AcknowledgeType = AcknowledgeTypes.NotAcknowledgeReachQueue;

                 XmlDocument xmlDoc = new XmlDocument();
                 xmlDoc.LoadXml(XMLFile);
                 mm.Body = xmlDoc;
                 mm.Label = "TaharFax";

                MessageQueueTransaction transaction = new MessageQueueTransaction();

                transaction.Begin();

                 mq.Send(mm,transaction);

                transaction.Commit();
            }
            catch
            { }
        }
    }
   


}