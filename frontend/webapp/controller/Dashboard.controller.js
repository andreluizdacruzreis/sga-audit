sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast"
], function (
  Controller,
  JSONModel,
  MessageToast
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.Dashboard",
    {

      onWorkCenter: function () { this.getOwnerComponent().getRouter().navTo("workCenter"); },
      onInit: function () {
        this.getView().setModel(
          new JSONModel({
            loading: true, hasData: false, loadError: false,

            users: {
              total: 0,
              active: 0,
              inactive: 0
            },

            accessRequests: {
              pending: 0,
              approved: 0,
              rejected: 0
            },

            accesses: {
              active: 0,
              privileged: 0
            },

            reviews: {
              overdue: 0,
              dueSoon: 0
            },

            security: {
              loginFailures24h: 0,
              accountLocks24h: 0,
              refreshFailures24h: 0
            },

            requestPercentages: {
              pending: 0,
              approved: 0,
              rejected: 0
            }
          }),
          "dashboard"
        );

        ["home", "dashboard"].forEach(function (name) { this.getOwnerComponent().getRouter().getRoute(name).attachPatternMatched(this._loadDashboard, this); }.bind(this));
      },

      onOpenApplications: function () {this.getOwnerComponent().getRouter().navTo("applications");},
      onOpenDeploymentPreview: function () {this.getOwnerComponent().getRouter().navTo("deploymentPreview");},
      onOpenMyTickets: function () {this.getOwnerComponent().getRouter().navTo("myTickets");},
      onOpenTickets: function () {this.getOwnerComponent().getRouter().navTo("tickets");},
      onOpenSoftware: function () {this.getOwnerComponent().getRouter().navTo("softwareCatalog");},
      onOpenRequests: function () {this.getOwnerComponent().getRouter().navTo("accessRequests");},
      onOpenNotebooks: function () { this.getOwnerComponent().getRouter().navTo("notebooks"); },
      onOpenAudit: function () { this.getOwnerComponent().getRouter().navTo("auditTrail"); },
      onOpenModules: function () { this.getOwnerComponent().getRouter().navTo("modulePermissions"); },
      onOpenPendingAlerts: function () { this.getOwnerComponent().getRouter().navTo("pendingAlerts"); },

      onRefresh: function () {
        this._loadDashboard();
      },

      onOpenSga: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .navTo("users");
      },

      _loadDashboard: async function () {
        const model =
          this.getView().getModel("dashboard");

        model.setProperty(
          "/loading",
          true
        );

        try {
          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          if (!this.getOwnerComponent().getModel("permissions").getProperty("/canAccess")) {
            model.setProperty("/loading", false); return;
          }
          const response =
            await fetch(
              "/api/v1/dashboard/overview",
              {
                method: "GET",
                headers: {
                  Authorization:
                    "Bearer " + token
                }
              }
            );

          if (!response.ok) {
            throw new Error(
              "Não foi possível carregar os indicadores."
            );
          }

          const data =
            await response.json();

          const pending =
            data.accessRequests?.pending || 0;

          const approved =
            data.accessRequests?.approved || 0;

          const rejected =
            data.accessRequests?.rejected || 0;

          const totalRequests =
            pending +
            approved +
            rejected;

          data.requestPercentages = {
            pending:
              this._percentage(
                pending,
                totalRequests
              ),

            approved:
              this._percentage(
                approved,
                totalRequests
              ),

            rejected:
              this._percentage(
                rejected,
                totalRequests
              )
          };

          data.loading = false; data.hasData=true; data.loadError=false;

          model.setData(
            data
          );

        } catch (error) {
          model.setProperty("/hasData", false); model.setProperty("/loadError", true);
          console.error(
            "Erro ao carregar dashboard:",
            error
          );

          model.setProperty(
            "/loading",
            false
          );

          MessageToast.show(
            "Não foi possível carregar o dashboard."
          );
        }
      },

      onOpenMyAcknowledgements: function () { this.getOwnerComponent().getRouter().navTo("myAcknowledgements"); },
      onOpenIncidents: function () { this.getOwnerComponent().getRouter().navTo("incidents"); },
      onOpenDocuments: function () { this.getOwnerComponent().getRouter().navTo("documents"); },
      onOpenBackups: function () { this.getOwnerComponent().getRouter().navTo("backups"); },

      _percentage: function (
        value,
        total
      ) {
        if (!total) {
          return 0;
        }

        return Math.round(
          (value / total) * 100
        );
      }

    }
  );
});
