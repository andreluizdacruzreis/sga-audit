using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public sealed class FinanceAuthorizationService
{
    private readonly FinanceDbContext _db;

    public FinanceAuthorizationService(FinanceDbContext db)
    {
        _db = db;
    }

    public Task<bool> CanAccessPersonalAsync(
        Guid ownerUserId,
        Guid loginId,
        bool write,
        CancellationToken ct = default)
    {
        if (ownerUserId == Guid.Empty || loginId == Guid.Empty)
            return Task.FromResult(false);

        // Nenhum bypass para SGA.Admin.
        // Acesso exige concessão explícita, inclusive do proprietário.
        return _db.PersonalGrants.AsNoTracking().AnyAsync(
            g => g.OwnerUserId == ownerUserId
              && g.GranteeLoginId == loginId
              && g.RevokedAt == null
              && (write ? g.CanWrite : g.CanRead),
            ct);
    }

    public Task<bool> CanAccessBusinessAsync(
        Guid companyId,
        Guid loginId,
        bool write,
        bool approve,
        CancellationToken ct = default)
    {
        if (companyId == Guid.Empty || loginId == Guid.Empty)
            return Task.FromResult(false);

        return _db.Companies.AsNoTracking().AnyAsync(
            c => c.Id == companyId && c.IsActive
              && _db.CompanyMembers.Any(m =>
                  m.CompanyId == companyId
                  && m.LoginId == loginId
                  && m.RevokedAt == null)
              && _db.BusinessGrants.Any(g =>
                  g.CompanyId == companyId
                  && g.LoginId == loginId
                  && g.RevokedAt == null
                  && (!write || g.CanWrite)
                  && (!approve || g.CanApprove)
                  && (write || approve || g.CanRead)),
            ct);
    }
}