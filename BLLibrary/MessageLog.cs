using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web;


namespace BLLibrary
{
    public class MessageLog
    {
        public MessageLog()
        {
            Severity = TraceEventType.Information;
        }
        private string _technicalMessageLog;
        public int Id { get; set; }
        public TraceEventType Severity { get; set; }
        public string UserMessageLog { get; set; }
        public string Source { get; set; }
        public string TechnicalMessageLog
        {
            get { return _technicalMessageLog; }
            set
            {
                if (value != null && value.Contains("Request Data") || (_technicalMessageLog != null && _technicalMessageLog.Contains("Request Data")))
                {
                    _technicalMessageLog = value;
                }

                else
                {
                    string techMessageLog = "";//getRequestData();
                    if (techMessageLog != "")
                        techMessageLog = techMessageLog + System.Environment.NewLine;
                    techMessageLog += value;
                    _technicalMessageLog = techMessageLog;
                }
            }
        }

        public IDictionary<string, object> Properties { get; set; }

        public MessageLog Clone()
        {
            return new MessageLog()
            {
                Id = this.Id,
                Severity = this.Severity,
                UserMessageLog = this.UserMessageLog,
                TechnicalMessageLog = this.TechnicalMessageLog,
                Properties = this.Properties,
                Source = this.Source

            };
        }

        private string getRequestData()
        {
            string techMessageLog = "";
            if (HttpContext.Current != null)
            {
                if (HttpContext.Current.Request != null)
                {
                    techMessageLog = "Request Data:" + System.Environment.NewLine;
                    if (HttpContext.Current.Request.LogonUserIdentity != null && HttpContext.Current.Request.LogonUserIdentity.Name != "")
                        techMessageLog += string.Format("Authenticated User:{0}", HttpContext.Current.Request.LogonUserIdentity.Name) + System.Environment.NewLine;
                    else
                        techMessageLog += "Authenticated User: --None--" + System.Environment.NewLine;
                    if (HttpContext.Current.Request.UrlReferrer != null)
                        techMessageLog += string.Format("Referrer:{0}", HttpContext.Current.Request.UrlReferrer.AbsolutePath) + System.Environment.NewLine;
                    else
                        techMessageLog += "Referrer: --None--" + System.Environment.NewLine;
                    if (HttpContext.Current.Request.Url != null)
                        techMessageLog += string.Format("Page Url:{0}", HttpContext.Current.Request.Url.AbsolutePath.ToString()) + System.Environment.NewLine;
                    else
                        techMessageLog += "Page Url: --None--" + System.Environment.NewLine;
                    if (HttpContext.Current.Request.QueryString != null && HttpContext.Current.Request.QueryString.ToString() != "")
                        techMessageLog += string.Format("Page Get Params:{0}", HttpContext.Current.Request.QueryString.ToString()) + System.Environment.NewLine;
                    else
                        techMessageLog += "Page Get Params: --None--" + System.Environment.NewLine;
                    if (HttpContext.Current.Request.Form != null)
                    {
                        string postParamsList = "";
                        foreach (string key in HttpContext.Current.Request.Form.AllKeys)
                        {
                            postParamsList += string.Format("{0}={1}", key, HttpContext.Current.Request.Form[key]);
                        }
                        if (postParamsList != "")
                            techMessageLog += string.Format("Post Params", postParamsList);
                        else
                            techMessageLog += "Post Params: --None--" + System.Environment.NewLine;
                    }
                }
            }
            return techMessageLog;
        }

        public override string ToString()
        {
            var str = new StringBuilder();
            str.AppendFormat("{0} MessageLog ({1}): {2}", Severity, Id, UserMessageLog);
            str.AppendLine();
            str.AppendLine(TechnicalMessageLog);
            if (Properties != null)
            {
                foreach (var prop in Properties)
                {
                    str.AppendFormat("{0}={1}", prop.Key, prop.Value);
                    str.AppendLine();
                }
            }
            return str.ToString();
        }
    }
}