using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGA.Application.Abstractions;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SgaDb")
            ?? throw new InvalidOperationException("ConnectionStrings:SgaDb não configurada.");
        services.AddDbContext<SgaDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<ISgaDbContext>(sp => sp.GetRequiredService<SgaDbContext>());
        return services;
    }
}
