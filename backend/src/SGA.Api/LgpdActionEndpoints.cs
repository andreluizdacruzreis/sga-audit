using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public sealed record LgpdActionInput(Guid RopaActivityId, string? Title, string? Description,
    string? Priority, Guid ResponsibleUserId, Guid? ValidatorUserId, DateTimeOffset DueAt);
public sealed record LgpdEvidenceInput(string? Label, string? Url);
public sealed record LgpdResolutionInput(string? Resolution);
public sealed record LgpdActionDecisionInput(string? Decision, string? Reason);

/// <summary>
/// Planos de ação da LGPD: acesso restrito ao módulo Privacy, workflow controlado,
/// revisão por pessoa diferente do criador e executor, evidências e auditoria.
/// </summary>
public static class LgpdActionEndpoints
{
    private static readonly HashSet<string> Priorities = ["LOW", "MEDIUM", "HIGH", "CRITICAL"];
    private static readonly HashSet<string> Statuses = ["OPEN", "IN_PROGRESS", "PENDING_VALIDATION", "COMPLETED"];
    private static readonly HashSet<string> DueFilters = ["OVERDUE", "NEXT_7", "NEXT_30"];
    private static bool Admin(HttpContext h) => h.User.IsInRole("SGA.Admin");
    private static Guid ActorId(HttpContext h) => Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static string Txt(string? s) => s?.Trim() ?? "";
    private static bool Readable(LgpdActionPlan p, HttpContext h) => Admin(h) ||
        p.CreatedByUserId == ActorId(h) || p.ResponsibleUserId == ActorId(h) || p.ValidatorUserId == ActorId(h);
    private static bool Editable(LgpdActionPlan p, HttpContext h) => Admin(h) || p.CreatedByUserId == ActorId(h);
    private static bool Executor(LgpdActionPlan p, HttpContext h) => p.ResponsibleUserId == ActorId(h);
    private static bool Reviewer(LgpdActionPlan p, HttpContext h) =>
        (Admin(h) || p.ValidatorUserId == ActorId(h)) &&
        LgpdActionRules.IndependentValidator(ActorId(h), p.CreatedByUserId, p.ResponsibleUserId);

    public static void MapLgpdActions(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/privacy/actions").RequireAuthorization("PrivacyModule");
        g.AddEndpointFilter(async (c, next) => { c.HttpContext.Response.Headers.CacheControl = "no-store"; return await next(c); });
        g.MapGet("", List);
        g.MapGet("/lookups", Lookups);
        g.MapGet("/summary", Summary);
        g.MapGet("/{id:guid}", Get);
        g.MapPost("", Create);
        g.MapPut("/{id:guid}", Update);
        g.MapPost("/{id:guid}/start", Start);
        g.MapPost("/{id:guid}/evidence", AddEvidence);
        g.MapPost("/{id:guid}/submit", Submit);
        g.MapPost("/{id:guid}/review", Review);
        g.MapGet("/{id:guid}/history", History);
    }

    private static object Row(LgpdActionPlan x) => new {
        x.Id, x.RopaActivityId, x.Title, x.Priority, x.Status, x.ResponsibleUserId,
        x.ValidatorUserId, x.CreatedByUserId, x.DueAt, x.SubmittedAt, x.ClosedAt,
        x.Revision, x.CreatedAt,
        dueState = LgpdActionDeadlineRules.Classify(x.Status, x.DueAt, DateTimeOffset.UtcNow)
    };
    private static object Detail(LgpdActionPlan x, object evidence) => new {
        x.Id, x.RopaActivityId, x.Title, x.Description, x.Priority, x.Status,
        x.CreatedByUserId, x.ResponsibleUserId, x.ValidatorUserId, x.DueAt,
        x.Resolution, x.SubmittedAt, x.ClosedAt, x.ClosedBy,
        x.Revision, x.CreatedAt, x.CreatedBy, x.UpdatedAt, evidence
    };
    private static void Etag(HttpContext h, LgpdActionPlan row) => h.Response.Headers.ETag = "\"" + row.Revision + "\"";
    private static bool HasRevision(HttpContext h, out Guid revision) =>
        Guid.TryParse(h.Request.Headers.IfMatch.ToString().Trim('"'), out revision);
    private static Task<LgpdActionPlan?> Lock(SgaDbContext db, Guid id, CancellationToken ct) =>
        db.LgpdActionPlans.FromSqlInterpolated($"SELECT * FROM sga.lgpd_action_plans WHERE \"Id\"={id} FOR UPDATE")
            .SingleOrDefaultAsync(ct);

    private static async Task<IResult> List(string? status, string? priority, string? due, string? q,
        Guid? ropaActivityId, int? page, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var id = ActorId(h);
        if (id == Guid.Empty) return Results.Unauthorized();
        var p = page ?? 1;
        if (p < 1 || p > 100000 || (q?.Length ?? 0) > 120 ||
            (!string.IsNullOrWhiteSpace(status) && !Statuses.Contains(status)) ||
            (!string.IsNullOrWhiteSpace(priority) && !Priorities.Contains(priority)) ||
            (!string.IsNullOrWhiteSpace(due) && !DueFilters.Contains(due)))
            return Results.BadRequest(new { message = "Filtro inválido: confira estado, prioridade, prazo e busca." });
        var query = Scoped(db, h);
        if (!string.IsNullOrEmpty(status)) query = query.Where(x => x.Status == status);
        if (!string.IsNullOrEmpty(priority)) query = query.Where(x => x.Priority == priority);
        if (ropaActivityId.HasValue) query = query.Where(x => x.RopaActivityId == ropaActivityId.Value);
        var now = DateTimeOffset.UtcNow;
        if (due == "OVERDUE") query = query.Where(x => x.Status != "COMPLETED" && x.DueAt < now);
        if (due == "NEXT_7") query = query.Where(x => x.Status != "COMPLETED" && x.DueAt >= now && x.DueAt <= now.AddDays(7));
        if (due == "NEXT_30") query = query.Where(x => x.Status != "COMPLETED" && x.DueAt >= now && x.DueAt <= now.AddDays(30));
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = Txt(q);
            query = query.Where(x => EF.Functions.ILike(x.Title, "%" + term + "%"));
        }
        var total = await query.CountAsync(ct);
        // Pendências com prazo mais próximo aparecem primeiro; planos concluídos ficam ao final.
        var items = await query.OrderBy(x => x.Status == "COMPLETED").ThenBy(x => x.DueAt).ThenBy(x => x.Id)
            .Skip((p - 1) * 50).Take(50).ToListAsync(ct);
        return Results.Ok(new { items = items.Select(Row), total, page = p, pageSize = 50 });
    }

    private static IQueryable<LgpdActionPlan> Scoped(SgaDbContext db, HttpContext h)
    {
        var q = db.LgpdActionPlans.AsNoTracking();
        if (Admin(h)) return q;
        var id = ActorId(h);
        return q.Where(x => x.CreatedByUserId == id || x.ResponsibleUserId == id || x.ValidatorUserId == id);
    }

    private static async Task<IResult> Summary(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var now = DateTimeOffset.UtcNow;
        var q = Scoped(db, h);
        return Results.Ok(new {
            total = await q.CountAsync(ct),
            open = await q.CountAsync(x => x.Status == "OPEN", ct),
            inProgress = await q.CountAsync(x => x.Status == "IN_PROGRESS", ct),
            pendingValidation = await q.CountAsync(x => x.Status == "PENDING_VALIDATION", ct),
            completed = await q.CountAsync(x => x.Status == "COMPLETED", ct),
            overdue = await q.CountAsync(x => x.Status != "COMPLETED" && x.DueAt < now, ct),
            dueSoon7 = await q.CountAsync(x => x.Status != "COMPLETED" && x.DueAt >= now && x.DueAt <= now.AddDays(7), ct),
            dueSoon30 = await q.CountAsync(x => x.Status != "COMPLETED" && x.DueAt >= now && x.DueAt <= now.AddDays(30), ct),
            critical = await q.CountAsync(x => x.Status != "COMPLETED" && x.Priority == "CRITICAL", ct)
        });
    }

    private static async Task<IResult> Lookups(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var users = await db.UserAccounts.AsNoTracking().OrderBy(x => x.FullName)
            .Select(x => new { x.Id, x.FullName }).Take(500).ToListAsync(ct);
        var operations = db.RopaActivities.AsNoTracking().Where(x => x.Status != "RETIRED");
        if (!Admin(h))
        {
            var id = ActorId(h);
            operations = operations.Where(x => x.OwnerUserId == id || x.ReviewerUserId == id);
        }
        var ropa = await operations.OrderBy(x => x.Code)
            .Select(x => new { x.Id, x.Code, x.Name }).Take(500).ToListAsync(ct);
        return Results.Ok(new { users, ropa, currentUserId = ActorId(h), isAdmin = Admin(h) });
    }

    private static async Task<IResult> Get(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var row = await db.LgpdActionPlans.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (row == null || !Readable(row, h)) return Results.NotFound();
        var evidence = await db.LgpdActionEvidence.AsNoTracking().Where(x => x.PlanId == id)
            .OrderByDescending(x => x.CreatedAt).Select(x => new { x.Id, x.Label, x.Url, x.AddedBy, x.CreatedAt })
            .ToListAsync(ct);
        Etag(h, row);
        return Results.Ok(Detail(row, evidence));
    }

    private static string? Validate(LgpdActionInput i)
    {
        if (Txt(i.Title).Length is < 5 or > 240 || Txt(i.Description).Length is < 10 or > 3000 ||
            !Priorities.Contains(Txt(i.Priority).ToUpperInvariant()) || i.ResponsibleUserId == Guid.Empty ||
            i.RopaActivityId == Guid.Empty || i.DueAt == default ||
            i.DueAt < DateTimeOffset.UtcNow.AddDays(-1))
            return "Informe operação ROPA, título (5-240), descrição (10-3000), prioridade, responsável e prazo válido.";
        if (i.ValidatorUserId == i.ResponsibleUserId)
            return "Executor e validador devem ser pessoas diferentes.";
        return null;
    }

    private static async Task<bool> References(LgpdActionInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var id = ActorId(h);
        if (!await db.RopaActivities.AnyAsync(x => x.Id == i.RopaActivityId && x.Status != "RETIRED" &&
            (Admin(h) || x.OwnerUserId == id || x.ReviewerUserId == id), ct)) return false;
        if (!await db.UserAccounts.AnyAsync(x => x.Id == i.ResponsibleUserId, ct)) return false;
        if (i.ValidatorUserId.HasValue && !await db.UserAccounts.AnyAsync(x => x.Id == i.ValidatorUserId.Value, ct)) return false;
        return true;
    }

    private static void Apply(LgpdActionPlan p, LgpdActionInput i, string actor)
    {
        p.Title = Txt(i.Title);
        p.Description = Txt(i.Description);
        p.Priority = Txt(i.Priority).ToUpperInvariant();
        p.ResponsibleUserId = i.ResponsibleUserId;
        p.ValidatorUserId = i.ValidatorUserId;
        p.DueAt = i.DueAt.ToUniversalTime();
        p.Change(actor);
    }

    private static void Event(SgaDbContext db, LgpdActionPlan p, HttpContext h, string action, string note)
    {
        var state = JsonSerializer.Serialize(new { p.Id, p.RopaActivityId, p.Status, p.Priority, p.DueAt,
            p.CreatedByUserId, p.ResponsibleUserId, p.ValidatorUserId, p.Revision });
        db.LgpdActionEvents.Add(new LgpdActionEvent {
            PlanId = p.Id, Action = action, Actor = Actor(h), Note = note,
            StateSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(state))).ToLowerInvariant()
        });
        db.AuditEvents.Add(new AuditEvent(Actor(h), "LGPD_ACTION_" + action, "LgpdActionPlan", p.Id.ToString(), null, null,
            description: "Plano de ação LGPD: " + action + "; detalhes restritos ao módulo Privacy.",
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
    }

    private static async Task<IResult> Create(LgpdActionInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var error = Validate(input);
        if (error != null) return Results.BadRequest(new { message = error });
        if (!await References(input, db, h, ct)) return Results.BadRequest(new { message = "ROPA ou usuário não encontrado no seu escopo." });
        if (input.ValidatorUserId == ActorId(h)) return Results.BadRequest(new { message = "O criador não pode ser validador." });
        var p = new LgpdActionPlan(Actor(h), ActorId(h)) { RopaActivityId = input.RopaActivityId };
        Apply(p, input, Actor(h));
        db.LgpdActionPlans.Add(p);
        Event(db, p, h, "CREATED", "Plano cadastrado.");
        await db.SaveChangesAsync(ct);
        Etag(h, p);
        return Results.Created("/api/v1/privacy/actions/" + p.Id, Row(p));
    }

    private static async Task<IResult> Update(Guid id, LgpdActionInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var error = Validate(input);
        if (error != null) return Results.BadRequest(new { message = error });
        if (!HasRevision(h, out var rev)) return Results.Json(new { message = "Informe If-Match." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var p = await Lock(db, id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        if (!Editable(p, h)) return Results.Forbid();
        if (p.Revision != rev) return Results.Conflict(new { message = "Registro alterado por outra pessoa; atualize a tela." });
        if (p.Status is not ("OPEN" or "IN_PROGRESS")) return Results.Conflict(new { message = "Plano bloqueado para edição durante validação ou após encerramento." });
        if (p.RopaActivityId != input.RopaActivityId) return Results.BadRequest(new { message = "O vínculo ROPA não pode ser alterado." });
        if (!await References(input, db, h, ct)) return Results.BadRequest(new { message = "Referências inválidas ou ROPA fora do seu escopo." });
        if (input.ValidatorUserId == p.CreatedByUserId) return Results.BadRequest(new { message = "Criador não pode ser validador." });
        Apply(p, input, Actor(h));
        Event(db, p, h, "UPDATED", "Plano atualizado.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        Etag(h, p);
        return Results.Ok(Row(p));
    }

    private static async Task<IResult> Start(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!HasRevision(h, out var rev)) return Results.Json(new { message = "Informe If-Match." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var p = await Lock(db, id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        if (!Executor(p, h)) return Results.Forbid();
        if (p.Revision != rev || p.Status != "OPEN") return Results.Conflict(new { message = "Estado incompatível ou versão desatualizada." });
        p.Status = "IN_PROGRESS"; p.Change(Actor(h)); Event(db, p, h, "STARTED", "Execução iniciada.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        Etag(h, p);
        return Results.Ok(Row(p));
    }

    private static async Task<IResult> AddEvidence(Guid id, LgpdEvidenceInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (Txt(input.Label).Length is < 5 or > 240 || !LgpdActionRules.ValidEvidenceUrl(Txt(input.Url)))
            return Results.BadRequest(new { message = "Informe descrição de 5 a 240 caracteres e URL HTTPS sem parâmetros, tokens ou fragmentos." });
        if (!HasRevision(h, out var rev)) return Results.Json(new { message = "Informe If-Match." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var p = await Lock(db, id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        if (!Executor(p, h) && !Editable(p, h)) return Results.Forbid();
        if (p.Revision != rev || p.Status is not ("OPEN" or "IN_PROGRESS"))
            return Results.Conflict(new { message = "Registro desatualizado ou evidência bloqueada." });
        if (await db.LgpdActionEvidence.CountAsync(x => x.PlanId == id, ct) >= 30)
            return Results.BadRequest(new { message = "Limite de 30 evidências por plano." });
        db.LgpdActionEvidence.Add(new LgpdActionEvidence { PlanId = id, Label = Txt(input.Label), Url = Txt(input.Url), AddedBy = Actor(h) });
        p.Change(Actor(h)); Event(db, p, h, "EVIDENCE_ADDED", "Referência de evidência incluída.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        Etag(h, p);
        return Results.Ok(new { message = "Evidência vinculada.", revision = p.Revision });
    }

    private static async Task<IResult> Submit(Guid id, LgpdResolutionInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (Txt(input.Resolution).Length is < 10 or > 3000)
            return Results.BadRequest(new { message = "Descreva a resolução (10 a 3000 caracteres)." });
        if (!HasRevision(h, out var rev)) return Results.Json(new { message = "Informe If-Match." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var p = await Lock(db, id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        if (!Executor(p, h)) return Results.Forbid();
        if (p.Revision != rev || p.Status != "IN_PROGRESS") return Results.Conflict(new { message = "Plano não está em execução ou está desatualizado." });
        var evidenceCount = await db.LgpdActionEvidence.CountAsync(x => x.PlanId == id, ct);
        if (!LgpdActionRules.CanSubmit(p.Status, evidenceCount, input.Resolution))
            return Results.BadRequest(new { message = "É necessário informar resolução e evidência antes da validação." });
        p.Resolution = Txt(input.Resolution);
        p.Status = "PENDING_VALIDATION";
        p.SubmittedAt = DateTimeOffset.UtcNow;
        p.Change(Actor(h)); Event(db, p, h, "SUBMITTED", "Conclusão solicitada; aguardando avaliação independente.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        Etag(h, p);
        return Results.Ok(Row(p));
    }

    private static async Task<IResult> Review(Guid id, LgpdActionDecisionInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var decision = Txt(input.Decision).ToUpperInvariant();
        if (decision is not ("APPROVED" or "RETURNED") || Txt(input.Reason).Length is < 10 or > 1000)
            return Results.BadRequest(new { message = "Decisão APPROVED/RETURNED e justificativa de 10 a 1000 caracteres são obrigatórias." });
        if (!HasRevision(h, out var rev)) return Results.Json(new { message = "Informe If-Match." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var p = await Lock(db, id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        if (!Reviewer(p, h)) return Results.Forbid();
        if (p.Revision != rev || p.Status != "PENDING_VALIDATION")
            return Results.Conflict(new { message = "Plano fora de validação ou versão desatualizada." });
        if (decision == "APPROVED")
        {
            var evidenceCount = await db.LgpdActionEvidence.CountAsync(x => x.PlanId == id, ct);
            if (!LgpdActionRules.CanClose(p.Status, Reviewer(p, h),
                LgpdActionRules.IndependentValidator(ActorId(h), p.CreatedByUserId, p.ResponsibleUserId), evidenceCount, p.Resolution))
                return Results.BadRequest(new { message = "Não é possível encerrar sem validação independente, resolução e evidência." });
            p.Status = "COMPLETED"; p.ClosedAt = DateTimeOffset.UtcNow; p.ClosedBy = Actor(h);
        }
        else { p.Status = "IN_PROGRESS"; p.SubmittedAt = null; }
        p.Change(Actor(h)); Event(db, p, h, decision == "APPROVED" ? "APPROVED" : "RETURNED", Txt(input.Reason));
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        Etag(h, p);
        return Results.Ok(Row(p));
    }

    private static async Task<IResult> History(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var p = await db.LgpdActionPlans.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (p == null || !Readable(p, h)) return Results.NotFound();
        var events = await db.LgpdActionEvents.AsNoTracking().Where(x => x.PlanId == id)
            .OrderBy(x => x.CreatedAt).Select(x => new { x.Id, x.Action, x.Actor, x.Note, x.StateSha256, x.CreatedAt }).ToListAsync(ct);
        return Results.Ok(new { items = events });
    }
}
