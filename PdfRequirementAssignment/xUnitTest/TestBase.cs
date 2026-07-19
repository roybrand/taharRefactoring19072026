

using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace xUnitTest
{
    /// <summary>
    /// בסיס משותף ליצירת DbContext InMemory ולהכנת Logger/Steps.
    /// </summary>
    public static class TestBase
    {
        public static AppDbContext CreateContext(string name = null)
        {
            // 1) חיבור SQLite In-Memory
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open(); // חשוב - שומר את ה-DB בחיים

            // 2) בניית Options על גבי ה-Builder (לא על Options)
            var builder = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)                 // כאן קוראים ל-UseSqlite על ה-Builder
                .EnableSensitiveDataLogging();

            // 3) יצירת הקונטקסט והקמת הסכמה
            var ctx = new AppDbContext(builder.Options);
            ctx.Database.EnsureCreated();

            // 4) רצוי להחזיר גם את החיבור כדי שתוכלי לשלוט במחזור החיים שלו,
            //    אבל אם מחזירים רק את ctx - שמרי reference לחיבור במקום אחר (Fixture)
            return ctx;
        }

        //public static ILogger<T> CreateLogger<T>()
        //{
        //    var loggerMock = new Mock<ILogger<T>>();
        //    return loggerMock.Object;
        //}

        //public static OutboxMessage AddOutbox(AppDbContext ctx, string type = "SagaPdfRqrAssgn", EOutBoxStatus status = EOutBoxStatus.START, string payload = "{}")
        //{
        //    var msg = new OutboxMessage
        //    {
        //        Type = type,
        //        Status = status,
        //        Payload = payload,
        //        CreatedOn = DateTime.UtcNow
        //    };
        //    ctx.OutboxMessages.Add(msg);
        //    ctx.SaveChanges();
        //    return msg;
        //}

        //public static Requirement CreateRequirement(long id = 1, RequirementInnerStatus innerStatus = RequirementInnerStatus.FileOrInformationArrived, int printOptionCode = 4, long orderRowId = 123)
        //{
        //    return new Requirement
        //    {
        //        RequirementID = id,
        //        InnerStatus = innerStatus,
        //        PrintOptionCode = printOptionCode,
        //        OrderRowID = orderRowId
        //    };
        //}

        //public static PdfFile CreatePdf(long rowId = 10, string path = "C:\\temp\\test.pdf", PdfStatus status = PdfStatus.ToTransfer)
        //{
        //    return new PdfFile
        //    {
        //        RowID = rowId,
        //        PdfFilepath = path,
        //        PDFStatus = status
        //    };
        //}
    }
}
