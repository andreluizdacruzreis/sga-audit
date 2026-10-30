using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record DocumentInput(string Code,string Kind,string Title,string Category,string Summary,string Classification,Guid OwnerUserId,Guid ApproverUserId,Guid? PolicyDocumentId,string OfficialUrl,DateOnly EffectiveOn,DateOnly ReviewOn,string ChangeNotes,Guid Revision);
public sealed record DocumentActionInput(Guid Revision,string Reason);
public static class GovernanceDocumentEndpoints
{
    public static readonly string[] Kinds=["Policy","POP","Standard","Plan","Manual","WorkInstruction"];
    public static bool CanApprove(GovernanceDocumentVersion version,Guid account)=>account!=Guid.Empty&&version.State=="InReview"&&version.ApproverUserId==account&&version.SubmittedByUserId!=account&&version.OwnerUserId!=account;
    private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
    private static Guid Account(HttpContext h)=>Guid.TryParse(h.User.FindFirstValue("user_account_id"),out var id)?id:Guid.Empty;
    private static IResult Bad(string message)=>Results.BadRequest(new{message});
    public static bool SafeUrl(string? value)=>string.IsNullOrWhiteSpace(value)||(value.Length<=1500&&Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme=="https"&&!string.IsNullOrEmpty(uri.Host)&&string.IsNullOrEmpty(uri.UserInfo));
    private static void Audit(SgaDbContext db,HttpContext h,string action,Guid id,object metadata,string reason)
        =>db.AuditEvents.Add(new AuditEvent(Actor(h),action,"GovernanceDocument",id.ToString(),null,JsonSerializer.Serialize(new{data=metadata,reason}),description:reason.Length>1000?reason[..997]+"...":reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
    public static void MapGovernanceDocuments(this WebApplication app)
    {
        var g=app.MapGroup("/api/v1/documents").RequireAuthorization("DocumentModule");
        g.MapGet("",List);g.MapGet("/recipients",Recipients);g.MapGet("/{id:guid}",Detail);g.MapPost("",Create);
        g.MapPost("/{id:guid}/versions",NewVersion);g.MapPut("/{id:guid}/versions/{versionId:guid}",Edit);
        g.MapPost("/{id:guid}/versions/{versionId:guid}/{action}",Action);
        g.MapPost("/{id:guid}/versions/{versionId:guid}/file",Upload).WithMetadata(new RequestSizeLimitAttribute(BackupEvidenceFiles.MaxBytes));
        g.MapGet("/{id:guid}/versions/{versionId:guid}/file",(Guid id,Guid versionId,SgaDbContext db,HttpContext h,CancellationToken ct)=>Download(id,versionId,null,db,h,ct));
        g.MapGet("/{id:guid}/versions/{versionId:guid}/files/{fileId:guid}",(Guid id,Guid versionId,Guid fileId,SgaDbContext db,HttpContext h,CancellationToken ct)=>Download(id,versionId,fileId,db,h,ct));
    }
    private static async Task<IResult> Recipients(SgaDbContext db,CancellationToken ct)=>Results.Ok(await db.UserAccounts.AsNoTracking().OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName,u.CorporateEmail,status=u.Status.ToString()}).ToListAsync(ct));
    private static async Task<IResult> List(SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        h.Response.Headers.CacheControl="no-store";
        var search=h.Request.Query["search"].ToString().Trim();if(search.Length>200)return Bad("Pesquisa limitada a 200 caracteres.");
        var roots=await db.GovernanceDocuments.AsNoTracking().OrderBy(d=>d.Code).Where(d=>search==""||d.Code.ToLower().Contains(search.ToLower())||db.GovernanceDocumentVersions.Any(v=>v.DocumentId==d.Id&&(v.Title.ToLower().Contains(search.ToLower())||v.Category.ToLower().Contains(search.ToLower())))).Take(1001).ToListAsync(ct);
        var truncated=roots.Count>1000;roots=roots.Take(1000).ToList();var ids=roots.Select(d=>d.Id).ToArray();
        var versions=await db.GovernanceDocumentVersions.AsNoTracking().Where(v=>ids.Contains(v.DocumentId)).GroupBy(v=>v.DocumentId).Select(g=>g.OrderByDescending(v=>v.Number).First()).ToListAsync(ct);
        var published=await db.GovernanceDocumentVersions.AsNoTracking().Where(v=>ids.Contains(v.DocumentId)&&v.State=="Published").ToListAsync(ct);
        var today=DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow,"America/Sao_Paulo").Date);
        return Results.Ok(new{items=roots.Select(d=>new{document=d,latest=versions.FirstOrDefault(v=>v.DocumentId==d.Id),published=published.FirstOrDefault(v=>v.DocumentId==d.Id)}),truncated,today,
            summary=new{total=roots.Count,policies=roots.Count(d=>d.Kind=="Policy"),pops=roots.Count(d=>d.Kind=="POP"),inReview=versions.Count(v=>v.State=="InReview"),published=published.Count,overdue=published.Count(v=>v.ReviewOn<today)}});
    }
    private static async Task<IResult> Detail(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var doc=await db.GovernanceDocuments.AsNoTracking().SingleOrDefaultAsync(d=>d.Id==id,ct);if(doc==null)return Results.NotFound();
        var versions=await db.GovernanceDocumentVersions.AsNoTracking().Where(v=>v.DocumentId==id).OrderByDescending(v=>v.Number).ToListAsync(ct);var ids=versions.Select(v=>v.Id).ToArray();
        var files=await db.GovernanceDocumentFiles.AsNoTracking().Where(f=>ids.Contains(f.VersionId)).OrderByDescending(f=>f.CreatedAt).ThenBy(f=>f.Id).Select(f=>new{f.Id,f.VersionId,f.OriginalFileName,f.Size,f.Sha256,f.CreatedAt,f.CreatedBy,f.IsCurrent,f.UpdatedAt,f.UpdatedBy}).ToListAsync(ct);
        h.Response.Headers.CacheControl="no-store";return Results.Ok(new{document=doc,versions,files,accountId=Account(h)});
    }
    private static async Task<string?> Validate(DocumentInput i,Guid? id,SgaDbContext db,CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(i.Title)||i.Title.Trim().Length>200||string.IsNullOrWhiteSpace(i.Category)||i.Category.Trim().Length>120||i.Summary==null||i.Summary.Length>3000||string.IsNullOrWhiteSpace(i.ChangeNotes)||i.ChangeNotes.Trim().Length>2000)return "Preencha título (200), categoria (120) e descrição das alterações (2000); resumo até 3000 caracteres.";
        if(!new[]{"Public","Internal","Confidential","Restricted"}.Contains(i.Classification))return "Classificação inválida.";
        if(!SafeUrl(i.OfficialUrl))return "Informe um link HTTPS válido, sem credenciais e com até 1500 caracteres.";
        if(i.EffectiveOn.Year is <2000 or >2100||i.ReviewOn<i.EffectiveOn||i.ReviewOn.Year>2100)return "Revise vigência e próxima revisão (2000 a 2100).";
        if(i.OwnerUserId==i.ApproverUserId)return "Responsável e aprovador devem ser pessoas diferentes.";
        var ids=new[]{i.OwnerUserId,i.ApproverUserId};if(await db.UserAccounts.CountAsync(u=>ids.Contains(u.Id)&&u.Status==UserStatus.Active,ct)!=2)return "Responsável e aprovador devem ser usuários ativos.";
        if(i.PolicyDocumentId.HasValue&&(i.PolicyDocumentId==id||!await db.GovernanceDocuments.AnyAsync(d=>d.Id==i.PolicyDocumentId&&d.Kind=="Policy",ct)))return "Selecione outra política válida como documento de referência.";
        return null;
    }
    private static void Apply(GovernanceDocumentVersion v,DocumentInput i,string actor)
    {
        v.Title=i.Title.Trim();v.Category=i.Category.Trim();v.Summary=i.Summary.Trim();v.Classification=i.Classification;v.OwnerUserId=i.OwnerUserId;v.ApproverUserId=i.ApproverUserId;
        v.PolicyDocumentId=i.PolicyDocumentId;v.OfficialUrl=i.OfficialUrl?.Trim()??"";v.EffectiveOn=i.EffectiveOn;v.ReviewOn=i.ReviewOn;v.ChangeNotes=i.ChangeNotes.Trim();v.Change(actor);
    }
    private static async Task<GovernanceDocument?> Lock(Guid id,SgaDbContext db,CancellationToken ct)=>await db.GovernanceDocuments.FromSqlInterpolated($"SELECT * FROM sga.governance_documents WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
    private static async Task<IResult> Create(DocumentInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var code=i.Code?.Trim().ToUpperInvariant()??"";
        if(code.Length is <1 or >80||!System.Text.RegularExpressions.Regex.IsMatch(code,@"^[A-Z0-9][A-Z0-9._/-]*$")||!Kinds.Contains(i.Kind))return Bad("Código: até 80 caracteres, letras sem acentos, números, ponto, hífen, barra ou sublinhado. Selecione um tipo válido.");
        var error=await Validate(i,null,db,ct);if(error!=null)return Bad(error);
        if(await db.GovernanceDocuments.AnyAsync(d=>d.Code==code,ct))return Results.Conflict(new{message="Código já cadastrado."});
        var doc=new GovernanceDocument(Actor(h)){Code=code,Kind=i.Kind};var v=new GovernanceDocumentVersion(Actor(h)){DocumentId=doc.Id,Number=1};Apply(v,i,Actor(h));
        db.GovernanceDocuments.Add(doc);db.GovernanceDocumentVersions.Add(v);Audit(db,h,"CREATE_GOVERNANCE_DOCUMENT",doc.Id,new{doc.Code,doc.Kind,version=v},i.ChangeNotes);
        try{await db.SaveChangesAsync(ct);}catch(DbUpdateException e)when(e.InnerException is Npgsql.PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Código já cadastrado por outro operador. Atualize a lista."});}
        return Results.Ok(new{doc.Id});
    }
    private static async Task<IResult> NewVersion(Guid id,DocumentInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var error=await Validate(i,id,db,ct);if(error!=null)return Bad(error);
        await using var tx=await db.Database.BeginTransactionAsync(ct);var doc=await Lock(id,db,ct);if(doc==null)return Results.NotFound();
        if(await db.GovernanceDocumentVersions.AnyAsync(v=>v.DocumentId==id&&(v.State=="Draft"||v.State=="InReview"),ct))return Results.Conflict(new{message="Já existe uma versão em elaboração ou aprovação. Conclua esse fluxo antes de criar outra."});
        var n=await db.GovernanceDocumentVersions.Where(v=>v.DocumentId==id).MaxAsync(v=>v.Number,ct);
        var version=new GovernanceDocumentVersion(Actor(h)){DocumentId=id,Number=n+1};Apply(version,i,Actor(h));db.GovernanceDocumentVersions.Add(version);Audit(db,h,"CREATE_DOCUMENT_VERSION",id,version,i.ChangeNotes);
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{version.Id});
    }
    private static async Task<IResult> Edit(Guid id,Guid versionId,DocumentInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var error=await Validate(i,id,db,ct);if(error!=null)return Bad(error);
        await using var tx=await db.Database.BeginTransactionAsync(ct);if(await Lock(id,db,ct)==null)return Results.NotFound();var v=await db.GovernanceDocumentVersions.SingleOrDefaultAsync(v=>v.DocumentId==id&&v.Id==versionId,ct);if(v==null)return Results.NotFound();
        if(v.State!="Draft"||v.Revision!=i.Revision)return Results.Conflict(new{message="A versão não está em rascunho ou foi alterada. Atualize o histórico."});
        Apply(v,i,Actor(h));Audit(db,h,"EDIT_DOCUMENT_DRAFT",id,v,i.ChangeNotes);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{v.Id});
    }
    private static async Task<IResult> Action(Guid id,Guid versionId,string action,DocumentActionInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Bad("Informe a justificativa de até 1000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);if(await Lock(id,db,ct)==null)return Results.NotFound();var v=await db.GovernanceDocumentVersions.SingleOrDefaultAsync(v=>v.DocumentId==id&&v.Id==versionId,ct);if(v==null)return Results.NotFound();
        if(v.Revision!=i.Revision)return Results.Conflict(new{message="Versão alterada por outro operador. Atualize o histórico."});
        if(action=="submit")
        {
            if(v.State!="Draft")return Bad("Somente rascunhos podem ser enviados.");
            if(v.ApproverUserId==Account(h))return Bad("O aprovador não pode enviar sua própria aprovação. Outro operador deve enviar esta versão.");
            if(string.IsNullOrEmpty(v.OfficialUrl)&&!await db.GovernanceDocumentFiles.AnyAsync(f=>f.VersionId==versionId,ct))return Bad("Informe o link oficial ou anexe o PDF antes de enviar.");
            if(!await db.UserAccounts.AnyAsync(u=>u.Id==v.OwnerUserId&&u.Status==UserStatus.Active,ct))return Bad("O responsável pelo documento deve estar ativo.");
            if(!await EligibleApprover(v.ApproverUserId,db,ct))return Bad("O aprovador deve ter login ativo e módulo Políticas e Procedimentos liberado.");
            v.Submit(Account(h),Actor(h));
        }
        else if(action is "approve" or "reject")
        {
            if(!CanApprove(v,Account(h)))return Results.Forbid();
            if(!await EligibleApprover(Account(h),db,ct))return Results.Forbid();
            if(action=="reject")v.ReturnToDraft(reason,Actor(h));
            else
            {
                var today=DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow,"America/Sao_Paulo").Date);
                if(v.EffectiveOn>today)return Bad("A vigência está no futuro. Publique a partir dessa data ou devolva ao rascunho para corrigir a vigência.");
                // Fecha a versão anterior antes de publicar, respeitando índice único parcial.
                var previous=await db.GovernanceDocumentVersions.SingleOrDefaultAsync(x=>x.DocumentId==id&&x.State=="Published",ct);
                if(previous!=null){previous.Obsolete("Substituída pela versão "+v.Number,Actor(h));Audit(db,h,"SUPERSEDE_DOCUMENT_VERSION",id,previous,previous.ObsoleteReason);await db.SaveChangesAsync(ct);}
                v.Publish(reason,Actor(h));
                await DocumentAcknowledgementEndpoints.RenewOnPublication(v,db,h,ct);
            }
        }
        else if(action=="withdraw") {if(v.State!="InReview")return Bad("Somente versões em aprovação podem retornar ao rascunho.");v.ReturnToDraft(reason,Actor(h));}
        else if(action=="obsolete") {if(v.State!="Published")return Bad("Somente versões publicadas podem ser tornadas obsoletas.");v.Obsolete(reason,Actor(h));await DocumentAcknowledgementEndpoints.RetirePending(id,reason,db,h,ct);}
        else return Results.NotFound();
        Audit(db,h,"DOCUMENT_"+action.ToUpperInvariant(),id,v,reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Fluxo atualizado."});
    }
    private static async Task<bool> EligibleApprover(Guid account,SgaDbContext db,CancellationToken ct)
    {
        if(!await db.UserAccounts.AnyAsync(u=>u.Id==account&&u.Status==UserStatus.Active,ct))return false;
        var login=await db.Users.AsNoTracking().SingleOrDefaultAsync(u=>u.UserAccountId==account,ct);if(login==null)return false;
        var admin=await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where ur.UserId==login.Id&&r.Name=="SGA.Admin" select ur).AnyAsync(ct);
        return admin||await db.LoginModuleAccesses.AnyAsync(m=>m.LoginId==login.Id&&m.Documents,ct);
    }
    private static async Task<IResult> Upload(Guid id,Guid versionId,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        string name;try{name=BackupEvidenceFiles.FileName(Uri.UnescapeDataString(h.Request.Headers["X-SGA-FileName"].ToString()));}catch(Exception e)when(e is ArgumentException or InvalidDataException){return Bad("Nome de arquivo inválido: "+e.Message);}
        if(!name.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase))return Bad("Anexe o documento em PDF.");
        if(h.Request.ContentLength>BackupEvidenceFiles.MaxBytes)return Bad("Limite: 10 MiB.");
        var candidate=await db.GovernanceDocumentVersions.AsNoTracking().SingleOrDefaultAsync(v=>v.Id==versionId&&v.DocumentId==id,ct);if(candidate==null)return Results.NotFound();if(candidate.State!="Draft")return Results.Conflict(new{message="Apenas rascunhos recebem documentos."});
        if(!Guid.TryParse(h.Request.Headers["X-SGA-Revision"],out var revision)||revision!=candidate.Revision)return Results.Conflict(new{message="Versão alterada. Atualize o histórico."});
        using var buffer=new MemoryStream();var chunk=new byte[81920];while(true){var n=await h.Request.Body.ReadAsync(chunk.AsMemory(0,Math.Min(chunk.Length,BackupEvidenceFiles.MaxBytes+1-(int)buffer.Length)),ct);if(n==0)break;await buffer.WriteAsync(chunk.AsMemory(0,n),ct);if(buffer.Length>BackupEvidenceFiles.MaxBytes)return Bad("Limite: 10 MiB.");}
        var content=buffer.ToArray();try{BackupEvidenceFiles.Validate(name,content);}catch(InvalidDataException e){return Bad(e.Message);}
        await using var tx=await db.Database.BeginTransactionAsync(ct);if(await Lock(id,db,ct)==null)return Results.NotFound();var v=await db.GovernanceDocumentVersions.SingleAsync(v=>v.Id==versionId&&v.DocumentId==id,ct);
        if(v.State!="Draft"||v.Revision!=revision)return Results.Conflict(new{message="Versão alterada durante o envio. Atualize o histórico."});
        var files=await db.GovernanceDocumentFiles.Where(f=>f.VersionId==versionId).ToListAsync(ct);
        if(files.Count>=20)return Bad("Limite de 20 PDFs preservados por versão atingido.");
        var previousFile=files.SingleOrDefault(f=>f.IsCurrent);
        if(previousFile?.Sha256==BackupEvidenceFiles.Hash(content))return Results.Conflict(new{message="Este PDF já é o arquivo atual desta versão."});
        if(previousFile!=null){previousFile.Supersede(Actor(h));Audit(db,h,"SUPERSEDE_DRAFT_DOCUMENT_PDF",id,new{versionId,previousFile.Id,previousFile.Sha256},"PDF do rascunho substituído; original preservado");await db.SaveChangesAsync(ct);}
        var file=new GovernanceDocumentFile(versionId,name,content,BackupEvidenceFiles.Hash(content),Actor(h));db.GovernanceDocumentFiles.Add(file);v.Change(Actor(h));Audit(db,h,"ATTACH_DOCUMENT_PDF",id,new{versionId,file.Id,file.OriginalFileName,file.Size,file.Sha256},"Documento PDF anexado");
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{file.Id});
    }
    private static async Task<IResult> Download(Guid id,Guid versionId,Guid? fileId,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!await db.GovernanceDocumentVersions.AnyAsync(v=>v.DocumentId==id&&v.Id==versionId,ct))return Results.NotFound();
        var f=await db.GovernanceDocumentFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.VersionId==versionId&&(fileId.HasValue?f.Id==fileId.Value:f.IsCurrent),ct);if(f==null)return Results.NotFound();
        if(f.Sha256!=BackupEvidenceFiles.Hash(f.Content)){Audit(db,h,"DOCUMENT_HASH_MISMATCH",id,new{versionId,f.Id},"Download bloqueado: hash divergente");await db.SaveChangesAsync(ct);return Results.Conflict(new{message="Arquivo com divergência de integridade. Download bloqueado."});}
        Audit(db,h,"DOWNLOAD_DOCUMENT_PDF",id,new{versionId,f.Id,f.Sha256},"Consulta do PDF documental");await db.SaveChangesAsync(ct);h.Response.Headers.CacheControl="no-store";h.Response.Headers["X-Content-Type-Options"]="nosniff";
        return Results.File(f.Content,"application/pdf","SGA-Documento-"+f.Id.ToString("N")+".pdf");
    }
}
