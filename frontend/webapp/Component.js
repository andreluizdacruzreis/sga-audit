sap.ui.define([
  "sap/ui/core/UIComponent",
  "sap/ui/model/json/JSONModel",
  "brgaap/sga/model/RolePermissions"
], function (UIComponent, JSONModel, RolePermissions) {
  "use strict";

  return UIComponent.extend("brgaap.sga.Component", {

    metadata: {
      manifest: "json"
    },

    init: function () {
      UIComponent.prototype.init.apply(this, arguments);

      this.setModel(new JSONModel({ fullName: "SGA — Sistema de Gestão e Auditoria", versionText: "Carregando versão…", buildText: "" }), "release");
      this._loadReleaseInfo();
      this._apiBase = "/api/v1";
      this._accessToken =
        sessionStorage.getItem("sga.accessToken") || "";

      this._accessTokenExpiresAt =
        sessionStorage.getItem("sga.accessTokenExpiresAt") || "";

      this._refreshPromise = null;
      this._modules = [];
      this._modulePromise = null;

      this.setModel(new JSONModel({
        authenticated: false,
        canAudit: false,
        mustChangePassword: false,
        navigationEnabled: false,
        currentUser: {
          id: "",
          name: "",
          email: "",
          username: "",
          roles: []
        }
      }), "session");

      this.setModel(new JSONModel(RolePermissions.build([], true)), "permissions");
      this.setModel(new JSONModel({unread:0,available:false}), "ticketAlerts");
      this._alertSummaryAt=0;

      this.getRouter().attachBeforeRouteMatched(function (event) {
        if (this.getModel("session").getProperty("/mustChangePassword") && event.getParameter("name") !== "changePassword")
          this.getRouter().navTo("changePassword", {}, true);
        else if (this.getModel("session").getProperty("/authenticated") && !this._isRouteAllowed(event.getParameter("name")))
          this.getRouter().navTo("workCenter", {}, true);
      }.bind(this));
      this.getRouter().getTargets().attachDisplay(this._guardDisplayedTarget, this);
      this.getRouter().initialize();

      this._initializeAuthentication();
      this._moduleTimer = setInterval(function () {
        if (this.getModel("session").getProperty("/authenticated")) this.getAccessToken().catch(function () {});
      }.bind(this), 30000);
      this._moduleFocus = function () { if (this.getModel("session").getProperty("/authenticated")) this.getAccessToken().catch(function () {}); }.bind(this);
      window.addEventListener("focus", this._moduleFocus);
    },

    _loadReleaseInfo: async function () {
      const model = this.getModel("release");
      try {
        const response = await fetch(sap.ui.require.toUrl("brgaap/sga/release.json"), { cache: "no-store" });
        if (!response.ok) throw new Error("Metadados da versão indisponíveis.");
        const data = await response.json();
        if (!data.version || typeof data.version !== "string") throw new Error("Versão não informada.");
        model.setData({ fullName: "SGA — Sistema de Gestão e Auditoria", version: data.version,
          versionText: "Versão " + data.version,
          buildText: data.generatedAt ? "Pacote gerado em " + new Date(data.generatedAt).toLocaleString("pt-BR", { timeZone: "America/Sao_Paulo" }) + " • Brasília" : "Ambiente local",
          buildId: data.buildId || "local" });
      } catch (error) {
        model.setData({ fullName: "SGA — Sistema de Gestão e Auditoria", versionText: "Versão indisponível", buildText: "" });
      }
    },

    _initializeAuthentication: async function () {
      try {
        if (
          !this._accessToken ||
          this._isAccessTokenExpiring()
        ) {
          await this._refreshAccessToken();
        }

        let response = await this._loadCurrentUser();

        if (response.status === 401) {
          await this._refreshAccessToken();

          response = await this._loadCurrentUser();
        }

        if (!response.ok) {
          throw new Error(
            "Sessão inválida ou expirada."
          );
        }

        const user = await response.json();

        this._setAuthenticatedUser(user);
        await this.refreshModules();

        if (user.mustChangePassword) { this.getRouter().navTo("changePassword", {}, true); return; }
        const routeName = (this.getRouter().getRouteInfoByHash(window.location.hash.replace(/^#\/?/, "")) || {}).name;
        if (routeName && !this._isRouteAllowed(routeName)) { this.getRouter().navTo("workCenter", {}, true); return; }
        const currentHash =
          window.location.hash || "";

        if (
          currentHash === "" ||
          currentHash === "#" ||
          currentHash.indexOf("login") >= 0
        ) {
          this.getRouter().navTo(
            "workCenter",
            {},
            true
          );
        }

      } catch (error) {
        console.error(
          "Erro ao restaurar sessão do SGA:",
          error
        );

        this._clearSession();

        this.getRouter().navTo(
          "login",
          {},
          true
        );
      }
    },

    login: async function (email, password) {
      const response = await fetch(
        this._apiBase + "/auth/login",
        {
          method: "POST",
          credentials: "same-origin",
          headers: {
            "Content-Type": "application/json"
          },
          body: JSON.stringify({
            email: email,
            password: password
          })
        }
      );

      let payload = null;

      try {
        payload = await response.json();
      } catch (error) {
        payload = null;
      }

      if (!response.ok) {
        const message =
          payload && payload.message
            ? payload.message
            : "Não foi possível realizar o login.";

        throw new Error(message);
      }

      this._storeAccessToken(
        payload.accessToken,
        payload.expiresAt
      );

      this._setAuthenticatedUser(
        payload.user
      );

      await this.refreshModules();
      return payload.user;
    },

    getAccessToken: async function () {
      try {
        if (
          !this._accessToken ||
          this._isAccessTokenExpiring()
        ) {
          await this._refreshAccessToken();
        }

        if (!this._accessToken) {
          throw new Error(
            "Usuário não autenticado."
          );
        }

        await this.refreshModules();
        return this._accessToken;

      } catch (error) {
        this._clearSession();

        this.getRouter().navTo(
          "login",
          {},
          true
        );

        throw new Error(
          "Sua sessão expirou. Entre novamente."
        );
      }
    },

    logout: async function () {
      try {
        await fetch(
          this._apiBase + "/auth/logout",
          {
            method: "POST",
            credentials: "same-origin"
          }
        );
      } catch (error) {
        console.error(
          "Erro ao encerrar sessão no servidor:",
          error
        );
      } finally {
        this._clearSession();

        this.getRouter().navTo(
          "login",
          {},
          true
        );
      }
    },

    _loadCurrentUser: async function () {
      return fetch(
        this._apiBase + "/auth/me",
        {
          method: "GET",
          credentials: "same-origin",
          headers: {
            Authorization:
              "Bearer " + this._accessToken
          }
        }
      );
    },

    _refreshAccessToken: async function () {
      if (this._refreshPromise) {
        return this._refreshPromise;
      }

      this._refreshPromise = (
        async () => {
          const response = await fetch(
            this._apiBase + "/auth/refresh",
            {
              method: "POST",
              credentials: "same-origin"
            }
          );

          let payload = null;

          try {
            payload = await response.json();
          } catch (error) {
            payload = null;
          }

          if (!response.ok) {
            throw new Error(
              "Não foi possível renovar a sessão."
            );
          }

          if (
            !payload ||
            !payload.accessToken
          ) {
            throw new Error(
              "A API não retornou um novo access token."
            );
          }

          this._storeAccessToken(
            payload.accessToken,
            payload.expiresAt
          );

          if (payload.user) {
            this._setAuthenticatedUser(
              payload.user
            );
          }

          return this._accessToken;
        }
      )();

      try {
        return await this._refreshPromise;
      } finally {
        this._refreshPromise = null;
      }
    },

    _storeAccessToken: function (
      accessToken,
      expiresAt
    ) {
      this._accessToken =
        accessToken || "";

      this._accessTokenExpiresAt =
        expiresAt || "";

      if (this._accessToken) {
        sessionStorage.setItem(
          "sga.accessToken",
          this._accessToken
        );
      } else {
        sessionStorage.removeItem(
          "sga.accessToken"
        );
      }

      if (this._accessTokenExpiresAt) {
        sessionStorage.setItem(
          "sga.accessTokenExpiresAt",
          this._accessTokenExpiresAt
        );
      } else {
        sessionStorage.removeItem(
          "sga.accessTokenExpiresAt"
        );
      }
    },

    _isAccessTokenExpiring: function () {
      if (!this._accessToken) {
        return true;
      }

      const expiresAt =
        this._getAccessTokenExpiryMilliseconds();

      if (!expiresAt) {
        return true;
      }

      const renewalWindowMilliseconds =
        60 * 1000;

      return (
        expiresAt - Date.now()
      ) <= renewalWindowMilliseconds;
    },

    _getAccessTokenExpiryMilliseconds: function () {
      if (this._accessTokenExpiresAt) {
        const configuredExpiration =
          Date.parse(
            this._accessTokenExpiresAt
          );

        if (
          !Number.isNaN(
            configuredExpiration
          )
        ) {
          return configuredExpiration;
        }
      }

      try {
        const parts =
          this._accessToken.split(".");

        if (parts.length !== 3) {
          return 0;
        }

        let payload =
          parts[1]
            .replace(/-/g, "+")
            .replace(/_/g, "/");

        while (
          payload.length % 4 !== 0
        ) {
          payload += "=";
        }

        const decoded =
          JSON.parse(
            atob(payload)
          );

        if (!decoded.exp) {
          return 0;
        }

        return decoded.exp * 1000;

      } catch (error) {
        return 0;
      }
    },

    refreshModules: async function () {
      if (this.getModel("session").getProperty("/mustChangePassword")) return;
      if (this._modulePromise) return this._modulePromise;
      const token = this._accessToken;
      this._modulePromise = (async function () {
        const r = await fetch(this._apiBase + "/auth/modules", { headers: { Authorization: "Bearer " + token }, cache: "no-store" });
        if (!r.ok) throw new Error("Não foi possível atualizar as permissões. Entre novamente.");
        const data = await r.json();
        if (token !== this._accessToken) return;
        this._modules = data.modules || [];
        const permissions = RolePermissions.build(data.isAdmin ? ["SGA.Admin"] : [], false, this._modules);
        this.getModel("permissions").setData(permissions);
        this.refreshTicketAlertSummary(false).catch(function(){});
        this.getModel("session").setProperty("/canAudit", permissions.canAudit);
        const name = (this.getRouter().getRouteInfoByHash(window.location.hash.replace(/^#\/?/, "")) || {}).name;
        if (name && !this._isRouteAllowed(name)) this.getRouter().navTo("workCenter", {}, true);
      }.bind(this))();
      try { await this._modulePromise; } finally { this._modulePromise = null; }
    },

    refreshTicketAlertSummary: async function(force) {
      const model=this.getModel("ticketAlerts"),token=this._accessToken;
      if (!token || !this.getModel("permissions").getProperty("/canTickets")) { model.setData({unread:0,available:false});this._alertSummaryAt=0;return; }
      if(this._alertSummaryBusy || !force && Date.now()-this._alertSummaryAt<60000)return;
      this._alertSummaryBusy=true;this._alertSummaryAt=Date.now();
      try {const r=await fetch(this._apiBase+"/ticket-sla-alerts/summary",{headers:{Authorization:"Bearer "+token},cache:"no-store"});if(!r.ok)throw new Error("Contador indisponível");const d=await r.json();if(token===this._accessToken)model.setData({unread:d.unread,available:true});}
      catch(e){if(token===this._accessToken)model.setData({unread:0,available:false});}
      finally{this._alertSummaryBusy=false;}
    },

    _guardDisplayedTarget: function (event) {
      const session = this.getModel("session");
      if (!session.getProperty("/authenticated")) return;
      const name = event.getParameter("name");
      const view = event.getParameter("view");
      const passwordRequired = session.getProperty("/mustChangePassword");
      const allowed = passwordRequired ? name === "changePassword" : this._isRouteAllowed(name);
      if (view) view.setVisible(allowed);
      if (allowed) return;
      const fallback = passwordRequired ? "changePassword" : "workCenter";
      // Async targets may finish after navTo has already replaced the hash.
      // Display the safe target explicitly even when that hash is unchanged.
      this.getRouter().navTo(fallback, {}, true);
      this.getRouter().getTargets().display(fallback);
    },

    _isRouteAllowed: function (name) {
      // Previa financeira: acesso somente para administradores.
      // Nao concede permissoes na API financeira.
      if (["financeDashboard", "financePersonal", "financeBusiness", "financeAccountsPersonal"].includes(name)) {
        return !!this.getModel("permissions").getProperty("/canAdmin");
      }
      const p = this.getModel("permissions");
      if (name === "workCenter" || name === "compliance") return !!p.getProperty("/canWorkCenter");
      if (["login", "home", "dashboard", "changePassword"].includes(name)) return true;
      if (["modulePermissions", "userModulePermissions"].includes(name)) return !!p.getProperty("/canAdmin");
      if (["notebooks", "userNotebooks"].includes(name)) return !!p.getProperty("/canNotebooks");
      if (name === "knowledge") return !!p.getProperty("/canMyTickets");
      if (name === "myTickets") return !!p.getProperty("/canMyTickets");
      if (name === "ticketSlaAlerts") return !!p.getProperty("/canTickets");
      if (name === "problems") return !!p.getProperty("/canProblems");
      if (name === "changes") return !!p.getProperty("/canChanges");
      if (name === "tickets") return !!p.getProperty("/canTickets");
      if (name === "ticketCategories" || name === "ticketSlas" || name === "ticketCalendars" || name === "ticketSlaContacts") return !!p.getProperty("/canAdmin");
      if (name === "applications") return !!p.getProperty("/canApplications");
      if (name === "deploymentPreview") return !!p.getProperty("/canAdmin");
      if (name === "softwareCatalog") return !!p.getProperty("/canConsultSoftware");
      if (name === "myAcknowledgements") return !!p.getProperty("/canAcknowledge");
      if (name === "incidents") return !!p.getProperty("/canIncidents");
      if (name === "scienceDashboard") return !!p.getProperty("/canDocuments");
      if (name === "ropa" || name === "ropaDashboard" || name === "lgpdActions" || name === "privacyRisks") return !!p.getProperty("/canPrivacy");
      if (name === "controlMatrix") return !!p.getProperty("/canAudit");
      if (name === "documents") return !!p.getProperty("/canDocuments");
      if (name === "backups" || name === "databaseBackups") return !!p.getProperty("/canBackups");
      if (name === "auditTrail") return !!p.getProperty("/canAudit");
      return ["users", "userDetail", "departments", "assets", "accessRequests", "accessReviews", "accessReviewDetail", "temporaryAccesses", "pendingAlerts"].includes(name) && !!p.getProperty("/canAccess");
    },

    destroy: function () {
      clearInterval(this._moduleTimer);
      window.removeEventListener("focus", this._moduleFocus);
      UIComponent.prototype.destroy.apply(this, arguments);
    },

    _setAuthenticatedUser: function (user) {
      this.getModel("permissions").setData(RolePermissions.build(user.roles, !!user.mustChangePassword, this._modules));
      const sessionModel =
        this.getModel("session");

      sessionModel.setProperty("/mustChangePassword", !!user.mustChangePassword);
      sessionModel.setProperty("/navigationEnabled", !user.mustChangePassword);
      sessionModel.setProperty("/canAudit", !user.mustChangePassword && (user.roles || []).some(function (role) { return role === "SGA.Admin" || role === "SGA.Auditor"; }));

      sessionModel.setProperty(
        "/authenticated",
        true
      );

      sessionModel.setProperty(
        "/currentUser",
        {
          id: user.id || "",
          name: user.fullName || "",
          email: user.email || "",
          username: user.email || "",
          roles: user.roles || []
        }
      );
    },

    _clearSession: function () {
      this.getModel("ticketAlerts").setData({unread:0,available:false});this._alertSummaryAt=0;
      this.getModel("permissions").setData(RolePermissions.build([], true));
      this._modules = [];
      this._accessToken = "";
      this._accessTokenExpiresAt = "";
      this._refreshPromise = null;

      sessionStorage.removeItem(
        "sga.accessToken"
      );

      sessionStorage.removeItem(
        "sga.accessTokenExpiresAt"
      );

      const sessionModel =
        this.getModel("session");

      sessionModel.setProperty("/canAudit", false);
      sessionModel.setProperty("/mustChangePassword", false);
      sessionModel.setProperty("/navigationEnabled", false);

      sessionModel.setProperty(
        "/authenticated",
        false
      );

      sessionModel.setProperty(
        "/currentUser",
        {
          id: "",
          name: "",
          email: "",
          username: "",
          roles: []
        }
      );
    }

  });
});
