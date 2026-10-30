using SGA.Domain.Common;
namespace SGA.Domain.Entities;

// Administrative chain of custody. No backup bytes or credentials are stored here.
public sealed class DatabaseBackupDelivery : AuditableEntity
{
    private DatabaseBackupDelivery() { }
    public DatabaseBackupDelivery(string actor) { CreatedBy = actor; }
    public Guid? SourceId { get; set; }
    public string SystemName { get; set; } = "";
    public string ServerName { get; set; } = "";
    public string DatabaseName { get; set; } = "";
    public Guid RequesterUserId { get; set; }
    public Guid? JobId { get; set; }
    public string SourceName { get; set; } = "";
    public string Environment { get; set; } = "";
    public string Purpose { get; set; } = "";
    public string TicketReference { get; set; } = "";
    public string RecipientType { get; set; } = ""; // Development, QA, Customer, Other
    public string RecipientName { get; set; } = "";
    public string RecipientContact { get; set; } = "";
    public string DataClassification { get; set; } = ""; // Internal, Confidential, Restricted
    public string Safeguards { get; set; } = "";
    public string State { get; set; } = "Requested";
    public string ApprovalReason { get; set; } = "";
    public string ApprovedBy { get; set; } = "";
    public DateTimeOffset? ApprovedAt { get; set; }
    public string DeliveryChannel { get; set; } = "";
    public string DeliveryReference { get; set; } = "";
    public string DeliveredBy { get; set; } = "";
    public DateTimeOffset? DeliveredAt { get; set; }
    public DateTimeOffset? AccessExpiresAt { get; set; }
    public string AcknowledgementEvidence { get; set; } = "";
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public string RevocationEvidence { get; set; } = "";
    public DateTimeOffset? RevokedAt { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}
