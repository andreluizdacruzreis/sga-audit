using Microsoft.AspNetCore.Mvc;
using SGA.Infrastructure;

namespace SGA.Api;

public static class FinanceAccountsEndpoints
{
    public static void MapFinanceAccounts(this WebApplication app)
    {
        // BLOQUEIO INTENCIONAL: a politica FinancePersonal continua deny-all.
        var personal = app.MapGroup("/api/v1/finance/personal/accounts")
            .RequireAuthorization("FinancePersonal");

        personal.MapGet("/", async (HttpContext http,
            [FromServices] FinancialAccountService service, CancellationToken ct) =>
        {
            try { return Results.Ok(await service.ListPersonalAsync(http.User, ct)); }
            catch (UnauthorizedAccessException) { return Results.Forbid(); }
        });

        personal.MapPost("/", async (HttpContext http,
            [FromBody] FinancialAccountInput input,
            [FromServices] FinancialAccountService service, CancellationToken ct) =>
        {
            try
            {
                var data = await service.CreatePersonalAsync(http.User, input, ct);
                return Results.Created($"/api/v1/finance/personal/accounts/{data.Id}", data);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { message = ex.Message }); }
            catch (UnauthorizedAccessException) { return Results.Forbid(); }
        });

        personal.MapPut("/{id:guid}", async (Guid id, HttpContext http,
            [FromBody] FinancialAccountInput input,
            [FromServices] FinancialAccountService service, CancellationToken ct) =>
        {
            try
            {
                var data = await service.UpdatePersonalAsync(http.User, id, input, ct);
                return data is null ? Results.NotFound() : Results.Ok(data);
            }
            catch (ArgumentException ex) { return Results.BadRequest(new { message = ex.Message }); }
            catch (UnauthorizedAccessException) { return Results.Forbid(); }
        });

        personal.MapPatch("/{id:guid}/status", async (Guid id, HttpContext http,
            [FromBody] FinancialAccountStatusInput input,
            [FromServices] FinancialAccountService service, CancellationToken ct) =>
        {
            try
            {
                var data = await service.SetPersonalStatusAsync(http.User, id, input.IsActive, ct);
                return data is null ? Results.NotFound() : Results.Ok(data);
            }
            catch (UnauthorizedAccessException) { return Results.Forbid(); }
        });
    }
}

public sealed record FinancialAccountStatusInput(bool IsActive);
