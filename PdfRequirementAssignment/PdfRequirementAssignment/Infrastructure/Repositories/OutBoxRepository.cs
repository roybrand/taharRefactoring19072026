using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure.Configuration;

namespace PdfRequirementAssignment.Infrastructure.Repositories
{
    public class OutBoxRepository : IOutBoxRepository
    {

        private readonly AppDbContext _db;
        private readonly AppSettings _appSettings;                         //הגדרות מערכת
        private readonly OpenTextSettings _openTextSettings;


        public OutBoxRepository(AppDbContext db, IOptions<AppSettings> appSettings, IOptions<OpenTextSettings> openTextSettings)
        {
            _db = db;
            _appSettings = appSettings.Value;
            _openTextSettings = openTextSettings.Value;
        }

        public async Task<List<OutboxMessage>> GetTop10PendiongRowsAndLock(CancellationToken stoppingToken)
        {
            if (!(_db.Database.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) ?? false))
            {
                var fallbackMessages = await _db.OutboxMessages
                    .Where(m => m.Type == "OpenTextRequest"
                                && m.Status == EOutBoxStatus.PENDING
                                && m.RetryCount < _openTextSettings.MaximumRetryNum
                                && m.CreatedAt >= _openTextSettings.LastUpdateMaximumRetry)
                    .OrderBy(m => m.CreatedAt)
                    .Take(10)
                    .ToListAsync(stoppingToken);

                foreach (var message in fallbackMessages)
                    message.Status = EOutBoxStatus.PROCESSING;

                await _db.SaveChangesAsync(stoppingToken);
                return fallbackMessages;
            }

            // 1) שינוי סטטוס אטומי + איסוף המזהים שנבחרו
            var sql = @"
                WITH CTE AS (
                    SELECT TOP (10) *
                    FROM OutboxMessages WITH (ROWLOCK, READPAST, UPDLOCK)
                    WHERE Type = @p0
                      AND Status = @p1
                      AND RetryCount < @p2
                      AND CreatedAt >= @p3
                    ORDER BY CreatedAt
                )
                UPDATE CTE
                SET Status = @p4--, PickedAt = SYSUTCDATETIME()
                OUTPUT inserted.Id;
            ";

            var pickedIds = new List<long>();
            await using (var cmd = _db.Database.GetDbConnection().CreateCommand())
            {
                cmd.Transaction = _db.Database.CurrentTransaction!.GetDbTransaction();
                cmd.CommandText = sql;
                cmd.Parameters.AddRange(new[]
                {
                    new SqlParameter("@p0", "OpenTextRequest"),
                    new SqlParameter("@p1", EOutBoxStatus.PENDING),
                    new SqlParameter("@p2", _openTextSettings.MaximumRetryNum),
                    new SqlParameter("@p3", _openTextSettings.LastUpdateMaximumRetry),
                    new SqlParameter("@p4", EOutBoxStatus.PROCESSING)
                });


                // יצירת פרמטרים דרך ה-Command כדי להתאים לספק (DbParameter)
                //var p0 = cmd.CreateParameter(); p0.ParameterName = "@p0"; p0.Value = "OpenTextRequest";
                //var p1 = cmd.CreateParameter(); p1.ParameterName = "@p1"; p1.Value = EOutBoxStatus.PENDING;
                //var p2 = cmd.CreateParameter(); p2.ParameterName = "@p2"; p2.Value = _openTextSettings.MaximumRetryNum;
                //var p3 = cmd.CreateParameter(); p3.ParameterName = "@p3"; p3.Value = _openTextSettings.LastUpdateMaximumRetry;
                //var p4 = cmd.CreateParameter(); p4.ParameterName = "@p4"; p4.Value = EOutBoxStatus.PROCESSING;
                //cmd.Parameters.Add(p0); cmd.Parameters.Add(p1); cmd.Parameters.Add(p2); cmd.Parameters.Add(p3); cmd.Parameters.Add(p4);


                await _db.Database.OpenConnectionAsync(stoppingToken);
                using var reader = await cmd.ExecuteReaderAsync(stoppingToken);
                while (await reader.ReadAsync(stoppingToken))
                    pickedIds.Add(reader.GetInt64(0));
            }

            // 2) משיכת ההודעות לפי ה־Ids שנתפסו
            var sqlMessages = await _db.OutboxMessages
                .Where(m => pickedIds.Contains(m.Id))
               // .OrderBy(m => m.CreatedAt)
                .ToListAsync(stoppingToken);
                
           
            return sqlMessages;            

        }

        public async Task<OutboxMessage?> GetLastAssignPdfMsgByPdfRowIdAsync(
            string pdfRowId,
            CancellationToken stoppingToken = default)
        {
            FormattableString qry = $@"
            select *
            from OutboxMessages m
            where m.Type = 'SagaPdfRqrAssgn'
            and m.Processed = 1
            and JSON_VALUE(
                m.AdditionalInfo,
                '$.PdfRowId') = {pdfRowId}
            and m.Status=9";
            return await _db.OutboxMessages
                    .FromSqlInterpolated(qry)
                    .OrderByDescending(x=>x.Id)
                    .FirstOrDefaultAsync(stoppingToken);
        }
    }
}
