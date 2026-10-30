sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/m/MessageBox",
  "sap/m/MessageToast"
], function (
  Controller,
  MessageBox,
  MessageToast
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.Login",
    {

      onInit: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .getRoute("login")
          .attachPatternMatched(
            this._onRouteMatched,
            this
          );
      },

      _onRouteMatched: function () {
        const sessionModel =
          this
            .getOwnerComponent()
            .getModel("session");

        if (
          sessionModel.getProperty(
            "/authenticated"
          )
        ) {
          this
            .getOwnerComponent()
            .getRouter()
            .navTo(
              sessionModel.getProperty("/mustChangePassword") ? "changePassword" : "workCenter",
              {},
              true
            );
        }
      },

      onLogin: async function () {
        const email =
          this
            .byId("emailInput")
            .getValue()
            .trim();

        const password =
          this
            .byId("passwordInput")
            .getValue();

        if (!email || !password) {
          MessageBox.warning(
            "Informe o e-mail e a senha."
          );
          return;
        }

        const button =
          this.byId("loginButton");

        button.setEnabled(false);
        button.setText("Entrando...");

        try {
          await this
            .getOwnerComponent()
            .login(
              email,
              password
            );

          this
            .byId("passwordInput")
            .setValue("");

          MessageToast.show(
            "Login realizado com sucesso."
          );

          this
            .getOwnerComponent()
            .getRouter()
            .navTo(
              this.getOwnerComponent().getModel("session").getProperty("/mustChangePassword") ? "changePassword" : "workCenter",
              {},
              true
            );

        } catch (error) {
          MessageBox.error(
            error.message ||
            "Não foi possível realizar o login."
          );

        } finally {
          button.setEnabled(true);
          button.setText("Entrar");
        }
      }

    }
  );
});
