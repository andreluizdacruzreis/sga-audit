namespace SGA.Api;

/// <summary>Classificação parametrizável em futura etapa; faixas da versão 1.41 são critérios propostos.</summary>
public static class PrivacyRiskRules
{
    public static bool ValidScore(int likelihood, int impact) =>
        likelihood is >= 1 and <= 5 && impact is >= 1 and <= 5;

    public static int Score(int likelihood, int impact) =>
        ValidScore(likelihood, impact) ? likelihood * impact : throw new ArgumentOutOfRangeException(nameof(likelihood));

    public static string Level(int score) => score switch
    {
        <= 0 => "INVALID",
        <= 4 => "LOW",
        <= 9 => "MODERATE",
        <= 14 => "HIGH",
        <= 25 => "CRITICAL",
        _ => "INVALID"
    };

    public static bool IndependentReviewer(Guid actor, Guid creator, Guid? reviewer, bool isAdmin) =>
        actor != Guid.Empty && actor != creator && (isAdmin || reviewer == actor);

    public static bool CanSubmit(string status, string title, string threat, string harm, string controls,
        string mitigation, string ripdJustification, int likelihood, int impact, int residualLikelihood, int residualImpact) =>
        status == "DRAFT" && title.Trim().Length >= 5 && threat.Trim().Length >= 10 &&
        harm.Trim().Length >= 10 && controls.Trim().Length >= 5 && mitigation.Trim().Length >= 10 &&
        ripdJustification.Trim().Length >= 10 && ValidScore(likelihood, impact) &&
        ValidScore(residualLikelihood, residualImpact);
}
