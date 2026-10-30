using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class TemporaryAccessEndpoints
{
    public static void MapTemporaryAccesses(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/temporary-accesses").RequireAuthorization();
        group.MapGet("/", List);
        group.MapPost("/{id:guid}/renewal", Renew);
        group.MapPost("/{id:guid}/close", Close).RequireAuthorization("AccessManager");
    }
    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
    private static Guid Account(HttpContext http) => Guid.TryParse(http.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static bool Manager(HttpContext http) => http.User.IsInRole("SGA.Admin") || http.User.IsInRole("SGA.AccessManager");
    private static string Actor(HttpContext http) => http.User.Identity?.Name ?? "unknown";
    private static bool ReasonValid(string? reason) => !string.IsNullOrWhiteSpace(reason) && reason.Trim().Length <= 1000;
    private static void Audit(SgaDbContext db, HttpContext http, string action, string type, Guid id, object? before, object after, string reason) =>
        db.AuditEvents.Add(new AuditEvent(Actor(http), action, type, id.ToString(), before == null ? null : JsonSerializer.Serialize(before),
            JsonSerializer.Serialize(after), description: reason, ipAddress: http.Connection.RemoteIpAddress?.ToString(), correlationId: http.TraceIdentifier));
    private static async Task<IResult> List(SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var account = Account(http); var today = Today(); var near = today.AddDays(7);
        var query = db.UserAccesses.AsNoTracking().Where(x => x.EndDate != null);
        if (!Manager(http) && !http.User.IsInRole("SGA.Auditor")) query = query.Where(x => x.UserId == account);
        var rows = await (from access in query
            join user in db.UserAccounts on access.UserId equals user.Id
            join asset in db.Assets on access.AssetId equals asset.Id
            join profile in db.AccessProfiles on access.ProfileId equals profile.Id
            orderby access.EndDate, access.Id
            select new {
                access.Id, access.UserId, userName = user.FullName, assetName = asset.Name, profileName = profile.Name,
                access.Scope, access.Environment, access.StartDate, access.EndDate, access.IsActive,
                userActive = user.Status == UserStatus.Active, assetActive = asset.IsActive, profileActive = profile.IsActive,
                pendingRenewalId = db.AccessRequests.Where(r => r.RenewalOfUserAccessId == access.Id &&
                    (r.Status == AccessRequestStatus.PendingApproval || r.Status == AccessRequestStatus.Approved))
                    .Select(r => (Guid?)r.Id).FirstOrDefault()
            }).ToListAsync(ct);
        return Results.Ok(new {today, daysAhead = 7, items = rows.Select(x => new {
            x.Id, x.UserId, x.userName, x.assetName, x.profileName, x.Scope, x.Environment, x.StartDate, x.EndDate, x.IsActive,
            status = !x.IsActive ? "Revogado" : x.EndDate < today ? "Expirado" : x.StartDate > today ? "Agendado" : x.EndDate <= near ? "Expira em breve" : "Vigente",
            x.pendingRenewalId,
            canRenew = x.IsActive && x.userActive && x.assetActive && x.profileActive && x.pendingRenewalId == null && (Manager(http) || x.UserId == account),
            canClose = Manager(http) && x.IsActive
        }).ToList()});
    }
    private static async Task<IResult> Renew(Guid id, RenewTemporaryAccess input, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (!ReasonValid(input.Justification)) return Results.BadRequest(new {message = "Informe a justificativa de até 1000 caracteres."});
        var source = await db.UserAccesses.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (source == null) return Results.NotFound();
        if (!Manager(http) && source.UserId != Account(http)) return Results.Forbid();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var user = await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {source.UserId} FOR UPDATE").SingleOrDefaultAsync(ct);
        await db.Entry(source).ReloadAsync(ct);
        if (user == null || user.Status != UserStatus.Active || !source.IsActive || source.EndDate == null)
            return Results.Conflict(new {message = "O usuário deve estar ativo e o vínculo temporário não pode estar revogado."});
        if (input.NewEndDate <= source.EndDate.Value || input.NewEndDate < Today())
            return Results.BadRequest(new {message = "A nova data deve ampliar o prazo atual e não pode estar no passado."});
        if (!await db.Assets.AnyAsync(x => x.Id == source.AssetId && x.IsActive, ct)
            || !await db.AccessProfiles.AnyAsync(x => x.Id == source.ProfileId && x.IsActive, ct))
            return Results.Conflict(new {message = "Sistema ou perfil inativo."});
        if (await db.AccessRequests.AnyAsync(x => x.RenewalOfUserAccessId == id &&
            (x.Status == AccessRequestStatus.PendingApproval || x.Status == AccessRequestStatus.Approved), ct))
            return Results.Conflict(new {message = "Já existe uma renovação pendente ou aprovada para este vínculo."});
        var request = new AccessRequest(Account(http), source.UserId, source.AssetId, source.ProfileId, source.Scope,
            source.Environment, input.Justification, source.StartDate, input.NewEndDate);
        request.LinkRenewal(source); db.AccessRequests.Add(request);
        Audit(db, http, "REQUEST_ACCESS_RENEWAL", nameof(AccessRequest), request.Id, new {source.Id, source.EndDate},
            new {request.Id, request.RenewalOfUserAccessId, request.EndDate, status = request.Status.ToString()}, input.Justification.Trim());
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Created($"/api/v1/access-requests", new {request.Id, message = "Renovação solicitada. O prazo atual só muda após aprovação e provisionamento."});
    }
    private static async Task<IResult> Close(Guid id, CloseTemporaryAccess input, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (!ReasonValid(input.Reason)) return Results.BadRequest(new {message = "Informe o motivo de até 1000 caracteres."});
        var source = await db.UserAccesses.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (source == null) return Results.NotFound();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {source.UserId} FOR UPDATE").SingleOrDefaultAsync(ct);
        await db.Entry(source).ReloadAsync(ct);
        if (!source.IsActive || source.EndDate == null) return Results.Conflict(new {message = "O vínculo já foi revogado ou não é temporário."});
        source.Revoke(Actor(http));
        var renewals = await db.AccessRequests.Where(x => x.RenewalOfUserAccessId == id &&
            (x.Status == AccessRequestStatus.PendingApproval || x.Status == AccessRequestStatus.Approved)).ToListAsync(ct);
        foreach (var r in renewals) {
            var previous = r.Status.ToString(); r.CancelForOffboarding(Actor(http));
            Audit(db, http, "CANCEL_RENEWAL_ON_CLOSE", nameof(AccessRequest), r.Id, new {status = previous}, new {status = r.Status.ToString()}, input.Reason.Trim());
        }
        Audit(db, http, "CLOSE_TEMPORARY_ACCESS", nameof(UserAccess), id, new {isActive = true, source.EndDate},
            new {source.IsActive, source.EndDate, cancelledRenewals = renewals.Select(x => x.Id)}, input.Reason.Trim());
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new {message = "Vínculo encerrado no SGA."});
    }
    public static async Task<(bool Success, IResult Result)> ProvisionRenewal(AccessRequest request, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var id = request.RenewalOfUserAccessId!.Value;
        var source = await db.UserAccesses.FromSqlInterpolated($"SELECT * FROM sga.user_accesses WHERE \"Id\" = {id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (source == null || !source.IsActive || source.EndDate == null || source.EndDate != request.RenewalPreviousEndDate
            || source.UserId != request.TargetUserId || source.AssetId != request.AssetId || source.ProfileId != request.ProfileId
            || source.Scope != request.Scope || source.Environment != request.Environment || source.StartDate != request.StartDate
            || request.EndDate == null || request.EndDate.Value <= source.EndDate.Value)
            return (false, Results.Conflict(new {message = "O vínculo foi alterado ou revogado após a solicitação. Não foi possível aplicar a renovação."}));
        var previousEndDate = source.EndDate;
        source.ExtendValidity(request.EndDate.Value, Actor(http)); request.MarkProvisioned(Actor(http));
        Audit(db, http, "PROVISION_ACCESS_RENEWAL", nameof(UserAccess), source.Id, new {endDate = previousEndDate},
            new {source.EndDate, requestId = request.Id, status = request.Status.ToString()}, request.Justification);
        await db.SaveChangesAsync(ct);
        return (true, Results.Ok(new {request.Id, status = request.Status.ToString(), userAccessId = source.Id, source.EndDate}));
    }
}
public sealed record RenewTemporaryAccess(DateOnly NewEndDate, string Justification);
public sealed record CloseTemporaryAccess(string Reason);
