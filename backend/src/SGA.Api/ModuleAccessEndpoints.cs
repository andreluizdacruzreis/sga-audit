using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public static class ModuleAccessEndpoints
{
    public const string ModuleClaim = "sga_module";
    public static bool Has(HttpContext h, string key) => h.User.IsInRole("SGA.Admin") || h.User.HasClaim(ModuleClaim, key);
    public static void MapModuleAccess(this WebApplication app)
    {
        app.MapGet("/api/v1/auth/modules", (HttpContext h) => Results.Ok(new {
            isAdmin = h.User.IsInRole("SGA.Admin"),
            modules = h.User.IsInRole("SGA.Admin") ? new[] {"Access","Notebooks","Audit","Backups","Documents","Incidents","Tickets","Changes","Problems","Privacy"} : h.User.FindAll(ModuleClaim).Select(c => c.Value).Distinct().ToArray()
        })).RequireAuthorization();
        var g = app.MapGroup("/api/v1/module-permissions").RequireAuthorization("SgaAdmin");
        g.MapGet("/users", async (SgaDbContext db, CancellationToken ct) => Results.Ok(await (
            from login in db.Users.AsNoTracking() join user in db.UserAccounts on login.UserAccountId equals user.Id
            orderby user.FullName select new { user.Id, user.FullName, user.CorporateEmail, status=user.Status.ToString() }).ToListAsync(ct)));
        g.MapGet("/{id:guid}", Get);
        g.MapPut("/{id:guid}", Save);
        app.MapGet("/api/v1/notebooks/recipients", async (SgaDbContext db, HttpContext h, CancellationToken ct) => {
            if (!Has(h,"Notebooks")) return Results.Forbid();
            return Results.Ok(await db.UserAccounts.AsNoTracking().OrderBy(u => u.FullName)
                .Select(u => new {u.Id,u.FullName,u.CorporateEmail,status=u.Status.ToString()}).ToListAsync(ct));
        }).RequireAuthorization();
    }
    private static async Task<bool> Admin(SgaDbContext db, Guid loginId, CancellationToken ct) => await (
        from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id
        where ur.UserId == loginId && r.Name == "SGA.Admin" select ur.UserId).AnyAsync(ct);
    private static string[] Keys(LoginModuleAccess? row) => new[] {
        row?.Access == true ? "Access" : null, row?.Notebooks == true ? "Notebooks" : null, row?.Audit == true ? "Audit" : null, row?.Backups == true ? "Backups" : null, row?.Documents == true ? "Documents" : null, row?.Incidents == true ? "Incidents" : null, row?.Tickets == true ? "Tickets" : null, row?.Changes == true ? "Changes" : null, row?.Problems == true ? "Problems" : null, row?.Privacy == true ? "Privacy" : null
    }.Where(k => k != null).Select(k => k!).ToArray();
    private static async Task<IResult> Get(Guid id, SgaDbContext db, CancellationToken ct)
    {
        var login = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.UserAccountId == id,ct);
        if(login == null) return Results.NotFound(new {message="Crie uma conta de login antes de liberar módulos."});
        var admin = await Admin(db,login.Id,ct);
        var row = await db.LoginModuleAccesses.AsNoTracking().SingleOrDefaultAsync(x => x.LoginId == login.Id,ct);
        return Results.Ok(new {isAdmin=admin,modules=admin?new[]{"Access","Notebooks","Audit","Backups","Documents","Incidents","Tickets","Changes","Problems","Privacy"}:Keys(row),revision=row?.Revision??Guid.Empty});
    }
    private static async Task<IResult> Save(Guid id, ModuleAccessInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if(input.Modules == null || input.Modules.Length > 10 || input.Modules.Any(x => !new[]{"Access","Notebooks","Audit","Backups","Documents","Incidents","Tickets","Changes","Problems","Privacy"}.Contains(x))
            || string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Trim().Length > 1000)
            return Results.BadRequest(new {message="Selecione módulos válidos e informe uma justificativa de até 1000 caracteres."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var login=await db.Users.FromSqlInterpolated($"SELECT * FROM sga.auth_users WHERE \"UserAccountId\" = {id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if(login==null)return Results.NotFound(new{message="Conta de login não encontrada."});
        if(await Admin(db,login.Id,ct))return Results.BadRequest(new{message="O administrador geral possui todos os módulos e não é alterado por esta tela."});
        var row=await db.LoginModuleAccesses.SingleOrDefaultAsync(x=>x.LoginId==login.Id,ct);
        if((row?.Revision??Guid.Empty)!=input.Revision)return Results.Conflict(new{message="As permissões foram alteradas por outro operador. Atualize a seleção."});
        var before=Keys(row);
        if(row==null){row=new LoginModuleAccess{LoginId=login.Id};db.LoginModuleAccesses.Add(row);}
        row.Access=input.Modules.Contains("Access");row.Notebooks=input.Modules.Contains("Notebooks");row.Audit=input.Modules.Contains("Audit");row.Backups=input.Modules.Contains("Backups");row.Documents=input.Modules.Contains("Documents");row.Incidents=input.Modules.Contains("Incidents");row.Tickets=input.Modules.Contains("Tickets");row.Changes=input.Modules.Contains("Changes");row.Problems=input.Modules.Contains("Problems");row.Privacy=input.Modules.Contains("Privacy");
        row.Revision=Guid.NewGuid();row.UpdatedAt=DateTimeOffset.UtcNow;row.UpdatedBy=h.User.Identity?.Name??"unknown";
        db.AuditEvents.Add(new AuditEvent(row.UpdatedBy,"UPDATE_LOGIN_MODULES","Authentication",id.ToString(),
            JsonSerializer.Serialize(new{modules=before}),JsonSerializer.Serialize(new{modules=Keys(row),row.Revision}),
            description:input.Reason.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
        return Results.Ok(new{message="Módulos atualizados. A API aplica a mudança nas próximas requisições."});
    }
    public static void UseModuleAccess(this WebApplication app)
    {
        app.Use(async (h,next)=>{
            if(!h.Request.Path.StartsWithSegments("/api/v1")||h.User.Identity?.IsAuthenticated!=true){await next(h);return;}
            var db=h.RequestServices.GetRequiredService<SgaDbContext>();var ct=h.RequestAborted;
            if(!Guid.TryParse(h.User.FindFirstValue("user_account_id"),out var account)){h.Response.StatusCode=401;return;}
            var login=await db.Users.AsNoTracking().SingleOrDefaultAsync(x=>x.UserAccountId==account,ct);
            if(login==null){h.Response.StatusCode=401;return;}
            var roles=await (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where ur.UserId==login.Id select r.Name).ToListAsync(ct);
            var isAdmin=roles.Contains("SGA.Admin");
            var row=await db.LoginModuleAccesses.AsNoTracking().SingleOrDefaultAsync(x=>x.LoginId==login.Id,ct);
            var keys=isAdmin?new[]{"Access","Notebooks","Audit","Backups","Documents","Incidents","Tickets","Changes","Problems","Privacy"}:Keys(row);
            // Reconstitui privilégios a partir do banco, sem confiar nas roles antigas do JWT.
            var identity=(ClaimsIdentity)h.User.Identity!;
            foreach(var c in identity.Claims.Where(c=>c.Type==identity.RoleClaimType||c.Type==ModuleClaim).ToArray())identity.RemoveClaim(c);
            identity.AddClaim(new Claim(identity.RoleClaimType,"SGA.User"));
            if(isAdmin)identity.AddClaim(new Claim(identity.RoleClaimType,"SGA.Admin"));
            if(keys.Contains("Access"))identity.AddClaim(new Claim(identity.RoleClaimType,"SGA.AccessManager"));
            if(keys.Contains("Audit"))identity.AddClaim(new Claim(identity.RoleClaimType,"SGA.Auditor"));
            foreach(var key in keys)identity.AddClaim(new Claim(ModuleClaim,key));
            // Financeiro possui autorização independente.
            // Este bypass é apenas do filtro de módulos gerais.
            // As políticas FinancePersonal e FinanceBusiness
            // continuam obrigatórias para os endpoints financeiros.
            if (h.Request.Path.StartsWithSegments("/api/v1/finance"))
            {
                await next(h);
                return;
            }
            var path=(h.Request.Path.Value??"").TrimEnd('/');
            if(h.Request.Path.StartsWithSegments("/api/v1/auth")){await next(h);return;}
            var module = h.Request.Path.StartsWithSegments("/api/v1/tickets") || h.Request.Path.StartsWithSegments("/api/v1/ticket-sla-alerts") ? "Tickets"
                : h.Request.Path.StartsWithSegments("/api/v1/problems") ? "Problems"
                : h.Request.Path.StartsWithSegments("/api/v1/changes") ? "Changes"
                : h.Request.Path.StartsWithSegments("/api/v1/incidents") ? "Incidents"
                : h.Request.Path.StartsWithSegments("/api/v1/documents") ? "Documents"
                : h.Request.Path.StartsWithSegments("/api/v1/backups") ? "Backups"
                : h.Request.Path.StartsWithSegments("/api/v1/privacy") ? "Privacy"
                : h.Request.Path.StartsWithSegments("/api/v1/notebooks") ? "Notebooks"
                : h.Request.Path.StartsWithSegments("/api/v1/control-matrix") || h.Request.Path.StartsWithSegments("/api/v1/audit-trail") || h.Request.Path.StartsWithSegments("/api/v1/audit-events") ? "Audit"
                : new[]{"users","departments","job-titles","assets","access-profiles","access-requests","user-accesses","access-review-campaigns","dashboard"}
                    .Any(k=>h.Request.Path.StartsWithSegments("/api/v1/"+k)) ? "Access" : null;
            var administration=h.Request.Path.StartsWithSegments("/api/v1/module-permissions") ||
                path.EndsWith("/login-account",StringComparison.OrdinalIgnoreCase)||path.EndsWith("/login-roles",StringComparison.OrdinalIgnoreCase)||path.EndsWith("/reset-password",StringComparison.OrdinalIgnoreCase);
            if(!isAdmin && (administration || module==null || !keys.Contains(module))){
                h.Response.StatusCode=403;await h.Response.WriteAsJsonAsync(new{message="Este módulo não está liberado para sua conta.",code="MODULE_FORBIDDEN"},ct);return;
            }
            // Operadores do módulo não alteram cadastros de administradores gerais.
            if(!isAdmin && h.Request.Method!="GET" && h.Request.Path.StartsWithSegments("/api/v1/users")){
                var segments=path.Split('/',StringSplitOptions.RemoveEmptyEntries);
                if(segments.Length>=4 && Guid.TryParse(segments[3],out var target)){
                    var targetLogin=await db.Users.AsNoTracking().SingleOrDefaultAsync(x=>x.UserAccountId==target,ct);
                    if(targetLogin!=null && await Admin(db,targetLogin.Id,ct)){
                        h.Response.StatusCode=403;await h.Response.WriteAsJsonAsync(new{message="A conta administradora é protegida."},ct);return;
                    }
                }
            }
            await next(h);
        });
    }
}
public sealed record ModuleAccessInput(string[]? Modules, Guid Revision, string Reason);
