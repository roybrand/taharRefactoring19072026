using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Infrastructure.Repositories
{
    public class PdfFileRepository : IPdfFileRepository
    {
        private readonly AppDbContext _context;
        public PdfFileRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// מקבל מזהה קובץ ומחזיר אוביקט של פרטי הקובץ
        /// </summary>
        /// <param name="id">מזהה הקובץ</param>
        /// <returns>מחזירה אוביקט של פרטי הקובץ</returns>
        public async Task<PdfFile?> GetById(long id)
        {
            return await _context.PdfFiles.FirstOrDefaultAsync(pdf => pdf.RowID == id);
        }

        /// <summary>
        /// מעדכנת את עמודות בבסיס הנתונים בטבלת הקבצים אסינכרונית
        /// </summary>
        /// <param name="pdfRowId">מזהה הקובץ</param>
        /// <param name="fieldsToUpdate">שם העמודה והערך לעדכון</param>
        /// <param name="cancellationToken">אסימון לביטול הפעולה האסינכרונית בעצירת האפליקציה</param>
        /// <returns>מחזירה אוביקט המסמל את הצלחת העדכון בבסיס הנתונים </returns>
        public async Task UpdateFieldsByIdAsync(
            long pdfRowId,
            Dictionary<string, object> fieldsToUpdate,
            CancellationToken cancellationToken = default)
        {

            // טען את הישות שברצונך לעדכן
            var entity = await _context.PdfFiles
                .SingleAsync(p => p.RowID == pdfRowId, cancellationToken);

            // עדכן שדות דינמית בעזרת Reflection
            foreach (var kvp in fieldsToUpdate)
            {
                var prop = entity.GetType().GetProperty(kvp.Key);
                if (prop == null)
                    throw new InvalidOperationException($"Property '{kvp.Key}' not found on PdfFiles.");

                // המרה סוגית אם צריך (למשל string -> int וכו')
                var value = kvp.Value;
                if (value != null && !prop.PropertyType.IsAssignableFrom(value.GetType()))
                {
                    value = Convert.ChangeType(value, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                }

                prop.SetValue(entity, value);
            }

            // שמירה
            await _context.SaveChangesAsync(cancellationToken);

        }

        /// <summary>
        /// עדכון מס' דרישה על קובץ בטבלת הקבצים 
        /// + שינוי סטטוס, מזהה אישר קשר, ת. עדכון, סוג קובץ, פרטי המבקש, קוד מרפאה, תחום רפואי ועוד
        /// </summary>
        /// <param name="rowId">מזהה קובץ בטבלת הקבצים</param>
        /// <param name="requirementId">מזהה דרישה</param>
        /// <param name="pdfStatus">מזהה סטטוס קובץ</param>
        /// <returns>מחזירה אוביקט המכיל את מס' השורות שעודכנו</returns>
        public async Task<int?> AssignPdfToRqrmnt(long rowId, long requirementId, int pdfStatus)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                   "EXEC spUpdatePDFListData @RowID={0},@RequirementID={1},@PDFStatus={2}",
                   rowId, requirementId, pdfStatus
                    );
        }
        /// <summary>
        /// לאחר שיוך לדרישה PDF שליפת עבור אופןטקסט
        /// </summary>
        /// <param name="rowId">מזהה קובץ בטבלת קבצים</param>
        /// <param name="requirementId">מזהה דרישה בטבלת דרישות</param>        
        /// <returns>מחזירה אוביקט המכילה רשימה אם אלמנט אחד במקסימום המיצג את השורה של הקובץ המשויך בטבלת קבצים עם פרטים מטבלת דרישות</returns>
        public async Task<OTProcedureRowRecord?> GetAssinedPdfWithRqrmnt(long rowId, long requirementId)
        {
            var list = await _context.Set<OTProcedureRowRecord>()
                .FromSqlInterpolated($"EXEC spGetMedDocPDFToOT @DocRowID={rowId}, @CurrentRequiremntID={requirementId}")
                .ToListAsync();

            return list.FirstOrDefault();
        }

    }
}
