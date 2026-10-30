using SGA.Domain.Common;
namespace SGA.Domain.Entities;

public sealed class KnowledgeArticle : AuditableEntity
{
    private KnowledgeArticle() { }
    public KnowledgeArticle(string kind, Guid departmentId, Guid? ticketId, Guid? incidentId, string actor)
    {
        if (kind is not ("Article" or "Lesson") || departmentId == Guid.Empty || kind == "Lesson" && !incidentId.HasValue || kind == "Article" && incidentId.HasValue || ticketId.HasValue && incidentId.HasValue)
            throw new ArgumentException("Informe tipo, departamento e origem válidos.");
        Kind = kind; DepartmentId = departmentId; SourceTicketId = ticketId; SourceIncidentId = incidentId;
        Code = "KB-" + Id.ToString("N").ToUpperInvariant(); CreatedBy = actor;
    }
    public string Code { get; private set; } = "";
    public string Kind { get; private set; } = "Article";
    public Guid DepartmentId { get; private set; }
    public Guid? SourceTicketId { get; private set; }
    public Guid? SourceIncidentId { get; private set; }
    public string State { get; private set; } = "Draft";
    public int CurrentVersion { get; private set; } = 1;
    public int? PublishedVersion { get; private set; }
    public Guid Revision { get; private set; } = Guid.NewGuid();
    public void Edit(string actor)
    {
        if (State is not ("Draft" or "Published")) throw new ArgumentException("Retorne o registro a rascunho antes de editar.");
        CurrentVersion++; State = "Draft"; Change(actor);
    }
    public void Move(string action, bool admin, string actor)
    {
        switch (action)
        {
            case "submit" when State == "Draft": State = "Review"; break;
            case "return" when State == "Review": State = "Draft"; break;
            case "publish" when State == "Review" && admin: State = "Published"; PublishedVersion = CurrentVersion; break;
            case "archive" when State != "Archived" && admin: State = "Archived"; break;
            case "restore" when State == "Archived" && admin: State = "Draft"; PublishedVersion = null; break;
            default: throw new ArgumentException("Ação não permitida neste estado ou perfil.");
        }
        Change(actor);
    }
    private void Change(string actor) { Revision = Guid.NewGuid(); Touch(actor); }
}

public sealed class KnowledgeVersion : AuditableEntity
{
    private KnowledgeVersion() { }
    public KnowledgeVersion(Guid articleId, int number, string title, string problem, string cause, string solution,
        string keywords, Guid? categoryId, string audience, string actionPlan, string verificationPlan, string privacyStatus,
        string privacyAssessment, Guid? actionOwnerId, DateOnly? actionDueDate, string actionStatus, string verificationEvidence, string actor)
    {
        if (articleId == Guid.Empty || number < 1 || string.IsNullOrWhiteSpace(title) || title.Trim().Length > 180 ||
            problem.Length > 8000 || cause.Length > 4000 || solution.Length > 12000 || keywords.Length > 300 ||
            actionPlan.Length > 6000 || verificationPlan.Length > 3000 || privacyAssessment.Length > 3000 || verificationEvidence.Length > 3000 ||
            audience is not ("Internal" or "Department" or "Company") || privacyStatus is not ("NotAssessed" or "No" or "Yes") || actionStatus is not ("Pending" or "InProgress" or "Completed"))
            throw new ArgumentException("Revise os campos e limites do conteúdo.");
        ArticleId = articleId; Number = number; Title = title.Trim(); Problem = problem.Trim(); Cause = cause.Trim(); Solution = solution.Trim();
        Keywords = keywords.Trim(); CategoryId = categoryId; Audience = audience; ActionPlan = actionPlan.Trim(); VerificationPlan = verificationPlan.Trim();
        PrivacyStatus = privacyStatus; PrivacyAssessment = privacyAssessment.Trim(); ActionOwnerId = actionOwnerId; ActionDueDate = actionDueDate;
        ActionStatus = actionStatus; VerificationEvidence = verificationEvidence.Trim(); CreatedBy = actor;
    }
    public Guid ArticleId { get; private set; }
    public int Number { get; private set; }
    public string Title { get; private set; } = "";
    public string Problem { get; private set; } = "";
    public string Cause { get; private set; } = "";
    public string Solution { get; private set; } = "";
    public string Keywords { get; private set; } = "";
    public Guid? CategoryId { get; private set; }
    public string Audience { get; private set; } = "Internal";
    public string ActionPlan { get; private set; } = "";
    public string VerificationPlan { get; private set; } = "";
    public string PrivacyStatus { get; private set; } = "NotAssessed";
    public string PrivacyAssessment { get; private set; } = "";
    public Guid? ActionOwnerId { get; private set; }
    public DateOnly? ActionDueDate { get; private set; }
    public string ActionStatus { get; private set; } = "Pending";
    public string VerificationEvidence { get; private set; } = "";
    public DateTimeOffset? PublishedAt { get; private set; }
    public string? PublishedBy { get; private set; }
    public void ValidateReview(string kind)
    {
        if (Problem.Length == 0 || Solution.Length == 0 || kind == "Article" && !CategoryId.HasValue)
            throw new ArgumentException("Preencha contexto/problema, solução/aprendizado e categoria do artigo antes de enviar à revisão.");
        if (kind == "Lesson" && (Audience != "Internal" || Cause.Length == 0 || ActionPlan.Length == 0 || VerificationPlan.Length == 0 ||
            PrivacyStatus == "NotAssessed" || PrivacyAssessment.Length == 0 || !ActionOwnerId.HasValue || !ActionDueDate.HasValue || ActionStatus == "Completed" && VerificationEvidence.Length == 0))
            throw new ArgumentException("A lição requer causa, ações, responsável, prazo, avaliação de privacidade, plano de eficácia e evidência quando concluída. A circulação é restrita a Incidentes.");
    }
    public void Publish(string actor) { if (PublishedAt.HasValue) throw new ArgumentException("Esta versão já foi publicada."); PublishedAt = DateTimeOffset.UtcNow; PublishedBy = actor; }
}

public sealed class TicketKnowledgeLink : AuditableEntity
{
    private TicketKnowledgeLink() { }
    public TicketKnowledgeLink(Guid ticketId, Guid versionId, string actor) { TicketId = ticketId; VersionId = versionId; CreatedBy = actor; }
    public Guid TicketId { get; private set; }
    public Guid VersionId { get; private set; }
}
