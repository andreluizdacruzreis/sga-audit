using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGA.Application.Abstractions;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString =
            configuration.GetConnectionString("SgaDb")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:SgaDb não configurada."
            );

                var financeConnectionString =
            configuration.GetConnectionString("FinanceDb");

        if (!string.IsNullOrWhiteSpace(financeConnectionString))
        {
            var financeBuilder =
                new Npgsql.NpgsqlConnectionStringBuilder(financeConnectionString);

            var sgaBuilder =
                new Npgsql.NpgsqlConnectionStringBuilder(connectionString);

            if (!string.Equals(
                    financeBuilder.Username,
                    "sga_finance_connector",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "FinanceDb deve utilizar a role sga_finance_connector.");
            }

            if (string.Equals(
                    financeBuilder.Username,
                    sgaBuilder.Username,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "FinanceDb e SgaDb não podem utilizar a mesma identidade PostgreSQL.");
            }

            if (!string.Equals(
                    financeBuilder.Database,
                    "SGA-HOMOLOG",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "FinanceDb ainda está restrita ao banco SGA-HOMOLOG.");
            }

            services.AddDbContext<FinanceDbContext>(
                options => options.UseNpgsql(financeConnectionString)
            );
        }
services.AddDbContext<SgaDbContext>(
            options =>
                options.UseNpgsql(
                    connectionString,
                    npgsqlOptions =>
                        npgsqlOptions.MigrationsHistoryTable(
                            "__EFMigrationsHistory",
                            "public"
                        )
                )
        );

        services
            .AddIdentityCore<SgaIdentityUser>(
                options =>
                {
                    options.User.RequireUniqueEmail = true;

                    options.Password.RequiredLength = 12;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(15);
                }
            )
            .AddRoles<IdentityRole<Guid>>()
            .AddSignInManager()
            .AddEntityFrameworkStores<SgaDbContext>()
            .AddDefaultTokenProviders();

        // Serviços financeiros: identidade e autorização.
        // Não habilitam acesso financeiro automaticamente.
        services.AddScoped<FinanceIdentityResolver>();
        if (!string.IsNullOrWhiteSpace(financeConnectionString))
        {
            services.AddScoped<FinanceAuthorizationService>();
        }
        if (!string.IsNullOrWhiteSpace(financeConnectionString))
        {
            services.AddScoped<FinanceAccessEvaluator>();
            services.AddScoped<FinancialAccountService>();
        }
        services.AddScoped<ISgaDbContext>(
            sp =>
                sp.GetRequiredService<SgaDbContext>()
        );

        services.AddHostedService<
            BootstrapIdentityHostedService
        >();

        return services;
    }
}
