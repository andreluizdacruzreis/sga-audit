using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

/// <summary>
/// Read-only, authorized export of the existing GMUD records.
/// Map with app.MapChangeDossiers() after app.MapChanges().
/// </summary>
public static class ChangeDossierEndpoints
{
    public static void MapChangeDossiers(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/changes")
            .RequireAuthorization("ChangeModule");
        group.MapGet("/{id:guid}/dossier", Download);
        group.MapGet("/{id:guid}/dossier/emissions", Emissions);
    }


    // Consulta apenas metadados. O arquivo PDF nunca e armazenado.
    private static async Task<IResult> Emissions(
        Guid id, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (!ModuleAccessEndpoints.Has(http, "Changes"))
            return Results.Forbid();

        var viewer = await TicketEndpoints.Viewer(db, http, ct);
        if (viewer is null)
            return Results.Unauthorized();

        http.Response.Headers.CacheControl = "no-store";
        http.Response.Headers["X-Content-Type-Options"] = "nosniff";

        if (!await ChangeEndpoints.Scope(db, viewer)
                .AsNoTracking().AnyAsync(x => x.Id == id, ct))
            return Results.NotFound();

        // Inclui os eventos emitidos antes desta atualizacao.
        var events = await db.AuditEvents.AsNoTracking()
            .Where(e => e.EntityType == "ChangeRequest"
                && e.EntityId == id.ToString()
                && e.Action == "CHANGE_DOSSIER_DOWNLOAD")
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.Id)
            .Take(101)
            .Select(e => new
            {
                e.Id, e.Actor, e.CreatedAt, e.Description, e.AfterJson
            })
            .ToListAsync(ct);

        var items = events.Take(100).Select(e =>
        {
            string? hash = null;
            int? planVersion = null;
            string? state = null;
            string? code = null;

            // Novo formato: metadados estruturados na propria auditoria.
            if (!string.IsNullOrWhiteSpace(e.AfterJson))
            {
                try
                {
                    using var doc = JsonDocument.Parse(e.AfterJson);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("sha256", out var h) &&
                        h.ValueKind == JsonValueKind.String)
                        hash = h.GetString();
                    if (root.TryGetProperty("planVersion", out var p) &&
                        p.TryGetInt32(out var version))
                        planVersion = version;
                    if (root.TryGetProperty("state", out var s) &&
                        s.ValueKind == JsonValueKind.String)
                        state = s.GetString();
                    if (root.TryGetProperty("code", out var c) &&
                        c.ValueKind == JsonValueKind.String)
                        code = c.GetString();
                }
                catch (JsonException)
                {
                    // Eventos antigos ou outros formatos permanecem consultaveis.
                }
            }

            // Compatibilidade com emissões anteriores, sem AfterJson.
            const string marker = "SHA-256: ";
            if (hash is null && e.Description is not null)
            {
                var start = e.Description.IndexOf(marker, StringComparison.Ordinal);
                if (start >= 0)
                {
                    var candidate = e.Description[(start + marker.Length)..].Trim();
                    if (candidate.Length >= 64)
                    {
                        candidate = candidate[..64];
                        if (candidate.All(Uri.IsHexDigit))
                            hash = candidate.ToUpperInvariant();
                    }
                }
            }

            return new
            {
                id = e.Id,
                issuedAt = e.CreatedAt,
                issuedBy = e.Actor,
                sha256 = hash,
                planVersion,
                state,
                code,
                pdfStored = false
            };
        }).ToArray();

        return Results.Ok(new
        {
            items,
            truncated = events.Count > 100,
            notice = "Os PDFs nao sao armazenados. Uma nova emissao pode produzir conteudo e hash diferentes."
        });
    }

    private static async Task<IResult> Download(
        Guid id, SgaDbContext db, HttpContext http, CancellationToken ct)
    {
        if (!ModuleAccessEndpoints.Has(http, "Changes"))
            return Results.Forbid();

        var viewer = await TicketEndpoints.Viewer(db, http, ct);
        if (viewer is null)
            return Results.Unauthorized();

        http.Response.Headers.CacheControl = "no-store";
        http.Response.Headers["X-Content-Type-Options"] = "nosniff";

        ChangeDossierSnapshot snapshot;
        await using (var transaction = await db.Database.BeginTransactionAsync(
                         IsolationLevel.RepeatableRead, ct))
        {
            // Scope is the same department/admin visibility rule used by GMUD Detail.
            var change = await ChangeEndpoints.Scope(db, viewer)
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == id, ct);
            if (change is null)
                return Results.NotFound();

            var assetName = await db.Assets.AsNoTracking()
                .Where(a => a.Id == change.AssetId)
                .Select(a => a.Name)
                .SingleOrDefaultAsync(ct) ?? "Ativo não encontrado";

            var departmentName = await db.Departments.AsNoTracking()
                .Where(d => d.Id == change.DepartmentId)
                .Select(d => d.Name)
                .SingleOrDefaultAsync(ct) ?? "Departamento não encontrado";

            var ids = new[] { change.RequesterUserId, change.OwnerUserId,
                change.ApproverUserId, change.ValidatorUserId }.Distinct().ToArray();
            var people = await db.UserAccounts.AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToListAsync(ct);
            string Person(Guid userId) => people.FirstOrDefault(u => u.Id == userId)?.FullName
                ?? "Usuário não encontrado";

            // Never silently export a truncated audit trail.
            const int maxEvents = 2000;
            var records = await db.ChangeEntries.AsNoTracking()
                .Where(e => e.ChangeId == id)
                .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id)
                .Take(maxEvents + 1)
                .Select(e => new { e.CreatedAt, e.Kind, e.CreatedBy,
                    e.Description, e.EvidenceUrl })
                .ToListAsync(ct);
            if (records.Count > maxEvents)
                return Results.Conflict(new
                {
                    message = "O histórico ultrapassou o limite de exportação de 2.000 eventos. Solicite exportação paginada."
                });

            snapshot = new ChangeDossierSnapshot(
                change.Id, change.Code, change.Title, change.State,
                change.Category, change.Type, change.Environment,
                assetName, departmentName,
                Person(change.RequesterUserId), Person(change.OwnerUserId),
                Person(change.ApproverUserId), Person(change.ValidatorUserId),
                change.PlanVersion, change.Risk, change.Impact, change.Likelihood,
                change.Description, change.BusinessReason, change.AffectedScope,
                change.RiskAssessment, change.BackupRequired, change.BackupPlan,
                change.ExecutionPlan, change.ValidationPlan, change.RollbackPlan,
                change.CommunicationPlan, change.EmergencyReason,
                change.WindowStart, change.WindowEnd, change.SubmittedAt,
                change.ApprovedAt, change.RiskApprovedAt, change.StartedAt,
                change.FinishedAt, change.ClosedAt, change.Outcome,
                change.BackupEvidence, change.CompletionEvidence,
                change.ValidationEvidence, DateTimeOffset.UtcNow,
                http.User.Identity?.Name ?? "Usuário autenticado",
                records.Select(e => new ChangeDossierHistoryItem(
                    e.CreatedAt, e.Kind, e.CreatedBy, e.Description, e.EvidenceUrl))
                    .ToArray());

            await transaction.CommitAsync(ct);
        }

        // Never log PDF bytes, confidential fields or access tokens.
        var pdf = ChangeDossierPdf.Create(snapshot);
        var hash = Convert.ToHexString(SHA256.HashData(pdf));

        // AuditEvent already exists in SGA; no new schema is required here.
        var metadata = JsonSerializer.Serialize(new
        {
            code = snapshot.Code,
            planVersion = snapshot.PlanVersion,
            state = snapshot.State,
            sha256 = hash
        });
        db.AuditEvents.Add(new AuditEvent(
            http.User.Identity?.Name ?? "unknown",
            "CHANGE_DOSSIER_DOWNLOAD",
            "ChangeRequest", id.ToString(), null, metadata,
            description: $"Emissão do dossiê {snapshot.Code}; SHA-256: {hash}",
            ipAddress: http.Connection.RemoteIpAddress?.ToString(),
            correlationId: http.TraceIdentifier));
        await db.SaveChangesAsync(ct);

        http.Response.Headers["X-SGA-Document-SHA256"] = hash;
        http.Response.Headers["X-Frame-Options"] = "DENY";
        var filename = $"SGA_Dossie_{snapshot.Code}_v{snapshot.PlanVersion}.pdf";
        return Results.File(pdf, "application/pdf", filename);
    }
}
