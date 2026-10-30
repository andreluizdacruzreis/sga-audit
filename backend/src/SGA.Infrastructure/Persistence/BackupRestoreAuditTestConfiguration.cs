using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;

public sealed class BackupRestoreAuditTestConfiguration : IEntityTypeConfiguration<BackupRestoreAuditTest>
{
    public void Configure(EntityTypeBuilder<BackupRestoreAuditTest> b)
    {
        b.ToTable("backup_restore_audit_tests", t => {
            t.HasCheckConstraint("CK_restore_audit_result", "\"Result\" IN ('Scheduled','Running','Passed','PassedWithRemarks','Failed','Inconclusive')");
            foreach (var field in new[] {"AccessCheck","SchemaCheck","DataCheck","ApplicationCheck"})
                t.HasCheckConstraint("CK_restore_audit_" + field, "\"" + field + "\" IN ('Pending','Passed','Failed','NotApplicable')");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.SystemName).HasMaxLength(180).IsRequired();
        b.Property(x => x.CustomerName).HasMaxLength(180).IsRequired();
        b.Property(x => x.DatabaseName).HasMaxLength(180).IsRequired();
        b.Property(x => x.Engine).HasMaxLength(50).IsRequired();
        b.Property(x => x.Criticality).HasMaxLength(30).IsRequired();
        b.Property(x => x.SourceServer).HasMaxLength(253).IsRequired();
        b.Property(x => x.TargetEnvironment).HasMaxLength(50).IsRequired();
        b.Property(x => x.TargetServer).HasMaxLength(253).IsRequired();
        b.Property(x => x.BackupReference).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Executor).HasMaxLength(254).IsRequired();
        b.Property(x => x.Validator).HasMaxLength(254).IsRequired();
        b.Property(x => x.AccessCheck).HasMaxLength(20).IsRequired();
        b.Property(x => x.SchemaCheck).HasMaxLength(20).IsRequired();
        b.Property(x => x.DataCheck).HasMaxLength(20).IsRequired();
        b.Property(x => x.ApplicationCheck).HasMaxLength(20).IsRequired();
        b.Property(x => x.Result).HasMaxLength(30).IsRequired();
        b.Property(x => x.FailureDescription).HasMaxLength(2000).IsRequired();
        b.Property(x => x.CorrectiveAction).HasMaxLength(2000).IsRequired();
        b.Property(x => x.CorrectionOwner).HasMaxLength(254).IsRequired();
        b.Property(x => x.TicketReference).HasMaxLength(250).IsRequired();
        b.Property(x => x.EvidenceReference).HasMaxLength(1000).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(2000).IsRequired();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => new { x.Result, x.CreatedAt });
        b.HasIndex(x => new { x.SystemName, x.DatabaseName });
        b.HasIndex(x => x.RetestOfId);
        b.HasIndex(x => x.BackupTargetId);
        b.HasOne<BackupTarget>().WithMany().HasForeignKey(x => x.BackupTargetId).OnDelete(DeleteBehavior.Restrict);
    }
}
