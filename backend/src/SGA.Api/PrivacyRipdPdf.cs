using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using SGA.Domain.Entities;

namespace SGA.Api;

/// <summary>Minuta RIPD em memória. Não salva PDF em banco, Blob ou filesystem.</summary>
public static class PrivacyRipdPdf
{
    public static byte[] Create(RopaActivity ropa, IReadOnlyList<PrivacyRisk> risks, string actor, DateTimeOffset issuedAt)
    {
        // Fonte configurada na inicialização da API: NotebookTermPdf.ConfigureFonts().
        var doc = new Document();
        doc.Info.Title = "Rascunho RIPD — " + ropa.Code;
        doc.Info.Author = "SGA — BrGaap";
        var normal = doc.Styles[StyleNames.Normal]
            ?? throw new InvalidOperationException("Estilo normal de PDF indisponível.");
        normal.Font.Name = "SGA DejaVu";
        normal.Font.Size = 9;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(6);
        var section = doc.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromCentimeter(2);
        section.PageSetup.BottomMargin = Unit.FromCentimeter(2);
        section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        section.PageSetup.RightMargin = Unit.FromCentimeter(2);
        var header = section.Headers.Primary.AddParagraph("BRGAAP | SGA — PRIVACIDADE E LGPD");
        header.Format.Font.Size = 8;
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Alignment = ParagraphAlignment.Right;
        footer.AddText("MINUTA • Página "); footer.AddPageField(); footer.AddText(" de "); footer.AddNumPagesField();
        var title = section.AddParagraph("RASCUNHO DE RIPD — NÃO APROVADO");
        title.Format.Font.Size = 16; title.Format.Font.Bold = true;
        title.Format.Font.Color = Colors.DarkBlue;
        void Heading(string text)
        {
            var p = section.AddParagraph(text);
            p.Format.Font.Bold = true; p.Format.Font.Size = 11;
            p.Format.SpaceBefore = Unit.FromPoint(12); p.Format.KeepWithNext = true;
        }
        void Field(string name, string? value)
        {
            var p = section.AddParagraph();
            p.AddFormattedText(name + ": ", TextFormat.Bold);
            p.AddText(string.IsNullOrWhiteSpace(value) ? "Não informado" : value);
        }
        var when = issuedAt.ToString("dd/MM/yyyy HH:mm 'UTC'", CultureInfo.GetCultureInfo("pt-BR"));
        Heading("1. Identificação e contexto");
        Field("Operação", ropa.Code + " — " + ropa.Name);
        Field("Processo de negócio", ropa.BusinessProcess);
        Field("Finalidade do tratamento", ropa.Purpose);
        Field("Papel do agente", ropa.AgentRole);
        Field("Base legal informada", ropa.LegalBasis);
        Field("Necessidade e proporcionalidade", ropa.NecessityJustification);
        Field("Emitido em", when);
        Field("Emitido por", actor);
        Heading("2. Medidas e governança do tratamento");
        Field("Retenção", ropa.RetentionRule);
        Field("Descarte", ropa.DisposalMethod);
        Field("Compartilhamento", ropa.SharingDescription);
        Field("Transferência internacional", ropa.InternationalTransfer ? "Sim — " + ropa.TransferCountry + "; mecanismo: " + ropa.TransferMechanism : "Não informada");
        Field("Tratamento de dados de menores", ropa.IncludesMinors ? "Sim — " + ropa.MinorsSafeguards : "Não informado");
        Heading("3. Riscos identificados, controles e medidas");
        foreach (var r in risks)
        {
            var p = section.AddParagraph(r.Title + " [" + r.Status + "]");
            p.Format.Font.Bold = true; p.Format.KeepWithNext = true;
            Field("Ameaça", r.Threat);
            Field("Dano potencial aos titulares", r.PotentialHarm);
            Field("Controles existentes", r.ExistingControls);
            Field("Mitigação proposta", r.Mitigation);
            Field("Risco inerente", $"{r.Likelihood} × {r.Impact} = {PrivacyRiskRules.Score(r.Likelihood, r.Impact)} ({PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.Likelihood, r.Impact))})");
            Field("Risco residual estimado", $"{r.ResidualLikelihood} × {r.ResidualImpact} = {PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact)} ({PrivacyRiskRules.Level(PrivacyRiskRules.Score(r.ResidualLikelihood, r.ResidualImpact))})");
            Field("Vínculo com plano de ação", r.ActionPlanId?.ToString() ?? "Não vinculado");
            Field("Avaliação sobre RIPD", (r.RipdEvaluationRequired ? "Revisão do RIPD indicada" : "Revisão do RIPD não indicada") + " — " + r.RipdJustification);
            Field("Revisão e decisão", r.ReviewNote);
        }
        Heading("4. Limitações e encaminhamento");
        section.AddParagraph("Este documento é uma MINUTA automática baseada nos registros do SGA no instante da emissão. " +
            "Riscos não aprovados podem estar incluídos. A matriz 5 × 5 usa faixas operacionais propostas, " +
            "a serem aprovadas pela governança. Não equivale a um RIPD final, não declara conformidade legal, " +
            "não substitui a avaliação do encarregado, jurídico e responsáveis pelo tratamento, " +
            "e não contém assinaturas ou certificação independente. O PDF não é armazenado pelo SGA.");
        var renderer = new PdfDocumentRenderer { Document = doc };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);
        return stream.ToArray();
    }
}
