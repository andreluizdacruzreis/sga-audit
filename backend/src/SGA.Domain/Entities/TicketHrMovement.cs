using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class TicketHrMovement : AuditableEntity
{
    private TicketHrMovement() { }
    public TicketHrMovement(Guid ticketId, UserAccount employee, string action, DateOnly effectiveDate, DateOnly? leaveEndDate, string actor)
    {
        if (ticketId == Guid.Empty || effectiveDate == default || action is not ("Offboarding" or "Leave") || leaveEndDate.HasValue && (action != "Leave" || leaveEndDate < effectiveDate))
            throw new ArgumentException("Informe tipo e período válidos para o aviso de RH.");
        TicketId=ticketId; EmployeeId=employee.Id; EmployeeName=employee.FullName; EmployeeEmail=employee.CorporateEmail;
        Action=action; EffectiveDate=effectiveDate; LeaveEndDate=leaveEndDate; CreatedBy=actor;
    }
    public Guid TicketId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public string EmployeeName { get; private set; } = "";
    public string EmployeeEmail { get; private set; } = "";
    public string Action { get; private set; } = "";
    public DateOnly EffectiveDate { get; private set; }
    public DateOnly? LeaveEndDate { get; private set; }
    public string State { get; private set; } = "Pending";
    public DateTimeOffset? AppliedAt { get; private set; }
    public string? AppliedBy { get; private set; }
    public int AffectedAccessCount { get; private set; }
    public int CancelledRequestCount { get; private set; }
    public string? CancellationReason { get; private set; }
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void ValidateDate(DateOnly today)
    {
        if (today < EffectiveDate) throw new ArgumentException("A alteração só pode ocorrer a partir da data efetiva definida pelo RH.");
        if (Action == "Leave" && LeaveEndDate.HasValue && today > LeaveEndDate.Value) throw new ArgumentException("O período informado já terminou. Cancele/corrija o aviso antes de executar.");
    }
    public void Applied(DateTimeOffset now, int accesses, int requests, string actor)
    {
        if (State=="Cancelled") throw new ArgumentException("Aviso cancelado.");
        State="Applied"; AppliedAt=now; AppliedBy=actor; AffectedAccessCount=accesses; CancelledRequestCount=requests; Revision=Guid.NewGuid();Touch(actor);
    }
    public void Cancel(string reason,string actor)
    {
        if(State!="Pending"||string.IsNullOrWhiteSpace(reason)||reason.Length>1000)throw new ArgumentException("Somente aviso pendente pode ser cancelado, com justificativa.");
        State="Cancelled";CancellationReason=reason.Trim();Revision=Guid.NewGuid();Touch(actor);
    }
}
