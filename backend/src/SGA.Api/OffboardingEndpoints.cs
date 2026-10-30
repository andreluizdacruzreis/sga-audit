using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class OffboardingEndpoints
{
    public static void MapOffboarding(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/users").RequireAuthorization("AccessModule");
        group.MapGet("/{id:guid}/offboarding-preview", Preview);
        group.MapPost("/{id:guid}/offboard", Execute);
    }
    private static bool IsOpen(AccessRequestStatus status) => status is
        AccessRequestStatus.Draft or AccessRequestStatus.PendingApproval or AccessRequestStatus.Approved;
    private static string Version(UserAccount user, SgaIdentityUser? login, List<UserAccess> accesses, List<AccessRequest> requests) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            user.Id, user.FullName, user.CorporateEmail, user.Status, user.UpdatedAt,
            loginRevision = login?.ConcurrencyStamp,
            accesses = accesses.OrderBy(x => x.Id).Select(x => new {x.Id, x.AssetId, x.ProfileId, x.Scope, x.Environment, x.StartDate, x.EndDate, x.IsActive, x.IsSuspended, x.UpdatedAt}),
            requests = requests.OrderBy(x => x.Id).Select(x => new {x.Id, x.Status, x.UpdatedAt})
        }))));
    private static string? BlockReason(UserAccount user, SgaIdentityUser? login, IList<string> roles, HttpContext http)
    {
        if (http.User.FindFirstValue("user_account_id") == user.Id.ToString()) return "Não é permitido desligar a própria conta.";
        if (login != null && roles.Contains("SGA.Admin")) return "Contas administradoras não são desligadas por esta ação.";
        return null;
    }
    private static async Task<List<AccessRequest>> Requests(SgaDbContext db, Guid id, CancellationToken ct) =>
        await db.AccessRequests.Where(x => x.TargetUserId == id &&
            (x.Status == AccessRequestStatus.Draft || x.Status == AccessRequestStatus.PendingApproval || x.Status == AccessRequestStatus.Approved)).ToListAsync(ct);
    private static async Task<IResult> Preview(Guid id, SgaDbContext db, UserManager<SgaIdentityUser> users, HttpContext http, CancellationToken ct)
    {
        var user = await db.UserAccounts.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (user == null) return Results.NotFound();
        var login = await db.Users.SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        var roles = login == null ? new List<string>() : (await users.GetRolesAsync(login)).ToList();
        var accesses = await db.UserAccesses.Where(x => x.UserId == id && (x.IsActive || x.IsSuspended)).ToListAsync(ct);
        var requests = await Requests(db, id, ct);
        var assets = await db.Assets.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var profiles = await db.AccessProfiles.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var reason = BlockReason(user, login, roles, http);
        var pendingRefreshTokens = login == null ? 0 : await db.AuthRefreshTokens.CountAsync(x => x.UserId == login.Id && x.RevokedAt == null && x.ExpiresAt > DateTimeOffset.UtcNow, ct);
        return Results.Ok(new {
            user.Id, user.FullName, user.CorporateEmail, status = user.Status.ToString(),
            canExecute = reason == null, blockReason = reason, hasLogin = login != null,
            activeAccessCount = accesses.Count, openRequestCount = requests.Count, pendingRefreshTokens,
            version = Version(user, login, accesses, requests),
            accesses = accesses.OrderBy(x => x.Id).Select(x => new {x.Id,
                asset = assets.GetValueOrDefault(x.AssetId, x.AssetId.ToString()),
                profile = profiles.GetValueOrDefault(x.ProfileId, x.ProfileId.ToString()), x.Scope, x.Environment})
        });
    }
    private static async Task<IResult> Execute(Guid id, OffboardUser input, SgaDbContext db,
        UserManager<SgaIdentityUser> users, HttpContext http, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Trim().Length > 1000)
            return Results.BadRequest(new {message = "Informe o motivo do desligamento, com até 1000 caracteres."});
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var user = await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {id} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        if (user == null) return Results.NotFound();
        var login = await db.Users.SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        var roles = login == null ? new List<string>() : (await users.GetRolesAsync(login)).ToList();
        var blocked = BlockReason(user, login, roles, http);
        if (blocked != null) return Results.BadRequest(new {message = blocked});
        if (!string.Equals(input.ConfirmationEmail?.Trim(), user.CorporateEmail, StringComparison.OrdinalIgnoreCase))
            return Results.BadRequest(new {message = "Confirme o e-mail do usuário que será desligado."});
        var accesses = await db.UserAccesses.Where(x => x.UserId == id && (x.IsActive || x.IsSuspended)).ToListAsync(ct);
        var requests = await Requests(db, id, ct);
        if (string.IsNullOrWhiteSpace(input.ExpectedVersion) || input.ExpectedVersion != Version(user, login, accesses, requests))
            return Results.Conflict(new {message = "Os dados mudaram após a prévia. Feche e abra novamente o desligamento."});
        var actor = http.User.Identity?.Name ?? "unknown";
        if (user.Status == UserStatus.Inactive && accesses.Count == 0 && requests.Count == 0)
            return Results.Ok(new {message = "Cadastro já inativo, sem acessos ativos ou solicitações em aberto.", revokedAccesses = 0, cancelledRequests = 0});
        var previousStatus = user.Status.ToString();
        var reason = input.Reason.Trim();
        user.Deactivate(actor);
        foreach (var access in accesses) {
            access.Revoke(actor);
            db.AuditEvents.Add(new AuditEvent(actor, "OFFBOARD_REVOKE_ACCESS", nameof(UserAccess), access.Id.ToString(),
                JsonSerializer.Serialize(new {access.UserId, access.AssetId, access.ProfileId, IsActive = true}),
                JsonSerializer.Serialize(new {access.UserId, access.AssetId, access.ProfileId, access.IsActive}), description: reason));
        }
        foreach (var request in requests) {
            if (!IsOpen(request.Status)) continue;
            var previous = request.Status.ToString(); request.CancelForOffboarding(actor);
            db.AuditEvents.Add(new AuditEvent(actor, "OFFBOARD_CANCEL_REQUEST", nameof(AccessRequest), request.Id.ToString(),
                JsonSerializer.Serialize(new {status = previous}), JsonSerializer.Serialize(new {status = request.Status.ToString()}), description: reason));
        }
        if (login != null) {
            var stamp = await users.UpdateSecurityStampAsync(login);
            if (!stamp.Succeeded) return Results.Conflict(new {message = "A conta de login foi alterada. Atualize a prévia."});
            var tokens = await db.AuthRefreshTokens.Where(x => x.UserId == login.Id && x.RevokedAt == null).ToListAsync(ct);
            foreach (var token in tokens) token.Revoke();
        }
        db.AuditEvents.Add(new AuditEvent(actor, "OFFBOARD_USER", nameof(UserAccount), id.ToString(),
            JsonSerializer.Serialize(new {status = previousStatus}),
            JsonSerializer.Serialize(new {status = user.Status.ToString(), revokedAccesses = accesses.Select(x => x.Id),
                cancelledRequests = requests.Select(x => x.Id), loginSessionsInvalidated = login != null, reason}),
            description: reason, ipAddress: http.Connection.RemoteIpAddress?.ToString(), correlationId: http.TraceIdentifier));
        try {await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);}
        catch (DbUpdateException) {await tx.RollbackAsync(ct); return Results.Conflict(new {message = "Não foi possível concluir. Atualize a prévia antes de tentar novamente."});}
        return Results.Ok(new {message = "Desligamento concluído no SGA.", revokedAccesses = accesses.Count, cancelledRequests = requests.Count});
    }
}
public sealed record OffboardUser(string Reason, string ConfirmationEmail, string ExpectedVersion);
