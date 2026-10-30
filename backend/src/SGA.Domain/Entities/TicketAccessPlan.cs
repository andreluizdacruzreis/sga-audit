using SGA.Domain.Common;
namespace SGA.Domain.Entities;
// Immutable scope: changes require cancellation and a new approval, preserving the original evidence.
public sealed class TicketAccessPlan : AuditableEntity
{
 private TicketAccessPlan(){}
 public TicketAccessPlan(Guid ticketId,Guid employeeId,Guid departmentId,string actor){TicketId=ticketId;EmployeeId=employeeId;DepartmentId=departmentId;CreatedBy=actor;}
 public Guid TicketId{get;private set;}
 public Guid EmployeeId{get;private set;}
 public Guid DepartmentId{get;private set;}
 public string State{get;private set;}="PendingApproval";
 public Guid? ApprovedBy{get;private set;}
 public DateTimeOffset? ApprovedAt{get;private set;}
 public DateTimeOffset? ProvisionedAt{get;private set;}
 public string DecisionReason{get;private set;}="";
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Approve(Guid manager,string reason,string actor){if(State!="PendingApproval")throw new ArgumentException("Plano não está pendente de aprovação.");ApprovedBy=manager;ApprovedAt=DateTimeOffset.UtcNow;State="Approved";Change(reason,actor);}
 public void Reject(string reason,string actor){if(State!="PendingApproval")throw new ArgumentException("Plano não está pendente de aprovação.");State="Rejected";Change(reason,actor);}
 public void Cancel(string reason,string actor){if(State is not ("PendingApproval" or "Approved"))throw new ArgumentException("Somente plano pendente ou aprovado pode ser cancelado.");State="Cancelled";Change(reason,actor);}
 public void Provision(string reason,string actor){if(State!="Approved")throw new ArgumentException("A aprovação do coordenador é obrigatória.");State="Provisioned";ProvisionedAt=DateTimeOffset.UtcNow;Change(reason,actor);}
 private void Change(string reason,string actor){if(string.IsNullOrWhiteSpace(reason)||reason.Length>1000)throw new ArgumentException("Justifique em até 1000 caracteres.");DecisionReason=reason.Trim();Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class TicketAccessItem : AuditableEntity
{
 private TicketAccessItem(){}
 public TicketAccessItem(Guid planId,Guid requestId,string actor){PlanId=planId;AccessRequestId=requestId;CreatedBy=actor;}
 public Guid PlanId{get;private set;}
 public Guid AccessRequestId{get;private set;}
 public Guid? UserAccessId{get;private set;}
 public void Provisioned(Guid accessId,string actor){UserAccessId=accessId;Touch(actor);}
}
