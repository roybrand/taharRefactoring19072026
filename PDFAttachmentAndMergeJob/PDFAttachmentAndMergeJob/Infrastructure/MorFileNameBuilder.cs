using PDFAttachmentAndMergeJob.Domain;

namespace PDFAttachmentAndMergeJob.Infrastructure;

public class MorFileNameBuilder

{

    public string Build(PdfJobRow row)

    {
        return "";
        //string asmachta = string.IsNullOrWhiteSpace(row.RequesterSimuhin)

        //    ? "0"

        //    : row.RequesterSimuhin.Replace("/", "_");

        //string timestamp = row.CreateDate.ToString("yyyyMMddHHmmss");

        //return $"morInstMedDoc_{row.RequestNumber}_{row.RequestYear}_{row.TzNumber}_4_{row.RequesterCode}_{asmachta}_{row.RequirementNumber}_{timestamp}.pdf";

    }

}
