sap.ui.define([
  "sap/ui/core/UIComponent",
  "sap/ui/model/json/JSONModel",
  "keycloak-js"
], function (UIComponent, JSONModel, KeycloakModule) {
  "use strict";

  const Keycloak = KeycloakModule.default || KeycloakModule;

  return UIComponent.extend("brgaap.sga.Component", {

    metadata: {
      manifest: "json"
    },

    init: function () {
      UIComponent.prototype.init.apply(this, arguments);

      this._keycloak = new Keycloak({
        url: "http://localhost:8081",
        realm: "SGA",
        clientId: "sga-ui"
      });

      this._initializeAuthentication();
    },

    _initializeAuthentication: async function () {
      try {
        const authenticated = await this._keycloak.init({
          onLoad: "login-required",
          pkceMethod: "S256",
          checkLoginIframe: false
        });

        if (!authenticated) {
          await this._keycloak.login();
          return;
        }

        const token = this._keycloak.tokenParsed || {};

        this.setModel(new JSONModel({
          currentUser: {
            name: token.name || token.preferred_username || "",
            email: token.email || "",
            username: token.preferred_username || "",
            roles: token.roles || []
          }
        }), "session");

        this.getRouter().initialize();

      } catch (error) {
        console.error("Erro ao inicializar autenticação do SGA:", error);
      }
    },

    getAccessToken: async function () {
      await this._keycloak.updateToken(30);
      return this._keycloak.token;
    },

    logout: function () {
      return this._keycloak.logout({
        redirectUri: window.location.origin + "/index.html"
      });
    }

  });
});