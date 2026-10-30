using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record TicketRatingInput(Guid CycleId, int Score, string? Comment);
public sealed record TicketRatingBand(int Score, int Count);
public sealed record TicketSatisfactionSummary(int Eligible, int Received, double? Average, double? ParticipationPercent, TicketRatingBand[] Distribution);

public static class TicketSatisfactionEndpoints
{
    public static bool CanSubmit(ServiceTicket t, TicketViewer v, Guid cycleId) =>
        t.RequesterUserId == v.Id && t.ResolutionCycleId == cycleId && cycleId != Guid.Empty && t.State is "Resolved" or "Closed";

    public static IQueryable<TicketResolutionCycle> Eligible(SgaDbContext db, IQueryable<ServiceTicket> visible) =>
        from cycle in db.TicketResolutionCycles.AsNoTracking()
        join ticket in visible on cycle.TicketId equals ticket.Id
        where db.TicketSatisfactionRatings.Any(r => r.CycleId == cycle.Id) ||
              ticket.ResolutionCycleId == cycle.Id && (ticket.State == "Resolved" || ticket.State == "Closed")
        select cycle;

    public static async Task<TicketSatisfactionSummary> Summary(SgaDbContext db, IQueryable<ServiceTicket> visible, CancellationToken ct)
    {
        var cycles = Eligible(db, visible);
        var ratings = db.TicketSatisfactionRatings.AsNoTracking().Where(r => cycles.Any(c => c.Id == r.CycleId));
        var eligible = await cycles.CountAsync(ct);
        var distribution = await ratings.GroupBy(r => r.Score).Select(g => new TicketRatingBand(g.Key, g.Count())).ToArrayAsync(ct);
        var received = distribution.Sum(x => x.Count);
        double? average = received == 0 ? null : Math.Round(distribution.Sum(x => (double)x.Score * x.Count) / received, 2);
        return new(eligible, received, average, eligible == 0 ? null : Math.Round(100.0 * received / eligible, 1), distribution);
    }

    public static async Task<object?> Detail(SgaDbContext db, ServiceTicket ticket, TicketViewer viewer, CancellationToken ct)
    {
        if (ticket.RequesterUserId != viewer.Id && !TicketEndpoints.Operates(ticket, viewer)) return null;
        var history = await (from cycle in db.TicketResolutionCycles.AsNoTracking()
            join rating in db.TicketSatisfactionRatings.AsNoTracking() on cycle.Id equals rating.CycleId
            where cycle.TicketId == ticket.Id
            orderby cycle.ResolvedAt descending, cycle.Id
            select new { rating.Id, rating.CycleId, rating.Score, rating.Comment, rating.CreatedAt, cycle.ResolvedAt })
            .Take(101).ToListAsync(ct);
        var currentRated = ticket.ResolutionCycleId.HasValue && await db.TicketSatisfactionRatings.AnyAsync(r => r.CycleId == ticket.ResolutionCycleId, ct);
        var currentExists = ticket.ResolutionCycleId.HasValue && await db.TicketResolutionCycles.AnyAsync(c => c.Id == ticket.ResolutionCycleId && c.TicketId == ticket.Id, ct);
        return new { canRate = currentExists && !currentRated && CanSubmit(ticket, viewer, ticket.ResolutionCycleId ?? Guid.Empty),
            cycleId = ticket.ResolutionCycleId, currentRated, history = history.Take(100), historyTruncated = history.Count > 100,
            legacy = !ticket.ResolutionCycleId.HasValue };
    }

    public static async Task<IResult> Submit(Guid id, TicketRatingInput input, SgaDbContext db, HttpContext h, bool team, CancellationToken ct)
    {
        h.Response.Headers.CacheControl = "no-store";
        var viewer = await TicketEndpoints.Viewer(db, h, ct);
        if (viewer == null) return Results.Unauthorized();
        TicketSatisfactionRating rating;
        try { rating = new(input.CycleId, viewer.Id, input.Score, input.Comment, h.User.Identity?.Name ?? "unknown"); }
        catch (ArgumentException e) { return Results.BadRequest(new { message = e.Message }); }
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        if (!await TicketEndpoints.Visible(db, viewer, team).AnyAsync(t => t.Id == id, ct)) return Results.NotFound();
        var ticket = await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (ticket == null || !await TicketEndpoints.Visible(db, viewer, team).AnyAsync(t => t.Id == id, ct)) return Results.NotFound();
        if (ticket.RequesterUserId != viewer.Id) return Results.Forbid();
        if (!CanSubmit(ticket, viewer, input.CycleId)) return Results.Conflict(new { message = "O ciclo ou estado mudou. Atualize o chamado antes de avaliar." });
        var cycle = await db.TicketResolutionCycles.AsNoTracking().SingleOrDefaultAsync(c => c.Id == input.CycleId && c.TicketId == id && c.RequesterUserId == viewer.Id, ct);
        if (cycle == null) return Results.Conflict(new { message = "Este chamado ainda não possui um ciclo avaliável." });
        var existing = await db.TicketSatisfactionRatings.SingleOrDefaultAsync(r => r.CycleId == input.CycleId, ct);
        if (existing != null)
        {
            if (existing.UserId == viewer.Id && existing.Score == rating.Score && existing.Comment == rating.Comment)
                return Results.Ok(new { existing.Id, message = "Avaliação já registrada." });
            return Results.Conflict(new { message = "Este ciclo já foi avaliado. A avaliação enviada é definitiva." });
        }
        db.TicketSatisfactionRatings.Add(rating);
        var actor = h.User.Identity?.Name ?? "unknown";
        db.TicketEntries.Add(new TicketEntry(id, "RATING", "Avaliação do solicitante registrada: " + rating.Score + "/5. Consulte o histórico de avaliações autorizado.", true, actor));
        db.AuditEvents.Add(new AuditEvent(actor, "TICKET_RATING", "ServiceTicket", id.ToString(), null,
            JsonSerializer.Serialize(new { rating.Id, rating.CycleId, rating.Score, rating.UserId }), description: "Avaliação do atendimento pelo solicitante",
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Results.Ok(new { rating.Id, message = "Avaliação registrada. Obrigado pelo retorno!" });
    }
}
