sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel"
], function (Controller, JSONModel) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.App",
    {

      onInit: function () { this.getView().setModel(new JSONModel({expanded: window.innerWidth >= 1000}), "shell");
        this.getOwnerComponent().getRouter().attachRouteMatched(this._syncNavigation, this); },
      _syncNavigation: function(e) { var key=e.getParameter("name");
        if (["privacyRisks", "lgpdActions", "ropa"].includes(key)) key = "ropaDashboard";
        if (key === "scienceDashboard") key = "documents";
        key=key === "home" ? "dashboard" : key === "userDetail" ? "users" : key === "userModulePermissions" ? "modulePermissions" : key; var nav=this.byId("sideNavigation"); nav.setSelectedKey(key); nav.getItem().getItems().forEach(function(group){if(group.getKey().startsWith("group:"))group.setExpanded(group.getItems().some(function(item){return item.getKey()===key;}));}); },
      onExit: function() { this.getOwnerComponent().getRouter().detachRouteMatched(this._syncNavigation, this); },
      onOpenSlaAlerts:function(){this.getOwnerComponent().getRouter().navTo("ticketSlaAlerts");},
      onToggleSidebar: function () { var m=this.getView().getModel("shell"); m.setProperty("/expanded", !m.getProperty("/expanded")); },
      onMenuItemSelect: function (event) {
        const item =
          event.getParameter("item");

        if (!item) {
          return;
        }

        const key =
          item.getKey();

        if (key.startsWith("group:")) { var open=!item.getExpanded(); this.byId("sideNavigation").getItem().getItems().forEach(function(group){if(group.getKey().startsWith("group:"))group.setExpanded(group===item&&open);}); return; }
        if (window.innerWidth < 1000) this.getView().getModel("shell").setProperty("/expanded", false);
        switch (key) {
          case "privacyRisks": case "lgpdActions": case "ropaDashboard": case "ropa": case "controlMatrix": case "compliance": case "workCenter": case "knowledge": case "problems": case "changes": case "ticketSlaContacts": case "ticketSlaAlerts": case "ticketCalendars": case "ticketSlas": case "ticketCategories": case "applications": case "deploymentPreview": this.getOwnerComponent().getRouter().navTo(key); break;

          case "dashboard":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("dashboard");
            break;

          case "users":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("users");
            break;

          case "departments":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("departments");
            break;

          case "assets":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("assets");
            break;

          case "modulePermissions":
            this.getOwnerComponent().getRouter().navTo("modulePermissions");
            break;

          case "myTickets":
            this.getOwnerComponent().getRouter().navTo("myTickets");
            break;
          case "tickets":
            this.getOwnerComponent().getRouter().navTo("tickets");
            break;
          case "softwareCatalog":
            this.getOwnerComponent().getRouter().navTo("softwareCatalog");
            break;
          case "myAcknowledgements":
            this.getOwnerComponent().getRouter().navTo("myAcknowledgements");
            break;

          case "incidents":
            this.getOwnerComponent().getRouter().navTo("incidents");
            break;

          case "scienceDashboard":
            this.getOwnerComponent().getRouter().navTo("scienceDashboard");
            break;
          case "documents":
            this.getOwnerComponent().getRouter().navTo("documents");
            break;

          case "backups":
            this.getOwnerComponent().getRouter().navTo("backups");
            break;

          case "notebooks":
            this.getOwnerComponent().getRouter().navTo("notebooks");
            break;

          case "temporaryAccesses":
            this.getOwnerComponent().getRouter().navTo("temporaryAccesses");
            break;

          case "pendingAlerts":
            this.getOwnerComponent().getRouter().navTo("pendingAlerts");
            break;

          case "auditTrail":
            this.getOwnerComponent().getRouter().navTo("auditTrail");
            break;

          case "accessReviews":
            this.getOwnerComponent().getRouter().navTo("accessReviews");
            break;

          case "accessRequests":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("accessRequests");
            break;

          default:
            break;
        }
      },

      onNavigateDashboard: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("dashboard");
      },

      onNavigateUsers: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("users");
      },

      onNavigateDepartments: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("departments");
      },

      onNavigateAssets: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("assets");
      },

      onNavigateAccessRequests: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("accessRequests");
      },

      onLogout: function () {
        this
          .getOwnerComponent()
          .logout();
      }

    }
  );
});
