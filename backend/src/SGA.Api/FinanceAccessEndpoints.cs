using SGA.Infrastructure;

namespace SGA.Api;

public static class FinanceAccessEndpoints
{
    public static void MapFinanceAccess(this WebApplication app)
    {
        // Políticas permanecem bloqueadas até homologação.
        var personal = app.MapGroup("/api/v1/finance/personal")
            .RequireAuthorization("FinancePersonal");

        personal.MapGet("/status", () =>
            Results.Ok(new
            {
                environment = "personal",
                status = "configured"
            }));

        personal.MapGet("/{ownerUserId:guid}/access",
            async (
                Guid ownerUserId,
                HttpContext http,
                [Microsoft.AspNetCore.Mvc.FromServices] FinanceAccessEvaluator evaluator,
                CancellationToken ct) =>
            {
                var allowed = await evaluator.CanAccessPersonalAsync(
                    http.User,
                    ownerUserId,
                    write: false,
                    ct);

                return allowed
                    ? Results.Ok(new { access = "granted" })
                    : Results.Forbid();
            });

        var business = app.MapGroup("/api/v1/finance/business")
            .RequireAuthorization("FinanceBusiness");

        business.MapGet("/status", () =>
            Results.Ok(new
            {
                environment = "business",
                status = "configured"
            }));

        business.MapGet("/{companyId:guid}/access",
            async (
                Guid companyId,
                HttpContext http,
                [Microsoft.AspNetCore.Mvc.FromServices] FinanceAccessEvaluator evaluator,
                CancellationToken ct) =>
            {
                var allowed = await evaluator.CanAccessBusinessAsync(
                    http.User,
                    companyId,
                    write: false,
                    approve: false,
                    ct);

                return allowed
                    ? Results.Ok(new { access = "granted" })
                    : Results.Forbid();
            });
    }
}