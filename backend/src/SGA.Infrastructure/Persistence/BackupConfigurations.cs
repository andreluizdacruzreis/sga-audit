using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class BackupTargetConfiguration : IEntityTypeConfiguration<BackupTarget>
{
    public void Configure(EntityTypeBuilder<BackupTarget> b)
    {
        b.ToTable("backup_targets"); b.HasKey(x=>x.Id);
        b.Property(x=>x.Code).HasMaxLength(80).IsRequired(); b.HasIndex(x=>x.Code).IsUnique();
        b.Property(x=>x.Name).HasMaxLength(180).IsRequired();
        b.Property(x=>x.Product).HasMaxLength(120).IsRequired();b.Property(x=>x.Customer).HasMaxLength(160).IsRequired();
        b.Property(x=>x.Environment).HasMaxLength(30).IsRequired();b.Property(x=>x.Kind).HasMaxLength(30).IsRequired();
        b.Property(x=>x.Criticality).HasMaxLength(30).IsRequired();b.Property(x=>x.Notes).HasMaxLength(2000).IsRequired();
        b.HasOne<ManagedAsset>().WithMany().HasForeignKey(x=>x.ManagedAssetId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>x.ManagedAssetId);
        b.Property(x=>x.Revision).IsConcurrencyToken();
    }
}
internal sealed class BackupRoutineConfiguration : IEntityTypeConfiguration<BackupRoutine>
{
    public void Configure(EntityTypeBuilder<BackupRoutine> b)
    {
        b.ToTable("backup_routines",t=>{
            t.HasCheckConstraint("CK_backup_routine_limits","\"RunAtMinutes\" BETWEEN 0 AND 1439 AND \"Weekday\" BETWEEN 0 AND 6 AND \"DayOfMonth\" BETWEEN 1 AND 31 AND \"MonthOfYear\" BETWEEN 1 AND 12 AND \"GraceMinutes\" BETWEEN 0 AND 10080 AND \"RetentionDays\" BETWEEN 1 AND 36500 AND \"RpoMinutes\" BETWEEN 1 AND 525600 AND \"RtoMinutes\" BETWEEN 1 AND 525600 AND \"RestoreIntervalDays\" BETWEEN 1 AND 3660");
            t.HasCheckConstraint("CK_backup_routine_frequency","\"Frequency\" IN ('Daily','Weekly','Monthly','Yearly')");
        });b.HasKey(x=>x.Id);
        b.Property(x=>x.Name).HasMaxLength(160).IsRequired();b.Property(x=>x.Frequency).HasMaxLength(30).IsRequired();
        b.Property(x=>x.StorageLocation).HasMaxLength(500).IsRequired();b.Property(x=>x.Encryption).HasMaxLength(30).IsRequired();
        b.Property(x=>x.Protection).HasMaxLength(30).IsRequired();b.Property(x=>x.ControlsEvidence).HasMaxLength(2000).IsRequired();
        b.Property(x=>x.PolicyReference).HasMaxLength(500).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();
        b.HasOne<BackupTarget>().WithMany().HasForeignKey(x=>x.TargetId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x=>x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.TargetId,x.Active});b.HasIndex(x=>new{x.TargetId,x.Name}).IsUnique();
    }
}
internal sealed class BackupRunConfiguration : IEntityTypeConfiguration<BackupRun>
{
    public void Configure(EntityTypeBuilder<BackupRun> b)
    {
        b.ToTable("backup_runs",t=>{
            t.HasCheckConstraint("CK_backup_run_dates","\"EndedAt\" >= \"StartedAt\" AND \"RetainUntil\" >= \"EndedAt\" AND (\"RecoveryPointAt\" IS NULL OR \"RecoveryPointAt\" <= \"EndedAt\")");
            t.HasCheckConstraint("CK_backup_run_success","\"Outcome\" <> 'Success' OR (\"RecoveryPointAt\" IS NOT NULL AND \"SizeBytes\" IS NOT NULL AND \"SizeBytes\" > 0)");
            t.HasCheckConstraint("CK_backup_run_outcome","\"Outcome\" IN ('Success','Warning','Failed') AND (\"SizeBytes\" IS NULL OR \"SizeBytes\" >= 0)");
        });b.HasKey(x=>x.Id);b.Property(x=>x.Outcome).HasMaxLength(30).IsRequired();
        b.Property(x=>x.Evidence).HasMaxLength(2000).IsRequired();b.Property(x=>x.Notes).HasMaxLength(2000).IsRequired();
        b.Property(x=>x.VoidReason).HasMaxLength(1000).IsRequired();b.Property(x=>x.FollowUp).HasMaxLength(2000).IsRequired();b.Property(x=>x.PolicySnapshotJson).HasColumnType("text").IsRequired();
        b.HasOne<BackupRoutine>().WithMany().HasForeignKey(x=>x.RoutineId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.RoutineId,x.ScheduledFor,x.StartedAt,x.EndedAt}).IsUnique().HasFilter("\"Voided\" = false");b.HasIndex(x=>x.EndedAt);
    }
}
internal sealed class BackupRestoreConfiguration : IEntityTypeConfiguration<BackupRestoreTest>
{
    public void Configure(EntityTypeBuilder<BackupRestoreTest> b)
    {
        b.ToTable("backup_restore_tests",t=>{
            t.HasCheckConstraint("CK_backup_restore_dates","\"EndedAt\" >= \"StartedAt\" AND \"RtoMinutesSnapshot\" > 0");
            t.HasCheckConstraint("CK_backup_restore_outcome","\"Outcome\" IN ('Success','Failed') AND (\"Outcome\" <> 'Success' OR \"IntegrityVerified\")");
        });b.HasKey(x=>x.Id);b.Property(x=>x.Outcome).HasMaxLength(30).IsRequired();
        b.Property(x=>x.Evidence).HasMaxLength(2000).IsRequired();b.Property(x=>x.Notes).HasMaxLength(2000).IsRequired();
        b.Property(x=>x.VoidReason).HasMaxLength(1000).IsRequired();b.Property(x=>x.FollowUp).HasMaxLength(2000).IsRequired();
        b.HasOne<BackupRoutine>().WithMany().HasForeignKey(x=>x.RoutineId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<BackupRun>().WithMany().HasForeignKey(x=>x.RunId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>new{x.RoutineId,x.EndedAt});
        b.HasIndex(x=>new{x.RunId,x.StartedAt,x.EndedAt}).IsUnique().HasFilter("\"Voided\" = false");
    }
}
