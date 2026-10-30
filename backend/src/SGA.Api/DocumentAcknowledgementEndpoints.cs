using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record DocumentDistributionInput(Guid VersionId,int DueDays,Guid[]? UserIds,Guid? DepartmentId,string Reason);
public sealed record DocumentAudienceRemovalInput(Guid Revision,string Reason);
public sealed record DocumentScienceConfirmationInput(Guid Revision,bool Confirmed);
public static class DocumentAcknowledgementEndpoints
{
 public static DateOnly Today()=>DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow,"America/Sao_Paulo").Date);
 private static Guid Account(HttpContext h)=>Guid.TryParse(h.User.FindFirstValue("user_account_id"),out var id)?id:Guid.Empty;
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 private static IResult Bad(string message)=>Results.BadRequest(new{message});
 private static void Audit(SgaDbContext db,HttpContext h,string action,Guid id,object metadata,string reason)
 =>db.AuditEvents.Add(new AuditEvent(Actor(h),action,"DocumentAcknowledgement",id.ToString(),null,JsonSerializer.Serialize(metadata),description:reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
 private static async Task<GovernanceDocument?> LockDocument(Guid id,SgaDbContext db,CancellationToken ct)=>await db.GovernanceDocuments.FromSqlInterpolated($"SELECT * FROM sga.governance_documents WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
 public static IQueryable<DocumentAcknowledgement> ForRecipient(SgaDbContext db,Guid userId)=>db.DocumentAcknowledgements.Where(a=>a.UserId==userId);
 public static bool CanConfirm(DocumentAcknowledgement ack,Guid userId,string versionState)=>userId!=Guid.Empty&&ack.UserId==userId&&ack.State=="Pending"&&ack.ViewedAt!=null&&versionState=="Published";
 public static bool CanRead(DocumentAcknowledgement ack,string versionState)=>ack.State=="Acknowledged"||(ack.State=="Pending"&&versionState=="Published");
 public static void MapDocumentAcknowledgements(this WebApplication app)
 {
  var admin=app.MapGroup("/api/v1/documents").RequireAuthorization("DocumentModule");
  admin.MapGet("/acknowledgement-options",Options);admin.MapGet("/{id:guid}/acknowledgements",Report);admin.MapPost("/{id:guid}/acknowledgements",Distribute);admin.MapPost("/{id:guid}/audiences/{audienceId:guid}/remove",Remove);
  // Área pessoal: a API nunca recebe o destinatário do cliente; sempre usa o titular autenticado.
  var self=app.MapGroup("/api/v1/auth/document-acknowledgements").RequireAuthorization();self.MapGet("",Mine);self.MapPost("/{id:guid}/view",View);self.MapPost("/{id:guid}/confirm",Confirm);self.MapGet("/{id:guid}/file",Download);
 }
 private static async Task<IResult> Options(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";
  var users=await (from u in db.UserAccounts.AsNoTracking() where u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id) orderby u.FullName select new{u.Id,u.FullName,u.CorporateEmail,u.DepartmentId}).Take(2001).ToListAsync(ct);
  var departments=await db.Departments.AsNoTracking().OrderBy(d=>d.Name).Select(d=>new{d.Id,d.Name}).ToListAsync(ct);return Results.Ok(new{users=users.Take(2000),departments,truncated=users.Count>2000});
 }
 private static async Task<IResult> Report(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  if(!await db.GovernanceDocuments.AnyAsync(d=>d.Id==id,ct))return Results.NotFound();h.Response.Headers.CacheControl="no-store";var today=Today();
  var current=await db.GovernanceDocumentVersions.AsNoTracking().SingleOrDefaultAsync(v=>v.DocumentId==id&&v.State=="Published",ct);
  var currentId=current?.Id??Guid.Empty;
  var q=from a in db.DocumentAcknowledgements.AsNoTracking() join v in db.GovernanceDocumentVersions on a.VersionId equals v.Id join audience in db.DocumentAudiences on a.AudienceId equals audience.Id join u in db.UserAccounts on a.UserId equals u.Id where v.DocumentId==id select new{a.Id,a.AudienceId,a.VersionId,a.UserId,a.UserName,a.UserEmail,a.DueOn,a.State,a.ViewedAt,a.AcknowledgedAt,a.Statement,a.ClosureReason,a.CreatedAt,a.CreatedBy,a.Revision,versionNumber=v.Number,versionState=v.State,audienceActive=audience.Active,audienceRevision=audience.Revision,renewalDays=audience.DueDays,userStatus=u.Status.ToString()};
  var items=await q.OrderByDescending(x=>x.versionNumber).ThenBy(x=>x.UserName).ThenByDescending(x=>x.CreatedAt).Take(2001).ToListAsync(ct);
  var counts=await q.Where(x=>x.VersionId==currentId).GroupBy(x=>x.State).Select(g=>new{state=g.Key,count=g.Count()}).ToListAsync(ct);
  var pending=counts.Where(x=>x.state=="Pending").Sum(x=>x.count);var acknowledged=counts.Where(x=>x.state=="Acknowledged").Sum(x=>x.count);var overdue=await q.CountAsync(x=>x.VersionId==currentId&&x.State=="Pending"&&x.DueOn<today,ct);
  return Results.Ok(new{items=items.Take(2000),truncated=items.Count>2000,today,currentVersion=current==null?null:new{current.Id,current.Number,current.Title},summary=new{pending,acknowledged,overdue,total=pending+acknowledged,completion=pending+acknowledged==0?(double?)null:Math.Round(100.0*acknowledged/(pending+acknowledged),1)}});
 }
 private static async Task<IResult> Distribute(Guid id,DocumentDistributionInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var reason=input.Reason?.Trim()??"";var selected=input.UserIds?.Distinct().ToArray()??[];
  if(reason.Length is <1 or >1000||input.DueDays is <1 or >365||selected.Length>2000||input.DepartmentId.HasValue&&selected.Length>0||!input.DepartmentId.HasValue&&selected.Length==0)return Bad("Escolha usuários ou um departamento, prazo de 1 a 365 dias e justificativa de até 1000 caracteres.");
  await using var tx=await db.Database.BeginTransactionAsync(ct);if(await LockDocument(id,db,ct)==null)return Results.NotFound();
  var v=await db.GovernanceDocumentVersions.SingleOrDefaultAsync(v=>v.Id==input.VersionId&&v.DocumentId==id&&v.State=="Published",ct);if(v==null)return Results.Conflict(new{message="A versão publicada mudou. Atualize os detalhes e selecione a publicação atual."});
  if(input.DepartmentId.HasValue&&!await db.Departments.AnyAsync(d=>d.Id==input.DepartmentId,ct))return Bad("Departamento não encontrado.");
  var users=await db.UserAccounts.Where(u=>u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id)&&(input.DepartmentId.HasValue?u.DepartmentId==input.DepartmentId.Value:selected.Contains(u.Id))).OrderBy(u=>u.Id).Take(2001).ToListAsync(ct);
  if(users.Count==0||users.Count>2000||!input.DepartmentId.HasValue&&users.Count!=selected.Length)return Bad("Selecione até 2000 usuários ativos com login. O departamento deve ter destinatários elegíveis.");
  var userIds=users.Select(u=>u.Id).ToArray();if(await db.DocumentAudiences.CountAsync(a=>a.DocumentId==id&&a.Active&&!userIds.Contains(a.UserId),ct)+users.Count>2000)return Bad("O documento comporta até 2000 destinatários ativos.");var audiences=await db.DocumentAudiences.Where(a=>a.DocumentId==id&&userIds.Contains(a.UserId)).ToListAsync(ct);var existing=await db.DocumentAcknowledgements.Where(a=>a.VersionId==v.Id&&(a.State=="Pending"||a.State=="Acknowledged")&&userIds.Contains(a.UserId)).Select(a=>a.UserId).ToListAsync(ct);var created=0;
  foreach(var u in users)
  {
   var audience=audiences.SingleOrDefault(a=>a.UserId==u.Id);if(audience==null){audience=new DocumentAudience(id,u.Id,input.DueDays,Actor(h));db.DocumentAudiences.Add(audience);}else audience.Configure(input.DueDays,true,Actor(h));
   if(existing.Contains(u.Id))continue;
   var ack=new DocumentAcknowledgement(audience.Id,v.Id,u.Id,u.FullName,u.CorporateEmail,Today().AddDays(input.DueDays),Actor(h));db.DocumentAcknowledgements.Add(ack);created++;
  }
  Audit(db,h,"DISTRIBUTE_DOCUMENT_SCIENCE",id,new{versionId=v.Id,v.Number,input.DueDays,input.DepartmentId,userIds,created,existing=existing.Count},reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{created,existing=existing.Count,message="Destinatários configurados. "+created+" nova(s) pendência(s); "+existing.Count+" registro(s) já vigente(s), sem alteração do prazo atual."});
 }
 private static async Task<IResult> Remove(Guid id,Guid audienceId,DocumentAudienceRemovalInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var reason=input.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Bad("Justifique a retirada em até 1000 caracteres.");await using var tx=await db.Database.BeginTransactionAsync(ct);if(await LockDocument(id,db,ct)==null)return Results.NotFound();var audience=await db.DocumentAudiences.SingleOrDefaultAsync(a=>a.Id==audienceId&&a.DocumentId==id,ct);if(audience==null)return Results.NotFound();if(audience.Revision!=input.Revision)return Results.Conflict(new{message="Destinatário alterado. Atualize o acompanhamento."});
  audience.Configure(audience.DueDays,false,Actor(h));var pending=await db.DocumentAcknowledgements.Where(a=>a.AudienceId==audienceId&&a.State=="Pending").ToListAsync(ct);foreach(var a in pending)a.Close("Cancelled",reason,Actor(h));Audit(db,h,"REMOVE_DOCUMENT_AUDIENCE",id,new{audienceId,audience.UserId,cancelled=pending.Select(a=>a.Id)},reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Destinatário retirado das próximas distribuições. Pendências canceladas; confirmações anteriores preservadas."});
 }
 // Chamado dentro da transação de publicação, depois do bloqueio do documento.
 public static async Task RenewOnPublication(GovernanceDocumentVersion version,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  await RetirePending(version.DocumentId,"Versão substituída pela publicação v"+version.Number,db,h,ct);
  var eligible=await (from a in db.DocumentAudiences join u in db.UserAccounts on a.UserId equals u.Id where a.DocumentId==version.DocumentId&&a.Active&&u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id) select new{audience=a,user=u}).ToListAsync(ct);
  foreach(var row in eligible)db.DocumentAcknowledgements.Add(new DocumentAcknowledgement(row.audience.Id,version.Id,row.user.Id,row.user.FullName,row.user.CorporateEmail,Today().AddDays(row.audience.DueDays),Actor(h)));
  if(eligible.Count>0)Audit(db,h,"RENEW_DOCUMENT_SCIENCE",version.DocumentId,new{versionId=version.Id,version.Number,count=eligible.Count},"Novas pendências criadas para a versão publicada");
 }
 public static async Task RetirePending(Guid documentId,string reason,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var pending=await (from a in db.DocumentAcknowledgements join v in db.GovernanceDocumentVersions on a.VersionId equals v.Id where v.DocumentId==documentId&&a.State=="Pending" select a).ToListAsync(ct);
  foreach(var a in pending)a.Close("Superseded",reason,Actor(h));if(pending.Count>0)Audit(db,h,"RETIRE_DOCUMENT_SCIENCE",documentId,new{ids=pending.Select(a=>a.Id)},reason);
 }
 private static async Task<IResult> Mine(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var uid=Account(h);if(uid==Guid.Empty)return Results.Unauthorized();h.Response.Headers.CacheControl="no-store";var today=Today();
  var q=from a in ForRecipient(db,uid).AsNoTracking() join v in db.GovernanceDocumentVersions on a.VersionId equals v.Id join d in db.GovernanceDocuments on v.DocumentId equals d.Id where a.UserId==uid select new{a.Id,a.VersionId,a.DueOn,a.State,a.ViewedAt,a.AcknowledgedAt,a.ClosureReason,a.CreatedAt,a.Revision,d.Code,d.Kind,v.Title,versionNumber=v.Number,versionState=v.State};
  var pending=await q.CountAsync(x=>x.State=="Pending",ct);var overdue=await q.CountAsync(x=>x.State=="Pending"&&x.DueOn<today,ct);var acknowledged=await q.CountAsync(x=>x.State=="Acknowledged",ct);var items=await q.OrderBy(x=>x.State=="Pending"?0:1).ThenBy(x=>x.DueOn).ThenByDescending(x=>x.CreatedAt).Take(2001).ToListAsync(ct);
  return Results.Ok(new{items=items.Take(2000),truncated=items.Count>2000,today,summary=new{pending,overdue,acknowledged}});
 }
 private static async Task<(DocumentAcknowledgement? Ack,GovernanceDocumentVersion? Version)> Own(Guid id,SgaDbContext db,HttpContext h,bool locked,CancellationToken ct)
 {
  var uid=Account(h);if(uid==Guid.Empty)return(null,null);var preliminary=await (from a in ForRecipient(db,uid).AsNoTracking() join v in db.GovernanceDocumentVersions on a.VersionId equals v.Id where a.Id==id select new{v.DocumentId}).SingleOrDefaultAsync(ct);if(preliminary==null)return(null,null);
  if(locked&&await LockDocument(preliminary.DocumentId,db,ct)==null)return(null,null);
  var ack=await ForRecipient(db,uid).SingleOrDefaultAsync(a=>a.Id==id,ct);if(ack==null)return(null,null);var version=await db.GovernanceDocumentVersions.SingleOrDefaultAsync(v=>v.Id==ack.VersionId,ct);return(ack,version);
 }
 private static async Task<IResult> View(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  await using var tx=await db.Database.BeginTransactionAsync(ct);var(ack,v)=await Own(id,db,h,true,ct);if(ack==null||v==null)return Results.NotFound();var canRead=CanRead(ack,v.State);
  if(canRead&&ack.ViewedAt==null){ack.View(Actor(h));Audit(db,h,"VIEW_ASSIGNED_DOCUMENT",ack.Id,new{ack.VersionId,ack.UserId,ack.ViewedAt},"Abertura do documento atribuído");await db.SaveChangesAsync(ct);}await tx.CommitAsync(ct);
  var file=canRead?await db.GovernanceDocumentFiles.AsNoTracking().Where(f=>f.VersionId==v.Id&&f.IsCurrent).Select(f=>new{f.Id,f.OriginalFileName,f.Size,f.Sha256}).SingleOrDefaultAsync(ct):null;
  h.Response.Headers.CacheControl="no-store";return Results.Ok(new{acknowledgement=ack,document=new{v.Id,v.Number,v.Title,v.Classification,v.EffectiveOn,v.ReviewOn,v.State,summary=canRead?v.Summary:"",officialUrl=canRead?v.OfficialUrl:""},file,canRead,canConfirm=CanConfirm(ack,Account(h),v.State),statement=DocumentAcknowledgement.StatementText});
 }
 private static async Task<IResult> Confirm(Guid id,DocumentScienceConfirmationInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  if(!input.Confirmed)return Bad("Marque a declaração de leitura e ciência para confirmar.");await using var tx=await db.Database.BeginTransactionAsync(ct);var(ack,v)=await Own(id,db,h,true,ct);if(ack==null||v==null)return Results.NotFound();if(ack.Revision!=input.Revision||!CanConfirm(ack,Account(h),v.State))return Results.Conflict(new{message="A ciência foi alterada, encerrada ou substituída. Atualize a sua lista."});
  ack.Confirm(Actor(h));Audit(db,h,"CONFIRM_DOCUMENT_SCIENCE",ack.Id,new{ack.VersionId,ack.UserId,ack.AcknowledgedAt,ack.Statement,ack.DueOn},"Confirmação pessoal de leitura e ciência da versão atribuída");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Ciência registrada para esta versão."});
 }
 private static async Task<IResult> Download(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var(ack,v)=await Own(id,db,h,false,ct);if(ack==null||v==null)return Results.NotFound();if(!CanRead(ack,v.State))return Results.Forbid();var f=await db.GovernanceDocumentFiles.AsNoTracking().SingleOrDefaultAsync(f=>f.VersionId==v.Id&&f.IsCurrent,ct);if(f==null)return Results.NotFound();
  if(f.Sha256!=BackupEvidenceFiles.Hash(f.Content)){Audit(db,h,"ASSIGNED_DOCUMENT_HASH_MISMATCH",ack.Id,new{f.Id,ack.VersionId},"Download bloqueado por divergência de integridade");await db.SaveChangesAsync(ct);return Results.Conflict(new{message="Divergência de integridade. Download bloqueado."});}
  Audit(db,h,"DOWNLOAD_ASSIGNED_DOCUMENT",ack.Id,new{f.Id,f.Sha256,ack.VersionId},"Download pessoal da versão atribuída");await db.SaveChangesAsync(ct);h.Response.Headers.CacheControl="no-store";h.Response.Headers["X-Content-Type-Options"]="nosniff";return Results.File(f.Content,"application/pdf","SGA-Ciencia-"+f.Id.ToString("N")+".pdf");
 }
}
