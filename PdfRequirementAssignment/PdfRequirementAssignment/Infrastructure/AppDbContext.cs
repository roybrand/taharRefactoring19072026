using Microsoft.EntityFrameworkCore;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Requirement> Requirements {  get; set; }              // טבלת דרישות
        public DbSet<PdfFile> PdfFiles {  get; set; }                      // טבלת קבצים
        public DbSet<OutboxMessage> OutboxMessages {  get; set; }          // טבלת סטטוס לתהליך - צעד אסינכרוני

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Requirement>().ToTable("Requirements").HasKey(r=>r.RequirementID);
            modelBuilder.Entity<PdfFile>().ToTable("Tbl_PDFlist").HasKey(p=>p.RowID);
            modelBuilder.Entity<OutboxMessage>().ToTable("OutboxMessages");
            modelBuilder.Entity<OTProcedureRowRecord>().ToView(null).HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
