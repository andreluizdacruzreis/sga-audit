using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class SecurityIncident : AuditableEntity
{
    private SecurityIncident() { }
    public SecurityIncident(string actor) { CreatedBy=actor; }
    public Guid? SourceTicketId {get;set;}
    public string SourceCategorySnapshot {get;set;}="";
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "Other";
    public string Severity { get; set; } = "Medium";
    public string Description { get; set; } = "";
    public string AffectedScope { get; set; } = "";
    public Guid OwnerUserId { get; set; }
    public Guid? AssetId { get; set; }
    public Guid? AffectedUserId { get; set; }
    public Guid? DocumentVersionId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset ReportedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ResponseDueAt { get; set; }
    public DateTimeOffset ResolutionDueAt { get; set; }
    public bool ConfidentialityAffected { get; set; }
    public bool IntegrityAffected { get; set; }
    public bool AvailabilityAffected { get; set; }
    public bool PersonalDataInvolved { get; set; }
    public string NotificationAssessment { get; set; } = "";
    public string State { get; private set; } = "New";
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public DateTimeOffset? FirstResponseAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }
    public string RootCause { get; set; } = "";
    public string CorrectiveActions { get; set; } = "";
    public string LessonsLearned { get; set; } = "";
    public string ResolutionEvidence { get; set; } = "";
    public int ReopenCount { get; private set; }
    public static string[] NextStates(string state)=>state switch {
        "New"=>["Triage"],"Triage"=>["Contained"],"Contained"=>["Recovering"],"Recovering"=>["Resolved"],"Resolved"=>["Closed","Triage"],"Closed"=>["Triage"],_=>[]};
    public void Change(string actor) { Revision=Guid.NewGuid();Touch(actor); }
    public void Transition(string next,string actor,DateTimeOffset now)
    {
        if(!NextStates(State).Contains(next))throw new InvalidOperationException("Transição inválida.");
        if(next=="Triage") { FirstResponseAt??=now;if(State is "Resolved" or "Closed"){ReopenCount++;ResolvedAt=null;ClosedAt=null;} }
        if(next=="Resolved")ResolvedAt=now;if(next=="Closed")ClosedAt=now;
        State=next;Change(actor);
    }
}
public sealed class IncidentTimelineEntry : AuditableEntity
{
    private IncidentTimelineEntry() { }
    public IncidentTimelineEntry(Guid incidentId,string kind,string fromState,string toState,string description,string snapshot,string actor)
    {IncidentId=incidentId;Kind=kind;FromState=fromState;ToState=toState;Description=description;SnapshotJson=snapshot;CreatedBy=actor;}
    public Guid IncidentId { get; private set; }
    public string Kind { get; private set; } = "";
    public string FromState { get; private set; } = "";
    public string ToState { get; private set; } = "";
    public string Description { get; private set; } = "";
    public string SnapshotJson { get; private set; } = "";
}
public sealed class IncidentEvidence : AuditableEntity
{
    private IncidentEvidence() { }
    public IncidentEvidence(Guid incidentId,string name,string mediaType,byte[] content,string hash,string description,string actor)
    {IncidentId=incidentId;FileName="SGA-Incidente-"+Id.ToString("N")+System.IO.Path.GetExtension(name).ToLowerInvariant();OriginalFileName=name;MediaType=mediaType;Content=content;Size=content.Length;Sha256=hash;Description=description;CreatedBy=actor;}
    public Guid IncidentId { get; private set; }
    public string FileName { get; private set; } = "";
    public string OriginalFileName { get; private set; } = "";
    public string MediaType { get; private set; } = "";
    public byte[] Content { get; private set; } = [];
    public int Size { get; private set; }
    public string Sha256 { get; private set; } = "";
    public string Description { get; private set; } = "";
    public bool Voided { get; private set; }
    public string VoidReason { get; private set; } = "";
    public void Invalidate(string reason,string actor) {Voided=true;VoidReason=reason;Touch(actor);}
}
