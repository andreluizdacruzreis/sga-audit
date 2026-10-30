using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public static class EquipmentKinds {
 public static readonly string[] All = ["Notebook","Desktop","Phone","Monitor","Tablet","Peripheral","Other"];
}
public sealed class TicketEquipmentAllocation : AuditableEntity {
 private TicketEquipmentAllocation() { }
 public TicketEquipmentAllocation(Guid ticketId,Notebook equipment,UserAccount employee,string actor) {
  TicketId=ticketId;NotebookId=equipment.Id;EmployeeId=employee.Id;EmployeeName=employee.FullName;EmployeeEmail=employee.CorporateEmail;
  AssetTag=equipment.AssetTag;SerialNumber=equipment.SerialNumber;EquipmentType=equipment.EquipmentType;Model=equipment.Manufacturer+" · "+equipment.Model;CreatedBy=actor;
 }
 public Guid TicketId {get;private set;}
 public Guid NotebookId {get;private set;}
 public Guid EmployeeId {get;private set;}
 public string EmployeeName {get;private set;}="";
 public string EmployeeEmail {get;private set;}="";
 public string AssetTag {get;private set;}="";
 public string SerialNumber {get;private set;}="";
 public string EquipmentType {get;private set;}="Notebook";
 public string Model {get;private set;}="";
 public string State {get;private set;}="Reserved";
 public Guid Revision {get;private set;}=Guid.NewGuid();
 public Guid? CustodyId {get;private set;}
 public DateTimeOffset? DeliveredAt {get;private set;}
 public string? DecisionReason {get;private set;}
 public void Deliver(Guid custodyId,string reason,string actor) {
  if(State!="Reserved")throw new ArgumentException("A reserva não está mais pendente.");
  State="Delivered";CustodyId=custodyId;DeliveredAt=DateTimeOffset.UtcNow;DecisionReason=reason;Revision=Guid.NewGuid();Touch(actor);
 }
 public void Cancel(string reason,string actor) {
  if(State!="Reserved")throw new ArgumentException("Somente reservas pendentes podem ser canceladas. Equipamentos entregues exigem devolução formal.");
  if(string.IsNullOrWhiteSpace(reason)||reason.Length>1000)throw new ArgumentException("Justifique o cancelamento em até 1000 caracteres.");
  State="Cancelled";DecisionReason=reason;Revision=Guid.NewGuid();Touch(actor);
 }
}
