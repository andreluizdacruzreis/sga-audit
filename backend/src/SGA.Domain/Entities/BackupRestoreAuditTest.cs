using SGA.Domain.Common;
namespace SGA.Domain.Entities;

// Registro administrativo. Nunca armazena o arquivo do backup, nem credenciais.
public sealed class BackupRestoreAuditTest : AuditableEntity
{
    private BackupRestoreAuditTest() { }
    public BackupRestoreAuditTest(string actor) { CreatedBy = actor; }
    public Guid? BackupTargetId { get; set; } // Vínculo explícito ao recurso protegido; nulo nos registros legados.
    public string SystemName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string DatabaseName { get; set; } = "";
    public string Engine { get; set; } = "";
    public string Criticality { get; set; } = "";
    public string SourceServer { get; set; } = "";
    public string TargetEnvironment { get; set; } = "";
    public string TargetServer { get; set; } = "";
    public string BackupReference { get; set; } = "";
    public DateTimeOffset BackupTakenAt { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public int? RpoTargetMinutes { get; set; }
    public int? RtoTargetMinutes { get; set; }
    public int? ActualRecoveryMinutes { get; set; }
    public string Executor { get; set; } = "";
    public string Validator { get; set; } = "";
    public string AccessCheck { get; set; } = "Pending";
    public string SchemaCheck { get; set; } = "Pending";
    public string DataCheck { get; set; } = "Pending";
    public string ApplicationCheck { get; set; } = "Pending";
    public string Result { get; set; } = "Scheduled";
    public string FailureDescription { get; set; } = "";
    public string CorrectiveAction { get; set; } = "";
    public string CorrectionOwner { get; set; } = "";
    public DateTimeOffset? CorrectionDueAt { get; set; }
    public string TicketReference { get; set; } = "";
    public string EvidenceReference { get; set; } = "";
    public string Notes { get; set; } = "";
    public Guid? RetestOfId { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}
