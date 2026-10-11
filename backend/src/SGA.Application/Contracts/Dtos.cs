using SGA.Domain.Enums;

namespace SGA.Application.Contracts;


// ======================================================
// USUÁRIOS
// ======================================================

public sealed record CreateUserRequest(
    string FullName,
    string CorporateEmail,
    string EmployeeNumber,
    Guid DepartmentId,
    Guid JobTitleId,
    EmploymentType EmploymentType
);

public sealed record UpdateUserRequest(
    string FullName,
    string CorporateEmail,
    string EmployeeNumber,
    Guid DepartmentId,
    Guid JobTitleId,
    EmploymentType EmploymentType
);

public sealed record UserListItem(
    Guid Id,
    string FullName,
    string CorporateEmail,
    string EmployeeNumber,
    string Department,
    string JobTitle,
    string Status
);


// ======================================================
// DEPARTAMENTOS
// ======================================================

public sealed record CreateDepartmentRequest(
    string Name,
    string Acronym
);

public sealed record UpdateDepartmentRequest(
    string Name,
    string Acronym
);


// ======================================================
// CARGOS
// ======================================================

public sealed record CreateJobTitleRequest(
    Guid DepartmentId,
    string Name,
    string Level,
    string Type
);

public sealed record UpdateJobTitleRequest(
    Guid DepartmentId,
    string Name,
    string Level,
    string Type
);


// ======================================================
// SISTEMAS / RECURSOS
// ======================================================

public sealed record CreateAssetRequest(
    string Name,
    AssetKind Kind,
    AssetOrigin Origin,
    Criticality Criticality
);

public sealed record UpdateAssetRequest(
    string Name,
    AssetKind Kind,
    AssetOrigin Origin,
    Criticality Criticality,
    string Environment,
    string? Description,
    Guid? OwnerUserId
);


// ======================================================
// PERMISSÕES
// ======================================================

public sealed record CreatePermissionRequest(
    string Code,
    string Name,
    string Category,
    Criticality Risk
);

public sealed record UpdatePermissionRequest(
    string Code,
    string Name,
    string Category,
    Criticality Risk
);


// ======================================================
// PERFIS DE ACESSO
// ======================================================

public sealed record CreateAccessProfileRequest(
    Guid AssetId,
    string Name,
    AccessProfileKind Kind,
    Criticality Criticality,
    Guid[] PermissionIds,
    int ReviewPeriodDays = 180
);

public sealed record UpdateAccessProfileRequest(
    string Name,
    AccessProfileKind Kind,
    Criticality Criticality,
    int ReviewPeriodDays,
    Guid[] PermissionIds
);


// ======================================================
// SOLICITAÇÕES DE ACESSO
// ======================================================

public sealed record CreateAccessRequest(
    Guid RequesterUserId,
    Guid TargetUserId,
    Guid AssetId,
    Guid ProfileId,
    string Scope,
    string Environment,
    string Justification,
    DateOnly StartDate,
    DateOnly? EndDate
);


// ======================================================
// DECISÃO DE APROVAÇÃO
// ======================================================

public sealed record AccessRequestDecisionRequest(
    string? Comment
);