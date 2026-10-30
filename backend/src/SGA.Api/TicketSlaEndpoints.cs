using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
using System.Text.Json;
namespace SGA.Api;
public sealed record TicketSlaInput(string? Name,Guid? DepartmentId,Guid? CategoryId,string? Priority,int ResponseMinutes,int ResolutionMinutes,bool Active,Guid Revision,string? Reason,Guid? CalendarId=null,bool AllowPause=false,bool AlertsEnabled=false,int WarningMinutes=60,int EscalationMinutes=30);
public static class TicketSlaEndpoints
{
 public static readonly string[] Priorities=["Low","Normal","High","Critical"];
 public static readonly string[] Levels=["Low","Medium","High"];
 public static object Matrix()=>Levels.SelectMany(i=>Levels.Select(u=>new{impact=i,urgency=u,priority=TicketSlaPolicy.Calculate(i,u)}));
 public static async Task<TicketSlaPolicy> SelectPolicy(SgaDbContext db,ServiceTicket t,string impact,string urgency,CancellationToken ct){
 var priority=TicketSlaPolicy.Calculate(impact,urgency);var dept=t.DepartmentId;var category=t.CategoryId;
 // Lock matching active definitions within the caller transaction until the snapshot is stored.
 var rows=await db.TicketSlaPolicies.FromSqlInterpolated($"SELECT * FROM sga.ticket_sla_policies WHERE \"Active\" AND \"Priority\"={priority} AND (\"ScopeKey\"='global' OR \"DepartmentId\"={dept} OR \"CategoryId\"={category}) FOR SHARE").ToListAsync(ct);
 return rows.OrderByDescending(x=>x.CategoryId.HasValue?2:x.DepartmentId.HasValue?1:0).FirstOrDefault()??throw new ArgumentException("Não existe SLA ativo para essa prioridade. Solicite a configuração ao administrador.");
 }
 public static async Task Apply(SgaDbContext db,ServiceTicket t,TicketSlaPolicy policy,string impact,string urgency,string actor,CancellationToken ct){
 TicketBusinessCalendar? calendar=null;
 if(policy.CalendarId.HasValue){calendar=await db.TicketBusinessCalendars.FromSqlInterpolated($"SELECT * FROM sga.ticket_business_calendars WHERE \"Id\"={policy.CalendarId.Value} FOR SHARE").SingleOrDefaultAsync(ct);if(calendar==null||!calendar.Active)throw new ArgumentException("O calendário da regra está inativo ou indisponível. Solicite ajuste ao administrador.");}
 t.ApplySla(policy,impact,urgency,actor,calendar);
 }
 public static object Snapshot(ServiceTicket t)=>new{t.Priority,t.Impact,t.Urgency,t.DueAt,t.FirstResponseDueAt,t.SlaPolicyId,t.SlaPolicyRevision,t.SlaPolicyName,t.SlaResponseMinutes,t.SlaResolutionMinutes,t.SlaAppliedAt,t.CalendarId,t.CalendarRevision,t.CalendarName,t.SlaAllowsPause,t.SlaPausedAt,t.SlaPauseReason,t.SlaPausedTicks,t.SlaAlertsEnabled,t.SlaWarningMinutes,t.SlaEscalationMinutes,t.SlaAlertCycleId};
 public static void MapTicketSlas(this WebApplication app){
 var g=app.MapGroup("/api/v1/ticket-slas").RequireAuthorization("SgaAdmin");g.AddEndpointFilter(async(c,n)=>{c.HttpContext.Response.Headers.CacheControl="no-store";return await n(c);});
 g.MapGet("",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{items=await db.TicketSlaPolicies.AsNoTracking().OrderBy(x=>x.ScopeKey).ThenBy(x=>x.Priority).ToListAsync(ct),matrix=Matrix()}));
 g.MapGet("/options",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{departments=await db.Departments.OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name}).ToListAsync(ct),categories=await db.TicketCategories.OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Active}).ToListAsync(ct),priorities=Priorities,calendars=await db.TicketBusinessCalendars.OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Active}).ToListAsync(ct)}));
 g.MapPost("",(TicketSlaInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(null,i,db,h,ct));g.MapPut("/{id:guid}",(Guid id,TicketSlaInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(id,i,db,h,ct));
 }
 private static async Task<IResult> Save(Guid? id,TicketSlaInput i,SgaDbContext db,HttpContext h,CancellationToken ct){
 if(string.IsNullOrWhiteSpace(i.Name)||i.Name.Trim().Length>120||!Priorities.Contains(i.Priority)||string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Trim().Length>1000||i.DepartmentId.HasValue&&i.CategoryId.HasValue||i.ResponseMinutes<1||i.ResolutionMinutes<i.ResponseMinutes||i.ResolutionMinutes>525600||i.WarningMinutes is <1 or >525600||i.EscalationMinutes is <1 or >525600)return Results.BadRequest(new{message="Informe nome (120), prioridade, um único escopo, justificativa (1000) e prazos inteiros em minutos: resposta ≥ 1, resolução ≥ resposta e até 525600. Intervalos de aviso e escalonamento: 1 a 525600 minutos."});
 var scope=i.CategoryId.HasValue?"category:"+i.CategoryId.Value.ToString("N"):i.DepartmentId.HasValue?"department:"+i.DepartmentId.Value.ToString("N"):"global";
 if(scope=="global"&&!i.Active)return Results.BadRequest(new{message="A regra geral precisa permanecer ativa como fallback."});
 await using var tx=await db.Database.BeginTransactionAsync(ct);
 if(i.DepartmentId.HasValue&&!await db.Departments.AnyAsync(x=>x.Id==i.DepartmentId,ct)||i.CategoryId.HasValue&&!await db.TicketCategories.AnyAsync(x=>x.Id==i.CategoryId,ct))return Results.BadRequest(new{message="Departamento ou categoria não encontrado."});
 TicketBusinessCalendar? chosenCalendar=null;
 if(i.CalendarId.HasValue){chosenCalendar=await db.TicketBusinessCalendars.FromSqlInterpolated($"SELECT * FROM sga.ticket_business_calendars WHERE \"Id\"={i.CalendarId.Value} FOR SHARE").SingleOrDefaultAsync(ct);if(chosenCalendar==null||i.Active&&!chosenCalendar.Active)return Results.BadRequest(new{message="Selecione um calendário ativo ou use tempo corrido (24 × 7)."});}
 try{TicketWorkingClock.Add(DateTimeOffset.UtcNow,TimeSpan.FromMinutes(i.ResolutionMinutes),chosenCalendar?.Snapshot());}catch(ArgumentException e){return Results.BadRequest(new{message=e.Message});}
 var actor=h.User.Identity?.Name??"unknown";var row=id.HasValue?await db.TicketSlaPolicies.FromSqlInterpolated($"SELECT * FROM sga.ticket_sla_policies WHERE \"Id\"={id.Value} FOR UPDATE").SingleOrDefaultAsync(ct):new TicketSlaPolicy(actor);
 if(row==null)return Results.NotFound();if(id.HasValue&&row.Revision!=i.Revision)return Results.Conflict(new{message="Regra alterada por outra pessoa. Atualize a página."});
 if(id.HasValue&&(row.ScopeKey!=scope||row.Priority!=i.Priority))return Results.BadRequest(new{message="Escopo e prioridade são fixos. Cadastre outra regra para uma nova combinação."});
 var before=id.HasValue?JsonSerializer.Serialize(row):null;row.Name=i.Name.Trim();row.DepartmentId=i.DepartmentId;row.CategoryId=i.CategoryId;row.ScopeKey=scope;row.Priority=i.Priority!;row.AlertsEnabled=i.AlertsEnabled;row.WarningMinutes=i.WarningMinutes;row.EscalationMinutes=i.EscalationMinutes;row.CalendarId=i.CalendarId;row.AllowPause=i.AllowPause;row.ResponseMinutes=i.ResponseMinutes;row.ResolutionMinutes=i.ResolutionMinutes;row.Active=i.Active;row.Change(actor);if(!id.HasValue)db.TicketSlaPolicies.Add(row);
 db.AuditEvents.Add(new AuditEvent(actor,id.HasValue?"UPDATE_TICKET_SLA":"CREATE_TICKET_SLA","TicketSlaPolicy",row.Id.ToString(),before,JsonSerializer.Serialize(row),description:i.Reason.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
 try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Já existe uma regra para esse escopo e prioridade, inclusive inativa. Edite a existente."});}
 return Results.Ok(new{row.Id,message="Regra salva. Chamados existentes mantêm os prazos registrados."});
 }
}
