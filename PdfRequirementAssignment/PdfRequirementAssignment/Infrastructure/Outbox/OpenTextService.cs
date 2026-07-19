using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Infrastructure.Configuration;

namespace PdfRequirementAssignment.Infrastructure.Outbox
{

    /// <summary>
    /// שירות שמבצע קריאה ל-OpenText API להעלאת קבצים.
    /// </summary>
    public class OpenTextService : IOpenTextService
    {
        private readonly OpenTextSettings _openTextSettings;  // הגדרות אופןטקסט -כתובת השירות, קוד אפליקציה לדמוגרפיה
        private readonly HttpClient _httpClient;              // עבור קריאות לשירות אופןטקטס
        private readonly ILogger<OutboxProcessor> _logger;                  // לוגים        

        public OpenTextService(HttpClient httpClient, IOptions<OpenTextSettings> openTextSettings, ILogger<OutboxProcessor> logger)
        {
            _httpClient = httpClient;
            _openTextSettings = openTextSettings.Value;
            _logger = logger;
        }

        /// <summary>
        /// מעלה קובץ ל-OpenText.
        /// </summary>        
        /// <param name="payload">אובייקט המכיל את הנתונים הנדרשים להעלאה</param>
        /// <param name="ct">אסימון ביטול לפעולה האסינכרונית של פניה לשירות</param>
        /// <returns>אובייקט תוצאת הקריאה לשירות</returns>

        public async Task<HttpResponseMessage> UploadFileAsync(OpenTextPayload payload,string OpenTextUrl, CancellationToken ct = default)
        {
            _logger.LogInformation($"start UploadFileAsync");
            var options = new JsonSerializerOptions
            {
                WriteIndented = true, // פורמט קריא
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // מונע המרת תווים ל-\uXXXX
            };

            var json = JsonSerializer.Serialize(payload, options);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation($"OpenTextUrl: {OpenTextUrl}");

            var response = await _httpClient.PostAsync(OpenTextUrl, content,ct);
            
            return response;
        }
    }
}






