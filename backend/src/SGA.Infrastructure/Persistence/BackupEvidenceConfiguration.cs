using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class BackupEvidenceConfiguration : IEntityTypeConfiguration<BackupEvidence>
{
    public void Configure(EntityTypeBuilder<BackupEvidence> b)
    {
        b.ToTable("backup_evidence",t=>{
            t.HasCheckConstraint("CK_backup_evidence_parent","(\"RunId\" IS NOT NULL AND \"RestoreTestId\" IS NULL) OR (\"RunId\" IS NULL AND \"RestoreTestId\" IS NOT NULL)");
            t.HasCheckConstraint("CK_backup_evidence_size","\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
            t.HasCheckConstraint("CK_backup_evidence_media","\"MediaType\" IN ('application/pdf','image/png','image/jpeg','text/plain','text/csv')");
        });b.HasKey(x=>x.Id);
        b.Property(x=>x.OriginalFileName).HasMaxLength(160).IsRequired();b.Property(x=>x.FileName).HasMaxLength(100).IsRequired();
        b.Property(x=>x.MediaType).HasMaxLength(80).IsRequired();b.Property(x=>x.Content).HasColumnType("bytea").IsRequired();
        b.Property(x=>x.Sha256).HasMaxLength(64).IsRequired();b.Property(x=>x.Description).HasMaxLength(1000).IsRequired();
        b.Property(x=>x.VoidReason).HasMaxLength(1000).IsRequired();
        b.HasOne<BackupRun>().WithMany().HasForeignKey(x=>x.RunId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<BackupRestoreTest>().WithMany().HasForeignKey(x=>x.RestoreTestId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.RunId,x.Sha256}).IsUnique().HasFilter("\"RunId\" IS NOT NULL AND \"Voided\" = false");
        b.HasIndex(x=>new{x.RestoreTestId,x.Sha256}).IsUnique().HasFilter("\"RestoreTestId\" IS NOT NULL AND \"Voided\" = false");
    }
}
