using System;
using System.Configuration;
using Tasuka = TasukatitService;
using System.Xml;
using System.Linq;
using System.IO;
using System.Xml.Serialization;
using System.Web.Security;
using System.Net;
using System.Data;
using System.Web;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for TasukatitLastVisitInfo
/// </summary>
public class TasukatitLastVisitInfo
{
    public TasukatitLastVisitInfo()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable GetPatientTasukatitLastVisitInfo(long TZnumber, short CheckDigit, int Mosad, string FullUserName, bool isLogical, DataView vMosdotLogic, out string strError)
    {

        dsTaasukatitVisits.TaasukatitVisitsDataTable tblResult = new dsTaasukatitVisits.TaasukatitVisitsDataTable();
        Log4.DebugFormat("TasukatitLastVisitInfo/TasukatitLastVisitInfo calls to WS KpmdcQueries.svc TZ:{0},CheckDigit:{1},Mosad:{2},User:{3}", TZnumber, CheckDigit, Mosad, FullUserName);

        strError = "";
        const string wsCode = "TaasukatitWSError";
        var method = new System.Diagnostics.StackTrace().GetFrame(0).GetMethod();

        //Mosad = 71;

        Tasuka.KpmdcQueriesClient service = new Tasuka.KpmdcQueriesClient("SecuredAuthenticationEndpoint1");

        Tasuka.GetPatientLastTasVisit_Req request = new Tasuka.GetPatientLastTasVisit_Req();
        request.MessageHeader = new Tasuka.MessageHeader();
        request.MessageHeader.SourceApplicationCode = int.Parse(ConfigurationManager.AppSettings["DemographyAppCode"]);
        request.MessageHeader.SourceMessageId = Guid.NewGuid().ToString();
        request.MessageHeader.SourceSIteId = Mosad;

        request.Parameters = new Tasuka.ParametersGetPatientLastTasVisit();
        request.Parameters.PatientID = TZnumber;
        request.Parameters.PatientSB = CheckDigit;



        //StringWriter RequestString = new StringWriter();
        //XmlSerializer xmlSerializer = new XmlSerializer(typeof(Tasuka.GetPatientLastTasVisit_Req));
        //xmlSerializer.Serialize(RequestString, request);
        //Log4.DebugFormat("TasukatitLastVisitInfo/TasukatitLastVisitInfo XMLRequest:{0}", RequestString.ToString());

        Tasuka.GetPatientLastTasVisit_Res myResponse = new Tasuka.GetPatientLastTasVisit_Res();
        int logId = new LogUtilityClass().LogBeforeWS(method, wsCode, service.Endpoint.Address.ToString(), TZnumber, Mosad, request, FullUserName);

        try
        {
            myResponse = service.GetPatientLastTasVisit(request);
        }
        catch (Exception ex)
        {
            strError = new LogUtilityClass().InsertErrorLog(new ErrorsMessage(ex, logId), ex, wsCode);

            //SendMail objMail = new SendMail();
            //strError = objMail.SendErrorMail(ex, "TaasukatitWSError");
        }
        finally
        {
            service.Close();
        }


        


        if (myResponse != null)
        {
            int StatusCode = myResponse.StatusCode;
            strError = myResponse.StatusDescription;
            if (StatusCode > 0)
                strError = LogUtilityClass.LogNoRecords(logId, method, wsCode, "KpmdcQueries.svc");
            else
            if (myResponse.Result != null)
            {
                new LogUtilityClass().UpdateLog(logId, 1, LoggerHelper.ToJson(myResponse));
                int ClinicMosad = 0;
                CacheManage objCasheManage = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCasheManage.GetUnits();
                DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                vClinics.RowFilter = "UnitCode=" + myResponse.Result.ClinicCode;
                if (vClinics.Count > 0)
                {
                    int.TryParse(vClinics[0]["Mosad"].ToString(), out ClinicMosad);

                }
                if (ClinicMosad == Mosad && !isLogical)
                {
                    tblResult.AddTaasukatitVisitsRow(myResponse.Result.ClinicCode, myResponse.Result.VsDate, ClinicMosad);
                }
                else if (isLogical)
                {
                    vMosdotLogic.RowFilter = "LogicalMosad=" + Mosad + " and Mosad=" + ClinicMosad;
                    if (vMosdotLogic.Count > 0)
                    {
                        tblResult.AddTaasukatitVisitsRow(myResponse.Result.ClinicCode, myResponse.Result.VsDate, ClinicMosad);
                    }



                }
            }
            else
            {
                strError = "שגיאה כללית בפניה לשירות";
                // for error purpose with params 
                Log4.ErrorFormat("TasukatitLastVisitInfo/TasukatitLastVisitInfo calls to WS KpmdcQueries.svc TZ:{0},CheckDigit:{1},Mosad:{2},User:{3}", TZnumber, CheckDigit, Mosad, FullUserName);
                strError = LogUtilityClass.LogNoRecords(logId, method, wsCode, "KpmdcQueries.svc");
            }

        }

        return tblResult;

    }
}
