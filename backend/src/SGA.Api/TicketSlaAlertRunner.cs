using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
using System.Text.Json;
namespace SGA.Api;
public sealed record AlertPerson(Guid Id,string FullName,Guid DepartmentId,bool Admin);
public sealed record AlertScanResult(bool Busy,int Scanned,int Alerts,int Deliveries,int Failed);
public static class TicketSlaAlertLogic
{
 public static string? Stage(ServiceTicket t,string target,DateTimeOffset now){
 if(!t.SlaAlertsEnabled||t.SlaAlertCycleId==Guid.Empty||t.State is "Resolved" or "Closed")return null;
 var due=target=="Response"?t.FirstRespondedAt.HasValue?null:t.FirstResponseDueAt:target=="Resolution"&&!t.SlaPausedAt.HasValue?t.DueAt:(DateTimeOffset?)null;if(!due.HasValue)return null;
 var calendar=TicketWorkingClock.Read(t.CalendarSnapshotJson);
 if(now>due.Value){return TicketWorkingClock.Elapsed(due.Value,now,calendar)>=TimeSpan.FromMinutes(t.SlaEscalationMinutes)?"Escalated":"Overdue";}
 return TicketWorkingClock.IsOpen(now,calendar)&&TicketWorkingClock.Elapsed(now,due.Value,calendar)<=TimeSpan.FromMinutes(t.SlaWarningMinutes)?"Risk":null;
 }
 public static string? CloseReason(ServiceTicket t,TicketSlaAlert a){
 if(!t.SlaAlertsEnabled)return "Disabled";if(t.State is "Resolved" or "Closed")return "TicketCompleted";if(a.CycleId!=t.SlaAlertCycleId)return "NewCycle";
 if(a.Target=="Response"&&t.FirstRespondedAt.HasValue)return "ResponseRecorded";if(a.Target=="Resolution"&&t.SlaPausedAt.HasValue)return "Paused";
 if(a.DueAt!=(a.Target=="Response"?t.FirstResponseDueAt:t.DueAt))return "DeadlineChanged";return null;
 }
 public static (Dictionary<Guid,string> Recipients,string Issues) Recipients(ServiceTicket t,Guid? manager,string stage,IEnumerable<AlertPerson> people){
 var users=people.ToList();var recipients=new Dictionary<Guid,string>();var issues=new List<string>();
 bool Eligible(AlertPerson p)=>p.Admin||p.DepartmentId==t.DepartmentId;
 void Add(Guid? id,string role,string issue){var p=users.FirstOrDefault(x=>x.Id==id&&Eligible(x));if(p==null){issues.Add(issue);return;}if(recipients.ContainsKey(p.Id))recipients[p.Id]="AssignedAndManager";else recipients[p.Id]=role;}
 Add(t.AssignedUserId,"Assigned",t.AssignedUserId.HasValue?"ASSIGNEE_UNAVAILABLE":"NO_ASSIGNEE");
 if(stage!="Risk")Add(manager,"Manager",manager.HasValue?"MANAGER_UNAVAILABLE":"NO_MANAGER");
 if(issues.Count>0)foreach(var p in users.Where(x=>x.Admin))if(!recipients.ContainsKey(p.Id))recipients[p.Id]="AdminFallback";
 if(recipients.Count==0)issues.Add("NO_AUTHORIZED_RECIPIENT");return(recipients,string.Join(",",issues));
 }
}
public sealed class TicketSlaAlertRunner(IServiceScopeFactory scopes,ILogger<TicketSlaAlertRunner> logger)
{
 public const int BatchSize=200;
 public static IQueryable<AlertPerson> EligiblePeople(SgaDbContext db,Guid? assigned=null,Guid? manager=null,bool all=true)=>from u in db.UserAccounts.AsNoTracking() where u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id&&!l.MustChangePassword&&(db.LoginModuleAccesses.Any(m=>m.LoginId==l.Id&&m.Tickets)||db.UserRoles.Any(ur=>ur.UserId==l.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="SGA.Admin")))) where all||u.Id==assigned||u.Id==manager||db.Users.Any(l=>l.UserAccountId==u.Id&&!l.MustChangePassword&&db.UserRoles.Any(ur=>ur.UserId==l.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="SGA.Admin"))) select new AlertPerson(u.Id,u.FullName,u.DepartmentId,db.Users.Any(l=>l.UserAccountId==u.Id&&!l.MustChangePassword&&db.UserRoles.Any(ur=>ur.UserId==l.Id&&db.Roles.Any(r=>r.Id==ur.RoleId&&r.Name=="SGA.Admin"))));
 public static void Audit(SgaDbContext db,string action,Guid id,object metadata){db.AuditEvents.Add(new AuditEvent("sga-sla-worker",action,"TicketSlaAlert",id.ToString(),null,JsonSerializer.Serialize(metadata),description:action));}
 public async Task<AlertScanResult> Run(CancellationToken ct){
 await using var scope=scopes.CreateAsyncScope();var db=scope.ServiceProvider.GetRequiredService<SgaDbContext>();await using var tx=await db.Database.BeginTransactionAsync(ct);
 await using(var command=db.Database.GetDbConnection().CreateCommand()){command.Transaction=tx.GetDbTransaction();command.CommandText="SELECT pg_try_advisory_xact_lock(739462008219)";if(!(bool)(await command.ExecuteScalarAsync(ct))!)return new(true,0,0,0,0);}
 var now=DateTimeOffset.UtcNow;var ids=await db.ServiceTickets.Where(t=>t.SlaAlertsEnabled&&t.State!="Resolved"&&t.State!="Closed"||db.TicketSlaAlerts.Any(a=>a.TicketId==t.Id&&a.Active)).OrderBy(t=>t.SlaAlertsCheckedAt??DateTimeOffset.MinValue).ThenBy(t=>t.CreatedAt).ThenBy(t=>t.Id).Select(t=>t.Id).Take(BatchSize).ToListAsync(ct);
 int scanned=0,alerts=0,deliveries=0,failed=0;
 foreach(var id in ids){ct.ThrowIfCancellationRequested();await tx.CreateSavepointAsync("ticket_alert",ct);db.ChangeTracker.Clear();try{
 var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE SKIP LOCKED").SingleOrDefaultAsync(ct);if(t==null){await tx.ReleaseSavepointAsync("ticket_alert",ct);continue;}
 var checkedAt=DateTimeOffset.UtcNow;var result=await Process(db,t,checkedAt,ct);t.MarkAlertsChecked(checkedAt);await db.SaveChangesAsync(ct);scanned++;alerts+=result.Alerts;deliveries+=result.Deliveries;
 }catch(Exception e)when(e is ArgumentException or JsonException or DbUpdateException){await tx.RollbackToSavepointAsync("ticket_alert",ct);db.ChangeTracker.Clear();await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE sga.service_tickets SET \"SlaAlertsCheckedAt\"={now} WHERE \"Id\"={id}",ct);failed++;logger.LogWarning("SLA alert processing rejected for ticket {TicketId}; review its rule/calendar and migrations.",id);}
 await tx.ReleaseSavepointAsync("ticket_alert",ct);
 }
 db.ChangeTracker.Clear();var monitor=await db.TicketSlaMonitors.SingleOrDefaultAsync(x=>x.Id==1,ct);if(monitor==null){monitor=new();db.TicketSlaMonitors.Add(monitor);}monitor.LastRunAt=DateTimeOffset.UtcNow;monitor.Scanned=scanned;monitor.Failed=failed;monitor.ResultCode=failed==0?"SUCCESS":"PARTIAL_FAILURE";if(failed==0)monitor.LastSuccessAt=monitor.LastRunAt;await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return new(false,scanned,alerts,deliveries,failed);
 }
 private static async Task<(int Alerts,int Deliveries)> Process(SgaDbContext db,ServiceTicket t,DateTimeOffset now,CancellationToken ct){
 int changed=0,sent=0;var active=await db.TicketSlaAlerts.Where(a=>a.TicketId==t.Id&&a.Active).ToListAsync(ct);
 foreach(var a in active){var reason=TicketSlaAlertLogic.CloseReason(t,a);if(reason==null)continue;a.Close(reason,now);Audit(db,"CLOSE_TICKET_SLA_ALERT",a.Id,new{t.Id,a.Target,reason});}
 foreach(var target in new[]{"Response","Resolution"}){
 var stage=TicketSlaAlertLogic.Stage(t,target,now);
 var a=await db.TicketSlaAlerts.SingleOrDefaultAsync(x=>x.TicketId==t.Id&&x.CycleId==t.SlaAlertCycleId&&x.Target==target,ct);if(stage==null){if(a==null||!a.Active)continue;stage=a.Stage;}bool raised=false;
 if(a==null){a=new(t.Id,t.SlaAlertCycleId,target,stage,target=="Response"?t.FirstResponseDueAt!.Value:t.DueAt,now);db.TicketSlaAlerts.Add(a);raised=true;}else if(!a.Active)continue;else raised=a.Advance(stage,now);
 if(raised){changed++;Audit(db,"RAISE_TICKET_SLA_ALERT",a.Id,new{ticketId=t.Id,a.CycleId,a.Target,a.Stage,a.DueAt,detectedAt=now});db.TicketEntries.Add(new TicketEntry(t.Id,"SLA_ALERT",(target=="Response"?"Primeira resposta":"Resolução")+" · "+(a.Stage=="Risk"?"Próximo do vencimento":a.Stage=="Overdue"?"Prazo vencido":"Escalonado por atraso")+". Alerta interno; não altera o responsável nem o SLA.",true,"sga-sla-worker"));}
 var manager=await db.Departments.Where(d=>d.Id==t.DepartmentId).Select(d=>d.ManagerUserId).SingleOrDefaultAsync(ct);
 var candidates=await EligiblePeople(db,t.AssignedUserId,manager,false).ToListAsync(ct);
 var selected=TicketSlaAlertLogic.Recipients(t,manager,a.Stage,candidates);var beforeIssues=a.RecipientIssues;var beforeCount=a.CurrentRecipients;a.RecipientIssues=selected.Issues;a.CurrentRecipients=selected.Recipients.Count;
 if(beforeIssues!=a.RecipientIssues||beforeCount!=a.CurrentRecipients)Audit(db,"RECONCILE_SLA_ALERT_RECIPIENTS",a.Id,new{ticketId=t.Id,a.RecipientIssues,a.CurrentRecipients});
 var existing=await db.TicketSlaDeliveries.Where(d=>d.AlertId==a.Id&&d.Stage==a.Stage).ToListAsync(ct);
 foreach(var delivery in existing){var allowed=selected.Recipients.ContainsKey(delivery.UserId);if(!allowed&&delivery.WithdrawnAt==null){delivery.Withdraw(now);Audit(db,"WITHDRAW_SLA_ALERT_NOTICE",a.Id,new{delivery.UserId,a.Stage});}else if(allowed&&delivery.WithdrawnAt!=null){delivery.Withdraw(null);Audit(db,"RESTORE_SLA_ALERT_NOTICE",a.Id,new{delivery.UserId,a.Stage});}}
 foreach(var person in selected.Recipients){var existingDelivery=existing.FirstOrDefault(x=>x.UserId==person.Key);if(existingDelivery!=null){if(existingDelivery.RecipientRole!=person.Value)Audit(db,"UPDATE_SLA_NOTICE_ROLE",a.Id,new{existingDelivery.UserId,previousRole=existingDelivery.RecipientRole,newRole=person.Value,a.Stage});existingDelivery.RecipientRole=person.Value;continue;}db.TicketSlaDeliveries.Add(new(a.Id,person.Key,a.Stage,person.Value));sent++;Audit(db,"DELIVER_SLA_ALERT_IN_APP",a.Id,new{userId=person.Key,role=person.Value,a.Stage});}
 }
 return(changed,sent);
 }
}
public sealed class TicketSlaAlertWorker(TicketSlaAlertRunner runner,ILogger<TicketSlaAlertWorker> logger):BackgroundService
{
 protected override async Task ExecuteAsync(CancellationToken stoppingToken){using var timer=new PeriodicTimer(TimeSpan.FromSeconds(60));while(!stoppingToken.IsCancellationRequested){try{await runner.Run(stoppingToken);}catch(OperationCanceledException)when(stoppingToken.IsCancellationRequested){break;}catch{logger.LogWarning("SLA alert scan failed. Check database connectivity, migrations and runner status.");}try{if(!await timer.WaitForNextTickAsync(stoppingToken))break;}catch(OperationCanceledException){break;}}}
}
