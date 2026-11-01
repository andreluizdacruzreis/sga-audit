namespace SGA.Api;

/// <summary>
/// Situação do prazo baseada no instante UTC. Apenas planos não concluídos geram alertas;
/// o prazo original permanece inalterado para fins de auditoria.
/// </summary>
public static class LgpdActionDeadlineRules
{
    public static string Classify(string status, DateTimeOffset dueAt, DateTimeOffset now)
    {
        if (status == "COMPLETED") return "COMPLETED";
        if (dueAt < now) return "OVERDUE";
        if (dueAt <= now.AddDays(7)) return "NEXT_7";
        if (dueAt <= now.AddDays(30)) return "NEXT_30";
        return "ON_TIME";
    }
}
