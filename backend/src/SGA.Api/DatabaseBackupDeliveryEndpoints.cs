using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record BackupDeliveryRequestInput(Guid? SourceId, string SystemName, string ServerName, string DatabaseName, string Environment, string Purpose, string TicketReference,
    string RecipientType, string RecipientName, string RecipientContact, string DataClassification, string Safeguards);
public sealed record BackupDeliveryActionInput(Guid Revision, string Action, string Reason,
    string? Channel, string? Reference, DateTimeOffset? ExpiresAt, Guid? JobId);

public static class DatabaseBackupDeliveryEndpoints
{
    private static Guid UserId(HttpContext h) => Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static bool Admin(HttpContext h) => h.User.IsInRole("SGA.Admin");
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? UserId(h).ToString();
    private static string Clean(string? value) => value?.Trim() ?? "";
    private static bool Text(string? value, int max) => !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= max;
    private static IResult Invalid(string message) => Results.BadRequest(new { message });
    private static void Audit(SgaDbContext db, HttpContext h, string action, DatabaseBackupDelivery delivery, object detail) =>
        db.AuditEvents.Add(new AuditEvent(Actor(h), action, "DatabaseBackupDelivery", delivery.Id.ToString(), null,
            JsonSerializer.Serialize(detail), description: action, ipAddress: h.Connection.RemoteIpAddress?.ToString(),
            correlationId: h.TraceIdentifier));

    // Called inside the existing /api/v1/backups/databases group.
    public static void MapDeliveryEndpoints(this RouteGroupBuilder g)
    {
        g.MapGet("/deliveries", List);
        g.MapPost("/deliveries", Create);
        g.MapPost("/deliveries/{id:guid}/actions", Action);
    }

    private static async Task<IResult> List(SgaDbContext db, HttpContext h, int? page, CancellationToken ct)
    {
        if (UserId(h) == Guid.Empty) return Results.Unauthorized();
        var id = UserId(h); var admin = Admin(h);
        // Delivery metadata contains recipient identity and justification; do not expose
        // other requesters records merely because someone can download that database.
        var q = db.DatabaseBackupDeliveries.AsNoTracking()
            .Where(x => admin || x.RequesterUserId == id);
        var n = Math.Clamp(page ?? 1, 1, 100000);
        var total = await q.CountAsync(ct);
        var rows = await q.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Skip((n - 1) * 30).Take(30).Select(x => new {
                x.Id, x.SourceId, x.SourceName, x.SystemName, x.ServerName, x.DatabaseName, x.Environment, x.Purpose, x.TicketReference,
                x.RecipientType, x.RecipientName, x.RecipientContact, x.DataClassification,
                x.Safeguards, x.State, x.RequesterUserId, x.CreatedBy, x.CreatedAt,
                x.ApprovedBy, x.ApprovedAt, x.ApprovalReason, x.DeliveryChannel,
                x.DeliveryReference, x.DeliveredBy, x.DeliveredAt, x.AccessExpiresAt,
                x.AcknowledgementEvidence, x.AcknowledgedAt, x.RevocationEvidence,
                x.RevokedAt, x.JobId, x.Revision
            }).ToListAsync(ct);
        return Results.Ok(new { page = n, total, isAdmin = admin, items = rows });
    }

    private static async Task<IResult> Create(BackupDeliveryRequestInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var uid = UserId(h);
        if (uid == Guid.Empty) return Results.Unauthorized();
        if (!Text(i.Purpose, 2000) || !Text(i.TicketReference, 250) || !Text(i.RecipientName, 180)
            || !Text(i.RecipientContact, 254) || !Text(i.Safeguards, 2000)
            || !new[] { "Development", "QA", "Customer", "Other" }.Contains(i.RecipientType)
            || !new[] { "Internal", "Confidential", "Restricted" }.Contains(i.DataClassification))
            return Invalid("Informe finalidade, chamado, destinatário, contato, classificação e medidas de proteção.");
        // Solicitações administrativas independem de conexão ao banco de origem.
        // SourceId permanece opcional para manter compatibilidade com cadastros técnicos anteriores.
        if (!Text(i.SystemName, 180) || !Text(i.ServerName, 253) || !Text(i.DatabaseName, 180)
            || !new[] { "Production", "Homologation", "Development" }.Contains(i.Environment))
            return Invalid("Informe sistema/cliente, servidor de origem, nome do banco e ambiente.");
        DatabaseBackupSource? source = null;
        if (i.SourceId.HasValue)
        {
            source = await db.DatabaseBackupSources.AsNoTracking().SingleOrDefaultAsync(x => x.Id == i.SourceId.Value && x.Active, ct);
            if (source is null || !await DatabaseBackupEndpoints.Allowed(db, i.SourceId.Value, uid, Admin(h), false, ct))
                return Results.NotFound();
        }
        var item = new DatabaseBackupDelivery(Actor(h)) {
            SourceId = source?.Id, SourceName = (Clean(i.SystemName) + " / " + Clean(i.DatabaseName))[..Math.Min(180, (Clean(i.SystemName) + " / " + Clean(i.DatabaseName)).Length)],
            SystemName = Clean(i.SystemName), ServerName = Clean(i.ServerName),
            DatabaseName = Clean(i.DatabaseName), Environment = i.Environment,
            RequesterUserId = uid, Purpose = Clean(i.Purpose), TicketReference = Clean(i.TicketReference),
            RecipientType = i.RecipientType, RecipientName = Clean(i.RecipientName),
            RecipientContact = Clean(i.RecipientContact), DataClassification = i.DataClassification,
            Safeguards = Clean(i.Safeguards)
        };
        db.DatabaseBackupDeliveries.Add(item);
        Audit(db, h, "CREATE_BACKUP_DELIVERY_REQUEST", item, new { item.SourceId, item.Purpose, item.RecipientType, item.RecipientName, item.DataClassification });
        await db.SaveChangesAsync(ct);
        return Results.Ok(new { item.Id, item.Revision, message = "Solicitação registrada para análise; nenhum backup foi gerado." });
    }

    private static async Task<IResult> Action(Guid id, BackupDeliveryActionInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!Admin(h)) return Results.Forbid();
        if (!Text(i.Reason, 2000)) return Invalid("Informe justificativa ou evidência da ação.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var row = await db.DatabaseBackupDeliveries.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return Results.NotFound();
        if (row.Revision != i.Revision) return Results.Conflict(new { message = "Registro alterado por outro operador; atualize a tela." });
        var now = DateTimeOffset.UtcNow;
        var action = Clean(i.Action);
        if (row.State == "Requested" && (action == "approve" || action == "reject")) {
            if (action == "approve") {
                if (row.RequesterUserId == UserId(h)) return Invalid("Solicitante não pode aprovar a própria solicitação.");
                row.State = "Approved"; row.ApprovedBy = Actor(h); row.ApprovedAt = now;
            } else row.State = "Rejected";
            row.ApprovalReason = Clean(i.Reason);
        }
        else if (row.State == "Approved" && action == "deliver") {
            if (!new[] { "SFTP", "CorporateChannel", "SecurePortal", "Other" }.Contains(Clean(i.Channel))) return Invalid("Informe o canal autorizado.");
            if (!Text(i.Reference, 1000) || i.ExpiresAt is null || i.ExpiresAt <= now) return Invalid("Informe referência de entrega e prazo de expiração futuro.");
            if (i.JobId.HasValue) {
                if (!row.SourceId.HasValue) return Invalid("Job técnico somente pode ser vinculado a uma origem cadastrada.");
                var job = await db.DatabaseBackupJobs.AsNoTracking().SingleOrDefaultAsync(x => x.Id == i.JobId && x.SourceId == row.SourceId, ct);
                if (job is null || job.State != "Ready" || job.ExpiresAt <= now) return Invalid("O job vinculado deve estar pronto, vigente e pertencer ao mesmo banco.");
                row.JobId = job.Id;
            }
            row.State = "Delivered"; row.DeliveryChannel = Clean(i.Channel); row.DeliveryReference = Clean(i.Reference);
            row.DeliveredBy = Actor(h); row.DeliveredAt = now; row.AccessExpiresAt = i.ExpiresAt;
        }
        else if (row.State == "Delivered" && action == "acknowledge") {
            row.State = "Acknowledged"; row.AcknowledgementEvidence = Clean(i.Reason); row.AcknowledgedAt = now;
        }
        else if ((row.State == "Delivered" || row.State == "Acknowledged") && action == "revoke") {
            row.State = "Revoked"; row.RevocationEvidence = Clean(i.Reason); row.RevokedAt = now;
        }
        else return Invalid("Transição de estado não permitida.");
        row.Change(Actor(h));
        Audit(db, h, "BACKUP_DELIVERY_" + action.ToUpperInvariant(), row, new {
            action, reason = Clean(i.Reason), row.State, row.JobId, row.DeliveryChannel, row.DeliveryReference,
            row.AccessExpiresAt
        });
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new { row.Id, row.State, row.Revision, message = "Evento de rastreabilidade registrado." });
    }
}
