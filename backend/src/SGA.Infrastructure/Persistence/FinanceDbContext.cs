using Microsoft.EntityFrameworkCore;

namespace SGA.Infrastructure.Persistence;

public sealed class FinanceDbContext : DbContext
{
    public FinanceDbContext(
        DbContextOptions<FinanceDbContext> options
    ) : base(options)
    {
    }

    // As entidades financeiras serão adicionadas
    // após a configuração das políticas de acesso.
}