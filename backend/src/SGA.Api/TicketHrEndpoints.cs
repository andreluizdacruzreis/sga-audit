using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record HrApplyInput(Guid Revision,string? Reason,string? ConfirmationEmail,string? ExpectedVersion);
public sealed record ResumeHrInput(string? Reason,string? ConfirmationEmail);
public static class TicketHrEndpoints
{
 public static void MapTicketHr(this WebApplication app)=>app.MapPost("/api/v1/users/{id:guid}/resume-hr",Resume).RequireAuthorization("AccessModule");
 public static DateOnly Today()=>DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow,TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo")).Date);
 public static bool Authorized(TicketCategory c,TicketViewer v)=>c.HrAction!="None"&&c.DepartmentId.HasValue&&(v.Admin||v.Agent&&v.DepartmentId==c.DepartmentId);
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 private static IQueryable<AccessRequest> OpenRequests(SgaDbContext db,Guid id)=>db.AccessRequests.Where(x=>x.TargetUserId==id&&(x.Status==AccessRequestStatus.Draft||x.Status==AccessRequestStatus.PendingApproval||x.Status==AccessRequestStatus.Approved));
 private static async Task<bool> Administrator(SgaDbContext db,Guid id,CancellationToken ct)=>await (from l in db.Users join ur in db.UserRoles on l.Id equals ur.UserId join r in db.Roles on ur.RoleId equals r.Id where l.UserAccountId==id&&r.Name=="SGA.Admin" select l.Id).AnyAsync(ct);
 public static bool StatusMatches(string action,UserStatus status)=>action=="Offboarding"?status==UserStatus.Inactive:status is UserStatus.Suspended or UserStatus.Inactive;
 public static async Task<bool> Consistent(SgaDbContext db,TicketHrMovement m,CancellationToken ct)=>m.State=="Applied"&&
  await db.UserAccounts.AnyAsync(u=>u.Id==m.EmployeeId&&(m.Action=="Offboarding"?u.Status==UserStatus.Inactive:u.Status==UserStatus.Suspended||u.Status==UserStatus.Inactive),ct)&&
  !await db.UserAccesses.AnyAsync(a=>a.UserId==m.EmployeeId&&(a.IsActive||m.Action=="Offboarding"&&a.IsSuspended),ct)&&!await OpenRequests(db,m.EmployeeId).AnyAsync(ct);
 public static async Task Prepare(SgaDbContext db,ServiceTicket t,TicketCategory c,TicketCreateInput input,TicketViewer v,string actor,CancellationToken ct)
 {
  if(c.AccessOnboarding)return;
  if(c.HrAction=="None") {if(input.EmployeeId.HasValue||input.EffectiveDate.HasValue||input.LeaveEndDate.HasValue)throw new ArgumentException("Dados de RH exigem categoria própria.");return;}
  if(!Authorized(c,v))throw new ArgumentException("A categoria de RH exige permissão de Chamados no departamento responsável ou administração.");
  if(!input.EmployeeId.HasValue||!input.EffectiveDate.HasValue)throw new ArgumentException("Selecione o colaborador e informe a data efetiva definida pelo RH.");
  var u=await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==input.EmployeeId,ct)??throw new ArgumentException("Colaborador não encontrado.");
  if(u.Id==v.Id||await Administrator(db,u.Id,ct))throw new ArgumentException("Não é permitido executar este fluxo para a própria conta ou conta administradora.");
  if(c.HrAction=="Leave"&&u.Status!=UserStatus.Active)throw new ArgumentException("Férias/afastamento exigem colaborador ativo na abertura.");
  db.TicketHrMovements.Add(new TicketHrMovement(t.Id,u,c.HrAction,input.EffectiveDate.Value,input.LeaveEndDate,actor));
 }
 public static async Task<IResult> Employees(Guid categoryId,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();
  var c=await db.TicketCategories.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==categoryId&&x.Active,ct);if(c==null||!Authorized(c,v))return Results.NotFound();
  var search=h.Request.Query["search"].ToString().Trim().ToLowerInvariant();if(search.Length>180)return Results.BadRequest(new{message="Pesquise com até 180 caracteres."});
  var q=db.UserAccounts.AsNoTracking().Where(u=>u.Id!=v.Id&&(c.HrAction!="Leave"||u.Status==UserStatus.Active)&&!db.Users.Any(l=>l.UserAccountId==u.Id&&db.UserRoles.Any(ur=>ur.UserId==l.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="SGA.Admin"))));
  if(search!="")q=q.Where(u=>u.FullName.ToLower().Contains(search)||u.CorporateEmail.ToLower().Contains(search)||u.EmployeeNumber.ToLower().Contains(search));
  var users=await q.OrderBy(x=>x.FullName).ThenBy(x=>x.Id).Take(201).Select(x=>new{x.Id,x.FullName,x.CorporateEmail,x.EmployeeNumber,status=x.Status.ToString()}).ToListAsync(ct);
  return Results.Ok(new{users=users.Take(200),truncated=users.Count>200});
 }
 private static string Version(ServiceTicket t,TicketHrMovement m,UserAccount u,string? stamp,List<UserAccess> accesses,List<AccessRequest> requests)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{
  ticketRevision=t.Revision,movementRevision=m.Revision,u.Status,u.UpdatedAt,u.CorporateEmail,stamp,accesses=accesses.OrderBy(x=>x.Id).Select(x=>new{x.Id,x.IsActive,x.IsSuspended,x.UpdatedAt}),requests=requests.OrderBy(x=>x.Id).Select(x=>new{x.Id,x.Status,x.UpdatedAt})}))));
 private static async Task<string?> Block(SgaDbContext db,ServiceTicket t,TicketHrMovement m,UserAccount u,TicketViewer v,CancellationToken ct)
 {
  if(m.State=="Cancelled")return "Aviso cancelado.";
  if(u.Id==v.Id||await Administrator(db,u.Id,ct))return "A própria conta e contas administradoras não podem ser alteradas neste fluxo.";
  if(t.State is not ("InProgress" or "Pending"))return "Inicie o atendimento antes de executar. Chamados concluídos precisam ser reabertos.";
  if(!t.AssignedUserId.HasValue||!await db.UserAccounts.AnyAsync(x=>x.Id==t.AssignedUserId&&x.Status==UserStatus.Active,ct))return "Defina um responsável ativo para a tratativa.";
  try{m.ValidateDate(Today());}catch(ArgumentException e){return e.Message;}
  if(m.Action=="Leave"&&m.State!="Applied"&&u.Status!=UserStatus.Active)return "O colaborador precisa estar ativo para iniciar férias/afastamento.";
  return null;
 }
 public static async Task<IResult> Preview(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
  var t=await db.ServiceTickets.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(t==null||!TicketEndpoints.Operates(t,v))return Results.NotFound();
  var m=await db.TicketHrMovements.AsNoTracking().SingleOrDefaultAsync(x=>x.TicketId==id,ct);if(m==null||m.Action=="Offboarding"&&m.EmployeeId==v.Id)return Results.NotFound();
  var u=await db.UserAccounts.AsNoTracking().SingleAsync(x=>x.Id==m.EmployeeId,ct);var l=await db.Users.AsNoTracking().SingleOrDefaultAsync(x=>x.UserAccountId==u.Id,ct);
  var accesses=await db.UserAccesses.AsNoTracking().Where(x=>x.UserId==u.Id&&(x.IsActive||x.IsSuspended)).ToListAsync(ct);var requests=await OpenRequests(db,u.Id).AsNoTracking().ToListAsync(ct);
  var block=await Block(db,t,m,u,v,ct);var consistent=await Consistent(db,m,ct);var version=Version(t,m,u,l?.SecurityStamp,accesses,requests);await tx.CommitAsync(ct);
  return Results.Ok(new{movement=m,u.FullName,u.CorporateEmail,status=u.Status.ToString(),revision=t.Revision,expectedVersion=version,blockReason=block,canApply=block==null,consistent,activeAccesses=accesses.Count(x=>x.IsActive),suspendedAccesses=accesses.Count(x=>x.IsSuspended),openRequests=requests.Count,today=Today()});
 }
 public static async Task<IResult> Apply(Guid id,HrApplyInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Results.BadRequest(new{message="Justifique a execução em até 1000 caracteres."});
  await using var tx=await db.Database.BeginTransactionAsync(ct);
  var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);if(t==null||!TicketEndpoints.Operates(t,v))return Results.NotFound();
  var m=await db.TicketHrMovements.SingleOrDefaultAsync(x=>x.TicketId==id,ct);if(m==null||m.Action=="Offboarding"&&m.EmployeeId==v.Id)return Results.NotFound();
  var u=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={m.EmployeeId} FOR UPDATE").SingleAsync(ct);
  if(t.Revision!=i.Revision)return Results.Conflict(new{message="Chamado alterado. Atualize a prévia."});
  var block=await Block(db,t,m,u,v,ct);if(block!=null)return Results.BadRequest(new{message=block});
  if(!string.Equals(i.ConfirmationEmail?.Trim(),u.CorporateEmail,StringComparison.OrdinalIgnoreCase))return Results.BadRequest(new{message="Confirme o e-mail do colaborador apresentado na prévia."});
  var login=await db.Users.SingleOrDefaultAsync(x=>x.UserAccountId==u.Id,ct);
  var accesses=await db.UserAccesses.FromSqlInterpolated($"SELECT * FROM sga.user_accesses WHERE \"UserId\"={u.Id} AND (\"IsActive\" OR \"IsSuspended\") FOR UPDATE").ToListAsync(ct);
  var requests=await OpenRequests(db,u.Id).ToListAsync(ct);
  if(i.ExpectedVersion!=Version(t,m,u,login?.SecurityStamp,accesses,requests))return Results.Conflict(new{message="Dados alterados após a prévia. Confira novamente antes de executar."});
  if(await Consistent(db,m,ct))return Results.Ok(new{message="Execução já registrada; estado consistente. Nenhuma alteração duplicada."});
  var actor=Actor(h);var previous=u.Status.ToString();
  try{if(m.Action=="Offboarding")u.Deactivate(actor);else if(u.Status==UserStatus.Active)u.Suspend(actor);else if(u.Status!=UserStatus.Suspended)return Results.BadRequest(new{message="O colaborador não está em condição de suspensão."});}
  catch(InvalidOperationException e){return Results.BadRequest(new{message=e.Message});}
  foreach(var a in accesses){var before=JsonSerializer.Serialize(new{a.IsActive,a.IsSuspended});if(m.Action=="Offboarding")a.Revoke(actor);else a.Suspend(actor);db.AuditEvents.Add(new AuditEvent(actor,"HR_"+(m.Action=="Offboarding"?"REVOKE":"SUSPEND")+"_ACCESS",nameof(UserAccess),a.Id.ToString(),before,JsonSerializer.Serialize(new{a.IsActive,a.IsSuspended}),description:(t.Code+" · "+reason).Length>1000?(t.Code+" · "+reason)[..1000]:t.Code+" · "+reason));}
  foreach(var r in requests){var before=r.Status.ToString();r.CancelForOffboarding(actor);db.AuditEvents.Add(new AuditEvent(actor,"HR_CANCEL_ACCESS_REQUEST",nameof(AccessRequest),r.Id.ToString(),before,r.Status.ToString(),description:(t.Code+" · "+reason).Length>1000?(t.Code+" · "+reason)[..1000]:t.Code+" · "+reason));}
  if(login!=null){login.SecurityStamp=Guid.NewGuid().ToString();login.ConcurrencyStamp=Guid.NewGuid().ToString();var tokens=await db.AuthRefreshTokens.Where(x=>x.UserId==login.Id&&x.RevokedAt==null).ToListAsync(ct);foreach(var token in tokens)token.Revoke();}
  m.Applied(DateTimeOffset.UtcNow,accesses.Count,requests.Count,actor);if(m.Action=="Offboarding")await OffboardingChecklistEndpoints.SyncOnBlock(db,id,actor,ct);t.Change(actor);
  db.TicketEntries.Add(new TicketEntry(id,"HR_APPLIED",(m.Action=="Offboarding"?"Desligamento":"Férias/afastamento")+" aplicado no SGA: "+u.FullName+" · "+accesses.Count+" vínculos tratados. "+reason,true,actor));
  db.AuditEvents.Add(new AuditEvent(actor,"HR_APPLY",nameof(TicketHrMovement),m.Id.ToString(),JsonSerializer.Serialize(new{status=previous}),JsonSerializer.Serialize(new{m.TicketId,m.EmployeeId,m.Action,m.EffectiveDate,m.AppliedAt,status=u.Status.ToString(),accessIds=accesses.Select(x=>x.Id),requestIds=requests.Select(x=>x.Id)}),description:reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
  try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException){await tx.RollbackAsync(ct);return Results.Conflict(new{message="Execução concorrente detectada. Atualize a prévia; nenhuma alteração parcial foi confirmada."});}return Results.Ok(new{message="Status e acessos alterados no SGA. A tratativa pode ser concluída após a conferência."});
 }
 public static async Task<IResult> Resume(Guid id,ResumeHrInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Results.BadRequest(new{message="Justifique a retomada em até 1000 caracteres."});
  await using var tx=await db.Database.BeginTransactionAsync(ct);var u=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
  if(u==null)return Results.NotFound();if(u.Status!=UserStatus.Suspended)return Results.Conflict(new{message="O cadastro não está suspenso."});
  if(!string.Equals(i.ConfirmationEmail?.Trim(),u.CorporateEmail,StringComparison.OrdinalIgnoreCase))return Results.BadRequest(new{message="Confirme o e-mail do colaborador."});
  var latest=await db.TicketHrMovements.Where(x=>x.EmployeeId==id&&x.Action=="Leave"&&x.State=="Applied").OrderByDescending(x=>x.AppliedAt).FirstOrDefaultAsync(ct);
  if(latest!=null&&!await db.ServiceTickets.AnyAsync(t=>t.Id==latest.TicketId&&(t.State=="Resolved"||t.State=="Closed"),ct))return Results.Conflict(new{message="Conclua a tratativa do aviso de RH antes da retomada."});
  if(latest?.LeaveEndDate is DateOnly end&&Today()<=end)return Results.BadRequest(new{message="A retomada fica disponível após o último dia do período informado pelo RH."});
  var actor=Actor(h);var accesses=await db.UserAccesses.Where(x=>x.UserId==id&&x.IsSuspended).ToListAsync(ct);var resumed=new List<Guid>();
  foreach(var a in accesses){if((a.EndDate==null||a.EndDate>=Today())&&await db.Assets.AnyAsync(x=>x.Id==a.AssetId&&x.IsActive,ct)&&await db.AccessProfiles.AnyAsync(x=>x.Id==a.ProfileId&&x.IsActive,ct)){a.Resume(actor);resumed.Add(a.Id);db.AuditEvents.Add(new AuditEvent(actor,"HR_RESUME_ACCESS",nameof(UserAccess),a.Id.ToString(),null,JsonSerializer.Serialize(new{a.IsActive,a.IsSuspended}),description:reason));}}
  u.Activate(actor);db.AuditEvents.Add(new AuditEvent(actor,"HR_RESUME_USER",nameof(UserAccount),id.ToString(),JsonSerializer.Serialize(new{status="Suspended"}),JsonSerializer.Serialize(new{status="Active",movementId=latest?.Id,sourceTicketId=latest?.TicketId,resumedAccesses=resumed,stillSuspended=accesses.Count-resumed.Count}),description:reason+" · vínculos retomados: "+resumed.Count,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
  await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Retomada autorizada registrada. Apenas vínculos suspensos, válidos e com sistema/perfil ativos foram retomados.",resumed=resumed.Count,remaining=accesses.Count-resumed.Count});
 }
}
