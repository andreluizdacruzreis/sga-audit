using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class PasswordLifecycleEndpoints
{
    public static void MapPasswordLifecycle(this WebApplication app) =>
        app.MapPost("/api/v1/auth/change-password", Change).RequireAuthorization();

    public static void UsePasswordLifecycle(this WebApplication app)
    {
        app.Use(async (http, next) => {
            if (http.User.Identity?.IsAuthenticated == true && http.Request.Path.StartsWithSegments("/api/v1"))
            {
                var db = http.RequestServices.GetRequiredService<SgaDbContext>();
                var accountValue = http.User.FindFirstValue("user_account_id");
                if (!Guid.TryParse(accountValue, out var accountId)) {http.Response.StatusCode = 401; return;}
                var login = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.UserAccountId == accountId, http.RequestAborted);
                var stamp = http.User.FindFirstValue("security_stamp");
                if (login == null || string.IsNullOrEmpty(stamp) || stamp != login.SecurityStamp) {
                    http.Response.StatusCode = 401;
                    await http.Response.WriteAsJsonAsync(new {message = "Sessão invalidada. Entre novamente."}); return;
                }
                var active = await db.UserAccounts.AnyAsync(x => x.Id == accountId && x.Status == UserStatus.Active, http.RequestAborted);
                if (!active) {http.Response.StatusCode = 403; await http.Response.WriteAsJsonAsync(new {message = "Cadastro inativo."}); return;}
                var path = (http.Request.Path.Value ?? "").TrimEnd('/');
                var allowed = path.Equals("/api/v1/auth/me", StringComparison.OrdinalIgnoreCase)
                    || path.Equals("/api/v1/auth/change-password", StringComparison.OrdinalIgnoreCase)
                    || path.Equals("/api/v1/auth/logout", StringComparison.OrdinalIgnoreCase);
                if (login.MustChangePassword && !allowed) {
                    http.Response.StatusCode = 403;
                    await http.Response.WriteAsJsonAsync(new {message = "Troque a senha antes de acessar o sistema.", code = "PASSWORD_CHANGE_REQUIRED"}); return;
                }
            }
            await next(http);
        });
    }
    private static void Audit(SgaDbContext db, HttpContext http, SgaIdentityUser login, string action)
    {
        db.AuditEvents.Add(new AuditEvent(http.User.Identity?.Name ?? "unknown", action, "Authentication",
            login.UserAccountId.ToString(), null, JsonSerializer.Serialize(new {
                login.Id, login.UserAccountId, login.MustChangePassword
            }), description: "Alteração de credenciais da conta local do SGA.",
            ipAddress: http.Connection.RemoteIpAddress?.ToString(), correlationId: http.TraceIdentifier));
    }
    private static async Task RevokeRefresh(SgaDbContext db, Guid loginId, CancellationToken ct)
    {
        var tokens = await db.AuthRefreshTokens.Where(x => x.UserId == loginId && x.RevokedAt == null).ToListAsync(ct);
        foreach (var token in tokens) token.Revoke();
    }
    public static async Task<IResult> Reset(Guid id, ResetPasswordRequest input, SgaDbContext db,
        UserManager<SgaIdentityUser> users, HttpContext http, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.NewPassword) || input.NewPassword.Length > 128)
            return Results.BadRequest(new {message = "Informe uma senha temporária de até 128 caracteres."});
        var login = await db.Users.SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        if (login == null) return Results.NotFound(new {message = "Conta de login não encontrada."});
        if (!await db.UserAccounts.AnyAsync(x => x.Id == id && x.Status == UserStatus.Active, ct))
            return Results.BadRequest(new {message = "O cadastro deve estar ativo."});
        if (await users.CheckPasswordAsync(login, input.NewPassword))
            return Results.BadRequest(new {message = "A nova senha deve ser diferente da atual."});
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var resetToken = await users.GeneratePasswordResetTokenAsync(login);
        login.MustChangePassword = true;
        login.LockoutEnd = null; login.AccessFailedCount = 0;
        var result = await users.ResetPasswordAsync(login, resetToken, input.NewPassword);
        if (!result.Succeeded) return Results.BadRequest(new {message = string.Join("; ", result.Errors.Select(x => x.Description))});
        await RevokeRefresh(db, login.Id, ct);
        Audit(db, http, login, "RESET_LOGIN_PASSWORD");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new {message = "Senha redefinida. A troca será obrigatória no próximo acesso."});
    }
    private static async Task<IResult> Change(ChangePasswordRequest input, SgaDbContext db,
        UserManager<SgaIdentityUser> users, HttpContext http, CancellationToken ct)
    {
        if (!Guid.TryParse(http.User.FindFirstValue("user_account_id"), out var id)) return Results.Unauthorized();
        if (string.IsNullOrWhiteSpace(input.CurrentPassword) || string.IsNullOrWhiteSpace(input.NewPassword)
            || input.CurrentPassword.Length > 128 || input.NewPassword.Length > 128)
            return Results.BadRequest(new {message = "Informe a senha atual e a nova senha, com até 128 caracteres."});
        var login = await db.Users.SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        if (login == null) return Results.Unauthorized();
        if (input.CurrentPassword == input.NewPassword || await users.CheckPasswordAsync(login, input.NewPassword))
            return Results.BadRequest(new {message = "A nova senha deve ser diferente da atual."});
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        login.MustChangePassword = false;
        var result = await users.ChangePasswordAsync(login, input.CurrentPassword, input.NewPassword);
        if (!result.Succeeded) return Results.BadRequest(new {message = string.Join("; ", result.Errors.Select(x => x.Description))});
        await RevokeRefresh(db, login.Id, ct);
        Audit(db, http, login, "CHANGE_LOGIN_PASSWORD");
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return Results.Ok(new {message = "Senha alterada. Entre novamente com a nova senha."});
    }
}
public sealed record ResetPasswordRequest(string NewPassword);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
