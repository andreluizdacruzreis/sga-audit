using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public static class TicketIncidentBridge
{
    public static bool CanRead(HttpContext h)=>h.User.IsInRole("SGA.Admin")||h.User.HasClaim("sga_module","Incidents");
    // Caller holds the category share lock and, for existing tickets, the ticket update lock.
    public static async Task<TicketCategory> Category(SgaDbContext db,Guid? id,string? name,Guid department,CancellationToken ct){
        var key=TicketCategory.Key(name??"");
        var row=id.HasValue?await db.TicketCategories.FromSqlInterpolated($"SELECT * FROM sga.ticket_categories WHERE \"Id\"={id.Value} FOR SHARE").SingleOrDefaultAsync(ct):await db.TicketCategories.FromSqlInterpolated($"SELECT * FROM sga.ticket_categories WHERE \"NameKey\"={key} FOR SHARE").SingleOrDefaultAsync(ct);
        if(row==null||!row.Active)throw new ArgumentException("Selecione uma categoria cadastrada e ativa.");
        if(row.DepartmentId.HasValue&&row.DepartmentId!=department)throw new ArgumentException("A categoria pertence a outro departamento. Selecione o departamento correspondente ou transfira o chamado antes de reclassificar.");
        return row;
    }
    public static async Task<SecurityIncident?> Ensure(SgaDbContext db,HttpContext h,ServiceTicket ticket,TicketCategory category,CancellationToken ct){
        var previous=db.SecurityIncidents.Local.FirstOrDefault(x=>x.SourceTicketId==ticket.Id)??await db.SecurityIncidents.SingleOrDefaultAsync(x=>x.SourceTicketId==ticket.Id,ct);if(previous!=null)return previous;if(!category.CreatesIncident)return null;
        if(!category.IncidentOwnerUserId.HasValue||!await TicketCategoryEndpoints.IncidentOwners(db).AnyAsync(x=>x.Id==category.IncidentOwnerUserId,ct))throw new ArgumentException("A categoria de incidente está sem responsável ativo autorizado. Solicite ao administrador a atualização da regra; nenhum registro foi criado.");
        var cut=ticket.Description.Length>3300&&char.IsHighSurrogate(ticket.Description[3299])?3299:3300;
        var now=DateTimeOffset.UtcNow;var defaults=IncidentEndpoints.DefaultMinutes(category.IncidentSeverity);var actor=IncidentEndpoints.Actor(h);
        var x=new SecurityIncident(actor){SourceTicketId=ticket.Id,SourceCategorySnapshot=category.Name,Title="Chamado: "+ticket.Title,Category=category.IncidentCategory,Severity=category.IncidentSeverity,OwnerUserId=category.IncidentOwnerUserId.Value,OccurredAt=ticket.CreatedAt,ReportedAt=now,ResponseDueAt=now.AddMinutes(defaults.Response),ResolutionDueAt=now.AddMinutes(defaults.Resolution),Description="Relato recebido pelo chamado "+ticket.Code+":\n"+(ticket.Description.Length>3300?ticket.Description[..cut]+"\n[Relato completo disponível na seção Origem.]":ticket.Description),AffectedScope="Escopo e impacto a confirmar na triagem. Origem: "+ticket.Code,NotificationAssessment="A avaliar na triagem. O horário inicial corresponde à abertura do chamado e deve ser confirmado."};
        x.Code="INC-"+now.ToString("yyyyMMdd")+"-"+x.Id.ToString("N")[..12].ToUpperInvariant();x.Change(actor);db.SecurityIncidents.Add(x);
        IncidentEndpoints.Timeline(db,h,x,"CREATE_FROM_TICKET","","Incidente criado automaticamente pela categoria "+category.Name+". Estados de chamado e incidente são independentes.");IncidentEndpoints.Audit(db,h,"CREATE_SECURITY_INCIDENT_FROM_TICKET",x.Id,new{x.SourceTicketId,ticket.Code,categoryId=category.Id,categoryName=category.Name,x.Category,x.Severity,x.OwnerUserId},"Abertura automática pela categoria do chamado");
        db.TicketEntries.Add(new TicketEntry(ticket.Id,"INCIDENT_LINK","Chamado encaminhado para tratamento no módulo Incidentes. O vínculo não libera acesso ao módulo nem encerra a investigação automaticamente.",false,actor));
        return x;
    }
}
