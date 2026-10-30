using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public sealed record DatabaseSourceInput(string Name,string Environment,string Server,int Port,string DatabaseName,string Username,string? Password,bool Active,Guid Revision,string Reason) {
    public override string ToString()=>"DatabaseSourceInput { credentials omitted }";
}
public sealed record DatabaseGrantInput(Guid UserId,bool CanRequest,bool CanDownload);
public sealed record DatabaseGrantsInput(Guid Revision,DatabaseGrantInput[] Users,string Reason);
public sealed record DatabaseRequestInput(string Reason);
public static class DatabaseBackupEndpoints
{
    public static Guid Account(HttpContext h)=>Guid.TryParse(h.User.FindFirstValue("user_account_id"),out var id)?id:Guid.Empty;
    public static bool Admin(HttpContext h)=>h.User.IsInRole("SGA.Admin");
    public static string Actor(HttpContext h)=>h.User.Identity?.Name??Account(h).ToString();
    public static bool Text(string? s,int max)=>!string.IsNullOrWhiteSpace(s)&&s.Trim().Length<=max;
    public static void Audit(SgaDbContext db,string actor,string action,Guid id,object detail) => db.AuditEvents.Add(new AuditEvent(actor,action,"DatabaseBackup",id.ToString(),null,JsonSerializer.Serialize(detail)));
    public static IQueryable<DatabaseBackupSource> Visible(SgaDbContext db,Guid uid,bool admin) => db.DatabaseBackupSources.Where(s=>admin || s.Active&&db.DatabaseBackupGrants.Any(g=>g.SourceId==s.Id&&g.UserId==uid&&(g.CanRequest||g.CanDownload)));
    public static Task<bool> Allowed(SgaDbContext db,Guid source,Guid uid,bool admin,bool download,CancellationToken ct) => db.DatabaseBackupSources.AnyAsync(s=>s.Id==source&&s.Active&&(admin||db.DatabaseBackupGrants.Any(g=>g.SourceId==s.Id&&g.UserId==uid&&(download?g.CanDownload:g.CanRequest))),ct);
    public static void MapDatabaseBackups(this WebApplication app) {
        var g=app.MapGroup("/api/v1/backups/databases").RequireAuthorization("BackupModule");
        g.AddEndpointFilter(async (context,next)=> {context.HttpContext.Response.Headers.CacheControl="no-store";return await next(context);});
        g.MapGet("",List);g.MapGet("/jobs",Jobs);g.MapPost("/{id:guid}/requests",Request);
        g.MapGet("/jobs/{id:guid}/download",Download);
        g.MapPost("",Create).RequireAuthorization("SgaAdmin");
        g.MapPut("/{id:guid}",Update).RequireAuthorization("SgaAdmin");
        g.MapGet("/administration",Administration).RequireAuthorization("SgaAdmin");
        g.MapGet("/{id:guid}/grants",Grants).RequireAuthorization("SgaAdmin");
        g.MapPut("/{id:guid}/grants",SaveGrants).RequireAuthorization("SgaAdmin");
        g.MapDeliveryEndpoints();
        g.MapRestoreTestEndpoints();
    }
    private static async Task<IResult> List(SgaDbContext db,DatabaseBackupRuntime runtime,HttpContext h,CancellationToken ct) {
        var uid=Account(h);var admin=Admin(h);
        var items=await Visible(db,uid,admin).OrderBy(x=>x.Name).Take(1001).Select(s=>new {s.Id,s.Name,s.Environment,s.Active,
            canRequest=s.Active&&(admin||db.DatabaseBackupGrants.Any(g=>g.SourceId==s.Id&&g.UserId==uid&&g.CanRequest)),
            canDownload=s.Active&&(admin||db.DatabaseBackupGrants.Any(g=>g.SourceId==s.Id&&g.UserId==uid&&g.CanDownload))}).ToListAsync(ct);
        return Results.Ok(new{isAdmin=admin,items=items.Take(1000),truncated=items.Count>1000,deliveryMode=runtime.DeliveryMode,executorReady=runtime.Ready(),retentionHours=runtime.RetentionHours,maxBytes=runtime.MaxBytes});
    }
    private static async Task<IResult> Administration(SgaDbContext db,DatabaseBackupCredentials credentials,CancellationToken ct) {
        var sources=await db.DatabaseBackupSources.AsNoTracking().OrderBy(x=>x.Name).Take(1001).ToListAsync(ct);
        return Results.Ok(new {encryptionConfigured=credentials.Configured,sources=sources.Select(DatabaseBackupCredentials.AdministrationView),
            users=await (from u in db.UserAccounts join l in db.Users on u.Id equals l.UserAccountId where u.Status==UserStatus.Active orderby u.FullName select new{u.Id,u.FullName,u.CorporateEmail}).Take(2001).ToListAsync(ct)});
    }
    private static async Task<DatabaseBackupSource?> Locked(SgaDbContext db,Guid id,CancellationToken ct)=>await db.DatabaseBackupSources.FromSqlInterpolated($"SELECT * FROM sga.database_backup_sources WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);
    private static Task<IResult> Create(DatabaseSourceInput i,SgaDbContext db,DatabaseBackupRuntime runtime,DatabaseBackupCredentials credentials,HttpContext h,CancellationToken ct)=>Save(null,i,db,runtime,credentials,h,ct);
    private static Task<IResult> Update(Guid id,DatabaseSourceInput i,SgaDbContext db,DatabaseBackupRuntime runtime,DatabaseBackupCredentials credentials,HttpContext h,CancellationToken ct)=>Save(id,i,db,runtime,credentials,h,ct);
    private static async Task<IResult> Save(Guid? id,DatabaseSourceInput i,SgaDbContext db,DatabaseBackupRuntime runtime,DatabaseBackupCredentials credentials,HttpContext h,CancellationToken ct) {
        if(!Text(i.Name,180)||!Text(i.Reason,1000)||!new[]{"Production","Homologation","Development"}.Contains(i.Environment)||!Text(i.Server,253)||!Text(i.DatabaseName,63)||!Text(i.Username,254)||i.Port!=5432||i.Password?.Length>4096)return Results.BadRequest(new{message="Informe sistema, ambiente, servidor Azure, banco, usuÃ¡rio, porta 5432 e justificativa."});
        if(!credentials.Configured)return Results.Problem(statusCode:503,title:"ProteÃ§Ã£o de credenciais nÃ£o configurada",detail:"Configure a chave de criptografia do servidor antes de salvar conexÃµes pela tela.");
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var s=id.HasValue?await Locked(db,id.Value,ct):new DatabaseBackupSource(Actor(h));if(s==null)return Results.NotFound();
        if(id.HasValue&&s.Revision!=i.Revision)return Results.Conflict(new{message="Cadastro alterado. Atualize a tela."});
        if(id.HasValue&&await db.DatabaseBackupJobs.AnyAsync(j=>j.SourceId==s.Id&&(j.State=="Queued"||j.State=="Running"),ct))return Results.Conflict(new{message="Aguarde o backup em andamento antes de editar este cadastro."});
        if(string.IsNullOrEmpty(i.Password)&&string.IsNullOrEmpty(s.EncryptedConnection))return Results.BadRequest(new{message="Informe a senha para cadastrar a conexÃ£o. Cadastros antigos por referÃªncia precisam ser preenchidos uma vez."});
        NpgsqlConnectionStringBuilder connection;string encrypted;
        try{(connection,encrypted)=credentials.Prepare(s,i,runtime);}
        catch(System.Security.Cryptography.CryptographicException){return Results.Problem(statusCode:503,title:"Chave da credencial indisponÃ­vel",detail:"Restaure a chave original ou informe uma nova senha para substituir a conexÃ£o.");}
        catch{return Results.BadRequest(new{message="Confira servidor Azure liberado em AllowedHosts, porta 5432, nome do banco, usuÃ¡rio e senha. Use apenas o hostname no campo Servidor."});}
        s.EncryptedConnection=encrypted;
        s.Server=connection.Host!;s.Port=connection.Port;s.DatabaseName=connection.Database!;s.Username=connection.Username!;
        s.Name=i.Name.Trim();s.Environment=i.Environment;s.ConnectionKey="";s.Active=i.Active;s.Change(Actor(h));
        if(!id.HasValue)db.DatabaseBackupSources.Add(s);
        Audit(db,Actor(h),"CONFIGURE_DATABASE_BACKUP",s.Id,new{s.Name,s.Environment,s.Active,reason=i.Reason.Trim(),connectionUpdated=true,passwordReplaced=!string.IsNullOrEmpty(i.Password)});
        try {await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException e) when(e.InnerException is PostgresException{SqlState:"23505"}) {return Results.Conflict(new{message="JÃ¡ existe um sistema com esse nome."});}
        return Results.Ok(new{s.Id,message="Cadastro salvo. Credenciais protegidas; a senha nÃ£o serÃ¡ exibida novamente."});
    }
    private static async Task<IResult> Grants(Guid id,SgaDbContext db,CancellationToken ct) {
        var s=await db.DatabaseBackupSources.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);if(s==null)return Results.NotFound();
        return Results.Ok(new{s.Revision,users=await (from grant in db.DatabaseBackupGrants join u in db.UserAccounts on grant.UserId equals u.Id where grant.SourceId==id select new{grant.UserId,grant.CanRequest,grant.CanDownload,u.FullName,u.CorporateEmail}).ToListAsync(ct)});
    }
    private static async Task<IResult> SaveGrants(Guid id,DatabaseGrantsInput i,SgaDbContext db,HttpContext h,CancellationToken ct) {
        if(i.Users==null||i.Users.Length>500||i.Users.Select(x=>x.UserId).Distinct().Count()!=i.Users.Length||!Text(i.Reason,1000))return Results.BadRequest(new{message="Lista invÃ¡lida (atÃ© 500 usuÃ¡rios) ou justificativa ausente."});
        var ids=i.Users.Select(x=>x.UserId).ToArray();
        if(await db.UserAccounts.CountAsync(x=>ids.Contains(x.Id),ct)!=ids.Length)return Results.BadRequest(new{message="UsuÃ¡rio nÃ£o encontrado."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);var s=await Locked(db,id,ct);if(s==null)return Results.NotFound();
        if(s.Revision!=i.Revision)return Results.Conflict(new{message="PermissÃµes alteradas. Atualize a tela."});
        var old=await db.DatabaseBackupGrants.Where(x=>x.SourceId==id).ToListAsync(ct);
        var before=old.Select(x=>new{x.UserId,x.CanRequest,x.CanDownload}).ToArray();
        foreach(var row in old) {var v=i.Users.SingleOrDefault(x=>x.UserId==row.UserId);if(v==null)db.DatabaseBackupGrants.Remove(row);else{row.CanRequest=v.CanRequest;row.CanDownload=v.CanDownload;}}
        foreach(var v in i.Users.Where(x=>old.All(y=>y.UserId!=x.UserId)))db.DatabaseBackupGrants.Add(new(){SourceId=id,UserId=v.UserId,CanRequest=v.CanRequest,CanDownload=v.CanDownload});
        s.Change(Actor(h));Audit(db,Actor(h),"GRANT_DATABASE_BACKUP",id,new{before,after=i.Users,reason=i.Reason.Trim()});await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Ok(new{message="PermissÃµes atualizadas. O mÃ³dulo Backups tambÃ©m precisa estar liberado."});
    }
    private static async Task<IResult> Jobs(SgaDbContext db,DatabaseBackupRuntime runtime,HttpContext h,int? page,CancellationToken ct) {
        var uid=Account(h);var admin=Admin(h);var visible=Visible(db,uid,admin).Select(x=>x.Id);
        var q=db.DatabaseBackupJobs.AsNoTracking().Where(j=>visible.Contains(j.SourceId));var p=Math.Clamp(page??1,1,100000);
        var total=await q.CountAsync(ct);
        var items=await q.OrderByDescending(x=>x.CreatedAt).ThenBy(x=>x.Id).Skip((p-1)*50).Take(50).Select(x=>new DatabaseJobView {
            Id=x.Id,SourceId=x.SourceId,SourceName=x.SourceName,Environment=x.Environment,State=x.State,CreatedAt=x.CreatedAt,StartedAt=x.StartedAt,FinishedAt=x.FinishedAt,ExpiresAt=x.ExpiresAt,SizeBytes=x.SizeBytes,Sha256=x.Sha256,ResultCode=x.ResultCode,CreatedBy=x.CreatedBy,Reason=x.Reason,
            CanDownload=db.DatabaseBackupSources.Any(s=>s.Id==x.SourceId&&s.Active)&&x.State=="Ready"&&x.ExpiresAt>DateTimeOffset.UtcNow&&(admin||db.DatabaseBackupGrants.Any(g=>g.SourceId==x.SourceId&&g.UserId==uid&&g.CanDownload))
        }).ToListAsync(ct);
        foreach(var item in items.Where(x=>x.State=="Ready"))if(!runtime.Available(item.Id)){item.State="Unavailable";item.ResultCode="TEMP_FILE_UNAVAILABLE";item.CanDownload=false;}
        return Results.Ok(new{page=p,total,items});
    }
    private sealed class DatabaseJobView {
        public Guid Id{get;set;} public Guid SourceId{get;set;}
        public string SourceName{get;set;}="";public string Environment{get;set;}="";public string State{get;set;}="";
        public DateTimeOffset CreatedAt{get;set;}public DateTimeOffset? StartedAt{get;set;}public DateTimeOffset? FinishedAt{get;set;}public DateTimeOffset? ExpiresAt{get;set;}
        public long SizeBytes{get;set;} public string Sha256{get;set;}="";public string ResultCode{get;set;}="";public string CreatedBy{get;set;}="";public string Reason{get;set;}="";public bool CanDownload{get;set;}
    }

    private static async Task<IResult> Request(Guid id,DatabaseRequestInput i,SgaDbContext db,DatabaseBackupRuntime runtime,HttpContext h,CancellationToken ct) {
        if(!Text(i.Reason,1000))return Results.BadRequest(new{message="Informe a finalidade do backup (atÃ© 1000 caracteres)."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);var source=await Locked(db,id,ct);
        if(source==null||!await Allowed(db,id,Account(h),Admin(h),false,ct))return Results.NotFound();
        if(!runtime.Ready())return Results.Problem(statusCode:503,title:"ServiÃ§o nÃ£o configurado",detail:"Confira o executor, pg_dump, diretÃ³rio temporÃ¡rio protegido e a configuraÃ§Ã£o de instÃ¢ncia Ãºnica no servidor.");
        if(await db.DatabaseBackupJobs.AnyAsync(x=>x.SourceId==id&&(x.State=="Queued"||x.State=="Running"),ct))return Results.Conflict(new{message="Este banco jÃ¡ possui uma solicitaÃ§Ã£o em andamento."});
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(739462008219)",ct);
        if(await db.DatabaseBackupJobs.CountAsync(x=>x.State=="Queued"||x.State=="Running",ct)>=20)return Results.Conflict(new{message="Fila cheia. Tente novamente apÃ³s as execuÃ§Ãµes atuais."});
        if(await db.DatabaseBackupJobs.AnyAsync(x=>x.SourceId==id&&x.CreatedAt>DateTimeOffset.UtcNow.AddMinutes(-5),ct))return Results.Conflict(new{message="Aguarde cinco minutos entre solicitaÃ§Ãµes deste banco."});
        var job=new DatabaseBackupJob(Actor(h)){SourceId=id,RequestedByUserId=Account(h),SourceName=source.Name,Environment=source.Environment,Reason=i.Reason.Trim()};
        db.DatabaseBackupJobs.Add(job);Audit(db,Actor(h),"REQUEST_DATABASE_BACKUP",job.Id,new{job.SourceId,job.SourceName,job.Environment,job.Reason});await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return Results.Accepted(value:new{job.Id,message="SolicitaÃ§Ã£o registrada na fila."});
    }
    private static async Task<IResult> Download(Guid id,SgaDbContext db,DatabaseBackupRuntime runtime,HttpContext h,CancellationToken ct) {
        var j=await db.DatabaseBackupJobs.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);
        if(j==null||!await Allowed(db,j.SourceId,Account(h),Admin(h),true,ct))return Results.NotFound();
        if(j.State!="Ready"||j.ExpiresAt<=DateTimeOffset.UtcNow)return Results.Conflict(new{message="Arquivo indisponÃ­vel ou expirado."});
        if(!runtime.Available(j.Id))return Results.Conflict(new{message="Arquivo temporÃ¡rio indisponÃ­vel. Solicite uma nova geraÃ§Ã£o.",code="TEMP_FILE_UNAVAILABLE"});
        Stream stream;try{stream=await runtime.Open(j.Id,ct);}catch(FileNotFoundException){return Results.Conflict(new{message="Arquivo temporÃ¡rio indisponÃ­vel. Solicite uma nova geraÃ§Ã£o.",code="TEMP_FILE_UNAVAILABLE"});}catch{ return Results.Problem(statusCode:503,title:"Arquivo temporariamente indisponÃ­vel"); }
        // Audit authorization to download; this does not claim that the browser completed the transfer.
        try{Audit(db,Actor(h),"DOWNLOAD_DATABASE_BACKUP",j.Id,new{j.SourceId,j.SourceName,j.SizeBytes,j.Sha256});await db.SaveChangesAsync(ct);}catch{await stream.DisposeAsync();throw;}
        h.Response.Headers["X-Content-Type-Options"]="nosniff";h.Response.Headers["X-Backup-SHA256"]=j.Sha256;
        return Results.File(stream,"application/octet-stream",$"SGA-{j.Id:N}.backup",enableRangeProcessing:false);
    }
}

