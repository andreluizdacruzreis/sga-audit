using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;

public static class NotebookEndpoints
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
    private static bool Manage(HttpContext h) => ModuleAccessEndpoints.Has(h,"Notebooks");
    private static bool ReadAll(HttpContext h) => Manage(h);
    private static Guid Account(HttpContext h) => Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static bool Text(string? s, int max, bool required = false) => (s?.Trim().Length ?? 0) <= max && (!required || !string.IsNullOrWhiteSpace(s));
    private static string Clean(string? s) => s?.Trim() ?? "";
    private static IResult Error(string message) => Results.BadRequest(new { message });
    private static IResult Conflict(string message) => Results.Conflict(new { message });
    private static void Audit(SgaDbContext db, HttpContext h, string action, Guid id, object? before, object after, string reason)
        => db.AuditEvents.Add(new AuditEvent(Actor(h), action, "Notebook", id.ToString(),
            before == null ? null : JsonSerializer.Serialize(before), JsonSerializer.Serialize(after), description: reason,
            ipAddress: h.Connection.RemoteIpAddress?.ToString(), correlationId: h.TraceIdentifier));
    public static void MapNotebooks(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/notebooks").RequireAuthorization();
        g.MapGet("/inventory-options", InventoryOptions).RequireAuthorization("NotebookModule");
        g.MapGet("/{id:guid}/changes", Changes).RequireAuthorization("NotebookModule");
        g.AddEndpointFilter(async (context, next) => { context.HttpContext.Response.Headers.CacheControl = "no-store"; return await next(context); });
        g.MapGet("/", List); g.MapGet("/history", History);
        g.MapPost("/", Create).RequireAuthorization("NotebookModule");
        g.MapPut("/{id:guid}", Update).RequireAuthorization("NotebookModule");
        g.MapPost("/{id:guid}/movement", Move).RequireAuthorization("NotebookModule");
    }
    private static async Task<IResult> List(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var all = ReadAll(h); var me = Account(h);
        var q = db.Notebooks.AsNoTracking();
        if (!all) q = q.Where(n => db.NotebookCustodies.Any(c => c.NotebookId == n.Id && c.UserId == me));
        var items = await (from n in q orderby n.AssetTag select new {
            n.Id, n.EquipmentType,n.Location,
            supplier=all?n.Supplier:null,purchaseReference=all?n.PurchaseReference:null,purchasedOn=all?n.PurchasedOn:null,warrantyUntil=all?n.WarrantyUntil:null,purchaseCost=all?n.PurchaseCost:null,
            maintenanceOpen=all&&AssetMaintenanceEndpoints.Open(db).Any(m=>m.NotebookId==n.Id),
            managingDepartmentId = all ? n.ManagingDepartmentId : null, assetOwnerUserId = all ? n.AssetOwnerUserId : null,
            managingDepartment = all ? db.Departments.Where(d=>d.Id==n.ManagingDepartmentId).Select(d=>d.Name).FirstOrDefault() : null,
            assetOwnerActive = all && db.UserAccounts.Any(u=>u.Id==n.AssetOwnerUserId && u.Status==UserStatus.Active),
            assetOwner = all ? db.UserAccounts.Where(u=>u.Id==n.AssetOwnerUserId).Select(u=>u.FullName).FirstOrDefault() : null,
            criticality = all ? n.Criticality : null, informationClassification = all ? n.InformationClassification : null,
 n.AssetTag, n.SerialNumber, n.Manufacturer, n.Model, n.Hostname, n.Status, n.Revision,
            reservation=all ? db.TicketEquipmentAllocations.Where(a=>a.NotebookId==n.Id&&a.State=="Reserved").Select(a=>new{a.TicketId,code=db.ServiceTickets.Where(t=>t.Id==a.TicketId).Select(t=>t.Code).FirstOrDefault()}).FirstOrDefault():null,
            notes = all ? n.Notes : "",
            current = db.NotebookCustodies.Where(c => c.NotebookId == n.Id && c.ReturnedOn == null && (all || c.UserId == me))
                .Select(c => new { c.Id, c.UserId, c.UserName, c.DeliveredOn, c.ExpectedReturnOn,
                    userActive = db.UserAccounts.Any(u => u.Id == c.UserId && u.Status == UserStatus.Active) }).FirstOrDefault()
        }).ToListAsync(ct);
        var holds = all ? await db.OffboardingEquipment.AsNoTracking().Where(e=>e.ReleasedAt==null &&
            db.NotebookCustodies.Any(c=>c.Id==e.CustodyId && c.ReturnedOn!=null && c.ReturnSourceTicketId!=null &&
                db.OffboardingChecklists.Any(p=>p.Id==e.ChecklistId && (p.State!="Cancelled" || p.TicketId==c.ReturnSourceTicketId))))
            .Select(e=>e.NotebookId).Distinct().ToListAsync(ct) : new List<Guid>();
        return Results.Ok(new { holds, items, canManage = Manage(h), canEdit = Manage(h), readAll = all, today = Today });
    }
    private static async Task<IResult> History(Guid? notebookId, Guid? userId, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var q = db.NotebookCustodies.AsNoTracking();
        if (!ReadAll(h)) { if (userId != null && userId != Account(h)) return Results.Forbid(); q = q.Where(c => c.UserId == Account(h)); }
        if (notebookId != null) q = q.Where(c => c.NotebookId == notebookId);
        if (userId != null) q = q.Where(c => c.UserId == userId);
        var rows = await (from c in q join n in db.Notebooks on c.NotebookId equals n.Id
            orderby c.DeliveredOn descending, c.CreatedAt descending, c.Id
            select new { c.Id, returnReference=db.OffboardingChecklists.Where(x=>x.TicketId==c.ReturnSourceTicketId).Select(x=>x.Reference).FirstOrDefault(), c.EquipmentType,c.EquipmentLocation,c.SourceTicketId,sourceTicketCode=db.ServiceTickets.Where(t=>t.Id==c.SourceTicketId).Select(t=>t.Code).FirstOrDefault(), c.NotebookId, n.AssetTag, n.SerialNumber, n.Model, c.UserId, c.UserName, c.UserEmail,
                c.DeliveredOn, c.ExpectedReturnOn, c.ReturnedOn, c.DeliveryCondition, c.Accessories, c.DeliveryNotes,
                c.ReturnCondition, c.ReturnedAccessories, c.ReturnNotes, c.CreatedBy, c.CreatedAt, c.UpdatedBy, c.UpdatedAt }).ToListAsync(ct);
        return Results.Ok(new { items = rows });
    }
    private static void ApplyAcquisition(Notebook n,AssetAcquisitionInput i,string actor)=>n.Acquire(Clean(i.Supplier),Clean(i.Reference),i.PurchasedOn,i.WarrantyUntil,i.Cost,Today,actor);
    private static void ApplyGovernance(Notebook n, AssetGovernanceInput? i, string actor)
    { if (i != null) n.Govern(i.DepartmentId,i.OwnerUserId,i.Criticality,i.Classification,actor); }
    private static async Task<bool> GovernanceValid(AssetGovernanceInput? i,SgaDbContext db,CancellationToken ct)
    {
        if (i == null) return true;
        return Notebook.Criticalities.Contains(i.Criticality) && Notebook.Classifications.Contains(i.Classification)
            && (i.DepartmentId == null || await db.Departments.AnyAsync(d=>d.Id==i.DepartmentId,ct))
            && (i.OwnerUserId == null || await db.UserAccounts.AnyAsync(u=>u.Id==i.OwnerUserId && u.Status==UserStatus.Active,ct));
    }
    private static async Task<IResult> InventoryOptions(SgaDbContext db, CancellationToken ct)
        => Results.Ok(new { departments = await db.Departments.AsNoTracking().OrderBy(d=>d.Name).Select(d=>new {d.Id,d.Name}).ToListAsync(ct),
            owners = await db.UserAccounts.AsNoTracking().Where(u=>u.Status==UserStatus.Active).OrderBy(u=>u.FullName).Select(u=>new {u.Id,u.FullName}).ToListAsync(ct) });
    private static async Task<IResult> Changes(Guid id, int? page,SgaDbContext db,CancellationToken ct)
    {
        if (!await db.Notebooks.AnyAsync(n=>n.Id==id,ct)) return Results.NotFound();
        var number=Math.Max(1,Math.Min(page??1,100000));
        var q=db.AuditEvents.AsNoTracking().Where(a=>a.EntityType=="Notebook" && a.EntityId==id.ToString());
        var total=await q.CountAsync(ct);
        var items=await q.OrderByDescending(a=>a.CreatedAt).ThenByDescending(a=>a.Id).Skip((number-1)*20).Take(20)
            .Select(a=>new {a.Action,a.Actor,a.CreatedAt,a.Description}).ToListAsync(ct);
        return Results.Ok(new {items,total,page=number});
    }
    private static bool Valid(NotebookInput i) => Text(i.Manufacturer,120,true) && Text(i.Model,160,true) && Text(i.Hostname,160) && Text(i.Notes,2000) && Text(i.Location,180) && (i.EquipmentType==null||EquipmentKinds.All.Contains(i.EquipmentType));
    private static async Task<IResult> Create(NotebookInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!await GovernanceValid(i.Inventory,db,ct)) return Error("Verifique departamento, responsável ativo, criticidade e classificação.");
        if (!Valid(i) || !Text(i.AssetTag,80,true) || !Text(i.SerialNumber,120,true))
            return Error("Informe patrimônio, série, fabricante e modelo. Verifique os limites dos campos.");
        var tag = Clean(i.AssetTag).ToUpperInvariant(); var serial = Clean(i.SerialNumber).ToUpperInvariant();
        if (await db.Notebooks.AnyAsync(n => n.AssetTag == tag || n.SerialNumber == serial,ct)) return Conflict("Patrimônio ou número de série já cadastrado.");
        var n = new Notebook(tag,serial,Clean(i.Manufacturer),Clean(i.Model),Clean(i.Hostname),Clean(i.Notes),Actor(h));
        if(i.Acquisition!=null){try{ApplyAcquisition(n,i.Acquisition,Actor(h));}catch(ArgumentException e){return Error(e.Message);}}
        n.Classify(i.EquipmentType??"Notebook",Clean(i.Location),Actor(h));
        ApplyGovernance(n,i.Inventory,Actor(h));
        db.Notebooks.Add(n); Audit(db,h,"CREATE_NOTEBOOK",n.Id,null,n,"Cadastro do notebook");
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: "23505" }) { return Conflict("Patrimônio ou série já cadastrado. Atualize a lista."); }
        return Results.Created($"/api/v1/notebooks/{n.Id}",new { n.Id });
    }
    private static async Task<IResult> Update(Guid id, NotebookInput i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!await GovernanceValid(i.Inventory,db,ct)) return Error("Verifique departamento, responsável ativo, criticidade e classificação.");
        if (!Valid(i) || !Text(i.Reason,1000,true) || !new[] {"Available","Maintenance","Retired","Lost"}.Contains(i.Status)) return Error("Preencha os campos e a justificativa da alteração.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await EquipmentRecoveryEndpoints.LockProtectionUsers(db,id,ct);
        var n = await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\" = {id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (n == null) return Results.NotFound();
        if (n.Revision != i.Revision) return Conflict("O equipamento foi alterado. Atualize a lista.");
        var open = await db.NotebookCustodies.AnyAsync(c => c.NotebookId == id && c.ReturnedOn == null,ct);
        if (open && i.Status != n.Status) return Conflict("Registre a devolução antes de alterar a situação do equipamento.");
        var reserved=await db.TicketEquipmentAllocations.AnyAsync(a=>a.NotebookId==id&&a.State=="Reserved",ct);
        if(reserved&&(i.Status!=n.Status||(i.EquipmentType??n.EquipmentType)!=n.EquipmentType))return Conflict("Cancele ou conclua a reserva no chamado antes de alterar tipo ou situação.");
        if((i.EquipmentType??n.EquipmentType)!=n.EquipmentType&&await db.NotebookCustodies.AnyAsync(c=>c.NotebookId==id,ct))return Conflict("O tipo não pode mudar após a primeira custódia.");
        if(i.Status=="Available")await EquipmentRecoveryEndpoints.LockPolicies(db,id,ct);
        if(i.Status=="Available"&&await EquipmentRecoveryEndpoints.HoldForRelease(db,id,ct))return Conflict("Conclua a conferência patrimonial, documental e das informações antes de disponibilizar o equipamento.");
        if(i.Status!="Maintenance"&&await AssetMaintenanceEndpoints.Open(db).AnyAsync(m=>m.NotebookId==id,ct))return Conflict("Conclua a conferência da manutenção antes de alterar a situação do ativo.");
        var before = JsonSerializer.SerializeToElement(n);
        if(i.Acquisition!=null){try{ApplyAcquisition(n,i.Acquisition,Actor(h));}catch(ArgumentException e){return Error(e.Message);}}
        n.Classify(i.EquipmentType??n.EquipmentType,Clean(i.Location),Actor(h));
        ApplyGovernance(n,i.Inventory,Actor(h));
        n.Update(Clean(i.Manufacturer),Clean(i.Model),Clean(i.Hostname),Clean(i.Notes),i.Status!,Actor(h));
        if(i.Status=="Available")await EquipmentRecoveryEndpoints.MarkReleased(db,id,Account(h),Actor(h),ct);
        Audit(db,h,"UPDATE_NOTEBOOK",id,before,n,Clean(i.Reason));
        try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateConcurrencyException){return Conflict("Conferência ou equipamento alterado. Atualize a tela.");}return Results.Ok(new {message="Equipamento atualizado."});
    }
    private static async Task<IResult> Move(Guid id, NotebookMovement i, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!new[] {"deliver","return","transfer"}.Contains(i.Action) || i.Date > Today || i.Date == default
            || !Text(i.Condition,1000,true) || !Text(i.Accessories,1000) || !Text(i.Notes,2000)
            || !Text(i.Reason,1000,true)) return Error("Informe data até hoje, condição e justificativa da movimentação.");
        if (i.ExpectedReturnOn < i.Date) return Error("A previsão de devolução não pode ser anterior à entrega.");
        if (i.Action == "transfer" && (!Text(i.ReturnCondition,1000,true) || !Text(i.ReturnAccessories,1000))) return Error("Informe a condição na devolução da custódia anterior.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try {
        UserAccount? user = null;
        // Mesma ordem do desligamento: bloqueio do usuário antes do equipamento.
        if (i.Action != "return") {
            user = await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {i.UserId} FOR UPDATE").SingleOrDefaultAsync(ct);
            if (user == null || user.Status != UserStatus.Active) return Error("Selecione um usuário ativo para receber o equipamento.");
        }
        var n = await db.Notebooks.FromSqlInterpolated($"SELECT * FROM sga.notebooks WHERE \"Id\" = {id} FOR UPDATE").SingleOrDefaultAsync(ct);
        if (n == null) return Results.NotFound();
        if (n.Revision != i.Revision) return Conflict("O equipamento foi movimentado ou alterado. Atualize a lista.");
        if(i.Action!="return"&&await AssetMaintenanceEndpoints.Open(db).AnyAsync(m=>m.NotebookId==id,ct))return Conflict("Ativo em manutenção; aguarde a conferência aprovada.");
        if(i.Action!="return"&&await db.TicketEquipmentAllocations.AnyAsync(a=>a.NotebookId==id&&a.State=="Reserved",ct))return Conflict("Equipamento reservado. Confirme a entrega pelo chamado de admissão ou cancele a reserva com justificativa.");
        var current = await db.NotebookCustodies.SingleOrDefaultAsync(c => c.NotebookId == id && c.ReturnedOn == null,ct);
        if(i.Action!="return"&&await EquipmentRecoveryEndpoints.HoldForRelease(db,id,ct))return Conflict("O equipamento possui conferências de segurança ou documentação pendentes.");
        if (i.Action == "deliver" && (current != null || n.Status != "Available")) return Conflict("A entrega exige um equipamento disponível e sem custódia aberta.");
        if (i.Action != "deliver" && (current == null || current.Id != i.CustodyId)) return Conflict("A custódia foi encerrada ou alterada. Atualize a lista.");
        if (i.Action == "transfer" && current!.UserId == i.UserId) return Error("Selecione um responsável diferente para a transferência.");
        var latestReturn = await db.NotebookCustodies.Where(c => c.NotebookId == id && c.ReturnedOn != null).MaxAsync(c => c.ReturnedOn,ct);
        if ((current != null && i.Date < current.DeliveredOn) || (latestReturn != null && i.Date < latestReturn)) return Error("A data não pode sobrepor um período de custódia anterior.");
        if(current!=null&&await EquipmentRecoveryEndpoints.ProtectedCustody(db,current.Id,ct)&&(i.Action=="transfer"||Account(h)==current.UserId))return Conflict("Registre a devolução com conferência por outro responsável, conclua as etapas patrimoniais e só depois faça uma nova entrega.");
        var before = current == null ? (object?)null : JsonSerializer.SerializeToElement(current);
        if (current != null) {
            current.Return(i.Date,Clean(i.Action == "transfer" ? i.ReturnCondition : i.Condition),
                Clean(i.Action == "transfer" ? i.ReturnAccessories : i.Accessories),Clean(i.Notes),Actor(h));
            await EquipmentRecoveryEndpoints.OnCustodyReturn(db,current,n,Actor(h),ct);
            // Fecha antes de inserir a nova entrega para respeitar o índice único parcial.
            await db.SaveChangesAsync(ct);
        }
        NotebookCustody? next = null;
        if (i.Action != "return") {
            var recipient = user ?? throw new InvalidOperationException("Responsável obrigatório.");
            next = new NotebookCustody(id,recipient.Id,recipient.FullName,recipient.CorporateEmail,i.Date,i.ExpectedReturnOn,
                Clean(i.Condition),Clean(i.Accessories),Clean(i.Notes),Actor(h)); next.Origin(n.EquipmentType,n.Location,null); db.NotebookCustodies.Add(next);
        }
        n.Change(Actor(h));
        Audit(db,h,i.Action == "deliver" ? "DELIVER_NOTEBOOK" : i.Action == "return" ? "RETURN_NOTEBOOK" : "TRANSFER_NOTEBOOK",
            id,before,new {assetTag=n.AssetTag,closedCustody=current,newCustody=next},Clean(i.Reason));
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return Results.Ok(new {message="Movimentação registrada no histórico."});
        }catch(DbUpdateConcurrencyException){return Conflict("O equipamento ou a conferência foi alterado. Atualize a tela; nenhuma movimentação parcial foi confirmada.");}
    }
}
public sealed record NotebookInput(string? AssetTag, string? SerialNumber, string? Manufacturer, string? Model, string? Hostname,
    string? Notes, string? Status, Guid Revision, string? Reason,string? EquipmentType=null,string? Location=null, AssetGovernanceInput? Inventory=null,AssetAcquisitionInput? Acquisition=null);
public sealed record AssetAcquisitionInput(string? Supplier,string? Reference,DateOnly? PurchasedOn,DateOnly? WarrantyUntil,decimal? Cost);
public sealed record AssetGovernanceInput(Guid? DepartmentId, Guid? OwnerUserId, string Criticality, string Classification);
public sealed record NotebookMovement(string? Action, Guid Revision, Guid? CustodyId, Guid UserId, DateOnly Date,
    DateOnly? ExpectedReturnOn, string? Condition, string? Accessories, string? Notes, string? Reason,
    string? ReturnCondition, string? ReturnAccessories);
