using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class TicketSlaAlert:AuditableEntity
{
 private TicketSlaAlert(){}
 public TicketSlaAlert(Guid ticketId,Guid cycle,string target,string stage,DateTimeOffset deadline,DateTimeOffset now){TicketId=ticketId;CycleId=cycle;Target=target;Stage=stage;DueAt=deadline;RaisedAt=now;StageReachedAt=now;CreatedBy="sga-sla-worker";}
 public Guid TicketId{get;private set;}
 public Guid CycleId{get;private set;}
 public string Target{get;private set;}="";
 public string Stage{get;private set;}="Risk";
 public DateTimeOffset DueAt{get;private set;}
 public DateTimeOffset RaisedAt{get;private set;}
 public DateTimeOffset StageReachedAt{get;private set;}
 public bool Active{get;private set;}=true;
 public DateTimeOffset? ClosedAt{get;private set;}
 public string CloseReason{get;private set;}="";
 public string RecipientIssues{get;set;}="";
 public int CurrentRecipients{get;set;}
 public static int Rank(string stage)=>stage switch{"Risk"=>1,"Overdue"=>2,"Escalated"=>3,_=>0};
 public bool Advance(string stage,DateTimeOffset now){if(Rank(stage)<=Rank(Stage))return false;Stage=stage;StageReachedAt=now;Touch("sga-sla-worker");return true;}
 public void Close(string reason,DateTimeOffset now){if(!Active)return;Active=false;CloseReason=reason;ClosedAt=now;Touch("sga-sla-worker");}
}
public sealed class TicketSlaDelivery:AuditableEntity
{
 private TicketSlaDelivery(){}
 public TicketSlaDelivery(Guid alertId,Guid userId,string stage,string role){AlertId=alertId;UserId=userId;Stage=stage;RecipientRole=role;CreatedBy="sga-sla-worker";}
 public Guid AlertId{get;private set;}
 public Guid UserId{get;private set;}
 public string Stage{get;private set;}="";
 public string RecipientRole{get;set;}="";
 public DateTimeOffset? ReadAt{get;private set;}
 public DateTimeOffset? WithdrawnAt{get;private set;}
 public void MarkRead(DateTimeOffset now){ReadAt??=now;}
 public void Withdraw(DateTimeOffset? now){WithdrawnAt=now;}
}
public sealed class TicketSlaMonitor
{
 public int Id{get;set;}=1;
 public DateTimeOffset LastRunAt{get;set;}
 public DateTimeOffset? LastSuccessAt{get;set;}
 public string ResultCode{get;set;}="";
 public int Scanned{get;set;}
 public int Failed{get;set;}
}
