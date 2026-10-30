using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class AssetInventoryCampaign : AuditableEntity
{
 private AssetInventoryCampaign(){}
 public AssetInventoryCampaign(string name,Guid owner,Guid reviewer,Guid? department,string location,DateOnly due,DateOnly today,string actor){AssetMaintenance.Require(name,3,160,"Nome da campanha: 3 a 160 caracteres.");if(owner==Guid.Empty||reviewer==Guid.Empty||owner==reviewer||department==Guid.Empty||due<today||due>today.AddYears(2)||location.Length>180)throw new ArgumentException("Confira responsáveis distintos, escopo e prazo da campanha.");Name=name.Trim();OwnerUserId=owner;ReviewerUserId=reviewer;DepartmentId=department;Location=location.Trim();DueOn=due;CreatedBy=actor;}
 public string Name{get;private set;}="";
 public Guid OwnerUserId{get;private set;}
 public Guid ReviewerUserId{get;private set;}
 public Guid? DepartmentId{get;private set;}
 public string Location{get;private set;}="";
 public DateOnly DueOn{get;private set;}
 public string State{get;private set;}="Open";
 public string Conclusion{get;private set;}="";
 public DateTimeOffset? ClosedAt{get;private set;}
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public void Close(Guid actorId,bool allCompleted,string reason,string actor){if(State!="Open"||actorId!=ReviewerUserId||!allCompleted)throw new ArgumentException("A conclusão exige o conferente e todos os itens validados.");AssetMaintenance.Require(reason,20,2000,"Conclusão: 20 a 2000 caracteres.");Conclusion=reason.Trim();State="Completed";ClosedAt=DateTimeOffset.UtcNow;Change(actor);}
 public void Cancel(string reason,string actor){if(State!="Open")throw new ArgumentException("Campanha já encerrada.");AssetMaintenance.Require(reason,20,2000,"Justifique o cancelamento em 20 a 2000 caracteres.");Conclusion=reason.Trim();State="Cancelled";ClosedAt=DateTimeOffset.UtcNow;Change(actor);}
 public void Assign(Guid owner,Guid reviewer,string reason,string actor){if(State!="Open"||owner==Guid.Empty||reviewer==Guid.Empty||owner==reviewer)throw new ArgumentException("Responsáveis distintos são necessários em campanha aberta.");AssetMaintenance.Require(reason,20,2000,"Justifique a substituição de responsáveis.");OwnerUserId=owner;ReviewerUserId=reviewer;Change(actor);}
}
public sealed class AssetInventoryItem : AuditableEntity
{
 private AssetInventoryItem(){}
 public AssetInventoryItem(Guid campaign,Notebook n,Guid? custody,Guid? holder,string holderName,string actor,bool reserved=false){CampaignId=campaign;NotebookId=n.Id;ReferenceRevision=n.Revision;ReferenceAssetTag=n.AssetTag;ReferenceSerial=n.SerialNumber;ReferenceType=n.EquipmentType;ReferenceLocation=n.Location;ReferenceHolderId=holder;ReferenceHolderName=holderName;ReferenceStatus=custody.HasValue?"InUse":reserved?"Reserved":n.Status;ReferenceCustodyId=custody;CreatedBy=actor;}
 public AssetInventoryItem(Guid campaign,string tag,string serial,string type,string actor){if(campaign==Guid.Empty||!EquipmentKinds.All.Contains(type)||(string.IsNullOrWhiteSpace(tag)&&string.IsNullOrWhiteSpace(serial))||tag.Length>80||serial.Length>120)throw new ArgumentException("Informe patrimônio ou série e tipo do item encontrado.");CampaignId=campaign;ReferenceAssetTag=tag.Trim().ToUpperInvariant();ReferenceSerial=serial.Trim().ToUpperInvariant();ReferenceType=type;CreatedBy=actor;}
 public Guid CampaignId{get;private set;}
 public Guid? NotebookId{get;private set;}
 public Guid? ReferenceRevision{get;private set;}
 public string ReferenceAssetTag{get;private set;}="";
 public string ReferenceSerial{get;private set;}="";
 public string ReferenceType{get;private set;}="";
 public string ReferenceLocation{get;private set;}="";
 public Guid? ReferenceHolderId{get;private set;}
 public string ReferenceHolderName{get;private set;}="";
 public string ReferenceStatus{get;private set;}="";
 public Guid? ReferenceCustodyId{get;private set;}
 public string State{get;private set;}="AwaitingCapture";
 public string Finding{get;private set;}="Pending";
 public bool? Found{get;private set;}
 public string ObservedLocation{get;private set;}="";
 public Guid? ObservedHolderId{get;private set;}
 public string ObservedHolderName{get;private set;}="";
 public string Condition{get;private set;}="";
 public string Observation{get;private set;}="";
 public DateOnly? CheckedOn{get;private set;}
 public Guid? CapturedBy{get;private set;}
 public DateTimeOffset? CapturedAt{get;private set;}
 public Guid? CaptureAssetRevision{get;private set;}
 public string Plan{get;private set;}="";
 public string Action{get;private set;}="None";
 public string ExecutionEvidence{get;private set;}="";
 public Guid? ExecutedBy{get;private set;}
 public Guid? RegisteredAssetId{get;private set;}
 public Guid? ReviewedBy{get;private set;}
 public DateTimeOffset? ReviewedAt{get;private set;}
 public Guid? ReviewedAssetRevision{get;private set;}
 public string Decision{get;private set;}="";
 public Guid Revision{get;private set;}=Guid.NewGuid();
 public static readonly string[] Actions=["CorrectRecord","ReturnTransfer","Maintenance","InvestigateMissing","RegisterAsset","KeepJustified"];
 public void Capture(bool found,string location,Guid? holder,string holderName,string condition,string observation,DateOnly date,DateOnly opened,DateOnly today,Guid person,Guid? currentRevision,string action,string plan,string actor){
  if(State!="AwaitingCapture"||person==Guid.Empty||holder==Guid.Empty||date<opened||date>today||!NotebookId.HasValue&&!found)throw new ArgumentException("Conferência indisponível ou data/responsável inválido.");
  AssetMaintenance.Require(observation,20,2000,"Descreva a conferência em 20 a 2000 caracteres.");if(location.Length>180||found&&string.IsNullOrWhiteSpace(location)||!new[]{"Good","Worn","Damaged","NotApplicable"}.Contains(condition)||found&&condition=="NotApplicable")throw new ArgumentException("Informe localização e condição física do item encontrado.");
  var finding=!NotebookId.HasValue?"Unregistered":!found?"Missing":!string.Equals(location.Trim(),ReferenceLocation.Trim(),StringComparison.OrdinalIgnoreCase)||holder!=ReferenceHolderId||ReferenceStatus=="Lost"||condition is "Worn" or "Damaged"?"Divergent":"Matches";
  if(finding!="Matches"){if(!Actions.Contains(action)||finding=="Unregistered"&&action is not ("RegisterAsset" or "KeepJustified"))throw new ArgumentException("Selecione a providência para regularização.");AssetMaintenance.Require(plan,20,2000,"Descreva o plano de regularização em 20 a 2000 caracteres.");}
  Found=found;ObservedLocation=found?location.Trim():"";ObservedHolderId=found?holder:null;ObservedHolderName=found?holderName:"";Condition=found?condition:"NotApplicable";Observation=observation.Trim();CheckedOn=date;CapturedBy=person;CapturedAt=DateTimeOffset.UtcNow;CaptureAssetRevision=currentRevision;Finding=finding;Action=finding=="Matches"?"None":action;Plan=finding=="Matches"?"":plan.Trim();ExecutionEvidence="";ExecutedBy=null;RegisteredAssetId=null;State="PendingReview";Change(actor);
 }
 public void Review(bool approve,Guid reviewer,string reason,Guid? currentRevision,string actor){
  if(State is not ("PendingReview" or "PendingValidation")||reviewer==Guid.Empty||reviewer==CapturedBy||reviewer==ExecutedBy)throw new ArgumentException("A validação exige outra pessoa e um item aguardando conferência.");AssetMaintenance.Require(reason,20,2000,"Registre decisão e justificativa em 20 a 2000 caracteres.");
  var validating=State=="PendingValidation";ReviewedBy=reviewer;ReviewedAt=DateTimeOffset.UtcNow;ReviewedAssetRevision=currentRevision;Decision=reason.Trim();State=approve?(validating||Finding=="Matches"?"Completed":"TreatmentApproved"):(validating?"TreatmentApproved":"AwaitingCapture");Change(actor);
 }
 public void Execute(string evidence,Guid person,Guid? registeredAsset,string actor){if(State!="TreatmentApproved"||person==Guid.Empty)throw new ArgumentException("A regularização precisa de aprovação prévia.");AssetMaintenance.Require(evidence,20,2000,"Informe evidência/referência da execução em 20 a 2000 caracteres.");if(Action=="RegisterAsset"&&registeredAsset==null)throw new ArgumentException("Cadastre primeiro o ativo com o patrimônio/série encontrados.");ExecutionEvidence=evidence.Trim();ExecutedBy=person;RegisteredAssetId=registeredAsset;State="PendingValidation";Change(actor);}
 public void Recheck(string reason,string actor){if(State!="Completed")throw new ArgumentException("Solicite nova conferência apenas de item já validado.");AssetMaintenance.Require(reason,20,2000,"Justifique a nova conferência.");State="AwaitingCapture";Decision=reason.Trim();Change(actor);}
 public void RecordPhoto(string actor){if(State=="Completed")throw new ArgumentException("Item já validado.");Change(actor);}
 private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
public sealed class AssetInventoryPhoto : AuditableEntity
{
 private AssetInventoryPhoto(){}
 public AssetInventoryPhoto(Guid item,string media,byte[] content,string hash,string actor){ItemId=item;MediaType=media;Content=content;Sha256=hash;CreatedBy=actor;}
 public Guid ItemId{get;private set;}
 public string MediaType{get;private set;}="";
 public byte[] Content{get;private set;}=[];
 public string Sha256{get;private set;}="";
}
