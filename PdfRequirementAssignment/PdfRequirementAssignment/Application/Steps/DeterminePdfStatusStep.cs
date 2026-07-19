using Microsoft.AspNetCore.Mvc.ModelBinding;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;

namespace PdfRequirementAssignment.Application.Steps
{
    /// <summary>
    /// עדכון סטטוס קובץ בקונטקסט התהליך בהתאמה לגורם הדורש
    /// </summary>
    public class DeterminePdfStatusStep : IProcessStep
    {

        /// <summary>
        /// בודק את סוג הדרישה - כלומר מאיזה סוג גורם הגיעה הדרישה 
        /// ומעדנת את הסטטוס של הקובץ למוכן לגורם הדורש בקונטקסט
        /// שדה זה אומנם גורם לבסיס נתונים שטוח אך חשוב עבור שליפות מהירות - (מדוע לא אינדקס?)בשלב פיתוח זה נמעט בשינויים לבסיס הנתונים
        /// </summary>
        /// <param name="context">קונטקסט התהליך</param>
        /// <returns>תוצאה עם הודעה על הסטטוס שנקבע</returns>

        public Task<LogicResult> ExecuteAsync(PdfContext context)
        {
            switch (context.RequestGroup)//אם סוג הדרישה
            {
                case ERequestGroup.SelfPatient:
                    if (context.PrintOptionCode == EPrintOptionCode.ClalitOnline)//סוג הדפסה = לכללית און ליין
                        context.PdfStatus = EPdfStatus.ReadyForOpenText;
                    else
                        context.PdfStatus = EPdfStatus.ToTransfer;
                    break;
                case ERequestGroup.Lawyers://
                    context.PdfStatus = EPdfStatus.ReadyForLawyers;
                    break;
                case ERequestGroup.NationalInsurance:
                    context.PdfStatus = EPdfStatus.ReadyForNationalInsurance;
                    break;
                case ERequestGroup.GovernmentOffices:
                    context.PdfStatus = EPdfStatus.ReadyForGovernment;
                    break;
                case ERequestGroup.Courts:
                    context.PdfStatus = EPdfStatus.ReadyForCourts;
                    break;
                case ERequestGroup.Companies://חברות
                    context.PdfStatus = EPdfStatus.ReadyForCompanies;
                    break;
                default:
                    context.PdfStatus = EPdfStatus.ToTransfer;
                    break;
            }
            return Task.FromResult(MsgResolverService.Resolve(EMsgKey.Determine_Pdf_Status, context.PdfStatus));
            //return Task.FromResult(new LogicResult(true, $"PDF status determined: {context.EPdfStatus}"));
        }

        /// <summary>
        /// מישם את רולבק עבור הממשק המוריש אך אין צורך בפעולה,
        /// מכיוון ששלב זה מסתכם בחישוב לתוך הקונטקסט
        /// </summary>       
        public Task RollbackAsync(PdfContext context)
        {
            return Task.CompletedTask;
        }
    }
}
