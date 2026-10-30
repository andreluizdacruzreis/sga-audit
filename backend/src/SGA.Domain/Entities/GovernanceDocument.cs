using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class GovernanceDocument : AuditableEntity
{
    private GovernanceDocument() { }
    public GovernanceDocument(string actor) { CreatedBy=actor; }
    public string Code { get; set; } = "";
    public string Kind { get; set; } = "Policy";
}
public sealed class GovernanceDocumentVersion : AuditableEntity
{
    private GovernanceDocumentVersion() { }
    public GovernanceDocumentVersion(string actor) { CreatedBy=actor; }
    public Guid DocumentId { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Classification { get; set; } = "Internal";
    public Guid OwnerUserId { get; set; }
    public Guid ApproverUserId { get; set; }
    public Guid? PolicyDocumentId { get; set; }
    public string OfficialUrl { get; set; } = "";
    public DateOnly EffectiveOn { get; set; }
    public DateOnly ReviewOn { get; set; }
    public string ChangeNotes { get; set; } = "";
    public string State { get; private set; } = "Draft";
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public Guid? SubmittedByUserId { get; private set; }
    public DateTimeOffset? SubmittedAt { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }
    public string PublishedBy { get; private set; } = "";
    public string LastDecisionReason { get; private set; } = "";
    public DateTimeOffset? ObsoleteAt { get; private set; }
    public string ObsoleteReason { get; private set; } = "";
    public void Change(string actor) { Revision=Guid.NewGuid();Touch(actor); }
    public void Submit(Guid userId,string actor) { if(State!="Draft")throw new InvalidOperationException();State="InReview";SubmittedByUserId=userId;SubmittedAt=DateTimeOffset.UtcNow;LastDecisionReason="";Change(actor); }
    public void ReturnToDraft(string reason,string actor) { if(State!="InReview")throw new InvalidOperationException();State="Draft";LastDecisionReason=reason;Change(actor); }
    public void Publish(string reason,string actor) { if(State!="InReview")throw new InvalidOperationException();State="Published";PublishedAt=DateTimeOffset.UtcNow;PublishedBy=actor;LastDecisionReason=reason;Change(actor); }
    public void Obsolete(string reason,string actor) { if(State!="Published")throw new InvalidOperationException();State="Obsolete";ObsoleteAt=DateTimeOffset.UtcNow;ObsoleteReason=reason;Change(actor); }
}
public sealed class GovernanceDocumentFile : AuditableEntity
{
    private GovernanceDocumentFile() { }
    public GovernanceDocumentFile(Guid versionId,string originalFileName,byte[] content,string hash,string actor)
    { VersionId=versionId;OriginalFileName=originalFileName;Content=content;Sha256=hash;Size=content.Length;CreatedBy=actor; }
    public Guid VersionId { get; private set; }
    public string OriginalFileName { get; private set; } = "";
    public byte[] Content { get; private set; } = [];
    public string Sha256 { get; private set; } = "";
    public int Size { get; private set; }
    public bool IsCurrent { get; private set; } = true;
    public void Supersede(string actor) { IsCurrent=false;Touch(actor); }
}
