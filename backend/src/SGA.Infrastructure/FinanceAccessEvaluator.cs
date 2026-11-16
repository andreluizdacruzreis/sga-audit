using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public sealed class FinanceAccessEvaluator
{
    private readonly FinanceIdentityResolver _identity;
    private readonly FinanceAuthorizationService _authorization;
    private readonly FinanceDbContext _db;

    public FinanceAccessEvaluator(
        FinanceIdentityResolver identity,
        FinanceAuthorizationService authorization,
        FinanceDbContext db)
    {
        _identity = identity;
        _authorization = authorization;
        _db = db;
    }

    public async Task<bool> CanAccessPersonalAsync(
        ClaimsPrincipal principal,
        Guid ownerUserId,
        bool write,
        CancellationToken ct = default)
    {
        var loginId = await _identity.ResolveLoginIdAsync(
            principal, ct);

        if (loginId is null)
            return false;

        await using var tx =
            await _db.Database.BeginTransactionAsync(ct);

        await _db.Database
            .SqlQuery<string>(
                $"SELECT set_config('app.finance_login_id', {loginId.Value.ToString()}, true) AS \"Value\"")
            .SingleAsync(ct);

        var allowed = await _authorization.CanAccessPersonalAsync(
            ownerUserId, loginId.Value, write, ct);

        await tx.CommitAsync(ct);
        return allowed;
    }

    public async Task<bool> CanAccessBusinessAsync(
        ClaimsPrincipal principal,
        Guid companyId,
        bool write,
        bool approve,
        CancellationToken ct = default)
    {
        var loginId = await _identity.ResolveLoginIdAsync(
            principal, ct);

        if (loginId is null)
            return false;

        await using var tx =
            await _db.Database.BeginTransactionAsync(ct);

        await _db.Database
            .SqlQuery<string>(
                $"SELECT set_config('app.finance_login_id', {loginId.Value.ToString()}, true) AS \"Value\"")
            .SingleAsync(ct);

        var allowed = await _authorization.CanAccessBusinessAsync(
            companyId, loginId.Value, write, approve, ct);

        await tx.CommitAsync(ct);
        return allowed;
    }
}