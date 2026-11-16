using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public sealed class FinanceIdentityResolver
{
    private readonly SgaDbContext _db;

    public FinanceIdentityResolver(SgaDbContext db)
    {
        _db = db;
    }

    public async Task<Guid?> ResolveLoginIdAsync(
        ClaimsPrincipal principal,
        CancellationToken ct = default)
    {
        if (principal.Identity?.IsAuthenticated != true)
            return null;

        // Identificador do login autenticado no JWT.
        // Dependendo do mapeamento de claims, "sub" pode ser
        // representado como ClaimTypes.NameIdentifier.
        var subjectValues = principal.FindAll("sub")
            .Concat(principal.FindAll(ClaimTypes.NameIdentifier))
            .Select(c => c.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (subjectValues.Length != 1 ||
            !Guid.TryParse(subjectValues[0], out var loginId) ||
            loginId == Guid.Empty)
            return null;

        var accountValues = principal.FindAll("user_account_id")
            .Select(c => c.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (accountValues.Length != 1 ||
            !Guid.TryParse(accountValues[0], out var accountId) ||
            accountId == Guid.Empty)
            return null;

        // Confirma que o login do JWT pertence ao usuário
        // corporativo indicado e que este permanece ativo.
        var valid = await (
            from login in _db.Users.AsNoTracking()
            join account in _db.UserAccounts.AsNoTracking()
                on login.UserAccountId equals account.Id
            where login.Id == loginId
               && account.Id == accountId
               && account.Status == UserStatus.Active
            select login.Id
        ).AnyAsync(ct);

        return valid ? loginId : null;
    }
}