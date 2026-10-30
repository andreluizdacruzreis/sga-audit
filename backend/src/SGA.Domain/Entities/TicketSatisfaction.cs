using SGA.Domain.Common;
namespace SGA.Domain.Entities;

// An immutable resolution snapshot: reopening does not erase this cycle.
public sealed class TicketResolutionCycle : AuditableEntity
{
    private TicketResolutionCycle() { }
    public TicketResolutionCycle(ServiceTicket ticket, string actor)
    {
        if (!ticket.ResolutionCycleId.HasValue || !ticket.ResolvedAt.HasValue || ticket.State != "Resolved")
            throw new ArgumentException("O chamado precisa de uma resolução válida.");
        Id = ticket.ResolutionCycleId.Value;
        TicketId = ticket.Id;
        RequesterUserId = ticket.RequesterUserId;
        DepartmentId = ticket.DepartmentId;
        AssignedUserId = ticket.AssignedUserId;
        ResolvedAt = ticket.ResolvedAt.Value;
        DueAt = ticket.DueAt;
        CreatedBy = actor;
    }
    public Guid TicketId { get; private set; }
    public Guid RequesterUserId { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid? AssignedUserId { get; private set; }
    public DateTimeOffset ResolvedAt { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
}

public sealed class TicketSatisfactionRating : AuditableEntity
{
    private TicketSatisfactionRating() { }
    public TicketSatisfactionRating(Guid cycleId, Guid userId, int score, string? comment, string actor)
    {
        if (cycleId == Guid.Empty || userId == Guid.Empty || score is < 1 or > 5)
            throw new ArgumentException("Escolha uma nota inteira de 1 a 5 estrelas.");
        var text = comment?.Trim() ?? "";
        if (text.Length > 2000) throw new ArgumentException("O comentário permite até 2000 caracteres.");
        CycleId = cycleId;
        UserId = userId;
        Score = score;
        Comment = text;
        CreatedBy = actor;
    }
    public Guid CycleId { get; private set; }
    public Guid UserId { get; private set; }
    public int Score { get; private set; }
    public string Comment { get; private set; } = "";
}
