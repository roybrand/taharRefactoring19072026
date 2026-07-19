using Microsoft.EntityFrameworkCore;
using PDFAttachmentAndMergeJob.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFAttachmentAndMergeJob.Infrastructure
{
    public class TaharDBContext : DbContext
    {
        public TaharDBContext(DbContextOptions<TaharDBContext> options)
           : base(options)
        {

        }

        public  DbSet<PdfJobRow> PdfListFields { get; set; }
        public DbSet<Tbl_PDFlist_StagingRow> Tbl_PDFlist_StagingRow { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Tbl_PDFlist_StagingRow>(entity =>
            {
                entity.ToTable("Tbl_PDFlist_Staging", "dbo");

                // PK
                entity.HasKey(e => e.PDFRowID);
                entity.Property(e => e.PDFRowID)
                      .ValueGeneratedNever(); // important (no identity)

                entity.Property(e => e.NewFileNameForVault)
                      .HasMaxLength(200);

            });
        }
    }
}
