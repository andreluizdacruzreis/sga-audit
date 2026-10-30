using SGA.Domain.Common;

using SGA.Domain.Enums;



namespace SGA.Domain.Entities;





// ======================================================

// SISTEMA / RECURSO

// ======================================================



public sealed class ManagedAsset : AuditableEntity

{
    public int? LicenseCapacity { get; private set; }
    public void ConfigureLicenses(int? capacity,string actor) { if(capacity<0)throw new ArgumentException("Quantidade de licenças inválida."); LicenseCapacity=capacity;Touch(actor); }

    private ManagedAsset()

    {

    }



    public ManagedAsset(

        string name,

        AssetKind kind,

        AssetOrigin origin,

        Criticality criticality

    )

    {

        SetCoreData(

            name,

            kind,

            origin,

            criticality

        );

    }



    public string Name { get; private set; } =

        string.Empty;



    public string? Description { get; private set; }



    public AssetKind Kind { get; private set; }



    public AssetOrigin Origin { get; private set; }



    public Criticality Criticality { get; private set; }



    public string Environment { get; private set; } =

        "PRD";



    public Guid? OwnerUserId { get; private set; }



    public bool IsActive { get; private set; } =

        true;





    // ======================================================

    // ATUALIZAR SISTEMA / RECURSO

    // ======================================================



    public void Update(

        string name,

        AssetKind kind,

        AssetOrigin origin,

        Criticality criticality,

        string environment,

        string actor

    )

    {

        SetCoreData(

            name,

            kind,

            origin,

            criticality

        );



        SetEnvironment(

            environment

        );



        Touch(actor);

    }





    // ======================================================

    // DESCRIÇÃO

    // ======================================================



    public void SetDescription(

        string? description,

        string actor

    )

    {

        Description =

            string.IsNullOrWhiteSpace(description)

                ? null

                : description.Trim();



        Touch(actor);

    }





    // ======================================================

    // RESPONSÁVEL

    // ======================================================



    public void SetOwner(

        Guid? ownerUserId,

        string actor

    )

    {

        OwnerUserId =

            ownerUserId;



        Touch(actor);

    }





    // ======================================================

    // ATIVAR

    // ======================================================



    public void Activate(

        string actor

    )

    {

        IsActive = true;



        Touch(actor);

    }





    // ======================================================

    // INATIVAR

    // ======================================================



    public void Deactivate(

        string actor

    )

    {

        IsActive = false;



        Touch(actor);

    }





    // ======================================================

    // DADOS PRINCIPAIS

    // ======================================================



    private void SetCoreData(

        string name,

        AssetKind kind,

        AssetOrigin origin,

        Criticality criticality

    )

    {

        if (

            string.IsNullOrWhiteSpace(

                name

            )

        )

        {

            throw new ArgumentException(

                "Nome do sistema ou recurso é obrigatório."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(AssetKind),

                kind

            )

        )

        {

            throw new ArgumentException(

                "Tipo de ativo inválido."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(AssetOrigin),

                origin

            )

        )

        {

            throw new ArgumentException(

                "Origem do ativo inválida."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(Criticality),

                criticality

            )

        )

        {

            throw new ArgumentException(

                "Criticidade inválida."

            );

        }



        Name =

            name.Trim();



        Kind =

            kind;



        Origin =

            origin;



        Criticality =

            criticality;

    }





    // ======================================================

    // AMBIENTE

    // ======================================================



    private void SetEnvironment(

        string environment

    )

    {

        if (

            string.IsNullOrWhiteSpace(

                environment

            )

        )

        {

            throw new ArgumentException(

                "Ambiente é obrigatório."

            );

        }



        Environment =

            environment

                .Trim()

                .ToUpperInvariant();

    }

}





// ======================================================

// PERMISSÃO

// ======================================================



public sealed class Permission : AuditableEntity

{

    private Permission()

    {

    }



    public Permission(

        Guid assetId,

        string code,

        string name,

        string category,

        Criticality risk

    )

    {

        SetData(

            assetId,

            code,

            name,

            category,

            risk

        );

    }



    public Guid AssetId { get; private set; }



    public string Code { get; private set; } =

        string.Empty;



    public string Name { get; private set; } =

        string.Empty;



    public string Category { get; private set; } =

        string.Empty;



    public Criticality Risk { get; private set; }



    public bool IsActive { get; private set; } =

        true;





    // ======================================================

    // EDITAR PERMISSÃO

    // ======================================================



    public void Update(

        string code,

        string name,

        string category,

        Criticality risk,

        string actor

    )

    {

        SetData(

            AssetId,

            code,

            name,

            category,

            risk

        );



        Touch(actor);

    }





    // ======================================================

    // ATIVAR

    // ======================================================



    public void Activate(

        string actor

    )

    {

        IsActive = true;



        Touch(actor);

    }





    // ======================================================

    // INATIVAR

    // ======================================================



    public void Deactivate(

        string actor

    )

    {

        IsActive = false;



        Touch(actor);

    }





    // ======================================================

    // VALIDAÇÃO

    // ======================================================



    private void SetData(

        Guid assetId,

        string code,

        string name,

        string category,

        Criticality risk

    )

    {

        if (

            assetId == Guid.Empty

        )

        {

            throw new ArgumentException(

                "Sistema ou recurso é obrigatório."

            );

        }



        if (

            string.IsNullOrWhiteSpace(

                code

            )

        )

        {

            throw new ArgumentException(

                "Código da permissão é obrigatório."

            );

        }



        if (

            string.IsNullOrWhiteSpace(

                name

            )

        )

        {

            throw new ArgumentException(

                "Nome da permissão é obrigatório."

            );

        }



        if (

            string.IsNullOrWhiteSpace(

                category

            )

        )

        {

            throw new ArgumentException(

                "Categoria da permissão é obrigatória."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(Criticality),

                risk

            )

        )

        {

            throw new ArgumentException(

                "Risco da permissão é inválido."

            );

        }



        AssetId =

            assetId;



        Code =

            code

                .Trim()

                .ToUpperInvariant();



        Name =

            name.Trim();



        Category =

            category.Trim();



        Risk =

            risk;

    }

}





// ======================================================

// PERFIL DE ACESSO

// ======================================================



public sealed class AccessProfile : AuditableEntity

{

    private AccessProfile()

    {

    }



    public AccessProfile(

        Guid assetId,

        string name,

        AccessProfileKind kind,

        Criticality criticality

    )

    {

        if (

            assetId == Guid.Empty

        )

        {

            throw new ArgumentException(

                "Sistema ou recurso é obrigatório."

            );

        }



        AssetId =

            assetId;



        SetData(

            name,

            kind,

            criticality,

            180

        );

    }



    public Guid AssetId { get; private set; }



    public string Name { get; private set; } =

        string.Empty;



    public AccessProfileKind Kind { get; private set; }



    public Criticality Criticality { get; private set; }



    public int ReviewPeriodDays { get; private set; } =

        180;



    public bool IsActive { get; private set; } =

        true;





    // ======================================================

    // EDITAR PERFIL

    // ======================================================



    public void Update(

        string name,

        AccessProfileKind kind,

        Criticality criticality,

        int reviewPeriodDays,

        string actor

    )

    {

        SetData(

            name,

            kind,

            criticality,

            reviewPeriodDays

        );



        Touch(actor);

    }





    // ======================================================

    // ALTERAR PERÍODO DE REVISÃO

    // ======================================================



    public void SetReviewPeriod(

        int reviewPeriodDays,

        string actor

    )

    {

        ValidateReviewPeriod(

            reviewPeriodDays

        );



        ReviewPeriodDays =

            reviewPeriodDays;



        Touch(actor);

    }





    // ======================================================

    // ATIVAR PERFIL

    // ======================================================



    public void Activate(

        string actor

    )

    {

        IsActive = true;



        Touch(actor);

    }





    // ======================================================

    // INATIVAR PERFIL

    // ======================================================



    public void Deactivate(

        string actor

    )

    {

        IsActive = false;



        Touch(actor);

    }





    // ======================================================

    // VALIDAÇÃO E NORMALIZAÇÃO

    // ======================================================



    private void SetData(

        string name,

        AccessProfileKind kind,

        Criticality criticality,

        int reviewPeriodDays

    )

    {

        if (

            string.IsNullOrWhiteSpace(

                name

            )

        )

        {

            throw new ArgumentException(

                "Nome do perfil de acesso é obrigatório."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(AccessProfileKind),

                kind

            )

        )

        {

            throw new ArgumentException(

                "Tipo de perfil de acesso inválido."

            );

        }



        if (

            !Enum.IsDefined(

                typeof(Criticality),

                criticality

            )

        )

        {

            throw new ArgumentException(

                "Criticidade do perfil de acesso é inválida."

            );

        }



        ValidateReviewPeriod(

            reviewPeriodDays

        );



        Name =

            name.Trim();



        Kind =

            kind;



        Criticality =

            criticality;



        ReviewPeriodDays =

            reviewPeriodDays;

    }





    // ======================================================

    // VALIDAÇÃO DO PERÍODO DE REVISÃO

    // ======================================================



    private static void ValidateReviewPeriod(

        int reviewPeriodDays

    )

    {

        if (

            reviewPeriodDays <= 0

            ||

            reviewPeriodDays > 3650

        )

        {

            throw new ArgumentException(

                "O período de revisão deve estar entre 1 e 3650 dias."

            );

        }

    }

}





// ======================================================

// PERFIL X PERMISSÃO

// ======================================================



public sealed class ProfilePermission

{

    private ProfilePermission()

    {

    }



    public ProfilePermission(

        Guid profileId,

        Guid permissionId

    )

    {

        if (

            profileId == Guid.Empty

        )

        {

            throw new ArgumentException(

                "Perfil de acesso é obrigatório."

            );

        }



        if (

            permissionId == Guid.Empty

        )

        {

            throw new ArgumentException(

                "Permissão é obrigatória."

            );

        }



        ProfileId =

            profileId;



        PermissionId =

            permissionId;

    }



    public Guid ProfileId { get; private set; }



    public Guid PermissionId { get; private set; }

}





// ======================================================

// ACESSO DO USUÁRIO

// ======================================================



public sealed class UserAccess : AuditableEntity

{

    private UserAccess()

    {

    }



    public UserAccess(

        Guid userId,

        Guid assetId,

        Guid profileId,

        string scope,

        string environment,

        DateOnly startDate,

        DateOnly? endDate

    )

    {

        UserId =

            userId;



        AssetId =

            assetId;



        ProfileId =

            profileId;



        Scope =

            scope.Trim();



        Environment =

            environment.Trim();



        StartDate =

            startDate;



        EndDate =

            endDate;

    }



    public Guid UserId { get; private set; }



    public Guid AssetId { get; private set; }



    public Guid ProfileId { get; private set; }



    public string Scope { get; private set; } =

        string.Empty;



    public string Environment { get; private set; } =

        string.Empty;



    public DateOnly StartDate { get; private set; }



    public DateOnly? EndDate { get; private set; }



    public bool IsActive { get; private set; } =

        true;



    // ======================================================

    // REVOGAR ACESSO

    // ======================================================



    public bool IsSuspended { get; private set; }
    public void Suspend(string actor) { if (!IsActive) return; IsActive=false; IsSuspended=true; Touch(actor); }
    public void Resume(string actor) { if (!IsSuspended) throw new InvalidOperationException("Vínculo não suspenso."); IsActive=true; IsSuspended=false; Touch(actor); }

    public void Revoke(

        string actor

    )

    {

        if (!IsActive && !IsSuspended)

        {

            throw new InvalidOperationException(

                "Este acesso já está revogado."

            );

        }



        IsActive = false;
        IsSuspended = false;



        Touch(actor);

    }



    public void ExtendValidity(DateOnly endDate, string actor)
    {
        if (!IsActive || EndDate == null || endDate <= EndDate.Value)
            throw new InvalidOperationException("A renovação exige vínculo não revogado e prazo maior que o atual.");
        EndDate = endDate; Touch(actor);
    }

    public void MarkReviewed(string actor)
    {
        LastReviewedAt = DateOnly.FromDateTime(DateTime.UtcNow);
        Touch(actor);
    }

    public DateOnly? LastReviewedAt { get; private set; }

}





// ======================================================

// EXCEÇÃO DE PERMISSÃO

// ======================================================



public sealed class UserPermissionException : AuditableEntity

{

    private UserPermissionException()

    {

    }



    public UserPermissionException(

        Guid userAccessId,

        Guid permissionId,

        PermissionEffect effect,

        string justification

    )

    {

        if (

            string.IsNullOrWhiteSpace(

                justification

            )

        )

        {

            throw new ArgumentException(

                "Justificativa obrigatória para exceção."

            );

        }



        UserAccessId =

            userAccessId;



        PermissionId =

            permissionId;



        Effect =

            effect;



        Justification =

            justification.Trim();

    }



    public Guid UserAccessId { get; private set; }



    public Guid PermissionId { get; private set; }



    public PermissionEffect Effect { get; private set; }



    public string Justification { get; private set; } =

        string.Empty;

}