using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public static class BackupEndpoints
{
    private static string Actor(HttpContext h)=>h.User.Identity?.Name??"unknown";
    private static string Clean(string? value)=>value?.Trim()??"";
    private static bool Text(string? value,int max,bool required=false)=>(value?.Trim().Length??0)<=max&&(!required||!string.IsNullOrWhiteSpace(value));
    private static bool One(string value,params string[] allowed)=>allowed.Contains(value);
    private static IResult Error(string message)=>Results.BadRequest(new{message});
    private static IResult Conflict()=>Results.Conflict(new{message="O registro foi alterado por outro operador. Atualize a tela."});
    private static void Audit(SgaDbContext db,HttpContext h,string action,Guid id,object? before,object after,string reason)
        =>db.AuditEvents.Add(new AuditEvent(Actor(h),action,"Backup",id.ToString(),before==null?null:JsonSerializer.Serialize(before),JsonSerializer.Serialize(after),description:reason,ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
    public static void MapBackups(this WebApplication app)
    {
        var g=app.MapGroup("/api/v1/backups").RequireAuthorization("BackupModule");
        g.MapGet("/overview",Overview);g.MapPost("/targets",CreateTarget);g.MapPut("/targets/{id:guid}",UpdateTarget);
        g.MapPost("/routines",CreateRoutine);g.MapPut("/routines/{id:guid}",UpdateRoutine);
        g.MapPost("/routines/{id:guid}/runs",AddRun);g.MapPost("/routines/{id:guid}/restore-tests",AddRestore);
        g.MapGet("/routines/{id:guid}/history",History);
        g.MapPost("/routines/{id:guid}/runs/{recordId:guid}/void",VoidRun);
        g.MapPost("/routines/{id:guid}/restore-tests/{recordId:guid}/void",VoidRestore);
        g.MapGet("/managed-assets",ManagedAssets);
        g.MapGet("/recipients",async(SgaDbContext db,CancellationToken ct)=>Results.Ok(await db.UserAccounts.AsNoTracking().OrderBy(u=>u.FullName).Select(u=>new{u.Id,u.FullName,u.CorporateEmail,status=u.Status.ToString()}).ToListAsync(ct)));
    }
    private static async Task<IResult> ManagedAssets(SgaDbContext db,CancellationToken ct)
    {
        var assets=await db.Assets.AsNoTracking()
            .Where(x=>x.IsActive)
            .OrderBy(x=>x.Name)
            .Select(x=>new{x.Id,x.Name,x.Environment,x.Kind,x.Criticality})
            .Take(2001).ToListAsync(ct);
        return Results.Ok(new{items=assets.Take(2000),truncated=assets.Count>2000});
    }
    private static async Task<string?> ValidateManagedAsset(Guid? id,SgaDbContext db,CancellationToken ct)
    {
        if(!id.HasValue)return null;
        if(id.Value==Guid.Empty)return "Selecione um ativo corporativo válido.";
        return await db.Assets.AnyAsync(a=>a.Id==id.Value&&a.IsActive,ct)
            ? null : "O ativo corporativo não existe ou está inativo.";
    }
    private static bool ValidTarget(BackupTargetInput i)=>Text(i.Code,80,true)&&Text(i.Name,180,true)&&Text(i.Product,120,true)&&Text(i.Customer,160,true)&&Text(i.Notes,2000)&&One(i.Environment,"Production","Homologation","Development")&&One(i.Kind,"Database","VirtualMachine","Files","Application","Other")&&One(i.Criticality,"Low","Medium","High","Critical");
    private static void SetTarget(BackupTarget t,BackupTargetInput i){t.Name=Clean(i.Name);t.Product=Clean(i.Product);t.Customer=Clean(i.Customer);t.Environment=i.Environment;t.Kind=i.Kind;t.Criticality=i.Criticality;t.Notes=Clean(i.Notes);t.Active=i.Active;t.ManagedAssetId=i.ManagedAssetId;}
    private static async Task<IResult> CreateTarget(BackupTargetInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!ValidTarget(i))return Error("Preencha código, nome, produto, cliente e as classificações válidas.");
        var error=await ValidateManagedAsset(i.ManagedAssetId,db,ct);if(error!=null)return Error(error);
        var t=new BackupTarget(Actor(h)){Code=Clean(i.Code).ToUpperInvariant()};SetTarget(t,i);
        db.BackupTargets.Add(t);Audit(db,h,"CREATE_BACKUP_TARGET",t.Id,null,t,"Cadastro de recurso no escopo de backup");
        try{await db.SaveChangesAsync(ct);}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Error("Código de recurso já cadastrado.");}
        return Results.Ok(new{t.Id,message="Recurso cadastrado."});
    }
    private static async Task<IResult> UpdateTarget(Guid id,BackupTargetInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!ValidTarget(i)||!Text(i.Reason,1000,true))return Error("Confira os campos e informe uma justificativa de até 1000 caracteres.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var t=await db.BackupTargets.FromSqlInterpolated($"SELECT * FROM sga.backup_targets WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(t==null)return Results.NotFound();if(t.Revision!=i.Revision)return Conflict();
        var error=await ValidateManagedAsset(i.ManagedAssetId,db,ct);if(error!=null)return Error(error);
        var before=JsonSerializer.SerializeToElement(t);SetTarget(t,i);t.Change(Actor(h));
        Audit(db,h,"UPDATE_BACKUP_TARGET",id,before,t,Clean(i.Reason));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Recurso atualizado."});
    }
    private static bool ValidRoutine(BackupRoutineInput i)=>Text(i.Name,160,true)&&Text(i.StorageLocation,500,true)&&Text(i.PolicyReference,500,true)&&Text(i.ControlsEvidence,2000)
        &&One(i.Frequency,"Daily","Weekly","Monthly","Yearly")&&i.RunAtMinutes is >=0 and <=1439&&i.Weekday is >=0 and <=6&&i.DayOfMonth is >=1 and <=31&&i.MonthOfYear is >=1 and <=12
        &&i.StartOn.Year is >=2000 and <=2100&&i.GraceMinutes is >=0 and <=10080&&i.RetentionDays is >=1 and <=36500&&i.RpoMinutes is >=1 and <=525600&&i.RtoMinutes is >=1 and <=525600&&i.RestoreIntervalDays is >=1 and <=3660
        &&One(i.Encryption,"Unknown","Enabled","Disabled")&&One(i.Protection,"Unknown","Immutable","Offline","Standard")
        &&((i.Encryption!="Enabled"&&i.Protection is not("Immutable" or "Offline"))||Text(i.ControlsEvidence,2000,true));
    private static void SetRoutine(BackupRoutine r,BackupRoutineInput i)
    {r.Name=Clean(i.Name);r.OwnerUserId=i.OwnerUserId;r.Frequency=i.Frequency;r.RunAtMinutes=i.RunAtMinutes;r.Weekday=i.Weekday;r.DayOfMonth=i.DayOfMonth;r.MonthOfYear=i.MonthOfYear;r.StartOn=i.StartOn;r.GraceMinutes=i.GraceMinutes;r.RetentionDays=i.RetentionDays;r.RpoMinutes=i.RpoMinutes;r.RtoMinutes=i.RtoMinutes;r.RestoreIntervalDays=i.RestoreIntervalDays;r.StorageLocation=Clean(i.StorageLocation);r.Encryption=i.Encryption;r.Protection=i.Protection;r.ControlsEvidence=Clean(i.ControlsEvidence);r.PolicyReference=Clean(i.PolicyReference);r.Active=i.Active;}
    private static async Task<IResult> CreateRoutine(BackupRoutineInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>await SaveRoutine(null,i,db,h,ct);
    private static async Task<IResult> UpdateRoutine(Guid id,BackupRoutineInput i,SgaDbContext db,HttpContext h,CancellationToken ct)=>await SaveRoutine(id,i,db,h,ct);
    private static async Task<IResult> SaveRoutine(Guid? id,BackupRoutineInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!ValidRoutine(i)||id!=null&&!Text(i.Reason,1000,true))return Error("Confira política, agenda, limites, responsável e referências de evidência. Alterações exigem justificativa.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        // Serialize owner changes with offboarding, then target, then routine.
        var owner=await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={i.OwnerUserId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(owner==null||owner.Status!=UserStatus.Active)return Error("Selecione um responsável ativo.");
        var target=await db.BackupTargets.FromSqlInterpolated($"SELECT * FROM sga.backup_targets WHERE \"Id\"={i.TargetId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(target==null||!target.Active)return Error("Selecione um recurso ativo.");
        var r=id==null?new BackupRoutine(Actor(h)){TargetId=i.TargetId}:await db.BackupRoutines.FromSqlInterpolated($"SELECT * FROM sga.backup_routines WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(r==null)return Results.NotFound();if(id!=null&&(r.Revision!=i.Revision||r.TargetId!=i.TargetId))return Conflict();
        // The agenda is immutable once executions exist; create another routine to change it.
        if(id!=null&&await db.BackupRuns.AnyAsync(x=>x.RoutineId==id,ct)&&(r.Frequency!=i.Frequency||r.RunAtMinutes!=i.RunAtMinutes||r.Weekday!=i.Weekday||r.DayOfMonth!=i.DayOfMonth||r.MonthOfYear!=i.MonthOfYear||r.StartOn!=i.StartOn))
            return Error("Esta rotina já tem execuções. Para mudar a agenda, inative-a e cadastre uma nova rotina; o histórico será preservado.");
        if(await db.BackupRoutines.AnyAsync(x=>x.TargetId==i.TargetId&&x.Name==Clean(i.Name)&&x.Id!=r.Id,ct))return Error("Já existe uma rotina com esse nome para o recurso.");
        var before=id==null?(object?)null:JsonSerializer.SerializeToElement(r);SetRoutine(r,i);r.Change(Actor(h));if(id==null)db.BackupRoutines.Add(r);
        Audit(db,h,id==null?"CREATE_BACKUP_ROUTINE":"UPDATE_BACKUP_ROUTINE",r.Id,before,r,id==null?"Cadastro de política de backup":Clean(i.Reason));
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{r.Id,message="Política registrada."});
    }
    private static bool Dates(DateTimeOffset start,DateTimeOffset end)=>start.Year>=2000&&end>=start&&end<=DateTimeOffset.UtcNow;
    private static async Task<IResult> AddRun(Guid id,BackupRunInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Dates(i.StartedAt,i.EndedAt)||!One(i.Outcome,"Success","Warning","Failed")||!Text(i.Evidence,2000,true)||!Text(i.Notes,2000)||!Text(i.FollowUp,2000)||i.SizeBytes<0
            ||i.ScheduledFor>i.StartedAt||i.RecoveryPointAt>i.EndedAt||i.RecoveryPointAt?.Year<2000||i.Outcome=="Success"&&(i.RecoveryPointAt==null||i.SizeBytes is null or <=0)
            ||i.Outcome!="Success"&&!Text(i.FollowUp,2000,true))return Error("Confira horários (até agora), ocorrência prevista, resultado e evidência. Sucesso exige ponto recuperável e tamanho; falha ou alerta exige ação de acompanhamento.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var r=await db.BackupRoutines.FromSqlInterpolated($"SELECT * FROM sga.backup_routines WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(r==null)return Results.NotFound();if(!BackupSchedule.IsSlot(r,i.ScheduledFor))return Error("A ocorrência prevista não corresponde à agenda da rotina, em Brasília.");
        if(await db.BackupRuns.AnyAsync(x=>x.RoutineId==id&&!x.Voided&&x.ScheduledFor==i.ScheduledFor&&x.StartedAt==i.StartedAt&&x.EndedAt==i.EndedAt,ct))return Error("Esta execução já está registrada. Use um novo horário para uma nova tentativa.");
        var targetSnapshot=await db.BackupTargets.AsNoTracking().SingleAsync(t=>t.Id==r.TargetId,ct);
        var run=new BackupRun(Actor(h)){RoutineId=id,ScheduledFor=i.ScheduledFor.ToUniversalTime(),StartedAt=i.StartedAt.ToUniversalTime(),EndedAt=i.EndedAt.ToUniversalTime(),RecoveryPointAt=i.RecoveryPointAt?.ToUniversalTime(),Outcome=i.Outcome,SizeBytes=i.SizeBytes,Evidence=Clean(i.Evidence),Notes=Clean(i.Notes),FollowUp=Clean(i.FollowUp),PolicySnapshotJson=JsonSerializer.Serialize(new{routine=r,target=targetSnapshot}),RetainUntil=i.EndedAt.ToUniversalTime().AddDays(r.RetentionDays)};
        db.BackupRuns.Add(run);Audit(db,h,"REGISTER_BACKUP_RUN",run.Id,null,run,"Registro manual de execução e referência da evidência");
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{run.Id,message="Execução registrada no histórico."});
    }
    private static async Task<IResult> AddRestore(Guid id,BackupRestoreInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Dates(i.StartedAt,i.EndedAt)||!One(i.Outcome,"Success","Failed")||!Text(i.Evidence,2000,true)||!Text(i.Notes,2000)||!Text(i.FollowUp,2000)||i.Outcome=="Success"&&!i.IntegrityVerified||i.Outcome=="Failed"&&!Text(i.FollowUp,2000,true))return Error("Confira os horários e a evidência. Sucesso exige conferência de integridade; falha exige ação de acompanhamento.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var r=await db.BackupRoutines.FromSqlInterpolated($"SELECT * FROM sga.backup_routines WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);if(r==null)return Results.NotFound();
        var run=await db.BackupRuns.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==i.RunId&&x.RoutineId==id&&x.Outcome=="Success"&&!x.Voided,ct);
        if(run==null||i.StartedAt<run.EndedAt)return Error("Selecione uma execução bem-sucedida desta rotina, concluída antes do teste.");
        if(await db.BackupRestoreTests.AnyAsync(x=>x.RunId==i.RunId&&!x.Voided&&x.StartedAt==i.StartedAt&&x.EndedAt==i.EndedAt,ct))return Error("Este teste já está registrado.");
        var test=new BackupRestoreTest(Actor(h)){RoutineId=id,RunId=i.RunId,StartedAt=i.StartedAt.ToUniversalTime(),EndedAt=i.EndedAt.ToUniversalTime(),Outcome=i.Outcome,IntegrityVerified=i.IntegrityVerified,RtoMinutesSnapshot=r.RtoMinutes,Evidence=Clean(i.Evidence),Notes=Clean(i.Notes),FollowUp=Clean(i.FollowUp)};
        db.BackupRestoreTests.Add(test);Audit(db,h,"REGISTER_BACKUP_RESTORE_TEST",test.Id,null,test,"Registro manual de teste de restauração");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{test.Id,message="Teste registrado no histórico."});
    }
    private static async Task<IResult> History(Guid id,SgaDbContext db,CancellationToken ct)
    {
        if(!await db.BackupRoutines.AnyAsync(r=>r.Id==id,ct))return Results.NotFound();
        var runs=await db.BackupRuns.AsNoTracking().Where(x=>x.RoutineId==id).OrderByDescending(x=>x.EndedAt).Take(501).ToListAsync(ct);
        var tests=await db.BackupRestoreTests.AsNoTracking().Where(x=>x.RoutineId==id).OrderByDescending(x=>x.EndedAt).Take(501).ToListAsync(ct);
        return Results.Ok(new{runs=runs.Take(500),tests=tests.Take(500),truncated=runs.Count>500||tests.Count>500});
    }
    private static async Task<IResult> VoidRun(Guid id,Guid recordId,BackupVoidInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Text(i.Reason,1000,true))return Error("Informe a justificativa da invalidação.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var run=await db.BackupRuns.FromSqlInterpolated($"SELECT * FROM sga.backup_runs WHERE \"Id\"={recordId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(run==null||run.RoutineId!=id)return Results.NotFound();if(run.Voided)return Error("Registro já invalidado.");
        var before=JsonSerializer.SerializeToElement(run);run.Invalidate(Clean(i.Reason),Actor(h));Audit(db,h,"VOID_BACKUP_RUN",run.Id,before,run,Clean(i.Reason));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Execução invalidada, com histórico preservado."});
    }
    private static async Task<IResult> VoidRestore(Guid id,Guid recordId,BackupVoidInput i,SgaDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Text(i.Reason,1000,true))return Error("Informe a justificativa da invalidação.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var test=await db.BackupRestoreTests.FromSqlInterpolated($"SELECT * FROM sga.backup_restore_tests WHERE \"Id\"={recordId} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(test==null||test.RoutineId!=id)return Results.NotFound();if(test.Voided)return Error("Registro já invalidado.");
        var before=JsonSerializer.SerializeToElement(test);test.Invalidate(Clean(i.Reason),Actor(h));Audit(db,h,"VOID_BACKUP_RESTORE_TEST",test.Id,before,test,Clean(i.Reason));await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="Teste invalidado, com histórico preservado."});
    }
    private static async Task<IResult> Overview(string? search,SgaDbContext db,CancellationToken ct)
    {
        var now=DateTimeOffset.UtcNow;var today=BackupSchedule.LocalDate(now);var from=BackupSchedule.At(today.AddDays(-13),0);
        var tq=db.BackupTargets.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(search)){var s=search.Trim().ToLower();tq=tq.Where(t=>t.Name.ToLower().Contains(s)||t.Code.ToLower().Contains(s)||t.Product.ToLower().Contains(s)||t.Customer.ToLower().Contains(s));}
        var targets=await tq.OrderBy(t=>t.Name).Take(1001).ToListAsync(ct);var truncated=targets.Count>1000;targets=targets.Take(1000).ToList();var tids=targets.Select(t=>t.Id).ToArray();
        var routines=await db.BackupRoutines.AsNoTracking().Where(r=>tids.Contains(r.TargetId)).OrderBy(r=>r.Name).Take(2001).ToListAsync(ct);truncated|=routines.Count>2000;routines=routines.Take(2000).ToList();var ids=routines.Select(r=>r.Id).ToArray();
        var ownerIds=routines.Select(r=>r.OwnerUserId).Distinct().ToArray();
        var owners=await db.UserAccounts.AsNoTracking().Where(u=>ownerIds.Contains(u.Id)).Select(u=>new{u.Id,u.FullName,u.Status}).ToListAsync(ct);
        var runs=await db.BackupRuns.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided&&x.EndedAt>=from).Select(x=>new{x.Id,x.RoutineId,x.ScheduledFor,x.StartedAt,x.EndedAt,x.Outcome}).ToListAsync(ct);
        var latest=await db.BackupRuns.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided).GroupBy(x=>x.RoutineId).Select(g=>new{Id=g.Key,At=g.Max(x=>x.EndedAt)}).ToListAsync(ct);
        var points=await db.BackupRuns.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided&&x.Outcome=="Success").GroupBy(x=>x.RoutineId).Select(g=>new{Id=g.Key,At=g.Max(x=>x.RecoveryPointAt)}).ToListAsync(ct);
        var restores=await db.BackupRestoreTests.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided&&x.Outcome=="Success"&&x.IntegrityVerified&&db.BackupRuns.Any(r=>r.Id==x.RunId&&!r.Voided)).GroupBy(x=>x.RoutineId).Select(g=>new{Id=g.Key,At=g.Max(x=>x.EndedAt)}).ToListAsync(ct);
        var latestTests=await db.BackupRestoreTests.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided&&db.BackupRuns.Any(r=>r.Id==x.RunId&&!r.Voided)).GroupBy(x=>x.RoutineId).Select(g=>g.OrderByDescending(x=>x.EndedAt).ThenByDescending(x=>x.CreatedAt).Select(x=>new{x.RoutineId,x.StartedAt,x.EndedAt,x.Outcome,x.RtoMinutesSnapshot}).First()).ToListAsync(ct);
        var jobs=routines.Select(r=>{
            var target=targets.Single(t=>t.Id==r.TargetId);var active=r.Active&&target.Active;var due=BackupSchedule.LastDue(r,now);var next=BackupSchedule.NextDue(r,now);
            var last=latest.SingleOrDefault(x=>x.Id==r.Id)?.At;var point=points.SingleOrDefault(x=>x.Id==r.Id)?.At;
            // Query only the currently due occurrence; history windows must not hide yearly executions.
            return new {routine=r,target,active,due,next,last,point,owner=owners.SingleOrDefault(u=>u.Id==r.OwnerUserId),restore=restores.SingleOrDefault(x=>x.Id==r.Id)?.At};
        }).ToList();
        var dueRuns=await db.BackupRuns.AsNoTracking().Where(x=>ids.Contains(x.RoutineId)&&!x.Voided).GroupBy(x=>x.RoutineId).Select(g=>g.OrderByDescending(x=>x.ScheduledFor).ThenByDescending(x=>x.EndedAt).ThenByDescending(x=>x.CreatedAt).Select(x=>new{x.RoutineId,x.ScheduledFor,x.EndedAt,x.Outcome}).First()).ToListAsync(ct);
        var rows=jobs.Select(j=>{
            var current=dueRuns.Where(x=>x.RoutineId==j.routine.Id&&x.ScheduledFor==j.due).OrderByDescending(x=>x.EndedAt).FirstOrDefault();
            var state=BackupHealth.Occurrence(j.active,j.due,current?.Outcome,j.routine.GraceMinutes,now);
            var rpo=BackupHealth.RecoveryPoint(j.active,j.point,j.routine.RpoMinutes,state,now);
            var testDue=(j.restore??BackupSchedule.At(j.routine.StartOn,0)).AddDays(j.routine.RestoreIntervalDays);
            var latestTest=latestTests.SingleOrDefault(x=>x.RoutineId==j.routine.Id);
            var restoreIssue=j.active&&latestTest!=null&&(latestTest.Outcome=="Failed"||(latestTest.EndedAt-latestTest.StartedAt).TotalMinutes>latestTest.RtoMinutesSnapshot);
            return new{j.routine,j.target.Name,j.target.Code,j.target.Product,j.target.Customer,j.target.Environment,ownerName=j.owner?.FullName??"",ownerActive=j.owner?.Status==UserStatus.Active,state,rpoState=rpo,lastRunAt=j.last,recoveryPointAt=j.point,lastDueAt=j.due,nextDueAt=j.next,nextRestoreDueAt=testDue,restoreOverdue=j.active&&testDue<now,restoreIssue,securityGap=j.active&&(j.routine.Encryption!="Enabled"||j.routine.Protection is "Unknown" or "Standard"||string.IsNullOrWhiteSpace(j.routine.ControlsEvidence))};
        }).ToList();
        var activeIds=jobs.Where(j=>j.active).Select(j=>j.routine.Id).ToHashSet();var period=runs;
        var trend=Enumerable.Range(0,14).Select(i=>{var day=today.AddDays(i-13);var dayRuns=period.Where(x=>BackupSchedule.LocalDate(x.EndedAt)==day).ToList();return new{date=day,success=dayRuns.Count(x=>x.Outcome=="Success"),failed=dayRuns.Count(x=>x.Outcome=="Failed"),warning=dayRuns.Count(x=>x.Outcome=="Warning")};}).ToList();
        return Results.Ok(new{now,timezone="America/Sao_Paulo",targets,items=rows,trend,truncated,
            summary=new{activeTargets=targets.Count(t=>t.Active),uncovered=targets.Count(t=>t.Active&&!jobs.Any(j=>j.active&&j.routine.TargetId==t.Id)),activeRoutines=activeIds.Count,overdue=rows.Count(x=>x.state=="Overdue"),rpoOutside=rows.Count(x=>x.rpoState is "Outside" or "Missing"),restoreOverdue=rows.Count(x=>x.restoreOverdue),restoreIssues=rows.Count(x=>x.restoreIssue),securityGaps=rows.Count(x=>x.securityGap),failures=period.Count(x=>x.Outcome=="Failed"),successRate=period.Count==0?(double?)null:Math.Round(100d*period.Count(x=>x.Outcome=="Success")/period.Count,1),periodRuns=period.Count}});
    }
}
public sealed record BackupTargetInput(string Code,string Name,string Product,string Customer,string Environment,string Kind,string Criticality,string? Notes,bool Active,Guid Revision,string? Reason,Guid? ManagedAssetId=null);
public sealed record BackupRoutineInput(Guid TargetId,string Name,Guid OwnerUserId,string Frequency,int RunAtMinutes,int Weekday,int DayOfMonth,int MonthOfYear,DateOnly StartOn,int GraceMinutes,int RetentionDays,int RpoMinutes,int RtoMinutes,int RestoreIntervalDays,string StorageLocation,string Encryption,string Protection,string? ControlsEvidence,string PolicyReference,bool Active,Guid Revision,string? Reason);
public sealed record BackupRunInput(DateTimeOffset ScheduledFor,DateTimeOffset StartedAt,DateTimeOffset EndedAt,DateTimeOffset? RecoveryPointAt,string Outcome,long? SizeBytes,string Evidence,string? Notes,string? FollowUp);
public sealed record BackupRestoreInput(Guid RunId,DateTimeOffset StartedAt,DateTimeOffset EndedAt,string Outcome,bool IntegrityVerified,string Evidence,string? Notes,string? FollowUp);

public sealed record BackupVoidInput(string Reason);
