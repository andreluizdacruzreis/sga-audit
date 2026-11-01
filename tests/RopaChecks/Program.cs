using SGA.Api;

static void Check(bool condition, string description)
{
    if (!condition) throw new Exception("ERRO: " + description);
    Console.WriteLine("OK: " + description);
}

Check(RopaLegalRules.Compatible(true, "ART11_I"), "Artigo 11 aceito para dados sensíveis");
Check(RopaLegalRules.Compatible(true, "ART11_II_A"), "Artigo 11 II aceito para dados sensíveis");
Check(!RopaLegalRules.Compatible(true, "ART7_IX"), "Legítimo interesse rejeitado para sensíveis");
Check(!RopaLegalRules.Compatible(true, "ART7_II"), "Artigo 7 rejeitado para sensíveis");
Check(RopaLegalRules.Compatible(false, "ART7_II"), "Artigo 7 aceito para dados comuns");
Check(!RopaLegalRules.Compatible(false, "ART11_I"), "Artigo 11 isolado rejeitado para dados comuns");
Check(!RopaLegalRules.Compatible(false, null), "Registro sem base legal não está apto");
Console.WriteLine("ROPA: verificações de compatibilidade de bases legais concluídas.");


// Indicadores de escopo e prazo: nunca comparar retenção textual com data.
var hoje = new DateTimeOffset(2026, 10, 31, 12, 0, 0, TimeSpan.Zero);
var painel = new RopaDashboardCounter(hoje);
painel.Add(new RopaDashboardRow(Guid.NewGuid(), "ROP-01", "Tratamento sensível", "APPROVED", "ART11_I",
    "5 anos conforme política", "Descarte seguro", "[{\"name\":\"saúde\",\"sensitive\":true}]", true, false, hoje.AddDays(-1)));
painel.Add(new RopaDashboardRow(Guid.NewGuid(), "ROP-02", "Rascunho incompleto", "DRAFT", "",
    "", "", "[]", false, true, null));
painel.Add(new RopaDashboardRow(Guid.NewGuid(), "ROP-03", "Aprovado dentro do prazo", "APPROVED", "ART7_II",
    "90 dias", "Descarte seguro", "[{\"name\":\"contato\",\"sensitive\":false}]", false, false, hoje.AddDays(15)));
painel.Add(new RopaDashboardRow(Guid.NewGuid(), "ROP-04", "Desativado", "RETIRED", "",
    "", "", "[]", false, false, null));
var indicadores = painel.Snapshot("Teste");
Check(indicadores.TotalRegistered == 4 && indicadores.Active == 3 && indicadores.Retired == 1, "Total ativo exclui desativados");
Check(indicadores.Sensitive == 1 && indicadores.SensitiveItems.Length == 1, "Dados sensíveis identificados por categoria JSON");
Check(indicadores.ReviewOverdue == 1 && indicadores.ReviewDueSoon == 1, "Revisões vencidas e próximas corretamente separadas");
Check(indicadores.RetentionMissing == 1 && indicadores.LegalBasisMissing == 1, "Ausência de retenção e base legal contabilizada");
Check(indicadores.Priorities[0].Code == "ROP-01", "Revisão vencida priorizada");
Console.WriteLine("ROPA: indicadores do painel de conformidade validados.");
