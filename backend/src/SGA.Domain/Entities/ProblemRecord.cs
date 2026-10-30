using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class ProblemRecord:AuditableEntity
{
 private ProblemRecord(){}
 public ProblemRecord(Guid department,Guid owner,Guid verifier,string title,string description,string impact,string actor){DepartmentId=department;SetPeople(owner,verifier);Required(title,180);Required(description,4000);Required(impact,2000);Title=title.Trim();Description=description.Trim();Impact=impact.Trim();CreatedBy=actor;Code="PB-"+Id.ToString("N").ToUpperInvariant();}
 public Guid DepartmentId{get;private set;}
 public Guid OwnerUserId{get;private set;}
 public Guid VerifierUserId{get;private set;}
 public string Code{get;private set;}="";
 public string Title{get;private set;}="";
 public string Description{get;private set;}="";
 public string Impact{get;private set;}="";
 public string State{get;private set;}="New";
 public int Cycle{get;private set;}=1;
 public string RootCause{get;private set;}="";
 public string AnalysisEvidence{get;private set;}="";
 public string Workaround{get;private set;}="";
 public string LessonsLearned{get;private set;}="";
 public DateOnly? VerificationDue{get;private set;}
 public DateTimeOffset? MonitoringStartedAt{get;private set;}
 public DateTimeOffset? ClosedAt{get;private set;}
 public string ClosureEvidence{get;private set;}="";
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Investigate(string cause,string evidence,string workaround,string lessons,string actor){if(State is not ("New" or "Investigating"))throw new ArgumentException("A investigação não pode ser alterada durante monitoramento ou após encerramento.");Required(cause,4000);Required(evidence,4000);Required(workaround,4000);Required(lessons,4000);RootCause=cause.Trim();AnalysisEvidence=evidence.Trim();Workaround=workaround.Trim();LessonsLearned=lessons.Trim();State="Investigating";TouchRevision(actor);}
 public void Plan(string actor){if(State!="Investigating"||RootCause.Length==0)throw new ArgumentException("Registre causa raiz e evidências da investigação antes do plano de ações.");State="ActionPlan";TouchRevision(actor);}
 public void Monitor(DateOnly due,DateOnly today,bool allEffective,string actor){if(State!="ActionPlan"||!allEffective||due<today)throw new ArgumentException("O monitoramento exige ações verificadas como eficazes e data de verificação válida.");State="Monitoring";VerificationDue=due;MonitoringStartedAt=DateTimeOffset.UtcNow;TouchRevision(actor);}
 public void Close(string evidence,DateOnly today,bool allEffective,string actor){if(State!="Monitoring"||!allEffective||VerificationDue==null||today<VerificationDue)throw new ArgumentException("Conclua as ações e aguarde a data de verificação da eficácia.");Required(evidence,4000);ClosureEvidence=evidence.Trim();ClosedAt=DateTimeOffset.UtcNow;State="Closed";TouchRevision(actor);}
 public void Recur(string evidence,string actor){if(State is not ("Monitoring" or "Closed" or "ActionPlan"))throw new ArgumentException("Recorrência deve ser registrada em problema monitorado ou encerrado.");Required(evidence,4000);NewInvestigation(actor);}
 public void ResumeFinding(string evidence,string actor){if(State!="Cancelled")throw new ArgumentException("Somente uma tratativa cancelada pode ser retomada por esta ação.");Required(evidence,4000);NewInvestigation(actor);}
 private void NewInvestigation(string actor){Cycle++;RootCause="";AnalysisEvidence="";Workaround="";LessonsLearned="";State="Investigating";ClosedAt=null;VerificationDue=null;MonitoringStartedAt=null;ClosureEvidence="";TouchRevision(actor);}
 public void Cancel(string actor){if(State is not ("New" or "Investigating"))throw new ArgumentException("Após planejar ações, conclua o tratamento ou registre recorrência.");State="Cancelled";TouchRevision(actor);}
 public void TouchRevision(string actor){Revision=Guid.NewGuid();Touch(actor);}
 private void SetPeople(Guid owner,Guid verifier){if(owner==Guid.Empty||verifier==Guid.Empty||owner==verifier)throw new ArgumentException("Responsável e verificador precisam ser pessoas diferentes.");OwnerUserId=owner;VerifierUserId=verifier;}
 internal static void Required(string? value,int max){if(string.IsNullOrWhiteSpace(value)||value.Trim().Length>max)throw new ArgumentException("Preencha os campos obrigatórios dentro dos limites informados.");}
}
public sealed class CorrectiveAction:AuditableEntity
{
 private CorrectiveAction(){}
 public CorrectiveAction(Guid problem,Guid owner,Guid verifier,string title,string plan,DateOnly due,DateOnly today,string actor,int cycle=1){if(cycle<1||owner==Guid.Empty||verifier==Guid.Empty||owner==verifier||due<today||due>today.AddYears(3))throw new ArgumentException("Defina responsáveis independentes e prazo entre hoje e três anos.");ProblemRecord.Required(title,180);ProblemRecord.Required(plan,4000);Cycle=cycle;ProblemId=problem;OwnerUserId=owner;VerifierUserId=verifier;Title=title.Trim();Plan=plan.Trim();DueDate=due;CreatedBy=actor;}
 public Guid ProblemId{get;private set;}
 public int Cycle{get;private set;}=1;
 public Guid OwnerUserId{get;private set;}
 public Guid VerifierUserId{get;private set;}
 public string Title{get;private set;}="";
 public string Plan{get;private set;}="";
 public DateOnly DueDate{get;private set;}
 public string State{get;private set;}="Open";
 public string ExecutionEvidence{get;private set;}="";
 public string VerificationEvidence{get;private set;}="";
 public DateTimeOffset? SubmittedAt{get;private set;}
 public DateTimeOffset? VerifiedAt{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Start(string actor){if(State is not ("Open" or "Ineffective"))throw new ArgumentException("A ação não está disponível para execução.");State="InProgress";ExecutionEvidence="";VerificationEvidence="";SubmittedAt=null;VerifiedAt=null;Change(actor);}
 public void Submit(string evidence,string actor){if(State!="InProgress")throw new ArgumentException("Inicie a ação antes de apresentar evidências.");ProblemRecord.Required(evidence,4000);ExecutionEvidence=evidence.Trim();SubmittedAt=DateTimeOffset.UtcNow;State="PendingVerification";Change(actor);}
 public void Verify(bool effective,string evidence,string actor){if(State!="PendingVerification")throw new ArgumentException("A ação precisa estar aguardando verificação.");ProblemRecord.Required(evidence,4000);VerificationEvidence=evidence.Trim();VerifiedAt=DateTimeOffset.UtcNow;State=effective?"Effective":"Ineffective";Change(actor);}
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class ProblemEntry:AuditableEntity
{
 private ProblemEntry(){}
 public ProblemEntry(Guid problem,string kind,string text,string snapshot,string url,string actor){ProblemId=problem;Kind=kind;Text=text;SnapshotJson=snapshot;EvidenceUrl=url;CreatedBy=actor;}
 public Guid ProblemId{get;private set;}
 public string Kind{get;private set;}="";
 public string Text{get;private set;}="";
 public string SnapshotJson{get;private set;}="";
 public string EvidenceUrl{get;private set;}="";
}
public sealed class ProblemLink:AuditableEntity
{
 private ProblemLink(){}
 public ProblemLink(Guid problem,string kind,Guid target,string actor){ProblemId=problem;Kind=kind;TargetId=target;CreatedBy=actor;}
 public Guid ProblemId{get;private set;}
 public string Kind{get;private set;}="";
 public Guid TargetId{get;private set;}
}
