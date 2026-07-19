
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace PdfRequirementAssignment.E2ETests;

/// מפעל שמרים את ה־API עם ההגדרות הקיימות (appsettings.json / appsettings.Development.json)
public class TestAppFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        // אם תרצי לוודא סביבת Development, השורה הבאה מספיקה.
        builder.UseEnvironment("Development");
        return base.CreateHost(builder);
    }
}
