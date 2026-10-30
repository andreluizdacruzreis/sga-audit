using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record RestoreCreateInput(string SystemName, string CustomerName, string DatabaseName,
    string Engine, string Criticality, string SourceServer, string TargetEnvironment, string TargetServer,
    string BackupReference, DateTimeOffset BackupTakenAt, DateTimeOffset StartedAt,
    int? RpoTargetMinutes, int? RtoTargetMinutes, string Executor, string TicketReference,
    Guid? RetestOfId, string Notes, Guid? BackupTargetId = null);
public sealed record RestoreFinishInput(Guid Revision, DateTimeOffset FinishedAt,
    string AccessCheck, string SchemaCheck, string DataCheck, string ApplicationCheck,
    string Result, string Validator, string EvidenceReference, string FailureDescription,
    string CorrectiveAction, string CorrectionOwner, DateTimeOffset? CorrectionDueAt,
    string Notes);

public sealed record RestoreLinkInput(Guid Revision, Guid BackupTargetId, string Reason);

public static class BackupRestoreTestEndpoints
{
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static string Clean(string? s) => s?.Trim() ?? "";
    private static bool Text(string? s, int n) => !string.IsNullOrWhiteSpace(s) && s.Trim().Length <= n;
    private static bool Check(string? s) => new[] { "Passed", "Failed", "NotApplicable" }.Contains(s);
    private static IResult Bad(string message) => Results.BadRequest(new { message });
    public static void MapRestoreTestEndpoints(this RouteGroupBuilder g)
    {
        var r = g.MapGroup("/restore-tests").RequireAuthorization("SgaAdmin");
        r.MapGet("", List);
        r.MapGet("/{id:guid}", Get);
        r.MapPost("", Create);
        r.MapPost("/{id:guid}/finish", Finish);
        r.MapGet("/coverage", Coverage);
        r.MapPost("/{id:guid}/link-target", LinkHistorical);
        r.MapGet("/{id:guid}/timeline", Timeline);
    }
    private static Task<bool> Exists(SgaDbContext db, Guid id, CancellationToken ct) =>
        db.Set<BackupRestoreAuditTest>().AnyAsync(x => x.Id == id, ct);
    private static void Audit(SgaDbContext db, HttpContext h, string action, BackupRestoreAuditTest x, object detail) =>
        db.AuditEvents.Add(new AuditEvent(Actor(h), action, "BackupRestoreAuditTest", x.Id.ToString(), null,
            JsonSerializer.Serialize(detail), description: action,
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
    private static async Task<IResult> List(SgaDbContext db, int? page, CancellationToken ct)
    {
        int p = Math.Clamp(page ?? 1, 1, 100000);
        var q = db.Set<BackupRestoreAuditTest>().AsNoTracking();
        var count = await q.CountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((p - 1) * 30).Take(30).ToListAsync(ct);
        return Results.Ok(new { page = p, total = count, items });
    }
    // Cobertura somente para vínculos explícitos. Não inferir igualdade por nomes livres.
    // Sem rotina ativa, não há prazo aprovado: status "NoPolicy", nunca "Em dia".
    private static async Task<IResult> Coverage(SgaDbContext db, CancellationToken ct)
    {
        var targets = await db.BackupTargets.AsNoTracking()
            .Where(x => x.Active && x.Kind == "Database")
            .OrderBy(x => x.Product).ThenBy(x => x.Customer).ThenBy(x => x.Name)
            .Select(x => new { x.Id, x.Code, x.Name, x.Product, x.Customer, x.Criticality, x.Environment })
            .ToListAsync(ct);
        var ids = targets.Select(x => x.Id).ToArray();
        var routines = await db.BackupRoutines.AsNoTracking()
            .Where(x => x.Active && ids.Contains(x.TargetId))
            .Select(x => new { x.TargetId, x.RestoreIntervalDays })
            .ToListAsync(ct);
        var tests = await db.Set<BackupRestoreAuditTest>().AsNoTracking()
            .Where(x => x.BackupTargetId.HasValue && ids.Contains(x.BackupTargetId.Value))
            .Select(x => new { x.BackupTargetId, x.Id, x.Result, x.FinishedAt, x.CreatedAt })
            .ToListAsync(ct);
        var now = DateTimeOffset.UtcNow;
        var items = targets.Select(t => {
            var rt = routines.Where(x => x.TargetId == t.Id).Select(x => x.RestoreIntervalDays).Where(x => x > 0).DefaultIfEmpty(0).Min();
            var tt = tests.Where(x => x.BackupTargetId == t.Id).ToList();
            var latestPassed = tt.Where(x => x.Result == "Passed" || x.Result == "PassedWithRemarks")
                .OrderByDescending(x => x.FinishedAt).FirstOrDefault();
            var latestFinished = tt.Where(x => x.FinishedAt.HasValue).OrderByDescending(x => x.FinishedAt).FirstOrDefault();
            var dueAt = latestPassed?.FinishedAt?.AddDays(rt > 0 ? rt : 0);
            bool neverApproved = latestPassed == null;
            bool recentFailure = latestFinished != null && (latestFinished.Result == "Failed" || latestFinished.Result == "Inconclusive")
                && (latestPassed == null || latestFinished.FinishedAt > latestPassed.FinishedAt);
            string state;
            if (rt == 0) state = "NoPolicy";
            else if (latestPassed == null) state = "NeverTested";
            else if (latestFinished != null && (latestFinished.Result == "Failed" || latestFinished.Result == "Inconclusive")
                && latestFinished.FinishedAt > latestPassed.FinishedAt) state = "Failed";
            else state = dueAt <= now ? "Overdue" : "Covered";
            return new { t.Id,t.Code,t.Name,t.Product,t.Customer,t.Criticality,t.Environment,
                neverApproved, recentFailure, noPolicy = rt == 0, restoreIntervalDays = rt, state, lastApprovedAt = latestPassed?.FinishedAt,
                nextDueAt = rt > 0 ? dueAt : null, lastResult = latestFinished?.Result,
                testCount = tt.Count, hasFailure = tt.Any(x => x.Result == "Failed" || x.Result == "Inconclusive") };
        }).ToArray();
        return Results.Ok(new { asOf = now, total = items.Length,
            covered = items.Count(x => x.state == "Covered"),
            neverTested = items.Count(x => x.neverApproved),
            overdue = items.Count(x => x.state == "Overdue"),
            noPolicy = items.Count(x => x.state == "NoPolicy"),
            failed = items.Count(x => x.recentFailure),
            unlinkedTests = await db.Set<BackupRestoreAuditTest>().CountAsync(x => !x.BackupTargetId.HasValue,ct),
            items });
    }
    // Associação de testes legados: apenas registros sem vínculo, com justificativa e revisão otimista.
    // Não altera resultado, evidências, responsável ou datas do teste original.
    private static async Task<IResult> LinkHistorical(Guid id, RestoreLinkInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!Text(i.Reason, 1000) || i.BackupTargetId == Guid.Empty)
            return Bad("Informe recurso protegido e justificativa da associação.");
        var x = await db.Set<BackupRestoreAuditTest>().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (x == null) return Results.NotFound();
        if (x.Revision != i.Revision) return Results.Conflict(new { message = "Registro alterado por outro usuário. Atualize a tela." });
        if (x.BackupTargetId.HasValue) return Results.Conflict(new { message = "O teste já possui vínculo. Nenhuma associação foi modificada." });
        var target = await db.BackupTargets.AsNoTracking().SingleOrDefaultAsync(t => t.Id == i.BackupTargetId && t.Active && t.Kind == "Database", ct);
        if (target == null) return Bad("Recurso protegido não encontrado, inativo ou não corresponde a banco de dados.");
        x.BackupTargetId = target.Id;
        x.Change(Actor(h));
        Audit(db, h, "LINK_RESTORE_TEST_TARGET", x, new { targetId = target.Id, targetCode = target.Code, reason = Clean(i.Reason) });
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message = "Alteração simultânea detectada. Recarregue a tela." }); }
        return Results.Ok(new { x.Id, x.BackupTargetId, x.Revision, message = "Associação registrada com justificativa de auditoria." });
    }
    // Eventos de auditoria persistidos pelo SGA, limitados a um teste e ordenados cronologicamente.
    private static async Task<IResult> Timeline(Guid id, SgaDbContext db, CancellationToken ct)
    {
        if (!await Exists(db, id, ct)) return Results.NotFound();
        var rows = await db.AuditEvents.AsNoTracking()
            .Where(a => a.EntityType == "BackupRestoreAuditTest" && a.EntityId == id.ToString())
            .OrderBy(a => a.CreatedAt)
            .Select(a => new { a.Id, a.CreatedAt, a.Actor, a.Action, a.Description, a.AfterJson, a.CorrelationId })
            .ToListAsync(ct);
        return Results.Ok(new { id, items = rows });
    }
    private static async Task<IResult> Get(Guid id, SgaDbContext db, CancellationToken ct)
    {
        var x = await db.Set<BackupRestoreAuditTest>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        return x == null ? Results.NotFound() : Results.Ok(x);
    }
    private static async Task<IResult> Create(RestoreCreateInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!Text(i.SystemName, 180) || !Text(i.CustomerName, 180) || !Text(i.DatabaseName, 180)
            || !Text(i.Engine, 50) || !new[] {"Critical","High","Medium","Low"}.Contains(i.Criticality)
            || !Text(i.SourceServer, 253) || !Text(i.TargetEnvironment, 50)
            || !Text(i.TargetServer, 253) || !Text(i.BackupReference, 1000)
            || !Text(i.Executor, 254) || !Text(i.TicketReference, 250)
            || Clean(i.Notes).Length > 2000 || i.StartedAt > DateTimeOffset.UtcNow.AddMinutes(10)
            || i.BackupTakenAt > i.StartedAt || i.StartedAt == default
            || i.RpoTargetMinutes is < 0 or > 1000000 || i.RtoTargetMinutes is < 0 or > 1000000)
            return Bad("Preencha banco, origem, destino, backup de referência, executor, datas e chamado com valores válidos.");
        if (i.BackupTargetId.HasValue && !await db.BackupTargets.AnyAsync(x => x.Id == i.BackupTargetId.Value && x.Active && x.Kind == "Database", ct))
            return Bad("Recurso protegido não encontrado, inativo ou não é banco de dados.");
        if (i.RetestOfId.HasValue && !await Exists(db, i.RetestOfId.Value, ct))
            return Bad("Teste anterior não encontrado.");
        var x = new BackupRestoreAuditTest(Actor(h)) {
            BackupTargetId=i.BackupTargetId, SystemName=Clean(i.SystemName), CustomerName=Clean(i.CustomerName), DatabaseName=Clean(i.DatabaseName),
            Engine=Clean(i.Engine), Criticality=i.Criticality, SourceServer=Clean(i.SourceServer),
            TargetEnvironment=Clean(i.TargetEnvironment), TargetServer=Clean(i.TargetServer),
            BackupReference=Clean(i.BackupReference), BackupTakenAt=i.BackupTakenAt, StartedAt=i.StartedAt,
            RpoTargetMinutes=i.RpoTargetMinutes, RtoTargetMinutes=i.RtoTargetMinutes,
            Executor=Clean(i.Executor), TicketReference=Clean(i.TicketReference),
            RetestOfId=i.RetestOfId, Notes=Clean(i.Notes), Result="Running"
        };
        db.Set<BackupRestoreAuditTest>().Add(x);
        Audit(db, h, "CREATE_RESTORE_TEST", x, new { x.BackupTargetId, x.SystemName, x.DatabaseName, x.BackupReference, x.RetestOfId });
        await db.SaveChangesAsync(ct);
        return Results.Created($"/api/v1/backups/databases/restore-tests/{x.Id}", new {x.Id, x.Revision});
    }
    private static async Task<IResult> Finish(Guid id, RestoreFinishInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var x = await db.Set<BackupRestoreAuditTest>().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (x == null) return Results.NotFound();
        if (x.Revision != i.Revision) return Results.Conflict(new { message="Registro alterado por outro usuário." });
        if (x.Result != "Running") return Results.Conflict(new { message="Teste já encerrado. Abra um novo teste para retestar." });
        if (!Check(i.AccessCheck) || !Check(i.SchemaCheck) || !Check(i.DataCheck) || !Check(i.ApplicationCheck)
            || !new[] {"Passed","PassedWithRemarks","Failed","Inconclusive"}.Contains(i.Result)
            || !Text(i.Validator,254) || !Text(i.EvidenceReference,1000)
            || Clean(i.FailureDescription).Length > 2000 || Clean(i.CorrectiveAction).Length > 2000
            || Clean(i.CorrectionOwner).Length > 254 || Clean(i.Notes).Length > 2000
            || i.FinishedAt < x.StartedAt || i.FinishedAt > DateTimeOffset.UtcNow.AddMinutes(10))
            return Bad("Verifique resultado, checklist, responsável, evidências e data de conclusão.");
        bool failedCheck = new[]{i.AccessCheck,i.SchemaCheck,i.DataCheck,i.ApplicationCheck}.Contains("Failed");
        if ((i.Result is "Passed" or "PassedWithRemarks") && failedCheck)
            return Bad("Teste com verificação reprovada não pode ser aprovado.");
        if (i.Result == "Passed" && (new[]{i.AccessCheck,i.SchemaCheck,i.DataCheck,i.ApplicationCheck}.Contains("NotApplicable")))
            return Bad("Use aprovado com ressalvas e justifique os itens não aplicáveis.");
        if (i.Result is "Failed" or "Inconclusive") {
            if (!Text(i.FailureDescription,2000) || !Text(i.CorrectiveAction,2000)
                || !Text(i.CorrectionOwner,254) || i.CorrectionDueAt == null)
                return Bad("Falhas e testes inconclusivos exigem descrição, ação corretiva, responsável e prazo.");
        }
        if (i.Result == "PassedWithRemarks" && !Text(i.Notes,2000))
            return Bad("Aprovação com ressalvas exige justificativa em observações.");
        if (i.Result == "Passed" && new[]{i.AccessCheck,i.SchemaCheck,i.DataCheck,i.ApplicationCheck}.Contains("Failed"))
            return Bad("Checklist inconsistente.");
        x.AccessCheck=i.AccessCheck; x.SchemaCheck=i.SchemaCheck; x.DataCheck=i.DataCheck;
        x.ApplicationCheck=i.ApplicationCheck; x.Result=i.Result; x.FinishedAt=i.FinishedAt;
        x.ActualRecoveryMinutes=(int)Math.Ceiling((i.FinishedAt-x.StartedAt).TotalMinutes);
        x.Validator=Clean(i.Validator);x.EvidenceReference=Clean(i.EvidenceReference);
        x.FailureDescription=Clean(i.FailureDescription);x.CorrectiveAction=Clean(i.CorrectiveAction);
        x.CorrectionOwner=Clean(i.CorrectionOwner);x.CorrectionDueAt=i.CorrectionDueAt;
        x.Notes=Clean(i.Notes);x.Change(Actor(h));
        Audit(db,h,"FINISH_RESTORE_TEST",x,new {x.Result,x.ActualRecoveryMinutes,x.AccessCheck,x.SchemaCheck,x.DataCheck,x.ApplicationCheck,x.FailureDescription,x.CorrectiveAction});
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new { message="Registro foi alterado simultaneamente." }); }
        return Results.Ok(new {x.Id,x.Result,x.Revision,message="Teste encerrado e auditado."});
    }
}
