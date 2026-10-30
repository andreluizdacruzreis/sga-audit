using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public static class BackupEvidenceEndpoints
{
    private sealed record ParentInfo(bool Voided);
    private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
    private static IResult Error(string message)=>Results.BadRequest(new{message});
    private static object Metadata(BackupEvidence e)=>new{e.Id,e.RunId,e.RestoreTestId,e.OriginalFileName,e.FileName,e.MediaType,e.Size,e.Sha256,e.Description,e.Voided,e.VoidReason,e.CreatedAt,e.CreatedBy,e.UpdatedAt,e.UpdatedBy};
    private static void Audit(SgaDbContext db,HttpContext h,string action,BackupEvidence e,string reason)
        =>db.AuditEvents.Add(new AuditEvent(Actor(h),action,"BackupEvidence",e.Id.ToString(),null,JsonSerializer.Serialize(Metadata(e)),description:reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
    public static void MapBackupEvidence(this WebApplication app)
    {
        var g=app.MapGroup("/api/v1/backups/routines/{routineId:guid}").RequireAuthorization("BackupModule");
        foreach(var kind in new[]{"runs","restore-tests"})
        {
            var restore=kind=="restore-tests";
            var path="/"+kind+"/{recordId:guid}/evidence";
            g.MapGet(path,(Guid routineId,Guid recordId,SgaDbContext db,HttpContext h,CancellationToken ct)=>List(routineId,recordId,restore,db,h,ct));
            g.MapPost(path,(Guid routineId,Guid recordId,SgaDbContext db,HttpContext h,CancellationToken ct)=>Upload(routineId,recordId,restore,db,h,ct))
                .WithMetadata(new RequestSizeLimitAttribute(BackupEvidenceFiles.MaxBytes));
            g.MapGet(path+"/{evidenceId:guid}/download",(Guid routineId,Guid recordId,Guid evidenceId,SgaDbContext db,HttpContext h,CancellationToken ct)=>Download(routineId,recordId,evidenceId,restore,db,h,ct));
            g.MapPost(path+"/{evidenceId:guid}/void",(Guid routineId,Guid recordId,Guid evidenceId,BackupVoidInput input,SgaDbContext db,HttpContext h,CancellationToken ct)=>Invalidate(routineId,recordId,evidenceId,restore,input,db,h,ct));
        }
    }
    private static async Task<ParentInfo?> Parent(Guid routineId,Guid recordId,bool restore,bool locked,SgaDbContext db,CancellationToken ct)
    {
        if(restore)
        {
            var q=locked?db.BackupRestoreTests.FromSqlInterpolated($"SELECT * FROM sga.backup_restore_tests WHERE \"Id\"={recordId} FOR UPDATE"):db.BackupRestoreTests.AsNoTracking().Where(x=>x.Id==recordId);
            var parent=await q.SingleOrDefaultAsync(ct);return parent==null||parent.RoutineId!=routineId?null:new(parent.Voided);
        }
        else
        {
            var q=locked?db.BackupRuns.FromSqlInterpolated($"SELECT * FROM sga.backup_runs WHERE \"Id\"={recordId} FOR UPDATE"):db.BackupRuns.AsNoTracking().Where(x=>x.Id==recordId);
            var parent=await q.SingleOrDefaultAsync(ct);return parent==null||parent.RoutineId!=routineId?null:new(parent.Voided);
        }
    }
    private static IQueryable<BackupEvidence> Query(SgaDbContext db,Guid recordId,bool restore)
        =>restore?db.BackupEvidence.Where(x=>x.RestoreTestId==recordId):db.BackupEvidence.Where(x=>x.RunId==recordId);
    private static async Task<IResult> List(Guid routineId,Guid recordId,bool restore,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var parent=await Parent(routineId,recordId,restore,false,db,ct);if(parent==null)return Results.NotFound();
        var items=await Query(db,recordId,restore).AsNoTracking().OrderByDescending(e=>e.CreatedAt).ThenBy(e=>e.Id)
            .Select(e=>new{e.Id,e.RunId,e.RestoreTestId,e.OriginalFileName,e.FileName,e.MediaType,e.Size,e.Sha256,e.Description,e.Voided,e.VoidReason,e.CreatedAt,e.CreatedBy,e.UpdatedAt,e.UpdatedBy}).ToListAsync(ct);
        h.Response.Headers.CacheControl="no-store";
        return Results.Ok(new{items,parentVoided=parent.Voided,maxBytes=BackupEvidenceFiles.MaxBytes,maxFiles=BackupEvidenceFiles.MaxFilesPerRecord,maxTotalBytes=BackupEvidenceFiles.MaxTotalBytesPerRecord,totalBytes=items.Sum(e=>(long)e.Size)});
    }
    private static async Task<IResult> Upload(Guid routineId,Guid recordId,bool restore,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(h.Request.ContentLength>BackupEvidenceFiles.MaxBytes)return Error("O arquivo deve ter no máximo 10 MiB.");
        string fileName,description;
        try
        {
            var nameHeader=h.Request.Headers["X-SGA-FileName"].ToString();var descriptionHeader=h.Request.Headers["X-SGA-Description"].ToString();
            if(nameHeader.Length>1500||descriptionHeader.Length>10000)return Error("Nome ou descrição acima do limite.");
            fileName=BackupEvidenceFiles.FileName(Uri.UnescapeDataString(nameHeader));description=Uri.UnescapeDataString(descriptionHeader).Trim();
            if(description.Length is <1 or >1000)return Error("Descreva a evidência em até 1000 caracteres.");
        }
        catch(Exception e)when(e is UriFormatException or InvalidDataException or ArgumentException){return Error(e.Message);}
        var early=await Parent(routineId,recordId,restore,false,db,ct);if(early==null)return Results.NotFound();
        if(early.Voided)return Results.Conflict(new{message="O registro foi invalidado. Os anexos existentes ficam preservados; novos anexos exigem um registro válido."});
        using var buffer=new MemoryStream();var chunk=new byte[81920];
        while(true)
        {
            var read=await h.Request.Body.ReadAsync(chunk.AsMemory(0,Math.Min(chunk.Length,BackupEvidenceFiles.MaxBytes+1-(int)buffer.Length)),ct);
            if(read==0)break;await buffer.WriteAsync(chunk.AsMemory(0,read),ct);
            if(buffer.Length>BackupEvidenceFiles.MaxBytes)return Error("O arquivo deve ter no máximo 10 MiB.");
        }
        var content=buffer.ToArray();string mediaType;
        try{mediaType=BackupEvidenceFiles.Validate(fileName,content);}catch(InvalidDataException e){return Error(e.Message);}
        var hash=BackupEvidenceFiles.Hash(content);
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var parent=await Parent(routineId,recordId,restore,true,db,ct);if(parent==null)return Results.NotFound();
        if(parent.Voided)return Results.Conflict(new{message="O registro foi invalidado durante o envio. Atualize o histórico."});
        var q=Query(db,recordId,restore);
        if(await q.AnyAsync(e=>!e.Voided&&e.Sha256==hash,ct))return Results.Conflict(new{message="Este conteúdo já possui um anexo válido neste registro."});
        var stats=await q.Select(e=>new{e.Size}).ToListAsync(ct);
        if(stats.Count>=BackupEvidenceFiles.MaxFilesPerRecord||stats.Sum(e=>(long)e.Size)+content.Length>BackupEvidenceFiles.MaxTotalBytesPerRecord)
            return Error("Este registro atingiu o limite de 20 arquivos ou 100 MiB. Anexos invalidados também são preservados e contam para armazenamento.");
        var downloadName="SGA-Evidencia-"+Guid.NewGuid().ToString("N")+Path.GetExtension(fileName).ToLowerInvariant();
        var evidence=new BackupEvidence(restore?null:recordId,restore?recordId:null,fileName,downloadName,mediaType,content,hash,description,Actor(h));
        db.BackupEvidence.Add(evidence);Audit(db,h,"ATTACH_BACKUP_EVIDENCE",evidence,"Anexação de evidência ao registro de backup");
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
        return Results.Ok(new{evidence.Id,message="Evidência anexada ao histórico."});
    }
    private static async Task<IResult> Download(Guid routineId,Guid recordId,Guid evidenceId,bool restore,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(await Parent(routineId,recordId,restore,false,db,ct)==null)return Results.NotFound();
        var evidence=await Query(db,recordId,restore).AsNoTracking().SingleOrDefaultAsync(e=>e.Id==evidenceId,ct);if(evidence==null)return Results.NotFound();
        if(!StringComparer.Ordinal.Equals(evidence.Sha256,BackupEvidenceFiles.Hash(evidence.Content)))
        {
            Audit(db,h,"BACKUP_EVIDENCE_HASH_MISMATCH",evidence,"Conteúdo não corresponde ao hash registrado; download bloqueado");await db.SaveChangesAsync(ct);
            return Results.Conflict(new{message="O conteúdo armazenado não confere com sua identificação de integridade. O download foi bloqueado para revisão."});
        }
        Audit(db,h,"DOWNLOAD_BACKUP_EVIDENCE",evidence,"Download de evidência do backup");await db.SaveChangesAsync(ct);
        h.Response.Headers.CacheControl="no-store";h.Response.Headers["X-Content-Type-Options"]="nosniff";
        return Results.File(evidence.Content,evidence.MediaType,evidence.FileName,enableRangeProcessing:false);
    }
    private static async Task<IResult> Invalidate(Guid routineId,Guid recordId,Guid evidenceId,bool restore,BackupVoidInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var reason=input.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Error("Informe uma justificativa de até 1000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        if(await Parent(routineId,recordId,restore,true,db,ct)==null)return Results.NotFound();
        var evidence=await Query(db,recordId,restore).SingleOrDefaultAsync(e=>e.Id==evidenceId,ct);if(evidence==null)return Results.NotFound();
        if(evidence.Voided)return Error("Este anexo já foi invalidado.");
        evidence.Invalidate(reason,Actor(h));Audit(db,h,"VOID_BACKUP_EVIDENCE",evidence,reason);
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Anexo invalidado. Arquivo e histórico preservados."});
    }
}
