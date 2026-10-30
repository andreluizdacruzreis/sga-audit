using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;

namespace SGA.Api;

/// <summary>
/// A point-in-time export of a change. The caller must enforce authorization and
/// construct this snapshot from a consistent database read before calling Create.
/// </summary>
public sealed record ChangeDossierSnapshot(
    Guid ChangeId,
    string Code,
    string Title,
    string State,
    string Category,
    string Type,
    string Environment,
    string AssetName,
    string DepartmentName,
    string RequesterName,
    string OwnerName,
    string ApproverName,
    string ValidatorName,
    int PlanVersion,
    string Risk,
    int Impact,
    int Likelihood,
    string Description,
    string BusinessReason,
    string AffectedScope,
    string RiskAssessment,
    bool BackupRequired,
    string BackupPlan,
    string ExecutionPlan,
    string ValidationPlan,
    string RollbackPlan,
    string CommunicationPlan,
    string EmergencyReason,
    DateTimeOffset WindowStart,
    DateTimeOffset WindowEnd,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? RiskApprovedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    DateTimeOffset? ClosedAt,
    string Outcome,
    string BackupEvidence,
    string CompletionEvidence,
    string ValidationEvidence,
    DateTimeOffset IssuedAt,
    string IssuedBy,
    IReadOnlyList<ChangeDossierHistoryItem> History);

public sealed record ChangeDossierHistoryItem(
    DateTimeOffset CreatedAt,
    string Kind,
    string CreatedBy,
    string Description,
    string EvidenceUrl);

public static class ChangeDossierPdf
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static byte[] Create(ChangeDossierSnapshot s)
    {
        ArgumentNullException.ThrowIfNull(s);
        // Font resolver must be initialized once during startup by NotebookTermPdf.ConfigureFonts().
        var document = new Document();
        document.Info.Title = $"Dossiê de auditoria da mudança {s.Code}";
        document.Info.Author = "BrGaap — SGA — Sistema de Gestão e Auditoria";
        document.Info.Subject = $"GMUD {s.ChangeId} — plano v{s.PlanVersion}";

        var normal = document.Styles[StyleNames.Normal]
            ?? throw new InvalidOperationException("Estilo normal do PDF não encontrado.");
        normal.Font.Name = "SGA DejaVu";
        normal.Font.Size = 9;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(6);

        var section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromCentimeter(2);
        section.PageSetup.BottomMargin = Unit.FromCentimeter(2);
        section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        section.PageSetup.RightMargin = Unit.FromCentimeter(2);

        var header = section.Headers.Primary.AddParagraph("BRGAAP  |  SGA — GESTÃO DE MUDANÇAS");
        header.Format.Font.Size = 8;
        header.Format.Font.Color = Colors.DarkBlue;
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Font.Size = 8;
        footer.Format.Alignment = ParagraphAlignment.Right;
        footer.AddText("SGA • Página ");
        footer.AddPageField();
        footer.AddText(" de ");
        footer.AddNumPagesField();

        var title = section.AddParagraph("DOSSIÊ DE AUDITORIA — GMUD");
        title.Format.Font.Size = 16;
        title.Format.Font.Bold = true;
        title.Format.Font.Color = Colors.DarkBlue;
        title.Format.KeepWithNext = true;
        title.Format.SpaceAfter = Unit.FromPoint(12);

        void Heading(string heading)
        {
            var p = section.AddParagraph(heading);
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 11;
            p.Format.SpaceBefore = Unit.FromPoint(11);
            p.Format.KeepWithNext = true;
        }

        void Field(string label, string? value)
        {
            var p = section.AddParagraph();
            p.AddFormattedText(label + ": ", TextFormat.Bold);
            var lines = (string.IsNullOrWhiteSpace(value) ? "Não informado" : value)
                .Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                if (i > 0) p.AddLineBreak();
                p.AddText(lines[i]);
            }
        }

        string Date(DateTimeOffset? value) => value.HasValue
            ? TimeZoneInfo.ConvertTime(value.Value, Brasilia).ToString("dd/MM/yyyy HH:mm '• Brasília'", Culture)
            : "Não registrado";

        Heading("1. Identificação e emissão");
        Field("Código", s.Code);
        Field("ID", s.ChangeId.ToString());
        Field("Título", s.Title);
        Field("Estado no momento da emissão", s.State);
        Field("Versão do planejamento", s.PlanVersion.ToString(Culture));
        Field("Emitido em", Date(s.IssuedAt));
        Field("Emitido por", s.IssuedBy);

        Heading("2. Escopo e responsáveis");
        Field("Sistema / ativo", s.AssetName);
        Field("Departamento", s.DepartmentName);
        Field("Ambiente", s.Environment);
        Field("Categoria", s.Category);
        Field("Tipo", s.Type);
        Field("Solicitante", s.RequesterName);
        Field("Executor", s.OwnerName);
        Field("Aprovador", s.ApproverName);
        Field("Validador", s.ValidatorName);
        Field("Descrição", s.Description);
        Field("Justificativa de negócio", s.BusinessReason);
        Field("Escopo afetado", s.AffectedScope);
        if (s.Type == "Emergency") Field("Justificativa emergencial", s.EmergencyReason);

        Heading("3. Risco, controles e planejamento");
        Field("Classificação de risco", s.Risk);
        Field("Impacto", s.Impact.ToString(Culture));
        Field("Probabilidade", s.Likelihood.ToString(Culture));
        Field("Análise de risco", s.RiskAssessment);
        Field("Backup requerido pelo plano", s.BackupRequired ? "Sim" : "Não");
        Field("Plano de backup", s.BackupPlan);
        Field("Plano de execução", s.ExecutionPlan);
        Field("Plano de validação", s.ValidationPlan);
        Field("Plano de rollback", s.RollbackPlan);
        Field("Plano de comunicação", s.CommunicationPlan);
        Field("Janela aprovada / planejada", Date(s.WindowStart) + " até " + Date(s.WindowEnd));

        Heading("4. Aprovações e marcos da execução");
        Field("Submissão", Date(s.SubmittedAt));
        Field("Aprovação operacional", Date(s.ApprovedAt));
        Field("Aprovação adicional de risco", Date(s.RiskApprovedAt));
        Field("Início real", Date(s.StartedAt));
        Field("Fim real", Date(s.FinishedAt));
        Field("Encerramento", Date(s.ClosedAt));
        Field("Resultado", s.Outcome);

        Heading("5. Evidências e validação");
        Field("Evidência de backup", s.BackupEvidence);
        Field("Evidência de conclusão", s.CompletionEvidence);
        Field("Evidência de validação", s.ValidationEvidence);

        Heading("6. Histórico da mudança e do rollback");
        if (s.History.Count == 0)
        {
            section.AddParagraph("Não há eventos registrados no histórico disponibilizado.");
        }
        else
        {
            foreach (var entry in s.History.OrderBy(e => e.CreatedAt))
            {
                var p = section.AddParagraph();
                p.Format.KeepTogether = true;
                p.AddFormattedText($"{Date(entry.CreatedAt)} | {entry.Kind} | {entry.CreatedBy}", TextFormat.Bold);
                p.AddLineBreak();
                p.AddText(string.IsNullOrWhiteSpace(entry.Description) ? "Sem descrição" : entry.Description);
                if (!string.IsNullOrWhiteSpace(entry.EvidenceUrl))
                {
                    p.AddLineBreak();
                    p.AddText("Referência de evidência: " + entry.EvidenceUrl);
                }
            }
        }

        Heading("7. Nota de integridade e limitações");
        section.AddParagraph("Documento emitido a partir dos dados disponíveis no SGA na data indicada. " +
            "Os endereços de evidência são referências, não anexos incorporados. " +
            "Este PDF não constitui assinatura digital, certificação de conformidade ou prova independente " +
            "de integridade. O hash SHA-256 deve ser calculado sobre os bytes finais no endpoint de emissão " +
            "e armazenado em um registro auditável para permitir verificação posterior.");

        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);
        return stream.ToArray();
    }
}
