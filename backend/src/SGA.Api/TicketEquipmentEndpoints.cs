using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record EquipmentDecision(Guid Revision,string? Action,string? Reason,Guid? ReplacementId,DateOnly Date,DateOnly? ExpectedReturnOn,string? Condition,string? Accessories,string? Notes);
public static class TicketEquipmentEndpoints {
 private static IResult Bad(string s)=>Results.BadRequest(new{message=s});
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 public static bool CanManage(ServiceTicket t,TicketViewer v,HttpContext h)=>TicketEndpoints.Operates(t,v)&&ModuleAccessEndpoints.Has(h,"Notebooks");
 public static void Routes(RouteGroupBuilder g) {
  g.MapGet("/equipment-options",Options);g.MapGet("/{id:guid}/equipment",Detail);
  g.MapPost("/{id:guid}/equipment/{allocationId:guid}",Decide);
 }
 private static IQueryable<Notebook> Available(SgaDbContext db)=>db.Notebooks.Where(n=>n.Status=="Available"&&!AssetMaintenanceEndpoints.Open(db).Any(m=>m.NotebookId==n.Id)&&!db.NotebookCustodies.Any(c=>c.NotebookId==n.Id&&c.ReturnedOn==null)&&!db.TicketEquipmentAllocations.Any(a=>a.NotebookId==n.Id&&a.State=="Reserved"));
 public static async Task<IResult> Options(SgaDbContext db,HttpContext h,CancellationToken ct) {
  if(await TicketEndpoints.Viewer(db,h,ct)==null)return Results.Unauthorized();h.Response.Headers.CacheControl="no-store";
  if(!Guid.TryParse(h.Request.Query["categoryId"],out var categoryId)||!await db.TicketCategories.AnyAsync(c=>c.Id==categoryId&&c.Active&&c.AccessOnboarding,ct))return Bad("Selecione uma categoria ativa de admissão / liberação.");
  var search=h.Request.Query["search"].ToString().Trim().ToLowerInvariant();if(search.Length>180)return Bad("Pesquise com até 180 caracteres.");
  var q=Available(db);if(search!="")q=q.Where(n=>n.AssetTag.ToLower().Contains(search)||n.SerialNumber.ToLower().Contains(search)||n.Model.ToLower().Contains(search)||n.Manufacturer.ToLower().Contains(search));
  var items=await q.AsNoTracking().OrderBy(n=>n.EquipmentType).ThenBy(n=>n.AssetTag).Select(n=>new{n.Id,n.AssetTag,n.SerialNumber,n.EquipmentType,n.Manufacturer,n.Model}).Take(201).ToListAsync(ct);
  return Results.Ok(new{items=items.Take(200),truncated=items.Count>200});
 }
 private static async Task<Notebook> LockAvailable(SgaDbContext db,Guid id,CancellationToken ct) {
  var n=await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
  if(n==null||!await Available(db).AnyAsync(x=>x.Id==id,ct))throw new ArgumentException("Equipamento indisponível, em custódia ou reservado por outro chamado. Atualize a seleção.");return n;
 }
 private static void Record(SgaDbContext db,ServiceTicket t,TicketEquipmentAllocation a,string action,string reason,string actor) {
  db.TicketEntries.Add(new TicketEntry(t.Id,"EQUIPMENT_"+action,a.AssetTag+" · "+action+": "+reason,false,actor));
  db.AuditEvents.Add(new AuditEvent(actor,"TICKET_EQUIPMENT_"+action,"TicketEquipmentAllocation",a.Id.ToString(),null,JsonSerializer.Serialize(a),description:reason));t.Change(actor);
 }
 public static async Task Prepare(SgaDbContext db,ServiceTicket t,TicketCategory category,TicketCreateInput input,string actor,CancellationToken ct) {
  var ids=input.EquipmentIds??[];if(ids.Length==0)return;
  if(!category.AccessOnboarding||ids.Length>20||ids.Distinct().Count()!=ids.Length||ids.Contains(Guid.Empty))throw new ArgumentException("Selecione até 20 equipamentos distintos na categoria de admissão / liberação.");
  var u=await db.UserAccounts.SingleAsync(u=>u.Id==input.EmployeeId,ct);
  // AccessPrepare already locks the employee. Equipment locks always follow, in GUID order.
  foreach(var id in ids.Order()) {var n=await LockAvailable(db,id,ct);var a=new TicketEquipmentAllocation(t.Id,n,u,actor);db.TicketEquipmentAllocations.Add(a);n.Change(actor);Record(db,t,a,"RESERVED","Reserva na abertura da admissão.",actor);}
 }
 public static async Task CancelReserved(SgaDbContext db,ServiceTicket t,string reason,string actor,CancellationToken ct) {
  var rows=await db.TicketEquipmentAllocations.Where(a=>a.TicketId==t.Id&&a.State=="Reserved").OrderBy(a=>a.NotebookId).ToListAsync(ct);
  foreach(var a in rows) {var n=await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\"={a.NotebookId} FOR UPDATE").SingleAsync(ct);a.Cancel(reason,actor);n.Change(actor);Record(db,t,a,"CANCELLED",reason,actor);}
 }
 public static async Task<IResult> Detail(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct) {
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();h.Response.Headers.CacheControl="no-store";
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
  var t=await TicketEndpoints.Visible(db,v,true).AsNoTracking().SingleOrDefaultAsync(t=>t.Id==id,ct);if(t==null)return Results.NotFound();
  var items=await db.TicketEquipmentAllocations.AsNoTracking().Where(a=>a.TicketId==id).OrderBy(a=>a.CreatedAt).ThenBy(a=>a.Id).ToListAsync(ct);
  var custodies=await db.NotebookCustodies.AsNoTracking().Where(c=>db.TicketEquipmentAllocations.Any(a=>a.TicketId==id&&a.CustodyId==c.Id)).Select(c=>new{c.Id,c.UserName,c.DeliveredOn,c.ReturnedOn}).ToListAsync(ct);
  var manage=CanManage(t,v,h)&&t.State is not ("Resolved" or "Closed");await tx.CommitAsync(ct);
  return Results.Ok(new{items,custodies,canManage=manage,canDocuments=ModuleAccessEndpoints.Has(h,"Notebooks"),today=TicketHrEndpoints.Today(),categoryId=t.CategoryId});
 }
 public static async Task<IResult> Decide(Guid id,Guid allocationId,EquipmentDecision i,SgaDbContext db,HttpContext h,CancellationToken ct) {
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();var reason=i.Reason?.Trim()??"";
  if(reason.Length is <1 or >1000||i.Action is not ("deliver" or "cancel" or "replace"))return Bad("Informe ação e justificativa de até 1000 caracteres.");
  await using var tx=await db.Database.BeginTransactionAsync(ct);
  var t=await db.ServiceTickets.FromSqlInterpolated($"SELECT * FROM sga.service_tickets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
  if(t==null||!await TicketEndpoints.Visible(db,v,true).AnyAsync(x=>x.Id==id,ct))return Results.NotFound();if(!CanManage(t,v,h))return Results.Forbid();if(t.State is "Resolved" or "Closed")return Bad("Reabra o chamado antes de alterar reservas.");
  var a=await db.TicketEquipmentAllocations.SingleOrDefaultAsync(a=>a.Id==allocationId&&a.TicketId==id,ct);if(a==null)return Results.NotFound();
  if(a.Revision!=i.Revision||a.State!="Reserved")return Results.Conflict(new{message="Reserva alterada. Atualize os detalhes."});
  var u=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={a.EmployeeId} FOR UPDATE").SingleAsync(ct);
  var ids=i.Action=="replace"?new[]{a.NotebookId,i.ReplacementId??Guid.Empty}.Distinct().Order().ToArray():[a.NotebookId];
  var units=new Dictionary<Guid,Notebook>();foreach(var unit in ids){var n=await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\"={unit} FOR UPDATE").SingleOrDefaultAsync(ct);if(n==null)return Bad("Equipamento não encontrado.");units[unit]=n;}
  var original=units[a.NotebookId];var actor=Actor(h);Guid? custodyId=null;
  try {
   if(i.Action=="cancel"){a.Cancel(reason,actor);Record(db,t,a,"CANCELLED",reason,actor);}
   else if(i.Action=="replace") {
    if(i.ReplacementId==a.NotebookId||!i.ReplacementId.HasValue)return Bad("Selecione outro equipamento disponível.");
    var plan=await db.TicketAccessPlans.SingleAsync(p=>p.TicketId==id,ct);
    if(plan.State=="Cancelled"||u.Status is not (UserStatus.Active or UserStatus.PendingActivation)||u.DepartmentId!=plan.DepartmentId)return Bad("Admissão cancelada ou funcionário/departamento indisponível. Cancele a reserva e refaça a admissão.");
    var next=await LockAvailable(db,i.ReplacementId.Value,ct);a.Cancel(reason,actor);Record(db,t,a,"REPLACED",reason,actor);
    var replacement=new TicketEquipmentAllocation(t.Id,next,u,actor);db.TicketEquipmentAllocations.Add(replacement);next.Change(actor);Record(db,t,replacement,"RESERVED","Substituição de "+a.AssetTag+": "+reason,actor);
   } else {
    var plan=await db.TicketAccessPlans.SingleAsync(p=>p.TicketId==id,ct);
    if(plan.State=="Cancelled"||u.DepartmentId!=plan.DepartmentId||u.Status is not (UserStatus.Active or UserStatus.PendingActivation))return Bad("Funcionário/departamento indisponível ou admissão cancelada. A entrega não reativa usuários.");
    if(t.State is not ("InProgress" or "Pending")||!t.AssignedUserId.HasValue||!await db.UserAccounts.AnyAsync(x=>x.Id==t.AssignedUserId&&x.Status==UserStatus.Active,ct))return Bad("Inicie o atendimento e defina um responsável ativo antes da entrega.");
    if(i.Date==default||i.Date>TicketHrEndpoints.Today()||i.Date<DateOnly.FromDateTime(a.CreatedAt.UtcDateTime.AddHours(-3))||i.ExpectedReturnOn<i.Date||string.IsNullOrWhiteSpace(i.Condition)||i.Condition.Trim().Length>1000||(i.Accessories?.Length??0)>1000||(i.Notes?.Length??0)>2000)return Bad("Informe data entre a reserva e hoje, condição (1000), acessórios (1000), observações (2000) e previsão válida.");
    if(original.Status!="Available"||await AssetMaintenanceEndpoints.Open(db).AnyAsync(m=>m.NotebookId==original.Id,ct)||await db.NotebookCustodies.AnyAsync(c=>c.NotebookId==original.Id&&c.ReturnedOn==null,ct))return Bad("Equipamento indisponível ou com custódia aberta.");
    var last=await db.NotebookCustodies.Where(c=>c.NotebookId==original.Id).MaxAsync(c=>c.ReturnedOn,ct);if(last>i.Date)return Bad("A data sobrepõe uma custódia anterior.");
    var custody=new NotebookCustody(original.Id,u.Id,u.FullName,u.CorporateEmail,i.Date,i.ExpectedReturnOn,i.Condition.Trim(),i.Accessories?.Trim()??"",i.Notes?.Trim()??"",actor);custody.Origin(original.EquipmentType,original.Location,t.Id);db.NotebookCustodies.Add(custody);
    a.Deliver(custody.Id,reason,actor);custodyId=custody.Id;
    var documentId=Guid.NewGuid();var snapshot=new NotebookTermSnapshot("1.1",documentId,custody.Id,"Delivery",DateTimeOffset.UtcNow,actor,original.AssetTag,original.SerialNumber,original.Manufacturer,original.Model,original.Hostname,custody.UserName,custody.UserEmail,custody.DeliveredOn,custody.ExpectedReturnOn,null,custody.DeliveryCondition,custody.Accessories,custody.DeliveryNotes,null,null,null,custody.EquipmentType,custody.EquipmentLocation,t.Code);
    var pdf=NotebookTermPdf.Create(snapshot);db.NotebookDocuments.Add(new NotebookDocument(documentId,custody.Id,"Delivery",null,$"SGA-Entrega-{documentId:N}.pdf",pdf,Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant(),JsonSerializer.Serialize(snapshot),"Entrega vinculada ao chamado "+t.Code,actor));
    Record(db,t,a,"DELIVERED",reason,actor);
   }
   original.Change(actor);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Patrimônio atualizado e histórico preservado.",custodyId});
  }catch(ArgumentException e){return Bad(e.Message);}catch(DbUpdateConcurrencyException){return Results.Conflict(new{message="Registro alterado. Atualize os detalhes."});}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Equipamento já reservado ou entregue. Atualize os detalhes."});}
 }
}
