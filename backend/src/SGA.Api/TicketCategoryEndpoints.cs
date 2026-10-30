using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record TicketCategoryInput(string? Name,string? Description,Guid? DepartmentId,bool Active,int DisplayOrder,bool CreatesIncident,string? IncidentCategory,string? IncidentSeverity,Guid? IncidentOwnerUserId,Guid Revision,string? Reason,string? HrAction="None",bool AccessOnboarding=false);
public static class TicketCategoryEndpoints
{
    public static IQueryable<UserAccount> IncidentOwners(SgaDbContext db)=>db.UserAccounts.Where(u=>u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id&&(db.LoginModuleAccesses.Any(m=>m.LoginId==l.Id&&m.Incidents)||db.UserRoles.Any(ur=>ur.UserId==l.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="SGA.Admin")))));
    public static void MapTicketCategories(this WebApplication app){
        var g=app.MapGroup("/api/v1/ticket-categories").RequireAuthorization("SgaAdmin");g.AddEndpointFilter(async(c,next)=>{c.HttpContext.Response.Headers.CacheControl="no-store";return await next(c);});
        g.MapGet("",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{items=await db.TicketCategories.AsNoTracking().OrderBy(x=>x.DisplayOrder).ThenBy(x=>x.Name).ToListAsync(ct)}));
        g.MapGet("/options",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(new{departments=await db.Departments.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name}).ToListAsync(ct),owners=await IncidentOwners(db).OrderBy(x=>x.FullName).Select(x=>new{x.Id,x.FullName}).ToListAsync(ct),categories=IncidentEndpoints.Categories,severities=IncidentEndpoints.Severities}));
        g.MapPost("",(TicketCategoryInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(null,i,db,h,ct));g.MapPut("/{id:guid}",(Guid id,TicketCategoryInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(id,i,db,h,ct));
    }
    private static async Task<IResult> Save(Guid? id,TicketCategoryInput i,SgaDbContext db,HttpContext h,CancellationToken ct){
        if(string.IsNullOrWhiteSpace(i.Name)||i.Name.Trim().Length>100||TicketCategory.Key(i.Name).Length>200||i.Description?.Length>500||string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Trim().Length>1000||i.DisplayOrder is <0 or >9999)return Results.BadRequest(new{message="Informe nome (100), descrição (500), ordem de 0 a 9999 e justificativa (1000)."});
        if(i.AccessOnboarding&&(!i.DepartmentId.HasValue||i.CreatesIncident||i.HrAction is not (null or "None")))return Results.BadRequest(new{message="Liberação de acessos exige departamento de Infraestrutura definido, sem automação de RH/incidentes."});
        var hr=i.HrAction??"None";if(hr is not ("None" or "Offboarding" or "Leave")||hr!="None"&&(!i.DepartmentId.HasValue||i.CreatesIncident))return Results.BadRequest(new{message="A automação de RH exige departamento próprio e não pode gerar incidente."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        if(i.DepartmentId.HasValue&&!await db.Departments.AnyAsync(x=>x.Id==i.DepartmentId,ct))return Results.BadRequest(new{message="Departamento não encontrado."});
        if(i.CreatesIncident&&(!IncidentEndpoints.Categories.Contains(i.IncidentCategory)||!IncidentEndpoints.Severities.Contains(i.IncidentSeverity)||!i.IncidentOwnerUserId.HasValue||(!await db.UserAccounts.AnyAsync(x=>x.Id==i.IncidentOwnerUserId,ct)||i.Active&&!await IncidentOwners(db).AnyAsync(x=>x.Id==i.IncidentOwnerUserId,ct))))return Results.BadRequest(new{message="A automação exige tipo, severidade e responsável ativo com acesso ao módulo Incidentes ou administrador."});
        var actor=h.User.Identity?.Name??"unknown";var row=id.HasValue?await db.TicketCategories.FromSqlInterpolated($"SELECT * FROM sga.ticket_categories WHERE \"Id\"={id.Value} FOR UPDATE").SingleOrDefaultAsync(ct):new TicketCategory(actor);
        if(row==null)return Results.NotFound();if(id.HasValue&&row.Revision!=i.Revision)return Results.Conflict(new{message="Categoria alterada. Atualize antes de salvar."});
        var before=id.HasValue?JsonSerializer.Serialize(row):null;row.Name=i.Name.Trim();row.NameKey=TicketCategory.Key(row.Name);row.Description=i.Description?.Trim()??"";row.DepartmentId=i.DepartmentId;row.Active=i.Active;row.DisplayOrder=i.DisplayOrder;row.HrAction=hr;row.AccessOnboarding=i.AccessOnboarding;row.CreatesIncident=i.CreatesIncident;row.IncidentCategory=i.CreatesIncident?i.IncidentCategory!:"Other";row.IncidentSeverity=i.CreatesIncident?i.IncidentSeverity!:"Medium";row.IncidentOwnerUserId=i.CreatesIncident?i.IncidentOwnerUserId:null;row.Change(actor);
        if(!id.HasValue)db.TicketCategories.Add(row);db.AuditEvents.Add(new AuditEvent(actor,id.HasValue?"UPDATE_TICKET_CATEGORY":"CREATE_TICKET_CATEGORY","TicketCategory",row.Id.ToString(),before,JsonSerializer.Serialize(row),description:i.Reason.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
        try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Já existe uma categoria com esse nome."});}
        return Results.Ok(new{row.Id,message="Categoria salva."});
    }
}
