using System.Security.Claims;
using System.Text.Json;
using System.Text;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class AccessReviewEndpoints
{
    public static void MapAccessReviews(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/access-review-campaigns").RequireAuthorization();
        group.MapGet("/", List);
        group.MapGet("/pending-alerts", PendingAlerts);
        group.MapGet("/options", Options).RequireAuthorization("AccessManager");
        group.MapPost("/", Create).RequireAuthorization("AccessManager");
        group.MapGet("/{id:guid}", Detail);
        group.MapGet("/{id:guid}/export", Export);
        group.MapPost("/{id:guid}/items/{itemId:guid}/decision", Decide);
        group.MapPost("/{id:guid}/items/{itemId:guid}/execute-revocation", Revoke)
            .RequireAuthorization("AccessManager");
        group.MapPost("/{id:guid}/complete", Complete);
    }
    private static Guid Account(ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static bool Manager(ClaimsPrincipal user) => user.IsInRole("SGA.Admin") || user.IsInRole("SGA.AccessManager");
    private static bool CanRead(ClaimsPrincipal user, AccessReviewCampaign campaign) =>
        Manager(user) || user.IsInRole("SGA.Auditor") || Account(user) == campaign.ReviewerUserId;
    private static bool CanDecide(ClaimsPrincipal user, AccessReviewCampaign campaign) =>
        Manager(user) || Account(user) == campaign.ReviewerUserId;
    private static string Actor(HttpContext http) => http.User.Identity?.Name ?? "unknown";
    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
    private static void Audit(SgaDbContext db, HttpContext http, string action, object entity, Guid id)
    {
        db.AuditEvents.Add(new AuditEvent(Actor(http), action, "AccessReview", id.ToString(),
            null, JsonSerializer.Serialize(entity), description: "Revisão periódica de acessos",
            ipAddress: http.Connection.RemoteIpAddress?.ToString(), correlationId: http.TraceIdentifier));
    }
    private static async Task<IResult> List(SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var account = Account(http.User);
        var query = db.ReviewCampaigns.AsNoTracking();
        if (!Manager(http.User) && !http.User.IsInRole("SGA.Auditor"))
            query = query.Where(x => x.ReviewerUserId == account);
        var today = Today();
        var rows = await query.OrderByDescending(x => x.CreatedAt).Select(x => new {
            x.Id, x.Name, x.DueDate, x.CompletedAt, x.ReviewerUserId,
            ReviewerName = db.UserAccounts.Where(u => u.Id == x.ReviewerUserId).Select(u => u.FullName).FirstOrDefault(),
            Status = x.CompletedAt != null ? "Concluída" : x.DueDate < today ? "Vencida" : "Em andamento",
            Total = db.AccessReviews.Count(i => i.CampaignId == x.Id),
            Pending = db.AccessReviews.Count(i => i.CampaignId == x.Id && i.CompletedAt == null),
            PendingRevocations = db.AccessReviews.Count(i => i.CampaignId == x.Id && i.Decision == "RevokeRequested" && i.RevocationExecutedAt == null)
        }).ToListAsync(ct);
        return Results.Ok(new { campaigns = rows, canCreate = Manager(http.User) });
    }
    private static async Task<IResult> PendingAlerts(SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var account = Account(http.User);
        var query = db.ReviewCampaigns.AsNoTracking();
        if (!Manager(http.User) && !http.User.IsInRole("SGA.Auditor"))
            query = query.Where(x => x.ReviewerUserId == account);
        var today = Today();
        var near = today.AddDays(7);
        var campaigns = await query.Select(x => new {
            x.Id, x.Name, x.DueDate, x.CompletedAt,
            Reviewer = db.UserAccounts.Where(u => u.Id == x.ReviewerUserId).Select(u => u.FullName).FirstOrDefault(),
            PendingDecisions = db.AccessReviews.Count(i => i.CampaignId == x.Id && i.CompletedAt == null),
            PendingRevocations = db.AccessReviews.Count(i => i.CampaignId == x.Id && i.Decision == "RevokeRequested" && i.RevocationExecutedAt == null)
        }).Where(x => x.CompletedAt == null && x.DueDate <= near || x.PendingRevocations > 0).ToListAsync(ct);
        var items = new List<PendingCampaignAlert>();
        foreach (var c in campaigns) {
            if (c.PendingRevocations > 0)
                items.Add(new("revocations", c.Id, c.Name, c.Reviewer ?? "", c.DueDate,
                    "Revogação pendente", "Error", c.PendingRevocations,
                    "A execução deve ser realizada por um administrador ou gestor de acessos.", 0));
            if (c.CompletedAt == null && c.DueDate < today)
                items.Add(new("overdue", c.Id, c.Name, c.Reviewer ?? "", c.DueDate,
                    "Campanha vencida", "Error", c.PendingDecisions,
                    c.PendingDecisions == 0 ? "As decisões terminaram; falta concluir a campanha." : "Existem decisões pendentes após o prazo da campanha.", 1));
            else if (c.CompletedAt == null && c.DueDate <= near)
                items.Add(new("dueSoon", c.Id, c.Name, c.Reviewer ?? "", c.DueDate,
                    c.DueDate == today ? "Campanha vence hoje" : "Campanha próxima do prazo", "Warning", c.PendingDecisions,
                    c.PendingDecisions == 0 ? "As decisões terminaram; falta concluir a campanha." : "Conclua as decisões até o prazo indicado.", 2));
        }
        http.Response.Headers.CacheControl = "no-store";
        return Results.Ok(new {
            generatedAt = DateTimeOffset.UtcNow, today, daysAhead = 7,
            summary = new {overdueCampaigns = items.Count(x => x.Kind == "overdue"),
                dueSoonCampaigns = items.Count(x => x.Kind == "dueSoon"),
                pendingRevocations = items.Where(x => x.Kind == "revocations").Sum(x => x.PendingCount)},
            items = items.OrderBy(x => x.Priority).ThenBy(x => x.DueDate).ThenBy(x => x.CampaignId).ToList()
        });
    }
    private static async Task<IResult> Options(SgaDbContext db, CancellationToken ct) => Results.Ok(new {
        users = await db.UserAccounts.AsNoTracking().Where(x => x.Status == UserStatus.Active)
            .OrderBy(x => x.FullName).Select(x => new { x.Id, name = x.FullName }).ToListAsync(ct),
        departments = await db.Departments.AsNoTracking().OrderBy(x => x.Name).Select(x => new { x.Id, x.Name }).ToListAsync(ct),
        assets = await db.Assets.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Name).Select(x => new { x.Id, x.Name }).ToListAsync(ct)
    });
    private static async Task<IResult> Create(CreateCampaign input, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (input.DueDate < Today()) return Results.BadRequest(new { message = "Prazo não pode estar no passado." });
        if (!await db.UserAccounts.AnyAsync(x => x.Id == input.ReviewerUserId && x.Status == UserStatus.Active, ct))
            return Results.BadRequest(new { message = "Escolha um responsável ativo." });
        if (input.DepartmentId.HasValue && !await db.Departments.AnyAsync(x => x.Id == input.DepartmentId, ct)
            || input.AssetId.HasValue && !await db.Assets.AnyAsync(x => x.Id == input.AssetId && x.IsActive, ct))
            return Results.BadRequest(new { message = "Escopo inválido." });
        AccessReviewCampaign campaign;
        try { campaign = new(input.Name, input.ReviewerUserId, input.DueDate, input.DepartmentId, input.AssetId, Actor(http)); }
        catch (ArgumentException e) { return Results.BadRequest(new { message = e.Message }); }
        var today = Today();
        var accesses = await (from a in db.UserAccesses
            join u in db.UserAccounts on a.UserId equals u.Id
            join asset in db.Assets on a.AssetId equals asset.Id
            join profile in db.AccessProfiles on a.ProfileId equals profile.Id
            where a.IsActive && a.StartDate <= today && (a.EndDate == null || a.EndDate >= today)
                && (input.DepartmentId == null || u.DepartmentId == input.DepartmentId)
                && (input.AssetId == null || a.AssetId == input.AssetId)
            select new { Access = a, UserName = u.FullName, AssetName = asset.Name, ProfileName = profile.Name }).ToListAsync(ct);
        if (accesses.Count == 0) return Results.BadRequest(new { message = "Nenhum acesso vigente encontrado para este escopo." });
        db.ReviewCampaigns.Add(campaign);
        foreach (var item in accesses) db.AccessReviews.Add(new AccessReview(campaign.Id, item.Access,
            item.UserName, item.AssetName, item.ProfileName, campaign.DueDate, Actor(http)));
        Audit(db, http, "CREATE_ACCESS_REVIEW_CAMPAIGN", new { campaign.Id, campaign.Name, campaign.ReviewerUserId,
            campaign.DueDate, campaign.DepartmentId, campaign.AssetId, total = accesses.Count }, campaign.Id);
        await db.SaveChangesAsync(ct);
        return Results.Created($"/api/v1/access-review-campaigns/{campaign.Id}", new { campaign.Id });
    }
    private static string CsvCell(string? value)
    {
        var text = value ?? string.Empty;
        // Treat text as text when opening the file in spreadsheet applications.
        var trimmed = text.TrimStart();
        if (trimmed.Length > 0 && "=+-@".Contains(trimmed[0])
            || text.StartsWith('\t') || text.StartsWith('\r') || text.StartsWith('\n'))
            text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
    private static string CsvRow(params string?[] values) => string.Join(";", values.Select(CsvCell));
    private static string Stamp(DateTimeOffset? value) =>
        value?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture) ?? string.Empty;
    private static async Task<IResult> Export(Guid id, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var campaign = await db.ReviewCampaigns.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (campaign == null) return Results.NotFound();
        if (!CanRead(http.User, campaign)) return Results.Forbid();
        var items = await db.AccessReviews.AsNoTracking().Where(x => x.CampaignId == id)
            .OrderBy(x => x.UserName).ThenBy(x => x.Id).ToListAsync(ct);
        var reviewer = await db.UserAccounts.AsNoTracking().Where(x => x.Id == campaign.ReviewerUserId)
            .Select(x => x.FullName).SingleOrDefaultAsync(ct);
        var exportedAt = DateTimeOffset.UtcNow;
        var state = campaign.CompletedAt != null ? "Concluída" : campaign.DueDate < Today() ? "Vencida" : "Em andamento";
        var csv = new StringBuilder();
        csv.Append(CsvRow("Campanha ID", "Campanha", "Situação da campanha", "Responsável ID", "Responsável",
            "Prazo", "Campanha criada em (UTC)", "Campanha criada por", "Campanha concluída em (UTC)",
            "Departamento do escopo ID", "Sistema do escopo ID", "Revisão ID", "Vínculo de acesso ID",
            "Usuário na criação", "Sistema na criação", "Perfil na criação", "Escopo na criação", "Ambiente na criação",
            "Decisão", "Justificativa", "Decidido por", "Decidido em (UTC)", "Situação da revogação",
            "Revogação executada por", "Revogação executada em (UTC)", "Exportado por", "Exportado em (UTC)"));
        csv.Append("\r\n");
        foreach (var item in items)
        {
            var decision = item.Decision switch { "Keep" => "Manter", "RevokeRequested" => "Revogação solicitada", _ => "Pendente" };
            var revocation = item.Decision != "RevokeRequested" ? "Não solicitada"
                : item.RevocationExecutedAt == null ? "Pendente de execução" : "Executada no SGA";
            csv.Append(CsvRow(campaign.Id.ToString(), campaign.Name, state, campaign.ReviewerUserId.ToString(), reviewer,
                campaign.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Stamp(campaign.CreatedAt), campaign.CreatedBy,
                Stamp(campaign.CompletedAt), campaign.DepartmentId?.ToString(), campaign.AssetId?.ToString(),
                item.Id.ToString(), item.UserAccessId.ToString(), item.UserName, item.AssetName, item.ProfileName,
                item.Scope, item.Environment, decision, item.Justification, item.DecidedBy, Stamp(item.DecidedAt),
                revocation, item.RevocationExecutedBy, Stamp(item.RevocationExecutedAt), Actor(http), Stamp(exportedAt)));
            csv.Append("\r\n");
        }
        Audit(db, http, "EXPORT_ACCESS_REVIEW_CAMPAIGN", new { campaign.Id, exportedAt, exportedBy = Actor(http), total = items.Count }, id);
        await db.SaveChangesAsync(ct);
        http.Response.Headers.CacheControl = "no-store";
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return Results.File(bytes, "text/csv; charset=utf-8", $"SGA_Revisao_{id:N}_{exportedAt:yyyyMMdd_HHmmss}.csv");
    }
    private static async Task<IResult> Detail(Guid id, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var campaign = await db.ReviewCampaigns.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (campaign == null) return Results.NotFound();
        if (!CanRead(http.User, campaign)) return Results.Forbid();
        var items = await db.AccessReviews.AsNoTracking().Where(x => x.CampaignId == id).OrderBy(x => x.UserName).ToListAsync(ct);
        return Results.Ok(new { campaign, items, canDecide = CanDecide(http.User, campaign), canExecute = Manager(http.User) });
    }
    private static async Task<IResult> Decide(Guid id, Guid itemId, ReviewDecision input, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var campaign = await db.ReviewCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (campaign == null) return Results.NotFound();
        if (!CanDecide(http.User, campaign)) return Results.Forbid();
        if (campaign.CompletedAt != null) return Results.Conflict(new { message = "Campanha concluída." });
        var item = await db.AccessReviews.SingleOrDefaultAsync(x => x.Id == itemId && x.CampaignId == id, ct);
        if (item == null) return Results.NotFound();
        var access = await db.UserAccesses.SingleOrDefaultAsync(x => x.Id == item.UserAccessId, ct);
        if (access == null) return Results.Conflict(new { message = "O acesso foi removido." });
        if (input.Decision == "Keep" && (!access.IsActive || access.EndDate < Today()))
            return Results.Conflict(new { message = "Este acesso já foi revogado ou expirou. Registre a solicitação de revogação para encerrar o item." });
        try { item.Decide(input.Decision, input.Justification, Actor(http)); }
        catch (ArgumentException e) { return Results.BadRequest(new { message = e.Message }); }
        catch (InvalidOperationException e) { return Results.Conflict(new { message = e.Message }); }
        access.MarkReviewed(Actor(http));
        Audit(db, http, "DECIDE_ACCESS_REVIEW", new { item.Id, item.CampaignId, item.Decision, item.Justification, item.DecidedBy, item.DecidedAt }, item.Id);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "Outro usuário decidiu este item. Atualize a tela." }); }
        return Results.Ok(new { item.Id, item.Decision });
    }
    private static async Task<IResult> Revoke(Guid id, Guid itemId, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var campaign = await db.ReviewCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (campaign == null) return Results.NotFound();
        var item = await db.AccessReviews.SingleOrDefaultAsync(x => x.Id == itemId && x.CampaignId == id, ct);
        if (item == null) return Results.NotFound();
        var access = await db.UserAccesses.SingleOrDefaultAsync(x => x.Id == item.UserAccessId, ct);
        if (access == null) return Results.Conflict(new { message = "Acesso removido. Não foi possível executar." });
        try { item.MarkRevocationExecuted(Actor(http)); }
        catch (InvalidOperationException e) { return Results.Conflict(new { message = e.Message }); }
        var wasActive = access.IsActive;
        if (wasActive) access.Revoke(Actor(http));
        Audit(db, http, "EXECUTE_REVIEW_REVOCATION", new { item.Id, item.UserAccessId, wasActive,
            access.IsActive, item.RevocationExecutedBy, item.RevocationExecutedAt }, item.Id);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "Item alterado por outro usuário. Atualize a tela." }); }
        return Results.Ok(new { item.Id, access.IsActive });
    }
    private static async Task<IResult> Complete(Guid id, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        var campaign = await db.ReviewCampaigns.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (campaign == null) return Results.NotFound();
        if (!CanDecide(http.User, campaign)) return Results.Forbid();
        if (await db.AccessReviews.AnyAsync(x => x.CampaignId == id && x.CompletedAt == null, ct))
            return Results.Conflict(new { message = "Ainda existem decisões pendentes." });
        try { campaign.Complete(Actor(http)); }
        catch (InvalidOperationException e) { return Results.Conflict(new { message = e.Message }); }
        Audit(db, http, "COMPLETE_ACCESS_REVIEW_CAMPAIGN", new { campaign.Id, campaign.CompletedAt }, id);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "Campanha alterada. Atualize a tela." }); }
        return Results.Ok(new { campaign.Id, campaign.CompletedAt });
    }
}
public sealed record CreateCampaign(string Name, Guid ReviewerUserId, DateOnly DueDate, Guid? DepartmentId, Guid? AssetId);
public sealed record ReviewDecision(string Decision, string Justification);

public sealed record PendingCampaignAlert(string Kind, Guid CampaignId, string CampaignName,
    string Reviewer, DateOnly DueDate, string Title, string State, int PendingCount, string Description, int Priority);
