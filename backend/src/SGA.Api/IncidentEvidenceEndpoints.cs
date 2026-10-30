using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public static class IncidentEvidenceEndpoints
{
    private static object Metadata(IncidentEvidence e)=>new{e.Id,e.IncidentId,e.FileName,e.OriginalFileName,e.Size,e.Sha256,e.Description,e.Voided,e.VoidReason};
    public static void MapIncidentEvidence(this WebApplication app)
    {
        var g=app.MapGroup("/api/v1/incidents/{id:guid}/evidence").RequireAuthorization("IncidentModule");g.MapGet("",List);g.MapPost("",Upload).WithMetadata(new RequestSizeLimitAttribute(BackupEvidenceFiles.MaxBytes));g.MapGet("/{evidenceId:guid}/download",Download);g.MapPost("/{evidenceId:guid}/void",Invalidate);
    }
    private static async Task<IResult> List(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var incident=await db.SecurityIncidents.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(incident==null)return Results.NotFound();
        var items=await db.IncidentEvidence.AsNoTracking().Where(e=>e.IncidentId==id).OrderByDescending(e=>e.CreatedAt).ThenBy(e=>e.Id).Select(e=>new{e.Id,e.IncidentId,e.OriginalFileName,e.FileName,e.MediaType,e.Size,e.Sha256,e.Description,e.Voided,e.VoidReason,e.CreatedAt,e.CreatedBy,e.UpdatedAt,e.UpdatedBy}).ToListAsync(ct);h.Response.Headers.CacheControl="no-store";
        return Results.Ok(new{items,parentVoided=incident.State=="Closed",maxBytes=BackupEvidenceFiles.MaxBytes,maxFiles=BackupEvidenceFiles.MaxFilesPerRecord,maxTotalBytes=BackupEvidenceFiles.MaxTotalBytesPerRecord,totalBytes=items.Sum(e=>(long)e.Size)});
    }
    private static async Task<IResult> Upload(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(h.Request.ContentLength>BackupEvidenceFiles.MaxBytes)return IncidentEndpoints.Bad("Limite: 10 MiB por arquivo.");string name,description;
        try{name=BackupEvidenceFiles.FileName(Uri.UnescapeDataString(h.Request.Headers["X-SGA-FileName"].ToString()));description=Uri.UnescapeDataString(h.Request.Headers["X-SGA-Description"].ToString()).Trim();if(description.Length is <1 or >1000)return IncidentEndpoints.Bad("Descreva a evidência em até 1000 caracteres.");}
        catch(Exception e)when(e is ArgumentException or InvalidDataException or UriFormatException){return IncidentEndpoints.Bad("Nome ou descrição inválidos.");}
        var early=await db.SecurityIncidents.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(early==null)return Results.NotFound();if(early.State=="Closed")return Results.Conflict(new{message="Incidente encerrado. Reabra antes de acrescentar evidências."});
        using var stream=new MemoryStream();var chunk=new byte[81920];while(true){var n=await h.Request.Body.ReadAsync(chunk.AsMemory(0,Math.Min(chunk.Length,BackupEvidenceFiles.MaxBytes+1-(int)stream.Length)),ct);if(n==0)break;await stream.WriteAsync(chunk.AsMemory(0,n),ct);if(stream.Length>BackupEvidenceFiles.MaxBytes)return IncidentEndpoints.Bad("Limite: 10 MiB por arquivo.");}
        var content=stream.ToArray();string media;try{media=BackupEvidenceFiles.Validate(name,content);}catch(InvalidDataException e){return IncidentEndpoints.Bad(e.Message);}var hash=BackupEvidenceFiles.Hash(content);
        await using var tx=await db.Database.BeginTransactionAsync(ct);var x=await IncidentEndpoints.Lock(id,db,ct);if(x==null)return Results.NotFound();if(x.State=="Closed")return Results.Conflict(new{message="O incidente foi encerrado durante o envio. Atualize os detalhes."});
        var q=db.IncidentEvidence.Where(e=>e.IncidentId==id);if(await q.AnyAsync(e=>!e.Voided&&e.Sha256==hash,ct))return Results.Conflict(new{message="Este conteúdo já possui um anexo válido neste incidente."});var sizes=await q.Select(e=>e.Size).ToListAsync(ct);
        if(sizes.Count>=BackupEvidenceFiles.MaxFilesPerRecord||sizes.Sum(n=>(long)n)+content.Length>BackupEvidenceFiles.MaxTotalBytesPerRecord)return IncidentEndpoints.Bad("Limite por incidente: 20 arquivos e 100 MiB, incluindo invalidados.");
        var evidence=new IncidentEvidence(id,name,media,content,hash,description,IncidentEndpoints.Actor(h));db.IncidentEvidence.Add(evidence);IncidentEndpoints.Timeline(db,h,x,"EVIDENCE",x.State,"Evidência anexada: "+name+" • "+description);IncidentEndpoints.Audit(db,h,"ATTACH_INCIDENT_EVIDENCE",id,Metadata(evidence),description);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{evidence.Id});
    }
    private static async Task<IResult> Download(Guid id,Guid evidenceId,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var e=await db.IncidentEvidence.AsNoTracking().SingleOrDefaultAsync(e=>e.Id==evidenceId&&e.IncidentId==id,ct);if(e==null)return Results.NotFound();
        if(e.Sha256!=BackupEvidenceFiles.Hash(e.Content)){IncidentEndpoints.Audit(db,h,"INCIDENT_EVIDENCE_HASH_MISMATCH",id,Metadata(e),"Integridade divergente; download bloqueado");await db.SaveChangesAsync(ct);return Results.Conflict(new{message="Divergência de integridade: download bloqueado."});}
        IncidentEndpoints.Audit(db,h,"DOWNLOAD_INCIDENT_EVIDENCE",id,Metadata(e),"Download de evidência do incidente");await db.SaveChangesAsync(ct);h.Response.Headers.CacheControl="no-store";h.Response.Headers["X-Content-Type-Options"]="nosniff";return Results.File(e.Content,e.MediaType,e.FileName);
    }
    private static async Task<IResult> Invalidate(Guid id,Guid evidenceId,BackupVoidInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var reason=input.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return IncidentEndpoints.Bad("Justifique a invalidação em até 1000 caracteres.");await using var tx=await db.Database.BeginTransactionAsync(ct);var x=await IncidentEndpoints.Lock(id,db,ct);if(x==null)return Results.NotFound();if(x.State=="Closed")return Results.Conflict(new{message="Incidente encerrado. Reabra antes de corrigir evidências."});var e=await db.IncidentEvidence.SingleOrDefaultAsync(e=>e.Id==evidenceId&&e.IncidentId==id,ct);if(e==null)return Results.NotFound();if(e.Voided)return IncidentEndpoints.Bad("Anexo já invalidado.");
        e.Invalidate(reason,IncidentEndpoints.Actor(h));IncidentEndpoints.Timeline(db,h,x,"VOID_EVIDENCE",x.State,"Anexo invalidado: "+e.OriginalFileName+" • "+reason);IncidentEndpoints.Audit(db,h,"VOID_INCIDENT_EVIDENCE",id,Metadata(e),reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Anexo invalidado; arquivo preservado."});
    }
}
