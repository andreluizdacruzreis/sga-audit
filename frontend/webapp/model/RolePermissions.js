sap.ui.define([], function () {
  "use strict";
  return {
    build: function (roles, restricted, modules) {
      const admin = !restricted && Array.isArray(roles) && roles.includes("SGA.Admin");
      const granted = Array.isArray(modules) ? modules : [];
      const has = function (key) { return !restricted && (admin || granted.includes(key)); };
      return {
        canWorkCenter: !restricted, canApplications: !restricted, canMyTickets: !restricted, canTickets: has("Tickets"), canChanges: has("Changes"), canProblems: has("Problems"), canConsultSoftware: !restricted, canAcknowledge: !restricted, canIncidents: has("Incidents"), canDocuments: has("Documents"), canAdmin: admin, canBackups: has("Backups"),
        canPrivacy: has("Privacy"), canAccess: has("Access"), canNotebooks: has("Notebooks"), canAudit: has("Audit"),
        canManageCatalogs: has("Access"), canManageAccess: has("Access"), canReadRequests: has("Access"),
        hasModules: has("Problems") || has("Changes") || has("Tickets") || has("Incidents") || has("Documents") || has("Backups") || has("Access") || has("Notebooks") || has("Audit") || has("Privacy")
      };
    }
  };
});
