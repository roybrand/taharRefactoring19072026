using System;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace PdfRequirementAssignment.Infrastructure.Repositories
{
    public class RequirementRepository : IRequirementRepository
    {
        private readonly AppDbContext _context;
        public RequirementRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// מקבל מזהה דרישה ומחזיר אוביקט של פרטי הדרישה
        /// </summary>
        /// <param name="id">מזהה הדרישה</param>
        /// <returns>מחזירה אוביקט של פרטי הדרישה</returns>
        public async Task<Requirement?> GetById(long id)
        {
            return await _context.Requirements.FirstOrDefaultAsync(r => r.RequirementID == id);
        }


        /// <summary>
        /// שינוי סטטוס פנימי לדרישה בהתאם לפרמטר שנשלח, כולל שמירת היסטורית הסטטוס וחישובי עלויות אם צריך
        /// </summary>
        /// <param name="requirementId">מזהה דרישה</param>
        /// <param name="requirementInnerStatus">מזהה סטטוס פנימי חדש לעדכון</param>
        /// <param name="updateUser">שם משתמש מעדכן</param>
        /// <returns>מחזירה אוביקט המכיל את מס' השורות שעודכנו</returns>                     
        public async Task<int?> UpdateRequirementStatusAsync(long requirementId, byte requirementInnerStatus, string updateUser,CancellationToken cancellationToken = default)
        {
           return await _context.Database.ExecuteSqlRawAsync(
                   "EXEC spChangeRequirementStatus @RequirementID={0}, @InnerStatus={1}, @UpdateUser={2}",
                   new List<object>() { requirementId, requirementInnerStatus, updateUser }, cancellationToken
                    );
           
        }


    }
}
