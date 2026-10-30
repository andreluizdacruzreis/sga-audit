using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SGA.Api;
using SGA.Domain.Entities;
using SGA.Infrastructure.Persistence;
int count=0;void Check(bool value,string label){count++;if(!value)throw new Exception(label);}
foreach(var url in new[]{"https://glpi.example.com/","https://erp.example.com/login?tenant=company"})Check(CompanyApplicationEndpoints.ValidUrl(url),"Valid HTTPS");
foreach(var url in new string?[]{null,"","javascript:alert(1)","http://example.com","ftp://example.com","https://user:secret@example.com","/relative","https://"})Check(!CompanyApplicationEndpoints.ValidUrl(url),"Reject unsafe URL");
Check(CompanyApplicationEndpoints.NameKey("  GLPI ")==CompanyApplicationEndpoints.NameKey("glpi"),"Stable duplicate key");
using(var pg=new SgaDbContext(new DbContextOptionsBuilder<SgaDbContext>().UseNpgsql("Host=localhost;Database=test;Username=test;Password=test").Options)){
 var entity=pg.Model.FindEntityType(typeof(CompanyApplication))!;Check(entity.FindProperty("Revision")!.IsConcurrencyToken,"Concurrency token");Check(entity.GetIndexes().Any(x=>x.IsUnique&&x.Properties.Single().Name=="NameKey"),"Database uniqueness");Check(CompanyApplicationEndpoints.Visible(pg,false).ToQueryString().Contains("\"Active\""),"Postgres filters inactive");}
var builder=WebApplication.CreateBuilder();builder.Logging.ClearProviders();builder.WebHost.UseUrls("http://127.0.0.1:0");builder.Services.AddDbContext<SgaDbContext>(o=>o.UseInMemoryDatabase("portal-http").ConfigureWarnings(w=>w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions,TestAuth>("Test",_=>{});builder.Services.AddAuthorization(o=>o.AddPolicy("SgaAdmin",p=>p.RequireRole("SGA.Admin")));
await using var app=builder.Build();app.UseAuthentication();app.UseAuthorization();app.MapCompanyApplications();await app.StartAsync();using var client=new HttpClient{BaseAddress=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single())};const string path="/api/v1/auth/company-applications";
Check((await client.GetAsync(path)).StatusCode==HttpStatusCode.Unauthorized,"Anonymous rejected");client.DefaultRequestHeaders.Add("X-Role","employee");
var input=new CompanyApplicationInput("GLPI","Atendimento","Serviços","https://glpi.example.com/","TI",true,true,1,Guid.Empty,"Cadastro para teste");
Check((await client.PostAsJsonAsync(path,input)).StatusCode==HttpStatusCode.Forbidden,"Employee cannot create");Check((await client.PutAsJsonAsync(path+"/"+Guid.NewGuid(),input)).StatusCode==HttpStatusCode.Forbidden,"Employee cannot modify");Check((await client.GetAsync(path+"?manage=true")).StatusCode==HttpStatusCode.Forbidden,"Employee cannot see management");
client.DefaultRequestHeaders.Remove("X-Role");client.DefaultRequestHeaders.Add("X-Role","SGA.Admin");Check((await client.PostAsJsonAsync(path,input with{Url="javascript:alert(1)"})).StatusCode==HttpStatusCode.BadRequest,"HTTP unsafe URL rejected");Check((await client.PostAsJsonAsync(path,input with{Reason=""})).StatusCode==HttpStatusCode.BadRequest,"Reason required");Check((await client.PostAsJsonAsync(path,input with{DisplayOrder=-1})).StatusCode==HttpStatusCode.BadRequest,"Order validated");Check((await client.PostAsJsonAsync(path,input)).IsSuccessStatusCode,"Admin creates");Check((await client.PostAsJsonAsync(path,input with{Name="ERP",Active=false})).IsSuccessStatusCode,"Admin creates inactive");
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<SgaDbContext>();Check(await db.CompanyApplications.CountAsync()==2,"Two stored applications");Check(await db.AuditEvents.CountAsync()==2,"Writes audited");Check((await db.CompanyApplications.FirstAsync()).Revision!=Guid.Empty,"Revision generated");}
var managed=await client.GetFromJsonAsync<System.Text.Json.JsonElement>(path+"?manage=true");Check(managed.GetProperty("items").GetArrayLength()==2,"Admin sees inactive");client.DefaultRequestHeaders.Remove("X-Role");client.DefaultRequestHeaders.Add("X-Role","employee");var response=await client.GetAsync(path);var json=System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;Check(json.GetProperty("items").GetArrayLength()==1&&json.GetProperty("items")[0].GetProperty("name").GetString()=="GLPI","Employee only active");Check(response.Headers.CacheControl?.NoStore==true,"No shared caching");
await app.StopAsync();Console.WriteLine($"PASS: {count} portal checks");
public sealed class TestAuth(IOptionsMonitor<AuthenticationSchemeOptions> o,ILoggerFactory l,UrlEncoder e):AuthenticationHandler<AuthenticationSchemeOptions>(o,l,e){protected override Task<AuthenticateResult> HandleAuthenticateAsync(){var role=Request.Headers["X-Role"].ToString();if(role=="")return Task.FromResult(AuthenticateResult.NoResult());var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,"test@example.com"),new Claim(ClaimTypes.Role,role)},Scheme.Name);return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity),Scheme.Name)));}}
