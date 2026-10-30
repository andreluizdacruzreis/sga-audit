using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed class ScienceDashboardRow
{
 public Guid Id { get; set; }
 public Guid DocumentId { get; set; }
 public Guid VersionId { get; set; }
 public Guid DepartmentId { get; set; }
 public Guid UserId { get; set; }
 public string Code { get; set; } = "";
 public string Title { get; set; } = "";
 public int Version { get; set; }
 public string VersionState { get; set; } = "";
 public string Department { get; set; } = "";
 public string UserName { get; set; } = "";
 public string UserEmail { get; set; } = "";
 public string State { get; set; } = "";
 public DateOnly DueOn { get; set; }
 public DateTimeOffset? AcknowledgedAt { get; set; }
}
public static class DocumentScienceDashboard
{
 public static void MapDocumentScienceDashboard(this WebApplication app)
 {
  var g=app.MapGroup("/api/v1/documents/science-dashboard").RequireAuthorization("DocumentModule");
  g.MapGet("",Get);g.MapGet("/export",Export);g.MapGet("/options",Options);
 }
 public static IQueryable<ScienceDashboardRow> Query(SgaDbContext db,Guid? documentId,Guid? versionId,Guid? departmentId,Guid? userId,string scope,string state,DateOnly today)
 {
  var q=from a in db.DocumentAcknowledgements.AsNoTracking()
        join v in db.GovernanceDocumentVersions on a.VersionId equals v.Id
        join d in db.GovernanceDocuments on v.DocumentId equals d.Id
        join u in db.UserAccounts on a.UserId equals u.Id
        join dep in db.Departments on u.DepartmentId equals dep.Id
        select new ScienceDashboardRow {Id=a.Id,DocumentId=d.Id,VersionId=v.Id,DepartmentId=dep.Id,UserId=a.UserId,Code=d.Code,Title=v.Title,Version=v.Number,VersionState=v.State,Department=dep.Name,UserName=a.UserName,UserEmail=a.UserEmail,State=a.State,DueOn=a.DueOn,AcknowledgedAt=a.AcknowledgedAt};
  if(documentId.HasValue)q=q.Where(x=>x.DocumentId==documentId.Value);
  if(versionId.HasValue)q=q.Where(x=>x.VersionId==versionId.Value);
  if(departmentId.HasValue)q=q.Where(x=>x.DepartmentId==departmentId.Value);
  if(userId.HasValue)q=q.Where(x=>x.UserId==userId.Value);
  if(scope=="current")q=q.Where(x=>x.VersionState=="Published");
  if(state=="Overdue")q=q.Where(x=>x.State=="Pending"&&x.DueOn<today);
  else if(state!="all")q=q.Where(x=>x.State==state);
  return q;
 }
 private static bool Valid(string scope,string state)=>new[]{"current","history"}.Contains(scope)&&new[]{"all","Pending","Acknowledged","Cancelled","Superseded","Overdue"}.Contains(state);
 private static IQueryable<ScienceDashboardRow> Filter(SgaDbContext db,HttpRequest r,DateOnly today)=>Query(db,Id(r,"documentId"),Id(r,"versionId"),Id(r,"departmentId"),Id(r,"userId"),r.Query["scope"].FirstOrDefault()??"current",r.Query["state"].FirstOrDefault()??"all",today);
 private static Guid? Id(HttpRequest r,string key)=>Guid.TryParse(r.Query[key],out var id)?id:null;
 private static bool ValidRequest(HttpRequest r)=>Valid(r.Query["scope"].FirstOrDefault()??"current",r.Query["state"].FirstOrDefault()??"all")&&new[]{"documentId","versionId","departmentId","userId"}.All(k=>string.IsNullOrEmpty(r.Query[k])||Guid.TryParse(r.Query[k],out _));
 private static async Task<IResult> Options(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";
  var documents=await db.GovernanceDocuments.AsNoTracking().OrderBy(d=>d.Code).Select(d=>new{d.Id,d.Code}).ToListAsync(ct);
  var versions=await db.GovernanceDocumentVersions.AsNoTracking().OrderByDescending(v=>v.Number).Select(v=>new{v.Id,v.DocumentId,v.Number,v.State}).ToListAsync(ct);
  var departments=await db.Departments.AsNoTracking().OrderBy(d=>d.Name).Select(d=>new{d.Id,d.Name}).ToListAsync(ct);
  var users=await db.UserAccounts.AsNoTracking().Where(u=>db.DocumentAcknowledgements.Any(a=>a.UserId==u.Id)).OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName}).ToListAsync(ct);
  return Results.Ok(new{documents,versions,departments,users});
 }
 private static async Task<IResult> Get(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  if(!ValidRequest(h.Request))return Results.BadRequest(new{message="Filtros inválidos."});
  var page=int.TryParse(h.Request.Query["page"],out var p)?p:1;if(page<1||page>100000)return Results.BadRequest(new{message="Página inválida."});
  h.Response.Headers.CacheControl="no-store";var today=DocumentAcknowledgementEndpoints.Today();var q=Filter(db,h.Request,today);
  var total=await q.CountAsync(ct);var pending=await q.CountAsync(x=>x.State=="Pending",ct);var acknowledged=await q.CountAsync(x=>x.State=="Acknowledged",ct);var overdue=await q.CountAsync(x=>x.State=="Pending"&&x.DueOn<today,ct);
  var departments=await q.GroupBy(x=>new{x.DepartmentId,x.Department}).Select(g=>new{g.Key.DepartmentId,g.Key.Department,pending=g.Count(x=>x.State=="Pending"),acknowledged=g.Count(x=>x.State=="Acknowledged"),overdue=g.Count(x=>x.State=="Pending"&&x.DueOn<today)}).OrderBy(x=>x.Department).ToListAsync(ct);
  var pages=Math.Max(1,(int)Math.Ceiling(total/50.0));page=Math.Min(page,pages);
  var items=await q.OrderBy(x=>x.Code).ThenByDescending(x=>x.Version).ThenBy(x=>x.UserName).ThenBy(x=>x.Id).Skip((page-1)*50).Take(50).ToListAsync(ct);
  return Results.Ok(new{today,generatedAt=DateTimeOffset.UtcNow,page,pages,total,items,departments,summary=new{pending,acknowledged,overdue,closed=total-pending-acknowledged,completion=pending+acknowledged==0?(double?)null:Math.Round(100.0*acknowledged/(pending+acknowledged),1)}});
 }
 public static string CsvCell(string? value)
 {
  var s=value??"";if(s.TrimStart().StartsWith('=')||s.TrimStart().StartsWith('+')||s.TrimStart().StartsWith('-')||s.TrimStart().StartsWith('@')||s.StartsWith('\t')||s.StartsWith('\r')||s.StartsWith('\n'))s="'"+s;
  return "\""+s.Replace("\"","\"\"")+"\"";
 }
 private static async Task<IResult> Export(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  if(!ValidRequest(h.Request))return Results.BadRequest(new{message="Filtros inválidos."});
  var today=DocumentAcknowledgementEndpoints.Today();var rows=await Filter(db,h.Request,today).OrderBy(x=>x.Code).ThenByDescending(x=>x.Version).ThenBy(x=>x.UserName).ThenBy(x=>x.Id).Take(50001).ToListAsync(ct);
  if(rows.Count>50000)return Results.BadRequest(new{message="A exportação admite até 50000 registros. Restrinja os filtros."});
  var generated=DateTimeOffset.UtcNow.ToString("O");var b=new StringBuilder("Documento;Título;Versão;Estado da versão;Usuário;Email;Departamento atual;Estado da ciência;Prazo;Atrasada;Confirmação UTC;Gerado em UTC\r\n");
  foreach(var x in rows)b.AppendLine(string.Join(";",new[]{x.Code,x.Title,x.Version.ToString(CultureInfo.InvariantCulture),x.VersionState,x.UserName,x.UserEmail,x.Department,x.State,x.DueOn.ToString("yyyy-MM-dd"),x.State=="Pending"&&x.DueOn<today?"Sim":"Não",x.AcknowledgedAt?.ToString("O")??"",generated}.Select(CsvCell)));
  h.Response.Headers.CacheControl="no-store";h.Response.Headers["X-Content-Type-Options"]="nosniff";
  var bytes=Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(b.ToString())).ToArray();return Results.File(bytes,"text/csv; charset=utf-8","SGA-Acompanhamento-Ciencias.csv");
 }
}
