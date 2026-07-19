namespace HandShakeLib_net48
{
    public class HandShakeSettings
    {
        public string GetKeyUrl { get; set; } = "https://onlinepreprod.clalit.org.il:443/HandshakeGetKey/api/Handshake/GetKey";
        public string CheckKeyUrl { get; set; } = "https://onlinepreprod.clalit.org.il:443/HandshakeTokenAsync/api/Handshake/TokenAsync";
        public string AppId { get; set; } = "646";
        public string Hospital { get; set; } = "800"; // requestingSite
        public string SystemName { get; set; } = "Tahar";
        public string CertificateName { get; set; } = "onlinepreprod_test";
    }
}
