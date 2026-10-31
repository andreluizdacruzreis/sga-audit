using SGA.Domain.Common;

namespace SGA.Domain.Entities;

/// <summary>Inventário de operações de tratamento. NUNCA cadastrar informações de titulares individuais.</summary>
public sealed class RopaActivity : AuditableEntity
{
    private RopaActivity() { }
    public RopaActivity(string actor) { CreatedBy = actor; }

    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string BusinessProcess { get; set; } = "";
    public string Purpose { get; set; } = "";
    public string AgentRole { get; set; } = "CONTROLLER";
    public Guid? DepartmentId { get; set; }
    public Guid OwnerUserId { get; set; }
    public Guid? ReviewerUserId { get; set; }
    public Guid? CompanyApplicationId { get; set; }
    public string ControllerName { get; set; } = "";
    public string NecessityJustification { get; set; } = "";
    public string LegalBasis { get; set; } = "";
    public string LegalBasisJustification { get; set; } = "";
    public string DataCategoriesJson { get; set; } = "[]";
    public string SubjectCategoriesJson { get; set; } = "[]";
    public string SecurityMeasuresJson { get; set; } = "[]";
    public string SharingDescription { get; set; } = "";
    public bool InternationalTransfer { get; set; }
    public string TransferCountry { get; set; } = "";
    public string TransferMechanism { get; set; } = "";
    public bool IncludesMinors { get; set; }
    public string MinorsSafeguards { get; set; } = "";
    public string RetentionRule { get; set; } = "";
    public string DisposalMethod { get; set; } = "";
    public string NonDigitalJustification { get; set; } = "";
    public string Status { get; set; } = "DRAFT";
    public int ApprovedVersion { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public DateTimeOffset? ApprovedAt { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTimeOffset? NextReviewDueAt { get; set; }
    public DateTimeOffset? RetiredAt { get; set; }

    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}

/// <summary>Registro imutável por API; contém snapshot aprovado e eventos de workflow.</summary>
public sealed class RopaHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ActivityId { get; set; }
    public int ApprovedVersion { get; set; }
    public string Action { get; set; } = "";
    public string Actor { get; set; } = "";
    public string Reason { get; set; } = "";
    public string SnapshotJson { get; set; } = "{}";
    public string SnapshotSha256 { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
