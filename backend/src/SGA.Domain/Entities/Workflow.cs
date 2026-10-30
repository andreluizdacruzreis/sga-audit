using SGA.Domain.Common;
using SGA.Domain.Enums;

namespace SGA.Domain.Entities;


// ======================================================
// SOLICITAÃ‡ÃƒO DE ACESSO
// ======================================================

public sealed class AccessRequest : AuditableEntity
{
    private AccessRequest()
    {
    }

    public AccessRequest(
        Guid requesterUserId,
        Guid targetUserId,
        Guid assetId,
        Guid profileId,
        string scope,
        string environment,
        string justification,
        DateOnly startDate,
        DateOnly? endDate
    )
    {
        if (requesterUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Solicitante Ã© obrigatÃ³rio."
            );
        }

        if (targetUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "UsuÃ¡rio alvo Ã© obrigatÃ³rio."
            );
        }

        if (assetId == Guid.Empty)
        {
            throw new ArgumentException(
                "Sistema ou recurso Ã© obrigatÃ³rio."
            );
        }

        if (profileId == Guid.Empty)
        {
            throw new ArgumentException(
                "Perfil de acesso Ã© obrigatÃ³rio."
            );
        }

        if (string.IsNullOrWhiteSpace(scope))
        {
            throw new ArgumentException(
                "Escopo Ã© obrigatÃ³rio."
            );
        }

        if (string.IsNullOrWhiteSpace(environment))
        {
            throw new ArgumentException(
                "Ambiente Ã© obrigatÃ³rio."
            );
        }

        if (string.IsNullOrWhiteSpace(justification))
        {
            throw new ArgumentException(
                "Justificativa obrigatÃ³ria."
            );
        }

        if (
            endDate.HasValue &&
            endDate.Value < startDate
        )
        {
            throw new ArgumentException(
                "A data de tÃ©rmino nÃ£o pode ser anterior Ã  data de inÃ­cio."
            );
        }

        RequesterUserId =
            requesterUserId;

        TargetUserId =
            targetUserId;

        AssetId =
            assetId;

        ProfileId =
            profileId;

        Scope =
            scope.Trim();

        Environment =
            environment
                .Trim()
                .ToUpperInvariant();

        Justification =
            justification.Trim();

        StartDate =
            startDate;

        EndDate =
            endDate;

        Status =
            AccessRequestStatus.PendingApproval;
    }

    public Guid? RenewalOfUserAccessId { get; private set; }
    public DateOnly? RenewalPreviousEndDate { get; private set; }
    public void LinkRenewal(UserAccess source)
    {
        if (Status != AccessRequestStatus.PendingApproval || source.EndDate == null || !source.IsActive)
            throw new InvalidOperationException("O vínculo não permite renovação.");
        RenewalOfUserAccessId = source.Id;
        RenewalPreviousEndDate = source.EndDate;
    }

    public void CancelForOffboarding(string actor)
    {
        if (Status != AccessRequestStatus.Draft && Status != AccessRequestStatus.PendingApproval && Status != AccessRequestStatus.Approved)
            throw new InvalidOperationException("Esta solicitação não pode ser cancelada no desligamento.");
        Status = AccessRequestStatus.Cancelled;
        Touch(actor);
    }

    public Guid RequesterUserId { get; private set; }

    public Guid TargetUserId { get; private set; }

    public Guid AssetId { get; private set; }

    public Guid ProfileId { get; private set; }

    public string Scope { get; private set; } =
        string.Empty;

    public string Environment { get; private set; } =
        string.Empty;

    public string Justification { get; private set; } =
        string.Empty;

    public DateOnly StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public AccessRequestStatus Status { get; private set; }


    // ======================================================
    // APROVAR SOLICITAÃ‡ÃƒO
    // ======================================================

    public void MarkApproved(
        string actor
    )
    {
        EnsurePendingApproval();

        Status =
            AccessRequestStatus.Approved;

        Touch(actor);
    }


    // ======================================================
    // REJEITAR SOLICITAÃ‡ÃƒO
    // ======================================================

    public void MarkRejected(
        string actor
    )
    {
        EnsurePendingApproval();

        Status =
            AccessRequestStatus.Rejected;

        Touch(actor);
    }


    // ======================================================
    // MARCAR COMO PROVISIONADA
    // ======================================================

    public void MarkProvisioned(
        string actor
    )
    {
        EnsureApproved();

        Status =
            AccessRequestStatus.Provisioned;

        Touch(actor);
    }


    // ======================================================
    // VALIDAR PENDÃŠNCIA DE APROVAÃ‡ÃƒO
    // ======================================================

    private void EnsurePendingApproval()
    {
        if (
            Status !=
            AccessRequestStatus.PendingApproval
        )
        {
            throw new InvalidOperationException(
                "Somente solicitaÃ§Ãµes pendentes podem ser aprovadas ou rejeitadas."
            );
        }
    }


    // ======================================================
    // VALIDAR SOLICITAÃ‡ÃƒO APROVADA
    // ======================================================

    private void EnsureApproved()
    {
        if (
            Status !=
            AccessRequestStatus.Approved
        )
        {
            throw new InvalidOperationException(
                "Somente solicitaÃ§Ãµes aprovadas podem ser provisionadas."
            );
        }
    }
}


// ======================================================
// APROVAÃ‡ÃƒO DE ACESSO
// ======================================================

public sealed class AccessApproval : AuditableEntity
{
    private AccessApproval()
    {
    }

    public AccessApproval(
        Guid accessRequestId,
        Guid approverUserId,
        string stage
    )
    {
        if (accessRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "SolicitaÃ§Ã£o de acesso Ã© obrigatÃ³ria."
            );
        }

        if (approverUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Aprovador Ã© obrigatÃ³rio."
            );
        }

        if (string.IsNullOrWhiteSpace(stage))
        {
            throw new ArgumentException(
                "Etapa da aprovaÃ§Ã£o Ã© obrigatÃ³ria."
            );
        }

        AccessRequestId =
            accessRequestId;

        ApproverUserId =
            approverUserId;

        Stage =
            stage.Trim();

        Decision =
            ApprovalDecision.Pending;
    }

    public Guid AccessRequestId { get; private set; }

    public Guid ApproverUserId { get; private set; }

    public string Stage { get; private set; } =
        string.Empty;

    public ApprovalDecision Decision { get; private set; } =
        ApprovalDecision.Pending;

    public string? Comment { get; private set; }


    // ======================================================
    // APROVAR
    // ======================================================

    public void Approve(
        string? comment,
        string actor
    )
    {
        EnsurePending();

        Decision =
            ApprovalDecision.Approved;

        Comment =
            NormalizeComment(
                comment
            );

        Touch(actor);
    }


    // ======================================================
    // REJEITAR
    // ======================================================

    public void Reject(
        string comment,
        string actor
    )
    {
        EnsurePending();

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ArgumentException(
                "O motivo da rejeiÃ§Ã£o Ã© obrigatÃ³rio."
            );
        }

        Decision =
            ApprovalDecision.Rejected;

        Comment =
            comment.Trim();

        Touch(actor);
    }


    // ======================================================
    // VALIDAÃ‡ÃƒO
    // ======================================================

    private void EnsurePending()
    {
        if (
            Decision !=
            ApprovalDecision.Pending
        )
        {
            throw new InvalidOperationException(
                "Esta aprovaÃ§Ã£o jÃ¡ foi decidida."
            );
        }
    }


    // ======================================================
    // COMENTÃRIO
    // ======================================================

    private static string? NormalizeComment(
        string? comment
    )
    {
        return
            string.IsNullOrWhiteSpace(comment)
                ? null
                : comment.Trim();
    }
}


// ======================================================
// REVISÃƒO DE ACESSO
// ======================================================

public sealed class AccessReview : AuditableEntity
{
    private AccessReview() { }
    public AccessReview(Guid userAccessId, DateOnly dueDate)
    { UserAccessId = userAccessId; DueDate = dueDate; }
    public AccessReview(Guid campaignId, UserAccess access, string userName, string assetName,
        string profileName, DateOnly dueDate, string actor) : this(access.Id, dueDate)
    {
        CampaignId = campaignId; UserName = userName; AssetName = assetName;
        ProfileName = profileName; Scope = access.Scope; Environment = access.Environment;
        CreatedBy = actor;
    }
    public Guid UserAccessId { get; private set; }
    public Guid? CampaignId { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateOnly? CompletedAt { get; private set; }
    public string? Decision { get; private set; }
    public string? Justification { get; private set; }
    public string? DecidedBy { get; private set; }
    public DateTimeOffset? DecidedAt { get; private set; }
    public DateTimeOffset? RevocationExecutedAt { get; private set; }
    public string? RevocationExecutedBy { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string AssetName { get; private set; } = string.Empty;
    public string ProfileName { get; private set; } = string.Empty;
    public string Scope { get; private set; } = string.Empty;
    public string Environment { get; private set; } = string.Empty;
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Decide(string decision, string justification, string actor)
    {
        if (CompletedAt != null) throw new InvalidOperationException("Revisão já decidida.");
        if (decision != "Keep" && decision != "RevokeRequested")
            throw new ArgumentException("Decisão inválida.");
        if (string.IsNullOrWhiteSpace(justification) || justification.Trim().Length > 1000)
            throw new ArgumentException("Informe uma justificativa de até 1000 caracteres.");
        Decision = decision; Justification = justification.Trim(); DecidedBy = actor;
        DecidedAt = DateTimeOffset.UtcNow;
        CompletedAt = DateOnly.FromDateTime(DecidedAt.Value.UtcDateTime);
        Revision = Guid.NewGuid(); Touch(actor);
    }
    public void MarkRevocationExecuted(string actor)
    {
        if (Decision != "RevokeRequested" || RevocationExecutedAt != null)
            throw new InvalidOperationException("Não há revogação pendente neste item.");
        RevocationExecutedAt = DateTimeOffset.UtcNow; RevocationExecutedBy = actor;
        Revision = Guid.NewGuid(); Touch(actor);
    }
}


// ======================================================
// EVENTO DE AUDITORIA
// ======================================================

public sealed class AuditEvent : AuditableEntity
{
    private AuditEvent()
    {
    }

    public AuditEvent(
        string actor,
        string action,
        string entityType,
        string entityId,
        string? beforeJson,
        string? afterJson,
        string result = "SUCCESS",
        string? description = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? correlationId = null
    )
    {
        if (string.IsNullOrWhiteSpace(actor))
        {
            throw new ArgumentException(
                "Ator da auditoria é obrigatório.",
                nameof(actor)
            );
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            throw new ArgumentException(
                "Ação da auditoria é obrigatória.",
                nameof(action)
            );
        }

        if (string.IsNullOrWhiteSpace(entityType))
        {
            throw new ArgumentException(
                "Tipo da entidade é obrigatório.",
                nameof(entityType)
            );
        }

        if (string.IsNullOrWhiteSpace(entityId))
        {
            throw new ArgumentException(
                "Identificador da entidade é obrigatório.",
                nameof(entityId)
            );
        }

        if (string.IsNullOrWhiteSpace(result))
        {
            throw new ArgumentException(
                "Resultado da auditoria é obrigatório.",
                nameof(result)
            );
        }

        Actor = actor.Trim();
        Action = action.Trim().ToUpperInvariant();
        EntityType = entityType.Trim();
        EntityId = entityId.Trim();
        BeforeJson = NormalizeOptional(beforeJson);
        AfterJson = NormalizeOptional(afterJson);
        Result = result.Trim().ToUpperInvariant();
        Description = NormalizeOptional(description);
        IpAddress = NormalizeOptional(ipAddress);
        UserAgent = NormalizeOptional(userAgent);
        CorrelationId = NormalizeOptional(correlationId);

        CreatedBy = Actor;
    }

    public string Actor { get; private set; } =
        string.Empty;

    public string Action { get; private set; } =
        string.Empty;

    public string EntityType { get; private set; } =
        string.Empty;

    public string EntityId { get; private set; } =
        string.Empty;

    public string? BeforeJson { get; private set; }

    public string? AfterJson { get; private set; }

    public string Result { get; private set; } =
        "SUCCESS";

    public string? Description { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public string? CorrelationId { get; private set; }

    private static string? NormalizeOptional(
        string? value
    )
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
