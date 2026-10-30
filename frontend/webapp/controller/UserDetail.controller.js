sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageBox",
  "sap/m/MessageToast",
  "brgaap/sga/controller/UserOffboarding",
  "sap/m/Dialog", "sap/m/Input", "sap/m/VBox", "sap/m/Text", "sap/m/Button", "sap/m/Label"
], function (
  Controller,
  JSONModel,
  MessageBox,
  MessageToast, UserOffboarding, Dialog, Input, VBox, Text, Button, Label
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.UserDetail",
    {
      onModules: function () { if (this._userId) this.getOwnerComponent().getRouter().navTo("userModulePermissions", {userId: this._userId}); },

      onNotebooks: function () { if (this._userId) this.getOwnerComponent().getRouter().navTo("userNotebooks", { userId: this._userId }); },

      onOffboardUser: function () { return UserOffboarding.open(this); },

      onInit: function () {
        this.getView().setModel(new JSONModel({ visible: false, canCreate: false, canReset: false, canManageRoles: false, selectedRoles: [], roleReason: "", roleRevision: "", statusText: "", busy: false }), "loginAccount");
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

          this._userId = id;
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

          await this._loadLoginAccount(id);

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

      _loadLoginAccount: async function (id) {
        const model = this.getView().getModel("loginAccount");
        model.setData({ visible: false, canCreate: false, canReset: false, canManageRoles: false, selectedRoles: [], roleReason: "", roleRevision: "", statusText: "", busy: false });
        const token = await this.getOwnerComponent().getAccessToken();
        const roles = this.getOwnerComponent().getModel("session").getProperty("/currentUser/roles") || [];
        if (!roles.includes("SGA.Admin")) return;
        const response = await fetch("/api/v1/users/" + encodeURIComponent(id) + "/login-account", {
          headers: { Authorization: "Bearer " + token }, cache: "no-store"
        });
        if (response.status === 403) return;
        if (!response.ok) { MessageBox.error("Não foi possível consultar a conta de login."); return; }
        const data = await response.json();
        if (this._userId !== id) return;
        model.setData({ visible: true, canCreate: data.canCreate, canReset: data.canReset, busy: false, canManageRoles: data.canManageRoles,
          selectedRoles: data.roles.filter(function (role) { return ["SGA.User", "SGA.AccessManager", "SGA.Auditor"].includes(role); }),
          roleRevision: data.roleRevision, roleReason: "",
          statusText: data.exists ? "Conta de login existente — " + data.email + " — " + data.roles.join(", ")
            : data.canCreate ? "Este cadastro ainda não possui conta de login." : "Ative o cadastro para criar uma conta de login." });
      },
      onSaveLoginRoles: function () {
        const model = this.getView().getModel("loginAccount");
        if (!model.getProperty("/canManageRoles") || model.getProperty("/busy")) return;
        const id = this.getView().getModel().getProperty("/id");
        const roles = (model.getProperty("/selectedRoles") || []).slice();
        const reason = (model.getProperty("/roleReason") || "").trim();
        const revision = model.getProperty("/roleRevision");
        if (!roles.length || !reason) { MessageBox.warning("Selecione ao menos um perfil e informe a justificativa."); return; }
        MessageBox.confirm("Salvar os perfis de login selecionados? O usuário precisará entrar novamente.", {
          onClose: async function (action) {
            if (action !== MessageBox.Action.OK) return;
            model.setProperty("/busy", true);
            try {
              const token = await this.getOwnerComponent().getAccessToken();
              const response = await fetch("/api/v1/users/" + encodeURIComponent(id) + "/login-roles", {
                method: "POST", headers: {Authorization: "Bearer " + token, "Content-Type": "application/json"},
                body: JSON.stringify({roles: roles, justification: reason, expectedRevision: revision})
              });
              const data = await response.json().catch(function () { return {}; });
              if (!response.ok) throw new Error(data.message || "Não foi possível atualizar os perfis.");
              if (this._userId === id) await this._loadLoginAccount(id);
              MessageBox.success(data.message || "Perfis atualizados.");
            } catch (error) { MessageBox.error(error.message); }
            finally { model.setProperty("/busy", false); }
          }.bind(this)
        });
      },
      onCreateLogin: function () { this._loginPasswordDialog(false); },
      onResetLogin: function () { this._loginPasswordDialog(true); },
      _loginPasswordDialog: function (reset) {
        const user = this.getView().getModel().getData();
        const id = user.id;
        if (!id || !this.getView().getModel("loginAccount").getProperty(reset ? "/canReset" : "/canCreate")) return;
        const password = new Input({ type: "Password", maxLength: 128, width: "100%" });
        const confirm = new Input({ type: "Password", maxLength: 128, width: "100%" });
        const dialog = new Dialog({ title: reset ? "Redefinir senha de login" : "Criar conta de login", contentWidth: "30rem", content: [
          new VBox({ items: [new Text({ text: user.fullName + " — " + user.corporateEmail }),
            new Text({ text: reset ? "A troca será obrigatória no próximo acesso. A redefinição invalida as sessões e remove o bloqueio por tentativas. Use 12 caracteres ou mais, maiúscula, minúscula, número e símbolo." : "Permissão: SGA.User. A troca será obrigatória no primeiro acesso. Use 12 caracteres ou mais, maiúscula, minúscula, número e símbolo." }),
            new Label({ text: reset ? "Senha temporária" : "Senha inicial", labelFor: password.getId() }), password,
            new Label({ text: "Confirmar senha", labelFor: confirm.getId() }), confirm] }).addStyleClass("sapUiSmallMargin")
        ] });
        const create = new Button({ text: reset ? "Redefinir senha" : "Criar conta", type: "Emphasized", press: async function () {
          const value = password.getValue();
          if (value !== confirm.getValue()) { MessageToast.show("As senhas não coincidem."); return; }
          if (value.length < 12 || !/[A-Z]/.test(value) || !/[a-z]/.test(value) || !/[0-9]/.test(value) || !/[^a-zA-Z0-9]/.test(value)) {
            MessageToast.show("A senha não atende aos requisitos informados."); return;
          }
          create.setEnabled(false); dialog.setBusy(true);
          try {
            const token = await this.getOwnerComponent().getAccessToken();
            const response = await fetch("/api/v1/users/" + encodeURIComponent(id) + (reset ? "/reset-password" : "/login-account"), {
              method: "POST", headers: { Authorization: "Bearer " + token, "Content-Type": "application/json" },
              body: JSON.stringify(reset ? { newPassword: value } : { password: value })
            });
            const data = await response.json().catch(function () { return {}; });
            if (!response.ok) throw new Error(data.message || "Não foi possível criar a conta de login.");
            password.setValue(""); confirm.setValue(""); dialog.close();
            if (this._userId === id) await this._loadLoginAccount(id);
            MessageBox.success(reset ? "Senha redefinida. A troca será obrigatória no próximo acesso." : "Conta criada com SGA.User. A troca de senha será obrigatória no primeiro acesso.");
          } catch (error) { MessageBox.error(error.message); }
          finally { if (!dialog.isDestroyed()) { dialog.setBusy(false); create.setEnabled(true); } }
        }.bind(this) });
        dialog.setBeginButton(create);
        dialog.setEndButton(new Button({ text: "Cancelar", press: function () { if (!dialog.getBusy()) dialog.close(); } }));
        dialog.attachAfterClose(function () { password.setValue(""); confirm.setValue(""); dialog.destroy(); });
        this.getView().addDependent(dialog); dialog.open();
      },

      onRevokeAccess: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageAccess")) return;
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
