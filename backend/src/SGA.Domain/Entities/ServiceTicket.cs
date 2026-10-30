using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class ServiceTicket : AuditableEntity
{
 private ServiceTicket() { }
 public ServiceTicket(Guid requester,Guid department,string title,string description,string category,string actor)
 {if(requester==Guid.Empty||department==Guid.Empty||string.IsNullOrWhiteSpace(title)||title.Trim().Length>180||string.IsNullOrWhiteSpace(description)||description.Trim().Length>10000||string.IsNullOrWhiteSpace(category)||category.Trim().Length>100)throw new ArgumentException("Informe departamento, assunto (até 180), descrição (até 10000) e categoria (até 100).");FirstResponseTracked=true;RequesterUserId=requester;DepartmentId=department;Title=title.Trim();Description=description.Trim();Category=category.Trim();CreatedBy=actor;DueAt=CreatedAt.AddHours(Hours(Priority));Code="CH-"+Id.ToString("N").ToUpperInvariant();}
 public string Code { get; private set; }="";
 public Guid RequesterUserId { get; private set; }
 public Guid DepartmentId { get; private set; }
 public Guid? AssignedUserId { get; private set; }
 public string Title { get; private set; }="";
 public string Description { get; private set; }="";
 public string Category { get; private set; }="";
 public Guid? CategoryId{get;private set;}
 [System.Text.Json.Serialization.JsonIgnore]
 public Guid? ClientRequestId{get;private set;}
 [System.Text.Json.Serialization.JsonIgnore]
 public string ClientRequestHash{get;private set;}="";
 public void Classify(TicketCategory category,string actor){CategoryId=category.Id;Category=category.Name;Change(actor);}
 public void SetRequestIdentity(Guid? id,string hash){ClientRequestId=id;ClientRequestHash=hash;}
 public string Priority { get; private set; }="Normal";
 public bool SlaAlertsEnabled{get;private set;}
 public int SlaWarningMinutes{get;private set;}
 public int SlaEscalationMinutes{get;private set;}
 public Guid SlaAlertCycleId{get;private set;}
 public DateTimeOffset? SlaAlertsCheckedAt{get;private set;}
 public void MarkAlertsChecked(DateTimeOffset now){SlaAlertsCheckedAt=now;}
 public Guid? CalendarId{get;private set;}
 public Guid? CalendarRevision{get;private set;}
 public string CalendarName{get;private set;}="";
 [System.Text.Json.Serialization.JsonIgnore]
 public string CalendarSnapshotJson{get;private set;}="";
 public bool SlaAllowsPause{get;private set;}
 public DateTimeOffset? SlaPausedAt{get;private set;}
 public string SlaPauseReason{get;private set;}="";
 public long SlaPausedTicks{get;private set;}
 public static readonly string[] PauseReasons=["AwaitingRequester","AwaitingThirdParty"];
 public void PauseSla(string reason,string actor,DateTimeOffset now){
 if(!SlaPolicyId.HasValue||!SlaAllowsPause)throw new ArgumentException("O SLA aplicado não permite pausa. Revise a regra e aplique-a explicitamente na triagem.");
 if(State!="InProgress"||SlaPausedAt.HasValue||!FirstRespondedAt.HasValue)throw new ArgumentException("A pausa exige atendimento iniciado, primeira resposta registrada e nenhuma pausa ativa.");
 if(!PauseReasons.Contains(reason))throw new ArgumentException("Selecione um motivo permitido para a pausa.");if(now>=DueAt)throw new ArgumentException("Não é permitido pausar uma meta já vencida.");
 State="Pending";SlaPausedAt=now;SlaPauseReason=reason;Change(actor);
 }
 public TimeSpan ResumeSla(string actor,DateTimeOffset now){
 if(!SlaPausedAt.HasValue)return TimeSpan.Zero;
 var duration=TicketWorkingClock.Elapsed(SlaPausedAt.Value,now,TicketWorkingClock.Read(CalendarSnapshotJson));var next=TicketWorkingClock.Add(DueAt,duration,TicketWorkingClock.Read(CalendarSnapshotJson));
 DueAt=next;SlaPausedTicks+=duration.Ticks;SlaPausedAt=null;SlaPauseReason="";SlaAlertCycleId=Guid.NewGuid();Change(actor);return duration;
 }
 public string Impact{get;private set;}="";
 public string Urgency{get;private set;}="";
 public Guid? SlaPolicyId{get;private set;}
 public Guid? SlaPolicyRevision{get;private set;}
 public string SlaPolicyName{get;private set;}="";
 public int? SlaResponseMinutes{get;private set;}
 public int? SlaResolutionMinutes{get;private set;}
 public DateTimeOffset? SlaAppliedAt{get;private set;}
 public bool FirstResponseTracked{get;private set;}
 public DateTimeOffset? FirstResponseDueAt{get;private set;}
 public DateTimeOffset? FirstRespondedAt{get;private set;}
 public void ApplySla(TicketSlaPolicy policy,string impact,string urgency,string actor,TicketBusinessCalendar? calendar=null){
 if(SlaPausedAt.HasValue)throw new ArgumentException("Retome o atendimento antes de reaplicar o SLA.");
 var priority=TicketSlaPolicy.Calculate(impact,urgency);
 if(policy.AlertsEnabled&&(policy.WarningMinutes is <1 or >525600||policy.EscalationMinutes is <1 or >525600))throw new ArgumentException("Intervalos dos alertas inválidos.");
 if(!policy.Active||policy.Priority!=priority||policy.ResponseMinutes<1||policy.ResolutionMinutes<policy.ResponseMinutes||policy.ResolutionMinutes>525600)throw new ArgumentException("Regra de SLA inválida.");
 if(policy.CalendarId!=calendar?.Id||calendar is {Active:false})throw new ArgumentException("Calendário da regra indisponível. Atualize a configuração.");
 var snapshot=calendar?.Snapshot();var resolutionDue=TicketWorkingClock.Add(CreatedAt,TimeSpan.FromMinutes(policy.ResolutionMinutes),snapshot);resolutionDue=TicketWorkingClock.Add(resolutionDue,TimeSpan.FromTicks(SlaPausedTicks),snapshot);var responseDue=FirstResponseTracked?TicketWorkingClock.Add(CreatedAt,TimeSpan.FromMinutes(policy.ResponseMinutes),snapshot):(DateTimeOffset?)null;
 CalendarId=calendar?.Id;CalendarRevision=calendar?.Revision;CalendarName=calendar?.Name??"24 × 7 — tempo corrido";CalendarSnapshotJson=snapshot==null?"":System.Text.Json.JsonSerializer.Serialize(snapshot);SlaAllowsPause=policy.AllowPause;SlaAlertsEnabled=policy.AlertsEnabled;SlaWarningMinutes=policy.WarningMinutes;SlaEscalationMinutes=policy.EscalationMinutes;SlaAlertCycleId=Guid.NewGuid();SlaAlertsCheckedAt=null;
 Impact=impact;Urgency=urgency;Priority=priority;SlaPolicyId=policy.Id;SlaPolicyRevision=policy.Revision;SlaPolicyName=policy.Name;SlaResponseMinutes=policy.ResponseMinutes;SlaResolutionMinutes=policy.ResolutionMinutes;SlaAppliedAt=DateTimeOffset.UtcNow;DueAt=resolutionDue;FirstResponseDueAt=responseDue;Change(actor);
 }
 public bool RecordFirstResponse(string actor){if(!FirstResponseTracked||FirstRespondedAt.HasValue)return false;FirstRespondedAt=DateTimeOffset.UtcNow;Change(actor);return true;}
 public string State { get; private set; }="New";
 public DateTimeOffset DueAt { get; private set; }
 public Guid? ResolutionCycleId { get; private set; }
 public DateTimeOffset? ResolvedAt { get; private set; }
 public DateTimeOffset? ClosedAt { get; private set; }
 public string Resolution { get; private set; }="";
 public Guid Revision { get; private set; }=Guid.NewGuid();
 public static int Hours(string priority)=>priority switch{"Low"=>120,"Normal"=>72,"High"=>24,"Critical"=>4,_=>throw new ArgumentException("Prioridade inválida.")};
 public static bool CanTransition(string from,string to)=>from switch{"New"=>to=="InProgress","InProgress"=>to is "Pending" or "Resolved","Pending"=>to is "InProgress" or "Resolved","Resolved"=>to is "Closed" or "InProgress","Closed"=>to=="InProgress",_=>false};
 public void Transition(string to,string reason,string actor)
 {if(SlaPausedAt.HasValue)throw new ArgumentException("Retome a pausa antes de alterar o estado.");if(!CanTransition(State,to))throw new ArgumentException("Transição de estado inválida.");if(string.IsNullOrWhiteSpace(reason)||reason.Trim().Length>4000)throw new ArgumentException("Justifique a alteração em até 4000 caracteres.");if(to=="Resolved"&&AssignedUserId==null)throw new ArgumentException("Defina o responsável pelo atendimento antes de resolver.");var reopening=State is "Resolved" or "Closed";State=to;ClosedAt=to=="Closed"?DateTimeOffset.UtcNow:null;if(to=="Resolved"){ResolutionCycleId=Guid.NewGuid();ResolvedAt=DateTimeOffset.UtcNow;Resolution=reason.Trim();}else if(to=="InProgress"){ResolvedAt=null;Resolution="";if(reopening)SlaAlertCycleId=Guid.NewGuid();}Change(actor);}
 public void Route(Guid department,Guid? assigned,string priority,string actor)
 {if(department==Guid.Empty)throw new ArgumentException("Departamento obrigatório.");var hours=Hours(priority);if(SlaPolicyId.HasValue&&priority!=TicketSlaPolicy.Calculate(Impact,Urgency))throw new ArgumentException("Use a triagem para alterar a prioridade com SLA.");DepartmentId=department;AssignedUserId=assigned;Priority=priority;if(!SlaPolicyId.HasValue)DueAt=CreatedAt.AddHours(hours);Change(actor);}
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class TicketParticipant : AuditableEntity
{
 private TicketParticipant() { }
 public TicketParticipant(Guid ticketId,Guid userId,string actor){TicketId=ticketId;UserId=userId;CreatedBy=actor;}
 public Guid TicketId { get; private set; }
 public Guid UserId { get; private set; }
 public bool Active { get; private set; }=true;
 public void SetActive(bool value,string actor){Active=value;Touch(actor);}
}
public sealed class TicketEntry : AuditableEntity
{
 private TicketEntry() { }
 public TicketEntry(Guid ticketId,string kind,string text,bool internalOnly,string actor){TicketId=ticketId;Kind=kind;Text=text;InternalOnly=internalOnly;CreatedBy=actor;}
 public Guid TicketId { get; private set; }
 public string Kind { get; private set; }="";
 public string Text { get; private set; }="";
 public bool InternalOnly { get; private set; }
}
public sealed class TicketAttachment : AuditableEntity
{
 private TicketAttachment() { }
 public TicketAttachment(Guid ticketId,string name,string mediaType,byte[] content,string hash,bool internalOnly,string actor){TicketId=ticketId;Name=name;MediaType=mediaType;Content=content;Sha256=hash;Size=content.Length;InternalOnly=internalOnly;CreatedBy=actor;}
 public Guid TicketId { get; private set; }
 public string Name { get; private set; }="";
 public string MediaType { get; private set; }="";
 public byte[] Content { get; private set; }=[];
 public string Sha256 { get; private set; }="";
 public int Size { get; private set; }
 public bool InternalOnly { get; private set; }
}
