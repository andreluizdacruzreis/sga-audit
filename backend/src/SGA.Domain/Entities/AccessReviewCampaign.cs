using SGA.Domain.Common;

namespace SGA.Domain.Entities;

public sealed class AccessReviewCampaign : AuditableEntity
{
    private AccessReviewCampaign() { }
    public AccessReviewCampaign(string name, Guid reviewerUserId, DateOnly dueDate,
        Guid? departmentId, Guid? assetId, string actor)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 160)
            throw new ArgumentException("Informe um nome de até 160 caracteres.");
        if (reviewerUserId == Guid.Empty) throw new ArgumentException("Responsável obrigatório.");
        Name = name.Trim(); ReviewerUserId = reviewerUserId; DueDate = dueDate;
        DepartmentId = departmentId; AssetId = assetId; CreatedBy = actor;
    }
    public string Name { get; private set; } = string.Empty;
    public Guid ReviewerUserId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public Guid? AssetId { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Complete(string actor)
    {
        if (CompletedAt != null) throw new InvalidOperationException("Campanha já concluída.");
        CompletedAt = DateTimeOffset.UtcNow; Revision = Guid.NewGuid(); Touch(actor);
    }
}
