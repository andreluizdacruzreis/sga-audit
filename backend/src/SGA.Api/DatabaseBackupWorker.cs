using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed class DatabaseBackupWorker(IServiceScopeFactory scopes,DatabaseBackupRuntime runtime,ILogger<DatabaseBackupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        while(!stoppingToken.IsCancellationRequested) {
            if(runtime.Enabled||runtime.Temporary)try{await Cycle(stoppingToken);}catch(OperationCanceledException) when(stoppingToken.IsCancellationRequested){break;}catch {logger.LogWarning("Database backup cycle failed. Check infrastructure and migrations; credentials/diagnostics are intentionally omitted.");}
            try{await Task.Delay(TimeSpan.FromSeconds(10),stoppingToken);}catch(OperationCanceledException){break;}
        }
    }
    private static async Task<bool> Lock(SgaDbContext db,bool acquire,CancellationToken ct) {
        await using var command=db.Database.GetDbConnection().CreateCommand();command.CommandText=acquire?"SELECT pg_try_advisory_lock(739462008218)":"SELECT pg_advisory_unlock(739462008218)";
        return (bool)(await command.ExecuteScalarAsync(ct))!;
    }
    private async Task Cycle(CancellationToken ct) {
        await using var scope=scopes.CreateAsyncScope();var db=scope.ServiceProvider.GetRequiredService<SgaDbContext>();
        // Session lock remains held through pg_dump and upload. One executor across API instances.
        await db.Database.OpenConnectionAsync(ct);if(!await Lock(db,true,ct))return;
        try {
            var abandoned=await db.DatabaseBackupJobs.Where(x=>x.State=="Running").ToListAsync(ct);
            foreach(var j in abandoned){await runtime.Delete(j.Id,ct);j.State="Failed";j.ResultCode="WORKER_INTERRUPTED";j.FinishedAt=DateTimeOffset.UtcNow;DatabaseBackupEndpoints.Audit(db,"backup-worker","FAIL_DATABASE_BACKUP",j.Id,new{code=j.ResultCode});}
            await db.SaveChangesAsync(ct);
            var expired=await db.DatabaseBackupJobs.Where(x=>x.State=="Ready"&&x.ExpiresAt<=DateTimeOffset.UtcNow).Take(100).ToListAsync(ct);
            foreach(var j in expired){await runtime.Delete(j.Id,ct);j.State="Expired";DatabaseBackupEndpoints.Audit(db,"backup-worker","EXPIRE_DATABASE_BACKUP",j.Id,new{j.SourceId});}
            await db.SaveChangesAsync(ct);
            if(runtime.Temporary&&runtime.SingleInstanceConfirmed) {
                var ready=await db.DatabaseBackupJobs.Where(x=>x.State=="Ready"&&x.ExpiresAt>DateTimeOffset.UtcNow).ToListAsync(ct);
                foreach(var j in ready.Where(x=>!runtime.Available(x.Id))) {
                    j.State="Failed";j.ResultCode="TEMP_FILE_UNAVAILABLE";
                    DatabaseBackupEndpoints.Audit(db,"backup-worker","FAIL_DATABASE_BACKUP",j.Id,new{j.SourceId,j.ResultCode});
                }
                await db.SaveChangesAsync(ct);
                var retained=await db.DatabaseBackupJobs.Where(x=>x.State=="Ready"||x.State=="Queued"||x.State=="Running").Select(x=>x.Id).ToListAsync(ct);
                runtime.CleanupTemporaryOrphans(retained.ToHashSet());
            }
            if(!runtime.Ready())return;
            var job=await db.DatabaseBackupJobs.Where(x=>x.State=="Queued").OrderBy(x=>x.CreatedAt).FirstOrDefaultAsync(ct);if(job==null)return;
            if(!runtime.HasCapacity()||(await db.DatabaseBackupJobs.Where(x=>x.State=="Ready").SumAsync(x=>x.SizeBytes,ct))+runtime.MaxBytes>runtime.MaxStoredBytes){job.State="Failed";job.ResultCode="STORAGE_LIMIT";job.FinishedAt=DateTimeOffset.UtcNow;DatabaseBackupEndpoints.Audit(db,"backup-worker","FAIL_DATABASE_BACKUP",job.Id,new{job.ResultCode});await db.SaveChangesAsync(ct);return;}
            var source=await db.DatabaseBackupSources.SingleAsync(x=>x.Id==job.SourceId,ct);
            var login=await db.Users.SingleOrDefaultAsync(x=>x.UserAccountId==job.RequestedByUserId,ct);
            var active=await db.UserAccounts.AnyAsync(x=>x.Id==job.RequestedByUserId&&x.Status==UserStatus.Active,ct);
            var admin=login!=null&&await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where ur.UserId==login.Id&&r.Name=="SGA.Admin" select ur.UserId).AnyAsync(ct);
            var module=login!=null&&await db.LoginModuleAccesses.AnyAsync(x=>x.LoginId==login.Id&&x.Backups,ct);
            var allowed=active&&login!=null&&!login.MustChangePassword&&(admin||module)&&await DatabaseBackupEndpoints.Allowed(db,source.Id,job.RequestedByUserId,admin,false,ct);
            if(!allowed){job.State="Failed";job.ResultCode="ACCESS_REVOKED";job.FinishedAt=DateTimeOffset.UtcNow;DatabaseBackupEndpoints.Audit(db,"backup-worker","FAIL_DATABASE_BACKUP",job.Id,new{code=job.ResultCode});await db.SaveChangesAsync(ct);return;}
            job.State="Running";job.StartedAt=DateTimeOffset.UtcNow;DatabaseBackupEndpoints.Audit(db,"backup-worker","START_DATABASE_BACKUP",job.Id,new{job.SourceId});await db.SaveChangesAsync(ct);
            try {var output=await runtime.Generate(job.Id,source,ct,async token=>{await using var check=db.Database.GetDbConnection().CreateCommand();check.CommandText="SELECT 1";check.CommandTimeout=10;await check.ExecuteScalarAsync(token);});job.SizeBytes=output.Size;job.Sha256=output.Hash;job.State="Ready";job.FinishedAt=DateTimeOffset.UtcNow;job.ExpiresAt=job.FinishedAt.Value.AddHours(runtime.RetentionHours);job.ResultCode="SUCCESS";}
            catch {job.State="Failed";job.ResultCode=ct.IsCancellationRequested?"WORKER_INTERRUPTED":"GENERATION_FAILED";job.FinishedAt=DateTimeOffset.UtcNow;}
            DatabaseBackupEndpoints.Audit(db,"backup-worker",job.State=="Ready"?"COMPLETE_DATABASE_BACKUP":"FAIL_DATABASE_BACKUP",job.Id,new{job.SourceId,job.State,job.ResultCode,job.SizeBytes,job.Sha256,job.ExpiresAt});
            await db.SaveChangesAsync(CancellationToken.None);
        }finally {await Lock(db,false,CancellationToken.None);}
    }
}
