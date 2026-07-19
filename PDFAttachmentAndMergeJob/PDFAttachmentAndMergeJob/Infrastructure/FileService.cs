using PDFAttachmentAndMergeJob.Domain;

namespace PDFAttachmentAndMergeJob.Infrastructure;

public  class FileService

{
    private readonly string _destGovRoot;



    public FileService()
    {
        
    }

    public void MoveFile(string source, string destination)

    {

        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

        File.Move(source, destination, overwrite: true);

    }
    /// <summary>
    /// builds as follows:
    /// RequestNumber, RequestYear, TZNumber, RequesterGroup, RequesterCode, AsmachtaOr0, RequirementNumber,
    /// formattedCreatedDateTime (yyyyMMddHHmmss)
    /// </summary>
    public string BuildMorFileName(PdfJobRow row)
    {
        string asmachta = string.IsNullOrWhiteSpace(row.Asmachta)
            ? "0"
            : row.Asmachta.Replace("/", "_").Replace("\"", "").Replace(" ", "");
        // IMPORTANT: use row.CreateDate (not DateTime.Now)
        string formattedCreatedDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        string fullTZNumber = row.ClientId + row.CheckDigit.ToString();
        return
            $"morInstMedDoc_{row.RequestNumber}_{row.RequestYear}_{fullTZNumber}_{row.RequesterGroup}_{row.RequesterCode}_{asmachta}_{row.RequirementNumber}_{formattedCreatedDateTime}.pdf";
    }
}
