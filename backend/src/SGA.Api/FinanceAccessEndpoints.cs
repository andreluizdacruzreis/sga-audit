namespace SGA.Api;

// Fase 1: endpoints de verificacao sem acesso a dados financeiros.
// As politicas estao bloqueadas para TODOS ate integrarmos concessoes
// independentes e validacao de ownership/organizacao no servidor.
public static class FinanceAccessEndpoints
{
    public static void MapFinanceAccess(this WebApplication app)
    {
        var personal = app.MapGroup("/api/v1/finance/personal")
            .RequireAuthorization("FinancePersonal");
        personal.MapGet("/status", () => Results.Ok(new { environment = "personal", status = "configured" }));

        var business = app.MapGroup("/api/v1/finance/business")
            .RequireAuthorization("FinanceBusiness");
        business.MapGet("/status", () => Results.Ok(new { environment = "business", status = "configured" }));
    }
}
