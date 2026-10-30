sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox",
  "sap/m/Dialog",
  "sap/m/VBox",
  "sap/m/Label",
  "sap/m/Select",
  "sap/ui/core/Item",
  "sap/m/Input",
  "sap/m/TextArea",
  "sap/m/DatePicker",
  "sap/m/Button"
], function (
  Controller,
  JSONModel,
  MessageToast,
  MessageBox,
  Dialog,
  VBox,
  Label,
  Select,
  Item,
  Input,
  TextArea,
  DatePicker,
  Button
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.AccessRequestList",
    {

      _apiBase: "/api/v1",

      // ======================================================
      // INICIALIZAÇÃO
      // ======================================================

      onInit: function () {

        this.getView().setModel(
          new JSONModel({
            items: []
          })
        );

        this.getOwnerComponent().getRouter().getRoute("accessRequests").attachPatternMatched(this._loadAccessRequests, this);
      },

      // ======================================================
      // CARREGAR SOLICITAÇÕES
      // ======================================================

      _loadAccessRequests: async function () {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();
          if (!this.getOwnerComponent().getModel("permissions").getProperty("/canReadRequests")) {
            this.getView().getModel().setProperty("/items", []);
            this.getOwnerComponent().getRouter().navTo("dashboard", {}, true);
            return;
          }


          const response =
            await fetch(
              this._apiBase +
              "/access-requests",
              {
                headers: {
                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                }
              }
            );

          if (!response.ok) {

            throw new Error(
              "Não foi possível carregar as solicitações de acesso."
            );
          }

          const requests =
            await response.json();

          const mappedRequests =
            requests.map(
              function (request) {

                const isPending =
                  request.status === 2;

                return {
                  ...request,
                  requestTypeText: request.ticketId ? "Liberação vinculada a chamado — tratar em Chamados" : request.renewalOfUserAccessId ? "Renovação de acesso temporário" : "Novo acesso",

                  statusText:
                    this._getStatusText(
                      request.status,
                      request.statusName
                    ),

                  statusState:
                    this._getStatusState(
                      request.status
                    ),

                  startDateText:
                    this._formatDate(
                      request.startDate
                    ),

                  endDateText:
                    request.endDate
                      ? this._formatDate(
                          request.endDate
                        )
                      : "Sem expiração",

                  canApprove:
                    isPending && request.canApprove === true && !request.ticketId,

                  canReject:
                    isPending && !request.ticketId,

                  canProvision:
                    request.status === 3 && !request.ticketId
                };

              }.bind(this)
            );

          this
            .getView()
            .getModel()
            .setProperty(
              "/items",
              mappedRequests
            );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao carregar solicitações de acesso."
          );
        }
      },

      // ======================================================
      // APROVAR SOLICITAÇÃO
      // ======================================================

      onApproveAccessRequest: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageAccess")) return;

        const context =
          event
            .getSource()
            .getBindingContext();

        if (!context) {
          return;
        }

        const request =
          context.getObject();

        if (!request) {
          return;
        }

        MessageBox.confirm(
          "Deseja aprovar o acesso de " +
          request.targetUserName +
          " ao sistema/recurso " +
          request.asset +
          " utilizando o perfil " +
          request.profile +
          "?",
          {
            title:
              "Aprovar Solicitação",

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
                    ._approveAccessRequest(
                      request
                    );
                }

              }.bind(this)
          }
        );
      },

      // ======================================================
      // ENVIAR APROVAÇÃO PARA A API
      // ======================================================

      _approveAccessRequest: async function (
        request
      ) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/access-requests/" +
              encodeURIComponent(
                request.id
              ) +
              "/approve",
              {
                method:
                  "POST",

                headers: {
                  "Content-Type":
                    "application/json",

                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                },

                body:
                  JSON.stringify({
                    comment:
                      null
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível aprovar a solicitação.";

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

          await this
            ._loadAccessRequests();

          MessageToast.show(
            "Solicitação aprovada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao aprovar solicitação."
          );
        }
      },

      // ======================================================
      // REJEITAR SOLICITAÇÃO
      // ======================================================

      onRejectAccessRequest: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageAccess")) return;

        const context =
          event
            .getSource()
            .getBindingContext();

        if (!context) {
          return;
        }

        const request =
          context.getObject();

        if (!request) {
          return;
        }

        if (!this._rejectRequestDialog) {
          this._buildRejectRequestDialog();
        }

        this._requestBeingRejected =
          request;

        this._rejectCommentInput
          .setValue("");

        this._rejectRequestDialog
          .setTitle(
            "Rejeitar Solicitação"
          );

        this._rejectRequestDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR DIÁLOGO DE REJEIÇÃO
      // ======================================================

      _buildRejectRequestDialog: function () {

        this._rejectCommentInput =
          new TextArea({
            width:
              "100%",

            rows:
              5,

            growing:
              true,

            growingMaxLines:
              8,

            placeholder:
              "Informe o motivo da rejeição."
          });

        const content =
          new VBox({
            width:
              "100%",

            items: [

              new Label({
                text:
                  "Motivo da rejeição",

                required:
                  true,

                labelFor:
                  this._rejectCommentInput
              }),

              this._rejectCommentInput
            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._rejectRequestButton =
          new Button({
            text:
              "Rejeitar Solicitação",

            type:
              "Reject",

            press:
              this
                ._rejectAccessRequest
                .bind(this)
          });

        this._rejectRequestDialog =
          new Dialog({
            title:
              "Rejeitar Solicitação",

            contentWidth:
              "34rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._rejectRequestButton,

            endButton:
              new Button({
                text:
                  "Cancelar",

                press:
                  function () {

                    this
                      ._rejectRequestDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._rejectRequestDialog
          );
      },

      // ======================================================
      // ENVIAR REJEIÇÃO PARA A API
      // ======================================================

      _rejectAccessRequest: async function () {

        const request =
          this._requestBeingRejected;

        const comment =
          this
            ._rejectCommentInput
            .getValue()
            .trim();

        if (!request) {

          MessageBox.error(
            "Não foi possível identificar a solicitação."
          );

          return;
        }

        if (!comment) {

          MessageBox.warning(
            "Informe o motivo da rejeição."
          );

          return;
        }

        try {

          this
            ._rejectRequestButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/access-requests/" +
              encodeURIComponent(
                request.id
              ) +
              "/reject",
              {
                method:
                  "POST",

                headers: {
                  "Content-Type":
                    "application/json",

                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                },

                body:
                  JSON.stringify({
                    comment:
                      comment
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível rejeitar a solicitação.";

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

          this
            ._rejectRequestDialog
            .close();

          this._requestBeingRejected =
            null;

          await this
            ._loadAccessRequests();

          MessageToast.show(
            "Solicitação rejeitada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao rejeitar solicitação."
          );

        } finally {

          this
            ._rejectRequestButton
            .setEnabled(
              true
            );
        }
      },

      // ======================================================
      // PROVISIONAR ACESSO - ETAPA 1
      // ======================================================

      onProvisionAccessRequest: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageAccess")) return;

        const context =
          event
            .getSource()
            .getBindingContext();

        if (!context) {
          return;
        }

        const request =
          context.getObject();

        if (!request) {
          return;
        }

        MessageBox.confirm(
          "Deseja provisionar o acesso de " +
          request.targetUserName +
          " ao sistema/recurso " +
          request.asset +
          " utilizando o perfil " +
          request.profile +
          "?",
          {
            title:
              "Provisionar Acesso",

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
                    ._provisionAccessRequest(
                      request
                    );
                }

              }.bind(this)
          }
        );
      },

      // ======================================================
      // ENVIAR PROVISIONAMENTO PARA A API
      // ======================================================

      _provisionAccessRequest: async function (
        request
      ) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/access-requests/" +
              encodeURIComponent(
                request.id
              ) +
              "/provision",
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
              "Não foi possível provisionar o acesso.";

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

          await this
            ._loadAccessRequests();

          MessageToast.show(
            "Acesso provisionado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao provisionar acesso."
          );
        }
      },

      // ======================================================
      // NOVA SOLICITAÇÃO
      // ======================================================

      onCreateAccessRequest: async function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageAccess")) return;

        try {

          if (!this._createRequestDialog) {
            this._buildCreateRequestDialog();
          }

          await this._loadRequestFormData();

          this._requestScopeInput
            .setValue(
              "Corporativo"
            );

          this._requestEnvironmentInput
            .setValue(
              "PRD"
            );

          this._requestJustificationInput
            .setValue("");

          this._requestStartDate
            .setDateValue(
              new Date()
            );

          this._requestEndDate
            .setDateValue(
              null
            );

          this
            ._createRequestDialog
            .open();

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível preparar a nova solicitação."
          );
        }
      },

      // ======================================================
      // CONSTRUIR FORMULÁRIO
      // ======================================================

      _buildCreateRequestDialog: function () {

        this._requestTargetUserSelect =
          new Select({
            width:
              "100%"
          });

        this._requestAssetSelect =
          new Select({
            width:
              "100%",

            change:
              this
                ._onRequestAssetChange
                .bind(this)
          });

        this._requestProfileSelect =
          new Select({
            width:
              "100%"
          });

        this._requestScopeInput =
          new Input({
            width:
              "100%",

            placeholder:
              "Ex.: Corporativo"
          });

        this._requestEnvironmentInput =
          new Input({
            width:
              "100%",

            placeholder:
              "Ex.: PRD"
          });

        this._requestJustificationInput =
          new TextArea({
            width:
              "100%",

            rows:
              4,

            growing:
              true,

            growingMaxLines:
              7,

            placeholder:
              "Informe a justificativa para a concessão do acesso."
          });

        this._requestStartDate =
          new DatePicker({
            width:
              "100%",

            displayFormat:
              "dd/MM/yyyy",

            valueFormat:
              "yyyy-MM-dd"
          });

        this._requestEndDate =
          new DatePicker({
            width:
              "100%",

            displayFormat:
              "dd/MM/yyyy",

            valueFormat:
              "yyyy-MM-dd"
          });

        const content =
          new VBox({
            width:
              "100%",

            items: [

              new Label({
                text:
                  "Usuário que receberá o acesso",

                required:
                  true,

                labelFor:
                  this._requestTargetUserSelect
              }),

              this._requestTargetUserSelect,

              new Label({
                text:
                  "Sistema / Recurso",

                required:
                  true,

                labelFor:
                  this._requestAssetSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestAssetSelect,

              new Label({
                text:
                  "Perfil de Acesso",

                required:
                  true,

                labelFor:
                  this._requestProfileSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestProfileSelect,

              new Label({
                text:
                  "Escopo",

                required:
                  true,

                labelFor:
                  this._requestScopeInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestScopeInput,

              new Label({
                text:
                  "Ambiente",

                required:
                  true,

                labelFor:
                  this._requestEnvironmentInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestEnvironmentInput,

              new Label({
                text:
                  "Data de início",

                required:
                  true,

                labelFor:
                  this._requestStartDate
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestStartDate,

              new Label({
                text:
                  "Data de término",

                labelFor:
                  this._requestEndDate
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestEndDate,

              new Label({
                text:
                  "Justificativa",

                required:
                  true,

                labelFor:
                  this._requestJustificationInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._requestJustificationInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveRequestButton =
          new Button({
            text:
              "Enviar Solicitação",

            type:
              "Emphasized",

            press:
              this
                ._saveAccessRequest
                .bind(this)
          });

        this._createRequestDialog =
          new Dialog({
            title:
              "Nova Solicitação de Acesso",

            contentWidth:
              "40rem",

            contentHeight:
              "42rem",

            verticalScrolling:
              true,

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveRequestButton,

            endButton:
              new Button({
                text:
                  "Cancelar",

                press:
                  function () {

                    this
                      ._createRequestDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._createRequestDialog
          );
      },

      // ======================================================
      // CARREGAR DADOS DO FORMULÁRIO
      // ======================================================

      _loadRequestFormData: async function () {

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

        const usersResponse =
          await fetch(
            this._apiBase +
            "/users",
            {
              headers
            }
          );

        if (!usersResponse.ok) {

          throw new Error(
            "Não foi possível carregar os usuários."
          );
        }

        const users =
          await usersResponse.json();

        const assetsResponse =
          await fetch(
            this._apiBase +
            "/assets",
            {
              headers
            }
          );

        if (!assetsResponse.ok) {

          throw new Error(
            "Não foi possível carregar os sistemas e recursos."
          );
        }

        const assets =
          await assetsResponse.json();

        const activeUsers =
          users.filter(
            function (user) {

              return (
                user.status ===
                "Active"
                ||
                user.status ===
                2
              );
            }
          );

        const activeAssets =
          assets.filter(
            function (asset) {
              return asset.isActive;
            }
          );

        this
          ._requestTargetUserSelect
          .destroyItems();

        activeUsers.forEach(
          function (user) {

            this
              ._requestTargetUserSelect
              .addItem(
                new Item({
                  key:
                    user.id,

                  text:
                    user.fullName +
                    " - " +
                    user.corporateEmail
                })
              );

          }.bind(this)
        );

        this
          ._requestAssetSelect
          .destroyItems();

        activeAssets.forEach(
          function (asset) {

            this
              ._requestAssetSelect
              .addItem(
                new Item({
                  key:
                    asset.id,

                  text:
                    asset.name
                })
              );

          }.bind(this)
        );

        if (
          activeAssets.length > 0
        ) {

          this
            ._requestAssetSelect
            .setSelectedKey(
              activeAssets[0].id
            );

          await this
            ._loadRequestProfiles(
              activeAssets[0].id
            );

        } else {

          this
            ._requestProfileSelect
            .destroyItems();
        }
      },

      // ======================================================
      // TROCA DE SISTEMA / RECURSO
      // ======================================================

      _onRequestAssetChange: async function () {

        const assetId =
          this
            ._requestAssetSelect
            .getSelectedKey();

        if (!assetId) {

          this
            ._requestProfileSelect
            .destroyItems();

          return;
        }

        try {

          await this
            ._loadRequestProfiles(
              assetId
            );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível carregar os perfis."
          );
        }
      },

      // ======================================================
      // CARREGAR PERFIS
      // ======================================================

      _loadRequestProfiles: async function (
        assetId
      ) {

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase +
            "/access-profiles?assetId=" +
            encodeURIComponent(
              assetId
            ),
            {
              headers: {
                "Accept":
                  "application/json",

                "Authorization":
                  "Bearer " + token
              }
            }
          );

        if (!response.ok) {

          throw new Error(
            "Não foi possível carregar os perfis de acesso."
          );
        }

        const profiles =
          await response.json();

        const activeProfiles =
          profiles.filter(
            function (profile) {
              return profile.isActive;
            }
          );

        this
          ._requestProfileSelect
          .destroyItems();

        activeProfiles.forEach(
          function (profile) {

            this
              ._requestProfileSelect
              .addItem(
                new Item({
                  key:
                    profile.id,

                  text:
                    profile.name
                })
              );

          }.bind(this)
        );

        if (
          activeProfiles.length > 0
        ) {

          this
            ._requestProfileSelect
            .setSelectedKey(
              activeProfiles[0].id
            );
        }
      },

      // ======================================================
      // SALVAR SOLICITAÇÃO
      // ======================================================

      _saveAccessRequest: async function () {

        const targetUserId =
          this
            ._requestTargetUserSelect
            .getSelectedKey();

        const assetId =
          this
            ._requestAssetSelect
            .getSelectedKey();

        const profileId =
          this
            ._requestProfileSelect
            .getSelectedKey();

        const scope =
          this
            ._requestScopeInput
            .getValue()
            .trim();

        const environment =
          this
            ._requestEnvironmentInput
            .getValue()
            .trim()
            .toUpperCase();

        const justification =
          this
            ._requestJustificationInput
            .getValue()
            .trim();

        const startDate =
          this
            ._requestStartDate
            .getValue();

        const endDate =
          this
            ._requestEndDate
            .getValue();

        if (!targetUserId) {

          MessageBox.warning(
            "Selecione o usuário que receberá o acesso."
          );

          return;
        }

        if (!assetId) {

          MessageBox.warning(
            "Selecione o sistema ou recurso."
          );

          return;
        }

        if (!profileId) {

          MessageBox.warning(
            "Selecione o perfil de acesso."
          );

          return;
        }

        if (!scope) {

          MessageBox.warning(
            "Informe o escopo."
          );

          return;
        }

        if (!environment) {

          MessageBox.warning(
            "Informe o ambiente."
          );

          return;
        }

        if (!startDate) {

          MessageBox.warning(
            "Informe a data de início."
          );

          return;
        }

        if (!justification) {

          MessageBox.warning(
            "Informe a justificativa."
          );

          return;
        }

        try {

          this
            ._saveRequestButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const usersResponse =
            await fetch(
              this._apiBase +
              "/users",
              {
                headers: {
                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                }
              }
            );

          if (!usersResponse.ok) {

            throw new Error(
              "Não foi possível identificar o solicitante."
            );
          }

          const users =
            await usersResponse.json();

          const session =
            this
              .getOwnerComponent()
              .getModel(
                "session"
              );

          const currentEmail =
            session
              ? session.getProperty(
                  "/currentUser/email"
                )
              : "";

          const requester =
            users.find(
              function (user) {

                return (
                  user.corporateEmail &&
                  currentEmail &&
                  user.corporateEmail
                    .toLowerCase() ===
                  currentEmail
                    .toLowerCase()
                );
              }
            );

          if (!requester) {

            throw new Error(
              "O usuário autenticado não foi localizado no cadastro do SGA."
            );
          }

          const response =
            await fetch(
              this._apiBase +
              "/access-requests",
              {
                method:
                  "POST",

                headers: {
                  "Content-Type":
                    "application/json",

                  "Accept":
                    "application/json",

                  "Authorization":
                    "Bearer " + token
                },

                body:
                  JSON.stringify({
                    requesterUserId:
                      requester.id,

                    targetUserId:
                      targetUserId,

                    assetId:
                      assetId,

                    profileId:
                      profileId,

                    scope:
                      scope,

                    environment:
                      environment,

                    justification:
                      justification,

                    startDate:
                      startDate,

                    endDate:
                      endDate || null
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível criar a solicitação de acesso.";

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

          this
            ._createRequestDialog
            .close();

          await this
            ._loadAccessRequests();

          MessageToast.show(
            "Solicitação de acesso enviada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao criar solicitação de acesso."
          );

        } finally {

          this
            ._saveRequestButton
            .setEnabled(
              true
            );
        }
      },

      // ======================================================
      // STATUS DA SOLICITAÇÃO
      // ======================================================

      _getStatusText: function (
        status,
        statusName
      ) {

        switch (status) {

          case 1:
            return "Rascunho";

          case 2:
            return "Pendente de Aprovação";

          case 3:
            return "Aprovada";

          case 4:
            return "Rejeitada";

          case 5:
            return "Provisionada";

          case 6:
            return "Revogada";

          case 7:
            return "Cancelada";

          default:
            return statusName ||
              "Não informado";
        }
      },

      // ======================================================
      // COR DO STATUS
      // ======================================================

      _getStatusState: function (
        status
      ) {

        switch (status) {

          case 1:
            return "None";

          case 2:
            return "Warning";

          case 3:
            return "Success";

          case 4:
            return "Error";

          case 5:
            return "Success";

          case 6:
            return "Error";

          case 7:
            return "None";

          default:
            return "None";
        }
      },

      // ======================================================
      // FORMATAÇÃO DE DATA
      // ======================================================

      _formatDate: function (
        value
      ) {

        if (!value) {
          return "";
        }

        const parts =
          String(value)
            .substring(
              0,
              10
            )
            .split("-");

        if (
          parts.length !== 3
        ) {
          return value;
        }

        return (
          parts[2] +
          "/" +
          parts[1] +
          "/" +
          parts[0]
        );
      }

    }
  );
});
