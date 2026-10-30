using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record MaintenanceCreate(Guid NotebookId,Guid TicketId,Guid AssetRevision,DateOnly StartedOn,DateOnly ExpectedOn,string? Defect);
public sealed record MaintenanceCommand(Guid Revision,string Action,string? Reason=null,string? Diagnosis=null,string? Provider=null,string? Work=null,string? Evidence=null,decimal Cost=0,DateOnly ServicedOn=default);
public static class AssetMaintenanceEndpoints
{
 public static IQueryable<AssetMaintenance> Open(SgaDbContext db)=>db.AssetMaintenances.Where(m=>m.State=="InProgress"||m.State=="AwaitingInspection");
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 private static IResult Bad(string s)=>Results.BadRequest(new{message=s});
 public static void MapAssetMaintenance(this WebApplication app){
  var g=app.MapGroup("/api/v1/notebooks/maintenance").RequireAuthorization("NotebookModule");
  g.AddEndpointFilter(async(context,next)=>{context.HttpContext.Response.Headers.CacheControl="no-store";return await next(context);});
  g.MapGet("",List);g.MapGet("/options",Options);g.MapPost("",Create);g.MapPost("/{id:guid}",Operate);
 }
 public static async Task<bool> CanOperate(SgaDbContext db,HttpContext h,ServiceTicket t,CancellationToken ct){var v=await TicketEndpoints.Viewer(db,h,ct);return v!=null&&ModuleAccessEndpoints.Has(h,"Notebooks")&&ModuleAccessEndpoints.Has(h,"Tickets")&&TicketEndpoints.Operates(t,v)&&await TicketEndpoints.Visible(db,v,true).AnyAsync(x=>x.Id==t.Id,ct);}
 public static bool ActiveTicket(ServiceTicket t)=>t.State is "InProgress" or "Pending" && t.AssignedUserId.HasValue;
 private static void Audit(SgaDbContext db,HttpContext h,Notebook n,AssetMaintenance m,ServiceTicket t,string action,string reason){
  db.AuditEvents.Add(new AuditEvent(Actor(h),"ASSET_MAINTENANCE_"+action,"AssetMaintenance",m.Id.ToString(),null,JsonSerializer.Serialize(m),description:reason));
  db.AuditEvents.Add(new AuditEvent(Actor(h),"MAINTENANCE_"+action,"Notebook",n.Id.ToString(),null,JsonSerializer.Serialize(new{maintenanceId=m.Id,m.State,n.Status,m.Cost}),description:reason));
  db.TicketEntries.Add(new TicketEntry(t.Id,"ASSET_MAINTENANCE",n.AssetTag+" · "+action+" · manutenção "+m.Id+". Consulte Patrimônio para detalhes técnicos e financeiros.",true,Actor(h)));t.Change(Actor(h));n.Change(Actor(h));
 }
 public static async Task<IResult> Options(Guid? ticketId,SgaDbContext db,HttpContext h,CancellationToken ct){
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();if(!ModuleAccessEndpoints.Has(h,"Tickets"))return Results.Forbid();
  var tickets=TicketEndpoints.Visible(db,v,true).Where(t=>(v.Admin||v.Agent&&t.DepartmentId==v.DepartmentId)&&(t.State=="InProgress"||t.State=="Pending")&&t.AssignedUserId!=null&&db.UserAccounts.Any(u=>u.Id==t.AssignedUserId&&u.Status==SGA.Domain.Enums.UserStatus.Active));
  if(ticketId.HasValue)tickets=tickets.Where(t=>t.Id==ticketId);
  var rows=await tickets.AsNoTracking().OrderByDescending(t=>t.CreatedAt).Select(t=>new{t.Id,t.Code,t.Title}).Take(200).ToListAsync(ct);
  var units=await db.Notebooks.AsNoTracking().Where(n=>(n.Status=="Available"||n.Status=="Maintenance")&&!Open(db).Any(m=>m.NotebookId==n.Id)&&!db.NotebookCustodies.Any(c=>c.NotebookId==n.Id&&c.ReturnedOn==null)&&!db.TicketEquipmentAllocations.Any(a=>a.NotebookId==n.Id&&a.State=="Reserved")).OrderBy(n=>n.AssetTag).Select(n=>new{n.Id,n.AssetTag,n.Model,n.Revision}).Take(1000).ToListAsync(ct);
  return Results.Ok(new{tickets=rows,units,today=TicketHrEndpoints.Today(),limits="Até 200 chamados e 1000 ativos. A disponibilidade e as conferências são verificadas na gravação."});
 }
 public static async Task<IResult> List(Guid? notebookId,Guid? ticketId,string? state,int? page,SgaDbContext db,HttpContext h,CancellationToken ct){
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();
  var q=db.AssetMaintenances.AsNoTracking();if(notebookId.HasValue)q=q.Where(m=>m.NotebookId==notebookId);
  if(ticketId.HasValue){if(!ModuleAccessEndpoints.Has(h,"Tickets")||!await TicketEndpoints.Visible(db,v,true).AnyAsync(t=>t.Id==ticketId,ct))return Results.NotFound();q=q.Where(m=>m.TicketId==ticketId);}
  var today=TicketHrEndpoints.Today();var total=await q.CountAsync(ct);var active=await q.CountAsync(m=>m.State=="InProgress"||m.State=="AwaitingInspection",ct);var waiting=await q.CountAsync(m=>m.State=="AwaitingInspection",ct);var late=await q.CountAsync(m=>(m.State=="InProgress"||m.State=="AwaitingInspection")&&m.ExpectedOn<today,ct);var cost=await q.SumAsync(m=>(decimal?)m.Cost,ct)??0;
  var distribution=await q.GroupBy(m=>m.NotebookId).Select(g=>new{notebookId=g.Key,count=g.Count(),cost=g.Sum(m=>m.Cost)}).OrderByDescending(x=>x.cost).ThenByDescending(x=>x.count).Take(5).ToListAsync(ct);
  var ids=distribution.Select(x=>x.notebookId).ToArray();var names=await db.Notebooks.Where(n=>ids.Contains(n.Id)).Select(n=>new{n.Id,n.AssetTag}).ToDictionaryAsync(n=>n.Id,n=>n.AssetTag,ct);
  if(!string.IsNullOrEmpty(state)){if(!new[]{"InProgress","AwaitingInspection","Completed","Cancelled"}.Contains(state))return Bad("Filtro de manutenção inválido.");q=q.Where(m=>m.State==state);}
  var filtered=await q.CountAsync(ct);var number=Math.Clamp(page??1,1,100000);var items=await q.OrderByDescending(m=>m.CreatedAt).ThenBy(m=>m.Id).Skip((number-1)*20).Take(20).Select(m=>new{maintenance=m,assetTag=db.Notebooks.Where(n=>n.Id==m.NotebookId).Select(n=>n.AssetTag).FirstOrDefault(),owner=db.UserAccounts.Where(u=>u.Id==m.OwnerUserId).Select(u=>u.FullName).FirstOrDefault(),reviewer=db.UserAccounts.Where(u=>u.Id==m.ReviewedBy).Select(u=>u.FullName).FirstOrDefault(),canOperate=ModuleAccessEndpoints.Has(h,"Tickets")&&TicketEndpoints.Visible(db,v,true).Any(t=>t.Id==m.TicketId&&(v.Admin||v.Agent&&t.DepartmentId==v.DepartmentId)),ticketCode=ModuleAccessEndpoints.Has(h,"Tickets")?TicketEndpoints.Visible(db,v,true).Where(t=>t.Id==m.TicketId).Select(t=>t.Code).FirstOrDefault():null}).ToListAsync(ct);
  return Results.Ok(new{items,canStart=ModuleAccessEndpoints.Has(h,"Tickets")&&(v.Admin||v.Agent),distribution=distribution.Select(x=>new{x.notebookId,x.count,x.cost,assetTag=names.GetValueOrDefault(x.notebookId)}),summary=new{total,active,waiting,late,cost},filtered,page=number,viewerId=v.Id,today});
 }
 public static async Task<IResult> Create(MaintenanceCreate i,SgaDbContext db,HttpContext h,CancellationToken ct){
  await using var tx=await db.Database.BeginTransactionAsync(ct);
  var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={i.TicketId} FOR UPDATE").SingleOrDefaultAsync(ct);
  if(t==null||!await CanOperate(db,h,t,ct))return Results.NotFound();if(!ActiveTicket(t)||!await db.UserAccounts.AnyAsync(u=>u.Id==t.AssignedUserId&&u.Status==SGA.Domain.Enums.UserStatus.Active,ct))return Bad("Inicie o atendimento do chamado e atribua um responsável antes da manutenção.");
  var n=await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\"={i.NotebookId} FOR UPDATE").SingleOrDefaultAsync(ct);if(n==null)return Results.NotFound();
  if(n.Revision!=i.AssetRevision)return Results.Conflict(new{message="Ativo alterado. Atualize a seleção."});
  if(n.Status is not ("Available" or "Maintenance")||await Open(db).AnyAsync(m=>m.NotebookId==n.Id,ct)||await db.NotebookCustodies.AnyAsync(c=>c.NotebookId==n.Id&&c.ReturnedOn==null,ct)||await db.TicketEquipmentAllocations.AnyAsync(a=>a.NotebookId==n.Id&&a.State=="Reserved",ct))return Bad("Devolva o ativo e encerre reservas antes de iniciar uma única manutenção.");
  var lastReturn=await db.NotebookCustodies.Where(c=>c.NotebookId==n.Id&&c.ReturnedOn!=null).MaxAsync(c=>c.ReturnedOn,ct);
  var lastReview=await db.AssetMaintenances.Where(m=>m.NotebookId==n.Id&&m.State=="Completed").MaxAsync(m=>m.ReviewedAt,ct);
  if(lastReturn>i.StartedOn||lastReview.HasValue&&DateOnly.FromDateTime(lastReview.Value.UtcDateTime.AddHours(-3))>i.StartedOn)return Bad("O início não pode anteceder a última devolução ou a conferência da manutenção anterior.");
  if(await EquipmentRecoveryEndpoints.HoldForRelease(db,n.Id,ct)||await EquipmentRecoveryEndpoints.PreservationRequired(db,n.Id,ct))return Bad("Conclua as conferências de devolução e respeite a preservação das informações antes da manutenção.");
  try{var viewer=await TicketEndpoints.Viewer(db,h,ct);var m=new AssetMaintenance(n.Id,t.Id,viewer!.Id,i.StartedOn,i.ExpectedOn,i.Defect??"",Actor(h),TicketHrEndpoints.Today());db.AssetMaintenances.Add(m);n.Update(n.Manufacturer,n.Model,n.Hostname,n.Notes,"Maintenance",Actor(h));Audit(db,h,n,m,t,"START","Manutenção vinculada ao chamado; ativo indisponível.");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{m.Id});}catch(ArgumentException e){return Bad(e.Message);}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Já existe manutenção aberta para este ativo."});}
 }
 public static async Task<IResult> Operate(Guid id,MaintenanceCommand i,SgaDbContext db,HttpContext h,CancellationToken ct){
  var ticketId=await db.AssetMaintenances.Where(m=>m.Id==id).Select(m=>(Guid?)m.TicketId).SingleOrDefaultAsync(ct);if(ticketId==null)return Results.NotFound();
  await using var tx=await db.Database.BeginTransactionAsync(ct);var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={ticketId.Value} FOR UPDATE").SingleAsync(ct);
  if(!await CanOperate(db,h,t,ct))return Results.NotFound();if(!ActiveTicket(t)||!await db.UserAccounts.AnyAsync(u=>u.Id==t.AssignedUserId&&u.Status==SGA.Domain.Enums.UserStatus.Active,ct))return Bad("Reabra/inicie o chamado e atribua um responsável antes de tratar a manutenção.");
  var m=await db.AssetMaintenances.SingleAsync(m=>m.Id==id,ct);await EquipmentRecoveryEndpoints.LockProtectionUsers(db,m.NotebookId,ct);
  var n=await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\"={m.NotebookId} FOR UPDATE").SingleAsync(ct);
  if(m.Revision!=i.Revision)return Results.Conflict(new{message="Manutenção alterada. Atualize os detalhes."});var v=await TicketEndpoints.Viewer(db,h,ct);var actor=Actor(h);
  try{switch(i.Action){
   case "assign":m.Assign(v!.Id,i.Reason??"",actor);break;
   case "submit":m.Submit(i.Diagnosis??"",i.Provider??"",i.Work??"",i.Evidence??"",i.Cost,i.ServicedOn,v!.Id,actor,TicketHrEndpoints.Today());break;
   case "approve":
    if(n.Status!="Maintenance"||await db.NotebookCustodies.AnyAsync(c=>c.NotebookId==n.Id&&c.ReturnedOn==null,ct)||await db.TicketEquipmentAllocations.AnyAsync(a=>a.NotebookId==n.Id&&a.State=="Reserved",ct))return Bad("O ativo precisa estar em manutenção, sem custódia e sem reserva.");
    await EquipmentRecoveryEndpoints.LockPolicies(db,n.Id,ct);if(await EquipmentRecoveryEndpoints.HoldForRelease(db,n.Id,ct)||await EquipmentRecoveryEndpoints.PreservationRequired(db,n.Id,ct))return Bad("Há conferências de segurança ou preservação pendentes.");
    m.Inspect(true,v!.Id,i.Reason??"",actor);n.Update(n.Manufacturer,n.Model,n.Hostname,n.Notes,"Available",actor);await EquipmentRecoveryEndpoints.MarkReleased(db,n.Id,v.Id,actor,ct);break;
   case "reject":m.Inspect(false,v!.Id,i.Reason??"",actor);break;
   case "cancel":if(v!.Id!=m.OwnerUserId&&!v.Admin)return Results.Forbid();m.Cancel(i.Reason??"",actor);break;
   default:return Bad("Ação de manutenção inválida.");
  }Audit(db,h,n,m,t,i.Action.ToUpperInvariant(),i.Action=="submit"?"Serviço registrado para conferência independente.":i.Reason??"");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Manutenção atualizada. A disponibilidade depende da conferência aprovada."});}catch(ArgumentException e){return Bad(e.Message);}catch(DbUpdateConcurrencyException){return Results.Conflict(new{message="Registro alterado. Atualize; nenhuma alteração parcial foi confirmada."});}
 }
}
