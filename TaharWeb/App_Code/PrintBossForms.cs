
using BLLibrary;
using PrintBossService;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.ServiceModel.Configuration;
using System.Web;
using Tahar.Utilities.LoginManagment;

public class PrintBossForms
{
    private string _DemoUserName;
    private string _UserDomain;
    private string _UserPass;
    private CacheManage objCache;
    const string wsCode = "PrintBossWSError";

    public PrintBossForms(string DemoUserName, string UserDomain, string UserPass)
    {
        _DemoUserName = DemoUserName;
        _UserDomain = UserDomain;
        _UserPass = UserPass;
        objCache = new CacheManage();
    }
    public void SendClaimFormToPatient(long TZNumber, int MosadCode, int MosadCodeMF, int FormType, string UserName, dsPrintBossData dsPBData, string BLDocumentName, string socialWorkerFullName,string mosadFullName, out string ErrorMessage)
    {
        int yearOfBirth;
        ErrorMessage = "";
        string XMLFilesDir = "";
        int SMSentStatus = 3;long claimId;
        string PBFormXMLFile, PBFormCode;
        Log4.DebugFormat("PrintBossForms/SendClaimFormToPatient calls to WS DigitalSignService_HTTPS TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);

        if (HttpContext.Current.Cache["global"] == null)
        {
            CacheManage objCasheManage = new CacheManage();
            objCasheManage.GetGlobalParams();
        }

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='XMLFilesDirPath'";

        if (vGlobals.Count > 0)
        {
            XMLFilesDir = vGlobals[0]["ParamValue"].ToString();

        }
        blFDClaimsManage obj = new blFDClaimsManage();

        yearOfBirth = obj.GetBirthYearByTZ(TZNumber);

        string XMLString = "";
        if (XMLFilesDir.Length > 0)
        {
            //purpose: get the right XML PB template ID from FormTypes table
            GetPBFormInfo(FormType, out PBFormCode, out PBFormXMLFile);
            XMLString = BuildXMLDataForSending(XMLFilesDir + PBFormCode, dsPBData, yearOfBirth, socialWorkerFullName, mosadFullName);
            
            if (XMLString.Length > 0)
            {
                dsPrintBossData.tblPrintBossMetaDataRow rowMetaInfo = (dsPrintBossData.tblPrintBossMetaDataRow)dsPBData.tblPrintBossMetaData.Rows[0];

                //if (SendLogID > 0)
                //{
                    ProcessRequestSyncResponse myResponse = new ProcessRequestSyncResponse();
                    ProcessRequestSyncRequest PacientRequest = new ProcessRequestSyncRequest();
                    ProcessSyncPTClient myService = new ProcessSyncPTClient("ProcessSyncPTSecure");
                    string fileNameForOT= rowMetaInfo.FileNameForOT;
                    PacientRequest.MessageInfo = new MessageInfo();
                    PacientRequest.Parameters = new Parameters();
                    long.TryParse(rowMetaInfo.ClaimID, out claimId);
                    PacientRequest.MessageInfo.RequestID = rowMetaInfo.ClaimID;
                    PacientRequest.MessageInfo.RequestDatetime = DateTime.Now;
                    PacientRequest.MessageInfo.RequestingApplication = int.Parse(rowMetaInfo.systemCode);
                    PacientRequest.MessageInfo.RequestingSite = MosadCodeMF;
                    PacientRequest.MessageInfo.ServingApplication = 71;
                    PacientRequest.MessageInfo.ServingSite = MosadCodeMF;
                    fileNameForOT=rowMetaInfo.FileNameForOT;
                    PacientRequest.Parameters.timeout = "1000";
                    PacientRequest.Parameters.Jobs = new RequestJob[1];
                    PacientRequest.Parameters.Jobs[0] = new RequestJob();
                    PacientRequest.Parameters.Jobs[0].body = Utils.Base64Encoding(XMLString);
                    PacientRequest.Parameters.Jobs[0].DocName = rowMetaInfo.FileNameForOT;
                    PacientRequest.Parameters.Jobs[0].compressedContent = "false";
                    PacientRequest.Parameters.Jobs[0].compressedReplyContent = "false";
                    PacientRequest.Parameters.Jobs[0].contentEncoding = "UTF-8";
                    PacientRequest.Parameters.Jobs[0].typeOfReplyTransmission = "FILEPATH";
                    PacientRequest.Parameters.Jobs[0].typeOfTransmission = "BASE64";
                    PacientRequest.Parameters.Jobs[0].FilePath = "";
                    PacientRequest.Parameters.Jobs[0].userName = "BituachLeumi";
                    PacientRequest.Parameters.Jobs[0].ControlData = null;
                    PacientRequest.Parameters.Jobs[0].queueName = "HTML";
                    

                    // XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProcessRequestSyncRequest));
                    // xmlSerializer.Serialize(new FileStream(@"C:\Projects\TiudRafui\TiudRafui\TaharWeb\RequestsAttachments\PrintBossRequest"+DateTime.Now.ToString("ddMMyyyy_HHmmss")+".xml", FileMode.CreateNew), PacientRequest);

                    int logId = new LogUtilityClass().LogBeforeWS(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod(), wsCode, myService.Endpoint.ListenUri.ToString(), 0, MosadCode, PacientRequest, _DemoUserName + "/" + _UserDomain);

                    try
                    {
                        myResponse = myService.ProcessSync(PacientRequest);

                    }
                    catch (Exception ex)
                    {
                        ErrorMessage = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId), ex, wsCode);
                        //SendMail objMail = new SendMail();
                        //ErrorMessage = objMail.SendErrorMail(ex, "PrintBossWSError");
                    }
                bool success = IsPbSuccess(myResponse);

                if (success)
                    {                  
                            new LogUtilityClass().UpdateLog(logId, 1, new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(myResponse));
                            long SendLogID = obj.AddRowSendToPBLog(long.Parse(rowMetaInfo.ClaimID), UserName, PBFormCode, rowMetaInfo.destinationMobileNumber, rowMetaInfo.destinationMail, BLDocumentName, rowMetaInfo.FileNameForOT, 1);
                        //obj.UpdateSendToPBLog(SendLogID, claimId, PBFormCode, fileNameForOT, SMSSentStatus);
                            obj.InsertIntoPBMetaData(
                             systemName: rowMetaInfo.systemName,
                             systemCode: rowMetaInfo.systemCode,
                             docTypeCode: "4023",
                             destinationMobile: rowMetaInfo.destinationMobileNumber,
                             claimId: claimId,
                             templateID: PBFormCode,
                             destinationMail: rowMetaInfo.destinationMail,
                             discipline: rowMetaInfo.Discipline,
                             profSNCode: rowMetaInfo.profSNCode,
                             fileNameForOT: rowMetaInfo.FileNameForOT,
                             userMosad: MosadCode.ToString(),
                             socialWorkerName: socialWorkerFullName
                             
                             );                
                    }
                    else
                    {
                        // for error purpose with params 
                        Log4.ErrorFormat("PrintBossForms/SendClaimFormToPatient calls to WS DigitalSignService_HTTPS TZ:{0},MosadCode:{1},User:{2}", TZNumber, MosadCode, _DemoUserName + "/" + _UserDomain);
                        ErrorMessage = "אירעה שגיאה בשליחת טופס חכם למטופל. בדוק בלוגים עבור הסיבה";
                        long SendLogID = obj.AddRowSendToPBLog(long.Parse(rowMetaInfo.ClaimID), UserName, PBFormCode, rowMetaInfo.destinationMobileNumber, rowMetaInfo.destinationMail, BLDocumentName, rowMetaInfo.FileNameForOT, 1);
                    //ErrorMessage = LogUtilityClass.LogNoRecords(logId, new StackTrace().GetFrame(0).GetMethod(), wsCode, "DigitalSignService_HTTPS");

                }
                //}

            }
        }

    }

    private string SanitizeForPB(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var sb = new System.Text.StringBuilder(input.Length);
        foreach (char c in input)
        {
            bool isEnglish =

                (c >= 'A' && c <= 'Z') ||

                (c >= 'a' && c <= 'z');
            bool isHebrew =
                (c >= '\u0590' && c <= '\u05FF');

            bool isDash = (c == '-');
            bool isSpace = (c == ' ');
            if (isEnglish || isHebrew || isDash || isSpace)
            {
                sb.Append(c);
            }
            // אחרת מתעלמים מהתו
        }
        return sb.ToString();
    }

    public bool IsPbSuccess(ProcessRequestSyncResponse resp)

    {

        if (resp == null)

            return false;

        if (resp.StatusCode != "0")

            return false;

        if (!string.Equals(resp.StatusDescription, "Success", StringComparison.OrdinalIgnoreCase))

            return false;

        if (resp.Results == null || resp.Results.Length == 0)

            return false;

        var r = resp.Results[0];

        if (string.IsNullOrEmpty(r.filePath))

            return false;

        if (!string.Equals(r.statusMessage, "Success", StringComparison.OrdinalIgnoreCase))

            return false;

        return true;

    }


    private void GetPBFormInfo(int ClaimFormType, out string PBFormCode, out string PBFormXMLFile)
    {
        PBFormCode = "";
        PBFormXMLFile = ""; // for test only 
        //add method to get PB inofrmation 
        blFDClaimsManage obj = new blFDClaimsManage();
        DataTable tblResult = obj.GetPBFormCode(ClaimFormType);
        if (tblResult.Rows.Count > 0)
        {
            PBFormCode = tblResult.Rows[0]["PBFormCode"].ToString();
            PBFormXMLFile = tblResult.Rows[0]["PBFormXMLFile"].ToString();
        }

    }
    private string BuildXMLDataForSending(string XMLFilePath, dsPrintBossData dsPBData, int yearOfBirth, string socialWorkerFullName, string mosadFullName)
    {
        string XMLResult = "";

        dsPrintBossData.tblPrintBossMetaDataRow rowMetaInfo = (dsPrintBossData.tblPrintBossMetaDataRow)dsPBData.tblPrintBossMetaData.Rows[0];
        dsPrintBossData.tblPrintBossParametersRow rowClaimInfo = (dsPrintBossData.tblPrintBossParametersRow)dsPBData.tblPrintBossParameters.Rows[0];
        XMLFilePath += ".xml";
        DataSet dsXML = new DataSet();
        if (File.Exists(XMLFilePath))
        {
            try
            {
                dsXML.ReadXml(XMLFilePath, XmlReadMode.Auto);
            }
            catch
            {
            }
            if (dsXML.Tables.Count >= 1)
            {
                // add meta data
                dsXML.Tables["PBRoot"].NewRow();
                dsXML.Tables["PBRoot"].Rows[0]["TaarID"] = rowMetaInfo.ClaimID;
                dsXML.Tables["PBRoot"].Rows[0]["claimerEmail"] = rowMetaInfo.destinationMail;
                dsXML.Tables["PBRoot"].Rows[0]["claimerMobileNumber"] = rowMetaInfo.destinationMobileNumber;
                dsXML.Tables["PBRoot"].Rows[0]["TemplateID"] = rowMetaInfo.docTypeCode;
                dsXML.Tables["PBRoot"].Rows[0]["Worsening"] = rowMetaInfo.Discipline;
                //dsXML.Tables["PBRoot"].Rows[0]["Worsening"] = rowMetaInfo.Discipline;
      
                // add claim data 
                dsXML.Tables["PBRoot"].NewRow();
                dsXML.Tables["PBRoot"].Rows[0]["Machoz"] = rowClaimInfo.Mosad;
                dsXML.Tables["PBRoot"].Rows[0]["TZNumber"] = rowClaimInfo.claimerTZ_with_SB;
                dsXML.Tables["PBRoot"].Rows[0]["FirstNamePatient"] = rowClaimInfo.claimerFirstName;
                dsXML.Tables["PBRoot"].Rows[0]["LastNamePatient"] = rowClaimInfo.claimerLastName;
                dsXML.Tables["PBRoot"].Rows[0]["claimerCity"] = rowClaimInfo.claimerCity;
                dsXML.Tables["PBRoot"].Rows[0]["claimerStreet"] = SanitizeForPB(rowClaimInfo.claimerStreet);
                dsXML.Tables["PBRoot"].Rows[0]["claimerHouseNumber"] = rowClaimInfo.claimerHouseNumber;
                dsXML.Tables["PBRoot"].Rows[0]["claimerEnterance"] = rowClaimInfo.claimerEnterance;
                dsXML.Tables["PBRoot"].Rows[0]["claimerApartment"] = rowClaimInfo.claimerApartment;
                dsXML.Tables["PBRoot"].Rows[0]["claimerZipCode"] = rowClaimInfo.claimerZipCode;
                dsXML.Tables["PBRoot"].Rows[0]["claimerMobileNumber"] = rowClaimInfo.claimerMobileNumber;
                dsXML.Tables["PBRoot"].Rows[0]["claimerTelephoneNumber"] = rowClaimInfo.claimerTelephoneNumber;
                dsXML.Tables["PBRoot"].Rows[0]["claimerEmail"] = rowClaimInfo.claimerEmail;
                dsXML.Tables["PBRoot"].Rows[0]["PatientBirthYear"] =  yearOfBirth.ToString();
                dsXML.Tables["PBRoot"].Rows[0]["SocialWorkerName"] = socialWorkerFullName;
                dsXML.Tables["PBRoot"].Rows[0]["UserMosad"] = rowClaimInfo.Mosad;
                dsXML.Tables["PBRoot"].Rows[0]["Hospital"] = SanitizeForPB(mosadFullName);


                try
                {
                    StringWriter sw = new StringWriter();
                    dsXML.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                    XMLResult = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n" + sw.ToString();
                    //XMLResult= sw.ToString();
                }
                catch
                {

                }
            }

        }

        return XMLResult;
    }

}