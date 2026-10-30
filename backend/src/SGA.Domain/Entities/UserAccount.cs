using System.Text.RegularExpressions;
using SGA.Domain.Common;
using SGA.Domain.Enums;

namespace SGA.Domain.Entities;

public sealed class UserAccount : AuditableEntity
{
    private static readonly Regex BrGaapEmail = new(
        @"^[^@\s]+@brgaap\.com$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    private UserAccount()
    {
    }

    public UserAccount(
        string fullName,
        string corporateEmail,
        string employeeNumber,
        Guid departmentId,
        Guid jobTitleId,
        EmploymentType employmentType
    )
    {
        SetIdentity(
            fullName,
            corporateEmail,
            employeeNumber
        );

        SetOrganization(
            departmentId,
            jobTitleId,
            employmentType
        );
    }

    public string FullName { get; private set; } = string.Empty;

    public string CorporateEmail { get; private set; } = string.Empty;

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string? EntraObjectId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid JobTitleId { get; private set; }

    public Guid? ManagerUserId { get; private set; }

    public EmploymentType EmploymentType { get; private set; }

    public UserStatus Status { get; private set; } =
        UserStatus.PendingActivation;

    public DateOnly? StartDate { get; private set; }

    public DateOnly? ExpectedEndDate { get; private set; }

    public string Source { get; private set; } = "Manual";

    // ======================================================
    // ATIVAR
    // ======================================================

    public void Activate(string actor)
    {
        Status = UserStatus.Active;

        Touch(actor);
    }

    // ======================================================
    // INATIVAR
    // ======================================================

    public void Suspend(string actor)
    {
        if (Status != UserStatus.Active) throw new InvalidOperationException("Somente colaborador ativo pode ser suspenso.");
        Status = UserStatus.Suspended; Touch(actor);
    }

    public void Deactivate(string actor)
    {
        Status = UserStatus.Inactive;

        Touch(actor);
    }

    // ======================================================
    // ATUALIZAR DADOS DO USUÁRIO
    // ======================================================

    public void UpdateProfile(
        string fullName,
        string corporateEmail,
        string employeeNumber,
        Guid departmentId,
        Guid jobTitleId,
        EmploymentType employmentType,
        string actor
    )
    {
        SetIdentity(
            fullName,
            corporateEmail,
            employeeNumber
        );

        SetOrganization(
            departmentId,
            jobTitleId,
            employmentType
        );

        Touch(actor);
    }

    // ======================================================
    // IDENTIDADE
    // ======================================================

    private void SetIdentity(
        string fullName,
        string email,
        string employeeNumber
    )
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Nome obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "E-mail obrigatório."
            );
        }

        if (!BrGaapEmail.IsMatch(email))
        {
            throw new ArgumentException(
                "O e-mail deve pertencer ao domínio @brgaap.com."
            );
        }

        if (string.IsNullOrWhiteSpace(employeeNumber))
        {
            throw new ArgumentException(
                "Matrícula obrigatória."
            );
        }

        FullName =
            fullName.Trim();

        CorporateEmail =
            email
                .Trim()
                .ToLowerInvariant();

        EmployeeNumber =
            employeeNumber.Trim();
    }

    // ======================================================
    // ORGANIZAÇÃO
    // ======================================================

    private void SetOrganization(
        Guid departmentId,
        Guid jobTitleId,
        EmploymentType employmentType
    )
    {
        if (departmentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Departamento obrigatório."
            );
        }

        if (jobTitleId == Guid.Empty)
        {
            throw new ArgumentException(
                "Cargo obrigatório."
            );
        }

        DepartmentId =
            departmentId;

        JobTitleId =
            jobTitleId;

        EmploymentType =
            employmentType;
    }
}