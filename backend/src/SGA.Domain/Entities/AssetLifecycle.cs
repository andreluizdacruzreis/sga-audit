using SGA.Domain.Common;

namespace SGA.Domain.Entities;

/// <summary>Registro imutável de uma transição patrimonial; não altera custódia ou inventário.</summary>
public sealed class AssetLifecycleEvent : AuditableEntity
{
    private AssetLifecycleEvent() { }
    public AssetLifecycleEvent(Guid assetId, string fromStage, string toStage, string reason, string evidence,
        Guid actorUserId, DateTimeOffset occurredAt, string actor)
    {
        if (assetId == Guid.Empty || actorUserId == Guid.Empty) throw new ArgumentException("Ativo e responsável são obrigatórios.");
        if (!AssetLifecycleStages.All.Contains(fromStage) || !AssetLifecycleStages.All.Contains(toStage))
            throw new ArgumentException("Etapa de ciclo de vida desconhecida.");
        if (!AssetLifecycleStages.CanTransition(fromStage, toStage))
            throw new ArgumentException("Transição de ciclo de vida não permitida.");
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 20 || reason.Length > 2000)
            throw new ArgumentException("Justificativa deve ter de 20 a 2000 caracteres.");
        if (evidence?.Length > 1000) throw new ArgumentException("Referência de evidência excede 1000 caracteres.");
        if (occurredAt > DateTimeOffset.UtcNow.AddMinutes(5) || occurredAt < DateTimeOffset.UtcNow.AddYears(-10))
            throw new ArgumentException("Data do evento fora do intervalo permitido.");
        AssetId = assetId; FromStage = fromStage; ToStage = toStage;
        Reason = reason.Trim(); EvidenceReference = evidence?.Trim() ?? "";
        ActorUserId = actorUserId; OccurredAt = occurredAt; CreatedBy = actor;
    }
    public Guid AssetId { get; private set; }
    public string FromStage { get; private set; } = "";
    public string ToStage { get; private set; } = "";
    public string Reason { get; private set; } = "";
    public string EvidenceReference { get; private set; } = "";
    public Guid ActorUserId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AssetLifecycleState : AuditableEntity
{
    private AssetLifecycleState() { }
    public AssetLifecycleState(Guid assetId, string actor)
    {
        if (assetId == Guid.Empty) throw new ArgumentException("Ativo inválido.");
        AssetId = assetId; Stage = AssetLifecycleStages.Registered; CreatedBy = actor;
    }
    public Guid AssetId { get; private set; }
    public string Stage { get; private set; } = AssetLifecycleStages.Registered;
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Transition(string next, string actor)
    {
        if (!AssetLifecycleStages.CanTransition(Stage, next)) throw new ArgumentException("Transição não permitida.");
        Stage = next; Revision = Guid.NewGuid(); Touch(actor);
    }
}

public static class AssetLifecycleStages
{
    public const string Registered = "Registered";
    public const string Available = "Available";
    public const string InUse = "InUse";
    public const string Maintenance = "Maintenance";
    public const string Retired = "Retired";
    public const string Disposed = "Disposed";
    public static readonly string[] All = [Registered, Available, InUse, Maintenance, Retired, Disposed];
    public static bool CanTransition(string previous, string next) => (previous, next) switch
    {
        (Registered, Available) => true,
        (Available, InUse) or (Available, Maintenance) or (Available, Retired) => true,
        (InUse, Available) or (InUse, Maintenance) => true,
        (Maintenance, Available) or (Maintenance, InUse) or (Maintenance, Retired) => true,
        (Retired, Available) or (Retired, Disposed) => true,
        _ => false
    };
}
