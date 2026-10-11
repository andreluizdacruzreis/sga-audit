sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageBox",
  "sap/m/MessageToast"
], function (
  Controller,
  JSONModel,
  MessageBox,
  MessageToast
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.UserDetail",
    {
      onInit: function () {
        this
          .getOwnerComponent()
          .getRouter()
          .getRoute("userDetail")
          .attachPatternMatched(
            this._onMatched,
            this
          );
      },

      _onMatched: async function (event) {
        try {
          const id =
            event
              .getParameter("arguments")
              .userId;

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const headers = {
            "Accept":
              "application/json",

            "Authorization":
              "Bearer " + token
          };

          const [
            usersResponse,
            accessesResponse
          ] =
            await Promise.all([
              fetch(
                "/api/v1/users",
                {
                  headers:
                    headers
                }
              ),

              fetch(
                "/api/v1/users/" +
                encodeURIComponent(id) +
                "/accesses",
                {
                  headers:
                    headers
                }
              )
            ]);

          if (!usersResponse.ok) {
            throw new Error(
              "Não foi possível carregar os dados do usuário."
            );
          }

          if (!accessesResponse.ok) {
            throw new Error(
              "Não foi possível carregar os acessos do usuário."
            );
          }

          const users =
            await usersResponse.json();

          const accesses =
            await accessesResponse.json();

          const user =
            users.find(
              function (item) {
                return item.id === id;
              }
            ) || {};

          this
            .getView()
            .setModel(
              new JSONModel({
                ...user,
                accesses:
                  accesses
              })
            );

        } catch (error) {

          console.error(
            "Erro ao carregar detalhes do usuário:",
            error
          );

          this
            .getView()
            .setModel(
              new JSONModel({
                accesses: []
              })
            );

          MessageBox.error(
            error.message ||
            "Erro ao carregar os detalhes do usuário."
          );
        }
      },

      onRevokeAccess: function (event) {
        const context =
          event
            .getSource()
            .getBindingContext();

        if (!context) {
          return;
        }

        const access =
          context.getObject();

        if (!access) {
          return;
        }

        MessageBox.confirm(
          "Deseja revogar o acesso ao sistema/recurso " +
          access.asset +
          " utilizando o perfil " +
          access.profile +
          "?",
          {
            title:
              "Revogar acesso",

            emphasizedAction:
              MessageBox.Action.OK,

            actions: [
              MessageBox.Action.OK,
              MessageBox.Action.CANCEL
            ],

            onClose:
              function (action) {

                if (
                  action ===
                  MessageBox.Action.OK
                ) {

                  this
                    ._revokeAccess(
                      access
                    );
                }

              }.bind(this)
          }
        );
      },

      _revokeAccess: async function (access) {
        try {
          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              "/api/v1/user-accesses/" +
              encodeURIComponent(
                access.id
              ) +
              "/revoke",
              {
                method:
                  "POST",

                headers: {
                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                }
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível revogar o acesso.";

            if (responseText) {

              try {

                const error =
                  JSON.parse(
                    responseText
                  );

                if (error.message) {
                  message =
                    error.message;
                }

              } catch (parseError) {

                message =
                  responseText;
              }
            }

            throw new Error(
              message
            );
          }

          const model =
            this
              .getView()
              .getModel();

          const data =
            model.getData();

          data.accesses =
            (data.accesses || [])
              .filter(
                function (item) {
                  return item.id !== access.id;
                }
              );

          model.setData(
            data
          );

          MessageToast.show(
            "Acesso revogado com sucesso."
          );

        } catch (error) {

          console.error(
            "Erro ao revogar acesso:",
            error
          );

          MessageBox.error(
            error.message ||
            "Erro ao revogar o acesso."
          );
        }
      },

      onBack: function () {
        history.go(-1);
      }
    }
  );
});
