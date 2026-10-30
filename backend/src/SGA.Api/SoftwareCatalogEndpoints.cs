using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record SoftwareSaveInput(Guid Revision,string? Name,string? Publisher,string? Versions,string? Purpose,string? Licensing,string? OfficialUrl,string? Conditions,Guid ResponsibleUserId,DateOnly ReviewOn,string? EvidenceUrl,string? Reason);
public sealed record SoftwareDecisionInput(Guid Revision,string? State,string? Reason);
public static class SoftwareCatalogEndpoints
{
 private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
 private static IResult Bad(string message)=>Results.BadRequest(new{message});
 public static void MapSoftwareCatalog(this WebApplication app)
 {
  var g=app.MapGroup("/api/v1/notebooks/software-catalog").RequireAuthorization("NotebookModule");
  g.MapGet("",List);g.MapGet("/responsibles",Responsibles);g.MapGet("/{id:guid}",Detail);g.MapPost("",Create);g.MapPut("/{id:guid}",Update);g.MapPost("/{id:guid}/decision",Decide);
  // Consulta pessoal: não concede acesso a equipamentos, evidências internas nem histórico gerencial.
  var personal=app.MapGroup("/api/v1/auth/software-catalog").RequireAuthorization();personal.MapGet("",List);
 }
 private static void Record(SgaDbContext db,HttpContext h,SoftwareCatalogEntry row,string action,string reason,string before)
 {
  var after=JsonSerializer.Serialize(row);db.SoftwareCatalogHistory.Add(new SoftwareCatalogHistory(row.Id,action,reason,before,after,Actor(h)));
  db.AuditEvents.Add(new AuditEvent(Actor(h),action,"SoftwareCatalog",row.Id.ToString(),before,after,description:reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
 }
 private static SoftwareDetails Details(SoftwareSaveInput i)=>new(i.Name??"",i.Publisher??"",i.Versions??"",i.Purpose??"",i.Licensing??"",(i.OfficialUrl??"").Trim(),i.Conditions??"",i.ResponsibleUserId,i.ReviewOn,(i.EvidenceUrl??"").Trim());
 private static async Task<SoftwareCatalogEntry?> Lock(Guid id,SgaDbContext db,CancellationToken ct)=>await db.SoftwareCatalog.FromSqlInterpolated($"SELECT * FROM sga.software_catalog WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
 private static async Task<IResult> List(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";var search=h.Request.Query["search"].ToString().Trim();var state=h.Request.Query["state"].ToString();
  if(search.Length>180||state!=""&&!new[]{"Approved","UnderReview","Prohibited"}.Contains(state))return Bad("Filtros inválidos.");
  var page=int.TryParse(h.Request.Query["page"],out var n)?n:1;if(page<1||page>100000)return Bad("Página inválida.");
  var q=db.SoftwareCatalog.AsNoTracking().AsQueryable();if(search!=""){var key=SoftwareCatalogEntry.Key(search);q=q.Where(x=>x.NormalizedName.Contains(key)||x.NormalizedPublisher.Contains(key));}if(state!="")q=q.Where(x=>x.State==state);
  var today=DocumentAcknowledgementEndpoints.Today();var counts=await q.GroupBy(x=>x.State).Select(g=>new{state=g.Key,count=g.Count()}).ToListAsync(ct);var total=counts.Sum(x=>x.count);var pages=Math.Max(1,(int)Math.Ceiling(total/50.0));page=Math.Min(page,pages);
  var overdue=await q.CountAsync(x=>x.ReviewOn<today,ct);
  var items=await (from x in q join u in db.UserAccounts on x.ResponsibleUserId equals u.Id orderby x.State=="Prohibited"?0:x.State=="UnderReview"?1:2,x.Name,x.Id select new{x.Id,x.Name,x.Publisher,x.Versions,x.Purpose,x.Licensing,x.OfficialUrl,x.Conditions,x.State,x.DecisionReason,x.ResponsibleUserId,responsibleName=u.FullName,x.ReviewOn,x.EvaluatedAt,x.EvaluatorName,x.Revision}).Skip((page-1)*50).Take(50).ToListAsync(ct);
  return Results.Ok(new{items,today,total,page,pages,summary=new{approved=counts.Where(x=>x.state=="Approved").Sum(x=>x.count),underReview=counts.Where(x=>x.state=="UnderReview").Sum(x=>x.count),prohibited=counts.Where(x=>x.state=="Prohibited").Sum(x=>x.count),overdue}});
 }
 private static async Task<IResult> Responsibles(SgaDbContext db,HttpContext h,CancellationToken ct){h.Response.Headers.CacheControl="no-store";return Results.Ok(await db.UserAccounts.AsNoTracking().Where(u=>u.Status==UserStatus.Active).OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName}).ToListAsync(ct));}
 private static async Task<IResult> Detail(Guid id,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";var entry=await db.SoftwareCatalog.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(entry==null)return Results.NotFound();
  var history=await db.SoftwareCatalogHistory.AsNoTracking().Where(x=>x.SoftwareId==id).OrderByDescending(x=>x.CreatedAt).ThenBy(x=>x.Id).Take(201).ToListAsync(ct);return Results.Ok(new{entry,history=history.Take(200),truncated=history.Count>200});
 }
 private static async Task<IResult> Create(SoftwareSaveInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var reason=input.Reason?.Trim()??"";if(reason.Length is <1 or >2000)return Bad("Informe a justificativa do cadastro (até 2000 caracteres).");
  if(!await db.UserAccounts.AnyAsync(u=>u.Id==input.ResponsibleUserId&&u.Status==UserStatus.Active,ct))return Bad("Selecione um responsável ativo.");
  SoftwareCatalogEntry entry;try{entry=new SoftwareCatalogEntry(Details(input),Actor(h));}catch(ArgumentException e){return Bad(e.Message);}
  db.SoftwareCatalog.Add(entry);Record(db,h,entry,"CREATE_SOFTWARE_CATALOG",reason,"{}");return await Save(db,entry,ct);
 }
 private static async Task<IResult> Update(Guid id,SoftwareSaveInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  var reason=input.Reason?.Trim()??"";if(reason.Length is <1 or >2000)return Bad("Justifique a alteração (até 2000 caracteres).");
  if(!await db.UserAccounts.AnyAsync(u=>u.Id==input.ResponsibleUserId&&u.Status==UserStatus.Active,ct))return Bad("Selecione um responsável ativo.");
  await using var tx=await db.Database.BeginTransactionAsync(ct);var entry=await Lock(id,db,ct);if(entry==null)return Results.NotFound();if(entry.Revision!=input.Revision)return Results.Conflict(new{message="Cadastro alterado por outro operador. Atualize os detalhes."});var before=JsonSerializer.Serialize(entry);
  try{entry.Configure(Details(input),Actor(h));}catch(ArgumentException e){return Bad(e.Message);}Record(db,h,entry,"UPDATE_SOFTWARE_CATALOG",reason,before);var result=await Save(db,entry,ct);if(result is Microsoft.AspNetCore.Http.HttpResults.Ok<object>)await tx.CommitAsync(ct);return result;
 }
 private static async Task<IResult> Decide(Guid id,SoftwareDecisionInput input,SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  if(!Guid.TryParse(h.User.FindFirstValue("user_account_id"),out var uid))return Results.Unauthorized();var evaluator=await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(u=>u.Id==uid&&u.Status==UserStatus.Active,ct);if(evaluator==null)return Results.Forbid();
  await using var tx=await db.Database.BeginTransactionAsync(ct);var entry=await Lock(id,db,ct);if(entry==null)return Results.NotFound();if(entry.Revision!=input.Revision)return Results.Conflict(new{message="Cadastro alterado. Atualize antes de avaliar."});var before=JsonSerializer.Serialize(entry);
  try{entry.Decide(input.State??"",input.Reason??"",uid,evaluator.FullName,Actor(h),DocumentAcknowledgementEndpoints.Today());}catch(ArgumentException e){return Bad(e.Message);}Record(db,h,entry,"DECIDE_SOFTWARE_CATALOG",input.Reason!.Trim(),before);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Avaliação registrada.",entry.Id});
 }
 private static async Task<IResult> Save(SgaDbContext db,SoftwareCatalogEntry entry,CancellationToken ct)
 {
  try{await db.SaveChangesAsync(ct);return Results.Ok<object>(new{message="Cadastro salvo em análise. Avalie para homologar ou proibir.",entry.Id});}
  catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Já existe um cadastro para este software e fabricante. Edite o registro existente."});}
 }
}
