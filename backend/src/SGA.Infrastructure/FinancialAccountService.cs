using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;
using SGA.Infrastructure.Persistence.Finance;

namespace SGA.Infrastructure;

// Preparado para homologacao; nao habilitar FinancePersonal enquanto
// a role runtime e as politicas RLS de financial_accounts nao estiverem prontas.
public sealed class FinancialAccountService
{
    private readonly FinanceDbContext _db;
    private readonly FinanceIdentityResolver _identity;
    private readonly FinanceAuthorizationService _authorization;

    public FinancialAccountService(FinanceDbContext db,
        FinanceIdentityResolver identity, FinanceAuthorizationService authorization)
    {
        _db = db;
        _identity = identity;
        _authorization = authorization;
    }

    public async Task<IReadOnlyList<FinancialAccountDto>> ListPersonalAsync(
        ClaimsPrincipal principal, CancellationToken ct) =>
        await ExecutePersonalAsync(principal, false, async (owner, login) =>
            await _db.FinancialAccounts.AsNoTracking()
                .Where(x => x.Scope == "personal" && x.OwnerUserId == owner)
                .OrderBy(x => x.Name)
                .Select(x => new FinancialAccountDto(x.Id, x.Name, x.Institution,
                    x.AccountType, x.CurrencyCode, x.IsActive))
                .ToListAsync(ct), ct);

    public async Task<FinancialAccountDto> CreatePersonalAsync(
        ClaimsPrincipal principal, FinancialAccountInput input, CancellationToken ct)
    {
        Validate(input);
        return await ExecutePersonalAsync(principal, true, async (owner, login) =>
        {
            var now = DateTime.UtcNow;
            var account = new FinancialAccount
            {
                Id = Guid.NewGuid(), Scope = "personal", OwnerUserId = owner,
                CompanyId = null, Name = input.Name.Trim(),
                Institution = string.IsNullOrWhiteSpace(input.Institution) ? null : input.Institution.Trim(),
                AccountType = input.AccountType, CurrencyCode = "BRL", IsActive = true,
                CreatedAt = now, UpdatedAt = now, CreatedByLoginId = login
            };
            _db.FinancialAccounts.Add(account);
            Audit(login, "financial_account.created", account.Id);
            await _db.SaveChangesAsync(ct);
            return ToDto(account);
        }, ct);
    }

    public async Task<FinancialAccountDto?> UpdatePersonalAsync(
        ClaimsPrincipal principal, Guid id, FinancialAccountInput input, CancellationToken ct)
    {
        Validate(input);
        return await ExecutePersonalAsync(principal, true, async (owner, login) =>
        {
            var account = await _db.FinancialAccounts.FirstOrDefaultAsync(
                x => x.Id == id && x.Scope == "personal" && x.OwnerUserId == owner, ct);
            if (account is null) return null;
            account.Name = input.Name.Trim();
            account.Institution = string.IsNullOrWhiteSpace(input.Institution) ? null : input.Institution.Trim();
            account.AccountType = input.AccountType;
            account.UpdatedAt = DateTime.UtcNow;
            Audit(login, "financial_account.updated", account.Id);
            await _db.SaveChangesAsync(ct);
            return ToDto(account);
        }, ct);
    }

    public async Task<FinancialAccountDto?> SetPersonalStatusAsync(
        ClaimsPrincipal principal, Guid id, bool isActive, CancellationToken ct) =>
        await ExecutePersonalAsync(principal, true, async (owner, login) =>
        {
            var account = await _db.FinancialAccounts.FirstOrDefaultAsync(
                x => x.Id == id && x.Scope == "personal" && x.OwnerUserId == owner, ct);
            if (account is null) return null;
            account.IsActive = isActive;
            account.UpdatedAt = DateTime.UtcNow;
            Audit(login, "financial_account.status_changed", account.Id);
            await _db.SaveChangesAsync(ct);
            return ToDto(account);
        }, ct);

    private async Task<T> ExecutePersonalAsync<T>(ClaimsPrincipal principal, bool write,
        Func<Guid, Guid, Task<T>> operation, CancellationToken ct)
    {
        var login = await _identity.ResolveLoginIdAsync(principal, ct);
        var owners = principal.FindAll("user_account_id")
            .Select(c => c.Value).Distinct(StringComparer.Ordinal).ToArray();
        if (login is null || owners.Length != 1 ||
            !Guid.TryParse(owners[0], out var owner) || owner == Guid.Empty)
            throw new UnauthorizedAccessException();

        // A configuracao de sessao e verificacao de concessoes ficam
        // na MESMA transacao das consultas/gravacoes. Nunca usar DbContext
        // administrativo ou retirar as politicas do PostgreSQL.
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        await _db.Database.SqlQuery<string>(
            $"SELECT set_config('app.finance_login_id', {login.Value.ToString()}, true) AS \"Value\"")
            .SingleAsync(ct);
        if (!await _authorization.CanAccessPersonalAsync(owner, login.Value, write, ct))
            throw new UnauthorizedAccessException();

        var result = await operation(owner, login.Value);
        await transaction.CommitAsync(ct);
        return result;
    }

    private static void Validate(FinancialAccountInput input)
    {
        if (input is null || string.IsNullOrWhiteSpace(input.Name) ||
            input.Name.Trim().Length < 2 || input.Name.Trim().Length > 150)
            throw new ArgumentException("Nome da conta deve ter entre 2 e 150 caracteres.");
        if (input.Institution?.Trim().Length > 150)
            throw new ArgumentException("Instituicao deve ter no maximo 150 caracteres.");
        if (input.AccountType is not ("checking" or "savings" or "investment" or "cash" or "digital_wallet"))
            throw new ArgumentException("Tipo de conta invalido.");
    }

    private void Audit(Guid login, string action, Guid accountId) =>
        _db.AccessAudits.Add(new FinanceAccessAudit
        {
            Id = Guid.NewGuid(), ActorLoginId = login, Action = action,
            EntityType = "financial_account", EntityId = accountId,
            Details = JsonSerializer.Serialize(new { scope = "personal" }),
            CreatedAt = DateTime.UtcNow
        });

    private static FinancialAccountDto ToDto(FinancialAccount a) =>
        new(a.Id, a.Name, a.Institution, a.AccountType, a.CurrencyCode, a.IsActive);
}

public sealed record FinancialAccountInput(string Name, string? Institution, string AccountType);
public sealed record FinancialAccountDto(Guid Id, string Name, string? Institution,
    string AccountType, string CurrencyCode, bool IsActive);
