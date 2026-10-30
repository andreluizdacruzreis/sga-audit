using SGA.Domain.Common;
namespace SGA.Domain.Entities;

// Credentials are persisted only as authenticated ciphertext, with the key outside the database.
public sealed class DatabaseBackupSource : AuditableEntity
{
    private DatabaseBackupSource() { }
    public DatabaseBackupSource(string actor) { CreatedBy=actor; }
    public string Name { get; set; } = "";
    public string Environment { get; set; } = "Homologation";
    public string ConnectionKey { get; set; } = "";
    public string Server { get; set; } = "";
    public int Port { get; set; } = 5432;
    public string DatabaseName { get; set; } = "";
    public string Username { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public string EncryptedConnection { get; set; } = "";
    public bool Active { get; set; } = true;
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision=Guid.NewGuid();Touch(actor); }
}
public sealed class DatabaseBackupGrant
{
    public Guid SourceId { get; set; }
    public Guid UserId { get; set; }
    public bool CanRequest { get; set; }
    public bool CanDownload { get; set; }
}
public sealed class DatabaseBackupJob : AuditableEntity
{
    private DatabaseBackupJob() { }
    public DatabaseBackupJob(string actor) { CreatedBy=actor; }
    public Guid SourceId { get; set; }
    public Guid RequestedByUserId { get; set; }
    public string SourceName { get; set; } = "";
    public string Environment { get; set; } = "";
    public string Reason { get; set; } = "";
    public string State { get; set; } = "Queued";
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public long SizeBytes { get; set; }
    public string Sha256 { get; set; } = "";
    public string ResultCode { get; set; } = "";
}
