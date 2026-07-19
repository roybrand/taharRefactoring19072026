namespace PdfRequirementAssignment.Infrastructure.Configuration
{
    public class HandShakeSettings
    {
        public string GetKeyUrl { get; set; }
        public string CheckKeyUrl { get; set; }
        public string AppId { get; set; } = "646";
        public string Hospital { get; set; } = "800"; // requestingSite
        public string SystemName { get; set; } = "Tahar";
        public string CertificateName { get; set; } = "";
    }
}
