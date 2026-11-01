using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

/// <summary>
/// Painel gerencial do inventário ROPA, com o mesmo escopo de leitura da listagem.
/// Não consulta nem retorna dados pessoais de titulares individuais.
/// </summary>
public static class RopaDashboardEndpoints
{
    public static async Task<IResult> Get(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var actorId))
            return Results.Unauthorized();

        var admin = h.User.IsInRole("SGA.Admin");
        var query = db.RopaActivities.AsNoTracking();
        if (!admin)
            query = query.Where(x => x.OwnerUserId == actorId || x.ReviewerUserId == actorId);

        var accumulator = new RopaDashboardCounter(DateTimeOffset.UtcNow);
        // Projeta somente os campos necessários e lê em fluxo; não carrega snapshots,
        // histórico ou outros conteúdos descritivos no painel.
        await foreach (var item in query.OrderBy(x => x.Code)
            .Select(x => new RopaDashboardRow(
                x.Id, x.Code, x.Name, x.Status, x.LegalBasis,
                x.RetentionRule, x.DisposalMethod, x.DataCategoriesJson,
                x.InternationalTransfer, x.IncludesMinors, x.NextReviewDueAt))
            .AsAsyncEnumerable().WithCancellation(ct))
        {
            accumulator.Add(item);
        }

        h.Response.Headers.CacheControl = "no-store";
        return Results.Ok(accumulator.Snapshot(admin ? "Organização" : "Operações sob minha responsabilidade/revisão"));
    }
}

public sealed record RopaDashboardRow(
    Guid Id, string Code, string Name, string Status, string LegalBasis,
    string RetentionRule, string DisposalMethod, string DataCategoriesJson,
    bool InternationalTransfer, bool IncludesMinors, DateTimeOffset? NextReviewDueAt);

public sealed record RopaDashboardAttention(
    Guid Id, string Code, string Name, string Status, string Reason,
    string Severity, DateTimeOffset? NextReviewDueAt);

public sealed record RopaDashboardSensitive(
    Guid Id, string Code, string Name, string Status);

public sealed record RopaDashboardSnapshot(
    DateTimeOffset GeneratedAt, string Scope, int TotalRegistered, int Active,
    int Draft, int InReview, int Approved, int Retired, int Sensitive,
    int ReviewOverdue, int ReviewDueSoon, int ReviewUnscheduled,
    int RetentionMissing, int LegalBasisMissing,
    int InternationalTransfers, int IncludesMinors,
    RopaDashboardAttention[] Priorities, RopaDashboardSensitive[] SensitiveItems);

/// <summary>
/// Calculadora pura para teste sem banco. "Retenção pendente" significa falta de
/// documentação, NÃO vencimento de prazo de eliminação (o ROPA só armazena texto).
/// </summary>
public sealed class RopaDashboardCounter
{
    private readonly DateTimeOffset _now;
    private readonly List<(int Rank, RopaDashboardAttention Entry)> _priorities = [];
    private readonly List<RopaDashboardSensitive> _sensitiveItems = [];
    private int _total, _active, _draft, _review, _approved, _retired;
    private int _sensitive, _overdue, _dueSoon, _unscheduled, _retention, _legal, _international, _minors;

    public RopaDashboardCounter(DateTimeOffset now) { _now = now; }

    public void Add(RopaDashboardRow row)
    {
        _total++;
        if (row.Status == "RETIRED") { _retired++; return; }
        _active++;
        if (row.Status == "DRAFT") _draft++;
        if (row.Status == "IN_REVIEW") _review++;
        if (row.Status == "APPROVED") _approved++;

        var sensitive = ContainsSensitiveCategory(row.DataCategoriesJson);
        if (sensitive)
        {
            _sensitive++;
            if (_sensitiveItems.Count < 10)
                _sensitiveItems.Add(new(row.Id, row.Code, row.Name, row.Status));
        }
        if (row.InternationalTransfer) _international++;
        if (row.IncludesMinors) _minors++;

        var noRetention = string.IsNullOrWhiteSpace(row.RetentionRule) ||
                          string.IsNullOrWhiteSpace(row.DisposalMethod);
        var noLegalBasis = string.IsNullOrWhiteSpace(row.LegalBasis);
        if (noRetention) _retention++;
        if (noLegalBasis) _legal++;

        var approved = row.Status == "APPROVED";
        var overdue = approved && row.NextReviewDueAt.HasValue && row.NextReviewDueAt.Value < _now;
        var dueSoon = approved && row.NextReviewDueAt.HasValue &&
                      row.NextReviewDueAt.Value >= _now && row.NextReviewDueAt.Value <= _now.AddDays(30);
        var unscheduled = approved && !row.NextReviewDueAt.HasValue;
        if (overdue) _overdue++;
        if (dueSoon) _dueSoon++;
        if (unscheduled) _unscheduled++;

        // Cada operação aparece uma vez na lista, com sua pendência mais prioritária.
        int rank;
        string? reason;
        string severity;
        if (overdue) { rank = 0; reason = "Revisão periódica vencida"; severity = "Error"; }
        else if (unscheduled) { rank = 1; reason = "Revisão periódica sem data"; severity = "Warning"; }
        else if (row.Status == "IN_REVIEW") { rank = 2; reason = "Aguardando decisão de revisão"; severity = "Warning"; }
        else if (noRetention) { rank = 3; reason = "Retenção ou descarte sem documentação"; severity = "Warning"; }
        else if (dueSoon) { rank = 4; reason = "Revisão vence em até 30 dias"; severity = "Warning"; }
        else if (noLegalBasis) { rank = 5; reason = "Base legal não informada"; severity = "Warning"; }
        else if (row.Status == "DRAFT") { rank = 6; reason = "Cadastro em rascunho"; severity = "Information"; }
        else { return; }

        var attention = new RopaDashboardAttention(row.Id, row.Code, row.Name, row.Status, reason, severity, row.NextReviewDueAt);
        _priorities.Add((rank, attention));
        _priorities.Sort((a, b) =>
        {
            var compared = a.Rank.CompareTo(b.Rank);
            return compared != 0 ? compared : string.Compare(a.Entry.Code, b.Entry.Code, StringComparison.Ordinal);
        });
        if (_priorities.Count > 15) _priorities.RemoveAt(_priorities.Count - 1);
    }

    public RopaDashboardSnapshot Snapshot(string scope) => new(
        _now, scope, _total, _active, _draft, _review, _approved, _retired,
        _sensitive, _overdue, _dueSoon, _unscheduled, _retention, _legal,
        _international, _minors,
        _priorities.Select(x => x.Entry).ToArray(), _sensitiveItems.ToArray());

    private static bool ContainsSensitiveCategory(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return false;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return false;
            return doc.RootElement.EnumerateArray().Any(x =>
                x.ValueKind == JsonValueKind.Object &&
                x.TryGetProperty("sensitive", out var value) &&
                value.ValueKind == JsonValueKind.True);
        }
        catch (JsonException) { return false; }
    }
}
