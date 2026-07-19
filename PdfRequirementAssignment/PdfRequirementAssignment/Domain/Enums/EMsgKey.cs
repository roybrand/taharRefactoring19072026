namespace PdfRequirementAssignment.Domain.Enums
{
    namespace PdfRequirementAssignment.Application.Services
    {
        public enum EMsgKey
        {
            // ValidationFieldsStep
            Val_Passed_True,
            Val_Missing_Inner_Status,
            Val_Passed_False,

            //CountPdfPagesStep
            Count_Pdf_Pages_Success,
            Count_Null_Path,
            Count_File_Not_Exists,

            // DeterminePdfStatusStep
            Determine_Pdf_Status,

            // MoveFileStep
            Move_No_Need,
            Move_Success,
            Move_Null_Path,
            Move_Failed,
            Dir_Not_Exists,
            Move_File_Not_Exists,

            // UpdatePdfStep
            Update_Pdf_Success,
            Update_Pdf_Missing_RowId,
            Update_Pdf_Failed,

            // RunOtProcessStep
            Ot_Success,
            Ot_Null,
            Ot_Missing_File,
            Ot_Failed,

            // SagaRunner
            All_Saga_Succeed,
            Saga_Start_Failed,

            // RequirementPdfService
            Assign_Missing_Entities,


            // OutboxProcessor 
            Ob_Upload_Waiting_Retry,              // "failed to upload file to open text, waiting to retry"
            Ob_RequirementId_Missing,             // "RequirementId is missing"
            Ob_UpdateRequirement_Success,         // $"Requirement {id} updated with status {status}"
            Ob_UpdateRequirement_Failed,          // $"UpdateRequirementStatus failed: {ex.Message}"
            Ob_Rollback_Succeed,                  // "roll back succeed" (בקוד הנוכחי success=false)
            Ob_Rollback_Failed ,                   // "roll back failed"


            // ---- RollbackService  ----
            rb_Rollback_Succeed,
            rb_Msg_Not_Found,                //OutboxMessage לא נמצא            


            // ---- RequirementPdfController  ----
            //shared
            Ctl_Bad_Token,             // כשל אימות טוקן
            Ctl_Internal_Error,  // כשל פנימי (service)

            //assignment
            Ctl_Assign_Success,        // הצלחה ב-assign            


            //cancel_assignment
            Ctl_Cancel_Assign_Success,        // הצלחה ב-assign            
            

        }
    }
}
