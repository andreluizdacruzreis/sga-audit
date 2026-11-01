using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SGA.Application.Abstractions;
using SGA.Domain.Entities;
using SGA.Infrastructure.Identity;

namespace SGA.Infrastructure.Persistence;

public sealed class SgaDbContext(
    DbContextOptions<SgaDbContext> options
) : IdentityDbContext<
        SgaIdentityUser,
        IdentityRole<Guid>,
        Guid
    >(options),
    ISgaDbContext
{
    public DbSet<UserAccount> UserAccounts =>
        Set<UserAccount>();

    public DbSet<Department> Departments =>
        Set<Department>();

    public DbSet<JobTitle> JobTitles =>
        Set<JobTitle>();

    public DbSet<ManagedAsset> Assets =>
        Set<ManagedAsset>();

    public DbSet<Permission> Permissions =>
        Set<Permission>();

    public DbSet<AccessProfile> AccessProfiles =>
        Set<AccessProfile>();

    public DbSet<ProfilePermission> ProfilePermissions =>
        Set<ProfilePermission>();

    public DbSet<UserAccess> UserAccesses =>
        Set<UserAccess>();

    public DbSet<UserPermissionException> PermissionExceptions =>
        Set<UserPermissionException>();

    public DbSet<AccessRequest> AccessRequests =>
        Set<AccessRequest>();

    public DbSet<AccessApproval> AccessApprovals =>
        Set<AccessApproval>();

    public DbSet<AccessReviewCampaign> ReviewCampaigns => Set<AccessReviewCampaign>();

    public DbSet<AccessReview> AccessReviews =>
        Set<AccessReview>();

    public DbSet<AuditEvent> AuditEvents =>
        Set<AuditEvent>();

    public DbSet<AuthRefreshToken> AuthRefreshTokens =>
        Set<AuthRefreshToken>();

    public DbSet<LoginModuleAccess> LoginModuleAccesses => Set<LoginModuleAccess>();

    public DbSet<TicketSlaAlert> TicketSlaAlerts => Set<TicketSlaAlert>();
    public DbSet<TicketSlaDelivery> TicketSlaDeliveries => Set<TicketSlaDelivery>();
    public DbSet<TicketSlaMonitor> TicketSlaMonitors => Set<TicketSlaMonitor>();
    public DbSet<TicketBusinessCalendar> TicketBusinessCalendars => Set<TicketBusinessCalendar>();
    public DbSet<TicketSlaPolicy> TicketSlaPolicies => Set<TicketSlaPolicy>();
    public DbSet<ControlFinding> ControlFindings => Set<ControlFinding>();
    public DbSet<ComplianceControl> ComplianceControls => Set<ComplianceControl>();
    public DbSet<ControlAssessment> ControlAssessments => Set<ControlAssessment>();
    public DbSet<ControlEvidence> ControlEvidence => Set<ControlEvidence>();
    public DbSet<ControlEntry> ControlEntries => Set<ControlEntry>();
    public DbSet<ProblemRecord> ProblemRecords => Set<ProblemRecord>();
    public DbSet<CorrectiveAction> CorrectiveActions => Set<CorrectiveAction>();
    public DbSet<ProblemEntry> ProblemEntries => Set<ProblemEntry>();
    public DbSet<ProblemLink> ProblemLinks => Set<ProblemLink>();
    public DbSet<ChangeRequest> ChangeRequests => Set<ChangeRequest>();
    public DbSet<ChangeEntry> ChangeEntries => Set<ChangeEntry>();
    public DbSet<TicketAccessPlan> TicketAccessPlans => Set<TicketAccessPlan>();
    public DbSet<TicketAccessItem> TicketAccessItems => Set<TicketAccessItem>();
    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
    public DbSet<SecurityIncident> SecurityIncidents => Set<SecurityIncident>();
    public DbSet<IncidentTimelineEntry> IncidentTimeline => Set<IncidentTimelineEntry>();
    public DbSet<IncidentEvidence> IncidentEvidence => Set<IncidentEvidence>();
    public DbSet<ServiceTicket> ServiceTickets => Set<ServiceTicket>();
    public DbSet<TicketParticipant> TicketParticipants => Set<TicketParticipant>();
    public DbSet<TicketEntry> TicketEntries => Set<TicketEntry>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();

    public DbSet<SoftwareCatalogEntry> SoftwareCatalog => Set<SoftwareCatalogEntry>();
    public DbSet<SoftwareCatalogHistory> SoftwareCatalogHistory => Set<SoftwareCatalogHistory>();

    public DbSet<DocumentAudience> DocumentAudiences => Set<DocumentAudience>();
    public DbSet<DocumentAcknowledgement> DocumentAcknowledgements => Set<DocumentAcknowledgement>();
    public DbSet<GovernanceDocument> GovernanceDocuments => Set<GovernanceDocument>();
    public DbSet<GovernanceDocumentVersion> GovernanceDocumentVersions => Set<GovernanceDocumentVersion>();
    public DbSet<GovernanceDocumentFile> GovernanceDocumentFiles => Set<GovernanceDocumentFile>();
    public DbSet<BackupEvidence> BackupEvidence => Set<BackupEvidence>();
    public DbSet<CompanyApplication> CompanyApplications => Set<CompanyApplication>();
    public DbSet<RopaActivity> RopaActivities => Set<RopaActivity>();
    public DbSet<RopaHistory> RopaHistories => Set<RopaHistory>();
    public DbSet<LgpdActionPlan> LgpdActionPlans => Set<LgpdActionPlan>();
    public DbSet<PrivacyRisk> PrivacyRisks => Set<PrivacyRisk>();
    public DbSet<PrivacyRiskEvent> PrivacyRiskEvents => Set<PrivacyRiskEvent>();
    public DbSet<LgpdActionEvidence> LgpdActionEvidence => Set<LgpdActionEvidence>();
    public DbSet<LgpdActionEvent> LgpdActionEvents => Set<LgpdActionEvent>();

    public DbSet<DatabaseBackupSource> DatabaseBackupSources => Set<DatabaseBackupSource>();
    public DbSet<DatabaseBackupGrant> DatabaseBackupGrants => Set<DatabaseBackupGrant>();
    public DbSet<DatabaseBackupJob> DatabaseBackupJobs => Set<DatabaseBackupJob>();
    public DbSet<DatabaseBackupDelivery> DatabaseBackupDeliveries => Set<DatabaseBackupDelivery>();

    public DbSet<BackupTarget> BackupTargets => Set<BackupTarget>();
    public DbSet<BackupRoutine> BackupRoutines => Set<BackupRoutine>();
    public DbSet<BackupRun> BackupRuns => Set<BackupRun>();
    public DbSet<BackupRestoreTest> BackupRestoreTests => Set<BackupRestoreTest>();
    public DbSet<BackupRestoreAuditTest> BackupRestoreAuditTests => Set<BackupRestoreAuditTest>();

    public DbSet<NotebookDocument> NotebookDocuments => Set<NotebookDocument>();

    public DbSet<OffboardingChecklist> OffboardingChecklists => Set<OffboardingChecklist>();
    public DbSet<OffboardingEquipment> OffboardingEquipment => Set<OffboardingEquipment>();
    public DbSet<OffboardingException> OffboardingExceptions => Set<OffboardingException>();
    public DbSet<AdmissionTemplate> AdmissionTemplates => Set<AdmissionTemplate>();
    public DbSet<AdmissionChecklist> AdmissionChecklists => Set<AdmissionChecklist>();
    public DbSet<AdmissionChecklistStep> AdmissionChecklistSteps => Set<AdmissionChecklistStep>();
    public DbSet<TicketEquipmentAllocation> TicketEquipmentAllocations => Set<TicketEquipmentAllocation>();
    public DbSet<AssetMaintenance> AssetMaintenances => Set<AssetMaintenance>();
    public DbSet<AssetLifecycleState> AssetLifecycleStates => Set<AssetLifecycleState>();
    public DbSet<AssetLifecycleEvent> AssetLifecycleEvents => Set<AssetLifecycleEvent>();
    public DbSet<AssetInventoryCampaign> AssetInventoryCampaigns => Set<AssetInventoryCampaign>();
    public DbSet<AssetInventoryItem> AssetInventoryItems => Set<AssetInventoryItem>();
    public DbSet<AssetInventoryPhoto> AssetInventoryPhotos => Set<AssetInventoryPhoto>();
    public DbSet<Notebook> Notebooks => Set<Notebook>();
    public DbSet<NotebookCustody> NotebookCustodies => Set<NotebookCustody>();

    public DbSet<TicketResolutionCycle> TicketResolutionCycles => Set<TicketResolutionCycle>();
    public DbSet<TicketSatisfactionRating> TicketSatisfactionRatings => Set<TicketSatisfactionRating>();

    public DbSet<TicketHrMovement> TicketHrMovements => Set<TicketHrMovement>();

    public DbSet<KnowledgeArticle> KnowledgeArticles => Set<KnowledgeArticle>();
    public DbSet<KnowledgeVersion> KnowledgeVersions => Set<KnowledgeVersion>();
    public DbSet<TicketKnowledgeLink> TicketKnowledgeLinks => Set<TicketKnowledgeLink>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("sga");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SgaDbContext).Assembly
        );
    }
}
