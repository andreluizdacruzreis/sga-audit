using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.Json;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record KnowledgeInput(string? Kind, Guid DepartmentId, Guid? SourceTicketId, Guid? SourceIncidentId,
    string? Title, string? Problem, string? Cause, string? Solution, string? Keywords, Guid? CategoryId, string? Audience,
    string? ActionPlan, string? VerificationPlan, string? PrivacyStatus, string? PrivacyAssessment, Guid? ActionOwnerId,
    DateOnly? ActionDueDate, string? ActionStatus, string? VerificationEvidence, Guid Revision, string? Reason);
public sealed record KnowledgeAction(Guid Revision, string? Action, string? Reason, bool PrivacyReviewed=false);
public sealed record KnowledgeLinkInput(Guid ArticleId, Guid Revision, string? Reason);
public sealed class KnowledgeRow
{
 public KnowledgeArticle Article { get; set; } = null!;
 public KnowledgeVersion Version { get; set; } = null!;
 public string Department { get; set; } = "";
 public string? Category { get; set; }
}

public static class KnowledgeEndpoints
{
    public static bool IncidentAccess(HttpContext h) => h.User.IsInRole("SGA.Admin") || h.User.HasClaim("sga_module", "Incidents");
    public static bool Manages(KnowledgeArticle a, TicketViewer viewer, bool incidents) => viewer.Admin ||
        (a.Kind == "Lesson" ? incidents : viewer.Agent && viewer.DepartmentId == a.DepartmentId);
    public static IQueryable<KnowledgeRow> Readable(SgaDbContext db, TicketViewer viewer, bool incidents) =>
        from a in db.KnowledgeArticles.AsNoTracking()
        join v in db.KnowledgeVersions.AsNoTracking() on new { ArticleId = a.Id, Number = a.PublishedVersion } equals new { v.ArticleId, Number = (int?)v.Number }
        join d in db.Departments on a.DepartmentId equals d.Id
        join c in db.TicketCategories on v.CategoryId equals (Guid?)c.Id into categories
        from c in categories.DefaultIfEmpty()
        where a.State != "Archived" && v.PublishedAt != null &&
            (a.Kind == "Lesson" ? incidents || viewer.Admin : viewer.Admin || v.Audience == "Company" ||
                v.Audience == "Department" && a.DepartmentId == viewer.DepartmentId ||
                v.Audience == "Internal" && viewer.Agent && a.DepartmentId == viewer.DepartmentId)
        select new KnowledgeRow { Article = a, Version = v, Department = d.Name, Category = c == null ? null : c.Name };
    public static IQueryable<KnowledgeRow> Managed(SgaDbContext db, TicketViewer viewer, bool incidents) =>
        from a in db.KnowledgeArticles.AsNoTracking()
        join v in db.KnowledgeVersions.AsNoTracking() on new { ArticleId = a.Id, Number = a.CurrentVersion } equals new { v.ArticleId, v.Number }
        join d in db.Departments on a.DepartmentId equals d.Id
        join c in db.TicketCategories on v.CategoryId equals (Guid?)c.Id into categories
        from c in categories.DefaultIfEmpty()
        where viewer.Admin || (a.Kind == "Lesson" ? incidents : viewer.Agent && a.DepartmentId == viewer.DepartmentId)
        select new KnowledgeRow { Article = a, Version = v, Department = d.Name, Category = c == null ? null : c.Name };
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static void Audit(SgaDbContext db, HttpContext h, KnowledgeArticle a, string action, string reason) =>
        db.AuditEvents.Add(new AuditEvent(Actor(h), "KNOWLEDGE_" + action, "KnowledgeArticle", a.Id.ToString(), null,
            JsonSerializer.Serialize(new { a.Code, a.Kind, a.State, a.CurrentVersion, a.PublishedVersion, a.Revision, reason }),
            description: reason, ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
    public static void MapKnowledge(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/auth/knowledge").RequireAuthorization();
        g.AddEndpointFilter(async (c, next) => { c.HttpContext.Response.Headers.CacheControl = "no-store"; return await next(c); });
        g.MapGet("", (SgaDbContext db, HttpContext h, CancellationToken ct) => List(db, h, false, ct));
        g.MapGet("/{id:guid}", (Guid id, SgaDbContext db, HttpContext h, CancellationToken ct) => Detail(id, db, h, false, ct));
        g.MapGet("/manage", (SgaDbContext db, HttpContext h, CancellationToken ct) => List(db, h, true, ct));
        g.MapGet("/manage/{id:guid}", (Guid id, SgaDbContext db, HttpContext h, CancellationToken ct) => Detail(id, db, h, true, ct));
        g.MapGet("/manage/options", Options);
        g.MapGet("/manage/from-ticket/{id:guid}", TicketTemplate);
        g.MapGet("/manage/from-incident/{id:guid}", IncidentTemplate);
        g.MapPost("/manage", (KnowledgeInput i, SgaDbContext db, HttpContext h, CancellationToken ct) => Save(null, i, db, h, ct));
        g.MapPut("/manage/{id:guid}", (Guid id, KnowledgeInput i, SgaDbContext db, HttpContext h, CancellationToken ct) => Save(id, i, db, h, ct));
        g.MapPost("/manage/{id:guid}/actions", Action);
    }
    private static async Task<IResult> List(SgaDbContext db, HttpContext h, bool manage, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        var inc = IncidentAccess(h); if (manage && !viewer.Admin && !viewer.Agent && !inc) return Results.Forbid();
        var search = h.Request.Query["search"].ToString().Trim().ToLowerInvariant(); var state = h.Request.Query["state"].ToString(); var kind = h.Request.Query["kind"].ToString();
        if (search.Length > 180 || kind != "" && kind is not ("Article" or "Lesson") || state != "" && (!manage || state is not ("Draft" or "Review" or "Published" or "Archived")))
            return Results.BadRequest(new { message = "Filtros inválidos." });
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead, ct);
        var q = manage ? Managed(db, viewer, inc) : Readable(db, viewer, inc);
        if (search != "") q = q.Where(x => x.Version.Title.ToLower().Contains(search) || x.Version.Keywords.ToLower().Contains(search) || x.Version.Problem.ToLower().Contains(search) || x.Version.Solution.ToLower().Contains(search) || x.Version.Cause.ToLower().Contains(search) || x.Article.Code.ToLower().Contains(search) || x.Version.ActionPlan.ToLower().Contains(search) || x.Version.VerificationPlan.ToLower().Contains(search) || x.Department.ToLower().Contains(search) || x.Category != null && x.Category.ToLower().Contains(search));
        if (kind != "") q = q.Where(x => x.Article.Kind == kind);
        if (state != "") q = q.Where(x => x.Article.State == state);
        var total = await q.CountAsync(ct); var drafts = manage ? await q.CountAsync(x => x.Article.State == "Draft", ct) : 0;
        var review = manage ? await q.CountAsync(x => x.Article.State == "Review", ct) : 0;
        var published = await q.CountAsync(x => x.Article.PublishedVersion.HasValue && x.Article.State != "Archived", ct);
        var lessons = await q.CountAsync(x => x.Article.Kind == "Lesson", ct);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo")).Date);
        var overdue = await q.CountAsync(x => x.Article.Kind == "Lesson" && x.Article.State != "Archived" && x.Version.ActionStatus != "Completed" && x.Version.ActionDueDate < today, ct);
        var pages = Math.Max(1, (int)Math.Ceiling(total / 30.0)); var page = int.TryParse(h.Request.Query["page"], out var n) ? Math.Clamp(n, 1, pages) : 1;
        var items = await q.OrderByDescending(x => x.Article.UpdatedAt ?? x.Article.CreatedAt).ThenBy(x => x.Article.Id).Skip((page - 1) * 30).Take(30)
            .Select(x => new { id = x.Article.Id, x.Article.Code, x.Article.Kind, state = manage ? x.Article.State : "Published", x.Version.Title, x.Version.Number, x.Version.Keywords, x.Version.Audience, x.Department, category = x.Category ?? (x.Article.Kind == "Lesson" ? "Incidentes" : "Sem categoria"), x.Version.PublishedAt, x.Version.ActionStatus, x.Version.ActionDueDate }).ToListAsync(ct);
        var categories = await q.GroupBy(x => x.Category ?? (x.Article.Kind == "Lesson" ? "Incidentes" : "Sem categoria")).Select(x => new { name = x.Key, count = x.Count() }).OrderByDescending(x => x.count).ThenBy(x => x.name).Take(10).ToListAsync(ct);
        await tx.CommitAsync(ct);
        return Results.Ok(new { items, page, pages, total, categories, summary = new { drafts, review, published, lessons, overdue }, canManage = viewer.Admin || viewer.Agent || inc });
    }
    private static async Task<IResult> Detail(Guid id, SgaDbContext db, HttpContext h, bool manage, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead, ct);
        var q = manage ? Managed(db, viewer, IncidentAccess(h)) : Readable(db, viewer, IncidentAccess(h));
        var row = await q.SingleOrDefaultAsync(x => x.Article.Id == id, ct); if (row == null) return Results.NotFound();
        object[] history = [];
        if (manage) history = (await db.KnowledgeVersions.AsNoTracking().Where(x => x.ArticleId == id).OrderByDescending(x => x.Number).Take(50).ToListAsync(ct)).Cast<object>().ToArray();
        var owner = row.Article.Kind == "Lesson" && row.Version.ActionOwnerId.HasValue ? await db.UserAccounts.Where(u => u.Id == row.Version.ActionOwnerId).Select(u => u.FullName).SingleOrDefaultAsync(ct) : null;
        await tx.CommitAsync(ct);
        return Results.Ok(new { id, row.Article.Code, row.Article.Kind, row.Department, category = row.Category ?? (row.Article.Kind == "Lesson" ? "Incidentes" : "Sem categoria"), state = manage ? row.Article.State : "Published", version = row.Version,
            revision = manage ? row.Article.Revision : Guid.Empty, departmentId = manage ? (Guid?)row.Article.DepartmentId : null,
            sourceTicketId = manage ? row.Article.SourceTicketId : null, sourceIncidentId = manage ? row.Article.SourceIncidentId : null,
            history, publishedVersion = row.Article.PublishedVersion, actionOwner = owner, canManage = manage, canApprove = manage && viewer.Admin });
    }
    private static async Task<IResult> Options(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized(); var inc = IncidentAccess(h);
        if (!viewer.Admin && !viewer.Agent && !inc) return Results.Forbid();
        var departments = await db.Departments.Where(d => viewer.Admin || inc || d.Id == viewer.DepartmentId).OrderBy(x => x.Name).Select(x => new { x.Id, x.Name }).ToListAsync(ct);
        var categories = await db.TicketCategories.Where(c => c.Active && (viewer.Admin || !c.DepartmentId.HasValue || c.DepartmentId == viewer.DepartmentId)).OrderBy(x => x.Name).Select(x => new { x.Id, x.Name, x.DepartmentId }).ToListAsync(ct);
        var owners = inc ? await (from u in db.UserAccounts join l in db.Users on u.Id equals l.UserAccountId
            where u.Status == UserStatus.Active && !l.MustChangePassword && (db.LoginModuleAccesses.Any(m => m.LoginId == l.Id && m.Incidents) || db.UserRoles.Any(ur => ur.UserId == l.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "SGA.Admin")))
            orderby u.FullName select new { u.Id, u.FullName }).ToListAsync(ct) : [];
        var incidents = inc ? await db.SecurityIncidents.AsNoTracking().OrderByDescending(x=>x.CreatedAt).Take(500).Select(x=>new{x.Id,x.Code,x.Title}).ToListAsync(ct) : [];
        return Results.Ok(new { departments, categories, owners, incidents, departmentId = viewer.DepartmentId, canArticles = viewer.Admin || viewer.Agent, canLessons = inc });
    }
    private static async Task<IResult> TicketTemplate(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        var t = await db.ServiceTickets.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (t == null || !TicketEndpoints.Operates(t, viewer) || await db.TicketHrMovements.AnyAsync(m=>m.TicketId==id,ct) || await db.TicketAccessPlans.AnyAsync(p=>p.TicketId==id,ct)) return Results.NotFound();
        if (t.State is not ("Resolved" or "Closed")) return Results.BadRequest(new { message = "Resolva o chamado antes de criar o rascunho." });
        return Results.Ok(new { kind = "Article", departmentId = t.DepartmentId, sourceTicketId = id, title = t.Title, problem = t.Description, solution = t.Resolution, t.CategoryId, audience = "Internal" });
    }
    private static async Task<IResult> IncidentTemplate(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!IncidentAccess(h)) return Results.Forbid(); var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        var i = await db.SecurityIncidents.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct); if (i == null) return Results.NotFound();
        return Results.Ok(new { kind = "Lesson", departmentId = viewer.DepartmentId, sourceIncidentId = id, title = ("Lições aprendidas · " + i.Title).Substring(0,Math.Min(180, ("Lições aprendidas · " + i.Title).Length)), problem = i.Description,
            cause = i.RootCause, solution = i.LessonsLearned, actionPlan = i.CorrectiveActions, verificationEvidence = i.ResolutionEvidence,
            privacyStatus = i.PersonalDataInvolved ? "Yes" : "NotAssessed", privacyAssessment = i.NotificationAssessment, actionOwnerId = i.OwnerUserId, audience = "Internal" });
    }
    private static async Task ValidateVersion(SgaDbContext db, KnowledgeArticle a, KnowledgeVersion version, CancellationToken ct)
    {
        if (a.Kind == "Lesson" && version.Audience != "Internal") throw new ArgumentException("Lições de incidentes são restritas à equipe de Incidentes.");
        if (version.CategoryId.HasValue && !await db.TicketCategories.AnyAsync(c => c.Id == version.CategoryId && c.Active && (!c.DepartmentId.HasValue || c.DepartmentId == a.DepartmentId), ct))
            throw new ArgumentException("Selecione categoria ativa compatível com o departamento.");
        if (version.ActionOwnerId.HasValue && !await (from u in db.UserAccounts join l in db.Users on u.Id equals l.UserAccountId
            where u.Id == version.ActionOwnerId && u.Status == UserStatus.Active && !l.MustChangePassword && (db.LoginModuleAccesses.Any(m => m.LoginId == l.Id && m.Incidents) || db.UserRoles.Any(ur => ur.UserId == l.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "SGA.Admin"))) select u.Id).AnyAsync(ct))
            throw new ArgumentException("O responsável pela melhoria deve estar ativo e autorizado em Incidentes.");
    }
    private static KnowledgeVersion Version(KnowledgeArticle a, KnowledgeInput i, string actor) => new(a.Id, a.CurrentVersion,
        i.Title ?? "", i.Problem ?? "", i.Cause ?? "", i.Solution ?? "", i.Keywords ?? "", i.CategoryId, i.Audience ?? "Internal",
        a.Kind == "Lesson" ? i.ActionPlan ?? "" : "", a.Kind == "Lesson" ? i.VerificationPlan ?? "" : "", a.Kind == "Lesson" ? i.PrivacyStatus ?? "NotAssessed" : "NotAssessed",
        a.Kind == "Lesson" ? i.PrivacyAssessment ?? "" : "", a.Kind == "Lesson" ? i.ActionOwnerId : null, a.Kind == "Lesson" ? i.ActionDueDate : null,
        a.Kind == "Lesson" ? i.ActionStatus ?? "Pending" : "Pending", a.Kind == "Lesson" ? i.VerificationEvidence ?? "" : "", actor);
    private static async Task<IResult> Save(Guid? id, KnowledgeInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        var reason = input.Reason?.Trim() ?? ""; if (reason.Length is < 1 or > 1000) return Results.BadRequest(new { message = "Justifique em até 1000 caracteres." });
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            KnowledgeArticle a;
            if (id.HasValue)
            {
                a = await db.KnowledgeArticles.FromSqlInterpolated($"SELECT * FROM sga.knowledge_articles WHERE \"Id\"={id.Value} FOR UPDATE").SingleOrDefaultAsync(ct) ?? throw new ArgumentException("Registro indisponível.");
                if (!Manages(a, viewer, IncidentAccess(h))) return Results.NotFound();
                if (a.Revision != input.Revision) return Results.Conflict(new { message = "Registro alterado. Atualize antes de salvar." });
                if (input.DepartmentId != a.DepartmentId || input.Kind != a.Kind || input.SourceTicketId != a.SourceTicketId || input.SourceIncidentId != a.SourceIncidentId) return Results.BadRequest(new { message = "Tipo, origem e departamento não podem ser trocados." });
                a.Edit(Actor(h));
            }
            else
            {
                a = new(input.Kind ?? "", input.DepartmentId, input.SourceTicketId, input.SourceIncidentId, Actor(h));
                if (!Manages(a, viewer, IncidentAccess(h))) return Results.Forbid();
                if (!await db.Departments.AnyAsync(d => d.Id == a.DepartmentId, ct)) throw new ArgumentException("Departamento inválido.");
                if (a.SourceTicketId.HasValue)
                {
                    var t = await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={a.SourceTicketId.Value} FOR SHARE").AsNoTracking().SingleOrDefaultAsync(ct);
                    if (t == null || !TicketEndpoints.Operates(t, viewer) || t.DepartmentId != a.DepartmentId || t.State is not ("Resolved" or "Closed") || await db.TicketHrMovements.AnyAsync(m=>m.TicketId==t.Id,ct) || await db.TicketAccessPlans.AnyAsync(p=>p.TicketId==t.Id,ct)) throw new ArgumentException("Chamado de origem indisponível ou ainda não resolvido.");
                }
                if (a.SourceIncidentId.HasValue && !await db.SecurityIncidents.AnyAsync(i => i.Id == a.SourceIncidentId, ct)) throw new ArgumentException("Incidente de origem indisponível.");
                if (a.SourceTicketId.HasValue || a.SourceIncidentId.HasValue)
                {
                    var previous = await db.KnowledgeArticles.AsNoTracking().SingleOrDefaultAsync(x => a.SourceTicketId.HasValue ? x.SourceTicketId == a.SourceTicketId : x.SourceIncidentId == a.SourceIncidentId, ct);
                    if (previous != null) return Manages(previous, viewer, IncidentAccess(h)) ? Results.Ok(new { previous.Id, message = "A origem já possui um registro; abrindo o conteúdo existente." }) : Results.Conflict(new { message = "A origem já possui registro sob gestão de outra equipe." });
                }
                db.KnowledgeArticles.Add(a);
            }
            var version = Version(a, input, Actor(h)); await ValidateVersion(db, a, version, ct); db.KnowledgeVersions.Add(version);
            Audit(db, h, a, id.HasValue ? "EDIT" : "CREATE", reason);
            await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Results.Ok(new { a.Id, message = "Rascunho salvo. Revise o conteúdo antes de enviar para aprovação." });
        }
        catch (ArgumentException e) { return Results.BadRequest(new { message = e.Message }); }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: "23505" }) { return Results.Conflict(new { message = "A origem já possui um registro na base. Pesquise o registro existente; não foi criado outro." }); }
    }
    private static async Task<IResult> Action(Guid id, KnowledgeAction input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized(); var reason = input.Reason?.Trim() ?? "";
        if (reason.Length is < 1 or > 1000) return Results.BadRequest(new { message = "Justifique em até 1000 caracteres." });
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var a = await db.KnowledgeArticles.FromSqlInterpolated($"SELECT * FROM sga.knowledge_articles WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (a == null || !Manages(a, viewer, IncidentAccess(h))) return Results.NotFound();
        if (a.Revision != input.Revision) return Results.Conflict(new { message = "Registro alterado. Atualize os detalhes." });
        if (input.Action is "publish" or "archive" or "restore" && !viewer.Admin) return Results.Forbid();
        var version = await db.KnowledgeVersions.SingleAsync(v => v.ArticleId == id && v.Number == a.CurrentVersion, ct);
        try
        {
            if (input.Action is "submit" or "publish") { version.ValidateReview(a.Kind); await ValidateVersion(db, a, version, ct); }
            if (input.Action == "publish" && !input.PrivacyReviewed) throw new ArgumentException("Confirme a revisão de privacidade e do público autorizado antes da publicação.");
            if (input.Action == "publish" && a.Kind == "Lesson" && !await db.SecurityIncidents.AnyAsync(i => i.Id == a.SourceIncidentId && (i.State == "Resolved" || i.State == "Closed"), ct))
                throw new ArgumentException("Resolva o incidente antes de publicar a lição aprendida.");
            a.Move(input.Action ?? "", viewer.Admin, Actor(h)); if (input.Action == "publish") version.Publish(Actor(h));
            if (input.Action == "restore")
            {
                a.Edit(Actor(h));
                db.KnowledgeVersions.Add(new KnowledgeVersion(a.Id, a.CurrentVersion, version.Title, version.Problem, version.Cause, version.Solution, version.Keywords,
                    version.CategoryId, version.Audience, version.ActionPlan, version.VerificationPlan, version.PrivacyStatus, version.PrivacyAssessment,
                    version.ActionOwnerId, version.ActionDueDate, version.ActionStatus, version.VerificationEvidence, Actor(h)));
            }
            Audit(db, h, a, (input.Action ?? "").ToUpperInvariant(), reason + (input.Action == "publish" ? " · revisão de privacidade e público confirmada" : ""));
            await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Results.Ok(new { message = "Fluxo atualizado." });
        }
        catch (ArgumentException e) { return Results.BadRequest(new { message = e.Message }); }
    }
    public static async Task<object[]> TicketLinks(SgaDbContext db, ServiceTicket ticket, TicketViewer viewer, bool incidents, CancellationToken ct)
    {
        if (!TicketEndpoints.Operates(ticket, viewer)) return [];
        return (await (from l in db.TicketKnowledgeLinks.AsNoTracking() join used in db.KnowledgeVersions on l.VersionId equals used.Id
            join row in Readable(db, viewer, incidents) on used.ArticleId equals row.Article.Id
            where l.TicketId == ticket.Id && row.Article.Kind == "Article"
            orderby l.CreatedAt descending select new { articleId = row.Article.Id, row.Article.Code, row.Version.Title, usedVersion = used.Number, publishedVersion = row.Version.Number })
            .Take(100).ToListAsync(ct)).Cast<object>().ToArray();
    }
    public static async Task<IResult> Link(Guid id, KnowledgeLinkInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var viewer = await TicketEndpoints.Viewer(db, h, ct); if (viewer == null) return Results.Unauthorized();
        var reason = input.Reason?.Trim() ?? ""; if (reason.Length is < 1 or > 1000) return Results.BadRequest(new { message = "Justifique o vínculo em até 1000 caracteres." });
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var ticket = await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (ticket == null || !TicketEndpoints.Operates(ticket, viewer)) return Results.NotFound();
        if (ticket.Revision != input.Revision) return Results.Conflict(new { message = "Chamado alterado. Atualize antes de vincular." });
        if (ticket.State == "Closed") return Results.BadRequest(new { message = "Reabra o chamado antes de registrar um novo vínculo." });
        // Keep the approved publication stable until the link transaction commits.
        var article = await db.KnowledgeArticles.FromSqlInterpolated($"SELECT * FROM sga.knowledge_articles WHERE \"Id\"={input.ArticleId} FOR SHARE").AsNoTracking().SingleOrDefaultAsync(ct);
        var row = await Readable(db, viewer, IncidentAccess(h)).SingleOrDefaultAsync(x => x.Article.Id == input.ArticleId && x.Article.Kind == "Article", ct);
        if (article == null || row == null) return Results.NotFound();
        if (await db.TicketKnowledgeLinks.AnyAsync(x => x.TicketId == id && x.VersionId == row.Version.Id, ct)) return Results.Ok(new { message = "Esta versão já está vinculada." });
        db.TicketKnowledgeLinks.Add(new TicketKnowledgeLink(id, row.Version.Id, Actor(h)));
        ticket.Change(Actor(h));
        db.TicketEntries.Add(new TicketEntry(id, "KNOWLEDGE", "Artigo vinculado: " + article.Code + " · versão " + row.Version.Number + ". " + reason, true, Actor(h)));
        Audit(db, h, article, "LINK_TICKET", "Vínculo com " + ticket.Code + ": " + reason);
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Results.Ok(new { message = "Referência registrada no histórico interno do chamado." });
    }
}
