sap.ui.define([
  "sap/ui/core/UIComponent",
  "sap/ui/model/json/JSONModel"
], function (UIComponent, JSONModel) {
  "use strict";

  return UIComponent.extend("brgaap.sga.Component", {

    metadata: {
      manifest: "json"
    },

    init: function () {
      UIComponent.prototype.init.apply(this, arguments);

      this._apiBase = "/api/v1";
      this._accessToken = sessionStorage.getItem("sga.accessToken") || "";

      this.setModel(new JSONModel({
        authenticated: false,
        currentUser: {
          id: "",
          name: "",
          email: "",
          username: "",
          roles: []
        }
      }), "session");

      this.getRouter().initialize();

      this._initializeAuthentication();
    },

    _initializeAuthentication: async function () {
      if (!this._accessToken) {
        this._clearSession();
        this.getRouter().navTo("login", {}, true);
        return;
      }

      try {
        const response = await fetch(
          this._apiBase + "/auth/me",
          {
            method: "GET",
            headers: {
              Authorization: "Bearer " + this._accessToken
            }
          }
        );

        if (!response.ok) {
          throw new Error("Sessão inválida ou expirada.");
        }

        const user = await response.json();

        this._setAuthenticatedUser(user);

        const currentHash = window.location.hash || "";

        if (
          currentHash === "" ||
          currentHash === "#" ||
          currentHash.indexOf("login") >= 0
        ) {
          this.getRouter().navTo("users", {}, true);
        }

      } catch (error) {
        console.error(
          "Erro ao restaurar sessão do SGA:",
          error
        );

        this._clearSession();
        this.getRouter().navTo("login", {}, true);
      }
    },

    login: async function (email, password) {
      const response = await fetch(
        this._apiBase + "/auth/login",
        {
          method: "POST",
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

      this._accessToken = payload.accessToken;

      sessionStorage.setItem(
        "sga.accessToken",
        this._accessToken
      );

      this._setAuthenticatedUser(payload.user);

      return payload.user;
    },

    getAccessToken: async function () {
      if (!this._accessToken) {
        throw new Error("Usuário não autenticado.");
      }

      return this._accessToken;
    },

    logout: async function () {
      try {
        await fetch(
          this._apiBase + "/auth/logout",
          {
            method: "POST"
          }
        );
      } catch (error) {
        console.error(
          "Erro ao encerrar sessão no servidor:",
          error
        );
      } finally {
        this._clearSession();
        this.getRouter().navTo("login", {}, true);
      }
    },

    _setAuthenticatedUser: function (user) {
      const sessionModel = this.getModel("session");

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
      this._accessToken = "";

      sessionStorage.removeItem(
        "sga.accessToken"
      );

      const sessionModel = this.getModel("session");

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
