using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed record ChangePlan(string Title,string Category,string Type,string Description,string BusinessReason,string AffectedScope,string Environment,Guid AssetId,Guid OwnerUserId,Guid ApproverUserId,Guid ValidatorUserId,DateTimeOffset WindowStart,DateTimeOffset WindowEnd,int Impact,int Likelihood,string RiskAssessment,bool BackupRequired,string BackupPlan,string ExecutionPlan,string ValidationPlan,string RollbackPlan,string CommunicationPlan,string EmergencyReason);
public sealed class ChangeRequest : AuditableEntity
{
 private ChangeRequest(){}
 public ChangeRequest(Guid departmentId,Guid requesterUserId,Guid? sourceTicketId,string actor){DepartmentId=departmentId;RequesterUserId=requesterUserId;SourceTicketId=sourceTicketId;CreatedBy=actor;}
 public Guid DepartmentId{get;private set;}
 public Guid RequesterUserId{get;private set;}
 public Guid? SourceTicketId{get;private set;}
 public string Code{get;private set;}="";
 public string Title{get;private set;}="";
 public string Category{get;private set;}="";
 public string Type{get;private set;}="Normal";
 public string Description{get;private set;}="";
 public string BusinessReason{get;private set;}="";
 public string AffectedScope{get;private set;}="";
 public string Environment{get;private set;}="PRD";
 public Guid AssetId{get;private set;}
 public Guid OwnerUserId{get;private set;}
 public Guid ApproverUserId{get;private set;}
 public Guid ValidatorUserId{get;private set;}
 public DateTimeOffset WindowStart{get;private set;}
 public DateTimeOffset WindowEnd{get;private set;}
 public int Impact{get;private set;}
 public int Likelihood{get;private set;}
 public string Risk{get;private set;}="Low";
 public string RiskAssessment{get;private set;}="";
 public bool BackupRequired{get;private set;}
 public string BackupPlan{get;private set;}="";
 public string ExecutionPlan{get;private set;}="";
 public string ValidationPlan{get;private set;}="";
 public string RollbackPlan{get;private set;}="";
 public string CommunicationPlan{get;private set;}="";
 public string EmergencyReason{get;private set;}="";
 public string State{get;private set;}="Draft";
 public int PlanVersion{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public DateTimeOffset? SubmittedAt{get;private set;}
 public DateTimeOffset? ApprovedAt{get;private set;}
 public Guid? ApprovedBy{get;private set;}
 public DateTimeOffset? RiskApprovedAt{get;private set;}
 public Guid? RiskApprovedBy{get;private set;}
 public DateTimeOffset? StartedAt{get;private set;}
 public DateTimeOffset? FinishedAt{get;private set;}
 public DateTimeOffset? ClosedAt{get;private set;}
 public string Outcome{get;private set;}="";
 public string CompletionEvidence{get;private set;}="";
 public string ValidationEvidence{get;private set;}="";
 public string BackupEvidence{get;private set;}="";
 public static readonly string[] Categories=["Application","Database","Infrastructure","Network","Security","Installation","Other"];
 public static readonly string[] States=["Draft","PendingApproval","Approved","Scheduled","Executing","PendingValidation","Closed","Rejected","Cancelled"];
 public static string CalculateRisk(int impact,int likelihood){if(impact is <1 or >3||likelihood is <1 or >3)throw new ArgumentException("Impacto e probabilidade devem ser de 1 a 3.");return (impact*likelihood) switch{<=2=>"Low",<=4=>"Medium",<=6=>"High",_=>"Critical"};}
 public bool NeedsRiskApproval=>Risk is "High" or "Critical";
 public void SetPlan(ChangePlan p,string actor){
  if(State!="Draft")throw new ArgumentException("Retorne a rascunho para alterar o planejamento; as aprovações serão invalidadas.");
  Required(p.Title,180);Required(p.Description,4000);Required(p.BusinessReason,2000);Required(p.AffectedScope,2000);Required(p.Environment,30);Required(p.RiskAssessment,2000);Required(p.BackupPlan,2000);Required(p.ExecutionPlan,4000);Required(p.ValidationPlan,2000);Required(p.RollbackPlan,4000);Required(p.CommunicationPlan,2000);
  if(!Categories.Contains(p.Category)||p.Type is not ("Normal" or "Emergency")||p.AssetId==Guid.Empty||p.OwnerUserId==Guid.Empty||p.ApproverUserId==Guid.Empty||p.ValidatorUserId==Guid.Empty)throw new ArgumentException("Informe classificação, sistema e responsáveis válidos.");
  if(p.WindowEnd<=p.WindowStart||p.WindowStart.Year<2020||p.WindowEnd.Year>2100||p.WindowEnd-p.WindowStart>TimeSpan.FromDays(7))throw new ArgumentException("Informe uma janela positiva de até sete dias.");
  if(p.ApproverUserId==RequesterUserId||p.ApproverUserId==p.OwnerUserId||p.ValidatorUserId==p.OwnerUserId)throw new ArgumentException("Aprovador não pode ser solicitante/executor; validador deve ser diferente do executor.");
  if(p.Type=="Emergency")Required(p.EmergencyReason,2000);else if(p.EmergencyReason?.Length>2000)throw new ArgumentException("Justificativa de emergência excede 2000 caracteres.");
  Risk=CalculateRisk(p.Impact,p.Likelihood);Title=p.Title.Trim();Category=p.Category;Type=p.Type;Description=p.Description.Trim();BusinessReason=p.BusinessReason.Trim();AffectedScope=p.AffectedScope.Trim();Environment=p.Environment.Trim().ToUpperInvariant();AssetId=p.AssetId;OwnerUserId=p.OwnerUserId;ApproverUserId=p.ApproverUserId;ValidatorUserId=p.ValidatorUserId;WindowStart=p.WindowStart.ToUniversalTime();WindowEnd=p.WindowEnd.ToUniversalTime();Impact=p.Impact;Likelihood=p.Likelihood;RiskAssessment=p.RiskAssessment.Trim();BackupRequired=p.BackupRequired;BackupPlan=p.BackupPlan.Trim();ExecutionPlan=p.ExecutionPlan.Trim();ValidationPlan=p.ValidationPlan.Trim();RollbackPlan=p.RollbackPlan.Trim();CommunicationPlan=p.CommunicationPlan.Trim();EmergencyReason=p.EmergencyReason?.Trim()??"";PlanVersion++;Code="MD-"+Id.ToString("N").ToUpperInvariant();Change(actor);
 }
 public void Submit(string actor,DateTimeOffset now){if(State!="Draft"||PlanVersion<1||WindowEnd<=now)throw new ArgumentException("Planeje uma janela futura antes de submeter.");State="PendingApproval";SubmittedAt=now;Change(actor);}
 public void Approve(Guid approver,bool adminReview,string actor,DateTimeOffset now){
  if(State!="PendingApproval"||WindowEnd<=now)throw new ArgumentException("Somente mudança pendente com janela válida pode ser aprovada.");
  if(approver==RequesterUserId||approver==OwnerUserId)throw new ArgumentException("Não é permitido aprovar a própria solicitação/execução.");
  if(adminReview){if(!NeedsRiskApproval||RiskApprovedAt!=null||approver==ApprovedBy||approver==ApproverUserId)throw new ArgumentException("A revisão de alto risco deve ser independente da aprovação operacional.");RiskApprovedBy=approver;RiskApprovedAt=now;}
  else{if(approver!=ApproverUserId||ApprovedAt!=null||approver==RiskApprovedBy)throw new ArgumentException("A aprovação pertence ao aprovador designado e deve ser independente.");ApprovedBy=approver;ApprovedAt=now;}
  if(ApprovedAt.HasValue&&(!NeedsRiskApproval||RiskApprovedAt.HasValue))State="Approved";Change(actor);
 }
 public void Reject(string actor){if(State!="PendingApproval")throw new ArgumentException("Somente mudança pendente pode ser reprovada.");State="Rejected";Change(actor);}
 public void Revise(string actor){if(State is not ("PendingApproval" or "Approved" or "Scheduled" or "Rejected"))throw new ArgumentException("Esta mudança não permite revisão do planejamento.");State="Draft";ApprovedAt=null;ApprovedBy=null;RiskApprovedAt=null;RiskApprovedBy=null;SubmittedAt=null;Change(actor);}
 public void Schedule(string actor,DateTimeOffset now){if(State!="Approved"||WindowEnd<=now)throw new ArgumentException("Exige aprovação vigente e janela ainda válida.");State="Scheduled";Change(actor);}
 public void Start(string backupEvidence,string actor,DateTimeOffset now){if(State!="Scheduled"||now<WindowStart||now>=WindowEnd)throw new ArgumentException("Inicie somente dentro da janela aprovada e agendada.");if(BackupRequired)Required(backupEvidence,4000);BackupEvidence=backupEvidence?.Trim()??"";State="Executing";StartedAt=now;Change(actor);}
 public void Finish(string outcome,string evidence,string actor,DateTimeOffset now){if(State!="Executing"||outcome is not ("Success" or "Failed" or "RolledBack"))throw new ArgumentException("Execução inválida ou resultado não informado.");Required(evidence,4000);Outcome=outcome;CompletionEvidence=evidence.Trim();FinishedAt=now;State="PendingValidation";Change(actor);}
 public void Validate(bool accepted,string evidence,string actor,DateTimeOffset now){if(State!="PendingValidation")throw new ArgumentException("A execução ainda não está disponível para validação.");Required(evidence,4000);ValidationEvidence=evidence.Trim();State="Closed";ClosedAt=now;if(!accepted)Outcome="Failed";Change(actor);}
 public void Cancel(string actor){if(State is "Executing" or "PendingValidation" or "Closed" or "Cancelled")throw new ArgumentException("Uma execução iniciada deve registrar resultado e validação, não cancelamento.");State="Cancelled";Change(actor);}
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 private static void Required(string? text,int max){if(string.IsNullOrWhiteSpace(text)||text.Trim().Length>max)throw new ArgumentException("Preencha os campos obrigatórios respeitando os limites de caracteres.");}
}
public sealed class ChangeEntry : AuditableEntity
{
 private ChangeEntry(){}
 public ChangeEntry(Guid changeId,string kind,string description,string snapshot,string evidenceUrl,string actor){ChangeId=changeId;Kind=kind;Description=description;SnapshotJson=snapshot;EvidenceUrl=evidenceUrl;CreatedBy=actor;}
 public Guid ChangeId{get;private set;}
 public string Kind{get;private set;}="";
 public string Description{get;private set;}="";
 public string SnapshotJson{get;private set;}="";
 public string EvidenceUrl{get;private set;}="";
}
