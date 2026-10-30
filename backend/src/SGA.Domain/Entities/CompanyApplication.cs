using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class CompanyApplication : AuditableEntity
{
    private CompanyApplication() { }
    public CompanyApplication(string actor){CreatedBy=actor;}
    public string Name {get;set;}="";
    public string NameKey {get;set;}="";
    public string Description {get;set;}="";
    public string Category {get;set;}="";
    public string Url {get;set;}="";
    public string Responsible {get;set;}="";
    public bool Featured {get;set;}
    public bool Active {get;set;}=true;
    public int DisplayOrder {get;set;}
    public Guid Revision {get;set;}=Guid.NewGuid();
    public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
}
