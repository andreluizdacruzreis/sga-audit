using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
using System.Data;
using System.Text.Json;

namespace SGA.Api;

public sealed record AssetLifecycleTransition(Guid Revision, string ToStage, string Reason,
    string? EvidenceReference = null);

public static class AssetLifecycleEndpoints
{
    static string Actor(HttpContext context) => context.User.Identity?.Name ?? "unknown";

    public static void MapAssetLifecycle(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/notebooks/lifecycle").RequireAuthorization("NotebookModule");
        group.AddEndpointFilter(async (ctx, next) =>
        {
            ctx.HttpContext.Response.Headers.CacheControl = "no-store";
            try { return await next(ctx); }
            catch (ArgumentException ex) { return Results.BadRequest(new { message = ex.Message }); }
            catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "Registro alterado; atualize antes de salvar." }); }
        });
        group.MapGet("/{assetId:guid}", Get);
        group.MapPost("/{assetId:guid}/transitions", Transition);
    }

    static async Task<IResult> Get(Guid assetId, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, http, ct);
        if (viewer is null) return Results.Unauthorized();
        if (!await db.Notebooks.AnyAsync(n => n.Id == assetId, ct)) return Results.NotFound();
        var state = await db.AssetLifecycleStates.AsNoTracking().SingleOrDefaultAsync(s => s.AssetId == assetId, ct);
        var events = await db.AssetLifecycleEvents.AsNoTracking().Where(e => e.AssetId == assetId)
            .OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).Take(100)
            .Select(e => new { e.Id, e.FromStage, e.ToStage, e.Reason, e.EvidenceReference,
                e.ActorUserId, e.OccurredAt, e.CreatedAt }).ToListAsync(ct);
        return Results.Ok(new { assetId, stage = state?.Stage ?? AssetLifecycleStages.Registered,
            revision = state?.Revision ?? Guid.Empty, isInitialized = state != null,
            transitions = events, allowedStages = AssetLifecycleStages.All.Where(s => AssetLifecycleStages.CanTransition(state?.Stage ?? AssetLifecycleStages.Registered, s)) });
    }

    static async Task<IResult> Transition(Guid assetId, AssetLifecycleTransition command, SgaDbContext db,
        HttpContext http, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, http, ct);
        if (viewer is null) return Results.Unauthorized();
        // Exclusively module administrators may change lifecycle state; readers can inspect history.
        if (!viewer.Admin) return Results.Forbid();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (!await db.Notebooks.AnyAsync(n => n.Id == assetId, ct)) return Results.NotFound();
        var state = await db.AssetLifecycleStates.SingleOrDefaultAsync(s => s.AssetId == assetId, ct);
        if (state == null)
        {
            if (command.Revision != Guid.Empty)
                return Results.Conflict(new { message = "Estado inicial ainda não criado; atualize." });
            state = new AssetLifecycleState(assetId, Actor(http));
            db.AssetLifecycleStates.Add(state);
        }
        else if (state.Revision != command.Revision)
            return Results.Conflict(new { message = "Versão desatualizada; recarregue o ativo." });
        var previous = state.Stage;
        if (command.ToStage == AssetLifecycleStages.Disposed &&
            await db.NotebookCustodies.AnyAsync(x => x.NotebookId == assetId && x.ReturnedOn == null, ct))
            return Results.Conflict(new { message = "Encerre a custódia antes de registrar o descarte." });
        if (command.ToStage == AssetLifecycleStages.Disposed &&
            await db.TicketEquipmentAllocations.AnyAsync(x => x.NotebookId == assetId && x.State == "Reserved", ct))
            return Results.Conflict(new { message = "Cancele a reserva antes do descarte." });
        state.Transition(command.ToStage, Actor(http));
        var record = new AssetLifecycleEvent(assetId, previous, command.ToStage, command.Reason,
            command.EvidenceReference ?? "", viewer.Id, DateTimeOffset.UtcNow, Actor(http));
        db.AssetLifecycleEvents.Add(record);
        db.AuditEvents.Add(new AuditEvent(Actor(http), "ASSET_LIFECYCLE_TRANSITION", "Notebook",
            assetId.ToString(), JsonSerializer.Serialize(new { stage = previous }),
            JsonSerializer.Serialize(new { stage = state.Stage, record.Id, record.EvidenceReference }),
            description: command.Reason, correlationId: http.TraceIdentifier));
        try { await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" or "40001" })
        { return Results.Conflict(new { message = "Atualização concorrente. Recarregue o ativo." }); }
        return Results.Ok(new { assetId, state.Stage, state.Revision, eventId = record.Id });
    }
}
