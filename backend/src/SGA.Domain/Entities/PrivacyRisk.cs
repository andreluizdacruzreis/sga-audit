using SGA.Domain.Common;

namespace SGA.Domain.Entities;

/// <summary>Avaliação de risco associada a uma operação ROPA. Nunca guardar dados de titulares.</summary>
public sealed class PrivacyRisk : AuditableEntity
{
    private PrivacyRisk() { }
    public PrivacyRisk(string actor, Guid creatorId) { CreatedBy = actor; CreatedByUserId = creatorId; }
    public Guid RopaActivityId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public Guid? ReviewerUserId { get; set; }
    public Guid? ActionPlanId { get; set; }
    public string Title { get; set; } = "";
    public string Threat { get; set; } = "";
    public string PotentialHarm { get; set; } = "";
    public string ExistingControls { get; set; } = "";
    public string Mitigation { get; set; } = "";
    public int Likelihood { get; set; } = 1;
    public int Impact { get; set; } = 1;
    public int ResidualLikelihood { get; set; } = 1;
    public int ResidualImpact { get; set; } = 1;
    public string Status { get; set; } = "DRAFT";
    public bool RipdEvaluationRequired { get; set; }
    public string RipdJustification { get; set; } = "";
    public string ReviewNote { get; set; } = "";
    public DateTimeOffset? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public Guid Revision { get; set; } = Guid.NewGuid();
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}

/// <summary>Evento append-only de criação, atualização e decisão, com hash do estado.</summary>
public sealed class PrivacyRiskEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RiskId { get; set; }
    public string Action { get; set; } = "";
    public string Actor { get; set; } = "";
    public string Note { get; set; } = "";
    public string StateSha256 { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
