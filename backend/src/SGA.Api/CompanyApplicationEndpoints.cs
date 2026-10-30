using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
namespace SGA.Api;
public sealed record CompanyApplicationInput(string? Name,string? Description,string? Category,string? Url,string? Responsible,bool Featured,bool Active,int DisplayOrder,Guid Revision,string? Reason);
public static class CompanyApplicationEndpoints
{
    public static bool ValidUrl(string? value)=>value!=null&&value.Length<=2000&&Uri.TryCreate(value.Trim(),UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps&&!string.IsNullOrWhiteSpace(uri.Host)&&string.IsNullOrEmpty(uri.UserInfo)&&uri.IsWellFormedOriginalString();
    public static string NameKey(string name)=>name.Trim().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
    public static IQueryable<CompanyApplication> Visible(SgaDbContext db,bool manage)=>db.CompanyApplications.AsNoTracking().Where(x=>manage||x.Active);
    public static void MapCompanyApplications(this WebApplication app){
        var g=app.MapGroup("/api/v1/auth/company-applications").RequireAuthorization();
        g.AddEndpointFilter(async(c,next)=>{c.HttpContext.Response.Headers.CacheControl="no-store";return await next(c);});
        g.MapGet("",List);
        g.MapPost("",Create).RequireAuthorization("SgaAdmin");
        g.MapPut("/{id:guid}",Update).RequireAuthorization("SgaAdmin");
    }
    private static async Task<IResult> List(bool? manage,SgaDbContext db,HttpContext h,CancellationToken ct){
        if(manage==true&&!h.User.IsInRole("SGA.Admin"))return Results.Forbid();
        var items=await Visible(db,manage==true).OrderByDescending(x=>x.Featured).ThenBy(x=>x.DisplayOrder).ThenBy(x=>x.Name).Take(1001)
            .Select(x=>new{x.Id,x.Name,x.Description,x.Category,x.Url,x.Responsible,x.Featured,x.Active,x.DisplayOrder,x.Revision}).ToListAsync(ct);
        return Results.Ok(new{items=items.Take(1000),truncated=items.Count>1000});
    }
    private static Task<IResult> Create(CompanyApplicationInput input,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(null,input,db,h,ct);
    private static Task<IResult> Update(Guid id,CompanyApplicationInput input,SgaDbContext db,HttpContext h,CancellationToken ct)=>Save(id,input,db,h,ct);
    private static bool Required(string? s,int max)=>!string.IsNullOrWhiteSpace(s)&&s.Trim().Length<=max;
    private static async Task<IResult> Save(Guid? id,CompanyApplicationInput i,SgaDbContext db,HttpContext h,CancellationToken ct){
        if(!Required(i.Name,160)||NameKey(i.Name!).Length>160||!Required(i.Category,60)||!Required(i.Reason,1000)||!ValidUrl(i.Url)||i.Description?.Length>500||i.Responsible?.Length>160||i.DisplayOrder<0||i.DisplayOrder>9999)
            return Results.BadRequest(new{message="Informe nome (160), categoria (60), URL HTTPS válida sem usuário/senha, ordem entre 0 e 9999 e justificativa (1000). Descrição: até 500; responsável: até 160 caracteres."});
        var actor=h.User.Identity?.Name??"unknown";
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var row=id.HasValue?await db.CompanyApplications.FromSqlInterpolated($"SELECT * FROM sga.company_applications WHERE \"Id\"={id.Value} FOR UPDATE").SingleOrDefaultAsync(ct):new CompanyApplication(actor);
        if(row==null)return Results.NotFound();
        if(id.HasValue&&row.Revision!=i.Revision)return Results.Conflict(new{message="A aplicação foi alterada por outro administrador. Atualize a lista."});
        var before=id.HasValue?JsonSerializer.Serialize(row):null;
        row.Name=i.Name!.Trim();row.NameKey=NameKey(row.Name);row.Category=i.Category!.Trim();row.Description=i.Description?.Trim()??"";row.Url=new Uri(i.Url!.Trim()).AbsoluteUri;row.Responsible=i.Responsible?.Trim()??"";row.Active=i.Active;row.Featured=i.Featured;row.DisplayOrder=i.DisplayOrder;row.Change(actor);
        if(!id.HasValue)db.CompanyApplications.Add(row);
        db.AuditEvents.Add(new AuditEvent(actor,id.HasValue?"UPDATE_COMPANY_APPLICATION":"CREATE_COMPANY_APPLICATION","CompanyApplication",row.Id.ToString(),before,JsonSerializer.Serialize(row),description:i.Reason!.Trim(),ipAddress:h.Connection.RemoteIpAddress?.ToString(),correlationId:h.TraceIdentifier));
        try{await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}catch(DbUpdateException e)when(e.InnerException is PostgresException{SqlState:"23505"}){return Results.Conflict(new{message="Já existe uma aplicação com esse nome. Atualize o cadastro existente."});}
        return Results.Ok(new{row.Id,message="Aplicação salva na central."});
    }
}
