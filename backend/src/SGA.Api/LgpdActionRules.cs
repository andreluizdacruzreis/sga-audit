namespace SGA.Api;

/// <summary>Regras de workflow isoladas da persistência, testáveis sem banco.</summary>
public static class LgpdActionRules
{
    public static bool IndependentValidator(Guid actor, Guid creator, Guid executor) =>
        actor != Guid.Empty && actor != creator && actor != executor;

    public static bool CanSubmit(string status, int evidenceCount, string? resolution) =>
        status == "IN_PROGRESS" && evidenceCount > 0 && (resolution?.Trim().Length ?? 0) >= 10;

    public static bool CanClose(string status, bool authorizedReviewer, bool independent,
        int evidenceCount, string? resolution) =>
        status == "PENDING_VALIDATION" && authorizedReviewer && independent &&
        evidenceCount > 0 && (resolution?.Trim().Length ?? 0) >= 10;

    public static bool ValidEvidenceUrl(string? text) => text is { Length: > 0 and <= 2000 } &&
        Uri.TryCreate(text, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
        uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;
}
