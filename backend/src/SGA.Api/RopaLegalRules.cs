namespace SGA.Api;

/// <summary>Checagens técnicas mínimas; não substituem avaliação jurídica pelo encarregado.</summary>
public static class RopaLegalRules
{
    public static bool SensitiveCompatible(string? legalBasis) =>
        !string.IsNullOrEmpty(legalBasis) && legalBasis.StartsWith("ART11_", StringComparison.Ordinal);

    public static bool CommonCompatible(string? legalBasis) =>
        !string.IsNullOrEmpty(legalBasis) && legalBasis.StartsWith("ART7_", StringComparison.Ordinal);

    public static bool Compatible(bool containsSensitive, string? legalBasis) =>
        containsSensitive ? SensitiveCompatible(legalBasis) : CommonCompatible(legalBasis);
}
