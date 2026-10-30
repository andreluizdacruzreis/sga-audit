using SGA.Domain.Common;

namespace SGA.Domain.Entities;

public sealed class Department : AuditableEntity
{
    private Department()
    {
    }

    public Department(
        string name,
        string acronym
    )
    {
        SetIdentity(
            name,
            acronym
        );
    }

    public string Name { get; private set; } =
        string.Empty;

    public string Acronym { get; private set; } =
        string.Empty;

    public string? Directorate { get; private set; }

    public string? CostCenter { get; private set; }

    public string? Location { get; private set; }

    public Guid? ManagerUserId { get; private set; }

    public void SetServiceManager(Guid? userId,string actor){ManagerUserId=userId;Touch(actor);}

    public bool IsActive { get; private set; } =
        true;

    // ======================================================
    // ATUALIZAR DEPARTAMENTO
    // ======================================================

    public void Update(
        string name,
        string acronym,
        string actor
    )
    {
        SetIdentity(
            name,
            acronym
        );

        Touch(actor);
    }

    // ======================================================
    // ATIVAR DEPARTAMENTO
    // ======================================================

    public void Activate(
        string actor
    )
    {
        IsActive = true;

        Touch(actor);
    }

    // ======================================================
    // INATIVAR DEPARTAMENTO
    // ======================================================

    public void Deactivate(
        string actor
    )
    {
        IsActive = false;

        Touch(actor);
    }

    // ======================================================
    // VALIDAÇÕES
    // ======================================================

    private void SetIdentity(
        string name,
        string acronym
    )
    {
        if (
            string.IsNullOrWhiteSpace(
                name
            )
        )
        {
            throw new ArgumentException(
                "Nome do departamento é obrigatório."
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                acronym
            )
        )
        {
            throw new ArgumentException(
                "Sigla do departamento é obrigatória."
            );
        }

        Name =
            name.Trim();

        Acronym =
            acronym
                .Trim()
                .ToUpperInvariant();
    }
}

public sealed class JobTitle : AuditableEntity
{
    private JobTitle()
    {
    }

    public JobTitle(
        Guid departmentId,
        string name,
        string level,
        string type
    )
    {
        SetData(
            departmentId,
            name,
            level,
            type
        );
    }

    public Guid DepartmentId { get; private set; }

    public string Name { get; private set; } =
        string.Empty;

    public string Level { get; private set; } =
        string.Empty;

    public string Type { get; private set; } =
        string.Empty;

    public bool CanApproveAccess { get; private set; }

    public bool IsAuditCritical { get; private set; }

    // ======================================================
    // ATUALIZAR CARGO
    // ======================================================

    public void Update(
        Guid departmentId,
        string name,
        string level,
        string type,
        string actor
    )
    {
        SetData(
            departmentId,
            name,
            level,
            type
        );

        Touch(actor);
    }

    // ======================================================
    // VALIDAÇÕES DO CARGO
    // ======================================================

    private void SetData(
        Guid departmentId,
        string name,
        string level,
        string type
    )
    {
        if (departmentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Departamento é obrigatório."
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                name
            )
        )
        {
            throw new ArgumentException(
                "Nome do cargo é obrigatório."
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                level
            )
        )
        {
            throw new ArgumentException(
                "Nível do cargo é obrigatório."
            );
        }

        if (
            string.IsNullOrWhiteSpace(
                type
            )
        )
        {
            throw new ArgumentException(
                "Tipo do cargo é obrigatório."
            );
        }

        DepartmentId =
            departmentId;

        Name =
            name.Trim();

        Level =
            level.Trim();

        Type =
            type.Trim();
    }
}