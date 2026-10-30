using SGA.Domain.Common;
using System.Text;
namespace SGA.Domain.Entities;
public sealed class TicketCategory : AuditableEntity
{
    private TicketCategory() { }
    public TicketCategory(string actor){CreatedBy=actor;}
    public string Name{get;set;}="";
    public string NameKey{get;set;}="";
    public string Description{get;set;}="";
    public Guid? DepartmentId{get;set;}
    public bool Active{get;set;}=true;
    public int DisplayOrder{get;set;}
    public string HrAction { get; set; } = "None";
    public bool AccessOnboarding { get; set; }
    public bool CreatesIncident{get;set;}
    public string IncidentCategory{get;set;}="Other";
    public string IncidentSeverity{get;set;}="Medium";
    public Guid? IncidentOwnerUserId{get;set;}
    public Guid Revision{get;set;}=Guid.NewGuid();
    public static string Key(string name)=>name.Trim().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
    public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
