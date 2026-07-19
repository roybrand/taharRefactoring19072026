using System;
using System.IO;
using System.Linq;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

namespace NotikKlalitJob
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // UNC folder path
                string folderPath = @"\\clalit\dfs$\TaharFiles\Prod\BLOrders\NOTIK_KLALIT";
                // Build file name pattern: e.g. "NOTIK_KLALIT20250217*.TXT" (in case multiple exist today)
                //string todayPattern = "NOTIK_KLALIT" + DateTime.Today.ToString("yyyyMMdd") + "*.TXT";
                string todayPattern = "NOTIK_KLALIT" + DateTime.Today.AddDays(-1).ToString("yyyyMMdd") + "*.TXT";

                // Get all matching files
                string[] files = Directory.GetFiles(folderPath, todayPattern);

                if (files != null && files.Length > 0)
                {
                    // Pick the file with the latest LastWriteTime
                    string latestFile = files.OrderByDescending(f => File.GetLastWriteTime(f)).First();
                    Console.WriteLine("Processing file: " + latestFile);

                    ProcessFile(latestFile);
                }
                else
                {
                    // No file found for today – log the error into LogError table
                    LogError("NOTIK_KLALIT", "file not found", 100, DateTime.Now);
                    Console.WriteLine("No file found for today. Logged error.");
                }
            }
            catch (Exception ex)
            {
                // Log to console or handle as needed
                Console.WriteLine("Error in Main: " + ex.Message);
            }
        }

        /// <summary>
        /// Reads the file line-by-line and inserts each record into BL_MissingMedicalFiles.
        /// </summary>
        /// <param name="filePath">The full path to the file.</param>
        static void ProcessFile(string filePath)
        {
            // Retrieve connection string from App.config.
            // Use the key "sqlserver". For production, change the value in the config file.
            string connStr = ConfigurationManager.AppSettings["sqlserver"];

            // Open SQL connection
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                


                // Read file line-by-line
                foreach (var line in File.ReadLines(filePath, Encoding.GetEncoding("windows-1255")))
                {
                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Split the line by semicolon; the file is expected to have 22 fields
                    string[] parts = line.Split(';');

                    if (parts.Length < 22)
                    {
                        // If not enough fields, you might want to log or skip this line
                        Console.WriteLine("Skipping malformed line: " + line);
                        continue;
                    }

                    // Trim all parts (removing extra spaces)
                    for (int i = 0; i < parts.Length; i++)
                    {
                        parts[i] = parts[i].Trim();
                    }

                    // SQL INSERT command for BL_MissingMedicalFiles
                    string insertSql = @"
INSERT INTO BL_MissingMedicalFiles
(
    MEZAHE_SHURAT_HAZMANA,
    TAARICH_SHLICHA_LAKUPA,
    TAARICH_STATUS_ADKANI,
    KOD_KARTIS_BL,
    TEUR_KARTIS_BL,
    KOD_KARTIS_KUPA,
    TEUR_KARTIS_KUPA,
    ME_TAARICH_OMEK,
    AD_TAARICH_OMEK,
    MISPAR_YAMIM,
    MISPAR_CHODASHIM,
    MISPAR_SHANIM,
    ZEHUT_MEVUTACH,
    SHEM_MEVUTACH,
    KOD_GIMLA,
    SHEM_GIMLA,
    MISPAR_TIK,
    KOD_SNIF,
    SHEM_SNIF,
    SHEM_PAKID,
    MEZAHE_MSMC_SHRT,
    MEZAHE_TVIA
)
VALUES
(
    @MEZAHE_SHURAT_HAZMANA,
    @TAARICH_SHLICHA_LAKUPA,
    @TAARICH_STATUS_ADKANI,
    @KOD_KARTIS_BL,
    @TEUR_KARTIS_BL,
    @KOD_KARTIS_KUPA,
    @TEUR_KARTIS_KUPA,
    @ME_TAARICH_OMEK,
    @AD_TAARICH_OMEK,
    @MISPAR_YAMIM,
    @MISPAR_CHODASHIM,
    @MISPAR_SHANIM,
    @ZEHUT_MEVUTACH,
    @SHEM_MEVUTACH,
    @KOD_GIMLA,
    @SHEM_GIMLA,
    @MISPAR_TIK,
    @KOD_SNIF,
    @SHEM_SNIF,
    @SHEM_PAKID,
    @MEZAHE_MSMC_SHRT,
    @MEZAHE_TVIA
)";

                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        // Map each field (the order of fields in the file corresponds to the specification)
                        cmd.Parameters.AddWithValue("@MEZAHE_SHURAT_HAZMANA", parts[0]);
                        cmd.Parameters.AddWithValue("@TAARICH_SHLICHA_LAKUPA", parts[1]);
                        cmd.Parameters.AddWithValue("@TAARICH_STATUS_ADKANI", parts[2]);
                        cmd.Parameters.AddWithValue("@KOD_KARTIS_BL", parts[3]);
                        cmd.Parameters.AddWithValue("@TEUR_KARTIS_BL", parts[4]);
                        cmd.Parameters.AddWithValue("@KOD_KARTIS_KUPA", parts[5]);
                        cmd.Parameters.AddWithValue("@TEUR_KARTIS_KUPA", parts[6]);
                        cmd.Parameters.AddWithValue("@ME_TAARICH_OMEK", parts[7]);
                        cmd.Parameters.AddWithValue("@AD_TAARICH_OMEK", parts[8]);
                        cmd.Parameters.AddWithValue("@MISPAR_YAMIM", parts[9]);
                        cmd.Parameters.AddWithValue("@MISPAR_CHODASHIM", parts[10]);
                        cmd.Parameters.AddWithValue("@MISPAR_SHANIM", parts[11]);
                        cmd.Parameters.AddWithValue("@ZEHUT_MEVUTACH", parts[12]);
                        cmd.Parameters.AddWithValue("@SHEM_MEVUTACH", parts[13]);
                        cmd.Parameters.AddWithValue("@KOD_GIMLA", parts[14]);
                        cmd.Parameters.AddWithValue("@SHEM_GIMLA", parts[15]);
                        cmd.Parameters.AddWithValue("@MISPAR_TIK", parts[16]);
                        cmd.Parameters.AddWithValue("@KOD_SNIF", parts[17]);
                        cmd.Parameters.AddWithValue("@SHEM_SNIF", parts[18]);
                        cmd.Parameters.AddWithValue("@SHEM_PAKID", parts[19]);
                        cmd.Parameters.AddWithValue("@MEZAHE_MSMC_SHRT", parts[20]);
                        cmd.Parameters.AddWithValue("@MEZAHE_TVIA", parts[21]);

                        // Execute the INSERT
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// Inserts an error record into the LogError table.
        /// </summary>
        static void LogError(string message, string technicalMessage, int logId, DateTime date)
        {
            string connStr = ConfigurationManager.AppSettings["sqlserver"];

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string insertSql = @"
INSERT INTO LogError
    (Message, TechnicalMessage, [Date], LogId)
VALUES
    (@Message, @TechnicalMessage, @Date, @LogId)";

                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Message", message);
                    cmd.Parameters.AddWithValue("@TechnicalMessage", technicalMessage);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@LogId", logId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}




