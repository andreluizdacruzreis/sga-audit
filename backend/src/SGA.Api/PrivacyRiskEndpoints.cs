using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public sealed record PrivacyRiskInput(Guid RopaActivityId, string? Title, string? Threat,
    string? PotentialHarm, string? ExistingControls, string? Mitigation,
    int Likelihood, int Impact, int ResidualLikelihood, int ResidualImpact,
    Guid? ReviewerUserId, Guid? ActionPlanId, bool RipdEvaluationRequired, string? RipdJustification);
public sealed record PrivacyRiskDecision(string? Decision, string? Reason);

/// <summary>Inventário de riscos vinculado ao ROPA, com autorização por registro e revisão independente.</summary>
public static class PrivacyRiskEndpoints
{
    private static bool Admin(HttpContext h) => h.User.IsInRole("SGA.Admin");
    private static Guid ActorId(HttpContext h) => Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static string Txt(string? t) => t?.Trim() ?? "";
    private static bool HasRevision(HttpContext h, out Guid revision) =>
        Guid.TryParse(h.Request.Headers.IfMatch.ToString().Trim('"'), out revision);
    private static void Etag(HttpContext h, PrivacyRisk risk) => h.Response.Headers.ETag = "\"" + risk.Revision + "\"";

    private static IQueryable<RopaActivity> RopaScope(SgaDbContext db, HttpContext h)
    {
        var q = db.RopaActivities.AsNoTracking();
        if (Admin(h)) return q;
        var id = ActorId(h);
        return q.Where(x => x.OwnerUserId == id || x.ReviewerUserId == id);
    }
    private static IQueryable<PrivacyRisk> Scope(SgaDbContext db, HttpContext h)
    {
        var q = db.PrivacyRisks.AsNoTracking();
        if (Admin(h)) return q;
        var id = ActorId(h);
        return q.Where(x => x.CreatedByUserId == id || x.ReviewerUserId == id ||
            db.RopaActivities.Any(r => r.Id == x.RopaActivityId && (r.OwnerUserId == id || r.ReviewerUserId == id)));
    }
    private static async Task<bool> CanView(PrivacyRisk r, SgaDbContext db, HttpContext h, CancellationToken ct) =>
        Admin(h) || r.CreatedByUserId == ActorId(h) || r.ReviewerUserId == ActorId(h) ||
        await RopaScope(db, h).AnyAsync(x => x.Id == r.RopaActivityId, ct);
    private static Task<PrivacyRisk?> Lock(SgaDbContext db, Guid id, CancellationToken ct) =>
        db.PrivacyRisks.FromSqlInterpolated($"SELECT * FROM sga.privacy_risks WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
    private static bool CanEdit(PrivacyRisk r, HttpContext h) => Admin(h) || r.CreatedByUserId == ActorId(h);
    private static bool CanReview(PrivacyRisk r, HttpContext h) =>
        PrivacyRiskRules.IndependentReviewer(ActorId(h), r.CreatedByUserId, r.ReviewerUserId, Admin(h));

    public static void MapPrivacyRisks(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/privacy/risks").RequireAuthorization("PrivacyModule");
        g.AddEndpointFilter(async (c, next) => { c.HttpContext.Response.Headers.CacheControl = "no-store"; return await next(c); });
        g.MapGet("", List);
        g.MapGet("/summary", Summary);
        g.MapGet("/lookups", Lookups);
        g.MapGet("/ropa/{ropaId:guid}/ripd.pdf", RipdPdf);
        g.MapGet("/{id:guid}", Get);
        g.MapPost("", Create);
        g.MapPut("/{id:guid}", Update);
        g.MapPost("/{id:guid}/submit", Submit);
        g.MapPost("/{id:guid}/review", Review);
        g.MapGet("/{id:guid}/history", History);
    }

    private static object Row(PrivacyRisk r) => new
    {
        r.Id, r.RopaActivityId, r.Title, r.Status, r.Likelihood, r.Impact,
        r.ResidualLikelihood, r.ResidualImpact, r.ReviewerUserId, r.CreatedByUserId,
        r.RipdEvaluationRequired, r.Revision, r.ActionPlanId, r.CreatedAt,
        inherentScore = PrivacyRiskRules.Score(r.Likelihood, r.Impact),
        inherentLevel = PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.Likelihood, r.Impact)),
        residualScore = PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact),
        residualLevel = PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact))
    };
    private static object Detail(PrivacyRisk r) => new
    {
        r.Id, r.RopaActivityId, r.Title, r.Threat, r.PotentialHarm, r.ExistingControls, r.Mitigation,
        r.Likelihood, r.Impact, r.ResidualLikelihood, r.ResidualImpact,
        r.Status, r.CreatedByUserId, r.ReviewerUserId, r.ActionPlanId,
        r.RipdEvaluationRequired, r.RipdJustification,
        r.ReviewNote, r.ReviewedAt, r.ReviewedBy, r.Revision, r.CreatedAt,
        inherentScore = PrivacyRiskRules.Score(r.Likelihood, r.Impact),
        inherentLevel = PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.Likelihood, r.Impact)),
        residualScore = PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact),
        residualLevel = PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact))
    };

    private static async Task<IResult> List(Guid? ropaActivityId, string? status, int? page,
        SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        if (page is < 1 or > 100000 || (status != null && status is not ("DRAFT" or "IN_REVIEW" or "APPROVED" or "RETURNED")))
            return Results.BadRequest(new { message = "Filtros inválidos." });
        var query = Scope(db, h);
        if (ropaActivityId.HasValue) query = query.Where(x => x.RopaActivityId == ropaActivityId);
        if (status != null) query = query.Where(x => x.Status == status);
        var p = page ?? 1;
        var total = await query.CountAsync(ct);
        var records = await query.OrderBy(x => x.Status == "APPROVED").ThenByDescending(x => x.CreatedAt)
            .Skip((p - 1) * 50).Take(50).ToListAsync(ct);
        return Results.Ok(new { items = records.Select(Row), total, page = p, pageSize = 50 });
    }
    private static async Task<IResult> Summary(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var q = Scope(db, h);
        return Results.Ok(new {
            total = await q.CountAsync(ct),
            draft = await q.CountAsync(x => x.Status == "DRAFT" || x.Status == "RETURNED", ct),
            inReview = await q.CountAsync(x => x.Status == "IN_REVIEW", ct),
            approved = await q.CountAsync(x => x.Status == "APPROVED", ct),
            critical = await q.CountAsync(x => x.Status != "APPROVED" && x.Likelihood * x.Impact >= 15, ct),
            ripdEvaluation = await q.CountAsync(x => x.RipdEvaluationRequired, ct)
        });
    }
    private static async Task<IResult> Lookups(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var ropa = await RopaScope(db, h).Where(x => x.Status != "RETIRED")
            .OrderBy(x => x.Code).Select(x => new { x.Id, x.Code, x.Name }).Take(500).ToListAsync(ct);
        var users = await db.UserAccounts.AsNoTracking().OrderBy(x => x.FullName)
            .Select(x => new { x.Id, x.FullName }).Take(500).ToListAsync(ct);
        var plans = db.LgpdActionPlans.AsNoTracking();
        if (!Admin(h))
        {
            var id = ActorId(h);
            plans = plans.Where(x => x.CreatedByUserId == id || x.ResponsibleUserId == id || x.ValidatorUserId == id);
        }
        var actions = await plans.OrderByDescending(x => x.CreatedAt)
            .Select(x => new { x.Id, x.RopaActivityId, x.Title }).Take(500).ToListAsync(ct);
        return Results.Ok(new { ropa, users, actions, currentUserId = ActorId(h), isAdmin = Admin(h) });
    }
    private static async Task<IResult> Get(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var r = await db.PrivacyRisks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (r == null || !await CanView(r, db, h, ct)) return Results.NotFound();
        Etag(h, r);
        return Results.Ok(Detail(r));
    }
    private static string? Validate(PrivacyRiskInput i)
    {
        if (i.RopaActivityId == Guid.Empty || Txt(i.Title).Length is < 5 or > 240 ||
            Txt(i.Threat).Length is < 10 or > 2000 || Txt(i.PotentialHarm).Length is < 10 or > 2000 ||
            Txt(i.ExistingControls).Length is < 5 or > 2000 || Txt(i.Mitigation).Length is < 10 or > 2000 ||
            Txt(i.RipdJustification).Length > 1000 || !PrivacyRiskRules.ValidScore(i.Likelihood, i.Impact) ||
            !PrivacyRiskRules.ValidScore(i.ResidualLikelihood, i.ResidualImpact))
            return "Preencha ROPA, título, ameaça, impacto, controles, mitigação e notas; notas 1-5 para todos os fatores.";
        return null;
    }
    private static async Task<bool> References(PrivacyRiskInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!await RopaScope(db, h).AnyAsync(x => x.Id == i.RopaActivityId && x.Status != "RETIRED", ct)) return false;
        if (i.ReviewerUserId.HasValue && !await db.UserAccounts.AnyAsync(x => x.Id == i.ReviewerUserId, ct)) return false;
        if (i.ActionPlanId.HasValue && !await db.LgpdActionPlans.AnyAsync(x => x.Id == i.ActionPlanId && x.RopaActivityId == i.RopaActivityId &&
            (Admin(h) || x.CreatedByUserId == ActorId(h) || x.ResponsibleUserId == ActorId(h) || x.ValidatorUserId == ActorId(h)), ct)) return false;
        return true;
    }
    private static void Apply(PrivacyRisk r, PrivacyRiskInput i, string actor)
    {
        r.Title = Txt(i.Title); r.Threat = Txt(i.Threat); r.PotentialHarm = Txt(i.PotentialHarm);
        r.ExistingControls = Txt(i.ExistingControls); r.Mitigation = Txt(i.Mitigation);
        r.Likelihood = i.Likelihood; r.Impact = i.Impact;
        r.ResidualLikelihood = i.ResidualLikelihood; r.ResidualImpact = i.ResidualImpact;
        r.ActionPlanId = i.ActionPlanId; r.ReviewerUserId = i.ReviewerUserId;
        r.RipdEvaluationRequired = i.RipdEvaluationRequired;
        r.RipdJustification = Txt(i.RipdJustification);
        r.Change(actor);
    }
    private static void Event(SgaDbContext db, PrivacyRisk r, HttpContext h, string action, string note)
    {
        var snapshot = JsonSerializer.Serialize(new { r.Id, r.RopaActivityId, r.Status, r.Likelihood, r.Impact,
            r.ResidualLikelihood, r.ResidualImpact, r.ActionPlanId, r.Revision, r.RipdEvaluationRequired });
        db.PrivacyRiskEvents.Add(new PrivacyRiskEvent {
            RiskId = r.Id, Action = action, Actor = Actor(h), Note = note,
            StateSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(snapshot))).ToLowerInvariant()
        });
        db.AuditEvents.Add(new AuditEvent(Actor(h), "PRIVACY_RISK_" + action, "PrivacyRisk", r.Id.ToString(), null, null,
            description: "Avaliação de risco de privacidade: " + action,
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
    }
    private static async Task<IResult> Create(PrivacyRiskInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var error = Validate(input);
        if (error != null) return Results.BadRequest(new { message = error });
        if (!await References(input, db, h, ct)) return Results.BadRequest(new { message = "ROPA, responsável ou plano fora do escopo." });
        if (input.ReviewerUserId == ActorId(h)) return Results.BadRequest(new { message = "O autor não pode ser o revisor." });
        var r = new PrivacyRisk(Actor(h), ActorId(h)) { RopaActivityId = input.RopaActivityId };
        Apply(r, input, Actor(h));
        db.PrivacyRisks.Add(r); Event(db, r, h, "CREATED", "Avaliação criada como rascunho.");
        await db.SaveChangesAsync(ct); Etag(h, r);
        return Results.Created("/api/v1/privacy/risks/" + r.Id, Detail(r));
    }
    private static async Task<IResult> Update(Guid id, PrivacyRiskInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var error = Validate(input);
        if (error != null) return Results.BadRequest(new { message = error });
        if (!HasRevision(h, out var revision)) return Results.Json(new { message = "If-Match obrigatório." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var r = await Lock(db, id, ct);
        if (r == null || !await CanView(r, db, h, ct)) return Results.NotFound();
        if (!CanEdit(r, h)) return Results.Forbid();
        if (r.Revision != revision || r.Status is not ("DRAFT" or "RETURNED"))
            return Results.Conflict(new { message = "Versão desatualizada ou avaliação bloqueada." });
        if (input.RopaActivityId != r.RopaActivityId || !await References(input, db, h, ct))
            return Results.BadRequest(new { message = "Vínculo ROPA imutável; confira plano e revisor." });
        if (input.ReviewerUserId == r.CreatedByUserId) return Results.BadRequest(new { message = "Autor não pode revisar o próprio risco." });
        Apply(r, input, Actor(h)); Event(db, r, h, "UPDATED", "Avaliação alterada.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); Etag(h, r);
        return Results.Ok(Detail(r));
    }
    private static async Task<IResult> Submit(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!HasRevision(h, out var revision)) return Results.Json(new { message = "If-Match obrigatório." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var r = await Lock(db, id, ct);
        if (r == null || !await CanView(r, db, h, ct)) return Results.NotFound();
        if (!CanEdit(r, h)) return Results.Forbid();
        if (r.Revision != revision || r.Status is not ("DRAFT" or "RETURNED"))
            return Results.Conflict(new { message = "Versão desatualizada ou estado inválido." });
        if (!PrivacyRiskRules.CanSubmit("DRAFT", r.Title, r.Threat, r.PotentialHarm, r.ExistingControls,
            r.Mitigation, r.RipdJustification, r.Likelihood, r.Impact, r.ResidualLikelihood, r.ResidualImpact))
            return Results.BadRequest(new { message = "Complete a justificativa de avaliação RIPD e todos os campos antes da revisão." });
        if (r.ReviewerUserId == r.CreatedByUserId) return Results.BadRequest(new { message = "O autor não pode ser revisor." });
        r.Status = "IN_REVIEW"; r.Change(Actor(h)); Event(db, r, h, "SUBMITTED", "Enviado para avaliação independente.");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); Etag(h, r);
        return Results.Ok(Detail(r));
    }
    private static async Task<IResult> Review(Guid id, PrivacyRiskDecision input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var decision = Txt(input.Decision).ToUpperInvariant();
        if (decision is not ("APPROVED" or "RETURNED") || Txt(input.Reason).Length is < 10 or > 1000)
            return Results.BadRequest(new { message = "Decisão e justificativa (10 a 1000 caracteres) obrigatórias." });
        if (!HasRevision(h, out var revision)) return Results.Json(new { message = "If-Match obrigatório." }, statusCode: 428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var r = await Lock(db, id, ct);
        if (r == null || !await CanView(r, db, h, ct)) return Results.NotFound();
        if (!CanReview(r, h)) return Results.Forbid();
        if (r.Revision != revision || r.Status != "IN_REVIEW")
            return Results.Conflict(new { message = "Avaliação fora de revisão ou versão desatualizada." });
        r.Status = decision; r.ReviewNote = Txt(input.Reason);
        r.ReviewedAt = DateTimeOffset.UtcNow; r.ReviewedBy = Actor(h);
        r.Change(Actor(h)); Event(db, r, h, decision, Txt(input.Reason));
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); Etag(h, r);
        return Results.Ok(Detail(r));
    }
    private static async Task<IResult> History(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var r = await db.PrivacyRisks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (r == null || !await CanView(r, db, h, ct)) return Results.NotFound();
        var events = await db.PrivacyRiskEvents.AsNoTracking().Where(x => x.RiskId == id)
            .OrderBy(x => x.CreatedAt).Select(x => new { x.Id, x.Action, x.Actor, x.Note, x.StateSha256, x.CreatedAt }).ToListAsync(ct);
        return Results.Ok(new { items = events });
    }
    private static async Task<IResult> RipdPdf(Guid ropaId, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var ropa = await RopaScope(db, h).SingleOrDefaultAsync(x => x.Id == ropaId, ct);
        if (ropa == null) return Results.NotFound();
        var reportQuery = Scope(db, h).Where(x => x.RopaActivityId == ropaId);
        if (await reportQuery.CountAsync(ct) > 200)
            return Results.BadRequest(new { message = "A operação possui mais de 200 avaliações. Divida o relatório em lotes para evitar omissões." });
        var risks = await reportQuery.OrderByDescending(x => x.Likelihood * x.Impact).ToListAsync(ct);
        if (risks.Count == 0) return Results.BadRequest(new { message = "Cadastre uma avaliação de risco para emitir o rascunho do RIPD." });
        var pdf = PrivacyRipdPdf.Create(ropa, risks, Actor(h), DateTimeOffset.UtcNow);
        var hash = Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant();
        h.Response.Headers["X-SGA-Document-SHA256"] = hash;
        db.AuditEvents.Add(new AuditEvent(Actor(h), "PRIVACY_RIPD_EXPORTED", "RopaActivity", ropaId.ToString(), null, null,
            description: "Rascunho RIPD emitido sob demanda; hash SHA-256: " + hash,
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
        await db.SaveChangesAsync(ct);
        return Results.File(pdf, "application/pdf", "RIPD-rascunho-" + ropa.Id + ".pdf");
    }
}
