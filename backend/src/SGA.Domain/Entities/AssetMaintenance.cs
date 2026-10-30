using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class AssetMaintenance : AuditableEntity
{
    private AssetMaintenance() { }
    public AssetMaintenance(Guid notebookId,Guid ticketId,Guid owner,DateOnly startedOn,DateOnly expectedOn,string defect,string actor,DateOnly today)
    {
        if(notebookId==Guid.Empty||ticketId==Guid.Empty||owner==Guid.Empty||startedOn==default||startedOn>today||expectedOn<startedOn)throw new ArgumentException("Informe ativo, chamado, responsável e datas válidas.");
        Require(defect,20,2000,"Descreva o defeito em 20 a 2000 caracteres.");
        NotebookId=notebookId;TicketId=ticketId;OwnerUserId=owner;StartedOn=startedOn;ExpectedOn=expectedOn;Defect=defect.Trim();CreatedBy=actor;
    }
    public Guid NotebookId {get;private set;}
    public Guid TicketId {get;private set;}
    public Guid OwnerUserId {get;private set;}
    public DateOnly StartedOn {get;private set;}
    public DateOnly ExpectedOn {get;private set;}
    public string Defect {get;private set;}="";
    public string State {get;private set;}="InProgress";
    public string Diagnosis {get;private set;}="";
    public string Provider {get;private set;}="";
    public string WorkPerformed {get;private set;}="";
    public string Evidence {get;private set;}="";
    public decimal Cost {get;private set;}
    public DateOnly? ServicedOn {get;private set;}
    public Guid? SubmittedBy {get;private set;}
    public Guid? ReviewedBy {get;private set;}
    public DateTimeOffset? ReviewedAt {get;private set;}
    public string Inspection {get;private set;}="";
    public string LastReason {get;private set;}="";
    public Guid Revision {get;private set;}=Guid.NewGuid();
    public static void Require(string? value,int min,int max,string message){if((value?.Trim().Length??0)<min||(value?.Trim().Length??0)>max)throw new ArgumentException(message);}
    public void Assign(Guid owner,string reason,string actor){if(State!="InProgress"||owner==Guid.Empty)throw new ArgumentException("Assuma somente uma manutenção em execução.");Require(reason,20,1000,"Justifique a atribuição em 20 a 1000 caracteres.");OwnerUserId=owner;LastReason=reason.Trim();Change(actor);}
    public void Submit(string diagnosis,string provider,string work,string evidence,decimal cost,DateOnly servicedOn,Guid executor,string actor,DateOnly today)
    {
        if(State!="InProgress"||executor!=OwnerUserId)throw new ArgumentException("Somente o responsável pode enviar o serviço para conferência.");
        Require(diagnosis,20,4000,"Diagnóstico: 20 a 4000 caracteres.");Require(work,20,4000,"Serviço: 20 a 4000 caracteres.");Require(evidence,20,2000,"Evidência ou referência: 20 a 2000 caracteres.");Require(provider,1,180,"Informe assistência ou execução interna em até 180 caracteres.");
        if(cost<0||cost>9999999999999.99m||decimal.Round(cost,2)!=cost||servicedOn<StartedOn||servicedOn>today||ReviewedAt.HasValue&&servicedOn<DateOnly.FromDateTime(ReviewedAt.Value.UtcDateTime.AddHours(-3)))throw new ArgumentException("Custo ou data do serviço inválidos.");
        Diagnosis=diagnosis.Trim();Provider=provider.Trim();WorkPerformed=work.Trim();Evidence=evidence.Trim();Cost=cost;ServicedOn=servicedOn;SubmittedBy=executor;State="AwaitingInspection";Change(actor);
    }
    public void Inspect(bool approved,Guid reviewer,string inspection,string actor)
    {
        if(State!="AwaitingInspection"||reviewer==Guid.Empty||reviewer==OwnerUserId||reviewer==SubmittedBy)throw new ArgumentException("A conferência exige outro responsável e um serviço aguardando inspeção.");
        Require(inspection,20,4000,"Descreva testes, resultado e decisão em 20 a 4000 caracteres.");
        Inspection=inspection.Trim();ReviewedBy=reviewer;ReviewedAt=DateTimeOffset.UtcNow;State=approved?"Completed":"InProgress";Change(actor);
    }
    public void Cancel(string reason,string actor)
    {
        if(State!="InProgress"||WorkPerformed!="")throw new ArgumentException("Somente uma manutenção sem serviço registrado pode ser cancelada.");
        Require(reason,20,1000,"Justifique o cancelamento em 20 a 1000 caracteres.");LastReason=reason.Trim();State="Cancelled";Change(actor);
    }
    private void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
