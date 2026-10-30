using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record TicketAccessSelection(Guid AssetId,Guid ProfileId,string Scope,string Environment,DateOnly StartDate,DateOnly? EndDate);
public sealed record TicketAccessDecision(Guid Revision,string? Action,string? Reason);
public sealed record LicenseInput(int? Capacity,int? PreviousCapacity,DateTimeOffset? ExpectedUpdatedAt,string? Reason);
public sealed record CoordinatorInput(Guid? UserId,Guid? PreviousUserId,DateTimeOffset? ExpectedUpdatedAt,string? Reason);
public sealed record LicenseBalance(int Assigned,int Reserved,int Occupied,int? Capacity){public int? Available=>Capacity.HasValue?Math.Max(0,Capacity.Value-Occupied):null;}
public static class TicketAccessEndpoints
{
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 private static IResult Bad(string s)=>Results.BadRequest(new{message=s});
 public static void MapTicketAccess(this WebApplication app){
  var g=app.MapGroup("/api/v1/auth/access-administration").RequireAuthorization("SgaAdmin");
  g.MapGet("",Administration);g.MapPost("/departments/{id:guid}/coordinator",Coordinator);g.MapPost("/assets/{id:guid}/licenses",ConfigureLicenses);
 }
 // Shared transactional lock across every approval/provisioning route, including legacy routes.
 // Existing employee lock is always taken first; capacity administration never locks employees.
 public static async Task LicenseLock(SgaDbContext db,CancellationToken ct)=>await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(734719042)",ct);
 public static IQueryable<Guid> AssignedUsers(SgaDbContext db,Guid asset)=>db.UserAccesses.Where(x=>x.AssetId==asset&&(x.IsActive||x.IsSuspended)).Select(x=>x.UserId).Distinct();
 public static IQueryable<Guid> ReservedUsers(SgaDbContext db,Guid asset)=>db.AccessRequests.Where(x=>x.AssetId==asset&&x.Status==AccessRequestStatus.Approved).Select(x=>x.TargetUserId).Distinct();
 public static async Task<LicenseBalance> Balance(SgaDbContext db,Guid asset,int? capacity,CancellationToken ct){var assigned=AssignedUsers(db,asset);var reserved=ReservedUsers(db,asset).Where(x=>!assigned.Contains(x));var a=await assigned.CountAsync(ct);var b=await reserved.CountAsync(ct);return new(a,b,a+b,capacity);}
 public static bool Fits(int? capacity,int occupied,bool alreadyHeld)=>!capacity.HasValue||occupied+(alreadyHeld?0:1)<=capacity.Value;
 public static async Task EnsureCapacity(SgaDbContext db,Guid asset,Guid user,CancellationToken ct){
  var a=await db.Assets.AsNoTracking().SingleAsync(x=>x.Id==asset,ct);if(!a.LicenseCapacity.HasValue)return;
  var b=await Balance(db,asset,a.LicenseCapacity,ct);var held=await AssignedUsers(db,asset).AnyAsync(x=>x==user,ct)||await ReservedUsers(db,asset).AnyAsync(x=>x==user,ct);
  if(!Fits(a.LicenseCapacity,b.Occupied,held))throw new ArgumentException("Sem licenças disponíveis em "+a.Name+". Disponíveis: "+b.Available+". Ajuste a contratação ou libere uma licença antes de aprovar.");
 }
 private static async Task<bool> EligibleManager(SgaDbContext db,Department d,CancellationToken ct)=>d.IsActive&&d.ManagerUserId.HasValue&&await db.UserAccounts.AnyAsync(x=>x.Id==d.ManagerUserId&&x.DepartmentId==d.Id&&x.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==x.Id),ct);
 public static bool CanApprove(Guid viewer,Guid? manager)=>manager.HasValue&&viewer==manager.Value;
 private static async Task<bool> CanRead(SgaDbContext db,TicketAccessPlan p,ServiceTicket t,TicketViewer v,CancellationToken ct)=>TicketEndpoints.Operates(t,v)||t.RequesterUserId==v.Id||await db.Departments.AnyAsync(d=>d.Id==p.DepartmentId&&d.ManagerUserId==v.Id,ct);
 public static async Task Prepare(SgaDbContext db,ServiceTicket t,TicketCategory category,TicketCreateInput input,TicketViewer viewer,string actor,CancellationToken ct){
  if(!category.AccessOnboarding){if(input.Accesses?.Length>0)throw new ArgumentException("Selecione a categoria de liberação de acessos.");return;}
  if(category.HrAction!="None"||category.CreatesIncident||category.DepartmentId!=t.DepartmentId)throw new ArgumentException("Categoria de liberação inválida. Configure o departamento executor.");
  if(input.EmployeeId==null||input.EffectiveDate!=null||input.LeaveEndDate!=null||input.Accesses==null||input.Accesses.Length>30||(input.Accesses.Length==0&&(input.EquipmentIds?.Length??0)==0))throw new ArgumentException("Selecione um funcionário e ao menos um acesso ou equipamento (até 30 acessos e 20 equipamentos).");
  var u=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={input.EmployeeId.Value} FOR UPDATE").SingleOrDefaultAsync(ct)??throw new ArgumentException("Funcionário não encontrado.");
  if(u.Status is not (UserStatus.Active or UserStatus.PendingActivation))throw new ArgumentException("A admissão exige funcionário ativo ou pendente de ativação. Suspensos/inativos seguem seu fluxo próprio.");
  var dept=await db.Departments.FromSqlInterpolated($"SELECT * FROM sga.departments WHERE \"Id\"={u.DepartmentId} FOR UPDATE").SingleAsync(ct);
  if(!await EligibleManager(db,dept,ct))throw new ArgumentException("Defina um coordenador ativo com login no departamento de destino antes da solicitação.");
  if(await db.TicketAccessPlans.AnyAsync(p=>p.EmployeeId==u.Id&&(p.State=="PendingApproval"||p.State=="Approved"),ct))throw new ArgumentException("Há uma liberação em aberto para este funcionário. Conclua ou cancele antes de abrir outra.");
  var plan=new TicketAccessPlan(t.Id,u.Id,dept.Id,actor);db.TicketAccessPlans.Add(plan);var requests=new List<AccessRequest>();var unique=new HashSet<string>();
  foreach(var s in input.Accesses){
   if(string.IsNullOrWhiteSpace(s.Scope)||s.Scope.Trim().Length>300||string.IsNullOrWhiteSpace(s.Environment)||s.Environment.Trim().Length>30||s.StartDate==default||s.EndDate<s.StartDate||s.EndDate<TicketHrEndpoints.Today())throw new ArgumentException("Informe escopo (300), ambiente (30), início e período válido para cada acesso.");
   if(!unique.Add(s.AssetId+"|"+s.ProfileId+"|"+s.Scope.Trim()+"|"+s.Environment.Trim().ToUpperInvariant()))throw new ArgumentException("Há acessos repetidos na solicitação.");
   if(!await db.Assets.AnyAsync(a=>a.Id==s.AssetId&&a.IsActive,ct)||!await db.AccessProfiles.AnyAsync(p=>p.Id==s.ProfileId&&p.AssetId==s.AssetId&&p.IsActive,ct))throw new ArgumentException("Sistema e perfil precisam estar ativos e vinculados entre si.");
   if(await db.UserAccesses.AnyAsync(a=>a.UserId==u.Id&&a.AssetId==s.AssetId&&a.ProfileId==s.ProfileId&&a.Scope==s.Scope.Trim()&&a.Environment==s.Environment.Trim().ToUpperInvariant()&&(a.IsActive||a.IsSuspended),ct))throw new ArgumentException("O funcionário já possui esse acesso, ativo ou suspenso.");
   await ValidateProfile(db,s.AssetId,s.ProfileId,ct);
   var request=new AccessRequest(viewer.Id,u.Id,s.AssetId,s.ProfileId,s.Scope,s.Environment,input.Description!,s.StartDate,s.EndDate);requests.Add(request);db.AccessRequests.Add(request);db.TicketAccessItems.Add(new TicketAccessItem(plan.Id,request.Id,actor));
  }
  if(CanApprove(viewer.Id,dept.ManagerUserId)){
   await LicenseLock(db,ct);foreach(var asset in requests.Select(x=>x.AssetId).Distinct())await EnsureCapacity(db,asset,u.Id,ct);
   foreach(var request in requests)ApproveRequest(db,request,viewer.Id,"Aprovação automática: solicitação aberta pelo coordenador do departamento de destino.",actor);
   plan.Approve(viewer.Id,"Aprovação automática pelo coordenador solicitante.",actor);db.TicketEntries.Add(new TicketEntry(t.Id,"ACCESS_APPROVED","Acessos aprovados automaticamente pelo coordenador solicitante; aguardando Infraestrutura.",false,actor));
  }
  Audit(db,t,plan,actor,"ACCESS_PLAN_CREATED",new{automaticApproval=plan.State=="Approved",requests=requests.Select(x=>new{x.Id,x.AssetId,x.ProfileId,x.Scope,x.Environment,x.StartDate,x.EndDate}),departmentId=dept.Id,managerUserId=dept.ManagerUserId});
 }
 private static async Task ValidateProfile(SgaDbContext db,Guid asset,Guid profile,CancellationToken ct){
  if(!await db.Assets.AnyAsync(x=>x.Id==asset&&x.IsActive,ct)||!await db.AccessProfiles.AnyAsync(x=>x.Id==profile&&x.AssetId==asset&&x.IsActive,ct))throw new ArgumentException("Sistema/perfil inativo ou incompatível.");
  var permissionIds=await db.ProfilePermissions.Where(x=>x.ProfileId==profile).Select(x=>x.PermissionId).ToListAsync(ct);
  if(permissionIds.Count==0||await db.Permissions.CountAsync(x=>permissionIds.Contains(x.Id)&&x.AssetId==asset&&x.IsActive,ct)!=permissionIds.Count)throw new ArgumentException("O perfil precisa possuir permissões válidas e ativas no sistema.");
 }
 private static void ApproveRequest(SgaDbContext db,AccessRequest request,Guid manager,string reason,string actor){var a=new AccessApproval(request.Id,manager,"DepartmentCoordinator");a.Approve(reason,actor);request.MarkApproved(actor);db.AccessApprovals.Add(a);}
 private static void Audit(SgaDbContext db,ServiceTicket t,TicketAccessPlan p,string actor,string action,object? detail=null){db.AuditEvents.Add(new AuditEvent(actor,action,"TicketAccessPlan",p.Id.ToString(),null,JsonSerializer.Serialize(new{p.TicketId,p.EmployeeId,p.DepartmentId,p.State,p.ApprovedBy,p.ApprovedAt,detail}),description:p.DecisionReason));}
 public static async Task<IResult> Options(SgaDbContext db,HttpContext h,CancellationToken ct){
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();h.Response.Headers.CacheControl="no-store";
  var search=h.Request.Query["search"].ToString().Trim().ToLowerInvariant();if(search.Length>180)return Bad("Pesquise com até 180 caracteres.");
  // Search returns only identifiers needed to open an internal request, never credentials or grants.
  var employees=await(from u in db.UserAccounts.AsNoTracking() join d in db.Departments on u.DepartmentId equals d.Id where (u.Status==UserStatus.Active||u.Status==UserStatus.PendingActivation)&&(search==""||u.FullName.ToLower().Contains(search)||u.CorporateEmail.ToLower().Contains(search)) orderby u.FullName,u.Id select new{u.Id,u.FullName,u.CorporateEmail,u.DepartmentId,department=d.Name,d.ManagerUserId,status=u.Status.ToString()}).Take(201).ToListAsync(ct);
  var assets=await db.Assets.AsNoTracking().Where(a=>a.IsActive).OrderBy(a=>a.Name).Select(a=>new{a.Id,a.Name,a.Environment,a.LicenseCapacity}).ToListAsync(ct);
  var profiles=await db.AccessProfiles.AsNoTracking().Where(p=>p.IsActive&&db.Assets.Any(a=>a.Id==p.AssetId&&a.IsActive)).OrderBy(p=>p.Name).Select(p=>new{p.Id,p.AssetId,p.Name}).ToListAsync(ct);
  return Results.Ok(new{employees=employees.Take(200),truncated=employees.Count>200,assets,profiles});
 }
 public static async Task<IResult> Detail(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct){
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();h.Response.Headers.CacheControl="no-store";await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
  var p=await db.TicketAccessPlans.AsNoTracking().SingleOrDefaultAsync(x=>x.TicketId==id,ct);var t=await db.ServiceTickets.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(p==null||t==null||!await CanRead(db,p,t,v,ct))return Results.NotFound();
  var employee=await db.UserAccounts.AsNoTracking().SingleAsync(x=>x.Id==p.EmployeeId,ct);var dept=await db.Departments.AsNoTracking().SingleAsync(x=>x.Id==p.DepartmentId,ct);var manager=await db.UserAccounts.Where(x=>x.Id==dept.ManagerUserId).Select(x=>x.FullName).SingleOrDefaultAsync(ct);
  var items=await(from i in db.TicketAccessItems join r in db.AccessRequests on i.AccessRequestId equals r.Id join a in db.Assets on r.AssetId equals a.Id join profile in db.AccessProfiles on r.ProfileId equals profile.Id where i.PlanId==p.Id orderby a.Name,profile.Name select new{i.Id,i.AccessRequestId,i.UserAccessId,r.AssetId,asset=a.Name,profile=profile.Name,r.Scope,r.Environment,r.StartDate,r.EndDate,status=r.Status.ToString()}).ToListAsync(ct);
  var balances=new List<object>();foreach(var a in items.Select(i=>i.AssetId).Distinct()){var asset=await db.Assets.AsNoTracking().SingleAsync(x=>x.Id==a,ct);balances.Add(new{assetId=a,asset.Name,balance=await Balance(db,a,asset.LicenseCapacity,ct)});}
  var valid=employee.DepartmentId==p.DepartmentId&&await EligibleManager(db,dept,ct);return Results.Ok(new{plan=p,employee=new{employee.FullName,employee.CorporateEmail,status=employee.Status.ToString()},department=dept.Name,manager,items,balances,canApprove=valid&&p.State=="PendingApproval"&&CanApprove(v.Id,dept.ManagerUserId),canProvision=valid&&p.State=="Approved"&&TicketEndpoints.Operates(t,v),canCancel=(p.State is "PendingApproval" or "Approved")&&(TicketEndpoints.Operates(t,v)||t.RequesterUserId==v.Id||CanApprove(v.Id,dept.ManagerUserId)),valid,revision=p.Revision});
 }
 public static async Task<IResult> Decide(Guid id,TicketAccessDecision i,SgaDbContext db,HttpContext h,CancellationToken ct){
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();var reason=i.Reason?.Trim()??"";if(reason.Length is <1 or >1000)return Bad("Justifique em até 1000 caracteres.");
  await using var tx=await db.Database.BeginTransactionAsync(ct);var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);var p=await db.TicketAccessPlans.SingleOrDefaultAsync(x=>x.TicketId==id,ct);if(t==null||p==null||!await CanRead(db,p,t,v,ct))return Results.NotFound();if(p.Revision!=i.Revision)return Results.Conflict(new{message="Plano alterado. Atualize os detalhes."});
  var u=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={p.EmployeeId} FOR UPDATE").SingleAsync(ct);var dept=await db.Departments.FromSqlInterpolated($"SELECT * FROM sga.departments WHERE \"Id\"={p.DepartmentId} FOR UPDATE").SingleAsync(ct);
  var actor=Actor(h);var items=await db.TicketAccessItems.Where(x=>x.PlanId==p.Id).ToListAsync(ct);var ids=items.Select(x=>x.AccessRequestId).ToArray();var requests=await db.AccessRequests.Where(x=>ids.Contains(x.Id)).ToListAsync(ct);
  try{
   if(i.Action=="cancel"){
    if(!TicketEndpoints.Operates(t,v)&&t.RequesterUserId!=v.Id&&!CanApprove(v.Id,dept.ManagerUserId))return Results.Forbid();p.Cancel(reason,actor);await TicketEquipmentEndpoints.CancelReserved(db,t,reason,actor,ct);foreach(var r in requests)if(r.Status is AccessRequestStatus.PendingApproval or AccessRequestStatus.Approved)r.CancelForOffboarding(actor);
   }else{
    if(u.DepartmentId!=p.DepartmentId||!await EligibleManager(db,dept,ct))return Bad("Departamento ou coordenador indisponível/alterado. Cancele e abra nova solicitação para o destino atual.");
    if(u.Status is not (UserStatus.Active or UserStatus.PendingActivation))return Bad("Funcionário inativo ou suspenso. Este fluxo não reativa desligamentos ou férias.");
    if(i.Action is "approve" or "reject"){
     if(!CanApprove(v.Id,dept.ManagerUserId))return Results.Forbid();if(p.State!="PendingApproval"||requests.Any(r=>r.Status!=AccessRequestStatus.PendingApproval))return Bad("As solicitações não estão mais pendentes. Confira o histórico e cancele se necessário.");
     if(i.Action=="approve"){
      foreach(var r in requests)await ValidateProfile(db,r.AssetId,r.ProfileId,ct);
      await LicenseLock(db,ct);foreach(var a in requests.Select(x=>x.AssetId).Distinct())await EnsureCapacity(db,a,u.Id,ct);
      foreach(var r in requests)ApproveRequest(db,r,v.Id,reason,actor);p.Approve(v.Id,reason,actor);
     }else{foreach(var r in requests)r.MarkRejected(actor);p.Reject(reason,actor);}
    }else if(i.Action=="provision"){
     if(!TicketEndpoints.Operates(t,v))return Results.Forbid();if(p.State!="Approved"||p.ApprovedBy!=dept.ManagerUserId||requests.Any(r=>r.Status!=AccessRequestStatus.Approved))return Bad("Exige aprovação vigente do coordenador e todas as solicitações aprovadas. Se houve mudança, cancele e abra novamente.");
     if(t.State is not ("InProgress" or "Pending")||!t.AssignedUserId.HasValue||!await db.UserAccounts.AnyAsync(x=>x.Id==t.AssignedUserId&&x.Status==UserStatus.Active,ct))return Bad("Inicie o atendimento e defina um responsável ativo antes de provisionar.");
     var today=TicketHrEndpoints.Today();if(requests.Any(r=>r.StartDate>today||r.EndDate<today))return Bad("Aguarde a data inicial ou refaça a solicitação com período válido.");
     await LicenseLock(db,ct);
     foreach(var r in requests){
      if(!await db.Assets.AnyAsync(x=>x.Id==r.AssetId&&x.IsActive,ct)||!await db.AccessProfiles.AnyAsync(x=>x.Id==r.ProfileId&&x.AssetId==r.AssetId&&x.IsActive,ct))return Bad("Sistema/perfil desativado. Cancele e refaça a solicitação.");
      if(await db.UserAccesses.AnyAsync(a=>a.UserId==u.Id&&a.AssetId==r.AssetId&&a.ProfileId==r.ProfileId&&a.Scope==r.Scope&&a.Environment==r.Environment&&(a.IsActive||a.IsSuspended),ct))return Bad("Há acesso equivalente ativo ou suspenso. Cancele e revise a solicitação.");
      await ValidateProfile(db,r.AssetId,r.ProfileId,ct);await EnsureCapacity(db,r.AssetId,u.Id,ct);var grant=new UserAccess(u.Id,r.AssetId,r.ProfileId,r.Scope,r.Environment,r.StartDate,r.EndDate);db.UserAccesses.Add(grant);items.Single(x=>x.AccessRequestId==r.Id).Provisioned(grant.Id,actor);r.MarkProvisioned(actor);db.AuditEvents.Add(new AuditEvent(actor,"PROVISION_ACCESS_REQUEST",nameof(UserAccess),grant.Id.ToString(),null,JsonSerializer.Serialize(new{requestId=r.Id,ticketId=t.Id,planId=p.Id,grant.UserId,grant.AssetId,grant.ProfileId,grant.Scope,grant.Environment,grant.StartDate,grant.EndDate}),description:reason));
     }
     if(u.Status==UserStatus.PendingActivation){u.Activate(actor);db.AuditEvents.Add(new AuditEvent(actor,"ONBOARDING_ACTIVATE_USER",nameof(UserAccount),u.Id.ToString(),"PendingActivation","Active",description:reason));}p.Provision(reason,actor);
    }else return Bad("Ação inválida.");
   }
   t.Change(actor);Audit(db,t,p,actor,"ACCESS_PLAN_"+i.Action?.ToUpperInvariant(),new{reason,requests=requests.Select(x=>new{x.Id,x.Status})});   db.TicketEntries.Add(new TicketEntry(t.Id,"ACCESS_PLAN","Liberação de acessos · "+p.State+": "+reason,false,actor));
   await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Liberação atualizada: "+p.State,state=p.State});
  }catch(ArgumentException e){return Bad(e.Message);}catch(DbUpdateConcurrencyException){return Results.Conflict(new{message="Registro alterado. Atualize antes de executar."});}
 }
 private static async Task<IResult> Administration(SgaDbContext db,HttpContext h,CancellationToken ct){h.Response.Headers.CacheControl="no-store";await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);var departments=await db.Departments.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.ManagerUserId,x.UpdatedAt,manager=db.UserAccounts.Where(u=>u.Id==x.ManagerUserId).Select(u=>u.FullName).FirstOrDefault()}).ToListAsync(ct);var users=await db.UserAccounts.AsNoTracking().Where(u=>u.Status==UserStatus.Active&&db.Users.Any(l=>l.UserAccountId==u.Id)).OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName,u.DepartmentId}).ToListAsync(ct);var assets=await db.Assets.AsNoTracking().OrderBy(a=>a.Name).ToListAsync(ct);var licenses=new List<object>();foreach(var a in assets)licenses.Add(new{a.Id,a.Name,a.LicenseCapacity,a.UpdatedAt,balance=await Balance(db,a.Id,a.LicenseCapacity,ct)});return Results.Ok(new{departments,users,licenses});}
 private static async Task<IResult> Coordinator(Guid id,CoordinatorInput i,SgaDbContext db,HttpContext h,CancellationToken ct){if(string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Length>1000)return Bad("Justifique em até 1000 caracteres.");await using var tx=await db.Database.BeginTransactionAsync(ct);var d=await db.Departments.FromSqlInterpolated($"SELECT * FROM sga.departments WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);if(d==null)return Results.NotFound();if(d.ManagerUserId!=i.PreviousUserId||d.UpdatedAt!=i.ExpectedUpdatedAt)return Results.Conflict(new{message="Departamento alterado. Atualize."});if(i.UserId.HasValue&&!await db.UserAccounts.AnyAsync(u=>u.Id==i.UserId&&u.Status==UserStatus.Active&&u.DepartmentId==id&&db.Users.Any(l=>l.UserAccountId==u.Id),ct))return Bad("Coordenador deve estar ativo, com login e pertencer ao departamento.");var previous=d.ManagerUserId;d.SetServiceManager(i.UserId,Actor(h));db.AuditEvents.Add(new AuditEvent(Actor(h),"SET_DEPARTMENT_COORDINATOR","Department",d.Id.ToString(),JsonSerializer.Serialize(new{managerUserId=previous}),JsonSerializer.Serialize(new{d.ManagerUserId}),description:i.Reason));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Coordenador atualizado. Este vínculo também será usado nos alertas de SLA."});}
 private static async Task<IResult> ConfigureLicenses(Guid id,LicenseInput i,SgaDbContext db,HttpContext h,CancellationToken ct){if(i.Capacity<0||string.IsNullOrWhiteSpace(i.Reason)||i.Reason.Length>1000)return Bad("Informe quantidade não negativa (ou sem limite) e justificativa.");await using var tx=await db.Database.BeginTransactionAsync(ct);await LicenseLock(db,ct);var a=await db.Assets.FromSqlInterpolated($"SELECT * FROM sga.assets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);if(a==null)return Results.NotFound();if(a.LicenseCapacity!=i.PreviousCapacity||a.UpdatedAt!=i.ExpectedUpdatedAt)return Results.Conflict(new{message="Produto alterado. Atualize."});var b=await Balance(db,id,i.Capacity,ct);if(i.Capacity.HasValue&&i.Capacity<b.Occupied)return Bad("Contratação não pode ser menor que as licenças atribuídas e reservadas ("+b.Occupied+").");var previous=a.LicenseCapacity;a.ConfigureLicenses(i.Capacity,Actor(h));db.AuditEvents.Add(new AuditEvent(Actor(h),"CONFIGURE_PRODUCT_LICENSES","ManagedAsset",id.ToString(),JsonSerializer.Serialize(new{capacity=previous}),JsonSerializer.Serialize(new{capacity=a.LicenseCapacity}),description:i.Reason));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Licenciamento atualizado."});}
}
