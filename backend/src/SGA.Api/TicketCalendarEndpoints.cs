using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
using System.Text.Json;
namespace SGA.Api;
public sealed record TicketCalendarInput(string? Name,int WeekDaysMask,int StartMinute,int EndMinute,string[]? Holidays,bool Active,Guid Revision,string? Reason);
public static class TicketCalendarEndpoints
{
 public static void MapTicketCalendars(this WebApplication app){
 var g=app.MapGroup("/api/v1/ticket-calendars").RequireAuthorization("SgaAdmin");g.AddEndpointFilter(async(c,n)=>{c.HttpContext.Response.Headers.CacheControl="no-store";return await n(c);});
 g.MapGet("",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{items=await db.TicketBusinessCalendars.AsNoTracking().OrderBy(x=>x.Name).ToListAsync(ct),timeZone=TicketWorkingClock.Zone}));
 g.MapPost("",(TicketCalendarInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(null,i,db,h,ct));g.MapPut("/{id:guid}",(Guid id,TicketCalendarInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(id,i,db,h,ct));
 }
 private static async Task<IResult> Save(Guid? id,TicketCalendarInput i,SgaDbContext db,HttpContext h,CancellationToken ct){
 if(string.IsNullOrWhiteSpace(i.Name)||i.Name.Trim().Length>120||string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Trim().Length>1000||i.Holidays?.Length>1000)return Results.BadRequest(new{message="Informe nome (120), justificativa (1000) e até 1000 datas."});
 var dates=(i.Holidays??[]).Distinct().Order().ToArray();try{TicketWorkingClock.Validate(new(i.Name.Trim(),i.WeekDaysMask,i.StartMinute,i.EndMinute,dates));}catch(ArgumentException e){return Results.BadRequest(new{message=e.Message});}
 await using var tx=await db.Database.BeginTransactionAsync(ct);var row=id.HasValue?await db.TicketBusinessCalendars.FromSqlInterpolated($"SELECT * FROM sga.ticket_business_calendars WHERE \"Id\"={id.Value} FOR UPDATE").SingleOrDefaultAsync(ct):new TicketBusinessCalendar(h.User.Identity?.Name??"unknown");if(row==null)return Results.NotFound();if(id.HasValue&&row.Revision!=i.Revision)return Results.Conflict(new{message="Calendário alterado. Atualize antes de salvar."});
 if(id.HasValue&&!i.Active&&await db.TicketSlaPolicies.AnyAsync(x=>x.Active&&x.CalendarId==id.Value,ct))return Results.BadRequest(new{message="Desvincule o calendário das regras ativas ou inative essas regras antes de inativar o calendário. Chamados anteriores continuarão usando o snapshot."});
 var before=id.HasValue?JsonSerializer.Serialize(row):null;row.Name=i.Name.Trim();row.WeekDaysMask=i.WeekDaysMask;row.StartMinute=i.StartMinute;row.EndMinute=i.EndMinute;row.HolidaysJson=JsonSerializer.Serialize(dates);row.Active=i.Active;var actor=h.User.Identity?.Name??"unknown";row.Change(actor);if(!id.HasValue)db.TicketBusinessCalendars.Add(row);
 db.AuditEvents.Add(new AuditEvent(actor,id.HasValue?"UPDATE_TICKET_CALENDAR":"CREATE_TICKET_CALENDAR","TicketBusinessCalendar",row.Id.ToString(),before,JsonSerializer.Serialize(row),description:i.Reason.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{row.Id,message="Calendário salvo. Snapshots de chamados anteriores preservados."});
 }
}
