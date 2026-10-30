using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class DocumentAudience : AuditableEntity
{
    private DocumentAudience() { }
    public DocumentAudience(Guid documentId,Guid userId,int dueDays,string actor)
    {DocumentId=documentId;UserId=userId;DueDays=dueDays;CreatedBy=actor;}
    public Guid DocumentId { get; private set; }
    public Guid UserId { get; private set; }
    public int DueDays { get; private set; }
    public bool Active { get; private set; } = true;
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Configure(int days,bool active,string actor) {DueDays=days;Active=active;Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class DocumentAcknowledgement : AuditableEntity
{
    private DocumentAcknowledgement() { }
    public DocumentAcknowledgement(Guid audienceId,Guid versionId,Guid userId,string userName,string email,DateOnly dueOn,string actor)
    {AudienceId=audienceId;VersionId=versionId;UserId=userId;UserName=userName;UserEmail=email;DueOn=dueOn;CreatedBy=actor;}
    public Guid AudienceId { get; private set; }
    public Guid VersionId { get; private set; }
    public Guid UserId { get; private set; }
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public DateOnly DueOn { get; private set; }
    public string State { get; private set; } = "Pending";
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public DateTimeOffset? ViewedAt { get; private set; }
    public DateTimeOffset? AcknowledgedAt { get; private set; }
    public string Statement { get; private set; } = "";
    public string ClosureReason { get; private set; } = "";
    public static string StatementText=>"Declaro que li e tomei ciência desta versão do documento e de seu conteúdo. Esta confirmação é uma declaração de ciência, sem assinatura digital.";
    private void Change(string actor) {Revision=Guid.NewGuid();Touch(actor);}
    public void View(string actor) {if(ViewedAt==null){ViewedAt=DateTimeOffset.UtcNow;Change(actor);}}
    public void Confirm(string actor)
    {if(State!="Pending"||ViewedAt==null)throw new InvalidOperationException("Consulte uma ciência pendente antes de confirmar.");State="Acknowledged";AcknowledgedAt=DateTimeOffset.UtcNow;Statement=StatementText;Change(actor);}
    public void Close(string state,string reason,string actor)
    {if(State!="Pending"||state is not ("Cancelled" or "Superseded"))throw new InvalidOperationException("Encerramento inválido.");State=state;ClosureReason=reason;Change(actor);}
}
