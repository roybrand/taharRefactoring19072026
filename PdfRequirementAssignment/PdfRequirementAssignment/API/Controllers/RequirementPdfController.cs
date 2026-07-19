using iText.Kernel.Pdf.Tagging;
using Microsoft.AspNetCore.Mvc;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure.Outbox;

namespace PdfRequirementAssignment.API.Controllers
{

    /// <summary>{
    /// Controller לניהול פעולות הקשורות לשיוך PDF לדרישה.
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class RequirementPdfController : ControllerBase
    {
        private readonly IHandShakeService _handshakeService;            //שירות להתחברות מערכות באמצעות טוקן
        private readonly RequirementPdfService _requirementPdfService;   //השירות שיבצע את לוגיקת השיוך יוזרק מהפרוגרם
        private readonly IRollbackService _rollbackService;              // אחראי על רולבק
        private readonly ILogger<RequirementPdfController> _logger;      // לוגים

        public RequirementPdfController(RequirementPdfService requirementPdfService,
            ILogger<RequirementPdfController> logger,
            IHandShakeService handShakeService,
            IRollbackService rollbackService)
        {
            _requirementPdfService = requirementPdfService;
            _logger = logger;
            _handshakeService = handShakeService;
            _rollbackService = rollbackService;
        }


        /// <summary>
        /// פעולה לשיוך PDF לדרישה.
        /// </summary>
        /// <param name="requirementId">מזהה הדרישה</param>
        /// <param name="pdfId">מזהה ה-PDF</param>
        /// <returns>תוצאה של השיוך</returns>        
        [HttpPost]
        public async Task<IActionResult> AssignPdfToRequirement(PdfRqrmntAssgnmntParams pdfRqr)
        {
            _logger.LogInformation("RequirementPdfController.AssignPdfToRequirement");

            long pdfId = pdfRqr.PdfId;
            long requirementId = pdfRqr.RequirementId;
            string token = pdfRqr.Token;
            byte innerStatus = pdfRqr.InnerStatus;
            //public async Task<IActionResult> AssignPdfToRequirement([FromQuery] long requirementId= 8011209, [FromQuery] long pdfId= 1083494, [FromQuery] string token="44",[FromQuery] byte innerStatus=13)//for comfort test in swagger
            //{
            //    long pdfId = pdfRqr.PdfId;
            //    long requirementId = pdfRqr.RequirementId;
            //    string token = pdfRqr.Token;
            //    byte innerStatus=pdfRqr.InnerStatus;
            LogicResult resCntrl = null, result = null;
            if (_handshakeService.CheckToken(token))//בקרת כניסות handShake בדיקת טוקן מול 
            {//return MsgResolverService.Resolve(EMsgKey.All_Saga_Succeed);
                _logger.LogInformation("RequirementPdfController.AssignPdfToRequirement, after token, requirementId: " + requirementId + ", pdfId: " + pdfId);
                // קריאה לשירות שמבצע את לוגיקת השיוך
                try
                {
                    result = await _requirementPdfService.AssignPdfToRequirement(requirementId, pdfId, innerStatus);
                }
                catch (Exception e)
                {
                    _logger.LogError("general catch: " + e.Message);
                    throw;
                }

                if (result.success)
                {
                    //return Ok(new { Message = $"PDF {pdfId} assigned to reuirementId {requirementId} successfully" });
                    resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Assign_Success, pdfId, requirementId);
                }
                else
                {
                    _logger.LogInformation(result.ToString());
                    resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Internal_Error, result.message);
                    //return StatusCode(500, new { Message = result.message });
                }
            }
            else
            {
                resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Bad_Token);
                //return BadRequest(new { Message = $"Check token failed" });//בדיקת הטוקן נכשלה                
            }
            return StatusCode(resCntrl.statusCode, new { Message = resCntrl.message });
        }

        /// <summary>
        /// פעולה לשיוך PDF לדרישה.
        /// </summary>
        /// <param name="UserName">שם משתמש ודומיין</param>
        /// <param name="pdfId">מזהה ה-PDF</param>
        /// <param name="Token">טוקן של handShake</param>
        /// <returns>תוצאה של ביטול השיוך</returns>        
        [HttpPost]
        public async Task<IActionResult> CancelAssignPdfToRequirement(MenualRollbackAssgnmntParams prm)
        {
            _logger.LogInformation("RequirementPdfController.CancelAssignPdfToRequirement start");
            string pdfId = prm.PdfRowId;
            string UserName = prm.UserName;
            string token = prm.Token;
            LogicResult resCntrl = null, result = null;
            if (_handshakeService.CheckToken(token))//בקרת כניסות handShake בדיקת טוקן מול 
            {
                _logger.LogInformation("RequirementPdfController.CancelAssignPdfToRequirement, after token, PdfRowId:" + pdfId);

                // קריאה לשירות שמבצע את לוגיקת ביטול השיוך
                try
                {
                    result = await _rollbackService.ManualRollback(pdfId, UserName);
                }
                catch (Exception e)
                {
                    _logger.LogError("general catch: " + e.Message);
                    throw;
                }

                if (result.success)
                {
                    //return Ok(new { Message = $"PDF {pdfId} assigned to reuirementId {requirementId} successfully" });
                    resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Cancel_Assign_Success, pdfId);
                }
                else
                {
                    _logger.LogInformation(result.ToString());
                    resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Internal_Error, result.message);
                    //return StatusCode(500, new { Message = result.message });
                }
            }
            else
            {
                resCntrl = MsgResolverService.Resolve(EMsgKey.Ctl_Bad_Token);
                //return BadRequest(new { Message = $"Check token failed" });//בדיקת הטוקן נכשלה                
            }
            return StatusCode(resCntrl.statusCode, new { Message = resCntrl.message });
        }
    
        

        [HttpGet]
        public async Task<bool> CheckServer()
        {
            _logger.LogInformation("CheckServer");
            return true;
        }


#if DEBUG
        [HttpGet]
        public IActionResult DebugGetToken()
        {
            _logger.LogInformation("GetToken start");             
            return Ok(_handshakeService.GetToken());
        }
#endif
    }
}
