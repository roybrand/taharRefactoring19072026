using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using Enums;
using Infrastructure.Configuration.Interfaces;
using Tahar.Utilities.LoginManagment;

namespace Infrastructure.Configuration
{
    public class PdfAutoAttachWebConfigReader : IPdfAutoAttachConfig
    {
        private static readonly NameValueCollection GeneralSection =
            ConfigurationManager.GetSection("pdfAutoAttachGeneral")
            as NameValueCollection;

        private static readonly NameValueCollection AllowedGroupsSection =
            ConfigurationManager.GetSection("allowedGroupsNewPdfAttach")
            as NameValueCollection;

        public bool IsPdfAutoAttachEnabled()
        {
            try
            {
                bool result = GetBoolValue(
                    GeneralSection,
                    "EnablePdfAutoAttach");

                insertLog("IsPdfAutoAttachEnabled => " + result);
                return result;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "IsPdfAutoAttachEnabled");
                return false;
            }
        }

        public string GetReadOpenTextFile()
        {
            try
            {
                var value = GetValue(
                    GeneralSection,
                    "ReadOpenTextFile");

                insertLog("GetReadOpenTextFile => " + value);
                return value;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "GetReadOpenTextFile");
                return null;
            }
        }

        public string GetPdfAssignmentToReqApi()
        {
            try
            {
                var value = GetValue(
                    GeneralSection,
                    "PdfAssignmentToReqApi");

                insertLog("GetPdfAssignmentToReqApi => " + value);
                return value;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "GetPdfAssignmentToReqApi");
                return null;
            }
        }

        public string GetCancelPdfAssignmentApi()
        {
            try
            {
                var value = GetValue(
                    GeneralSection,
                    "CancelPdfAssignmentApi");

                insertLog("GetCancelPdfAssignmentApi => " + value);
                return value;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "GetCancelPdfAssignmentApi");
                return null;
            }
        }

        public bool IsPdfAutoAttachEnabledFor(ERequestGroup requestGroup)
        {
            try
            {
                if (!IsPdfAutoAttachEnabled())
                {
                    insertLog("IsPdfAutoAttachEnabledFor (" + requestGroup + ") => false (global disabled)");
                    return false;
                }

                bool result = GetBoolValue(
                    AllowedGroupsSection,
                    requestGroup.ToString());

                insertLog("IsPdfAutoAttachEnabledFor (" + requestGroup + ") => " + result);
                return result;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "IsPdfAutoAttachEnabledFor");
                return false;
            }
        }

        public IReadOnlyCollection<ERequestGroup> GetEnabledRequestGroups()
        {
            try
            {
                if (!IsPdfAutoAttachEnabled())
                {
                    insertLog("GetEnabledRequestGroups => empty (global disabled)");
                    return new ERequestGroup[0];
                }

                var result = Enum.GetValues(typeof(ERequestGroup))
                    .Cast<ERequestGroup>()
                    .Where(x => IsPdfAutoAttachEnabledFor(x))
                    .ToArray();

                insertLog("GetEnabledRequestGroups => " + string.Join(",", result));
                return result;
            }
            catch (Exception ex)
            {
                insertErrLog(ex, "GetEnabledRequestGroups");
                return new ERequestGroup[0];
            }
        }

        private static string GetValue(
            NameValueCollection section,
            string key)
        {
            try
            {
                if (section == null)
                    return null;

                return section[key];
            }
            catch
            {
                return null;
            }
        }

        private bool GetBoolValue(
            NameValueCollection section,
            string key)
        {
            try
            {                
                insertLog("GeneralSection is null = " + (GeneralSection == null));

                bool result;

                return bool.TryParse(
                           GetValue(section, key),
                           out result)
                       && result;
            }
            catch
            {
                return false;
            }
        }

        private void insertLog(string msg, long ClientId)
        {
            try
            {
                StackTrace stackTrace = new StackTrace();
                LoggerMessage loggerMessage = new LoggerMessage();
                loggerMessage.ServiceCode = string.Format("MachineName: {0}", System.Environment.MachineName);//"";
                loggerMessage.ServiceUrl = ConfigurationManager.AppSettings["site"];
                loggerMessage.Sourse =
                    stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." +
                    stackTrace.GetFrame(1).GetMethod().Name;

                loggerMessage.TZNumber = ClientId;
                loggerMessage.MosadCode = 0;
                loggerMessage.Request = msg;

                new LogUtilityClass().InsertLog(loggerMessage);
            }
            catch
            {
                // למניעת קריסה בגלל לוג
            }
        }

        private void insertLog(string msg)
        {
            insertLog(msg, 0);
        }

        private void insertErrLog(Exception ex, string funcName)
        {
            try
            {
                LogUtilityClass log = new LogUtilityClass();
                log.InsertErrorLog(new ErrorsMessage
                {
                    Message = "Failed during " + funcName,
                    TechnicalMessage = ex.Message,
                    StackTrace = ex.StackTrace
                }, ex, "15");
            }
            catch
            {
                // לא זורקים חריגה מלוג
            }
        }
    }
}