using Microsoft.EntityFrameworkCore;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record ComplianceCount(string Source,string Kind,string Bucket,string Deadline,int Total);
public static class ComplianceDashboardEndpoints
{
 public static void MapComplianceDashboard(this WebApplication app)=>app.MapGet("/api/v1/auth/compliance-dashboard",Get).RequireAuthorization();
 public static IQueryable<WorkCenterItem> Query(SgaDbContext db,WorkCenterAccess access,bool documents)
 {
  return WorkCenterEndpoints.Combine(WorkCenterEndpoints.Sources(db,access with { Documents=documents }));
 }
 public static IQueryable<ComplianceCount> Counts(IQueryable<WorkCenterItem> q,DateTimeOffset now,DateOnly today)
 {
  var until=today.AddDays(7);var end=WorkCenterEndpoints.DayEnd(until);
  return q.GroupBy(x=>new{x.Source,x.Kind,x.Bucket,Deadline=x.DueOn<today||x.DueAt<now?"Late":x.DueOn<=until&&x.DueOn>=today||x.DueAt>=now&&x.DueAt<=end?"Soon":x.DueOn==null&&x.DueAt==null?"NoDate":"Planned"}).Select(g=>new ComplianceCount(g.Key.Source,g.Key.Kind,g.Key.Bucket,g.Key.Deadline,g.Count()));
 }
 public static async Task<IResult> Get(SgaDbContext db,HttpContext h,CancellationToken ct)
 {
  h.Response.Headers.CacheControl="no-store";
  var v=await TicketEndpoints.Viewer(db,h,ct);if(v==null)return Results.Unauthorized();
  var scope=h.Request.Query["scope"].ToString();if(scope!=""&&scope is not ("mine" or "department"))return Results.BadRequest(new{message="Escopo inválido."});
  var canDepartment=await WorkCenterEndpoints.CanDepartment(db,v,ct);var department=scope=="department";if(department&&!canDepartment)return Results.Forbid();
  var c=new WorkCenterAccess(v,ModuleAccessEndpoints.Has(h,"Tickets"),ModuleAccessEndpoints.Has(h,"Changes"),ModuleAccessEndpoints.Has(h,"Problems"),ModuleAccessEndpoints.Has(h,"Access"),ModuleAccessEndpoints.Has(h,"Incidents"),department,ModuleAccessEndpoints.Has(h,"Notebooks"),false,ModuleAccessEndpoints.Has(h,"Audit"));
  var now=DateTimeOffset.UtcNow;var today=TicketHrEndpoints.Today();
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
  var q=Query(db,c,ModuleAccessEndpoints.Has(h,"Documents"));
  var counts=await Counts(q,now,today).ToListAsync(ct);
  var rows=await WorkCenterEndpoints.Ordered(q,now,today).Take(8).ToListAsync(ct);
  var departmentName=await db.Departments.Where(d=>d.Id==v.DepartmentId).Select(d=>d.Name).SingleOrDefaultAsync(ct);
  await tx.CommitAsync(ct);
  return Results.Ok(new{scope=department?"department":"mine",canDepartment,departmentName,now,today,counts,
   items=rows.Select(x=>new{x.Id,x.TargetId,x.Source,x.Kind,x.Title,x.Code,x.Action,x.Route,x.QueryKey,x.DueOn,x.DueAt,late=WorkCenterEndpoints.Late(x,now,today),availability=WorkCenterEndpoints.Availability(x,now,today)})});
 }
}
