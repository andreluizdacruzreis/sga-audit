using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class ComplianceControl:AuditableEntity
{
 private ComplianceControl(){}
 public ComplianceControl(Guid department,Guid owner,Guid reviewer,string title,string objective,string category,string frequency,string actor){People(owner,reviewer);Required(title,180);Required(objective,4000);if(!Categories.Contains(category)||!Frequencies.Contains(frequency))throw new ArgumentException("Categoria ou periodicidade inválida.");DepartmentId=department;Title=title.Trim();Objective=objective.Trim();Category=category;Frequency=frequency;CreatedBy=actor;}
 public static readonly string[] Categories=["Access","People","Assets","Policies"];
 public static readonly string[] Frequencies=["Monthly","Quarterly","Semiannual","Annual","AdHoc"];
 public Guid DepartmentId{get;private set;}public Guid OwnerUserId{get;private set;}public Guid ReviewerUserId{get;private set;}
 public string Code{get;private set;}="CT-"+Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();public string Title{get;private set;}="";public string Objective{get;private set;}="";public string Category{get;private set;}="";public string Frequency{get;private set;}="";
 public bool Archived{get;private set;}public int Cycle{get;private set;}=1;public DateOnly? NextReviewOn{get;private set;}public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Reassign(Guid owner,Guid reviewer,string actor){if(Archived)throw new ArgumentException("Controle arquivado.");People(owner,reviewer);Change(actor);}
 public void Archive(string actor){Archived=true;NextReviewOn=null;Change(actor);}
 public void Reviewed(DateOnly due,string actor){NextReviewOn=Frequency switch{"Monthly"=>due.AddMonths(1),"Quarterly"=>due.AddMonths(3),"Semiannual"=>due.AddMonths(6),"Annual"=>due.AddYears(1),_=>(DateOnly?)null};Change(actor);}
 public void NewCycle(string actor){if(Archived)throw new ArgumentException("Controle arquivado.");Cycle++;NextReviewOn=null;Change(actor);}
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 void People(Guid owner,Guid reviewer){if(owner==Guid.Empty||reviewer==Guid.Empty||owner==reviewer)throw new ArgumentException("Responsável e revisor devem ser pessoas diferentes.");OwnerUserId=owner;ReviewerUserId=reviewer;}
 public static void Required(string? text,int max,int min=1){if(string.IsNullOrWhiteSpace(text)||text.Trim().Length<min||text.Trim().Length>max)throw new ArgumentException($"Informe um texto entre {min} e {max} caracteres.");}
}
public sealed class ControlAssessment:AuditableEntity
{
 private ControlAssessment(){}public ControlAssessment(Guid control,int cycle,DateOnly due,string actor){ControlId=control;Cycle=cycle;DueOn=due;CreatedBy=actor;}
 public Guid ControlId{get;private set;}public int Cycle{get;private set;}public DateOnly DueOn{get;private set;}
 public string State{get;private set;}="Draft";public string Result{get;private set;}="Pending";public string Rationale{get;private set;}="";public string ReviewReason{get;private set;}="";public string ProofJson{get;private set;}="";
 public Guid? SubmittedBy{get;private set;}public DateTimeOffset? SubmittedAt{get;private set;}public Guid? ReviewedBy{get;private set;}public DateTimeOffset? ReviewedAt{get;private set;}public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Submit(Guid who,string result,string reason,string proof,int evidenceCount,string actor){if(State!="Draft")throw new ArgumentException("A avaliação não está em preparação.");if(!new[]{"Met","Partial","NotMet","NotApplicable"}.Contains(result))throw new ArgumentException("Resultado inválido.");ComplianceControl.Required(reason,4000,20);if(result!="NotApplicable"&&evidenceCount<1)throw new ArgumentException("Vincule ao menos uma evidência verificável.");ReviewedBy=null;ReviewedAt=null;ReviewReason="";State="PendingReview";Result=result;Rationale=reason.Trim();ProofJson=proof;SubmittedBy=who;SubmittedAt=DateTimeOffset.UtcNow;Change(actor);}
 public void Decide(Guid who,bool approve,string reason,string actor){if(State!="PendingReview"||who==SubmittedBy)throw new ArgumentException("A revisão exige outra pessoa e uma avaliação submetida.");ComplianceControl.Required(reason,4000,20);ReviewReason=reason.Trim();ReviewedBy=who;ReviewedAt=DateTimeOffset.UtcNow;State=approve?"Approved":"Draft";Change(actor);}
 public void Reset(string actor){if(State=="Approved")throw new ArgumentException("Avaliação concluída é preservada.");State="Draft";Result="Pending";Rationale="";ReviewReason="";SubmittedBy=null;SubmittedAt=null;ReviewedBy=null;ReviewedAt=null;ProofJson="";Change(actor);}
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class ControlEvidence:AuditableEntity
{
 private ControlEvidence(){}public ControlEvidence(Guid assessment,string kind,Guid target,string reason,string actor){AssessmentId=assessment;Kind=kind;TargetId=target;ComplianceControl.Required(reason,2000,10);Reason=reason.Trim();CreatedBy=actor;}
 public bool Removed{get;private set;}public void Remove(string actor){Removed=true;Touch(actor);}
 public Guid AssessmentId{get;private set;}public string Kind{get;private set;}="";public Guid TargetId{get;private set;}public string Reason{get;private set;}="";
}
public sealed class ControlEntry:AuditableEntity
{
 private ControlEntry(){}public ControlEntry(Guid control,Guid assessment,string action,string reason,string proof,string actor){ControlId=control;AssessmentId=assessment;Action=action;Reason=reason;ProofJson=proof;CreatedBy=actor;}
 public Guid ControlId{get;private set;}public Guid AssessmentId{get;private set;}public string Action{get;private set;}="";public string Reason{get;private set;}="";public string ProofJson{get;private set;}="";
}
