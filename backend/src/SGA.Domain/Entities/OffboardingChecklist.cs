using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class OffboardingChecklist : AuditableEntity {
 private OffboardingChecklist(){}
 public OffboardingChecklist(Guid ticketId,Guid employeeId,Guid departmentId,DateOnly effectiveDate,string actor){TicketId=ticketId;EmployeeId=employeeId;EmployeeDepartmentId=departmentId;EffectiveDate=effectiveDate;CreatedBy=actor;}
 public Guid TicketId{get;private set;}
 public Guid EmployeeId{get;private set;}
 public Guid EmployeeDepartmentId{get;private set;}
 public string Reference{get;private set;}="REC-"+Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
 public DateOnly EffectiveDate{get;private set;}
 public string State{get;private set;}="Open";
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public Guid? PrivacyPolicyVersionId{get;private set;}
 public Guid? PrivacyOwnerId{get;private set;}
 public DateOnly? PrivacyReviewOn{get;private set;}
 public DateTimeOffset? PrivacyReviewedAt{get;private set;}
 public Guid? PrivacyReviewedBy{get;private set;}
 public bool LegalHold{get;private set;}
 public string HoldReason{get;private set;}="";
 public Guid? HoldEstablishedBy{get;private set;}
 public DateTimeOffset? HoldEstablishedAt{get;private set;}
 public string PrivacyEvidence{get;private set;}="";
 public DateTimeOffset? CompletedAt{get;private set;}
 public string FinalProofJson{get;private set;}="";
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public void Privacy(Guid policy,Guid owner,DateOnly reviewOn,bool hold,string holdReason,string evidence,Guid reviewer,string actor,bool authorizedHoldRelease=false){
  if(LegalHold&&!hold&&(!authorizedHoldRelease||HoldEstablishedBy==reviewer))throw new ArgumentException("A retirada da preservação exige outro coordenador autorizado ou administrador e revisão registrada.");
  if(policy==Guid.Empty||owner==Guid.Empty||reviewer==Guid.Empty||reviewOn==default||string.IsNullOrWhiteSpace(evidence)||evidence.Trim().Length>4000||(hold&&(string.IsNullOrWhiteSpace(holdReason)||holdReason.Trim().Length>1000)))throw new ArgumentException("Informe política, responsável, revisão e evidência; justifique a preservação quando aplicável.");
  if(hold&&!LegalHold){HoldEstablishedBy=reviewer;HoldEstablishedAt=DateTimeOffset.UtcNow;}
  PrivacyPolicyVersionId=policy;PrivacyOwnerId=owner;PrivacyReviewOn=reviewOn;LegalHold=hold;HoldReason=hold?holdReason.Trim():"";PrivacyEvidence=evidence.Trim();PrivacyReviewedBy=reviewer;PrivacyReviewedAt=DateTimeOffset.UtcNow;Change(actor);
 }
 public void Cancel(string actor){if(State!="Open")throw new ArgumentException("Processo não está aberto.");State="Cancelled";Change(actor);}
 public void Seal(string proof,string actor){if(State=="Cancelled")return;if(string.IsNullOrWhiteSpace(proof))throw new ArgumentException("Evidências de conclusão obrigatórias.");if(State=="Completed")return;State="Completed";CompletedAt=DateTimeOffset.UtcNow;FinalProofJson=proof;Change(actor);}
 public void Reopen(string actor){if(State=="Cancelled")return;State="Open";CompletedAt=null;Change(actor);}
}
public sealed class OffboardingEquipment : AuditableEntity {
 private OffboardingEquipment(){}
 public OffboardingEquipment(Guid checklistId,NotebookCustody custody,Notebook unit,DateOnly dueOn,string actor){ChecklistId=checklistId;CustodyId=custody.Id;NotebookId=unit.Id;AssetTag=unit.AssetTag;SerialNumber=unit.SerialNumber;EquipmentType=custody.EquipmentType;Model=unit.Manufacturer+" · "+unit.Model;DueOn=dueOn;CreatedBy=actor;}
 public Guid ChecklistId{get;private set;}
 public Guid CustodyId{get;private set;}
 public Guid NotebookId{get;private set;}
 public string AssetTag{get;private set;}="";
 public string SerialNumber{get;private set;}="";
 public string EquipmentType{get;private set;}="Notebook";
 public string Model{get;private set;}="";
 public Guid? OwnerUserId{get;private set;}
 public DateOnly DueOn{get;private set;}
 public string DataTreatment{get;private set;}="Pending";
 public string ProcedureReference{get;private set;}="";
 public string DataEvidence{get;private set;}="";
 public Guid? DataReviewedBy{get;private set;}
 public DateTimeOffset? DataReviewedAt{get;private set;}
 public DateTimeOffset? ReleasedAt{get;private set;}
 public Guid? ReleasedBy{get;private set;}
 public void Released(Guid user,string actor){if(ReleasedAt!=null)return;if(DataTreatment is not ("Sanitized" or "NoDataMedia"))throw new ArgumentException("Conclua a conferência de dados antes da liberação.");ReleasedAt=DateTimeOffset.UtcNow;ReleasedBy=user;Change(actor);}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public void Assign(Guid owner,DateOnly due,string actor){if(owner==Guid.Empty||due==default)throw new ArgumentException("Informe responsável e prazo.");OwnerUserId=owner;DueOn=due;Change(actor);}
 public void ObserveReturn(string actor){Change(actor);}
 public void ReviewData(string method,string procedure,string evidence,Guid reviewer,bool returned,bool privacyReviewed,bool hold,string actor){
  if(!returned)throw new ArgumentException("Registre a devolução antes de conferir as informações do equipamento.");
  if(!new[]{"Sanitized","RestrictedStorage","NoDataMedia"}.Contains(method)||string.IsNullOrWhiteSpace(procedure)||procedure.Trim().Length>300||string.IsNullOrWhiteSpace(evidence)||evidence.Trim().Length>4000||reviewer==Guid.Empty)throw new ArgumentException("Informe tratamento, referência do procedimento e evidência operacional.");
  if(method=="NoDataMedia"&&new[]{"Notebook","Desktop","Phone","Tablet"}.Contains(EquipmentType))throw new ArgumentException("Este tipo de equipamento exige sanitização ou guarda restrita, conforme a política.");
  if(method=="Sanitized"&&(!privacyReviewed||hold))throw new ArgumentException("A sanitização exige revisão de dados válida e ausência de ordem de preservação. Não execute eliminação antes da autorização aplicável.");
  DataTreatment=method;ProcedureReference=procedure.Trim();DataEvidence=evidence.Trim();DataReviewedBy=reviewer;DataReviewedAt=DateTimeOffset.UtcNow;Change(actor);
 }
}
public sealed class OffboardingException : AuditableEntity {
 private OffboardingException(){}
 public OffboardingException(Guid equipmentId,string kind,Guid requester,string reason,string actor){if(equipmentId==Guid.Empty||requester==Guid.Empty||kind is not ("Return" or "SignedReturn")||string.IsNullOrWhiteSpace(reason)||reason.Trim().Length>1000)throw new ArgumentException("Informe o controle e a justificativa da exceção.");EquipmentId=equipmentId;Kind=kind;RequestedBy=requester;Reason=reason.Trim();CreatedBy=actor;}
 public Guid EquipmentId{get;private set;}
 public string Kind{get;private set;}="";
 public Guid RequestedBy{get;private set;}
 public string Reason{get;private set;}="";
 public string State{get;private set;}="Requested";
 public Guid? DecidedBy{get;private set;}
 public DateTimeOffset? DecidedAt{get;private set;}
 public string Decision{get;private set;}="";
 public DateOnly? FollowUpOn{get;private set;}
 public Guid? FollowUpOwnerId{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Decide(bool approve,Guid user,string reason,DateOnly? due,Guid? owner,DateOnly today,string actor){if(State!="Requested"||user==RequestedBy||user==Guid.Empty||string.IsNullOrWhiteSpace(reason)||reason.Trim().Length>1000)throw new ArgumentException("A decisão exige outro responsável autorizado e justificativa.");if(approve&&(!owner.HasValue||owner==Guid.Empty||!due.HasValue||due<=today||due>today.AddDays(365)))throw new ArgumentException("A exceção exige responsável ativo e prazo futuro de acompanhamento, até 365 dias.");State=approve?"Approved":"Rejected";DecidedBy=user;DecidedAt=DateTimeOffset.UtcNow;Decision=reason.Trim();FollowUpOn=approve?due:null;FollowUpOwnerId=approve?owner:null;Revision=Guid.NewGuid();Touch(actor);}
 public void Withdraw(Guid user,string reason,string actor){if(State!="Requested"||user!=RequestedBy||string.IsNullOrWhiteSpace(reason)||reason.Trim().Length>1000)throw new ArgumentException("Somente o solicitante pode retirar o pedido pendente com justificativa.");State="Withdrawn";Decision=reason.Trim();Revision=Guid.NewGuid();Touch(actor);}
}
