using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace PdfRequirementAssignment.E2ETests;

public class AssignPdfFullFlowTests : IClassFixture<TestAppFactory>
{
    private readonly HttpClient _client;
    private readonly IServiceProvider _root;

    public AssignPdfFullFlowTests(TestAppFactory factory)
    {
        _client = factory.CreateClient();
        _root = factory.Services; // זהו ה־ServiceProvider של ה־API שהורם
    }

    [Fact]
    public async Task AssignPdfToRequirement_FullFlow_Succeeds_UsingExistingAppsettings()
    {
        // נפתח Scope כדי לצרוך שירותים אמיתיים כפי שרצים באפליקציה
        using var scope = _root.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var pdfOpts = scope.ServiceProvider.GetRequiredService<IOptions<PdfSettings>>();
        var pdfSettings = pdfOpts.Value;

        // Arrange: מכינים קובץ מקור בתיקיית ה-Source מתוך ה-Settings הקיימים
        long requirementId = 8011209; // ודאי שקיים ב-DB של סביבת הבדיקות שלך
        long pdfId = 1083494; // ודאי שקיים ב-DB של סביבת הבדיקות שלך

        //var sourceFileName = "e2e_fullflow.pdf";
        //var sourceFullPath = Path.Combine(pdfSettings.SourcePath, sourceFileName);
        //Directory.CreateDirectory(pdfSettings.SourcePath);
        //if (!File.Exists(sourceFullPath))
        //    File.WriteAllText(sourceFullPath, "dummy content for E2E full flow");

        // Act: קריאה ל-API כפי שהוא רץ באמת
        //פניה לשיוך קובץ לדרישה
        var resp = await _client.PostAsync($"/RequirementPdf/assign-pdf?requirementId={requirementId}&pdfId={pdfId}", content: null);

        // Assert: תגובה תקינה (או לפי המדיניות שלך)
        resp.EnsureSuccessStatusCode();

        // וידוא שהשורה בטבלת קבצים עודכנה עם נתיב מלא ושקובץ אכן קיים ביעד
        var pdfRow = await db.PdfFiles.FirstOrDefaultAsync(p => p.RowID == pdfId);
        Assert.NotNull(pdfRow);
        Assert.True(File.Exists(pdfRow.PdfFilepath));

        // וידוא הודעת הסאגה הראשית
        var sagaMsg = await db.OutboxMessages
            .Where(m => m.Type == "SagaPdfRqrAssgn")
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefaultAsync();
        Assert.NotNull(sagaMsg);
        Assert.True(new[] { EOutBoxStatus.AFTER_UPDATE_PDF, EOutBoxStatus.COMPLETED }.Contains(sagaMsg.Status));
    }
}
