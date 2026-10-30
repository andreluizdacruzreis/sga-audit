using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class AuditTrailEndpoints
{
    public static void MapAuditTrail(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/audit-trail").RequireAuthorization("Auditor");
        group.MapGet("/options", async (SgaDbContext db, CancellationToken ct) => Results.Ok(new {
            actions = await db.AuditEvents.AsNoTracking().Select(x => x.Action).Distinct().OrderBy(x => x).ToListAsync(ct)
        }));
        group.MapGet("/", List);
        group.MapGet("/{id:guid}", async (Guid id, SgaDbContext db, CancellationToken ct) => {
            var item = await db.AuditEvents.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
            return item == null ? (IResult)Results.NotFound() : Results.Ok(item);
        });
    }
    private static async Task<IResult> List(string? actor, string? action, string? result,
        DateOnly? from, DateOnly? to, int? page, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return Results.BadRequest(new { message = "A data inicial não pode ser posterior à final." });
        if (to == DateOnly.MaxValue) return Results.BadRequest(new { message = "Data final inválida." });
        var currentPage = page ?? 1;
        if (currentPage < 1 || currentPage > 1000000)
            return Results.BadRequest(new { message = "Página inválida." });
        var query = db.AuditEvents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(actor)) {
            var normalized = actor.Trim().ToLowerInvariant();
            query = query.Where(x => x.Actor.ToLower().Contains(normalized));
        }
        if (!string.IsNullOrWhiteSpace(action)) query = query.Where(x => x.Action == action);
        if (!string.IsNullOrWhiteSpace(result)) query = query.Where(x => x.Result == result);
        // Date filters refer to calendar days in Brasília; persisted timestamps are UTC.
        if (from.HasValue) {
            var start = new DateTimeOffset(from.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(-3)).ToUniversalTime();
            query = query.Where(x => x.CreatedAt >= start);
        }
        if (to.HasValue) {
            var end = new DateTimeOffset(to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(-3)).ToUniversalTime();
            query = query.Where(x => x.CreatedAt < end);
        }
        const int size = 50;
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((currentPage - 1) * size).Take(size).Select(x => new {
                x.Id, x.CreatedAt, x.Actor, x.Action, x.EntityType, x.EntityId, x.Result,
                x.Description, x.IpAddress, x.CorrelationId
            }).ToListAsync(ct);
        http.Response.Headers.CacheControl = "no-store";
        return Results.Ok(new { items, total, page = currentPage, pageSize = size });
    }
}
