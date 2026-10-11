using SGA.Domain.Common;
using SGA.Domain.Enums;

namespace SGA.Domain.Entities;


// ======================================================
// SOLICITAÇÃO DE ACESSO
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
                "Solicitante é obrigatório."
            );
        }

        if (targetUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Usuário alvo é obrigatório."
            );
        }

        if (assetId == Guid.Empty)
        {
            throw new ArgumentException(
                "Sistema ou recurso é obrigatório."
            );
        }

        if (profileId == Guid.Empty)
        {
            throw new ArgumentException(
                "Perfil de acesso é obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(scope))
        {
            throw new ArgumentException(
                "Escopo é obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(environment))
        {
            throw new ArgumentException(
                "Ambiente é obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(justification))
        {
            throw new ArgumentException(
                "Justificativa obrigatória."
            );
        }

        if (
            endDate.HasValue &&
            endDate.Value < startDate
        )
        {
            throw new ArgumentException(
                "A data de término não pode ser anterior à data de início."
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
    // APROVAR SOLICITAÇÃO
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
    // REJEITAR SOLICITAÇÃO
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
    // VALIDAR PENDÊNCIA DE APROVAÇÃO
    // ======================================================

    private void EnsurePendingApproval()
    {
        if (
            Status !=
            AccessRequestStatus.PendingApproval
        )
        {
            throw new InvalidOperationException(
                "Somente solicitações pendentes podem ser aprovadas ou rejeitadas."
            );
        }
    }


    // ======================================================
    // VALIDAR SOLICITAÇÃO APROVADA
    // ======================================================

    private void EnsureApproved()
    {
        if (
            Status !=
            AccessRequestStatus.Approved
        )
        {
            throw new InvalidOperationException(
                "Somente solicitações aprovadas podem ser provisionadas."
            );
        }
    }
}


// ======================================================
// APROVAÇÃO DE ACESSO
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
                "Solicitação de acesso é obrigatória."
            );
        }

        if (approverUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Aprovador é obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(stage))
        {
            throw new ArgumentException(
                "Etapa da aprovação é obrigatória."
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
                "O motivo da rejeição é obrigatório."
            );
        }

        Decision =
            ApprovalDecision.Rejected;

        Comment =
            comment.Trim();

        Touch(actor);
    }


    // ======================================================
    // VALIDAÇÃO
    // ======================================================

    private void EnsurePending()
    {
        if (
            Decision !=
            ApprovalDecision.Pending
        )
        {
            throw new InvalidOperationException(
                "Esta aprovação já foi decidida."
            );
        }
    }


    // ======================================================
    // COMENTÁRIO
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
// REVISÃO DE ACESSO
// ======================================================

public sealed class AccessReview : AuditableEntity
{
    private AccessReview()
    {
    }

    public AccessReview(
        Guid userAccessId,
        DateOnly dueDate
    )
    {
        UserAccessId =
            userAccessId;

        DueDate =
            dueDate;
    }

    public Guid UserAccessId { get; private set; }

    public DateOnly DueDate { get; private set; }

    public DateOnly? CompletedAt { get; private set; }

    public string? Decision { get; private set; }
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
        string? afterJson
    )
    {
        Actor =
            actor;

        Action =
            action;

        EntityType =
            entityType;

        EntityId =
            entityId;

        BeforeJson =
            beforeJson;

        AfterJson =
            afterJson;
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
}