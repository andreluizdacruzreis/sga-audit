namespace SGA.Infrastructure.Persistence.Finance;

public sealed class FinancialAccount
{
    public Guid Id { get; set; }

    public string Scope { get; set; } = string.Empty;

    public Guid? OwnerUserId { get; set; }

    public Guid? CompanyId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Institution { get; set; }

    public string AccountType { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = "BRL";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid CreatedByLoginId { get; set; }
}