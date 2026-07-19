using Microsoft.Data.SqlClient;
using System.Data;

using PDFAttachmentAndMergeJob.Domain;

namespace PDFAttachmentAndMergeJob.Infrastructure;

public  class SqlRepository

{

    private readonly string _conn;

   
    public SqlRepository(string conn)
    {
        _conn = conn;
    }

    //public async Task<List<PdfJobRow>> GetGovernmentJobsAsync()
    //{
    //    var results = new List<PdfJobRow>();
    //    await using var conn = new SqlConnection(_conn);
    //    await using var cmd = new SqlCommand("spGetPdfListForGovernmentTransfer", conn)
    //    {
    //        CommandType = CommandType.StoredProcedure,
    //        CommandTimeout = 120
    //    };
    //    await conn.OpenAsync();
    //    await using var reader = await cmd.ExecuteReaderAsync();
    //    while (await reader.ReadAsync())
    //    {

    //        int pdfStatus = Convert.ToInt32(reader["PDFStatus"]);
    //        int requesterGroup = Convert.ToInt32(reader["RequesterGroup"]);

    //        if (pdfStatus != 6) continue; // only government
    //        if (requesterGroup != 4) continue;

    //        results.Add(new PdfJobRow
    //        {
    //            PDFRowID = Convert.ToInt32(reader["RowID"]),
    //            FileName = reader["PdfRelativePath"].ToString()!,
    //            Asmachta = reader["asmachta"].ToString()!,
    //            ClientId = reader["ClientID"].ToString()!,
    //            RequesterGroup = requesterGroup,
    //            RequirementId = Convert.ToInt32(reader["RequirementID"]),
    //            //RequirementNumber = Convert.ToInt32(reader["RequirementNumber"]),
    //            PdfStatus = pdfStatus,//PdfStatus.Ready_MorGovernment
    //            RequirementNumber = reader["RequirementNumber"].ToString(),
    //            RequestNumber = reader["RequestNumber"].ToString(),
    //            RequestYear = reader["RequestYear"].ToString(),
    //            RequesterCode = reader["RequesterRowID"].ToString(),
    //            CheckDigit = reader["Bikoret"].ToString()
    //        });
    //    }
    //    return results;
    //}

    /// <summary>
    /// update the pdf status to 13 - remember! 
    /// </summary>
    /// <param name="pdfRowId"></param>
    /// <param name="newPath"></param>
    /// <returns></returns>
    public async Task UpdatePdfListByGovJob(int pdfRowId, int pdfStatus, string newPath)
    {
        using var conn = new SqlConnection(_conn);
        using var cmd = new SqlCommand("spUpdatePdfListByGovJob", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@PDFRowID", SqlDbType.Int).Value = pdfRowId;
        cmd.Parameters.Add("@PDFStatus", SqlDbType.Int).Value = pdfStatus;
        cmd.Parameters.Add("@PDFFilepath", SqlDbType.NVarChar, 500).Value = newPath;
        await conn.OpenAsync();

        await cmd.ExecuteNonQueryAsync();

    }


}
