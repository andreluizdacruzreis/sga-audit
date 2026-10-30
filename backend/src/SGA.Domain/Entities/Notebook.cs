using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class Notebook : AuditableEntity
{
    private Notebook() { }
    public Notebook(string assetTag, string serialNumber, string manufacturer, string model, string hostname, string notes, string actor)
    {
        AssetTag = assetTag; SerialNumber = serialNumber; Manufacturer = manufacturer; Model = model;
        Hostname = hostname; Notes = notes; CreatedBy = actor;
    }
    public string EquipmentType { get; private set; } = "Notebook";
    public string Location { get; private set; } = "";
    public void Classify(string type, string location, string actor) { if (!EquipmentKinds.All.Contains(type)) throw new ArgumentException("Tipo de equipamento inválido."); EquipmentType=type; Location=location; Change(actor); }
    public string Supplier { get; private set; } = "";
    public string PurchaseReference { get; private set; } = "";
    public DateOnly? PurchasedOn { get; private set; }
    public DateOnly? WarrantyUntil { get; private set; }
    public decimal? PurchaseCost { get; private set; }
    public void Acquire(string supplier,string reference,DateOnly? purchasedOn,DateOnly? warrantyUntil,decimal? cost,DateOnly today,string actor)
    {
        if(supplier.Length>180||reference.Length>300||purchasedOn>today||purchasedOn==default(DateOnly)||warrantyUntil==default(DateOnly)||warrantyUntil<purchasedOn||cost<0||cost>9999999999999.99m||cost.HasValue&&decimal.Round(cost.Value,2)!=cost.Value)
            throw new ArgumentException("Aquisição ou garantia inválida. Confira datas, custo e limites dos campos.");
        Supplier=supplier.Trim();PurchaseReference=reference.Trim();PurchasedOn=purchasedOn;WarrantyUntil=warrantyUntil;PurchaseCost=cost;Change(actor);
    }
    public Guid? ManagingDepartmentId { get; private set; }
    public Guid? AssetOwnerUserId { get; private set; }
    public string Criticality { get; private set; } = "Unclassified";
    public string InformationClassification { get; private set; } = "Unclassified";
    public static readonly string[] Criticalities = ["Unclassified", "Low", "Medium", "High", "Critical"];
    public static readonly string[] Classifications = ["Unclassified", "Public", "Internal", "Confidential", "Restricted"];
    public static readonly string[] States = ["Available", "Maintenance", "Retired", "Lost"];
    public static string Lifecycle(string status, bool custody, bool reservation, bool securityHold)
        => custody ? "InUse" : reservation ? "Reserved" : status != "Available" ? status : securityHold ? "PendingRelease" : "Available";
    public void Govern(Guid? departmentId, Guid? ownerId, string criticality, string classification, string actor)
    {
        if (departmentId == Guid.Empty || ownerId == Guid.Empty || !Criticalities.Contains(criticality) || !Classifications.Contains(classification))
            throw new ArgumentException("Dados de governança do ativo inválidos.");
        ManagingDepartmentId = departmentId; AssetOwnerUserId = ownerId;
        Criticality = criticality; InformationClassification = classification; Change(actor);
    }
    public string AssetTag { get; private set; } = "";
    public string SerialNumber { get; private set; } = "";
    public string Manufacturer { get; private set; } = "";
    public string Model { get; private set; } = "";
    public string Hostname { get; private set; } = "";
    public string Notes { get; private set; } = "";
    // Available, Maintenance, Retired, Lost. Custódia é calculada pelos vínculos.
    public string Status { get; private set; } = "Available";
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Update(string manufacturer, string model, string hostname, string notes, string status, string actor)
    {
        if (!States.Contains(status)) throw new ArgumentException("Situação do ativo inválida.");
        Manufacturer = manufacturer; Model = model; Hostname = hostname; Notes = notes; Status = status; Change(actor);
    }
    public void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}

public sealed class NotebookCustody : AuditableEntity
{
    private NotebookCustody() { }
    public NotebookCustody(Guid notebookId, Guid userId, string userName, string userEmail, DateOnly deliveredOn,
        DateOnly? expectedReturnOn, string deliveryCondition, string accessories, string notes, string actor)
    {
        NotebookId = notebookId; UserId = userId; UserName = userName; UserEmail = userEmail; DeliveredOn = deliveredOn;
        ExpectedReturnOn = expectedReturnOn; DeliveryCondition = deliveryCondition; Accessories = accessories;
        DeliveryNotes = notes; CreatedBy = actor;
    }
    public Guid? ReturnSourceTicketId { get; private set; }
    public void ReturnOrigin(Guid ticketId){if(ReturnedOn==null)throw new InvalidOperationException("Registre a devolução antes do vínculo de origem.");if(ReturnSourceTicketId==null)ReturnSourceTicketId=ticketId;}
    public Guid? SourceTicketId { get; private set; }
    public string EquipmentType { get; private set; } = "Notebook";
    public string EquipmentLocation { get; private set; } = "";
    public void Origin(string type,string location,Guid? ticketId) { EquipmentType=type; EquipmentLocation=location; SourceTicketId=ticketId; }
    public Guid NotebookId { get; private set; }
    public Guid UserId { get; private set; }
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public DateOnly DeliveredOn { get; private set; }
    public DateOnly? ExpectedReturnOn { get; private set; }
    public DateOnly? ReturnedOn { get; private set; }
    public string DeliveryCondition { get; private set; } = "";
    public string Accessories { get; private set; } = "";
    public string DeliveryNotes { get; private set; } = "";
    public string? ReturnCondition { get; private set; }
    public string? ReturnedAccessories { get; private set; }
    public string? ReturnNotes { get; private set; }
    public void Return(DateOnly date, string condition, string accessories, string notes, string actor)
    {
        if (ReturnedOn != null || date < DeliveredOn) throw new InvalidOperationException("Período de custódia inválido.");
        ReturnedOn = date; ReturnCondition = condition; ReturnedAccessories = accessories; ReturnNotes = notes; Touch(actor);
    }
}
