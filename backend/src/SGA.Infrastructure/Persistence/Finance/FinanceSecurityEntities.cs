namespace SGA.Infrastructure.Persistence.Finance;

public sealed class FinanceCompany
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByLoginId { get; set; }
}

public sealed class FinanceCompanyMember
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid LoginId { get; set; }
    public Guid GrantedByLoginId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public sealed class FinancePersonalGrant
{
    public Guid Id { get; set; }
    public Guid OwnerUserId { get; set; }
    public Guid GranteeLoginId { get; set; }
    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public Guid GrantedByLoginId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public sealed class FinanceBusinessGrant
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid LoginId { get; set; }
    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public bool CanApprove { get; set; }
    public Guid GrantedByLoginId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public sealed class FinanceAccessAudit
{
    public Guid Id { get; set; }
    public Guid? ActorLoginId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string Details { get; set; } = "{}";
    public DateTime CreatedAt { get; set; }
}