using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class BackupTarget : AuditableEntity
{
    private BackupTarget() { }
    public BackupTarget(string actor) { CreatedBy = actor; }
    public Guid? ManagedAssetId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Product { get; set; } = "";
    public string Customer { get; set; } = "";
    public string Environment { get; set; } = "Production";
    public string Kind { get; set; } = "Database";
    public string Criticality { get; set; } = "High";
    public string Notes { get; set; } = "";
    public bool Active { get; set; } = true;
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}
public sealed class BackupRoutine : AuditableEntity
{
    private BackupRoutine() { }
    public BackupRoutine(string actor) { CreatedBy = actor; }
    public Guid TargetId { get; set; }
    public string Name { get; set; } = "";
    public Guid OwnerUserId { get; set; }
    public string Frequency { get; set; } = "Daily";
    public int RunAtMinutes { get; set; }
    public int Weekday { get; set; }
    public int DayOfMonth { get; set; } = 1;
    public int MonthOfYear { get; set; } = 1;
    public DateOnly StartOn { get; set; }
    public int GraceMinutes { get; set; } = 120;
    public int RetentionDays { get; set; } = 30;
    public int RpoMinutes { get; set; } = 1440;
    public int RtoMinutes { get; set; } = 240;
    public int RestoreIntervalDays { get; set; } = 90;
    public string StorageLocation { get; set; } = "";
    public string Encryption { get; set; } = "Unknown";
    public string Protection { get; set; } = "Unknown";
    public string ControlsEvidence { get; set; } = "";
    public string PolicyReference { get; set; } = "";
    public bool Active { get; set; } = true;
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}
public sealed class BackupRun : AuditableEntity
{
    private BackupRun() { }
    public BackupRun(string actor) { CreatedBy = actor; }
    public Guid RoutineId { get; set; }
    public DateTimeOffset ScheduledFor { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset EndedAt { get; set; }
    public DateTimeOffset? RecoveryPointAt { get; set; }
    public string Outcome { get; set; } = "Failed";
    public long? SizeBytes { get; set; }
    public string Evidence { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool Voided { get; private set; }
    public string VoidReason { get; private set; } = "";
    public void Invalidate(string reason, string actor) { Voided = true; VoidReason = reason; Touch(actor); }
    public string FollowUp { get; set; } = "";
    public string PolicySnapshotJson { get; set; } = "";
    public DateTimeOffset RetainUntil { get; set; }
}
public sealed class BackupRestoreTest : AuditableEntity
{
    private BackupRestoreTest() { }
    public BackupRestoreTest(string actor) { CreatedBy = actor; }
    public Guid RoutineId { get; set; }
    public Guid RunId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset EndedAt { get; set; }
    public string Outcome { get; set; } = "Failed";
    public bool IntegrityVerified { get; set; }
    public int RtoMinutesSnapshot { get; set; }
    public string Evidence { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool Voided { get; private set; }
    public string VoidReason { get; private set; } = "";
    public void Invalidate(string reason, string actor) { Voided = true; VoidReason = reason; Touch(actor); }
    public string FollowUp { get; set; } = "";
}
