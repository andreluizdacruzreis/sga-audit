using SGA.Domain.Common;
namespace SGA.Domain.Entities;

// Each record preserves its original bytes. Corrections are new signed attachments.
public sealed class NotebookDocument : AuditableEntity
{
    private NotebookDocument() { }
    public NotebookDocument(Guid documentId, Guid custodyId, string kind, Guid? termId, string fileName, byte[] content,
        string sha256, string snapshotJson, string reason, string actor)
    {
        Id = documentId; CustodyId = custodyId; Kind = kind; TermId = termId; FileName = fileName;
        Content = content; Size = content.Length; Sha256 = sha256;
        SnapshotJson = snapshotJson; Reason = reason; CreatedBy = actor;
    }
    public Guid CustodyId { get; private set; }
    // Delivery, Return, SignedDelivery, SignedReturn.
    public string Kind { get; private set; } = "";
    public Guid? TermId { get; private set; }
    public string FileName { get; private set; } = "";
    public byte[] Content { get; private set; } = [];
    public int Size { get; private set; }
    public string Sha256 { get; private set; } = "";
    public string SnapshotJson { get; private set; } = "";
    public string Reason { get; private set; } = "";
}
