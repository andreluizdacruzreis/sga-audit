using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdfSharp.Pdf.IO;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public static class NotebookDocumentEndpoints
{
    private const int MaxBytes = 10 * 1024 * 1024;
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private static IResult Error(string message) => Results.BadRequest(new { message });
    private static object Metadata(NotebookDocument d) => new { d.Id, d.CustodyId, d.Kind, d.TermId, d.FileName, d.Size, d.Sha256, d.Reason, d.CreatedAt, d.CreatedBy };
    private static void Audit(SgaDbContext db, HttpContext h, string action, NotebookDocument d, string reason)
        => db.AuditEvents.Add(new AuditEvent(Actor(h), action, "NotebookDocument", d.Id.ToString(), null,
            JsonSerializer.Serialize(Metadata(d)), description: reason,
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));

    public static void MapNotebookDocuments(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/notebooks/custodies/{custodyId:guid}/documents")
            .RequireAuthorization("NotebookModule");
        g.MapGet("/", List);
        g.MapPost("/terms", Generate);
        g.MapGet("/{documentId:guid}/download", Download);
        // Raw PDF body avoids buffering multipart fields and file paths supplied by clients.
        g.MapPost("/{documentId:guid}/signed", UploadSigned)
            .WithMetadata(new RequestSizeLimitAttribute(MaxBytes));
    }
    private static async Task<IResult> List(Guid custodyId, SgaDbContext db, CancellationToken ct)
    {
        if (!await db.NotebookCustodies.AnyAsync(c => c.Id == custodyId, ct)) return Results.NotFound();
        var items = await db.NotebookDocuments.AsNoTracking().Where(d => d.CustodyId == custodyId)
            .OrderBy(d => d.CreatedAt).ThenBy(d => d.Id)
            .Select(d => new { d.Id, d.CustodyId, d.Kind, d.TermId, d.FileName, d.Size, d.Sha256, d.Reason, d.CreatedAt, d.CreatedBy })
            .ToListAsync(ct);
        return Results.Ok(new { items });
    }
    private static async Task<IResult> Generate(Guid custodyId, NotebookTermInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (input.Kind is not ("Delivery" or "Return")) return Error("Selecione termo de entrega ou devolução.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var custody = await db.NotebookCustodies.FromSqlInterpolated($"SELECT * FROM sga.notebook_custodies WHERE \"Id\" = {custodyId} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        if (custody == null) return Results.NotFound();
        if (input.Kind == "Return" && custody.ReturnedOn == null) return Error("Registre a devolução antes de gerar seu termo.");
        var existing = await db.NotebookDocuments.AsNoTracking().Where(d => d.CustodyId == custodyId && d.Kind == input.Kind)
            .Select(d => new { d.Id }).SingleOrDefaultAsync(ct);
        if (existing != null) { await tx.CommitAsync(ct); return Results.Ok(new { existing.Id, message = "Termo já emitido. O documento original foi preservado." }); }
        var n = await db.Notebooks.AsNoTracking().SingleAsync(n => n.Id == custody.NotebookId, ct);
        var id = Guid.NewGuid();
        var snapshot = new NotebookTermSnapshot("1.2", id, custodyId, input.Kind, DateTimeOffset.UtcNow, Actor(h),
            n.AssetTag, n.SerialNumber, n.Manufacturer, n.Model, n.Hostname, custody.UserName, custody.UserEmail,
            custody.DeliveredOn, custody.ExpectedReturnOn, custody.ReturnedOn, custody.DeliveryCondition,
            custody.Accessories, custody.DeliveryNotes, custody.ReturnCondition, custody.ReturnedAccessories, custody.ReturnNotes,custody.EquipmentType,custody.EquipmentLocation,
            await db.ServiceTickets.Where(t=>t.Id==custody.SourceTicketId).Select(t=>t.Code).SingleOrDefaultAsync(ct),input.Kind=="Return"?await db.OffboardingChecklists.Where(c=>c.TicketId==custody.ReturnSourceTicketId).Select(c=>c.Reference).SingleOrDefaultAsync(ct):null);
        var content = NotebookTermPdf.Create(snapshot);
        var fileName = $"SGA-{(input.Kind == "Delivery" ? "Entrega" : "Devolucao")}-{id:N}.pdf";
        var document = new NotebookDocument(id, custodyId, input.Kind, null, fileName, content, Hash(content),
            JsonSerializer.Serialize(snapshot), "Emissão do termo de custódia", Actor(h));
        db.NotebookDocuments.Add(document); Audit(db, h, "GENERATE_NOTEBOOK_TERM", document, document.Reason);
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new { document.Id, message = "Termo emitido e preservado no histórico." });
    }
    private static async Task<IResult> Download(Guid custodyId, Guid documentId, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var document = await db.NotebookDocuments.AsNoTracking().SingleOrDefaultAsync(d => d.Id == documentId && d.CustodyId == custodyId, ct);
        if (document == null) return Results.NotFound();
        Audit(db, h, "DOWNLOAD_NOTEBOOK_DOCUMENT", document, "Download de documento da custódia");
        await db.SaveChangesAsync(ct);
        h.Response.Headers.CacheControl = "no-store";
        h.Response.Headers["X-Content-Type-Options"] = "nosniff";
        return Results.File(document.Content, "application/pdf", document.FileName, enableRangeProcessing: false);
    }
    private static async Task<IResult> UploadSigned(Guid custodyId, Guid documentId, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!(h.Request.ContentType ?? "").Split(';')[0].Trim().Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
            return Error("Envie um arquivo PDF.");
        if (h.Request.ContentLength > MaxBytes) return Error("O PDF deve ter no máximo 10 MB.");
        string reason;
        try { reason = Uri.UnescapeDataString(h.Request.Headers["X-SGA-Reason"].ToString()).Trim(); }
        catch (UriFormatException) { return Error("Justificativa inválida."); }
        if (reason.Length is < 1 or > 1000) return Error("Informe uma justificativa de até 1000 caracteres.");
        // Check resource before reading potentially large content.
        if (!await db.NotebookDocuments.AnyAsync(d => d.Id == documentId && d.CustodyId == custodyId && (d.Kind == "Delivery" || d.Kind == "Return"), ct))
            return Results.NotFound();
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        while (true)
        {
            var read = await h.Request.Body.ReadAsync(chunk.AsMemory(0, Math.Min(chunk.Length, MaxBytes + 1 - (int)buffer.Length)), ct);
            if (read == 0) break;
            await buffer.WriteAsync(chunk.AsMemory(0, read), ct);
            if (buffer.Length > MaxBytes) return Error("O PDF deve ter no máximo 10 MB.");
        }
        var content = buffer.ToArray();
        if (content.Length < 8 || !content.AsSpan(0, 5).SequenceEqual("%PDF-"u8)) return Error("O conteúdo não corresponde a um PDF válido.");
        try
        {
            using var pdfStream = new MemoryStream(content, writable: false);
            using var pdf = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);
            if (pdf.PageCount is < 1 or > 100) return Error("O PDF deve conter de 1 a 100 páginas.");
        }
        catch (PdfReaderException) { return Error("Não foi possível ler o PDF. Envie um arquivo válido e sem senha de abertura."); }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or FormatException or IOException or NotSupportedException)
        { return Error("Não foi possível ler a estrutura do PDF."); }
        var sha = Hash(content);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var custody = await db.NotebookCustodies.FromSqlInterpolated($"SELECT * FROM sga.notebook_custodies WHERE \"Id\" = {custodyId} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        if (custody == null) return Results.NotFound();
        var term = await db.NotebookDocuments.AsNoTracking().SingleAsync(d => d.Id == documentId && d.CustodyId == custodyId, ct);
        if (term.Sha256 == sha) return Error("Este é o PDF original sem alterações. Anexe a versão assinada.");
        if (await db.NotebookDocuments.AnyAsync(d => d.CustodyId == custodyId && d.Sha256 == sha, ct))
            return Results.Conflict(new { message = "Este arquivo já está anexado à custódia." });
        if (await db.NotebookDocuments.CountAsync(d => d.CustodyId == custodyId && d.TermId != null, ct) >= 10)
            return Error("Esta custódia atingiu o limite de 10 anexos assinados. Os documentos existentes foram preservados.");
        var id = Guid.NewGuid();
        var fileName = $"SGA-Assinado-{id:N}.pdf";
        var document = new NotebookDocument(id, custodyId, term.Kind == "Delivery" ? "SignedDelivery" : "SignedReturn",
            term.Id, fileName, content, sha, "", reason, Actor(h));
        db.NotebookDocuments.Add(document); Audit(db, h, "ATTACH_NOTEBOOK_SIGNED_TERM", document, reason);
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new { document.Id, message = "Documento anexado. O conteúdo e a autoria das assinaturas devem ser conferidos pelo responsável." });
    }
}
public sealed record NotebookTermInput(string Kind);
