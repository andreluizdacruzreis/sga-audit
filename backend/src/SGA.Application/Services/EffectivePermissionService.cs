using Microsoft.EntityFrameworkCore;
using SGA.Application.Abstractions;
using SGA.Domain.Enums;

namespace SGA.Application.Services;

public sealed class EffectivePermissionService(ISgaDbContext db)
{
    public async Task<IReadOnlyList<EffectivePermission>> GetAsync(Guid userAccessId, CancellationToken ct)
    {
        var access = await db.UserAccesses.AsNoTracking().SingleAsync(x => x.Id == userAccessId, ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
        var withinValidity = access.IsActive && access.StartDate <= today
            && (!access.EndDate.HasValue || access.EndDate.Value >= today);
        var userActive = await db.UserAccounts.AnyAsync(x => x.Id == access.UserId && x.Status == UserStatus.Active, ct);

        var basePermissionIds = await db.ProfilePermissions.AsNoTracking()
            .Where(x => x.ProfileId == access.ProfileId)
            .Select(x => x.PermissionId)
            .ToListAsync(ct);

        var exceptions = await db.PermissionExceptions.AsNoTracking()
            .Where(x => x.UserAccessId == userAccessId)
            .ToDictionaryAsync(x => x.PermissionId, x => x.Effect, ct);

        var permissionIds = basePermissionIds.Union(exceptions.Keys).Distinct().ToArray();
        var permissions = await db.Permissions.AsNoTracking()
            .Where(x => permissionIds.Contains(x.Id))
            .ToListAsync(ct);

        return permissions.Select(p =>
        {
            var allowedByProfile = basePermissionIds.Contains(p.Id);
            var allowed = exceptions.TryGetValue(p.Id, out var effect)
                ? effect == PermissionEffect.Allow
                : allowedByProfile;
            allowed = allowed && withinValidity && userActive && p.IsActive;
            return new EffectivePermission(p.Id, p.Code, p.Name, allowedByProfile, exceptions.GetValueOrDefault(p.Id), allowed);
        }).OrderBy(x => x.Name).ToList();
    }
}

public sealed record EffectivePermission(Guid PermissionId, string Code, string Name, bool AllowedByProfile, PermissionEffect? Exception, bool IsAllowed);
