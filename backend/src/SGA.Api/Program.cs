using SGA.Api;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SGA.Application.Abstractions;
using SGA.Application.Contracts;
using SGA.Application.Services;
using SGA.Api.Authentication;
using SGA.Api.Auditing;
using SGA.Domain.Entities;
using SGA.Domain.Enums;
using SGA.Infrastructure;
using SGA.Infrastructure.Identity;
using SGA.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
NotebookTermPdf.ConfigureFonts();

//
// ======================================================
// INFRAESTRUTURA
// ======================================================
//

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<EffectivePermissionService>();
builder.Services.AddSingleton<DatabaseBackupRuntime>();
builder.Services.AddSingleton<DatabaseBackupCredentials>();
builder.Services.AddHostedService<DatabaseBackupWorker>();
builder.Services.AddSingleton<TicketSlaAlertRunner>();
builder.Services.AddHostedService<TicketSlaAlertWorker>();

builder.Services.AddOpenApi();

builder.Services
    .AddHealthChecks()
    .AddDbContextCheck<SgaDbContext>();

//
// ======================================================
// AUTENTICAÇÃO - JWT LOCAL
// ======================================================
//

var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "Jwt:Issuer não configurado."
    );

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "Jwt:Audience não configurado."
    );

var jwtKeyValue =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Jwt:Key não configurado."
    );

byte[] jwtKeyBytes;

try
{
    jwtKeyBytes =
        Convert.FromBase64String(
            jwtKeyValue
        );
}
catch (FormatException)
{
    throw new InvalidOperationException(
        "Jwt:Key deve estar em Base64."
    );
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        jwtKeyBytes
                    ),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),

                NameClaimType = "preferred_username",
                RoleClaimType = "roles"
            };
    });

builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<RefreshTokenService>();
builder.Services.AddScoped<AuditService>();

//
// ======================================================
// AUTORIZAÇÃO
// ======================================================
//

builder.Services.AddAuthorization(options =>
{
    // Financeiro: negar acesso ate implementar concessoes seguras.
    // SGA.Admin nao possui acesso automatico aos dados financeiros.
    options.AddPolicy("FinancePersonal", p => p.RequireAuthenticatedUser().RequireAssertion(_ => false));
    options.AddPolicy("FinanceBusiness", p => p.RequireAuthenticatedUser().RequireAssertion(_ => false));
    options.AddPolicy("PrivacyModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Privacy")));
    options.AddPolicy("ProblemModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Problems")));
    options.AddPolicy("ChangeModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Changes")));
    options.AddPolicy("AccessModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Access")));
    options.AddPolicy("TicketModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Tickets")));
    options.AddPolicy("IncidentModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Incidents")));
    options.AddPolicy("DocumentModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Documents")));
    options.AddPolicy("BackupModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Backups")));
    options.AddPolicy("NotebookModule", p => p.RequireAssertion(c => c.User.IsInRole("SGA.Admin") || c.User.HasClaim("sga_module", "Notebooks")));
    options.AddPolicy(
        "SgaAdmin",
        policy =>
            policy.RequireRole(
                "SGA.Admin"
            )
    );

    options.AddPolicy(
        "AccessManager",
        policy =>
            policy.RequireRole(
                "SGA.Admin",
                "SGA.AccessManager"
            )
    );

    options.AddPolicy(
        "Auditor",
        policy =>
            policy.RequireRole(
                "SGA.Admin",
                "SGA.Auditor"
            )
    );
});

//
// ======================================================
// CORS
// ======================================================
//

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var origins =
            builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>()
            ?? [];

        policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

//
// ======================================================
// BUILD
// ======================================================
//

var app = builder.Build();
app.MapAccessReviews();
app.MapUserLogins();
app.MapAuditTrail();
app.MapPasswordLifecycle();
app.MapOffboarding();
app.MapTemporaryAccesses();
app.MapNotebooks();
app.MapAssetMaintenance();
app.MapAssetInventory();
app.MapAssetLifecycle();
app.MapNotebookDocuments();
app.MapReleaseInfo();
app.MapBackups();
app.MapDatabaseBackups();
app.MapBackupEvidence();
app.MapGovernanceDocuments();
app.MapDocumentAcknowledgements();
app.MapDocumentScienceDashboard();
app.MapSoftwareCatalog();
app.MapTickets();
app.MapTicketHr();
app.MapTicketAccess();
app.MapAdmissionChecklists();
app.MapEquipmentRecoveries();
app.MapChanges();
app.MapChangeDossiers();
app.MapProblems();
app.MapWorkCenter();
app.MapComplianceDashboard();
app.MapControlMatrix();
app.MapKnowledge();
app.MapTicketCategories();
app.MapTicketSlas();
app.MapTicketCalendars();
app.MapTicketSlaAlerts();
app.MapCompanyApplications();
app.MapIncidents();
app.MapIncidentEvidence();
app.MapModuleAccess();
app.MapFinanceAccess();
app.MapFinanceAccounts();
app.MapRopa();
app.MapLgpdActions();
app.MapPrivacyRisks();

//
// ======================================================
// PIPELINE HTTP
// ======================================================
//

app.UseHttpsRedirection();

// Interface SAP UI5 publicada em wwwroot; as rotas usam fragmentos (#).
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions { OnPrepareResponse = ctx => {
    // Revalide os arquivos da aplicação a cada navegação para evitar telas antigas após deploy.
    if (!ctx.Context.Request.Path.StartsWithSegments("/resources"))
        ctx.Context.Response.Headers.CacheControl = "no-cache";
} });

app.UseCors();

app.UseAuthentication();
app.UsePasswordLifecycle();
app.UseModuleAccess();

app.UseAuthorization();

//
// ======================================================
// OPENAPI
// ======================================================
//

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//
// ======================================================
// HEALTH CHECK
// ======================================================
//

app.MapHealthChecks("/health");

//
// ======================================================
// AUTENTICAÇÃO - LOGIN
// ======================================================
//

var auth =
    app.MapGroup("/api/v1/auth");

auth.MapPost(
    "/login",
    async (
        LoginRequest input,
        UserManager<SgaIdentityUser> userManager,
        SignInManager<SgaIdentityUser> signInManager,
        SgaDbContext db,
        JwtTokenService tokenService,
        RefreshTokenService refreshTokenService,
        AuditService auditService,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(input.Email) ||
            string.IsNullOrWhiteSpace(input.Password)
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "E-mail e senha são obrigatórios."
                }
            );
        }

        var email =
            input.Email
                .Trim()
                .ToLowerInvariant();

        var identityUser =
            await userManager.FindByEmailAsync(email);

        if (identityUser is null)
        {
            await auditService.RecordAsync(
                http: http,
                actor: email,
                action: "LOGIN_FAILED",
                entityType: "Authentication",
                entityId: email,
                result: "FAILURE",
                description: "Tentativa de login com credenciais inválidas.",
                cancellationToken: ct
            );

            return Results.Unauthorized();
        }

        var signInResult =
            await signInManager.CheckPasswordSignInAsync(
                identityUser,
                input.Password,
                lockoutOnFailure: true
            );

        if (signInResult.IsLockedOut)
        {
            await auditService.RecordAsync(
                http: http,
                actor: email,
                action: "ACCOUNT_LOCKED",
                entityType: "Authentication",
                entityId: identityUser.UserAccountId.ToString(),
                result: "FAILURE",
                description: "Conta temporariamente bloqueada após tentativas inválidas de login.",
                cancellationToken: ct
            );

            return Results.Json(
                new
                {
                    message =
                        "Usuário temporariamente bloqueado por tentativas inválidas de login."
                },
                statusCode: StatusCodes.Status423Locked
            );
        }

        if (!signInResult.Succeeded)
        {
            await auditService.RecordAsync(
                http: http,
                actor: email,
                action: "LOGIN_FAILED",
                entityType: "Authentication",
                entityId: identityUser.UserAccountId.ToString(),
                result: "FAILURE",
                description: "Tentativa de login com credenciais inválidas.",
                cancellationToken: ct
            );

            return Results.Unauthorized();
        }

        var userAccount =
            await db.UserAccounts
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        identityUser.UserAccountId,
                    ct
                );

        if (userAccount is null)
        {
            return Results.Unauthorized();
        }

        if (
            userAccount.Status !=
            SGA.Domain.Enums.UserStatus.Active
        )
        {
            return Results.Json(
                new
                {
                    message =
                        "Usuário corporativo não está ativo."
                },
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        var roles =
            await userManager.GetRolesAsync(
                identityUser
            );

        var issuedToken =
            tokenService.CreateAccessToken(
                identityUser,
                userAccount,
                roles.ToArray()
            );

        var issuedRefreshToken =
            await refreshTokenService.CreateAsync(
                identityUser.Id,
                db,
                ct
            );

        http.Response.Cookies.Append(
            "sga.refreshToken",
            issuedRefreshToken.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !app.Environment.IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Expires = issuedRefreshToken.ExpiresAt,
                Path = "/api/v1/auth"
            }
        );

        await auditService.RecordAsync(
            http: http,
            actor: userAccount.CorporateEmail,
            action: "LOGIN_SUCCESS",
            entityType: "Authentication",
            entityId: userAccount.Id.ToString(),
            result: "SUCCESS",
            description: "Login realizado com sucesso.",
            cancellationToken: ct
        );

        return Results.Ok(
            new LoginResponse(
                issuedToken.AccessToken,
                issuedToken.ExpiresAt,
                new AuthenticatedUser(
                    userAccount.Id,
                    userAccount.FullName,
                    userAccount.CorporateEmail,
                    roles.ToArray(),
                    identityUser.MustChangePassword
                )
            )
        );
    }
)
.AllowAnonymous();

//
// ======================================================
// AUTENTICAÇÃO - REFRESH TOKEN
// ======================================================
//

auth.MapPost(
    "/refresh",
    async (
        HttpContext http,
        UserManager<SgaIdentityUser> userManager,
        SgaDbContext db,
        JwtTokenService tokenService,
        RefreshTokenService refreshTokenService,
        AuditService auditService,
        CancellationToken ct
    ) =>
    {
        if (
            !http.Request.Cookies.TryGetValue(
                "sga.refreshToken",
                out var refreshToken
            )
            ||
            string.IsNullOrWhiteSpace(refreshToken)
        )
        {
            await auditService.RecordAsync(
                http: http,
                actor: "anonymous",
                action: "REFRESH_TOKEN_FAILED",
                entityType: "Authentication",
                entityId: "refresh-token",
                result: "FAILURE",
                description: "Tentativa de renovação de sessão sem refresh token válido.",
                cancellationToken: ct
            );

            return Results.Unauthorized();
        }

        var storedRefreshToken =
            await refreshTokenService.FindAsync(
                refreshToken,
                db,
                ct
            );

        if (
            storedRefreshToken is null ||
            !storedRefreshToken.IsActive
        )
        {
            await auditService.RecordAsync(
                http: http,
                actor: "anonymous",
                action: "REFRESH_TOKEN_FAILED",
                entityType: "Authentication",
                entityId: "refresh-token",
                result: "FAILURE",
                description: "Tentativa de renovação de sessão com refresh token inválido, expirado ou revogado.",
                cancellationToken: ct
            );

            http.Response.Cookies.Delete(
                "sga.refreshToken",
                new CookieOptions
                {
                    Path = "/api/v1/auth"
                }
            );

            return Results.Unauthorized();
        }

        var identityUser =
            await userManager.FindByIdAsync(
                storedRefreshToken.UserId.ToString()
            );

        if (identityUser is null)
        {
            storedRefreshToken.Revoke();

            await db.SaveChangesAsync(ct);

            await auditService.RecordAsync(
                http: http,
                actor: "unknown",
                action: "REFRESH_TOKEN_FAILED",
                entityType: "Authentication",
                entityId: storedRefreshToken.UserId.ToString(),
                result: "FAILURE",
                description: "Tentativa de renovação de sessão para identidade inexistente.",
                cancellationToken: ct
            );

            http.Response.Cookies.Delete(
                "sga.refreshToken",
                new CookieOptions
                {
                    Path = "/api/v1/auth"
                }
            );

            return Results.Unauthorized();
        }

        var userAccount =
            await db.UserAccounts
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        identityUser.UserAccountId,
                    ct
                );

        if (
            userAccount is null ||
            userAccount.Status !=
            SGA.Domain.Enums.UserStatus.Active
        )
        {
            storedRefreshToken.Revoke();

            await db.SaveChangesAsync(ct);

            await auditService.RecordAsync(
                http: http,
                actor: identityUser.Email ?? identityUser.Id.ToString(),
                action: "REFRESH_TOKEN_FAILED",
                entityType: "Authentication",
                entityId: identityUser.UserAccountId.ToString(),
                result: "FAILURE",
                description: "Tentativa de renovação de sessão para usuário inexistente ou inativo.",
                cancellationToken: ct
            );

            http.Response.Cookies.Delete(
                "sga.refreshToken",
                new CookieOptions
                {
                    Path = "/api/v1/auth"
                }
            );

            return Results.Unauthorized();
        }

        var roles =
            await userManager.GetRolesAsync(
                identityUser
            );

        var issuedAccessToken =
            tokenService.CreateAccessToken(
                identityUser,
                userAccount,
                roles.ToArray()
            );

        storedRefreshToken.Revoke();

        var issuedRefreshToken =
            await refreshTokenService.CreateAsync(
                identityUser.Id,
                db,
                ct
            );

        http.Response.Cookies.Append(
            "sga.refreshToken",
            issuedRefreshToken.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !app.Environment.IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Expires = issuedRefreshToken.ExpiresAt,
                Path = "/api/v1/auth"
            }
        );

        await auditService.RecordAsync(
            http: http,
            actor: userAccount.CorporateEmail,
            action: "REFRESH_TOKEN",
            entityType: "Authentication",
            entityId: userAccount.Id.ToString(),
            result: "SUCCESS",
            description: "Sessão renovada com sucesso por refresh token.",
            cancellationToken: ct
        );

        return Results.Ok(
            new LoginResponse(
                issuedAccessToken.AccessToken,
                issuedAccessToken.ExpiresAt,
                new AuthenticatedUser(
                    userAccount.Id,
                    userAccount.FullName,
                    userAccount.CorporateEmail,
                    roles.ToArray(),
                    identityUser.MustChangePassword
                )
            )
        );
    }
)
.AllowAnonymous();

//
// ======================================================
// AUTENTICAÇÃO - LOGOUT
// ======================================================
//

auth.MapPost(
    "/logout",
    async (
        HttpContext http,
        UserManager<SgaIdentityUser> userManager,
        SgaDbContext db,
        RefreshTokenService refreshTokenService,
        AuditService auditService,
        CancellationToken ct
    ) =>
    {
        if (
            http.Request.Cookies.TryGetValue(
                "sga.refreshToken",
                out var refreshToken
            )
            &&
            !string.IsNullOrWhiteSpace(refreshToken)
        )
        {
            var storedRefreshToken =
                await refreshTokenService.FindAsync(
                    refreshToken,
                    db,
                    ct
                );

            if (
                storedRefreshToken is not null &&
                storedRefreshToken.IsActive
            )
            {
                var identityUser =
                    await userManager.FindByIdAsync(
                        storedRefreshToken.UserId.ToString()
                    );

                storedRefreshToken.Revoke();

                await db.SaveChangesAsync(ct);

                await auditService.RecordAsync(
                    http: http,
                    actor:
                        identityUser?.Email
                        ?? storedRefreshToken.UserId.ToString(),
                    action: "LOGOUT",
                    entityType: "Authentication",
                    entityId:
                        identityUser?.UserAccountId.ToString()
                        ?? storedRefreshToken.UserId.ToString(),
                    result: "SUCCESS",
                    description: "Logout realizado com sucesso.",
                    cancellationToken: ct
                );
            }
        }

        http.Response.Cookies.Delete(
            "sga.refreshToken",
            new CookieOptions
            {
                Path = "/api/v1/auth"
            }
        );

        return Results.NoContent();
    }
)
.AllowAnonymous();

//
// ======================================================
// AUTENTICAÇÃO - USUÁRIO ATUAL
// ======================================================
//

auth.MapGet(
    "/me",
    async (
        HttpContext http,
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var userAccountIdValue =
            http.User.FindFirst(
                "user_account_id"
            )?.Value;

        if (
            !Guid.TryParse(
                userAccountIdValue,
                out var userAccountId
            )
        )
        {
            return Results.Unauthorized();
        }

        var userAccount =
            await db.UserAccounts
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        userAccountId,
                    ct
                );

        if (userAccount is null)
        {
            return Results.Unauthorized();
        }

        var roles =
            http.User
                .FindAll("roles")
                .Select(x => x.Value)
                .Distinct(
                    StringComparer.OrdinalIgnoreCase
                )
                .OrderBy(x => x)
                .ToArray();

        return Results.Ok(
            new AuthenticatedUser(
                userAccount.Id,
                userAccount.FullName,
                userAccount.CorporateEmail,
                roles,
                http.User.FindFirst("must_change_password")?.Value == "true"
            )
        );
    }
)
.RequireAuthorization();

//
// ======================================================
// API V1
// ======================================================
//

var api =
    app.MapGroup("/api/v1")
       .RequireAuthorization();

//
// ======================================================
// DASHBOARD - VISÃO GERAL DA PLATAFORMA
// ======================================================
//

api.MapGet(
    "/dashboard/overview",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var now =
            DateTimeOffset.UtcNow;

        var today =
            DateOnly.FromDateTime(
                DateTime.UtcNow
            );

        var dueSoonDate =
            today.AddDays(30);

        var usersTotal =
            await db.UserAccounts
                .AsNoTracking()
                .CountAsync(ct);

        var usersActive =
            await db.UserAccounts
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.Status ==
                        UserStatus.Active,
                    ct
                );

        var usersInactive =
            await db.UserAccounts
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.Status ==
                        UserStatus.Inactive,
                    ct
                );

        var requestsPending =
            await db.AccessRequests
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.Status ==
                        AccessRequestStatus.PendingApproval,
                    ct
                );

        var requestsApproved =
            await db.AccessRequests
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.Status ==
                        AccessRequestStatus.Approved,
                    ct
                );

        var requestsRejected =
            await db.AccessRequests
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.Status ==
                        AccessRequestStatus.Rejected,
                    ct
                );

        var activeAccesses =
            await db.UserAccesses
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.IsActive,
                    ct
                );

        var privilegedAccesses =
            await (
                from userAccess
                    in db.UserAccesses.AsNoTracking()

                join profile
                    in db.AccessProfiles.AsNoTracking()
                    on userAccess.ProfileId
                    equals profile.Id

                where
                    userAccess.IsActive
                    &&
                    profile.Kind ==
                    AccessProfileKind.Privileged

                select userAccess.Id
            )
            .CountAsync(ct);

        var reviewsOverdue =
            await db.AccessReviews
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.CompletedAt == null
                        &&
                        x.DueDate < today,
                    ct
                );

        var reviewsDueSoon =
            await db.AccessReviews
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.CompletedAt == null
                        &&
                        x.DueDate >= today
                        &&
                        x.DueDate <= dueSoonDate,
                    ct
                );

        return Results.Ok(
            new
            {
                GeneratedAt =
                    now,

                Users =
                    new
                    {
                        Total =
                            usersTotal,

                        Active =
                            usersActive,

                        Inactive =
                            usersInactive
                    },

                AccessRequests =
                    new
                    {
                        Pending =
                            requestsPending,

                        Approved =
                            requestsApproved,

                        Rejected =
                            requestsRejected
                    },

                Accesses =
                    new
                    {
                        Active =
                            activeAccesses,

                        Privileged =
                            privilegedAccesses
                    },

                Reviews =
                    new
                    {
                        Overdue =
                            reviewsOverdue,

                        DueSoon =
                            reviewsDueSoon
                    }

            }
        );
    }
);

//
// ======================================================
// USUÁRIOS - LISTAGEM
// ======================================================
//

api.MapGet(
    "/users",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var users =
            await (
                from user in db.UserAccounts.AsNoTracking()

                join department
                    in db.Departments.AsNoTracking()
                    on user.DepartmentId
                    equals department.Id

                join jobTitle
                    in db.JobTitles.AsNoTracking()
                    on user.JobTitleId
                    equals jobTitle.Id

                orderby user.FullName

                select new
                {
                    user.Id,
                    user.FullName,
                    user.CorporateEmail,
                    user.EmployeeNumber,

                    user.DepartmentId,

                    Department =
                        department.Name,

                    user.JobTitleId,

                    JobTitle =
                        jobTitle.Name,

                    user.EmploymentType,

                    Status =
                        user.Status.ToString()
                }
            )
            .Take(500)
            .ToListAsync(ct);

        return Results.Ok(users);
    }
);

//
// ======================================================
// CRIAR USUÁRIO
// ======================================================
//

api.MapPost(
    "/users",
    async (
        CreateUserRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        if (
            !input.CorporateEmail.EndsWith(
                "@brgaap.com",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O e-mail deve utilizar o domínio corporativo @brgaap.com."
                }
            );
        }

        var departmentExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Id == input.DepartmentId,
                ct
            );

        if (!departmentExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Departamento informado não existe."
                }
            );
        }

        var jobTitleExists =
            await db.JobTitles.AnyAsync(
                x =>
                    x.Id == input.JobTitleId &&
                    x.DepartmentId == input.DepartmentId,
                ct
            );

        if (!jobTitleExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Cargo informado não existe ou não pertence ao departamento selecionado."
                }
            );
        }

        var emailExists =
            await db.UserAccounts.AnyAsync(
                x =>
                    x.CorporateEmail ==
                    input.CorporateEmail,
                ct
            );

        if (emailExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe um usuário com este e-mail."
                }
            );
        }

        var user =
            new UserAccount(
                input.FullName,
                input.CorporateEmail,
                input.EmployeeNumber,
                input.DepartmentId,
                input.JobTitleId,
                input.EmploymentType
            );

        db.UserAccounts.Add(user);

        db.AuditEvents.Add(
            new AuditEvent(
                http.User.Identity?.Name
                    ?? "unknown",

                "CREATE",

                nameof(UserAccount),

                user.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        user.FullName,
                        user.CorporateEmail,
                        user.EmployeeNumber,
                        user.DepartmentId,
                        user.JobTitleId,
                        user.EmploymentType
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/users/{user.Id}",
            new
            {
                user.Id
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR USUÁRIO
// ======================================================
//

api.MapPut(
    "/users/{id:guid}",
    async (
        Guid id,
        UpdateUserRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var user =
            await db.UserAccounts.SingleOrDefaultAsync(
                x => x.Id == id,
                ct
            );

        if (user is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Usuário não encontrado."
                }
            );
        }

        if (
            !input.CorporateEmail.EndsWith(
                "@brgaap.com",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O e-mail deve utilizar o domínio corporativo @brgaap.com."
                }
            );
        }

        var emailExists =
            await db.UserAccounts.AnyAsync(
                x =>
                    x.Id != id &&
                    x.CorporateEmail ==
                    input.CorporateEmail,
                ct
            );

        if (emailExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outro usuário com este e-mail."
                }
            );
        }

        var departmentExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Id == input.DepartmentId,
                ct
            );

        if (!departmentExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Departamento informado não existe."
                }
            );
        }

        var jobTitleExists =
            await db.JobTitles.AnyAsync(
                x =>
                    x.Id == input.JobTitleId &&
                    x.DepartmentId == input.DepartmentId,
                ct
            );

        if (!jobTitleExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Cargo informado não existe ou não pertence ao departamento selecionado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    user.FullName,
                    user.CorporateEmail,
                    user.EmployeeNumber,
                    user.DepartmentId,
                    user.JobTitleId,
                    user.EmploymentType,

                    Status =
                        user.Status.ToString()
                }
            );

        user.UpdateProfile(
            input.FullName,
            input.CorporateEmail,
            input.EmployeeNumber,
            input.DepartmentId,
            input.JobTitleId,
            input.EmploymentType,
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    user.FullName,
                    user.CorporateEmail,
                    user.EmployeeNumber,
                    user.DepartmentId,
                    user.JobTitleId,
                    user.EmploymentType,

                    Status =
                        user.Status.ToString()
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,
                "UPDATE_USER",
                nameof(UserAccount),
                user.Id.ToString(),
                previousData,
                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                user.Id,
                user.FullName,
                user.CorporateEmail,
                user.EmployeeNumber,
                user.DepartmentId,
                user.JobTitleId,
                user.EmploymentType,

                Status =
                    user.Status.ToString()
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// ATIVAR USUÁRIO
// ======================================================
//

api.MapPatch(
    "/users/{id:guid}/activate",
    async (
        Guid id,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        await using var statusTx = await db.Database.BeginTransactionAsync(ct);
        var user =
            await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(
                x => x.Id == id,
                ct
            );

        if (user is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Usuário não encontrado."
                }
            );
        }

        if(user.Status==UserStatus.PendingActivation)return Results.Conflict(new{message="A ativação inicial exige chamado de liberação aprovado pelo coordenador e provisionado pela Infraestrutura."});
        if(await db.TicketAccessPlans.AnyAsync(p=>p.EmployeeId==id&&(p.State=="PendingApproval"||p.State=="Approved"),ct))return Results.Conflict(new{message="Conclua a admissão pelo chamado, com aprovação do coordenador e provisionamento."});
        if(user.Status == UserStatus.Suspended)return Results.Conflict(new{message="Use Retomar após afastamento para conferir e retomar apenas vínculos elegíveis."});

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            user.Status.ToString();

        user.Activate(actor);

        db.AuditEvents.Add(
            new AuditEvent(
                actor,
                "ACTIVATE_USER",
                nameof(UserAccount),
                user.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            user.Status.ToString()
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await statusTx.CommitAsync(ct);

        return Results.Ok(
            new
            {
                user.Id,

                Status =
                    user.Status.ToString()
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// INATIVAR USUÁRIO
// ======================================================
//

api.MapPatch(
    "/users/{id:guid}/deactivate",
    async (
        Guid id,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        await using var statusTx = await db.Database.BeginTransactionAsync(ct);
        var user =
            await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={id} FOR UPDATE").SingleOrDefaultAsync(
                x => x.Id == id,
                ct
            );

        if (user is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Usuário não encontrado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            user.Status.ToString();

        user.Deactivate(actor);

        db.AuditEvents.Add(
            new AuditEvent(
                actor,
                "DEACTIVATE_USER",
                nameof(UserAccount),
                user.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            user.Status.ToString()
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await statusTx.CommitAsync(ct);

        return Results.Ok(
            new
            {
                user.Id,

                Status =
                    user.Status.ToString()
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// ACESSOS DO USUÁRIO
// ======================================================
//

api.MapGet(
    "/users/{id:guid}/accesses",
    async (
        Guid id,
        ISgaDbContext db,
        EffectivePermissionService effective,
        CancellationToken ct
    ) =>
    {
        var accesses =
            await db.UserAccesses
                .AsNoTracking()
                .Where(
                    x =>
                        x.UserId == id &&
                        (x.IsActive || x.IsSuspended)
                )
                .ToListAsync(ct);

        var result =
            new List<object>();

        foreach (var access in accesses)
        {
            var asset =
                await db.Assets
                    .AsNoTracking()
                    .SingleAsync(
                        x =>
                            x.Id ==
                            access.AssetId,
                        ct
                    );

            var profile =
                await db.AccessProfiles
                    .AsNoTracking()
                    .SingleAsync(
                        x =>
                            x.Id ==
                            access.ProfileId,
                        ct
                    );

            var permissions =
                await effective.GetAsync(
                    access.Id,
                    ct
                );

            result.Add(
                new
                {
                    access.Id,
                    access.IsActive,
                    access.IsSuspended,

                    Asset =
                        asset.Name,

                    AssetKind =
                        asset.Kind.ToString(),

                    Profile =
                        profile.Name,

                    access.Scope,

                    access.Environment,

                    access.StartDate,

                    access.EndDate,

                    Permissions =
                        permissions
                }
            );
        }

        return Results.Ok(result);
    }
);

//
// ======================================================
// DEPARTAMENTOS
// ======================================================
//

api.MapGet(
    "/departments",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var departments =
            await db.Departments
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(ct);

        return Results.Ok(
            departments
        );
    }
);

//
// ======================================================
// CRIAR DEPARTAMENTO
// ======================================================
//

api.MapPost(
    "/departments",
    async (
        CreateDepartmentRequest input,
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do departamento é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Acronym
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A sigla do departamento é obrigatória."
                }
            );
        }

        var departmentExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Name == input.Name ||
                    x.Acronym == input.Acronym,
                ct
            );

        if (departmentExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe um departamento com este nome ou sigla."
                }
            );
        }

        var department =
            new Department(
                input.Name,
                input.Acronym
            );

        db.Departments.Add(
            department
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/departments/{department.Id}",
            new
            {
                department.Id,
                department.Name,
                department.Acronym
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR DEPARTAMENTO
// ======================================================
//

api.MapPut(
    "/departments/{id:guid}",
    async (
        Guid id,
        UpdateDepartmentRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var department =
            await db.Departments
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (department is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Departamento não encontrado."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do departamento é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Acronym
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A sigla do departamento é obrigatória."
                }
            );
        }

        var normalizedName =
            input.Name.Trim();

        var normalizedAcronym =
            input.Acronym
                .Trim()
                .ToUpperInvariant();

        var duplicateExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Id != id &&
                    (
                        x.Name == normalizedName ||
                        x.Acronym ==
                        normalizedAcronym
                    ),
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outro departamento com este nome ou sigla."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    department.Name,
                    department.Acronym,
                    department.IsActive
                }
            );

        department.Update(
            normalizedName,
            normalizedAcronym,
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    department.Name,
                    department.Acronym,
                    department.IsActive
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,
                "UPDATE_DEPARTMENT",
                nameof(Department),
                department.Id.ToString(),
                previousData,
                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                department.Id,
                department.Name,
                department.Acronym,
                department.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// CARGOS
// ======================================================
//

api.MapGet(
    "/job-titles",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var jobTitles =
            await db.JobTitles
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(
                    x => new
                    {
                        x.Id,
                        x.DepartmentId,
                        x.Name,
                        x.Level,
                        x.Type,
                        x.CanApproveAccess,
                        x.IsAuditCritical
                    }
                )
                .ToListAsync(ct);

        return Results.Ok(
            jobTitles
        );
    }
);

//
// ======================================================
// CRIAR CARGO
// ======================================================
//

api.MapPost(
    "/job-titles",
    async (
        CreateJobTitleRequest input,
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do cargo é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Level
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nível do cargo é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Type
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O tipo do cargo é obrigatório."
                }
            );
        }

        var departmentExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Id ==
                    input.DepartmentId,
                ct
            );

        if (!departmentExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Departamento informado não existe."
                }
            );
        }

        var jobTitleExists =
            await db.JobTitles.AnyAsync(
                x =>
                    x.DepartmentId ==
                    input.DepartmentId
                    &&
                    x.Name ==
                    input.Name,
                ct
            );

        if (jobTitleExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Este cargo já existe no departamento informado."
                }
            );
        }

        var jobTitle =
            new JobTitle(
                input.DepartmentId,
                input.Name,
                input.Level,
                input.Type
            );

        db.JobTitles.Add(
            jobTitle
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/job-titles/{jobTitle.Id}",
            new
            {
                jobTitle.Id,
                jobTitle.DepartmentId,
                jobTitle.Name,
                jobTitle.Level,
                jobTitle.Type
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR CARGO
// ======================================================
//

api.MapPut(
    "/job-titles/{id:guid}",
    async (
        Guid id,
        UpdateJobTitleRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var jobTitle =
            await db.JobTitles
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (jobTitle is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Cargo não encontrado."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do cargo é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Level
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nível do cargo é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Type
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O tipo do cargo é obrigatório."
                }
            );
        }

        var departmentExists =
            await db.Departments.AnyAsync(
                x =>
                    x.Id ==
                    input.DepartmentId,
                ct
            );

        if (!departmentExists)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Departamento informado não existe."
                }
            );
        }

        if (
            jobTitle.DepartmentId !=
            input.DepartmentId
        )
        {
            var hasUsers =
                await db.UserAccounts.AnyAsync(
                    x =>
                        x.JobTitleId == id,
                    ct
                );

            if (hasUsers)
            {
                return Results.Conflict(
                    new
                    {
                        message =
                            "Não é possível transferir este cargo para outro departamento porque existem usuários vinculados a ele."
                    }
                );
            }
        }

        var normalizedName =
            input.Name.Trim();

        var normalizedLevel =
            input.Level.Trim();

        var normalizedType =
            input.Type.Trim();

        var duplicateExists =
            await db.JobTitles.AnyAsync(
                x =>
                    x.Id != id &&
                    x.DepartmentId ==
                    input.DepartmentId &&
                    x.Name ==
                    normalizedName,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outro cargo com este nome no departamento informado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    jobTitle.DepartmentId,
                    jobTitle.Name,
                    jobTitle.Level,
                    jobTitle.Type,
                    jobTitle.CanApproveAccess,
                    jobTitle.IsAuditCritical
                }
            );

        jobTitle.Update(
            input.DepartmentId,
            normalizedName,
            normalizedLevel,
            normalizedType,
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    jobTitle.DepartmentId,
                    jobTitle.Name,
                    jobTitle.Level,
                    jobTitle.Type,
                    jobTitle.CanApproveAccess,
                    jobTitle.IsAuditCritical
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,
                "UPDATE_JOB_TITLE",
                nameof(JobTitle),
                jobTitle.Id.ToString(),
                previousData,
                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                jobTitle.Id,
                jobTitle.DepartmentId,
                jobTitle.Name,
                jobTitle.Level,
                jobTitle.Type,
                jobTitle.CanApproveAccess,
                jobTitle.IsAuditCritical
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// SISTEMAS / RECURSOS - LISTAGEM
// ======================================================
//

api.MapGet(
    "/assets",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var assets =
            await db.Assets
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(
                    x => new
                    {
                        x.Id,
                        x.Name,
                        x.Description,

                        Kind =
                            (int)x.Kind,

                        KindName =
                            x.Kind.ToString(),

                        Origin =
                            (int)x.Origin,

                        OriginName =
                            x.Origin.ToString(),

                        Criticality =
                            (int)x.Criticality,

                        CriticalityName =
                            x.Criticality.ToString(),

                        x.Environment,
                        x.OwnerUserId,
                        x.IsActive
                    }
                )
                .ToListAsync(ct);

        return Results.Ok(
            assets
        );
    }
);

//
// ======================================================
// CRIAR SISTEMA / RECURSO
// ======================================================
//

api.MapPost(
    "/assets",
    async (
        CreateAssetRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do sistema ou recurso é obrigatório."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AssetKind),
                input.Kind
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Tipo de ativo inválido."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AssetOrigin),
                input.Origin
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Origem do ativo inválida."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Criticality
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Criticidade inválida."
                }
            );
        }

        var normalizedName =
            input.Name.Trim();

        var duplicateExists =
            await db.Assets.AnyAsync(
                x =>
                    x.Name ==
                    normalizedName,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe um sistema ou recurso com este nome."
                }
            );
        }

        var asset =
            new ManagedAsset(
                normalizedName,
                input.Kind,
                input.Origin,
                input.Criticality
            );

        db.Assets.Add(
            asset
        );

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "CREATE_ASSET",

                nameof(ManagedAsset),

                asset.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        asset.Name,

                        Kind =
                            asset.Kind.ToString(),

                        Origin =
                            asset.Origin.ToString(),

                        Criticality =
                            asset.Criticality.ToString(),

                        asset.Environment,
                        asset.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/assets/{asset.Id}",
            new
            {
                asset.Id,
                asset.Name,

                Kind =
                    asset.Kind.ToString(),

                Origin =
                    asset.Origin.ToString(),

                Criticality =
                    asset.Criticality.ToString(),

                asset.Environment,
                asset.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR SISTEMA / RECURSO
// ======================================================
//

api.MapPut(
    "/assets/{id:guid}",
    async (
        Guid id,
        UpdateAssetRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var asset =
            await db.Assets
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do sistema ou recurso é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Environment
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O ambiente é obrigatório."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AssetKind),
                input.Kind
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Tipo de ativo inválido."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AssetOrigin),
                input.Origin
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Origem do ativo inválida."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Criticality
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Criticidade inválida."
                }
            );
        }

        var normalizedName =
            input.Name.Trim();

        var duplicateExists =
            await db.Assets.AnyAsync(
                x =>
                    x.Id != id &&
                    x.Name ==
                    normalizedName,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outro sistema ou recurso com este nome."
                }
            );
        }

        if (
            input.OwnerUserId.HasValue
        )
        {
            var ownerExists =
                await db.UserAccounts.AnyAsync(
                    x =>
                        x.Id ==
                        input.OwnerUserId.Value,
                    ct
                );

            if (!ownerExists)
            {
                return Results.BadRequest(
                    new
                    {
                        message =
                            "O responsável informado não existe."
                    }
                );
            }
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    asset.Name,
                    asset.Description,

                    Kind =
                        asset.Kind.ToString(),

                    Origin =
                        asset.Origin.ToString(),

                    Criticality =
                        asset.Criticality.ToString(),

                    asset.Environment,
                    asset.OwnerUserId,
                    asset.IsActive
                }
            );

        asset.Update(
            normalizedName,
            input.Kind,
            input.Origin,
            input.Criticality,
            input.Environment,
            actor
        );

        asset.SetDescription(
            input.Description,
            actor
        );

        asset.SetOwner(
            input.OwnerUserId,
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    asset.Name,
                    asset.Description,

                    Kind =
                        asset.Kind.ToString(),

                    Origin =
                        asset.Origin.ToString(),

                    Criticality =
                        asset.Criticality.ToString(),

                    asset.Environment,
                    asset.OwnerUserId,
                    asset.IsActive
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "UPDATE_ASSET",

                nameof(ManagedAsset),

                asset.Id.ToString(),

                previousData,

                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                asset.Id,
                asset.Name,
                asset.Description,

                Kind =
                    (int)asset.Kind,

                KindName =
                    asset.Kind.ToString(),

                Origin =
                    (int)asset.Origin,

                OriginName =
                    asset.Origin.ToString(),

                Criticality =
                    (int)asset.Criticality,

                CriticalityName =
                    asset.Criticality.ToString(),

                asset.Environment,
                asset.OwnerUserId,
                asset.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// ATIVAR SISTEMA / RECURSO
// ======================================================
//

api.MapPatch(
    "/assets/{id:guid}/activate",
    async (
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var asset =
            await db.Assets
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            asset.IsActive;

        asset.Activate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "ACTIVATE_ASSET",

                nameof(ManagedAsset),

                asset.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        asset.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                asset.Id,
                asset.Name,
                asset.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// INATIVAR SISTEMA / RECURSO
// ======================================================
//

api.MapPatch(
    "/assets/{id:guid}/deactivate",
    async (
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var asset =
            await db.Assets
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        var hasActiveAccesses =
            await db.UserAccesses.AnyAsync(
                x =>
                    x.AssetId == id &&
                    x.IsActive,
                ct
            );

        if (hasActiveAccesses)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível inativar este sistema ou recurso enquanto existirem acessos ativos vinculados a ele."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            asset.IsActive;

        asset.Deactivate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "DEACTIVATE_ASSET",

                nameof(ManagedAsset),

                asset.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        asset.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                asset.Id,
                asset.Name,
                asset.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// PERMISSÕES - LISTAGEM POR SISTEMA / RECURSO
// ======================================================
//

api.MapGet(
    "/assets/{assetId:guid}/permissions",
    async (
        Guid assetId,
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var assetExists =
            await db.Assets.AnyAsync(
                x =>
                    x.Id == assetId,
                ct
            );

        if (!assetExists)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        var permissions =
            await db.Permissions
                .AsNoTracking()
                .Where(
                    x =>
                        x.AssetId ==
                        assetId
                )
                .OrderBy(
                    x =>
                        x.Category
                )
                .ThenBy(
                    x =>
                        x.Name
                )
                .Select(
                    x => new
                    {
                        x.Id,
                        x.AssetId,
                        x.Code,
                        x.Name,
                        x.Category,

                        Risk =
                            (int)x.Risk,

                        RiskName =
                            x.Risk.ToString(),

                        x.IsActive
                    }
                )
                .ToListAsync(ct);

        return Results.Ok(
            permissions
        );
    }
);

//
// ======================================================
// CRIAR PERMISSÃO
// ======================================================
//

api.MapPost(
    "/assets/{assetId:guid}/permissions",
    async (
        Guid assetId,
        CreatePermissionRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var asset =
            await db.Assets
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == assetId,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        if (
            !asset.IsActive
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível cadastrar permissões em um sistema ou recurso inativo."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Code
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O código da permissão é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome da permissão é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Category
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A categoria da permissão é obrigatória."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Risk
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O risco da permissão é inválido."
                }
            );
        }

        var normalizedCode =
            input.Code
                .Trim()
                .ToUpperInvariant();

        var duplicateExists =
            await db.Permissions.AnyAsync(
                x =>
                    x.AssetId == assetId &&
                    x.Code == normalizedCode,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe uma permissão com este código neste sistema ou recurso."
                }
            );
        }

        var permission =
            new Permission(
                assetId,
                normalizedCode,
                input.Name,
                input.Category,
                input.Risk
            );

        db.Permissions.Add(
            permission
        );

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "CREATE_PERMISSION",

                nameof(Permission),

                permission.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        permission.AssetId,
                        permission.Code,
                        permission.Name,
                        permission.Category,

                        Risk =
                            permission.Risk.ToString(),

                        permission.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/assets/{assetId}/permissions/{permission.Id}",
            new
            {
                permission.Id,
                permission.AssetId,
                permission.Code,
                permission.Name,
                permission.Category,

                Risk =
                    (int)permission.Risk,

                RiskName =
                    permission.Risk.ToString(),

                permission.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR PERMISSÃO
// ======================================================
//

api.MapPut(
    "/assets/{assetId:guid}/permissions/{id:guid}",
    async (
        Guid assetId,
        Guid id,
        UpdatePermissionRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var permission =
            await db.Permissions
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id &&
                        x.AssetId == assetId,
                    ct
                );

        if (permission is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Permissão não encontrada."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Code
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O código da permissão é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome da permissão é obrigatório."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Category
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A categoria da permissão é obrigatória."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Risk
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O risco da permissão é inválido."
                }
            );
        }

        var normalizedCode =
            input.Code
                .Trim()
                .ToUpperInvariant();

        var duplicateExists =
            await db.Permissions.AnyAsync(
                x =>
                    x.Id != id &&
                    x.AssetId == assetId &&
                    x.Code == normalizedCode,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outra permissão com este código neste sistema ou recurso."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    permission.AssetId,
                    permission.Code,
                    permission.Name,
                    permission.Category,

                    Risk =
                        permission.Risk.ToString(),

                    permission.IsActive
                }
            );

        permission.Update(
            normalizedCode,
            input.Name,
            input.Category,
            input.Risk,
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    permission.AssetId,
                    permission.Code,
                    permission.Name,
                    permission.Category,

                    Risk =
                        permission.Risk.ToString(),

                    permission.IsActive
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "UPDATE_PERMISSION",

                nameof(Permission),

                permission.Id.ToString(),

                previousData,

                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                permission.Id,
                permission.AssetId,
                permission.Code,
                permission.Name,
                permission.Category,

                Risk =
                    (int)permission.Risk,

                RiskName =
                    permission.Risk.ToString(),

                permission.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// ATIVAR PERMISSÃO
// ======================================================
//

api.MapPatch(
    "/assets/{assetId:guid}/permissions/{id:guid}/activate",
    async (
        Guid assetId,
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var permission =
            await db.Permissions
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id &&
                        x.AssetId == assetId,
                    ct
                );

        if (permission is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Permissão não encontrada."
                }
            );
        }

        var assetIsActive =
            await db.Assets.AnyAsync(
                x =>
                    x.Id == assetId &&
                    x.IsActive,
                ct
            );

        if (!assetIsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível ativar uma permissão de um sistema ou recurso inativo."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            permission.IsActive;

        permission.Activate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "ACTIVATE_PERMISSION",

                nameof(Permission),

                permission.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        permission.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                permission.Id,
                permission.Code,
                permission.Name,
                permission.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// INATIVAR PERMISSÃO
// ======================================================
//

api.MapPatch(
    "/assets/{assetId:guid}/permissions/{id:guid}/deactivate",
    async (
        Guid assetId,
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var permission =
            await db.Permissions
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id &&
                        x.AssetId == assetId,
                    ct
                );

        if (permission is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Permissão não encontrada."
                }
            );
        }

        //
        // Verifica se a permissão está vinculada
        // a algum perfil de acesso ativo.
        //
        var usedByActiveProfile =
            await (
                from profilePermission
                    in db.ProfilePermissions.AsNoTracking()

                join profile
                    in db.AccessProfiles.AsNoTracking()
                    on profilePermission.ProfileId
                    equals profile.Id

                where
                    profilePermission.PermissionId == id
                    &&
                    profile.IsActive

                select profilePermission
            )
            .AnyAsync(ct);

        if (usedByActiveProfile)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível inativar esta permissão porque ela está vinculada a um perfil de acesso ativo."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            permission.IsActive;

        permission.Deactivate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "DEACTIVATE_PERMISSION",

                nameof(Permission),

                permission.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        permission.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                permission.Id,
                permission.Code,
                permission.Name,
                permission.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// PERFIS DE ACESSO - LISTAGEM
// ======================================================
//

api.MapGet(
    "/access-profiles",
    async (
        Guid? assetId,
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var query =
            db.AccessProfiles
                .AsNoTracking()
                .AsQueryable();

        if (assetId.HasValue)
        {
            query =
                query.Where(
                    x =>
                        x.AssetId ==
                        assetId.Value
                );
        }

        var profiles =
            await query
                .OrderBy(
                    x =>
                        x.Name
                )
                .ToListAsync(ct);

        if (profiles.Count == 0)
        {
            return Results.Ok(
                Array.Empty<object>()
            );
        }

        var assetIds =
            profiles
                .Select(
                    x =>
                        x.AssetId
                )
                .Distinct()
                .ToArray();

        var assets =
            await db.Assets
                .AsNoTracking()
                .Where(
                    x =>
                        assetIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x => new
                    {
                        x.Id,
                        x.Name
                    }
                )
                .ToListAsync(ct);

        var profileIds =
            profiles
                .Select(
                    x =>
                        x.Id
                )
                .ToArray();

        var profilePermissions =
            await db.ProfilePermissions
                .AsNoTracking()
                .Where(
                    x =>
                        profileIds.Contains(
                            x.ProfileId
                        )
                )
                .ToListAsync(ct);

        var result =
            profiles
                .Select(
                    profile =>
                    {
                        var assetName =
                            assets
                                .Where(
                                    x =>
                                        x.Id ==
                                        profile.AssetId
                                )
                                .Select(
                                    x =>
                                        x.Name
                                )
                                .FirstOrDefault()
                            ?? "Não encontrado";

                        var permissionIds =
                            profilePermissions
                                .Where(
                                    x =>
                                        x.ProfileId ==
                                        profile.Id
                                )
                                .Select(
                                    x =>
                                        x.PermissionId
                                )
                                .ToArray();

                        return new
                        {
                            profile.Id,
                            profile.AssetId,

                            Asset =
                                assetName,

                            profile.Name,

                            Kind =
                                (int)profile.Kind,

                            KindName =
                                profile.Kind.ToString(),

                            Criticality =
                                (int)profile.Criticality,

                            CriticalityName =
                                profile.Criticality.ToString(),

                            profile.ReviewPeriodDays,
                            profile.IsActive,

                            PermissionIds =
                                permissionIds,

                            PermissionCount =
                                permissionIds.Length
                        };
                    }
                )
                .ToList();

        return Results.Ok(
            result
        );
    }
);

//
// ======================================================
// CRIAR PERFIL DE ACESSO
// ======================================================
//

api.MapPost(
    "/access-profiles",
    async (
        CreateAccessProfileRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do perfil de acesso é obrigatório."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AccessProfileKind),
                input.Kind
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O tipo do perfil de acesso é inválido."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Criticality
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A criticidade do perfil de acesso é inválida."
                }
            );
        }

        if (
            input.ReviewPeriodDays <= 0
            ||
            input.ReviewPeriodDays > 3650
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O período de revisão deve estar entre 1 e 3650 dias."
                }
            );
        }

        var asset =
            await db.Assets
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        input.AssetId,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Sistema ou recurso não encontrado."
                }
            );
        }

        if (!asset.IsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível cadastrar um perfil de acesso em um sistema ou recurso inativo."
                }
            );
        }

        var normalizedName =
            input.Name.Trim();

        var duplicateExists =
            await db.AccessProfiles.AnyAsync(
                x =>
                    x.AssetId ==
                    input.AssetId
                    &&
                    x.Name ==
                    normalizedName,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe um perfil de acesso com este nome neste sistema ou recurso."
                }
            );
        }

        var permissionIds =
            (input.PermissionIds ?? [])
                .Distinct()
                .ToArray();

        if (permissionIds.Length == 0)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Selecione pelo menos uma permissão para o perfil de acesso."
                }
            );
        }

        if (
            permissionIds.Any(
                x =>
                    x == Guid.Empty
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Existe uma permissão inválida na seleção."
                }
            );
        }

        var validPermissions =
            await db.Permissions
                .AsNoTracking()
                .Where(
                    x =>
                        x.AssetId ==
                        input.AssetId
                        &&
                        x.IsActive
                        &&
                        permissionIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x =>
                        x.Id
                )
                .ToListAsync(ct);

        if (
            validPermissions.Count !=
            permissionIds.Length
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Uma ou mais permissões não existem, estão inativas ou não pertencem ao sistema ou recurso selecionado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var profile =
            new AccessProfile(
                input.AssetId,
                normalizedName,
                input.Kind,
                input.Criticality
            );

        profile.SetReviewPeriod(
            input.ReviewPeriodDays,
            actor
        );

        db.AccessProfiles.Add(
            profile
        );

        foreach (
            var permissionId
            in permissionIds
        )
        {
            db.ProfilePermissions.Add(
                new ProfilePermission(
                    profile.Id,
                    permissionId
                )
            );
        }

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "CREATE_ACCESS_PROFILE",

                nameof(AccessProfile),

                profile.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        profile.AssetId,
                        profile.Name,

                        Kind =
                            profile.Kind.ToString(),

                        Criticality =
                            profile.Criticality.ToString(),

                        profile.ReviewPeriodDays,
                        profile.IsActive,

                        PermissionIds =
                            permissionIds
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Created(
            $"/api/v1/access-profiles/{profile.Id}",
            new
            {
                profile.Id,
                profile.AssetId,

                Asset =
                    asset.Name,

                profile.Name,

                Kind =
                    (int)profile.Kind,

                KindName =
                    profile.Kind.ToString(),

                Criticality =
                    (int)profile.Criticality,

                CriticalityName =
                    profile.Criticality.ToString(),

                profile.ReviewPeriodDays,
                profile.IsActive,

                PermissionIds =
                    permissionIds
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// EDITAR PERFIL DE ACESSO
// ======================================================
//

api.MapPut(
    "/access-profiles/{id:guid}",
    async (
        Guid id,
        UpdateAccessProfileRequest input,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var profile =
            await db.AccessProfiles
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (profile is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Perfil de acesso não encontrado."
                }
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                input.Name
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O nome do perfil de acesso é obrigatório."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.AccessProfileKind),
                input.Kind
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O tipo do perfil de acesso é inválido."
                }
            );
        }

        if (
            !Enum.IsDefined(
                typeof(SGA.Domain.Enums.Criticality),
                input.Criticality
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "A criticidade do perfil de acesso é inválida."
                }
            );
        }

        if (
            input.ReviewPeriodDays <= 0
            ||
            input.ReviewPeriodDays > 3650
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O período de revisão deve estar entre 1 e 3650 dias."
                }
            );
        }

        var asset =
            await db.Assets
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        profile.AssetId,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "O sistema ou recurso vinculado ao perfil não foi encontrado."
                }
            );
        }

        if (!asset.IsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível editar um perfil de acesso de um sistema ou recurso inativo."
                }
            );
        }

        var normalizedName =
            input.Name.Trim();

        var duplicateExists =
            await db.AccessProfiles.AnyAsync(
                x =>
                    x.Id != id
                    &&
                    x.AssetId ==
                    profile.AssetId
                    &&
                    x.Name ==
                    normalizedName,
                ct
            );

        if (duplicateExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Já existe outro perfil de acesso com este nome neste sistema ou recurso."
                }
            );
        }

        var permissionIds =
            (input.PermissionIds ?? [])
                .Distinct()
                .ToArray();

        if (permissionIds.Length == 0)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Selecione pelo menos uma permissão para o perfil de acesso."
                }
            );
        }

        if (
            permissionIds.Any(
                x =>
                    x == Guid.Empty
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Existe uma permissão inválida na seleção."
                }
            );
        }

        var validPermissions =
            await db.Permissions
                .AsNoTracking()
                .Where(
                    x =>
                        x.AssetId ==
                        profile.AssetId
                        &&
                        x.IsActive
                        &&
                        permissionIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x =>
                        x.Id
                )
                .ToListAsync(ct);

        if (
            validPermissions.Count !=
            permissionIds.Length
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "Uma ou mais permissões não existem, estão inativas ou não pertencem ao sistema ou recurso do perfil."
                }
            );
        }

        var existingProfilePermissions =
            await db.ProfilePermissions
                .Where(
                    x =>
                        x.ProfileId == id
                )
                .ToListAsync(ct);

        var previousPermissionIds =
            existingProfilePermissions
                .Select(
                    x =>
                        x.PermissionId
                )
                .ToArray();

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    profile.AssetId,
                    profile.Name,

                    Kind =
                        profile.Kind.ToString(),

                    Criticality =
                        profile.Criticality.ToString(),

                    profile.ReviewPeriodDays,
                    profile.IsActive,

                    PermissionIds =
                        previousPermissionIds
                }
            );

        profile.Update(
            normalizedName,
            input.Kind,
            input.Criticality,
            input.ReviewPeriodDays,
            actor
        );

        db.ProfilePermissions.RemoveRange(
            existingProfilePermissions
        );

        foreach (
            var permissionId
            in permissionIds
        )
        {
            db.ProfilePermissions.Add(
                new ProfilePermission(
                    profile.Id,
                    permissionId
                )
            );
        }

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    profile.AssetId,
                    profile.Name,

                    Kind =
                        profile.Kind.ToString(),

                    Criticality =
                        profile.Criticality.ToString(),

                    profile.ReviewPeriodDays,
                    profile.IsActive,

                    PermissionIds =
                        permissionIds
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "UPDATE_ACCESS_PROFILE",

                nameof(AccessProfile),

                profile.Id.ToString(),

                previousData,

                newData
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                profile.Id,
                profile.AssetId,

                Asset =
                    asset.Name,

                profile.Name,

                Kind =
                    (int)profile.Kind,

                KindName =
                    profile.Kind.ToString(),

                Criticality =
                    (int)profile.Criticality,

                CriticalityName =
                    profile.Criticality.ToString(),

                profile.ReviewPeriodDays,
                profile.IsActive,

                PermissionIds =
                    permissionIds,

                PermissionCount =
                    permissionIds.Length
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// ATIVAR PERFIL DE ACESSO
// ======================================================
//

api.MapPatch(
    "/access-profiles/{id:guid}/activate",
    async (
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var profile =
            await db.AccessProfiles
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (profile is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Perfil de acesso não encontrado."
                }
            );
        }

        var assetIsActive =
            await db.Assets.AnyAsync(
                x =>
                    x.Id ==
                    profile.AssetId
                    &&
                    x.IsActive,
                ct
            );

        if (!assetIsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível ativar um perfil de acesso de um sistema ou recurso inativo."
                }
            );
        }

        var permissionIds =
            await db.ProfilePermissions
                .AsNoTracking()
                .Where(
                    x =>
                        x.ProfileId == id
                )
                .Select(
                    x =>
                        x.PermissionId
                )
                .ToListAsync(ct);

        if (permissionIds.Count == 0)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível ativar um perfil de acesso sem permissões."
                }
            );
        }

        var activePermissionCount =
            await db.Permissions.CountAsync(
                x =>
                    x.AssetId ==
                    profile.AssetId
                    &&
                    x.IsActive
                    &&
                    permissionIds.Contains(
                        x.Id
                    ),
                ct
            );

        if (
            activePermissionCount !=
            permissionIds.Count
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível ativar o perfil porque uma ou mais permissões vinculadas estão inativas ou inválidas."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            profile.IsActive;

        profile.Activate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "ACTIVATE_ACCESS_PROFILE",

                nameof(AccessProfile),

                profile.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        profile.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                profile.Id,
                profile.Name,
                profile.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// INATIVAR PERFIL DE ACESSO
// ======================================================
//

api.MapPatch(
    "/access-profiles/{id:guid}/deactivate",
    async (
        Guid id,
        ISgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var profile =
            await db.AccessProfiles
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (profile is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Perfil de acesso não encontrado."
                }
            );
        }

        var hasActiveAccesses =
            await db.UserAccesses.AnyAsync(
                x =>
                    x.ProfileId == id
                    &&
                    x.IsActive,
                ct
            );

        if (hasActiveAccesses)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Não é possível inativar este perfil de acesso enquanto existirem acessos ativos vinculados a ele."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            profile.IsActive;

        profile.Deactivate(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "DEACTIVATE_ACCESS_PROFILE",

                nameof(AccessProfile),

                profile.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        IsActive =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        profile.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);

        return Results.Ok(
            new
            {
                profile.Id,
                profile.Name,
                profile.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessModule");

//
// ======================================================
// SOLICITAÇÕES DE ACESSO
// ======================================================
//

//
// ======================================================
// LISTAR SOLICITAÇÕES DE ACESSO
// ======================================================
//

api.MapGet(
    "/access-requests",
    async (
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var requests =
            await db.AccessRequests
                .AsNoTracking()
                .OrderByDescending(
                    x =>
                        x.StartDate
                )
                .ThenBy(
                    x =>
                        x.Id
                )
                .ToListAsync(ct);

        if (requests.Count == 0)
        {
            return Results.Ok(
                Array.Empty<object>()
            );
        }

        var userIds =
            requests
                .SelectMany(
                    x => new[]
                    {
                        x.RequesterUserId,
                        x.TargetUserId
                    }
                )
                .Distinct()
                .ToArray();

        var users =
            await db.UserAccounts
                .AsNoTracking()
                .Where(
                    x =>
                        userIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x => new
                    {
                        x.Id,
                        x.FullName,
                        x.CorporateEmail,
                        x.DepartmentId
                    }
                )
                .ToListAsync(ct);

        var assetIds =
            requests
                .Select(
                    x =>
                        x.AssetId
                )
                .Distinct()
                .ToArray();

        var assets =
            await db.Assets
                .AsNoTracking()
                .Where(
                    x =>
                        assetIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x => new
                    {
                        x.Id,
                        x.Name
                    }
                )
                .ToListAsync(ct);

        var profileIds =
            requests
                .Select(
                    x =>
                        x.ProfileId
                )
                .Distinct()
                .ToArray();

        var profiles =
            await db.AccessProfiles
                .AsNoTracking()
                .Where(
                    x =>
                        profileIds.Contains(
                            x.Id
                        )
                )
                .Select(
                    x => new
                    {
                        x.Id,
                        x.Name
                    }
                )
                .ToListAsync(ct);

        var viewerId=Guid.TryParse(http.User.FindFirst("user_account_id")?.Value,out var accountId)?accountId:Guid.Empty;
        var coordinatorDepartments=await db.Departments.AsNoTracking().Where(d=>d.IsActive&&d.ManagerUserId==viewerId).Select(d=>d.Id).ToListAsync(ct);
        var linkedRequests=await (from item in db.TicketAccessItems.AsNoTracking() join plan in db.TicketAccessPlans.AsNoTracking() on item.PlanId equals plan.Id select new{item.AccessRequestId,plan.TicketId}).ToDictionaryAsync(x=>x.AccessRequestId,x=>x.TicketId,ct);
        var result =
            requests
                .Select(
                    request =>
                    {
                        var requester =
                            users.FirstOrDefault(
                                x =>
                                    x.Id ==
                                    request.RequesterUserId
                            );

                        var targetUser =
                            users.FirstOrDefault(
                                x =>
                                    x.Id ==
                                    request.TargetUserId
                            );

                        var asset =
                            assets.FirstOrDefault(
                                x =>
                                    x.Id ==
                                    request.AssetId
                            );

                        var profile =
                            profiles.FirstOrDefault(
                                x =>
                                    x.Id ==
                                    request.ProfileId
                            );

                        return new
                        {
                            request.Id,
                            TicketId=linkedRequests.TryGetValue(request.Id,out var linkedTicket)?(Guid?)linkedTicket:null,
                            CanApprove=targetUser!=null&&coordinatorDepartments.Contains(targetUser.DepartmentId)&&!linkedRequests.ContainsKey(request.Id),

                            request.RequesterUserId,

                            RequesterName =
                                requester?.FullName
                                ?? "Não encontrado",

                            RequesterEmail =
                                requester?.CorporateEmail
                                ?? "",

                            request.TargetUserId,

                            TargetUserName =
                                targetUser?.FullName
                                ?? "Não encontrado",

                            TargetUserEmail =
                                targetUser?.CorporateEmail
                                ?? "",

                            request.AssetId,

                            Asset =
                                asset?.Name
                                ?? "Não encontrado",

                            request.ProfileId,

                            Profile =
                                profile?.Name
                                ?? "Não encontrado",

                            request.Scope,
                            request.Environment,
                            request.Justification,
                            request.RenewalOfUserAccessId,
                            request.RenewalPreviousEndDate,
                            request.StartDate,
                            request.EndDate,

                            Status =
                                (int)request.Status,

                            StatusName =
                                request.Status.ToString()
                        };
                    }
                )
                .ToArray();

        return Results.Ok(
            result
        );
    }
)
.RequireAuthorization("AccessManager");

api.MapPost(
    "/access-requests",
    async (
        CreateAccessRequest input,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        var request =
            new AccessRequest(
                input.RequesterUserId,
                input.TargetUserId,
                input.AssetId,
                input.ProfileId,
                input.Scope,
                input.Environment,
                input.Justification,
                input.StartDate,
                input.EndDate
            );

        await using var createRequestTransaction = await db.Database.BeginTransactionAsync(ct);
        var requestTarget = await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {request.TargetUserId} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        if (requestTarget == null || requestTarget.Status != SGA.Domain.Enums.UserStatus.Active)
            return Results.Conflict(new { message = "O usuário que receberá o acesso precisa estar ativo." });

        db.AccessRequests.Add(
            request
        );

        db.AuditEvents.Add(
            new AuditEvent(
                http.User.Identity?.Name
                    ?? "unknown",

                "CREATE_REQUEST",

                nameof(AccessRequest),

                request.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    input
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await createRequestTransaction.CommitAsync(ct);

        return Results.Created(
            $"/api/v1/access-requests/{request.Id}",
            new
            {
                request.Id,

                Status =
                    request.Status.ToString()
            }
        );
    }
)
.RequireAuthorization("AccessManager");


//
// ======================================================
// APROVAR SOLICITAÇÃO DE ACESSO
// ======================================================
//

api.MapPost(
    "/access-requests/{id:guid}/approve",
    async (
        Guid id,
        AccessRequestDecisionRequest input,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        await using var requestTransaction = await db.Database.BeginTransactionAsync(ct);
        if(await db.TicketAccessItems.AnyAsync(x=>x.AccessRequestId==id,ct))return Results.Conflict(new{message="Esta solicitação pertence a um chamado de liberação. Utilize a aprovação e o provisionamento no chamado."});
        var request =
            await db.AccessRequests
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (request is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Solicitação de acesso não encontrada."
                }
            );
        }

        await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {request.TargetUserId} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        await db.Entry(request).ReloadAsync(ct);

        if (
            request.Status !=
            SGA.Domain.Enums.AccessRequestStatus.PendingApproval
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Somente solicitações pendentes podem ser aprovadas."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var identityEmail =
            http.User.FindFirst("email")?.Value
            ??
            http.User.FindFirst("preferred_username")?.Value
            ??
            actor;

        var approver =
            await db.UserAccounts
                .SingleOrDefaultAsync(
                    x =>
                        x.CorporateEmail ==
                        identityEmail,
                    ct
                );

        if (approver is null)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O usuário autenticado não foi localizado no cadastro do SGA."
                }
            );
        }

        if (
            approver.Status !=
            SGA.Domain.Enums.UserStatus.Active
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O usuário autenticado está inativo e não pode aprovar solicitações."
                }
            );
        }

        var approvalTarget=await db.UserAccounts.AsNoTracking().SingleAsync(x=>x.Id==request.TargetUserId,ct);
        var approvalDepartment=await db.Departments.FromSqlInterpolated($"SELECT * FROM sga.departments WHERE \"Id\"={approvalTarget.DepartmentId} FOR UPDATE").SingleAsync(ct);
        if(!approvalDepartment.IsActive||approvalDepartment.ManagerUserId!=approver.Id)return Results.Forbid();

        var previousStatus =
            request.Status.ToString();

        var approval =
            new AccessApproval(
                request.Id,
                approver.Id,
                "AccessManager"
            );

        approval.Approve(
            input.Comment,
            actor
        );

        try { await TicketAccessEndpoints.LicenseLock(db,ct); await TicketAccessEndpoints.EnsureCapacity(db,request.AssetId,request.TargetUserId,ct); } catch(ArgumentException e) { return Results.Conflict(new{message=e.Message}); }
        request.MarkApproved(
            actor
        );

        db.AccessApprovals.Add(
            approval
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "APPROVE_ACCESS_REQUEST",

                nameof(AccessRequest),

                request.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            request.Status.ToString(),

                        ApprovalId =
                            approval.Id,

                        ApproverUserId =
                            approver.Id,

                        Decision =
                            approval.Decision.ToString(),

                        approval.Stage,
                        approval.Comment
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await requestTransaction.CommitAsync(ct);

        return Results.Ok(
            new
            {
                request.Id,

                Status =
                    request.Status.ToString(),

                ApprovalId =
                    approval.Id,

                ApproverUserId =
                    approver.Id,

                Decision =
                    approval.Decision.ToString(),

                approval.Stage,
                approval.Comment
            }
        );
    }
)
.RequireAuthorization("AccessManager");

//
// ======================================================
// REJEITAR SOLICITAÇÃO DE ACESSO
// ======================================================
//

api.MapPost(
    "/access-requests/{id:guid}/reject",
    async (
        Guid id,
        AccessRequestDecisionRequest input,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        if (
            string.IsNullOrWhiteSpace(
                input.Comment
            )
        )
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O motivo da rejeição é obrigatório."
                }
            );
        }

        await using var requestTransaction = await db.Database.BeginTransactionAsync(ct);
        if(await db.TicketAccessItems.AnyAsync(x=>x.AccessRequestId==id,ct))return Results.Conflict(new{message="Esta solicitação pertence a um chamado de liberação. Utilize a aprovação e o provisionamento no chamado."});
        var request =
            await db.AccessRequests
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (request is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Solicitação de acesso não encontrada."
                }
            );
        }

        await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {request.TargetUserId} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        await db.Entry(request).ReloadAsync(ct);

        if (
            request.Status !=
            SGA.Domain.Enums.AccessRequestStatus.PendingApproval
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Somente solicitações pendentes podem ser rejeitadas."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var identityEmail =
            http.User.FindFirst("email")?.Value
            ??
            http.User.FindFirst("preferred_username")?.Value
            ??
            actor;

        var approver =
            await db.UserAccounts
                .SingleOrDefaultAsync(
                    x =>
                        x.CorporateEmail ==
                        identityEmail,
                    ct
                );

        if (approver is null)
        {
            return Results.BadRequest(
                new
                {
                    message =
                        "O usuário autenticado não foi localizado no cadastro do SGA."
                }
            );
        }

        if (
            approver.Status !=
            SGA.Domain.Enums.UserStatus.Active
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O usuário autenticado está inativo e não pode rejeitar solicitações."
                }
            );
        }

        var previousStatus =
            request.Status.ToString();

        var approval =
            new AccessApproval(
                request.Id,
                approver.Id,
                "AccessManager"
            );

        approval.Reject(
            input.Comment,
            actor
        );

        request.MarkRejected(
            actor
        );

        db.AccessApprovals.Add(
            approval
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "REJECT_ACCESS_REQUEST",

                nameof(AccessRequest),

                request.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            request.Status.ToString(),

                        ApprovalId =
                            approval.Id,

                        ApproverUserId =
                            approver.Id,

                        Decision =
                            approval.Decision.ToString(),

                        approval.Stage,
                        approval.Comment
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await requestTransaction.CommitAsync(ct);

        return Results.Ok(
            new
            {
                request.Id,

                Status =
                    request.Status.ToString(),

                ApprovalId =
                    approval.Id,

                ApproverUserId =
                    approver.Id,

                Decision =
                    approval.Decision.ToString(),

                approval.Stage,
                approval.Comment
            }
        );
    }
)
.RequireAuthorization("AccessManager");


//
// ======================================================
// PROVISIONAR SOLICITAÇÃO DE ACESSO
// ======================================================
//

api.MapPost(
    "/access-requests/{id:guid}/provision",
    async (
        Guid id,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        await using var provisionTransaction = await db.Database.BeginTransactionAsync(ct);
        if(await db.TicketAccessItems.AnyAsync(x=>x.AccessRequestId==id,ct))return Results.Conflict(new{message="Esta solicitação pertence a um chamado de liberação. Utilize a aprovação e o provisionamento no chamado."});
        var request =
            await db.AccessRequests
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (request is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Solicitação de acesso não encontrada."
                }
            );
        }

        if (
            request.Status !=
            SGA.Domain.Enums.AccessRequestStatus.Approved
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Somente solicitações aprovadas podem ser provisionadas."
                }
            );
        }

        var targetUser =
            await db.UserAccounts
                .FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\" = {request.TargetUserId} FOR UPDATE")
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        request.TargetUserId,
                    ct
                );

        await db.Entry(request).ReloadAsync(ct);
        if (request.Status != SGA.Domain.Enums.AccessRequestStatus.Approved)
            return Results.Conflict(new { message = "A solicitação foi alterada. Atualize a tela." });

        if (targetUser is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "O usuário que receberá o acesso não foi encontrado."
                }
            );
        }

        if (
            targetUser.Status !=
            SGA.Domain.Enums.UserStatus.Active
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O usuário que receberá o acesso precisa estar ativo."
                }
            );
        }

        var asset =
            await db.Assets
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        request.AssetId,
                    ct
                );

        if (asset is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "O sistema ou recurso da solicitação não foi encontrado."
                }
            );
        }

        if (!asset.IsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O sistema ou recurso da solicitação está inativo."
                }
            );
        }

        var profile =
            await db.AccessProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x =>
                        x.Id ==
                        request.ProfileId,
                    ct
                );

        if (profile is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "O perfil de acesso da solicitação não foi encontrado."
                }
            );
        }

        if (
            profile.AssetId !=
            request.AssetId
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O perfil de acesso não pertence ao sistema ou recurso da solicitação."
                }
            );
        }

        if (!profile.IsActive)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O perfil de acesso da solicitação está inativo."
                }
            );
        }

        var permissionIds =
            await db.ProfilePermissions
                .AsNoTracking()
                .Where(
                    x =>
                        x.ProfileId ==
                        request.ProfileId
                )
                .Select(
                    x =>
                        x.PermissionId
                )
                .ToListAsync(ct);

        if (permissionIds.Count == 0)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O perfil de acesso não possui permissões vinculadas."
                }
            );
        }

        var activePermissionCount =
            await db.Permissions
                .AsNoTracking()
                .CountAsync(
                    x =>
                        x.AssetId ==
                        request.AssetId
                        &&
                        x.IsActive
                        &&
                        permissionIds.Contains(
                            x.Id
                        ),
                    ct
                );

        if (
            activePermissionCount !=
            permissionIds.Count
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Uma ou mais permissões do perfil estão inativas ou inválidas."
                }
            );
        }

        var today =
            DateOnly.FromDateTime(
                DateTime.UtcNow.AddHours(-3)
            );

        if (
            request.StartDate >
            today
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "A solicitação ainda não atingiu a data de início do acesso."
                }
            );
        }

        if (
            request.EndDate.HasValue
            &&
            request.EndDate.Value <
            today
        )
        {
            return Results.Conflict(
                new
                {
                    message =
                        "A solicitação já ultrapassou a data de término do acesso."
                }
            );
        }

        if (request.RenewalOfUserAccessId.HasValue)
        {
            var renewalResult = await TemporaryAccessEndpoints.ProvisionRenewal(request, db, http, ct);
            if (renewalResult.Success) await provisionTransaction.CommitAsync(ct);
            return renewalResult.Result;
        }

        var duplicateAccessExists =
            await db.UserAccesses
                .AsNoTracking()
                .AnyAsync(
                    x =>
                        x.UserId ==
                        request.TargetUserId
                        &&
                        x.AssetId ==
                        request.AssetId
                        &&
                        x.ProfileId ==
                        request.ProfileId
                        &&
                        x.Scope ==
                        request.Scope
                        &&
                        x.Environment ==
                        request.Environment
                        &&
                        x.IsActive,
                    ct
                );

        if (duplicateAccessExists)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "O usuário já possui um acesso ativo equivalente."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousStatus =
            request.Status.ToString();

        try { await TicketAccessEndpoints.LicenseLock(db,ct); await TicketAccessEndpoints.EnsureCapacity(db,request.AssetId,request.TargetUserId,ct); } catch(ArgumentException e) { return Results.Conflict(new{message=e.Message}); }
        var userAccess =
            new UserAccess(
                request.TargetUserId,
                request.AssetId,
                request.ProfileId,
                request.Scope,
                request.Environment,
                request.StartDate,
                request.EndDate
            );

        db.UserAccesses.Add(
            userAccess
        );

        request.MarkProvisioned(
            actor
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "PROVISION_ACCESS_REQUEST",

                nameof(AccessRequest),

                request.Id.ToString(),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            previousStatus
                    }
                ),

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        Status =
                            request.Status.ToString(),

                        UserAccessId =
                            userAccess.Id,

                        UserId =
                            userAccess.UserId,

                        AssetId =
                            userAccess.AssetId,

                        ProfileId =
                            userAccess.ProfileId,

                        userAccess.Scope,
                        userAccess.Environment,
                        userAccess.StartDate,
                        userAccess.EndDate,
                        userAccess.IsActive
                    }
                )
            )
        );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "CREATE_USER_ACCESS",

                nameof(UserAccess),

                userAccess.Id.ToString(),

                null,

                System.Text.Json.JsonSerializer.Serialize(
                    new
                    {
                        AccessRequestId =
                            request.Id,

                        userAccess.UserId,
                        userAccess.AssetId,
                        userAccess.ProfileId,
                        userAccess.Scope,
                        userAccess.Environment,
                        userAccess.StartDate,
                        userAccess.EndDate,
                        userAccess.IsActive
                    }
                )
            )
        );

        await db.SaveChangesAsync(ct);
        await provisionTransaction.CommitAsync(ct);

        return Results.Ok(
            new
            {
                request.Id,

                Status =
                    request.Status.ToString(),

                UserAccessId =
                    userAccess.Id,

                User =
                    targetUser.FullName,

                Asset =
                    asset.Name,

                Profile =
                    profile.Name,

                userAccess.Scope,
                userAccess.Environment,
                userAccess.StartDate,
                userAccess.EndDate,
                userAccess.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessManager");


//
// ======================================================
// REVOGAR ACESSO DO USUÁRIO
// ======================================================
//

api.MapPost(
    "/user-accesses/{id:guid}/revoke",
    async (
        Guid id,
        SgaDbContext db,
        HttpContext http,
        CancellationToken ct
    ) =>
    {
        await using var revokeTx=await db.Database.BeginTransactionAsync(ct);
        var employee=await db.UserAccesses.AsNoTracking().Where(x=>x.Id==id).Select(x=>(Guid?)x.UserId).SingleOrDefaultAsync(ct);
        if(employee==null)return Results.NotFound();
        await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM sga.users WHERE \"Id\"={employee.Value} FOR UPDATE").SingleAsync(ct);
        var userAccess =
            await db.UserAccesses.FromSqlInterpolated($"SELECT * FROM sga.user_accesses WHERE \"Id\"={id} FOR UPDATE")
                .SingleOrDefaultAsync(
                    x =>
                        x.Id == id,
                    ct
                );

        if (userAccess is null)
        {
            return Results.NotFound(
                new
                {
                    message =
                        "Acesso do usuário não encontrado."
                }
            );
        }

        if (!userAccess.IsActive && !userAccess.IsSuspended)
        {
            return Results.Conflict(
                new
                {
                    message =
                        "Este acesso já está revogado."
                }
            );
        }

        var actor =
            http.User.Identity?.Name
            ?? "unknown";

        var previousData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    userAccess.UserId,
                    userAccess.AssetId,
                    userAccess.ProfileId,
                    userAccess.Scope,
                    userAccess.Environment,
                    userAccess.StartDate,
                    userAccess.EndDate,
                    userAccess.IsActive,
                    userAccess.IsSuspended
                }
            );

        userAccess.Revoke(
            actor
        );

        var newData =
            System.Text.Json.JsonSerializer.Serialize(
                new
                {
                    userAccess.UserId,
                    userAccess.AssetId,
                    userAccess.ProfileId,
                    userAccess.Scope,
                    userAccess.Environment,
                    userAccess.StartDate,
                    userAccess.EndDate,
                    userAccess.IsActive,
                    userAccess.IsSuspended
                }
            );

        db.AuditEvents.Add(
            new AuditEvent(
                actor,

                "REVOKE_USER_ACCESS",

                nameof(UserAccess),

                userAccess.Id.ToString(),

                previousData,

                newData
            )
        );

        await db.SaveChangesAsync(ct);
        await revokeTx.CommitAsync(ct);

        return Results.Ok(
            new
            {
                userAccess.Id,
                userAccess.UserId,
                userAccess.AssetId,
                userAccess.ProfileId,
                userAccess.Scope,
                userAccess.Environment,
                userAccess.StartDate,
                userAccess.EndDate,
                userAccess.IsActive
            }
        );
    }
)
.RequireAuthorization("AccessManager");

//
// ======================================================
// AUDITORIA
// ======================================================
//

api.MapGet(
    "/audit-events",
    async (
        ISgaDbContext db,
        CancellationToken ct
    ) =>
    {
        var events =
            await db.AuditEvents
                .AsNoTracking()
                .OrderByDescending(
                    x =>
                        x.CreatedAt
                )
                .Take(1000)
                .ToListAsync(ct);

        return Results.Ok(
            events
        );
    }
)
.RequireAuthorization("Auditor");

//
// ======================================================
// START
// ======================================================
//

app.Run();