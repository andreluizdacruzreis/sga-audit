using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SGA.Infrastructure.Persistence;

namespace SGA.Infrastructure;

public static class FinanceTransactionContext
{
    public static async Task<IDbContextTransaction> BeginAsync(
        FinanceDbContext db,
        Guid loginId,
        CancellationToken ct = default)
    {
        if (loginId == Guid.Empty)
            throw new UnauthorizedAccessException(
                "Identidade financeira invalida.");

        var transaction = await db.Database.BeginTransactionAsync(ct);

        try
        {
            // A role e aplicada apenas durante esta transacao.
            await db.Database.ExecuteSqlRawAsync(
                "SET LOCAL ROLE sga_finance_runtime",
                ct);

            // O login vem da identidade autenticada,
            // nunca de um parametro livre enviado pelo frontend.
            await db.Database.SqlQuery<string>(
                $"SELECT set_config('app.finance_login_id', {loginId.ToString()}, true) AS \"Value\""
            ).SingleAsync(ct);

            return transaction;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            await transaction.DisposeAsync();
            throw;
        }
    }
}