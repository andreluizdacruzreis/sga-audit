using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public static class UserLoginEndpoints
{
    public static void MapUserLogins(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/users").RequireAuthorization("SgaAdmin");
        group.MapGet("/{id:guid}/login-account", Get);
        group.MapPost("/{id:guid}/login-roles", LoginRoleService.Update);
        group.MapPost("/{id:guid}/login-account", Create);
        group.MapPost("/{id:guid}/reset-password", PasswordLifecycleEndpoints.Reset);
    }
    private static async Task<IResult> Get(Guid id, SgaDbContext db,
        UserManager<SgaIdentityUser> users, CancellationToken ct)
    {
        var account = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (account == null) return Results.NotFound();
        var login = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.UserAccountId == id, ct);
        var roles = login == null ? Array.Empty<string>() : (await users.GetRolesAsync(login)).ToArray();
        return Results.Ok(new { exists = login != null, email = account.CorporateEmail, roles,
            mustChangePassword = login != null && login.MustChangePassword,
            roleRevision = login?.ConcurrencyStamp,
            canManageRoles = false,
            canReset = login != null && account.Status == UserStatus.Active,
            canCreate = login == null && account.Status == UserStatus.Active });
    }
    private static async Task<IResult> Create(Guid id, CreateLoginAccount input, SgaDbContext db,
        UserManager<SgaIdentityUser> users, RoleManager<IdentityRole<Guid>> roles,
        HttpContext http, CancellationToken ct)
    {
        var account = await db.UserAccounts.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (account == null) return Results.NotFound();
        if (account.Status != UserStatus.Active)
            return Results.BadRequest(new { message = "Ative o cadastro antes de criar a conta de login." });
        if (string.IsNullOrWhiteSpace(input.Password) || input.Password.Length > 128)
            return Results.BadRequest(new { message = "Informe uma senha de até 128 caracteres." });
        var email = account.CorporateEmail.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.UserAccountId == id, ct) || await users.FindByEmailAsync(email) != null)
            return Results.Conflict(new { message = "Já existe uma conta de login para este cadastro ou e-mail." });
        if (!await roles.RoleExistsAsync("SGA.User"))
            return Results.Problem("A permissão básica SGA.User ainda não foi configurada.");
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var login = new SgaIdentityUser { Id = Guid.NewGuid(), UserAccountId = account.Id,
            UserName = email, Email = email, EmailConfirmed = true, LockoutEnabled = true, MustChangePassword = true };
        try
        {
            var created = await users.CreateAsync(login, input.Password);
            if (!created.Succeeded)
                return Results.BadRequest(new { message = string.Join("; ", created.Errors.Select(x => x.Description)) });
            var assigned = await users.AddToRoleAsync(login, "SGA.User");
            if (!assigned.Succeeded)
                return Results.BadRequest(new { message = "Não foi possível atribuir a permissão básica: " +
                    string.Join("; ", assigned.Errors.Select(x => x.Description)) });
            var actor = http.User.Identity?.Name ?? "unknown";
            db.AuditEvents.Add(new AuditEvent(actor, "CREATE_LOGIN_ACCOUNT", "Authentication", account.Id.ToString(),
                null, JsonSerializer.Serialize(new { login.Id, login.UserAccountId, email, roles = new[] { "SGA.User" } }),
                description: "Conta local criada por administrador para cadastro existente.",
                ipAddress: http.Connection.RemoteIpAddress?.ToString(), correlationId: http.TraceIdentifier));
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(ct);
            return Results.Conflict(new { message = "Não foi possível salvar a conta. Atualize a tela e verifique se ela já existe." });
        }
        return Results.Created($"/api/v1/users/{id}/login-account", new { login.Id, login.UserAccountId, email, roles = new[] { "SGA.User" } });
    }
}
public sealed record CreateLoginAccount(string Password);
