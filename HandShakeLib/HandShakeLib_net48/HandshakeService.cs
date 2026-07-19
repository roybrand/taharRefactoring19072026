using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace HandShakeLib_net48
{
    public class HandshakeService : IHandShakeService
    {
        private readonly HandShakeSettings _settings;

        private static string Ip { get; set; }
        private static string MachineName { get; set; }

        public HandshakeService(HandShakeSettings settings)
        {
            _settings = settings;

            Ip = Dns.GetHostEntry(Dns.GetHostName())
                .AddressList[0].ToString();

            MachineName = Environment.MachineName;
        }

        public bool TestHandshake()
        {
            // שלב 1: הפקת טוקן חדש
            string token = GetToken();

            // שלב 2: המתנה מינימלית (לא חובה)
            System.Threading.Thread.Sleep(10);
            
            // שלב 3: בדיקת הטוקן מול השרת
            bool res= CheckToken(token);
            token = "4";
            res = CheckToken(token);
            return res;
        }

        public string GetToken()
        {
            //HandShakeLogService.Log("start GetToken");
            return GetTokenInternal();
        }

        public bool CheckToken(string token)
        {
            return CheckTokenInternal(token);
        }

        private string GetTokenInternal()
        {
            //HandShakeLogService.Log("start GetTokenInternal");
            var requestObj = new ServiceRequestGetToken()
            {
                parameters = new parametersGetToken()
                {
                    ip = Ip,
                    machineName = MachineName,
                    applicationCallingId = _settings.SystemName,
                    applicationDestinationId = _settings.SystemName,
                    userRealName = Environment.UserName,
                    applicationJsonFormatParams = "",
                    eventDateTime = DateTime.Now
                }
            };
            //HandShakeLogService.Log("before SerializeObject");
            string json = JsonConvert.SerializeObject(requestObj);
            //HandShakeLogService.Log("after SerializeObject");
            string result = SendRequest(_settings.GetKeyUrl, json);
            //HandShakeLogService.Log("after SendRequest");
            //HandShakeLogService.Log("result"+ result);
            var resp = JsonConvert.DeserializeObject<ServiceResponseGetToken>(result);
            //HandShakeLogService.Log("after DeserializeObject");
            return resp?.Results?.Token;
        }

        private bool CheckTokenInternal(string token)
        {
            var requestObj = new ServiceRequestCheckToken()
            {
                parameters = new parametersCheckToken()
                {
                    token = token
                }
            };

            string json = JsonConvert.SerializeObject(requestObj);
            string result = SendRequest(_settings.CheckKeyUrl, json);

            var resp = JsonConvert.DeserializeObject<ServiceResponseCheckToken>(result);

            return resp != null && resp.StatusCode == 0;
        }

        private string SendRequest(string url, string json)
        {
            //HandShakeLogService.Log("start SendRequest");
            var cert = GetCertificate(_settings.CertificateName);
            //HandShakeLogService.Log("after GetCertificate");

            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST";
            req.ContentType = "application/json";

            req.ClientCertificates.Add(cert);

            req.Headers.Add("RequestID", Guid.NewGuid().ToString());
            req.Headers.Add("RequestDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            req.Headers.Add("RequestingApplication", _settings.AppId);
            req.Headers.Add("RequestingSite", _settings.Hospital);
            //HandShakeLogService.Log("before write req");
            try
            {
                using (var stream = new StreamWriter(req.GetRequestStream()))
                {
                    stream.Write(json);
                }
                //HandShakeLogService.Log("after write req");
                var response = (HttpWebResponse)req.GetResponse();
                //HandShakeLogService.Log("after GetResponse");
                string res = null;
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    res= reader.ReadToEnd();
                }
                //HandShakeLogService.Log("after ReadToEnd");
                return res;
            }
            catch (Exception ex) 
            {
                HandShakeLogService.Log("ex.Message" + ex.Message);
            }
           return null;
            
        }

        private X509Certificate2 GetCertificate(string subjectName)
        {
            var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadOnly);

            var certs = store.Certificates.Find(
                X509FindType.FindBySubjectName,
                subjectName,
                false);

            store.Close();
            if (certs == null || certs.Count == 0)
                HandShakeLogService.Log("certificate " + subjectName + " not found: " + certs.Count + "in " + store.Location);
            else
                HandShakeLogService.Log("certificate name: " + certs[0].IssuerName+", " + certs[0].Issuer + ", " + certs[0].FriendlyName + ", " + certs[0].SubjectName);
            return certs.Count > 0 ? certs[0] : null;
        }
    }
}