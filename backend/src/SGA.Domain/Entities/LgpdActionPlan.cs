using SGA.Domain.Common;

namespace SGA.Domain.Entities;

/// <summary>Plano de ação ligado a uma operação ROPA. Não guardar dados reais de titulares.</summary>
public sealed class LgpdActionPlan : AuditableEntity
{
    private LgpdActionPlan() { }
    public LgpdActionPlan(string actor, Guid creatorId) { CreatedBy = actor; CreatedByUserId = creatorId; }

    public Guid RopaActivityId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "MEDIUM";
    public string Status { get; set; } = "OPEN";
    public Guid CreatedByUserId { get; set; }
    public Guid ResponsibleUserId { get; set; }
    public Guid? ValidatorUserId { get; set; }
    public DateTimeOffset DueAt { get; set; }
    public string Resolution { get; set; } = "";
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public string? ClosedBy { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();

    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}

/// <summary>Evidência por referência HTTPS; arquivo físico não é armazenado nesta fase.</summary>
public sealed class LgpdActionEvidence
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlanId { get; set; }
    public string Label { get; set; } = "";
    public string Url { get; set; } = "";
    public string AddedBy { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Trilha append-only por API com hash de metadados da operação.</summary>
public sealed class LgpdActionEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlanId { get; set; }
    public string Action { get; set; } = "";
    public string Actor { get; set; } = "";
    public string Note { get; set; } = "";
    public string StateSha256 { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
