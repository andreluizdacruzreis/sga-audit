using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure.Identity;

public sealed class BootstrapIdentityHostedService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<BootstrapIdentityHostedService> logger
) : IHostedService
{
    private static readonly string[] DefaultRoles =
    [
        "SGA.Admin",
        "SGA.Manager",
        "SGA.AccessManager",
        "SGA.Auditor",
        "SGA.User"
    ];

    public async Task StartAsync(
        CancellationToken cancellationToken
    )
    {
        var email =
            configuration["BootstrapAdmin:Email"];

        var password =
            configuration["BootstrapAdmin:Password"];

        if (
            string.IsNullOrWhiteSpace(email)
            ||
            string.IsNullOrWhiteSpace(password)
        )
        {
            logger.LogInformation(
                "Bootstrap de identidade ignorado porque BootstrapAdmin não está configurado."
            );

            return;
        }

        email =
            email.Trim().ToLowerInvariant();

        await using var scope =
            scopeFactory.CreateAsyncScope();

        var db =
            scope.ServiceProvider
                .GetRequiredService<SgaDbContext>();

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<SgaIdentityUser>>();

        var roleManager =
            scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var roleName in DefaultRoles)
        {
            if (
                await roleManager.RoleExistsAsync(
                    roleName
                )
            )
            {
                continue;
            }

            var roleResult =
                await roleManager.CreateAsync(
                    new IdentityRole<Guid>(
                        roleName
                    )
                );

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar a role '{roleName}': "
                    + string.Join(
                        "; ",
                        roleResult.Errors.Select(
                            x => x.Description
                        )
                    )
                );
            }
        }

        var identityUser =
            await userManager.FindByEmailAsync(
                email
            );

        if (identityUser is null)
        {
            var userAccount =
                await db.UserAccounts
                    .SingleOrDefaultAsync(
                        x =>
                            x.CorporateEmail
                            == email,
                        cancellationToken
                    );

            if (userAccount is null)
            {
                throw new InvalidOperationException(
                    $"Não existe UserAccount para o e-mail de bootstrap '{email}'."
                );
            }

            identityUser =
                new SgaIdentityUser
                {
                    Id = Guid.NewGuid(),
                    UserAccountId =
                        userAccount.Id,
                    UserName =
                        email,
                    Email =
                        email,
                    EmailConfirmed =
                        true,
                    LockoutEnabled =
                        true
                };

            var createResult =
                await userManager.CreateAsync(
                    identityUser,
                    password
                );

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Não foi possível criar o usuário de bootstrap: "
                    + string.Join(
                        "; ",
                        createResult.Errors.Select(
                            x => x.Description
                        )
                    )
                );
            }

            logger.LogInformation(
                "Usuário de autenticação inicial criado para {Email}.",
                email
            );
        }

        var rolesToAssign =
            new[]
            {
                "SGA.Admin",
                "SGA.User"
            };

        var currentRoles =
            await userManager.GetRolesAsync(
                identityUser
            );

        var missingRoles =
            rolesToAssign
                .Except(
                    currentRoles,
                    StringComparer.OrdinalIgnoreCase
                )
                .ToArray();

        if (missingRoles.Length > 0)
        {
            var roleResult =
                await userManager.AddToRolesAsync(
                    identityUser,
                    missingRoles
                );

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Não foi possível atribuir as roles do usuário de bootstrap: "
                    + string.Join(
                        "; ",
                        roleResult.Errors.Select(
                            x => x.Description
                        )
                    )
                );
            }
        }
    }

    public Task StopAsync(
        CancellationToken cancellationToken
    )
    {
        return Task.CompletedTask;
    }
}
