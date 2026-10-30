using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record IncidentInput(string Title,string Category,string Severity,string Description,string AffectedScope,Guid OwnerUserId,Guid? AssetId,Guid? AffectedUserId,Guid? DocumentVersionId,DateTimeOffset OccurredAt,DateTimeOffset? ResponseDueAt,DateTimeOffset? ResolutionDueAt,bool ConfidentialityAffected,bool IntegrityAffected,bool AvailabilityAffected,bool PersonalDataInvolved,string NotificationAssessment,Guid Revision,string Reason);
public sealed record IncidentTransitionInput(Guid Revision,string State,string Reason,string RootCause,string CorrectiveActions,string LessonsLearned,string ResolutionEvidence);
public sealed record IncidentNoteInput(Guid Revision,string Description);
public static class IncidentEndpoints
{
    public static readonly string[] Categories=["UnauthorizedAccess","Malware","DataLeak","ServiceOutage","Phishing","LostDevice","BackupFailure","Other"];
    public static readonly string[] Severities=["Low","Medium","High","Critical"];
    public static bool IsOpen(string state)=>state is "New" or "Triage" or "Contained" or "Recovering";
    public static (int Response,int Resolution) DefaultMinutes(string severity)=>severity switch {"Critical"=>(15,240),"High"=>(60,480),"Medium"=>(240,1440),_=>(480,4320)};
    internal static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
    internal static IResult Bad(string message)=>Results.BadRequest(new{message});
    internal static void Audit(SgaDbContext db,HttpContext h,string action,Guid id,object metadata,string reason)
        =>db.AuditEvents.Add(new AuditEvent(Actor(h),action,"SecurityIncident",id.ToString(),null,JsonSerializer.Serialize(new{data=metadata,reason}),description:reason.Length>1000?reason[..997]+"...":reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
    internal static void Timeline(SgaDbContext db,HttpContext h,SecurityIncident incident,string kind,string from,string reason)
        =>db.IncidentTimeline.Add(new IncidentTimelineEntry(incident.Id,kind,from,incident.State,reason,JsonSerializer.Serialize(incident),Actor(h)));
    internal static async Task<SecurityIncident?> Lock(Guid id,SgaDbContext db,CancellationToken ct)=>await db.SecurityIncidents.FromSqlInterpolated($"SELECT * FROM sga.security_incidents WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
    public static void MapIncidents(this WebApplication app)
    {
        var g=app.MapGroup("/api/v1/incidents").RequireAuthorization("IncidentModule");
        g.MapGet("",List);g.MapGet("/options",Options);g.MapGet("/{id:guid}",Detail);g.MapPost("",Create);g.MapPut("/{id:guid}",Edit);g.MapPost("/{id:guid}/transition",Transition);g.MapPost("/{id:guid}/notes",Note);
    }
    private static async Task<IResult> Options(SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        h.Response.Headers.CacheControl="no-store";
        var users=await db.UserAccounts.AsNoTracking().OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName,u.CorporateEmail,status=u.Status.ToString()}).ToListAsync(ct);
        var assets=await db.Assets.AsNoTracking().OrderBy(a=>a.Name).Select(a=>new{a.Id,a.Name}).ToListAsync(ct);
        var documents=await (from v in db.GovernanceDocumentVersions.AsNoTracking() join d in db.GovernanceDocuments on v.DocumentId equals d.Id where v.State=="Published" orderby d.Code select new{v.Id,d.Code,v.Number,v.Title,d.Kind}).ToListAsync(ct);
        return Results.Ok(new{users,assets,documents,defaultMinutes=Severities.Select(s=>new{severity=s,response=DefaultMinutes(s).Response,resolution=DefaultMinutes(s).Resolution})});
    }
    private static async Task<IResult> List(SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        h.Response.Headers.CacheControl="no-store";var now=DateTimeOffset.UtcNow;var search=h.Request.Query["search"].ToString().Trim().ToLowerInvariant();if(search.Length>200)return Bad("Pesquisa limitada a 200 caracteres.");
        var items=await db.SecurityIncidents.AsNoTracking().Where(x=>search==""||x.Code.ToLower().Contains(search)||x.Title.ToLower().Contains(search)||x.AffectedScope.ToLower().Contains(search)).OrderByDescending(x=>x.ReportedAt).ThenBy(x=>x.Id).Take(1001).ToListAsync(ct);
        var truncated=items.Count>1000;items=items.Take(1000).ToList();var open=items.Where(x=>IsOpen(x.State)).ToList();var resolved=items.Where(x=>x.ResolvedAt.HasValue&&x.ResolvedAt>=now.AddDays(-30)).ToList();
        return Results.Ok(new{items,truncated,now,summary=new{total=items.Count,open=open.Count,critical=open.Count(x=>x.Severity=="Critical"),responseOverdue=open.Count(x=>x.FirstResponseAt==null&&x.ResponseDueAt<now),resolutionOverdue=open.Count(x=>x.ResolutionDueAt<now),personalDataOpen=open.Count(x=>x.PersonalDataInvolved),resolved30Days=resolved.Count,meanResolutionHours=resolved.Count==0?(double?)null:Math.Round(resolved.Average(x=>(x.ResolvedAt!.Value-x.ReportedAt).TotalHours),2)},
            byCategory=Categories.Select(c=>new{category=c,total=items.Count(x=>x.Category==c),open=open.Count(x=>x.Category==c)})});
    }
    private static async Task<IResult> Detail(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var incident=await db.SecurityIncidents.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(incident==null)return Results.NotFound();h.Response.Headers.CacheControl="no-store";
        var timeline=await db.IncidentTimeline.AsNoTracking().Where(x=>x.IncidentId==id).OrderByDescending(x=>x.CreatedAt).ThenBy(x=>x.Id).ToListAsync(ct);
        object? linkedDocument=null;if(incident.DocumentVersionId.HasValue)linkedDocument=await (from v in db.GovernanceDocumentVersions.AsNoTracking() join d in db.GovernanceDocuments on v.DocumentId equals d.Id where v.Id==incident.DocumentVersionId select new{v.Id,d.Code,v.Number,v.Title,v.State}).SingleOrDefaultAsync(ct);
        object? originTicket=null;if(incident.SourceTicketId.HasValue){var source=await db.ServiceTickets.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==incident.SourceTicketId,ct);if(source!=null){var viewer=await TicketEndpoints.Viewer(db,h,ct);var canOpen=viewer!=null&&await TicketEndpoints.Visible(db,viewer,true).AnyAsync(x=>x.Id==source.Id,ct);originTicket=new{source.Id,source.Code,source.Title,source.Description,source.CreatedAt,categoryAtCreation=incident.SourceCategorySnapshot,canOpen,route=viewer!=null&&TicketEndpoints.Operates(source,viewer)?"tickets":"myTickets"};}}
        return Results.Ok(new{incident,relatedProblems=await ProblemEndpoints.Related("Incident",id,db,h,ct),timeline,linkedDocument,originTicket,nextStates=SecurityIncident.NextStates(incident.State)});
    }
    private static async Task<string?> Validate(IncidentInput i,SecurityIncident? previous,DateTimeOffset reported,SgaDbContext db,CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(i.Title)||i.Title.Trim().Length>200||string.IsNullOrWhiteSpace(i.Description)||i.Description.Trim().Length>4000||string.IsNullOrWhiteSpace(i.AffectedScope)||i.AffectedScope.Trim().Length>2000)return "Preencha título (200), descrição (4000) e escopo afetado (2000 caracteres).";
        if(!Categories.Contains(i.Category)||!Severities.Contains(i.Severity))return "Categoria ou severidade inválida.";
        if(i.NotificationAssessment==null||i.NotificationAssessment.Length>3000)return "Avaliação de comunicação: até 3000 caracteres.";
        if(i.OccurredAt.Year<2000||i.OccurredAt>reported)return "O início deve estar entre 2000 e o registro do incidente.";
        if(!await db.UserAccounts.AnyAsync(u=>u.Id==i.OwnerUserId&&u.Status==UserStatus.Active,ct))return "Selecione um responsável ativo.";
        if(i.AffectedUserId.HasValue&&!await db.UserAccounts.AnyAsync(u=>u.Id==i.AffectedUserId,ct))return "Usuário afetado não encontrado.";
        if(i.AssetId.HasValue&&!await db.Assets.AnyAsync(a=>a.Id==i.AssetId,ct))return "Sistema/recurso não encontrado.";
        if(i.DocumentVersionId.HasValue&&i.DocumentVersionId!=previous?.DocumentVersionId&&!await db.GovernanceDocumentVersions.AnyAsync(v=>v.Id==i.DocumentVersionId&&v.State=="Published",ct))return "Vincule uma versão publicada de política ou procedimento.";
        var defaults=DefaultMinutes(i.Severity);var response=i.ResponseDueAt??reported.AddMinutes(defaults.Response);var resolution=i.ResolutionDueAt??reported.AddMinutes(defaults.Resolution);
        if(response<reported||resolution<response||resolution>reported.AddYears(1))return "Prazos devem partir do registro; resolução após resposta e até um ano do registro.";
        return null;
    }
    private static void Apply(SecurityIncident x,IncidentInput i,string actor)
    {
        x.Title=i.Title.Trim();x.Category=i.Category;x.Severity=i.Severity;x.Description=i.Description.Trim();x.AffectedScope=i.AffectedScope.Trim();x.OwnerUserId=i.OwnerUserId;x.AssetId=i.AssetId;x.AffectedUserId=i.AffectedUserId;x.DocumentVersionId=i.DocumentVersionId;x.OccurredAt=i.OccurredAt.ToUniversalTime();
        var defaults=DefaultMinutes(i.Severity);x.ResponseDueAt=(i.ResponseDueAt??x.ReportedAt.AddMinutes(defaults.Response)).ToUniversalTime();x.ResolutionDueAt=(i.ResolutionDueAt??x.ReportedAt.AddMinutes(defaults.Resolution)).ToUniversalTime();
        x.ConfidentialityAffected=i.ConfidentialityAffected;x.IntegrityAffected=i.IntegrityAffected;x.AvailabilityAffected=i.AvailabilityAffected;x.PersonalDataInvolved=i.PersonalDataInvolved;x.NotificationAssessment=i.NotificationAssessment.Trim();x.Change(actor);
    }
    private static async Task<IResult> Create(IncidentInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var now=DateTimeOffset.UtcNow;var error=await Validate(i,null,now,db,ct);if(error!=null)return Bad(error);
        var x=new SecurityIncident(Actor(h)){ReportedAt=now,Code="INC-"+now.ToString("yyyyMMdd")+"-"+Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()};Apply(x,i,Actor(h));
        db.SecurityIncidents.Add(x);Timeline(db,h,x,"CREATE","","Registro inicial");Audit(db,h,"CREATE_SECURITY_INCIDENT",x.Id,x,"Registro inicial");await db.SaveChangesAsync(ct);return Results.Ok(new{x.Id,x.Code});
    }
    private static async Task<IResult> Edit(Guid id,IncidentInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Bad("Justifique a alteração em até 1000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);var x=await Lock(id,db,ct);if(x==null)return Results.NotFound();if(!IsOpen(x.State)||x.Revision!=i.Revision)return Results.Conflict(new{message="O incidente não está aberto ou foi alterado. Atualize os detalhes."});
        var error=await Validate(i,x,x.ReportedAt,db,ct);if(error!=null)return Bad(error);var before=JsonSerializer.Serialize(x);Apply(x,i,Actor(h));Timeline(db,h,x,"EDIT",x.State,reason);Audit(db,h,"EDIT_SECURITY_INCIDENT",id,new{before=JsonSerializer.Deserialize<JsonElement>(before),after=x},reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{x.Id});
    }
    private static async Task<IResult> Transition(Guid id,IncidentTransitionInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >4000)return Bad("Descreva a ação/validação em até 4000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);var x=await Lock(id,db,ct);if(x==null)return Results.NotFound();if(x.Revision!=i.Revision)return Results.Conflict(new{message="Incidente alterado. Atualize os detalhes."});
        if(!SecurityIncident.NextStates(x.State).Contains(i.State))return Bad("Transição não permitida para o estado atual.");
        if(i.State=="Resolved")
        {
            var texts=new[]{i.RootCause,i.CorrectiveActions,i.LessonsLearned};if(texts.Any(s=>string.IsNullOrWhiteSpace(s)||s.Trim().Length>3000)||string.IsNullOrWhiteSpace(i.ResolutionEvidence)||i.ResolutionEvidence.Trim().Length>2000)return Bad("Para resolver, registre causa raiz, ações corretivas e lições (até 3000 cada) e referência da evidência de resolução (2000).");
            if(x.PersonalDataInvolved&&string.IsNullOrWhiteSpace(x.NotificationAssessment))return Bad("Registre a avaliação de comunicação ao responsável por privacidade antes de resolver um incidente com dados pessoais.");
            x.RootCause=i.RootCause.Trim();x.CorrectiveActions=i.CorrectiveActions.Trim();x.LessonsLearned=i.LessonsLearned.Trim();x.ResolutionEvidence=i.ResolutionEvidence.Trim();
        }
        var from=x.State;x.Transition(i.State,Actor(h),DateTimeOffset.UtcNow);Timeline(db,h,x,"TRANSITION",from,reason);Audit(db,h,"TRANSITION_SECURITY_INCIDENT",id,new{from,to=x.State,incident=x},reason);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{x.State});
    }
    private static async Task<IResult> Note(Guid id,IncidentNoteInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        var text=i.Description?.Trim()??"";if(text.Length is <1 or >4000)return Bad("Descreva a ação em até 4000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);var x=await Lock(id,db,ct);if(x==null)return Results.NotFound();if(x.State=="Closed"||x.Revision!=i.Revision)return Results.Conflict(new{message="Incidente encerrado ou alterado. Atualize os detalhes; para alterar um encerrado, reabra-o."});
        x.Change(Actor(h));Timeline(db,h,x,"NOTE",x.State,text);Audit(db,h,"NOTE_SECURITY_INCIDENT",id,new{x.Id,description=text},"Ação acrescentada à linha do tempo");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{x.Id});
    }
}
