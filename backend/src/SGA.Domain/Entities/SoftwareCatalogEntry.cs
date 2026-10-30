using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed record SoftwareDetails(string Name,string Publisher,string Versions,string Purpose,string Licensing,string OfficialUrl,string Conditions,Guid ResponsibleUserId,DateOnly ReviewOn,string EvidenceUrl);
public sealed class SoftwareCatalogEntry : AuditableEntity
{
 private SoftwareCatalogEntry() { }
 public SoftwareCatalogEntry(SoftwareDetails details,string actor){Configure(details,actor);CreatedBy=actor;}
 public string Name { get; private set; }="";
 public string Publisher { get; private set; }="";
 public string NormalizedName { get; private set; }="";
 public string NormalizedPublisher { get; private set; }="";
 public string Versions { get; private set; }="";
 public string Purpose { get; private set; }="";
 public string Licensing { get; private set; }="";
 public string OfficialUrl { get; private set; }="";
 public string Conditions { get; private set; }="";
 public string EvidenceUrl { get; private set; }="";
 public Guid ResponsibleUserId { get; private set; }
 public DateOnly ReviewOn { get; private set; }
 public string State { get; private set; }="UnderReview";
 public string DecisionReason { get; private set; }="Cadastro aguardando avaliação";
 public Guid? EvaluatedByUserId { get; private set; }
 public string EvaluatorName { get; private set; }="";
 public DateTimeOffset? EvaluatedAt { get; private set; }
 public Guid Revision { get; private set; }=Guid.NewGuid();
 public static bool Https(string s)=>string.IsNullOrEmpty(s)||(Uri.TryCreate(s,UriKind.Absolute,out var u)&&u.Scheme=="https"&&string.IsNullOrEmpty(u.UserInfo)&&!string.IsNullOrEmpty(u.Host));
 public static string Key(string value)=>value.Trim().Normalize().ToUpperInvariant();
 public void Configure(SoftwareDetails d,string actor)
 {
  if(string.IsNullOrWhiteSpace(d.Name)||d.Name.Trim().Length>180||string.IsNullOrWhiteSpace(d.Publisher)||d.Publisher.Trim().Length>180||string.IsNullOrWhiteSpace(d.Versions)||d.Versions.Trim().Length>500||string.IsNullOrWhiteSpace(d.Purpose)||d.Purpose.Trim().Length>2000||string.IsNullOrWhiteSpace(d.Licensing)||d.Licensing.Trim().Length>500||d.Conditions.Length>2000||d.OfficialUrl.Length>1000||d.EvidenceUrl.Length>1000||!Https(d.OfficialUrl)||!Https(d.EvidenceUrl)||d.ResponsibleUserId==Guid.Empty||d.ReviewOn==default)throw new ArgumentException("Preencha nome/fabricante (até 180), versões/licenciamento (até 500), finalidade (até 2000), responsável e links HTTPS válidos (até 1000). Condições: até 2000 caracteres.");
  Name=d.Name.Trim();Publisher=d.Publisher.Trim();NormalizedName=Key(Name);NormalizedPublisher=Key(Publisher);Versions=d.Versions.Trim();Purpose=d.Purpose.Trim();Licensing=d.Licensing.Trim();OfficialUrl=d.OfficialUrl.Trim();Conditions=d.Conditions.Trim();ResponsibleUserId=d.ResponsibleUserId;ReviewOn=d.ReviewOn;EvidenceUrl=d.EvidenceUrl.Trim();
  State="UnderReview";DecisionReason="Dados cadastrados ou alterados; nova avaliação necessária";EvaluatedAt=null;EvaluatedByUserId=null;EvaluatorName="";Change(actor);
 }
 public void Decide(string state,string reason,Guid evaluatorId,string evaluatorName,string actor,DateOnly today)
 {
  if(!new[]{"Approved","UnderReview","Prohibited"}.Contains(state)||string.IsNullOrWhiteSpace(reason)||reason.Trim().Length>2000||evaluatorId==Guid.Empty)throw new ArgumentException("Selecione um estado válido e justifique a decisão em até 2000 caracteres.");
  if(state=="Approved"&&(ReviewOn<=today||string.IsNullOrWhiteSpace(EvidenceUrl)))throw new ArgumentException("Para homologar, informe uma próxima revisão futura e um link HTTPS para a evidência da avaliação.");
  State=state;DecisionReason=reason.Trim();EvaluatedByUserId=evaluatorId;EvaluatorName=evaluatorName;EvaluatedAt=DateTimeOffset.UtcNow;Change(actor);
 }
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class SoftwareCatalogHistory : AuditableEntity
{
 private SoftwareCatalogHistory() { }
 public SoftwareCatalogHistory(Guid softwareId,string action,string reason,string beforeJson,string afterJson,string actor){SoftwareId=softwareId;Action=action;Reason=reason;BeforeJson=beforeJson;AfterJson=afterJson;CreatedBy=actor;}
 public Guid SoftwareId { get; private set; }
 public string Action { get; private set; }="";
 public string Reason { get; private set; }="";
 public string BeforeJson { get; private set; }="";
 public string AfterJson { get; private set; }="";
}
