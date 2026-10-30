using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class BackupEvidence : AuditableEntity
{
    private BackupEvidence() { }
    public BackupEvidence(Guid? runId,Guid? restoreTestId,string originalFileName,string fileName,string mediaType,
        byte[] content,string sha256,string description,string actor)
    {
        RunId=runId;RestoreTestId=restoreTestId;OriginalFileName=originalFileName;FileName=fileName;MediaType=mediaType;
        Content=content;Size=content.Length;Sha256=sha256;Description=description;CreatedBy=actor;
    }
    public Guid? RunId { get; private set; }
    public Guid? RestoreTestId { get; private set; }
    public string OriginalFileName { get; private set; } = "";
    public string FileName { get; private set; } = "";
    public string MediaType { get; private set; } = "";
    public byte[] Content { get; private set; } = [];
    public int Size { get; private set; }
    public string Sha256 { get; private set; } = "";
    public string Description { get; private set; } = "";
    public bool Voided { get; private set; }
    public string VoidReason { get; private set; } = "";
    public void Invalidate(string reason,string actor) { Voided=true;VoidReason=reason;Touch(actor); }
}
