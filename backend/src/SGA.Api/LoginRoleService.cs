using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class LoginRoleService
{
    private static readonly string[] ManagedRoles = ["SGA.User", "SGA.AccessManager", "SGA.Auditor"];

    public static async Task<IResult> Update(Guid id, UpdateLoginRoles input, SgaDbContext db,
        UserManager<SgaIdentityUser> users, RoleManager<IdentityRole<Guid>> roleManager,
        HttpContext http, CancellationToken ct)
    {
        if (input.Roles == null || input.Roles.Length == 0 || input.Roles.Length > ManagedRoles.Length
            || input.Roles.Any(x => !ManagedRoles.Contains(x, StringComparer.Ordinal)))
            return Results.BadRequest(new {message = "Selecione pelo menos um dos perfis: Usuário, Gestor de Acessos ou Auditor."});
        if (string.IsNullOrWhiteSpace(input.Justification) || input.Justification.Trim().Length > 1000)
            return Results.BadRequest(new {message = "Informe uma justificativa de até 1000 caracteres."});
        var login = await db.Users.SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        if (login == null) return Results.NotFound(new {message = "Conta de login não encontrada."});
        if (!await db.UserAccounts.AnyAsync(x => x.Id == id && x.Status == UserStatus.Active, ct))
            return Results.BadRequest(new {message = "O cadastro deve estar ativo."});
        if (string.IsNullOrWhiteSpace(input.ExpectedRevision) || input.ExpectedRevision != login.ConcurrencyStamp)
            return Results.Conflict(new {message = "A conta foi alterada. Atualize os detalhes antes de salvar."});
        var before = (await users.GetRolesAsync(login)).ToArray();
        if (before.Contains("SGA.Admin", StringComparer.OrdinalIgnoreCase))
            return Results.BadRequest(new {message = "Contas administradoras não são alteradas por esta ação."});
        var requested = input.Roles.Distinct(StringComparer.Ordinal).OrderBy(x => x).ToArray();
        foreach (var role in requested)
            if (!await roleManager.RoleExistsAsync(role)) return Results.Problem("Um perfil selecionado ainda não está configurado.");
        var remove = before.Where(x => ManagedRoles.Contains(x) && !requested.Contains(x)).ToArray();
        var add = requested.Except(before, StringComparer.Ordinal).ToArray();
        if (remove.Length == 0 && add.Length == 0) return Results.Ok(new {changed = false, message = "Os perfis já estão configurados dessa forma."});
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            if (remove.Length > 0) {
                var result = await users.RemoveFromRolesAsync(login, remove);
                if (!result.Succeeded) return Failure(result);
            }
            if (add.Length > 0) {
                var result = await users.AddToRolesAsync(login, add);
                if (!result.Succeeded) return Failure(result);
            }
            var stampResult = await users.UpdateSecurityStampAsync(login);
            if (!stampResult.Succeeded) return Failure(stampResult);
            var tokens = await db.AuthRefreshTokens.Where(x => x.UserId == login.Id && x.RevokedAt == null).ToListAsync(ct);
            foreach (var token in tokens) token.Revoke();
            var after = (await users.GetRolesAsync(login)).OrderBy(x => x).ToArray();
            db.AuditEvents.Add(new AuditEvent(http.User.Identity?.Name ?? "unknown", "UPDATE_LOGIN_ROLES",
                "Authentication", id.ToString(), JsonSerializer.Serialize(new {roles = before}),
                JsonSerializer.Serialize(new {roles = after, justification = input.Justification.Trim()}),
                description: input.Justification.Trim(), ipAddress: http.Connection.RemoteIpAddress?.ToString(),
                correlationId: http.TraceIdentifier));
            await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
            return Results.Ok(new {changed = true, roles = after, message = "Perfis atualizados. O usuário deve entrar novamente."});
        }
        catch (DbUpdateException) {
            await tx.RollbackAsync(ct);
            return Results.Conflict(new {message = "Não foi possível salvar a alteração. Atualize os detalhes e tente novamente."});
        }
    }
    private static IResult Failure(IdentityResult result) => Results.Conflict(new {
        message = string.Join("; ", result.Errors.Select(x => x.Description))
    });
}
public sealed record UpdateLoginRoles(string[] Roles, string Justification, string ExpectedRevision);
