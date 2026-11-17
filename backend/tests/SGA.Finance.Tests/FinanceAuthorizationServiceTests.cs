using SGA.Infrastructure;
using Xunit;

namespace SGA.Finance.Tests;

public sealed class FinanceAuthorizationServiceTests
{
    // O contexto nao e necessario nestes testes:
    // identificadores vazios devem ser rejeitados
    // antes de qualquer consulta ao PostgreSQL.
    private static FinanceAuthorizationService CreateService()
        => new FinanceAuthorizationService(null!);

    [Fact]
    public async Task Personal_ProprietarioVazio_DeveNegar()
    {
        var result = await CreateService()
            .CanAccessPersonalAsync(
                Guid.Empty, Guid.NewGuid(), false);

        Assert.False(result);
    }

    [Fact]
    public async Task Personal_LoginVazio_DeveNegar()
    {
        var result = await CreateService()
            .CanAccessPersonalAsync(
                Guid.NewGuid(), Guid.Empty, true);

        Assert.False(result);
    }

    [Fact]
    public async Task Business_EmpresaVazia_DeveNegar()
    {
        var result = await CreateService()
            .CanAccessBusinessAsync(
                Guid.Empty, Guid.NewGuid(), false, false);

        Assert.False(result);
    }

    [Fact]
    public async Task Business_LoginVazio_DeveNegar()
    {
        var result = await CreateService()
            .CanAccessBusinessAsync(
                Guid.NewGuid(), Guid.Empty, true, true);

        Assert.False(result);
    }
}