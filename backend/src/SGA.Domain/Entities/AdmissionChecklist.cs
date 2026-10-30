using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class AdmissionTemplate : AuditableEntity {
 private AdmissionTemplate(){}
 public AdmissionTemplate(Guid departmentId,string actor){DepartmentId=departmentId;CreatedBy=actor;}
 public Guid DepartmentId{get;private set;}
 public string Title{get;private set;}="Checklist de admissão";
 public string StepsJson{get;private set;}="[]";
 public bool Active{get;private set;}=true;
 public int Version{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Configure(string title,string json,bool active,string actor){Title=title;StepsJson=json;Active=active;Version++;Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class AdmissionChecklist : AuditableEntity {
 private AdmissionChecklist(){}
 public AdmissionChecklist(Guid ticketId,Guid employeeId,Guid departmentId,string title,int version,string actor){TicketId=ticketId;EmployeeId=employeeId;DepartmentId=departmentId;Title=title;TemplateVersion=version;CreatedBy=actor;}
 public Guid TicketId{get;private set;}
 public Guid EmployeeId{get;private set;}
 public Guid DepartmentId{get;private set;}
 public string Title{get;private set;}="";
 public int TemplateVersion{get;private set;}
}
public sealed class AdmissionChecklistStep : AuditableEntity {
 private AdmissionChecklistStep(){}
 public AdmissionChecklistStep(Guid checklistId,string kind,string title,string instructions,bool required,string ownerRole,Guid? ownerId,DateOnly dueOn,int position,Guid? documentId,string actor){ChecklistId=checklistId;Kind=kind;Title=title;Instructions=instructions;Required=required;OwnerRole=ownerRole;OwnerUserId=ownerId;DueOn=dueOn;Position=position;DocumentId=documentId;CreatedBy=actor;}
 public Guid ChecklistId{get;private set;}
 public string Kind{get;private set;}="Manual";
 public string Title{get;private set;}="";
 public string Instructions{get;private set;}="";
 public bool Required{get;private set;}
 public string OwnerRole{get;private set;}="Executor";
 public Guid? OwnerUserId{get;private set;}
 public DateOnly DueOn{get;private set;}
 public int Position{get;private set;}
 public Guid? DocumentId{get;private set;}
 public string State{get;private set;}="Pending";
 public string Evidence{get;private set;}="";
 public Guid? EvidenceAttachmentId{get;private set;}
 public Guid? CompletedBy{get;private set;}
 public DateTimeOffset? CompletedAt{get;private set;}
 public Guid? ExceptionRequestedBy{get;private set;}
 public DateTimeOffset? ExceptionRequestedAt{get;private set;}
 public string ExceptionReason{get;private set;}="";
 public Guid? ExceptionDecidedBy{get;private set;}
 public DateTimeOffset? ExceptionDecidedAt{get;private set;}
 public string ExceptionDecision{get;private set;}="";
 public string FinalState{get;private set;}="";
 public string FinalEvidence{get;private set;}="";
 public DateTimeOffset? SealedAt{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public bool Core=>Kind is "Approval" or "Provision" or "Equipment";
 private static string Text(string value,int max){value=value?.Trim()??"";if(value.Length is <1||value.Length>max)throw new ArgumentException("Informe uma justificativa/evidência válida (até "+max+" caracteres).");return value;}
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public void Complete(string evidence,Guid? attachment,Guid user,string actor){if(Kind!="Manual"||State is not ("Pending" or "ExceptionRejected"))throw new ArgumentException("Somente uma etapa manual pendente pode ser concluída.");Evidence=Text(evidence,4000);EvidenceAttachmentId=attachment;CompletedBy=user;CompletedAt=DateTimeOffset.UtcNow;State="Completed";Change(actor);}
 public void Reopen(string reason,string actor){if(Kind!="Manual"||State!="Completed")throw new ArgumentException("Somente confirmação manual concluída pode ser reaberta.");Text(reason,1000);State="Pending";Evidence="";EvidenceAttachmentId=null;CompletedBy=null;CompletedAt=null;Change(actor);}
 public void RequestException(string reason,Guid user,string actor){if(Core||State is "Completed" or "Waived" or "ExceptionRequested")throw new ArgumentException("Esta etapa não permite solicitar exceção neste estado.");ExceptionReason=Text(reason,1000);ExceptionRequestedBy=user;ExceptionRequestedAt=DateTimeOffset.UtcNow;ExceptionDecidedBy=null;ExceptionDecidedAt=null;ExceptionDecision="";State="ExceptionRequested";Change(actor);}
 public void DecideException(bool approve,string reason,Guid user,string actor){if(Core||State!="ExceptionRequested"||ExceptionRequestedBy==user)throw new ArgumentException("A exceção deve ser decidida por outro responsável autorizado.");ExceptionDecision=Text(reason,1000);ExceptionDecidedBy=user;ExceptionDecidedAt=DateTimeOffset.UtcNow;State=approve?"Waived":"ExceptionRejected";Change(actor);}
 public void WithdrawException(string reason,Guid user,string actor){if(State!="ExceptionRequested"||ExceptionRequestedBy!=user)throw new ArgumentException("Somente o solicitante pode retirar sua exceção pendente.");ExceptionDecision="Solicitação retirada: "+Text(reason,900);ExceptionDecidedBy=null;ExceptionDecidedAt=DateTimeOffset.UtcNow;State="Pending";Change(actor);}
 public void Assign(Guid? owner,DateOnly due,string actor){OwnerUserId=owner;DueOn=due;Change(actor);}
 public void Seal(string state,string evidence,string actor){FinalState=state;FinalEvidence=evidence;SealedAt=DateTimeOffset.UtcNow;Change(actor);}
 public void Unseal(string actor){FinalState="";FinalEvidence="";SealedAt=null;Change(actor);}
}
