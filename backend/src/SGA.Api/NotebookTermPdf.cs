using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
namespace SGA.Api;

public sealed record NotebookTermSnapshot(string TemplateVersion, Guid DocumentId, Guid CustodyId, string Kind,
    DateTimeOffset IssuedAt, string IssuedBy, string AssetTag, string SerialNumber, string Manufacturer,
    string Model, string Hostname, string UserName, string UserEmail, DateOnly DeliveredOn,
    DateOnly? ExpectedReturnOn, DateOnly? ReturnedOn, string DeliveryCondition, string Accessories,
    string DeliveryNotes, string? ReturnCondition, string? ReturnedAccessories, string? ReturnNotes,string EquipmentType="Notebook",string EquipmentLocation="",string? SourceTicketCode=null,string? ReturnReference=null);

public static class NotebookTermPdf
{
    public static void ConfigureFonts() => GlobalFontSettings.FontResolver = new SgaTermFontResolver();

    public static byte[] Create(NotebookTermSnapshot s)
    {
        var culture = CultureInfo.GetCultureInfo("pt-BR");
        string Date(DateOnly? d) => d?.ToString("dd/MM/yyyy", culture) ?? "Não informada";
        var delivery = s.Kind == "Delivery";
        var document = new Document();
        document.Info.Title = delivery ? "Termo de entrega e responsabilidade de equipamento" : "Termo de devolução de equipamento";
        document.Info.Author = "BrGaap — SGA — Sistema de Gestão e Auditoria";
        document.Info.Subject = $"Custódia {s.CustodyId} / patrimônio {s.AssetTag}";
        var normal = document.Styles[StyleNames.Normal] ?? throw new InvalidOperationException("Estilo normal do PDF não encontrado.");
        normal.Font.Name = "SGA DejaVu"; normal.Font.Size = 10;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(7);
        var section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromCentimeter(2);
        section.PageSetup.BottomMargin = Unit.FromCentimeter(2);
        section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        section.PageSetup.RightMargin = Unit.FromCentimeter(2);
        var header = section.Headers.Primary.AddParagraph("BRGAAP  |  SGA — SISTEMA DE GESTÃO E AUDITORIA");
        header.Format.Font.Size = 8; header.Format.Font.Color = Colors.DarkBlue;
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Font.Size = 8; footer.Format.Alignment = ParagraphAlignment.Right;
        footer.AddText("SGA • Página "); footer.AddPageField(); footer.AddText(" de "); footer.AddNumPagesField();
        var title = section.AddParagraph(document.Info.Title.ToUpperInvariant());
        title.Format.Font.Size = 16; title.Format.Font.Bold = true; title.Format.Font.Color = Colors.DarkBlue;
        title.Format.SpaceAfter = Unit.FromPoint(14); title.Format.KeepWithNext = true;

        void Heading(string value)
        {
            var p = section.AddParagraph(value);
            p.Format.Font.Bold = true; p.Format.Font.Size = 11;
            p.Format.SpaceBefore = Unit.FromPoint(10); p.Format.KeepWithNext = true;
        }
        void Field(string label, string? value)
        {
            var p = section.AddParagraph();
            p.AddFormattedText(label + ": ", TextFormat.Bold);
            // Plain text, never markup. Preserve line breaks in conditions and notes.
            var lines = (string.IsNullOrWhiteSpace(value) ? "Não informado" : value).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (var i = 0; i < lines.Length; i++) { if (i > 0) p.AddLineBreak(); p.AddText(lines[i]); }
        }
        Heading("1. Identificação do registro");
        Field("Documento", s.DocumentId.ToString());
        Field("Custódia", s.CustodyId.ToString());
        Field("Emissão", s.IssuedAt.ToOffset(TimeSpan.FromHours(-3)).ToString("dd/MM/yyyy HH:mm '• Brasília'", culture));
        Field("Emitido por", s.IssuedBy);
        Heading("2. Colaborador responsável");
        Field("Nome", s.UserName); Field("E-mail corporativo", s.UserEmail);
        Heading("3. Equipamento");
        Field("Tipo", s.EquipmentType); Field("Localização",s.EquipmentLocation); if(s.SourceTicketCode!=null) Field("Chamado de origem",s.SourceTicketCode); if(s.ReturnReference!=null) Field("Recolhimento patrimonial",s.ReturnReference);
        Field("Patrimônio", s.AssetTag); Field("Número de série", s.SerialNumber);
        Field("Fabricante / modelo", s.Manufacturer + " / " + s.Model); Field("Hostname", s.Hostname);
        Heading(delivery ? "4. Registro da entrega" : "4. Registro da devolução");
        Field("Data da entrega", Date(s.DeliveredOn));
        if (delivery)
        {
            Field("Previsão de devolução", Date(s.ExpectedReturnOn));
            Field("Condição na entrega", s.DeliveryCondition); Field("Acessórios entregues", s.Accessories);
            Field("Observações da entrega", s.DeliveryNotes);
        }
        else
        {
            Field("Data da devolução", Date(s.ReturnedOn));
            Field("Condição recebida", s.ReturnCondition); Field("Acessórios devolvidos", s.ReturnedAccessories);
            Field("Observações e pendências registradas", s.ReturnNotes);
        }
        Heading("5. Conferência e assinaturas");
        section.AddParagraph(delivery
            ? "Confirmo o recebimento do equipamento e dos acessórios descritos neste documento, nas condições registradas. A utilização deverá observar as políticas internas aplicáveis. Eventuais divergências devem ser registradas junto à equipe responsável."
            : "As partes registram a devolução do equipamento nas condições e com os acessórios descritos neste documento. Eventuais divergências ou pendências constam nas observações acima.");
        section.AddParagraph("Local e data: __________________________________________________");
        var signature = section.AddParagraph("\n____________________________________________________________\nColaborador: " + s.UserName + "\n\n____________________________________________________________\nRepresentante da empresa: nome e assinatura");
        signature.Format.KeepTogether = true;
        var note = section.AddParagraph("Modelo SGA " + s.TemplateVersion + ". O PDF gerado não contém assinatura. Após a conferência e assinatura, anexe o arquivo à mesma custódia. A emissão preserva os dados disponíveis no SGA nesta data.");
        note.Format.Font.Size = 8; note.Format.SpaceBefore = Unit.FromPoint(12);
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);
        return stream.ToArray();
    }

    private sealed class SgaTermFontResolver : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
            => new(bold ? "sga-bold" : "sga-regular", false, italic);
        public byte[] GetFont(string faceName)
        {
            var name = faceName == "sga-bold" ? "DejaVuSans-Bold.ttf" : "DejaVuSans.ttf";
            using var stream = typeof(NotebookTermPdf).Assembly.GetManifestResourceStream("SGA.Api.DocumentFonts." + name)
                ?? throw new InvalidOperationException("Fonte incorporada do termo não encontrada.");
            using var buffer = new MemoryStream(); stream.CopyTo(buffer); return buffer.ToArray();
        }
    }
}
