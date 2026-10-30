using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
using System.Text.Json;
namespace SGA.Api;
public sealed record EscalationManagerInput(Guid DepartmentId,Guid? ManagerUserId,Guid? PreviousManagerUserId,DateTimeOffset? ExpectedUpdatedAt,string? Reason);
public static class TicketSlaAlertEndpoints
{
 public static IQueryable<TicketSlaAlert> Scope(SgaDbContext db,TicketViewer v)=>from a in db.TicketSlaAlerts join t in db.ServiceTickets on a.TicketId equals t.Id where v.Admin||v.Agent&&t.DepartmentId==v.DepartmentId select a;
 public static IQueryable<TicketSlaAlert> Current(SgaDbContext db,IQueryable<TicketSlaAlert> source)=>source.Where(a=>a.Active&&db.ServiceTickets.Any(t=>t.Id==a.TicketId&&t.SlaAlertsEnabled&&t.SlaAlertCycleId==a.CycleId&&t.State!="Resolved"&&t.State!="Closed"&&(a.Target=="Response"?t.FirstRespondedAt==null&&t.FirstResponseDueAt==a.DueAt:t.SlaPausedAt==null&&t.DueAt==a.DueAt)));
 public static void MapTicketSlaAlerts(this WebApplication app){
 var g=app.MapGroup("/api/v1/ticket-sla-alerts").RequireAuthorization("TicketModule");g.AddEndpointFilter(async(c,n)=>{c.HttpContext.Response.Headers.CacheControl="no-store";return await n(c);});
 g.MapGet("",List);
 g.MapGet("/summary",async(SgaDbContext db,HttpContext h,CancellationToken ct)=>{var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();var q=Current(db,Scope(db,v));return Results.Ok(new{unread=await q.CountAsync(a=>db.TicketSlaDeliveries.Any(d=>d.AlertId==a.Id&&d.UserId==v.Id&&d.Stage==a.Stage&&d.WithdrawnAt==null&&d.ReadAt==null),ct),now=DateTimeOffset.UtcNow});});
 g.MapPost("/deliveries/{id:guid}/read",Read);
 g.MapPost("/scan",async(TicketSlaAlertRunner runner,SgaDbContext db,HttpContext h,CancellationToken ct)=>{var result=await runner.Run(ct);db.AuditEvents.Add(new AuditEvent(h.User.Identity?.Name??"unknown","REQUEST_TICKET_SLA_SCAN","TicketSlaMonitor","1",null,JsonSerializer.Serialize(result),description:"Varredura manual solicitada por administrador",ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));await db.SaveChangesAsync(ct);return Results.Ok(result);}).RequireAuthorization("SgaAdmin");
 g.MapGet("/contacts",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{departments=await db.Departments.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.ManagerUserId,x.UpdatedAt}).ToListAsync(ct),users=await TicketSlaAlertRunner.EligiblePeople(db).ToListAsync(ct)})).RequireAuthorization("SgaAdmin");
 g.MapPost("/contacts",SaveManager).RequireAuthorization("SgaAdmin");
 }
 private static async Task<IResult> List(SgaDbContext db,HttpContext h,CancellationToken ct){
 var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();
 var stage=h.Request.Query["stage"].ToString();var search=h.Request.Query["search"].ToString().Trim().ToLowerInvariant();bool mine=h.Request.Query["mine"]=="true",history=h.Request.Query["history"]=="true";
 if(search.Length>180||stage!=""&&!new[]{"Risk","Overdue","Escalated"}.Contains(stage))return Results.BadRequest(new{message="Filtros inválidos."});
 var scope=Scope(db,v).AsNoTracking();var current=Current(db,scope);var q=history?scope:current;
 if(mine)q=q.Where(a=>db.TicketSlaDeliveries.Any(d=>d.AlertId==a.Id&&d.UserId==v.Id&&d.Stage==a.Stage&&d.WithdrawnAt==null));
 if(stage!="")q=q.Where(a=>a.Stage==stage);if(search!="")q=q.Where(a=>db.ServiceTickets.Any(t=>t.Id==a.TicketId&&(t.Title.ToLower().Contains(search)||t.Code.ToLower().Contains(search))));
 var active=Current(db,q);var risk=await active.CountAsync(a=>a.Stage=="Risk",ct);var overdue=await active.CountAsync(a=>a.Stage=="Overdue",ct);var escalated=await active.CountAsync(a=>a.Stage=="Escalated",ct);var unread=await active.CountAsync(a=>db.TicketSlaDeliveries.Any(d=>d.AlertId==a.Id&&d.UserId==v.Id&&d.Stage==a.Stage&&d.WithdrawnAt==null&&d.ReadAt==null),ct);var routingIssues=await active.CountAsync(a=>a.RecipientIssues!="",ct);
 var total=await q.CountAsync(ct);var pages=Math.Max(1,(int)Math.Ceiling(total/50.0));var page=Math.Clamp(int.TryParse(h.Request.Query["page"],out var n)?n:1,1,pages);
 var items=await(from a in q join t in db.ServiceTickets on a.TicketId equals t.Id join dept in db.Departments on t.DepartmentId equals dept.Id orderby a.Active descending,a.StageReachedAt descending,a.Id select new{a.Id,a.TicketId,t.Code,t.Title,department=dept.Name,a.Target,a.Stage,a.DueAt,a.RaisedAt,a.StageReachedAt,active=current.Any(c=>c.Id==a.Id),a.ClosedAt,a.CloseReason,a.RecipientIssues,a.CurrentRecipients,notificationId=db.TicketSlaDeliveries.Where(d=>d.AlertId==a.Id&&d.Stage==a.Stage&&d.UserId==v.Id&&d.WithdrawnAt==null).Select(d=>(Guid?)d.Id).FirstOrDefault(),readAt=db.TicketSlaDeliveries.Where(d=>d.AlertId==a.Id&&d.Stage==a.Stage&&d.UserId==v.Id&&d.WithdrawnAt==null).Select(d=>d.ReadAt).FirstOrDefault()}).Skip((page-1)*50).Take(50).ToListAsync(ct);
 var monitor=await db.TicketSlaMonitors.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==1,ct);return Results.Ok(new{items,page,pages,total,now=DateTimeOffset.UtcNow,monitor,summary=new{risk,overdue,escalated,unread,routingIssues}});
 }
 private static async Task<IResult> Read(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct){
 var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();await using var tx=await db.Database.BeginTransactionAsync(ct);
 var d=await db.TicketSlaDeliveries.FromSqlInterpolated($"SELECT * FROM sga.ticket_sla_deliveries WHERE \"Id\"={id} AND \"UserId\"={v.Id} FOR UPDATE").SingleOrDefaultAsync(ct);if(d==null||d.WithdrawnAt!=null||!await Scope(db,v).AnyAsync(a=>a.Id==d.AlertId,ct))return Results.NotFound();
 if(d.ReadAt==null){d.MarkRead(DateTimeOffset.UtcNow);db.AuditEvents.Add(new AuditEvent(h.User.Identity?.Name??"unknown","READ_TICKET_SLA_NOTICE","TicketSlaAlert",d.AlertId.ToString(),null,JsonSerializer.Serialize(new{notificationId=d.Id,userId=v.Id,d.Stage,d.ReadAt}),description:"Leitura pessoal; não encerra alerta ou chamado",ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));await db.SaveChangesAsync(ct);}await tx.CommitAsync(ct);return Results.Ok(new{message="Aviso marcado como lido. O atendimento e o SLA continuam pendentes."});
 }
 private static async Task<IResult> SaveManager(EscalationManagerInput i,SgaDbContext db,HttpContext h,CancellationToken ct){
 if(string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Trim().Length>1000)return Results.BadRequest(new{message="Informe justificativa de até 1000 caracteres."});await using var tx=await db.Database.BeginTransactionAsync(ct);
 var dept=await db.Departments.FromSqlInterpolated($"SELECT * FROM sga.departments WHERE \"Id\"={i.DepartmentId} FOR UPDATE").SingleOrDefaultAsync(ct);if(dept==null)return Results.NotFound();if(dept.ManagerUserId!=i.PreviousManagerUserId||dept.UpdatedAt!=i.ExpectedUpdatedAt)return Results.Conflict(new{message="Departamento alterado. Atualize antes de salvar o gestor."});
 if(i.ManagerUserId.HasValue){var people=await TicketSlaAlertRunner.EligiblePeople(db,i.ManagerUserId,null,false).ToListAsync(ct);if(!people.Any(p=>p.Id==i.ManagerUserId&&(p.Admin||p.DepartmentId==dept.Id)))return Results.BadRequest(new{message="Gestor precisa estar ativo, com login liberado e acesso a Chamados do próprio departamento, ou ser administrador. O vínculo não concede permissões."});}
 var before=dept.ManagerUserId;var actor=h.User.Identity?.Name??"unknown";dept.SetServiceManager(i.ManagerUserId,actor);db.AuditEvents.Add(new AuditEvent(actor,"SET_DEPARTMENT_SLA_MANAGER","Department",dept.Id.ToString(),JsonSerializer.Serialize(new{managerUserId=before}),JsonSerializer.Serialize(new{dept.ManagerUserId}),description:i.Reason.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Gestor do departamento atualizado. Permissões existentes preservadas."});
 }
}
