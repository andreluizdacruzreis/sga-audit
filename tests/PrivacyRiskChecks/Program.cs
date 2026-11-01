using SGA.Api;
static void Assert(bool ok, string message)
{
    if (!ok) throw new Exception("FALHA: " + message);
    Console.WriteLine("OK: " + message);
}
Assert(PrivacyRiskRules.Score(5, 5) == 25, "Matriz 5x5: máximo 25");
Assert(PrivacyRiskRules.Score(1, 1) == 1, "Matriz 5x5: mínimo 1");
Assert(PrivacyRiskRules.Level(4) == "LOW", "Limite baixo");
Assert(PrivacyRiskRules.Level(5) == "MODERATE", "Transição moderada");
Assert(PrivacyRiskRules.Level(9) == "MODERATE", "Limite moderado");
Assert(PrivacyRiskRules.Level(10) == "HIGH", "Transição alta");
Assert(PrivacyRiskRules.Level(15) == "CRITICAL", "Transição crítica");
Assert(!PrivacyRiskRules.ValidScore(0, 3), "Recusa nota zero");
Assert(!PrivacyRiskRules.ValidScore(5, 6), "Recusa nota acima de cinco");
var author=Guid.NewGuid(); var reviewer=Guid.NewGuid();
Assert(!PrivacyRiskRules.IndependentReviewer(author, author, author, true), "Admin não aprova a própria avaliação");
Assert(PrivacyRiskRules.IndependentReviewer(reviewer, author, reviewer, false), "Revisor designado pode aprovar");
Assert(!PrivacyRiskRules.IndependentReviewer(Guid.NewGuid(), author, reviewer, false), "Terceiro não designado não aprova");
Assert(!PrivacyRiskRules.CanSubmit("DRAFT", "Risco", "Ameaça com descrição", "Dano relevante a titulares",
    "Control", "Mitigação da ameaça", "", 3, 4, 2, 3), "Justificativa RIPD obrigatória antes da revisão");
Assert(PrivacyRiskRules.CanSubmit("DRAFT", "Risco", "Ameaça com descrição", "Dano relevante a titulares",
    "Control", "Mitigação da ameaça", "Avaliação fundamentada", 3, 4, 2, 3), "Campos preenchidos permitem revisão");
Console.WriteLine("SGA 1.41: regras de risco e revisão validadas.");
