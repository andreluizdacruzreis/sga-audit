using SGA.Api;

static void Check(string actual, string expected, string scenario)
{
    if (actual != expected) throw new Exception($"FALHA: {scenario}: {actual} != {expected}");
    Console.WriteLine("OK: " + scenario);
}
var now = new DateTimeOffset(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);
Check(LgpdActionDeadlineRules.Classify("OPEN", now.AddSeconds(-1), now), "OVERDUE", "Prazo vencido");
Check(LgpdActionDeadlineRules.Classify("IN_PROGRESS", now, now), "NEXT_7", "Vence agora");
Check(LgpdActionDeadlineRules.Classify("OPEN", now.AddDays(7), now), "NEXT_7", "Limite exato de 7 dias");
Check(LgpdActionDeadlineRules.Classify("OPEN", now.AddDays(7).AddSeconds(1), now), "NEXT_30", "Mais de 7, menos de 30 dias");
Check(LgpdActionDeadlineRules.Classify("OPEN", now.AddDays(30), now), "NEXT_30", "Limite exato de 30 dias");
Check(LgpdActionDeadlineRules.Classify("OPEN", now.AddDays(31), now), "ON_TIME", "Prazo longo");
Check(LgpdActionDeadlineRules.Classify("COMPLETED", now.AddDays(-300), now), "COMPLETED", "Plano concluído não gera alerta");
Console.WriteLine("LGPD 1.40.1: regras de prazo validadas.");
