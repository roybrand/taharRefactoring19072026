using Clalit.Utilities.Framework.LoggingManagment;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Tahar.Utilities.LoginManagment
{

    public enum LogLevelEnum
    {
        Error = 1,
        Information = 2
    }

    public class ServicesLog
    {


        public int RowID { get; set; } = 0;
        public string Service { get; set; } = string.Empty;//end service url after last sign '/'
        public string HebService { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorDesc { get; set; } = string.Empty;
        public string UserMessage { get; set; } = string.Empty;////UserMessage//description

       
   

    }

    public class ErrorsMessage
    {
        public string Message { get; set; } = string.Empty;
        public string TechnicalMessage { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public int LogId { get; set; } = 0;
        public string StackTrace { get; set; } = string.Empty;
        public string  TargetSite { get; set; } = string.Empty;

        public ErrorsMessage()
        {

        }

        public ErrorsMessage(Exception ex, int logId)
        {
            LogId = logId;
            Message = ex.Message;
            LogId = logId;
            TechnicalMessage = ex.InnerException?.Message ?? string.Empty;
            Source = ex.Source; 
            TargetSite = ex.TargetSite?.ToString() ?? string.Empty;
            StackTrace = ex.StackTrace;
        }

        public ErrorsMessage(int logId, MethodBase methodBase, string serviceName)
        {
            Message = "No Exeption";
            LogId = logId;
            TechnicalMessage = "Error on call to WS" + serviceName;
            Source = methodBase.DeclaringType.FullName + "." + methodBase.Name;
        }
    }

    public class LoggerMessage{

       
        public LoggerMessage() { }
        public string ServiceCode { get; set; } = string.Empty;
        //public string HebService { get; set; } = string.Empty;
        public string ServiceUrl { get; set; } = string.Empty;
        //public string ServiceUrlNew { get; set; } = string.Empty;
        public string Sourse { get; set; } = string.Empty;
        public string Request { get; set; } = string.Empty;
        public int MosadCode { get; set; } = 0;
        public long TZNumber { get; set; } = 0;
        public string Response { get; set; } = string.Empty;
        public string CurrentUser { get; set; } = string.Empty;
        public string IP { get; set; } = string.Empty;
        public ErrorsMessage errorsMessage { get; set; } = new ErrorsMessage();
        public ServicesLog servicesLog { get; set; } = new ServicesLog();
        public LogLevelEnum LogLevel { get; set; }
        //dateTime
        //ip
        //currentUser

    }

    public class LoggerManagment
    {
        private static EmsParameters CreateEmsParameters()
        {

            return new EmsParameters()
            {
                Topic = ConfigurationManager.AppSettings["Kibana.Topic"], //"ApplicationLogTest",
                Url = ConfigurationManager.AppSettings["Kibana.Url"],//"tcp://mktibp114:7226",
                QueueRout = ConfigurationManager.AppSettings["Kibana.QueueRout"],//"TEST_01.ElasticDevDepartmentLog.Queue",
                EncriptedUserName = ConfigurationManager.AppSettings["Kibana.EncriptedUserName"],//" / VqtXZSqr+4=",
                EncriptedUserPassword = ConfigurationManager.AppSettings["Kibana.EncriptedUserPassword"],//"KPBItIm1hL4 ="
            };
        }
        public static void Log(LoggerMessage loggerMessage)
        {
            LoggerOutput loggerOutput = new Logger(CreateEmsParameters())
            .Log(new LogParameters()
            {
                LogId = Guid.NewGuid(),
                SystemId = "Tahar",
                LogLevel = (Clalit.Utilities.Framework.LoggingManagment.LogLevelEnum)loggerMessage.LogLevel, //LogLevelEnum.Error,
                EventTime = DateTime.Now,
                MachineName = Environment.MachineName,
                ProcessName = "my process",
                UserName = Environment.UserName,
                Message = loggerMessage.errorsMessage.Message,
                AdditionalParamsCollection =
                  new List<AdditionalParam>()
                  {
                      
                          new AdditionalParam()
                        {
                            Name="PatientId",Value = loggerMessage.TZNumber.ToString()
                        },
                         new AdditionalParam()
                        {
                            Name="ServiceUrl",Value =loggerMessage.ServiceUrl
                        },
                           new AdditionalParam()
                        {
                            Name="Source",Value = loggerMessage.Sourse
                        },
                        new AdditionalParam()
                        {
                            Name="Mosad",Value = loggerMessage.MosadCode.ToString()
                        },
                      
                        new AdditionalParam()
                        {
                            Name="Request",Value =  loggerMessage.Request
                        },
                        new AdditionalParam()
                        {
                            Name="Response",Value =  loggerMessage.Response
                        },
                        new AdditionalParam()
                        {
                            Name="CurrentUser",Value =  loggerMessage.CurrentUser
                        },
                        new AdditionalParam()
                        {
                            Name="IP",Value =  loggerMessage.IP
                        },
                        new AdditionalParam()
                        {
                            Name="Message",Value =  loggerMessage.errorsMessage.Message
                        },
                        new AdditionalParam()
                        {
                            Name="TechnicalMessage",Value =  loggerMessage.errorsMessage.TechnicalMessage
                        },
                        new AdditionalParam()
                        {
                            Name="LogId",Value =  loggerMessage.errorsMessage.LogId.ToString()
                        },
                        new AdditionalParam()
                        {
                            Name="HebService",Value =  loggerMessage.servicesLog.HebService
                        },
                        new AdditionalParam()
                        {
                            Name="UserMessage",Value =  loggerMessage.servicesLog.UserMessage
                        }
                  }
            }) ;
        }






    }
}
