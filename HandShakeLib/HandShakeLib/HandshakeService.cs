using Clalit.Utilities.Core.LoggingManagment;
using HandShakeLib;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;

namespace HandShakeLib
{
    public class HandshakeService : IHandShakeService
    {
        private static HandShakeSettings _handShakeSettings;
        public static string Ip { get; set; } = "";
        public static string MachineName { get; set; } = "";
        private readonly ILogger<HandshakeService> _logger;          // לוגים


        public HandshakeService(IOptions<HandShakeSettings> handShakeSettings, ILogger<HandshakeService> logger)
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            var ip = host.AddressList
                .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
            Ip = ip?.ToString();
            MachineName = Environment.MachineName;
            _handShakeSettings = handShakeSettings.Value;
            _logger = logger;
        }

        public bool CheckToken(string token)
        {
            var result = checkTokenProcess(token).GetAwaiter().GetResult();
            //var result2 = CheckTokenTest().GetAwaiter().GetResult();
            return result;
        }

        public string GetToken()
        {
            var result = getTokenProcess().GetAwaiter().GetResult();
            return result;
        }

        public async Task<bool> CheckTokenTest()
        {
            string tokenNew = await getTokenProcess();
            Thread.Sleep(10);
            //Console.ReadKey();
            return await checkTokenProcess(tokenNew);
        }

        private async Task<string> getTokenProcess()
        {
            string token = "";
            X509Certificate2? certificate = getCertificate(
                    _handShakeSettings.CertificateName,
                    (StoreLocation)Enum.Parse(typeof(StoreLocation), "CurrentUser"));


            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.Credentials = CredentialCache.DefaultCredentials;

                handler.ClientCertificates.Add(certificate);

                using (HttpClient httpClient = new HttpClient(handler))
                {
                    ServiceRequestGetToken request = new ServiceRequestGetToken()
                    {
                        parameters = new parametersGetToken()
                        {
                            applicationCallingId = _handShakeSettings.SystemName,////"Tahar"
                            applicationDestinationId = _handShakeSettings.SystemName,//"Tahar"
                            applicationJsonFormatParams = "",
                            eventDateTime = DateTime.Now,
                            ip = Ip,
                            machineName = MachineName,
                            userRealName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.ToString().ToUpper(),
                        }
                    };

                    HttpContent content = JsonContent.Create<ServiceRequestGetToken>(request);
                    content.Headers.Add("RequestID", Guid.NewGuid().ToString());
                    content.Headers.Add("RequestDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    content.Headers.Add("RequestingApplication", _handShakeSettings.AppId);//646-תער
                    content.Headers.Add("RequestingSite", _handShakeSettings.Hospital);//מור-800

                    var response =
                        await httpClient.PostAsync(_handShakeSettings.GetKeyUrl,
                            content);


                    ServiceResponseGetToken? serviceResponse = null;
                    serviceResponse =
                                JsonConvert.DeserializeObject<ServiceResponseGetToken>(
                                    Convert.ToString(
                                        await response.Content.ReadFromJsonAsync<object?>()));

                    token = serviceResponse.Results.Token;
                    Console.WriteLine($"Created new token: {token}");
                }
            }

            return token;
        }
        
        private async Task<bool> checkTokenProcess(string token)
        {
            X509Certificate2? certificate = getCertificate(
                    _handShakeSettings.CertificateName,
                    (StoreLocation)Enum.Parse(typeof(StoreLocation), "CurrentUser"));

            if (certificate == null)
            {
            }

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.Credentials = CredentialCache.DefaultCredentials;

                handler.ClientCertificates.Add(certificate);

                using (HttpClient httpClient = new HttpClient(handler))
                {

                    ServiceRequestCheckToken request = new ServiceRequestCheckToken()
                    {
                        parameters = new parametersCheckToken()
                        {
                            token = token
                        }
                    };

                    HttpContent content = JsonContent.Create<ServiceRequestCheckToken>(request);
                    content.Headers.Add("RequestID", Guid.NewGuid().ToString());
                    content.Headers.Add("RequestDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    content.Headers.Add("RequestingApplication", _handShakeSettings.AppId);
                    content.Headers.Add("RequestingSite", _handShakeSettings.Hospital);

                    var response =
                        await httpClient.PostAsync(_handShakeSettings.CheckKeyUrl,
                            content);

                    string result = "";
                    if (response.Content is object)
                    { //read the outpur request
                        result = await response.Content.ReadAsStringAsync();                        
                    }


                    ServiceResponseCheckToken? serviceResponse = null;
                    serviceResponse =
                                JsonConvert.DeserializeObject<ServiceResponseCheckToken>(
                                    Convert.ToString(result));
                    Console.WriteLine($"check token result: {result}");
                    return serviceResponse.StatusCode==0;

                }
            }
        }

        /// <summary>
        /// Returns a certificate located in sertificate store
        /// </summary>
        /// <param name="subjectName">Certificate name</param>
        /// <param name="storeLocation">Location of sertificate store</param>
        /// <returns>An X509Certificate2 object</returns>
        private X509Certificate2? getCertificate(
            string subjectName, StoreLocation storeLocation = StoreLocation.LocalMachine)
        {
            X509Certificate2? certificate = null;

            if (!string.IsNullOrEmpty(subjectName))
            {
                using (X509Store certStore = new X509Store(StoreName.My, storeLocation))
                {
                    certStore.Open(OpenFlags.ReadOnly);
                    X509Certificate2Collection certCollection = certStore.Certificates.Find(
                        X509FindType.FindBySubjectName,
                        subjectName,
                        true);
                    if (certCollection != null && certCollection.Count > 0)
                    {
                        certificate = certCollection[0];
                    }
                }
            }
            return certificate;
        }
    }
}
