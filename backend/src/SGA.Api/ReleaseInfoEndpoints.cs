using System.Text.Json;
namespace SGA.Api;

public static class ReleaseInfoEndpoints
{
    public static void MapReleaseInfo(this WebApplication app)
    {
        // Same metadata file is packaged for the API and the SAP UI5 application.
        var file = Path.Combine(AppContext.BaseDirectory, "release.json");
        var release = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(file));
        app.MapGet("/version", (HttpContext context) => {
            context.Response.Headers.CacheControl = "no-store";
            return Results.Json(release);
        }).AllowAnonymous();
    }
}
