using System;
using System.Data;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using PdfRequirementAssignment.Infrastructure.Repositories;

namespace PdfRequirementAssignment.Application.Steps
{

    /// <summary>
    /// שלב העברת הקובץ לתיקייה המתאימה לפי גורם דורש 
    /// משתמש בסטטוס מכיוון שהוא כבר מכיל סטטוס בהתאם לגורם דורש.
    /// </summary>
    public class MoveFileStep : IProcessStep
    {
        private readonly PdfSettings _pdfSettings;//נתיבי מקור ויעד לקובץ להעברה
        private readonly ILogger<MoveFileStep> _logger;          // לוגים
        private readonly AppDbContext _dbContext;// חיבור לבסיס הנתונים
        private readonly IPdfFileRepository _pdfFileRepo;

        public MoveFileStep(AppDbContext dbContext, IOptions<PdfSettings> pdfSettings, ILogger<MoveFileStep> logger, IPdfFileRepository pdfFileRepository)
        {
            _pdfSettings = pdfSettings.Value;
            _logger = logger;
            _dbContext = dbContext;
            _pdfFileRepo = pdfFileRepository;
        }

        /// <summary>
        /// העברת הקובץ לתיקייה המתאימה לפי גורם דורש אם יש צורך בכך
        /// משתמש בסטטוס מכיוון שהוא כבר מכיל סטטוס בהתאם לגורם דורש
        /// אין צורך בארכוב עבור ביטוח לאומי? למרות שביטוח לאומי מועבר לתקיה אחרת גם הוא מאורכב באופןטקסט
        /// </summary>
        /// <param name="context">קונטקסט התהליך</param>
        /// <returns>תוצאה עם הודעה על הצלחה או כישלון העברת הקובץ</returns>
        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {
            try
            {
                switch (context.PdfStatus)
                {
                    case EPdfStatus.ReadyForOpenText:
                        if (string.IsNullOrEmpty(context.FilePath))
                            return MsgResolverService.Resolve(EMsgKey.Move_Null_Path);
                            //return new LogicResult(false, "PDF file path is null");
                        await MoveToDestDir(context);
                        break;
                    case EPdfStatus.ReadyForNationalInsurance:
                        if (string.IsNullOrEmpty(context.FilePath))
                            return MsgResolverService.Resolve(EMsgKey.Move_Null_Path);
                            //return new LogicResult(false, "PDF file path is null");
                        await MoveToDestDir(context, true);
                        break;
                    default:
                        var noMoveSagaMsg = await _dbContext.OutboxMessages.FirstOrDefaultAsync(x => x.Payload == context.OBMsgGuid);
                        if (noMoveSagaMsg != null)
                        {
                            noMoveSagaMsg.Status = EOutBoxStatus.NO_NEED_MOVE;
                            await _dbContext.SaveChangesAsync();
                        }
                        string path = Path.Combine(_pdfSettings.SourcePath, context.FilePath);
                        await _pdfFileRepo.UpdateFieldsByIdAsync(pdfRowId: context.RowId,
                            fieldsToUpdate: new Dictionary<string, object>
                            {
                                { "PdfFilepath", path},
                            });
                        context.isMoved = false;
                        context.FilePath = path;
                        //return new LogicResult(true, $"No move required for status:{context.PdfStatus}");
                        return MsgResolverService.Resolve(EMsgKey.Move_No_Need, context.PdfStatus);
                }

                return MsgResolverService.Resolve(EMsgKey.Move_Success, context.PdfStatus);
                //return new LogicResult(true, $"File moved successfully for status:{context.PdfStatus}");
            }
            catch (DirectoryNotFoundException ex)
            {
                return MsgResolverService.Resolve(EMsgKey.Dir_Not_Exists, ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                return MsgResolverService.Resolve(EMsgKey.Move_File_Not_Exists, ex.Message);
            }
            catch (Exception ex)
            {
                return MsgResolverService.Resolve(EMsgKey.Move_Failed, ex.Message);
                //return new LogicResult(false, $"MovePdfFile failed:{ex.Message}");
            }
        }

        /// <summary>
        /// מעביר קובץ לתיקיית מתאימה.
        /// בהתאם לפרמטר isBl
        /// </summary> 
        /// <param name="context">מידע על הקובץ המשויך והדרישה אליה משויך</param>
        /// <param name="isBl">האם הקובץ התבקש עי ביטוח לאומי</param>
        /// <returns>האם הקובץ הועבר בהצלחה לתקיה המתאימה</returns>
        /// <exception cref="FileNotFoundException">במידה והקובץ שבקשו להעביר על מנת לסיים את תהליך השיוך כבר נמחק עי משתמש תזרק הודעת שגיאה</exception>
        private async Task MoveToDestDir(PdfContext context, bool isBl = false)
        {

            string sourcePath = Path.Combine(_pdfSettings.SourcePath, context.FilePath);
            string targetPath = "";
            if (!isBl)//לא ביטוח לאומי
                targetPath = Path.Combine(_pdfSettings.TargetOtPath, Path.GetFileName(sourcePath));//יעד עבור ביטוח לאומי
            else//הקובץ עבור ביטוח לאומי
                targetPath = Path.Combine(_pdfSettings.TargetBlPath, $"OrderRow{context.OrderRowId}", Path.GetFileName(sourcePath));

            //עדכון טבלת הסאגה: סטטוס - לפני מעבר קובץ+עדכון הפרטים
            var sagaMsg = await _dbContext.OutboxMessages.FirstOrDefaultAsync(x => x.Payload == context.OBMsgGuid);
            if (sagaMsg != null)
                sagaMsg.Status = EOutBoxStatus.BEFORE_MOVE;
            OBAdditionalInfoOT add = new OBAdditionalInfoOT()
            {
                FilePath = targetPath,
                OriginalFilePath = sourcePath,
                DbOriginalFilePath= context.FilePath,
                PdfRowId = context.RowId,
                RequirementInnerStatus = context.RequirementInnerStatus,
                RequirementId = context.RequirementId,
                ClinicCode = context.ClinicCode,
                sagaMsgGuid = context.OBMsgGuid,
            };
            if (sagaMsg != null)
                sagaMsg.AdditionalInfo = JsonSerializer.Serialize(add);
            await _dbContext.SaveChangesAsync();
            //---------------------------------

            if (!File.Exists(sourcePath))//יתכן והקובץ נמחק ידנית ע"י המשתמש
                throw new FileNotFoundException($"The file is not found in the source: {sourcePath}");

            var targetDirectory = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrWhiteSpace(targetDirectory))
                Directory.CreateDirectory(targetDirectory);//יוצר את תקית היעד אם עוד לא קיימת

            context.OriginalFilePath = sourcePath;//מעדכן בקונטסט את נתיב המקור
            context.FilePath = targetPath;       //מעדכן בקונטסט את נתיב היעד 
            context.DbOriginalFilePath = _pdfSettings.SourcePath;
            
            File.Move(sourcePath, targetPath, overwrite: true);
            context.isMoved = true;

            //עדכון סטטוס בטבלת אאוטבוקס 
            if (sagaMsg != null)
                sagaMsg.Status = EOutBoxStatus.AFTER_MOVE;
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// מחזיר את הקובץ למיקום המקורי במקרה של כישלון באחד השלבים הבאים
        /// </summary>
        public async Task RollbackAsync(PdfContext context)
        {
            if (context.isMoved != null && context.isMoved == false)//טופל אך לא עבר
            {
                string src = _pdfSettings.SourcePath + @"\";
                string path = (await _dbContext.PdfFiles.FirstAsync(x => x.RowID == context.RowId)).PdfFilepath;
                path = path.StartsWith(src, StringComparison.Ordinal)
                    ? path.Substring(src.Length)
                    : path;

                await _pdfFileRepo.UpdateFieldsByIdAsync(pdfRowId: context.RowId,
                    fieldsToUpdate: new Dictionary<string, object>
                    {
                        { "PdfFilepath", path},
                    });
            }

            if (string.IsNullOrEmpty(context.OriginalFilePath) || string.IsNullOrEmpty(context.FilePath))
                return;

            try
            {
                if (File.Exists(context.FilePath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(context.OriginalFilePath)!);
                    File.Move(context.FilePath, context.OriginalFilePath, overwrite: true);
                    context.FilePath = context.OriginalFilePath;
                }
            }
            catch (Exception ex)
            {
                // שגיאה ב-Rollback לא עוצרת את התהליך
                //TODO מדוע אין טיפול בשגיאה? האם הוספת לוג תספיק?
                _logger.LogError("failed to moveFile, pdfId: " + context.RowId + ", src:" + context.OriginalFilePath + ", dest:" + context.FilePath);
            }
        }
    }
}
