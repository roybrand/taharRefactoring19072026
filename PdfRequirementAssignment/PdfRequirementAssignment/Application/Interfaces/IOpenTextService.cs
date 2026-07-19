using PdfRequirementAssignment.Application.DTOs;

namespace PdfRequirementAssignment.Application.Interfaces
{

    /// <summary>
    /// ממשק לשירות OpenText.
    /// </summary>
    public interface IOpenTextService
    {

        /// <summary>
        /// מעלה קובץ ל-OpenText.
        /// </summary>
        Task<HttpResponseMessage> UploadFileAsync(OpenTextPayload payload, string OpenTextUrl, CancellationToken ct = default);
    }
}
