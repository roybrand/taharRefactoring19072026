using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;

namespace PdfRequirementAssignment.Application.Services
{
    public static class MsgLoaderService
    {
        private static int _loaded = 0; // 0=not loaded, 1=loaded
        private static readonly object _loadLock = new();

        public static void Load()
        {


            // ירוץ פעם אחת בלבד, אטומי וספק־תחרותיות
            if (Volatile.Read(ref _loaded) == 1)
                return;

            lock (_loadLock)
            {
                if (_loaded == 1)
                    return;

            // =====================================================================
            #region ValidationFieldsStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Val_Passed_True, args =>
                new LogicResult(true, $"Validations passed as {args[0]}", false, "", 200));
            #endregion

            #region FAILURE
            MsgResolverService.Add(EMsgKey.Val_Missing_Inner_Status, args =>
                new LogicResult(false,
                               $"מצב תיק לא מתאים לשיוך לקובץ",
                               true,
                               $"RequirementInnerStatus {args[0]} is missing for RequirementId {args[1]}",
                               422));

            MsgResolverService.Add(EMsgKey.Val_Passed_False, args =>
                new LogicResult(false, $"Validations passed as {args[0]}", false, "", 422));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region CountPdfPagesStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Count_Pdf_Pages_Success, args =>
                new LogicResult(true, $"{args[0]} pages were counted in the PDF file.", false, "", 200));
            #endregion

            #region FAILURE
            MsgResolverService.Add(EMsgKey.Count_Null_Path, _ =>
                new LogicResult(false, "PDF file path is null", false, "", 422));

            MsgResolverService.Add(EMsgKey.Count_File_Not_Exists, args =>
                new LogicResult(false,
                               "הקובץ לא קיים בתיקיה הדרושה",
                               true,
                               $"CountPdfPages failed for pdfId:{args[0]}, file not exist in the combined path",
                               421));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region DeterminePdfStatusStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Determine_Pdf_Status, args =>
                new LogicResult(true, $"PDF status determined: {args[0]}", false, "", 200));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region MoveFileStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Move_No_Need, args =>
                new LogicResult(true, $"No move required for status:{args[0]}", false, "", 200));

            MsgResolverService.Add(EMsgKey.Move_Success, args =>
                new LogicResult(true, $"File moved successfully for status:{args[0]}", false, "", 200));
            #endregion


            #region FAILURE
            MsgResolverService.Add(EMsgKey.Move_Null_Path, _ =>
                new LogicResult(false, "PDF file path is null", false, "", 422));

            MsgResolverService.Add(EMsgKey.Move_Failed, args =>
                new LogicResult(false,
                               "העברת הקובץ נכשלה, בדוק האם הקובץ פתוח",
                               true,
                               $"MovePdfFile failed:{args[0]}",
                               423));

            MsgResolverService.Add(EMsgKey.Dir_Not_Exists, args =>
                new LogicResult(false,
                               "נתיב היעד חסר, פנה למנהל המערכת",
                               true,
                               $"MovePdfFile failed:{args[0]}",
                               409));

            MsgResolverService.Add(EMsgKey.Move_File_Not_Exists, args =>
                new LogicResult(false,
                               "הקובץ לא קיים בתיקיה הדרושה",
                               true,
                               $"MovePdfFile failed:{args[0]}",
                               421));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region UpdatePdfStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Update_Pdf_Success, args =>
                new LogicResult(true,
                               $"Pdf row {args[0]} Updated with status {args[1]}",
                               false, "", 200));
            #endregion


            #region FAILURE
            MsgResolverService.Add(EMsgKey.Update_Pdf_Missing_RowId, _ =>
                new LogicResult(false, "RowId is missing", false, "", 422));

            MsgResolverService.Add(EMsgKey.Update_Pdf_Failed, args =>
                new LogicResult(false,
                               $"UpdatePdf failed: {args[0]}",
                               true,
                               args[0]?.ToString() ?? "",
                               409));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region RunOtProcessStep
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Ot_Success, _ =>
                new LogicResult(true, "OT process completed successfully", false, "", 200));
            #endregion


            #region FAILURE
            MsgResolverService.Add(EMsgKey.Ot_Null, _ =>
                new LogicResult(false,
                               "OT process failed: spGetMedDocPDFToOT return null",
                               false, "", 422));

            MsgResolverService.Add(EMsgKey.Ot_Missing_File, _ =>
                new LogicResult(false,
                               "The file is not found at the path specified in the table.",
                               false, "", 421));

            MsgResolverService.Add(EMsgKey.Ot_Failed, args =>
                new LogicResult(false,
                               "OT process failed before the upload request was queued.",
                               false,
                               args[0]?.ToString() ?? "",
                               409));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region SagaRunner
            // =====================================================================

            #region SUCCESS
            MsgResolverService.Add(EMsgKey.All_Saga_Succeed, _ =>
                new LogicResult(true, "", false, "", 200));
            #endregion

            #region FAILURE
            MsgResolverService.Add(EMsgKey.Saga_Start_Failed, _ =>
                new LogicResult(false,
                               "Cannot start PDF assignment saga.",
                               false,
                               "",
                               500));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
            #region RequirementPdfService
            // =====================================================================

            #region SUCCESS
            // (אין SUCCESS מוגדר)
            #endregion


            #region FAILURE
            MsgResolverService.Add(EMsgKey.Assign_Missing_Entities, args =>
                new LogicResult(false,
                               $"Cannot start process: not found entity/ies in DB (requirementId={args[0]}, pdfId={args[1]}).",
                               false, "",
                               421));
            #endregion

            #endregion
            // =====================================================================



            // =====================================================================
             #region OutboxProcessor 
            // =====================================================================

            // --------------------------- SUCCESS ---------------------------
            #region SUCCESS

           
            // בקוד זה success=true — ממשיכים ל-retry
            MsgResolverService.Add(EMsgKey.Ob_Upload_Waiting_Retry, args =>
                new LogicResult(
                    true,
                    "failed to upload file to open text, waiting to retry",
                    false,
                    "",
                    200)); // OK - התהליך ממשיך

            
            MsgResolverService.Add(EMsgKey.Ob_UpdateRequirement_Success, args =>
                new LogicResult(
                    true,
                    $"Requirement {args[0]} updated with status {args[1]}",
                    false,
                    "",
                    200)); // OK

            #endregion
            // --------------------------- END SUCCESS ------------------------


            // --------------------------- FAILURE ---------------------------
            #region FAILURE

            
            MsgResolverService.Add(EMsgKey.Ob_RequirementId_Missing, _ =>
                new LogicResult(
                    false,
                    "RequirementId is missing",
                    false,
                    "",
                    422)); // ולידציה לוגית

            
            MsgResolverService.Add(EMsgKey.Ob_UpdateRequirement_Failed, args =>
                new LogicResult(
                    false,
                    $"UpdateRequirementStatus failed: {args[0]}",
                    true,
                    args[0]?.ToString() ?? "",
                    422)); // לוגיקה/כלל עסקי נכשלו

            // "roll back succeed"  ← לתשומת לב: בקוד הנוכחי success=false!            
            MsgResolverService.Add(EMsgKey.Ob_Rollback_Succeed, _ =>
                new LogicResult(
                    false,
                    "automatic roll back outbox succeed",
                    false,
                    "",
                    200)); // סמנטית הצלחה, אך נשארנו צמודים ל-success=false המקורי

            
            MsgResolverService.Add(EMsgKey.Ob_Rollback_Failed, _ =>
                new LogicResult(
                    false,
                    "roll back failed",
                    false,
                    "",
                    409)); // Conflict בתהליך רולבק

            #endregion
            // --------------------------- END FAILURE ------------------------

            // =====================================================================
            #endregion OutboxProcessor
            // =====================================================================

            // =====================================================================
            #region RollbackService 
            // =====================================================================

            // --------------------------- SUCCESS ---------------------------
            #region SUCCESS

            MsgResolverService.Add(EMsgKey.rb_Rollback_Succeed, args =>
               new LogicResult(
                   true,
                   $"Cancel assignment succeed for {args[0]}",
                   false,
                   "",
                   200));

            #endregion
            // --------------------------- END SUCCESS ------------------------


            // --------------------------- FAILURE ---------------------------
            #region FAILURE


            MsgResolverService.Add(EMsgKey.rb_Msg_Not_Found, _ =>
                new LogicResult(
                    true,
                    "No MSG was found for the assignment. It may be an old assignment and not done by the module.",
                    false,
                    "",
                    204)); // No Content



            #endregion
            // --------------------------- END FAILURE ------------------------

            // =====================================================================
            #endregion RollbackService
            // =====================================================================




            // =====================================================================
            #region RequirementPdfController
            // =====================================================================
            #region shared
            MsgResolverService.Add(EMsgKey.Ctl_Bad_Token, _ =>
               new LogicResult(
                   false,
                   "Check token failed",
                   true,
                   "",
                   400));

            MsgResolverService.Add(EMsgKey.Ctl_Internal_Error, args =>
                new LogicResult(
                    true,
                    $"{args[0]}",
                    true,  // להחזיר ללקוח (כבר מנוסח ציבורית משאר השכבות)
                    "",
                    500));
            #endregion shared

            #region assign
            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Ctl_Assign_Success, args =>
                new LogicResult(
                    true,
                    $"PDF {args[0]} assigned to reuirementId {args[1]} successfully",
                    true, // הודעה ציבורית
                    "",
                    200));
            #endregion
            #endregion assign


            #region cancelAssign
            #region SUCCESS
            MsgResolverService.Add(EMsgKey.Ctl_Cancel_Assign_Success, args =>
                new LogicResult(
                    true,
                    $"The assignment of PDF {args[0]} has been successfully canceled.",
                    true, // הודעה ציבורית
                    "",
                    200));
            #endregion SUCCESS
            #endregion cancelAssign
            #endregion RequirementPdfController
            // =====================================================================
            // =====================================================================

                Volatile.Write(ref _loaded, 1);
            }
        }
    }
}
