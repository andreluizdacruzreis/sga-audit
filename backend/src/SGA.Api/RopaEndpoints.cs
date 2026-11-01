using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;

namespace SGA.Api;

public sealed record RopaDataCategoryInput(string Name, bool Sensitive);
public sealed record RopaDraftInput(
    string? Name, string? BusinessProcess, string? Purpose, string? AgentRole,
    Guid? DepartmentId, Guid? ReviewerUserId, Guid? CompanyApplicationId,
    string? ControllerName, string? NecessityJustification,
    string? LegalBasis, string? LegalBasisJustification,
    RopaDataCategoryInput[]? DataCategories, string[]? SubjectCategories,
    string[]? SecurityMeasures, string? SharingDescription,
    bool InternationalTransfer, string? TransferCountry, string? TransferMechanism,
    bool IncludesMinors, string? MinorsSafeguards,
    string? RetentionRule, string? DisposalMethod, string? NonDigitalJustification);
public sealed record RopaDecisionInput(string? Decision, string? Reason);
public sealed record RopaReasonInput(string? Reason);

/// <summary>
/// ROPA MVP: separação de funções, escopo do usuário, controle de concorrência e histórico imutável.
/// Sem cadastro de titulares ou valores reais de dados pessoais.
/// </summary>
public static class RopaEndpoints
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly HashSet<string> AgentRoles = ["CONTROLLER", "PROCESSOR", "JOINT_CONTROLLER"];
    private static readonly HashSet<string> LegalBases = [
        "ART7_I", "ART7_II", "ART7_III", "ART7_IV", "ART7_V", "ART7_VI", "ART7_VII", "ART7_VIII", "ART7_IX", "ART7_X",
        "ART11_I", "ART11_II_A", "ART11_II_B", "ART11_II_C", "ART11_II_D", "ART11_II_E", "ART11_II_F", "ART11_II_G"
    ];

    public static void MapRopa(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1/privacy/ropa").RequireAuthorization("PrivacyModule");
        g.AddEndpointFilter(async (c, next) => { c.HttpContext.Response.Headers.CacheControl = "no-store"; return await next(c); });
        g.MapGet("", List);
        g.MapGet("/lookups", Lookups);
        g.MapGet("/dashboard", RopaDashboardEndpoints.Get);
        g.MapGet("/{id:guid}", Get);
        g.MapGet("/{id:guid}/history", History);
        g.MapGet("/{id:guid}/history/{historyId:guid}", HistoryDetail);
        g.MapPost("", Create);
        g.MapPut("/{id:guid}", Update);
        g.MapPost("/{id:guid}/submit", Submit);
        g.MapPost("/{id:guid}/review", Review);
        g.MapPost("/{id:guid}/retire", Retire);
        g.MapGet("/export.csv", ExportCsv);
    }

    private static bool IsAdmin(HttpContext h) => h.User.IsInRole("SGA.Admin");
    private static Guid ActorId(HttpContext h) => Guid.TryParse(h.User.FindFirstValue("user_account_id"), out var id) ? id : Guid.Empty;
    private static string Actor(HttpContext h) => h.User.Identity?.Name ?? "unknown";
    private static bool CanRead(RopaActivity item, HttpContext h) => IsAdmin(h) || item.OwnerUserId == ActorId(h) || item.ReviewerUserId == ActorId(h);
    private static bool CanEdit(RopaActivity item, HttpContext h) => IsAdmin(h) || item.OwnerUserId == ActorId(h);
    private static string Text(string? text) => text?.Trim() ?? "";
    private static bool Fits(string? text, int max) => text == null || text.Length <= max;

    private static object Summary(RopaActivity x) => new {
        x.Id, x.Code, x.Name, x.BusinessProcess, x.AgentRole, x.Status,
        x.OwnerUserId, x.DepartmentId, x.CompanyApplicationId,
        x.ApprovedVersion, x.NextReviewDueAt, x.Revision, x.UpdatedAt
    };

    private static object Detail(RopaActivity x) => new {
        x.Id, x.Code, x.Name, x.BusinessProcess, x.Purpose, x.AgentRole,
        x.OwnerUserId, x.DepartmentId, x.ReviewerUserId, x.CompanyApplicationId,
        x.ControllerName, x.NecessityJustification, x.LegalBasis, x.LegalBasisJustification,
        dataCategories = JsonSerializer.Deserialize<RopaDataCategoryInput[]>(x.DataCategoriesJson, JsonOptions) ?? [],
        subjectCategories = JsonSerializer.Deserialize<string[]>(x.SubjectCategoriesJson, JsonOptions) ?? [],
        securityMeasures = JsonSerializer.Deserialize<string[]>(x.SecurityMeasuresJson, JsonOptions) ?? [],
        x.SharingDescription, x.InternationalTransfer, x.TransferCountry, x.TransferMechanism,
        x.IncludesMinors, x.MinorsSafeguards, x.RetentionRule, x.DisposalMethod,
        x.NonDigitalJustification, x.Status, x.ApprovedVersion, x.Revision,
        x.CreatedAt, x.CreatedBy, x.UpdatedAt, x.UpdatedBy, x.ApprovedAt, x.ApprovedBy, x.NextReviewDueAt
    };

    private static async Task<IResult> List(string? status, string? q, Guid? departmentId, int? page, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var accountId = ActorId(h);
        if (accountId == Guid.Empty) return Results.Unauthorized();
        var p = page ?? 1;
        if (p < 1 || p > 1000000 || (q?.Length ?? 0) > 120) return Results.BadRequest(new {message="Filtro inválido."});
        if (!string.IsNullOrEmpty(status) && !new[] {"DRAFT", "IN_REVIEW", "APPROVED", "RETIRED"}.Contains(status))
            return Results.BadRequest(new {message="Status inválido."});
        var query = db.RopaActivities.AsNoTracking().AsQueryable();
        if (!IsAdmin(h)) query = query.Where(x => x.OwnerUserId == accountId || x.ReviewerUserId == accountId);
        if (!string.IsNullOrEmpty(status)) query = query.Where(x => x.Status == status);
        if (departmentId.HasValue) query = query.Where(x => x.DepartmentId == departmentId);
        if (!string.IsNullOrWhiteSpace(q)) {
            var term = Text(q);
            query = query.Where(x => EF.Functions.ILike(x.Code, "%" + term + "%") || EF.Functions.ILike(x.Name, "%" + term + "%"));
        }
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((p - 1) * 50).Take(50).ToListAsync(ct);
        return Results.Ok(new {items=items.Select(Summary), total, page=p, pageSize=50});
    }

    private static async Task<IResult> Lookups(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var accountId = ActorId(h);
        var departments = await db.Departments.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name }).ToListAsync(ct);
        var applications = await db.CompanyApplications.AsNoTracking().Where(x => x.Active)
            .OrderBy(x => x.Name).Select(x => new { x.Id, x.Name }).ToListAsync(ct);
        var currentDepartmentId = await db.UserAccounts.AsNoTracking().Where(x => x.Id == accountId)
            .Select(x => (Guid?)x.DepartmentId).FirstOrDefaultAsync(ct);
        return Results.Ok(new { departments, applications, currentUserId=accountId, currentDepartmentId, isAdmin=IsAdmin(h) });
    }

    private static async Task<IResult> Get(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var row = await db.RopaActivities.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        if (row == null || !CanRead(row,h)) return Results.NotFound();
        SetEtag(h,row);
        return Results.Ok(Detail(row));
    }

    private static async Task<IResult> History(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var row = await db.RopaActivities.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id,ct);
        if (row == null || !CanRead(row,h)) return Results.NotFound();
        var entries = await db.RopaHistories.AsNoTracking().Where(x => x.ActivityId == id)
            .OrderByDescending(x => x.CreatedAt).Select(x => new {x.Id,x.Action,x.ApprovedVersion,x.Actor,x.Reason,x.CreatedAt,x.SnapshotSha256}).ToListAsync(ct);
        return Results.Ok(new {items=entries});
    }

    private static async Task<IResult> HistoryDetail(Guid id, Guid historyId, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var row=await db.RopaActivities.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id,ct);
        if(row==null || !CanRead(row,h)) return Results.NotFound();
        var history=await db.RopaHistories.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==historyId && x.ActivityId==id,ct);
        if(history==null) return Results.NotFound();
        // Acesso individual ao snapshot fica auditado, sem gravar o conteúdo na trilha geral.
        Record(db,h,row,"VIEW_HISTORY","Consulta histórica.");
        await db.SaveChangesAsync(ct);
        return Results.Content(history.SnapshotJson,"application/json",Encoding.UTF8);
    }

    private static async Task<IResult> Create(RopaDraftInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (ActorId(h) == Guid.Empty) return Results.Unauthorized();
        var error = ValidateInput(input);
        if (error != null) return Results.BadRequest(new {message=error});
        var user = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == ActorId(h),ct);
        if (user == null) return Results.Unauthorized();
        var owner = ActorId(h);
        var department = IsAdmin(h) ? input.DepartmentId ?? user.DepartmentId : user.DepartmentId;
        if (!await ReferencesValid(department,input.CompanyApplicationId,input.ReviewerUserId,db,ct)) return Results.BadRequest(new{message="Departamento, aplicação ou revisor não encontrado."});
        var nextNumber = await db.Database.SqlQueryRaw<long>("SELECT nextval('sga.ropa_code_sequence') AS \"Value\"").SingleAsync(ct);
        var row = new RopaActivity(Actor(h)) {Code=$"ROP-{nextNumber:000000}", OwnerUserId=owner, DepartmentId=department};
        Apply(row,input,IsAdmin(h));
        db.RopaActivities.Add(row);
        Record(db,h,row,"CREATE","Rascunho cadastrado.");
        await db.SaveChangesAsync(ct);
        SetEtag(h,row);
        return Results.Created($"/api/v1/privacy/ropa/{row.Id}",Detail(row));
    }

    private static async Task<IResult> Update(Guid id, RopaDraftInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        var error = ValidateInput(input);
        if (error != null) return Results.BadRequest(new{message=error});
        if (!TryEtag(h,out var revision)) return Results.Json(new{message="Informe If-Match com a revisão atual."},statusCode:428);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var row = await Lock(db,id,ct);
        if (row == null || !CanRead(row,h)) return Results.NotFound();
        if (!CanEdit(row,h)) return Results.Forbid();
        if (row.Status == "RETIRED") return Results.Conflict(new{message="Registro desativado."});
        if (row.Revision != revision) return Results.Conflict(new{message="Registro alterado por outro usuário. Atualize a tela."});
        if (row.Status == "IN_REVIEW") return Results.Conflict(new{message="Registro em revisão. Solicite devolução antes de editar."});
        var department = IsAdmin(h) ? input.DepartmentId ?? row.DepartmentId : row.DepartmentId;
        if (!await ReferencesValid(department,input.CompanyApplicationId,input.ReviewerUserId,db,ct)) return Results.BadRequest(new{message="Referência inválida."});
        Apply(row,input,IsAdmin(h));
        row.Status="DRAFT"; // A versão aprovada permanece imutável na tabela de histórico.
        row.ApprovedAt=null;row.ApprovedBy=null;row.NextReviewDueAt=null;
        row.Change(Actor(h));
        Record(db,h,row,"UPDATE","Rascunho atualizado; aprovações anteriores preservadas no histórico.");
        try { await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Results.Conflict(new{message="Conflito de edição."}); }
        SetEtag(h,row);
        return Results.Ok(Detail(row));
    }

    private static async Task<IResult> Submit(Guid id, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if (!TryEtag(h,out var revision)) return Results.Json(new{message="Informe If-Match."},statusCode:428);
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var row=await Lock(db,id,ct);
        if(row==null || !CanRead(row,h)) return Results.NotFound();
        if(!CanEdit(row,h)) return Results.Forbid();
        if(row.Revision!=revision) return Results.Conflict(new{message="Revisão desatualizada."});
        if(row.Status!="DRAFT") return Results.Conflict(new{message="Somente rascunhos podem ser enviados."});
        var problems = ApprovalChecks(row);
        if(problems.Count>0) return Results.UnprocessableEntity(new{message="Existem pendências para revisão.", issues=problems});
        row.Status="IN_REVIEW";row.Change(Actor(h));
        Record(db,h,row,"SUBMIT","Submetido para revisão de privacidade.");
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);SetEtag(h,row);
        return Results.Ok(Detail(row));
    }

    private static async Task<IResult> Review(Guid id, RopaDecisionInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        // Fase 1: aprovação reservada a SGA.Admin; não equivale a parecer jurídico automático.
        if(!IsAdmin(h)) return Results.Forbid();
        if(!TryEtag(h,out var revision)) return Results.Json(new{message="Informe If-Match."},statusCode:428);
        var decision=Text(input.Decision).ToUpperInvariant();
        if(!new[]{"APPROVED","RETURNED"}.Contains(decision) || Text(input.Reason).Length is < 5 or > 1000)
            return Results.BadRequest(new{message="Informe decisão e justificativa entre 5 e 1000 caracteres."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var row=await Lock(db,id,ct);
        if(row==null) return Results.NotFound();
        if(row.Revision!=revision || row.Status!="IN_REVIEW") return Results.Conflict(new{message="Revisão desatualizada ou etapa já encerrada."});
        if(row.OwnerUserId==ActorId(h)) return Results.Forbid();
        if(decision=="APPROVED"){
            var issues=ApprovalChecks(row);
            if(issues.Count>0) return Results.UnprocessableEntity(new{message="Pendências de validação.",issues});
            row.Status="APPROVED";row.ApprovedVersion++;row.ApprovedAt=DateTimeOffset.UtcNow;row.ApprovedBy=Actor(h);
            row.NextReviewDueAt=DateTimeOffset.UtcNow.AddMonths(12); // Política inicial, configurável em evolução.
        }else{ row.Status="DRAFT"; }
        row.Change(Actor(h));
        AddHistory(db,row,decision,Actor(h),Text(input.Reason));
        Record(db,h,row,decision,Text(input.Reason));
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);SetEtag(h,row);
        return Results.Ok(Detail(row));
    }

    private static async Task<IResult> Retire(Guid id, RopaReasonInput input, SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if(!IsAdmin(h)) return Results.Forbid();
        if(!TryEtag(h,out var revision)) return Results.Json(new{message="Informe If-Match."},statusCode:428);
        if(Text(input.Reason).Length is < 5 or > 1000) return Results.BadRequest(new{message="Motivo obrigatório (5 a 1000 caracteres)."});
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var row=await Lock(db,id,ct);
        if(row==null) return Results.NotFound();
        if(row.Revision!=revision || row.Status=="RETIRED") return Results.Conflict(new{message="Registro desatualizado ou já desativado."});
        row.Status="RETIRED";row.RetiredAt=DateTimeOffset.UtcNow;row.Change(Actor(h));
        AddHistory(db,row,"RETIRED",Actor(h),Text(input.Reason));
        Record(db,h,row,"RETIRED",Text(input.Reason));
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);SetEtag(h,row);
        return Results.Ok(Detail(row));
    }

    private static async Task<IResult> ExportCsv(SgaDbContext db, HttpContext h, CancellationToken ct)
    {
        if(!IsAdmin(h)) return Results.Forbid();
        var rows=await db.RopaActivities.AsNoTracking().Where(x=>x.Status=="APPROVED")
            .OrderBy(x=>x.Code).Take(10000).Select(x=>new{x.Code,x.Name,x.BusinessProcess,x.AgentRole,x.LegalBasis,x.Status,x.ApprovedVersion}).ToListAsync(ct);
        static string Cell(object? v) => "\"" + (Convert.ToString(v)??"").Replace("\"","\"\"").Replace("\r"," ").Replace("\n"," ") + "\"";
        // Neutralizar fórmulas interpretadas por planilhas ao abrir CSV.
        static string Safe(string? s) => s != null && s.Length>0 && "=+-@\t".Contains(s[0]) ? "'"+s : s??"";
        var lines=new List<string>{"Codigo;Nome;Processo;Papel;BaseLegal;Status;Versao"};
        lines.AddRange(rows.Select(x=>string.Join(";",new[]{Cell(x.Code),Cell(Safe(x.Name)),Cell(Safe(x.BusinessProcess)),Cell(x.AgentRole),Cell(x.LegalBasis),Cell(x.Status),Cell(x.ApprovedVersion)})));
        db.AuditEvents.Add(new AuditEvent(Actor(h),"ROPA_EXPORT","RopaExport","approved-csv",null,null,
            description:$"Exportação CSV de {rows.Count} registros aprovados.",ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
        await db.SaveChangesAsync(ct);
        return Results.File(new UTF8Encoding(true).GetBytes(string.Join("\r\n",lines)),"text/csv; charset=utf-8","sga-ropa-aprovados.csv");
    }

    private static void SetEtag(HttpContext h,RopaActivity row) => h.Response.Headers.ETag="\""+row.Revision+"\"";
    private static bool TryEtag(HttpContext h,out Guid revision) => Guid.TryParse(h.Request.Headers.IfMatch.ToString().Trim('"'),out revision);
    private static Task<RopaActivity?> Lock(SgaDbContext db,Guid id,CancellationToken ct) => db.RopaActivities
        .FromSqlInterpolated($"SELECT * FROM sga.ropa_activities WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(ct);

    private static string? ValidateInput(RopaDraftInput i)
    {
        if(string.IsNullOrWhiteSpace(i.Name)||!Fits(i.Name,240)||!Fits(i.BusinessProcess,240)||!Fits(i.Purpose,3000)
            || !AgentRoles.Contains(Text(i.AgentRole).ToUpperInvariant()) || !Fits(i.ControllerName,240)
            || !Fits(i.NecessityJustification,3000)||!Fits(i.LegalBasisJustification,3000)
            ||!Fits(i.SharingDescription,2000)||!Fits(i.TransferCountry,120)||!Fits(i.TransferMechanism,1000)
            ||!Fits(i.MinorsSafeguards,2000)||!Fits(i.RetentionRule,1000)||!Fits(i.DisposalMethod,1000)
            ||!Fits(i.NonDigitalJustification,1000) || (i.LegalBasis != null && i.LegalBasis.Length>0 && !LegalBases.Contains(i.LegalBasis)))
            return "Nome, papel do agente, tamanhos de campos ou base legal inválidos.";
        if(i.DataCategories?.Length>30 || i.SubjectCategories?.Length>30 || i.SecurityMeasures?.Length>30
            || (i.DataCategories??[]).Any(x=>x==null||string.IsNullOrWhiteSpace(x.Name)||x.Name.Length>160)
            || (i.SubjectCategories??[]).Any(x=>string.IsNullOrWhiteSpace(x)||x.Length>160)
            || (i.SecurityMeasures??[]).Any(x=>string.IsNullOrWhiteSpace(x)||x.Length>240))
            return "Categorias e medidas devem ser genéricas, limitadas a 30 itens e não conter dados individuais.";
        if((i.DataCategories??[]).Any(x=>x.Sensitive) && !string.IsNullOrWhiteSpace(i.LegalBasis) && !RopaLegalRules.SensitiveCompatible(i.LegalBasis))
            return "Categorias sensíveis exigem hipótese do artigo 11 da LGPD.";
        return null;
    }

    private static void Apply(RopaActivity row,RopaDraftInput i,bool admin)
    {
        row.Name=Text(i.Name);row.BusinessProcess=Text(i.BusinessProcess);row.Purpose=Text(i.Purpose);
        row.AgentRole=Text(i.AgentRole).ToUpperInvariant();
        if(admin)row.DepartmentId=i.DepartmentId??row.DepartmentId;
        row.ReviewerUserId=i.ReviewerUserId;row.CompanyApplicationId=i.CompanyApplicationId;
        row.ControllerName=Text(i.ControllerName);row.NecessityJustification=Text(i.NecessityJustification);
        row.LegalBasis=Text(i.LegalBasis);row.LegalBasisJustification=Text(i.LegalBasisJustification);
        row.DataCategoriesJson=JsonSerializer.Serialize(i.DataCategories??[],JsonOptions);
        row.SubjectCategoriesJson=JsonSerializer.Serialize(i.SubjectCategories??[],JsonOptions);
        row.SecurityMeasuresJson=JsonSerializer.Serialize(i.SecurityMeasures??[],JsonOptions);
        row.SharingDescription=Text(i.SharingDescription);row.InternationalTransfer=i.InternationalTransfer;
        row.TransferCountry=Text(i.TransferCountry);row.TransferMechanism=Text(i.TransferMechanism);
        row.IncludesMinors=i.IncludesMinors;row.MinorsSafeguards=Text(i.MinorsSafeguards);
        row.RetentionRule=Text(i.RetentionRule);row.DisposalMethod=Text(i.DisposalMethod);
        row.NonDigitalJustification=Text(i.NonDigitalJustification);
    }

    private static List<string> ApprovalChecks(RopaActivity x)
    {
        var issues = new List<string>();
        if(string.IsNullOrWhiteSpace(x.BusinessProcess)||string.IsNullOrWhiteSpace(x.Purpose)||string.IsNullOrWhiteSpace(x.NecessityJustification)) issues.Add("Descreva processo, finalidade e necessidade.");
        if(!x.DepartmentId.HasValue||x.OwnerUserId==Guid.Empty)issues.Add("Informe departamento e responsável.");
        if(x.AgentRole=="PROCESSOR" && string.IsNullOrWhiteSpace(x.ControllerName))issues.Add("Identifique o controlador da operação.");
        var data=JsonSerializer.Deserialize<RopaDataCategoryInput[]>(x.DataCategoriesJson,JsonOptions)??[];
        if(data.Length==0)issues.Add("Informe categorias de dados (sem dados reais de titulares).");
        if((JsonSerializer.Deserialize<string[]>(x.SubjectCategoriesJson,JsonOptions)??[]).Length==0)issues.Add("Informe categorias de titulares.");
        if(string.IsNullOrWhiteSpace(x.LegalBasis)||!LegalBases.Contains(x.LegalBasis)||string.IsNullOrWhiteSpace(x.LegalBasisJustification))issues.Add("Informe base legal e fundamentação.");
        if(data.Any(c=>c.Sensitive)&&!RopaLegalRules.SensitiveCompatible(x.LegalBasis))issues.Add("Dados sensíveis exigem fundamento do art. 11.");
        if(!data.Any(c=>c.Sensitive)&&!RopaLegalRules.CommonCompatible(x.LegalBasis))issues.Add("Dados comuns exigem fundamento próprio do art. 7º.");
        if(string.IsNullOrWhiteSpace(x.RetentionRule)||string.IsNullOrWhiteSpace(x.DisposalMethod))issues.Add("Informe retenção e descarte.");
        if((JsonSerializer.Deserialize<string[]>(x.SecurityMeasuresJson,JsonOptions)??[]).Length==0)issues.Add("Informe medidas de segurança.");
        if(!x.CompanyApplicationId.HasValue&&string.IsNullOrWhiteSpace(x.NonDigitalJustification))issues.Add("Vincule uma aplicação ou justifique o tratamento não digital.");
        if(x.IncludesMinors&&string.IsNullOrWhiteSpace(x.MinorsSafeguards))issues.Add("Documente salvaguardas e melhor interesse de menores.");
        if(x.InternationalTransfer&&(string.IsNullOrWhiteSpace(x.TransferCountry)||string.IsNullOrWhiteSpace(x.TransferMechanism)))issues.Add("Informe país e fundamento da transferência internacional.");
        if(string.IsNullOrWhiteSpace(x.SharingDescription))issues.Add("Informe compartilhamento ou declare sua inexistência.");
        return issues;
    }

    private static async Task<bool> ReferencesValid(Guid? department,Guid? application,Guid? reviewer,SgaDbContext db,CancellationToken ct)
    {
        if(department.HasValue&&!await db.Departments.AnyAsync(x=>x.Id==department.Value,ct))return false;
        if(application.HasValue&&!await db.CompanyApplications.AnyAsync(x=>x.Id==application.Value&&x.Active,ct))return false;
        if(reviewer.HasValue&&!await db.UserAccounts.AnyAsync(x=>x.Id==reviewer.Value,ct))return false;
        return true;
    }

    private static void AddHistory(SgaDbContext db,RopaActivity row,string action,string actor,string reason)
    {
        var json=JsonSerializer.Serialize(Detail(row),JsonOptions);
        db.RopaHistories.Add(new RopaHistory { ActivityId=row.Id,ApprovedVersion=row.ApprovedVersion,Action=action,Actor=actor,Reason=reason,
            SnapshotJson=json,SnapshotSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant() });
    }
    private static void Record(SgaDbContext db,HttpContext h,RopaActivity row,string action,string reason)
    {
        // Não registrar conteúdo de tratamentos nem valores pessoais na trilha geral.
        db.AuditEvents.Add(new AuditEvent(Actor(h),"ROPA_"+action,"RopaActivity",row.Id.ToString(),null,null,
            description:"Operação ROPA: "+action+"; motivo detalhado restrito ao histórico do tratamento.",ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
    }
}
