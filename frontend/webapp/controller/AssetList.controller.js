sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox",
  "sap/ui/model/Filter",
  "sap/ui/model/FilterOperator",
  "sap/m/Dialog",
  "sap/m/VBox",
  "sap/m/HBox",
  "sap/m/Label",
  "sap/m/Input",
  "sap/m/TextArea",
  "sap/m/Select",
  "sap/m/MultiComboBox",
  "sap/ui/core/Item",
  "sap/m/Button",
  "sap/m/List",
  "sap/m/CustomListItem",
  "sap/m/Text",
  "sap/m/ObjectStatus",
  "sap/m/Title"
], function (
  Controller,
  JSONModel,
  MessageToast,
  MessageBox,
  Filter,
  FilterOperator,
  Dialog,
  VBox,
  HBox,
  Label,
  Input,
  TextArea,
  Select,
  MultiComboBox,
  Item,
  Button,
  List,
  CustomListItem,
  Text,
  ObjectStatus,
  Title
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.AssetList",
    {

onLicenses: function(){var c=this;sap.ui.require(["brgaap/sga/model/TicketAccess"],function(TicketAccess){TicketAccess.administration(c,"licenses");});},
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

        this._loadAssets();
      },

      // ======================================================
      // CARREGAR SISTEMAS / RECURSOS
      // ======================================================

      _loadAssets: async function () {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase + "/assets",
              {
                headers: {
                  "Accept": "application/json",
                  "Authorization": "Bearer " + token
                }
              }
            );

          if (!response.ok) {
            throw new Error(
              "Não foi possível carregar os sistemas e recursos."
            );
          }

          const assets =
            await response.json();

          const mappedAssets =
            assets.map(
              function (asset) {

                return {
                  ...asset,

                  kindText:
                    this._getKindText(
                      asset.kind
                    ),

                  kindState:
                    this._getKindState(
                      asset.kind
                    ),

                  originText:
                    this._getOriginText(
                      asset.origin
                    ),

                  criticalityText:
                    this._getCriticalityText(
                      asset.criticality
                    ),

                  criticalityState:
                    this._getCriticalityState(
                      asset.criticality
                    ),

                  statusText:
                    asset.isActive
                      ? "Ativo"
                      : "Inativo",

                  statusState:
                    asset.isActive
                      ? "Success"
                      : "Error",

                  canActivate:
                    !asset.isActive,

                  canDeactivate:
                    asset.isActive
                };
              }.bind(this)
            );

          this
            .getView()
            .getModel()
            .setProperty(
              "/items",
              mappedAssets
            );

        } catch (error) {

          MessageToast.show(
            error.message ||
            "Erro ao carregar sistemas e recursos."
          );
        }
      },

      // ======================================================
      // PESQUISA
      // ======================================================

      onSearch: function (event) {

        const value =
          event.getParameter("query") ||
          event.getParameter("newValue") ||
          "";

        const binding =
          this
            .byId("assetsTable")
            .getBinding("items");

        if (!value) {

          binding.filter([]);

          return;
        }

        binding.filter(
          new Filter({
            filters: [

              new Filter(
                "name",
                FilterOperator.Contains,
                value
              ),

              new Filter(
                "description",
                FilterOperator.Contains,
                value
              ),

              new Filter(
                "kindText",
                FilterOperator.Contains,
                value
              ),

              new Filter(
                "originText",
                FilterOperator.Contains,
                value
              ),

              new Filter(
                "environment",
                FilterOperator.Contains,
                value
              ),

              new Filter(
                "criticalityText",
                FilterOperator.Contains,
                value
              )

            ],

            and: false
          })
        );
      },

      // ======================================================
      // TIPO
      // ======================================================

      _getKindText: function (kind) {

        switch (kind) {

          case 1:
            return "Sistema";

          case 2:
            return "Recurso";

          default:
            return "Não informado";
        }
      },

      _getKindState: function (kind) {

        switch (kind) {

          case 1:
            return "Information";

          case 2:
            return "None";

          default:
            return "None";
        }
      },

      // ======================================================
      // ORIGEM
      // ======================================================

      _getOriginText: function (origin) {

        switch (origin) {

          case 1:
            return "Interno";

          case 2:
            return "Terceiro";

          default:
            return "Não informado";
        }
      },

      // ======================================================
      // CRITICIDADE
      // ======================================================

      _getCriticalityText: function (criticality) {

        switch (criticality) {

          case 1:
            return "Baixa";

          case 2:
            return "Média";

          case 3:
            return "Alta";

          case 4:
            return "Crítica";

          default:
            return "Não informada";
        }
      },

      _getCriticalityState: function (criticality) {

        switch (criticality) {

          case 1:
            return "Success";

          case 2:
            return "Information";

          case 3:
            return "Warning";

          case 4:
            return "Error";

          default:
            return "None";
        }
      },

      // ======================================================
      // RISCO DA PERMISSÃO
      // ======================================================

      _getRiskText: function (risk) {

        switch (risk) {

          case 1:
            return "Baixo";

          case 2:
            return "Médio";

          case 3:
            return "Alto";

          case 4:
            return "Crítico";

          default:
            return "Não informado";
        }
      },

      _getRiskState: function (risk) {

        switch (risk) {

          case 1:
            return "Success";

          case 2:
            return "Information";

          case 3:
            return "Warning";

          case 4:
            return "Error";

          default:
            return "None";
        }
      },

      // ======================================================
      // NOVO SISTEMA / RECURSO
      // ======================================================

      onCreateAsset: function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        if (!this._createAssetDialog) {
          this._buildCreateAssetDialog();
        }

        this._assetNameInput.setValue("");

        this._assetKindSelect
          .setSelectedKey("1");

        this._assetOriginSelect
          .setSelectedKey("1");

        this._assetCriticalitySelect
          .setSelectedKey("2");

        this._createAssetDialog.open();
      },

      // ======================================================
      // CONSTRUIR CADASTRO DE SISTEMA / RECURSO
      // ======================================================

      _buildCreateAssetDialog: function () {

        this._assetNameInput =
          new Input({
            width: "100%",
            placeholder: "Ex.: Microsoft 365"
          });

        this._assetKindSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Sistema"
              }),

              new Item({
                key: "2",
                text: "Recurso"
              })

            ]
          });

        this._assetOriginSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Interno"
              }),

              new Item({
                key: "2",
                text: "Terceiro"
              })

            ]
          });

        this._assetCriticalitySelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Baixa"
              }),

              new Item({
                key: "2",
                text: "Média"
              }),

              new Item({
                key: "3",
                text: "Alta"
              }),

              new Item({
                key: "4",
                text: "Crítica"
              })

            ]
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text:
                  "Nome do sistema ou recurso",
                required: true,
                labelFor:
                  this._assetNameInput
              }),

              this._assetNameInput,

              new Label({
                text: "Tipo",
                required: true,
                labelFor:
                  this._assetKindSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._assetKindSelect,

              new Label({
                text: "Origem",
                required: true,
                labelFor:
                  this._assetOriginSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._assetOriginSelect,

              new Label({
                text: "Criticidade",
                required: true,
                labelFor:
                  this._assetCriticalitySelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._assetCriticalitySelect

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveAssetButton =
          new Button({
            text: "Cadastrar",
            type: "Emphasized",

            press:
              this._saveAsset.bind(this)
          });

        this._createAssetDialog =
          new Dialog({

            title:
              "Novo Sistema / Recurso",

            contentWidth:
              "34rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveAssetButton,

            endButton:
              new Button({

                text: "Cancelar",

                press:
                  function () {

                    this
                      ._createAssetDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._createAssetDialog
          );
      },

      // ======================================================
      // SALVAR SISTEMA / RECURSO
      // ======================================================

      _saveAsset: async function () {

        const name =
          this
            ._assetNameInput
            .getValue()
            .trim();

        const kind =
          Number(
            this
              ._assetKindSelect
              .getSelectedKey()
          );

        const origin =
          Number(
            this
              ._assetOriginSelect
              .getSelectedKey()
          );

        const criticality =
          Number(
            this
              ._assetCriticalitySelect
              .getSelectedKey()
          );

        if (!name) {

          MessageBox.warning(
            "Informe o nome do sistema ou recurso."
          );

          return;
        }

        try {

          this
            ._saveAssetButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase + "/assets",
              {
                method: "POST",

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
                    name,
                    kind,
                    origin,
                    criticality
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível cadastrar o sistema ou recurso.";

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

            throw new Error(message);
          }

          this
            ._createAssetDialog
            .close();

          await this._loadAssets();

          MessageToast.show(
            "Sistema / Recurso cadastrado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao cadastrar sistema ou recurso."
          );

        } finally {

          this
            ._saveAssetButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // EDITAR SISTEMA / RECURSO
      // ======================================================

      onEditAsset: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const asset =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        this._editingAsset =
          asset;

        if (!this._editAssetDialog) {
          this._buildEditAssetDialog();
        }

        this
          ._editAssetNameInput
          .setValue(
            asset.name || ""
          );

        this
          ._editAssetKindSelect
          .setSelectedKey(
            String(asset.kind)
          );

        this
          ._editAssetOriginSelect
          .setSelectedKey(
            String(asset.origin)
          );

        this
          ._editAssetCriticalitySelect
          .setSelectedKey(
            String(asset.criticality)
          );

        this
          ._editAssetEnvironmentInput
          .setValue(
            asset.environment || "PRD"
          );

        this
          ._editAssetDescriptionInput
          .setValue(
            asset.description || ""
          );

        this
          ._editAssetDialog
          .setTitle(
            "Editar Sistema / Recurso - " +
            asset.name
          );

        this
          ._editAssetDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR EDIÇÃO DE SISTEMA / RECURSO
      // ======================================================

      _buildEditAssetDialog: function () {

        this._editAssetNameInput =
          new Input({
            width: "100%"
          });

        this._editAssetKindSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Sistema"
              }),

              new Item({
                key: "2",
                text: "Recurso"
              })

            ]
          });

        this._editAssetOriginSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Interno"
              }),

              new Item({
                key: "2",
                text: "Terceiro"
              })

            ]
          });

        this._editAssetCriticalitySelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Baixa"
              }),

              new Item({
                key: "2",
                text: "Média"
              }),

              new Item({
                key: "3",
                text: "Alta"
              }),

              new Item({
                key: "4",
                text: "Crítica"
              })

            ]
          });

        this._editAssetEnvironmentInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: PRD"
          });

        this._editAssetDescriptionInput =
          new TextArea({
            width: "100%",
            rows: 4,
            growing: true,
            growingMaxLines: 6,

            placeholder:
              "Descreva a finalidade do sistema ou recurso."
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text:
                  "Nome do sistema ou recurso",
                required: true,
                labelFor:
                  this._editAssetNameInput
              }),

              this._editAssetNameInput,

              new Label({
                text: "Tipo",
                required: true,
                labelFor:
                  this._editAssetKindSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editAssetKindSelect,

              new Label({
                text: "Origem",
                required: true,
                labelFor:
                  this._editAssetOriginSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editAssetOriginSelect,

              new Label({
                text: "Criticidade",
                required: true,
                labelFor:
                  this._editAssetCriticalitySelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editAssetCriticalitySelect,

              new Label({
                text: "Ambiente",
                required: true,
                labelFor:
                  this._editAssetEnvironmentInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editAssetEnvironmentInput,

              new Label({
                text: "Descrição",
                labelFor:
                  this._editAssetDescriptionInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editAssetDescriptionInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveEditAssetButton =
          new Button({

            text:
              "Salvar alterações",

            type:
              "Emphasized",

            press:
              this._saveEditAsset.bind(this)
          });

        this._editAssetDialog =
          new Dialog({

            title:
              "Editar Sistema / Recurso",

            contentWidth:
              "38rem",

            contentHeight:
              "36rem",

            verticalScrolling:
              true,

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveEditAssetButton,

            endButton:
              new Button({

                text: "Cancelar",

                press:
                  function () {

                    this
                      ._editAssetDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._editAssetDialog
          );
      },

      // ======================================================
      // SALVAR EDIÇÃO DE SISTEMA / RECURSO
      // ======================================================

      _saveEditAsset: async function () {

        if (!this._editingAsset) {

          MessageBox.error(
            "Não foi possível identificar o sistema ou recurso."
          );

          return;
        }

        const name =
          this
            ._editAssetNameInput
            .getValue()
            .trim();

        const kind =
          Number(
            this
              ._editAssetKindSelect
              .getSelectedKey()
          );

        const origin =
          Number(
            this
              ._editAssetOriginSelect
              .getSelectedKey()
          );

        const criticality =
          Number(
            this
              ._editAssetCriticalitySelect
              .getSelectedKey()
          );

        const environment =
          this
            ._editAssetEnvironmentInput
            .getValue()
            .trim()
            .toUpperCase();

        const description =
          this
            ._editAssetDescriptionInput
            .getValue()
            .trim();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do sistema ou recurso."
          );

          return;
        }

        if (!environment) {

          MessageBox.warning(
            "Informe o ambiente."
          );

          return;
        }

        try {

          this
            ._saveEditAssetButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._editingAsset.id,
              {
                method: "PUT",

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

                    name,
                    kind,
                    origin,
                    criticality,
                    environment,

                    description:
                      description || null,

                    ownerUserId:
                      this._editingAsset
                        .ownerUserId || null
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível atualizar o sistema ou recurso.";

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

            throw new Error(message);
          }

          this
            ._editAssetDialog
            .close();

          await this._loadAssets();

          MessageToast.show(
            "Sistema / Recurso atualizado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao atualizar sistema ou recurso."
          );

        } finally {

          this
            ._saveEditAssetButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // GERENCIAR PERMISSÕES
      // ======================================================

      onManagePermissions: async function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const asset =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        this._selectedPermissionAsset =
          asset;

        try {

          if (!this._permissionsDialog) {
            this._buildPermissionsDialog();
          }

          this
            ._permissionsDialog
            .setTitle(
              "Permissões - " +
              asset.name
            );

          await this._loadPermissions(
            asset.id
          );

          this
            ._permissionsDialog
            .open();

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível carregar as permissões."
          );
        }
      },

      // ======================================================
      // CONSTRUIR LISTA DE PERMISSÕES
      // ======================================================

      _buildPermissionsDialog: function () {

        this._permissionsList =
          new List({

            noDataText:
              "Nenhuma permissão cadastrada para este sistema ou recurso."
          });

        this._permissionsList.bindItems({

          path:
            "permissions>/items",

          template:
            new CustomListItem({

              content: [

                new HBox({

                  width: "100%",

                  alignItems:
                    "Center",

                  justifyContent:
                    "SpaceBetween",

                  items: [

                    new VBox({

                      width:
                        "50%",

                      items: [

                        new Title({
                          text:
                            "{permissions>name}",
                          level:
                            "H5"
                        }),

                        new Text({

                          text: {
                            parts: [

                              {
                                path:
                                  "permissions>code"
                              },

                              {
                                path:
                                  "permissions>category"
                              }

                            ],

                            formatter:
                              function (
                                code,
                                category
                              ) {

                                return (
                                  code +
                                  " • " +
                                  category
                                );
                              }
                          }
                        })

                      ]
                    }),

                    new ObjectStatus({

                      text:
                        "{permissions>riskText}",

                      state:
                        "{permissions>riskState}"
                    }),

                    new ObjectStatus({

                      text:
                        "{permissions>statusText}",

                      state:
                        "{permissions>statusState}"
                    }),

                    new HBox({

                      alignItems:
                        "Center",

                      items: [

                        new Button({

                          icon:
                            "sap-icon://edit",

                          type:
                            "Transparent",

                          tooltip:
                            "Editar permissão",

                          press:
                            this
                              .onEditPermission
                              .bind(this)
                        }),

                        new Button({

                          icon:
                            "sap-icon://accept",

                          type:
                            "Transparent",

                          tooltip:
                            "Ativar permissão",

                          visible:
                            "{permissions>canActivate}",

                          press:
                            this
                              .onActivatePermission
                              .bind(this)
                        }),

                        new Button({

                          icon:
                            "sap-icon://decline",

                          type:
                            "Transparent",

                          tooltip:
                            "Inativar permissão",

                          visible:
                            "{permissions>canDeactivate}",

                          press:
                            this
                              .onDeactivatePermission
                              .bind(this)
                        })

                      ]
                    })

                  ]
                })

              ]
            })
        });

        const content =
          new VBox({

            width:
              "100%",

            items: [

              new Text({
                text:
                  "Gerencie as permissões disponíveis para este sistema ou recurso."
              }),

              this
                ._permissionsList
                .addStyleClass(
                  "sapUiSmallMarginTop"
                )

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._permissionsDialog =
          new Dialog({

            title:
              "Permissões",

            contentWidth:
              "52rem",

            contentHeight:
              "32rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              new Button({

                text:
                  "Nova Permissão",

                icon:
                  "sap-icon://add",

                type:
                  "Emphasized",

                press:
                  this
                    .onCreatePermission
                    .bind(this)
              }),

            endButton:
              new Button({

                text:
                  "Fechar",

                press:
                  function () {

                    this
                      ._permissionsDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          ._permissionsDialog
          .setModel(
            new JSONModel({
              items: []
            }),
            "permissions"
          );

        this
          .getView()
          .addDependent(
            this._permissionsDialog
          );
      },

      // ======================================================
      // CARREGAR PERMISSÕES
      // ======================================================

      _loadPermissions: async function (assetId) {

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase +
            "/assets/" +
            assetId +
            "/permissions",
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
            "Não foi possível carregar as permissões."
          );
        }

        const permissions =
          await response.json();

        const mappedPermissions =
          permissions.map(
            function (permission) {

              return {
                ...permission,

                riskText:
                  this._getRiskText(
                    permission.risk
                  ),

                riskState:
                  this._getRiskState(
                    permission.risk
                  ),

                statusText:
                  permission.isActive
                    ? "Ativa"
                    : "Inativa",

                statusState:
                  permission.isActive
                    ? "Success"
                    : "Error",

                canActivate:
                  !permission.isActive,

                canDeactivate:
                  permission.isActive
              };
            }.bind(this)
          );

        this
          ._permissionsDialog
          .getModel(
            "permissions"
          )
          .setProperty(
            "/items",
            mappedPermissions
          );
      },

      // ======================================================
      // NOVA PERMISSÃO
      // ======================================================

      onCreatePermission: function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        if (!this._selectedPermissionAsset) {

          MessageBox.warning(
            "Nenhum sistema ou recurso foi selecionado."
          );

          return;
        }

        if (
          !this
            ._selectedPermissionAsset
            .isActive
        ) {

          MessageBox.warning(
            "Não é possível cadastrar permissões em um sistema ou recurso inativo."
          );

          return;
        }

        if (!this._createPermissionDialog) {
          this._buildCreatePermissionDialog();
        }

        this
          ._permissionCodeInput
          .setValue("");

        this
          ._permissionNameInput
          .setValue("");

        this
          ._permissionCategoryInput
          .setValue("");

        this
          ._permissionRiskSelect
          .setSelectedKey("1");

        this
          ._createPermissionDialog
          .setTitle(
            "Nova Permissão - " +
            this._selectedPermissionAsset.name
          );

        this
          ._createPermissionDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR NOVA PERMISSÃO
      // ======================================================

      _buildCreatePermissionDialog: function () {

        this._permissionCodeInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: USER_CREATE"
          });

        this._permissionNameInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Criar usuários"
          });

        this._permissionCategoryInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Usuários"
          });

        this._permissionRiskSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Baixo"
              }),

              new Item({
                key: "2",
                text: "Médio"
              }),

              new Item({
                key: "3",
                text: "Alto"
              }),

              new Item({
                key: "4",
                text: "Crítico"
              })

            ]
          });

        const content =
          new VBox({

            width:
              "100%",

            items: [

              new Label({
                text:
                  "Código da permissão",
                required: true,
                labelFor:
                  this._permissionCodeInput
              }),

              this._permissionCodeInput,

              new Label({
                text:
                  "Nome da permissão",
                required: true,
                labelFor:
                  this._permissionNameInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._permissionNameInput,

              new Label({
                text:
                  "Categoria",
                required: true,
                labelFor:
                  this._permissionCategoryInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._permissionCategoryInput,

              new Label({
                text:
                  "Risco",
                required: true,
                labelFor:
                  this._permissionRiskSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._permissionRiskSelect

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._savePermissionButton =
          new Button({

            text:
              "Cadastrar",

            type:
              "Emphasized",

            press:
              this._savePermission.bind(this)
          });

        this._createPermissionDialog =
          new Dialog({

            title:
              "Nova Permissão",

            contentWidth:
              "34rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._savePermissionButton,

            endButton:
              new Button({

                text:
                  "Cancelar",

                press:
                  function () {

                    this
                      ._createPermissionDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._createPermissionDialog
          );
      },

      // ======================================================
      // SALVAR NOVA PERMISSÃO
      // ======================================================

      _savePermission: async function () {

        if (!this._selectedPermissionAsset) {

          MessageBox.error(
            "Não foi possível identificar o sistema ou recurso."
          );

          return;
        }

        const code =
          this
            ._permissionCodeInput
            .getValue()
            .trim()
            .toUpperCase();

        const name =
          this
            ._permissionNameInput
            .getValue()
            .trim();

        const category =
          this
            ._permissionCategoryInput
            .getValue()
            .trim();

        const risk =
          Number(
            this
              ._permissionRiskSelect
              .getSelectedKey()
          );

        if (!code) {

          MessageBox.warning(
            "Informe o código da permissão."
          );

          return;
        }

        if (!name) {

          MessageBox.warning(
            "Informe o nome da permissão."
          );

          return;
        }

        if (!category) {

          MessageBox.warning(
            "Informe a categoria da permissão."
          );

          return;
        }

        try {

          this
            ._savePermissionButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._selectedPermissionAsset.id +
              "/permissions",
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
                    code,
                    name,
                    category,
                    risk
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível cadastrar a permissão.";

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

            throw new Error(message);
          }

          this
            ._createPermissionDialog
            .close();

          await this._loadPermissions(
            this._selectedPermissionAsset.id
          );

          MessageToast.show(
            "Permissão cadastrada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao cadastrar permissão."
          );

        } finally {

          this
            ._savePermissionButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // EDITAR PERMISSÃO
      // ======================================================

      onEditPermission: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const permission =
          event
            .getSource()
            .getBindingContext(
              "permissions"
            )
            .getObject();

        this._editingPermission =
          permission;

        if (!this._editPermissionDialog) {
          this._buildEditPermissionDialog();
        }

        this
          ._editPermissionCodeInput
          .setValue(
            permission.code || ""
          );

        this
          ._editPermissionNameInput
          .setValue(
            permission.name || ""
          );

        this
          ._editPermissionCategoryInput
          .setValue(
            permission.category || ""
          );

        this
          ._editPermissionRiskSelect
          .setSelectedKey(
            String(permission.risk)
          );

        this
          ._editPermissionDialog
          .setTitle(
            "Editar Permissão - " +
            permission.code
          );

        this
          ._editPermissionDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR EDIÇÃO DE PERMISSÃO
      // ======================================================

      _buildEditPermissionDialog: function () {

        this._editPermissionCodeInput =
          new Input({
            width: "100%"
          });

        this._editPermissionNameInput =
          new Input({
            width: "100%"
          });

        this._editPermissionCategoryInput =
          new Input({
            width: "100%"
          });

        this._editPermissionRiskSelect =
          new Select({
            width: "100%",

            items: [

              new Item({
                key: "1",
                text: "Baixo"
              }),

              new Item({
                key: "2",
                text: "Médio"
              }),

              new Item({
                key: "3",
                text: "Alto"
              }),

              new Item({
                key: "4",
                text: "Crítico"
              })

            ]
          });

        const content =
          new VBox({

            width:
              "100%",

            items: [

              new Label({
                text:
                  "Código da permissão",
                required: true,
                labelFor:
                  this._editPermissionCodeInput
              }),

              this._editPermissionCodeInput,

              new Label({
                text:
                  "Nome da permissão",
                required: true,
                labelFor:
                  this._editPermissionNameInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editPermissionNameInput,

              new Label({
                text:
                  "Categoria",
                required: true,
                labelFor:
                  this._editPermissionCategoryInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editPermissionCategoryInput,

              new Label({
                text:
                  "Risco",
                required: true,
                labelFor:
                  this._editPermissionRiskSelect
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editPermissionRiskSelect

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveEditPermissionButton =
          new Button({

            text:
              "Salvar alterações",

            type:
              "Emphasized",

            press:
              this
                ._saveEditPermission
                .bind(this)
          });

        this._editPermissionDialog =
          new Dialog({

            title:
              "Editar Permissão",

            contentWidth:
              "34rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveEditPermissionButton,

            endButton:
              new Button({

                text:
                  "Cancelar",

                press:
                  function () {

                    this
                      ._editPermissionDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._editPermissionDialog
          );
      },

      // ======================================================
      // SALVAR EDIÇÃO DA PERMISSÃO
      // ======================================================

      _saveEditPermission: async function () {

        if (
          !this._selectedPermissionAsset ||
          !this._editingPermission
        ) {

          MessageBox.error(
            "Não foi possível identificar a permissão."
          );

          return;
        }

        const code =
          this
            ._editPermissionCodeInput
            .getValue()
            .trim()
            .toUpperCase();

        const name =
          this
            ._editPermissionNameInput
            .getValue()
            .trim();

        const category =
          this
            ._editPermissionCategoryInput
            .getValue()
            .trim();

        const risk =
          Number(
            this
              ._editPermissionRiskSelect
              .getSelectedKey()
          );

        if (!code) {

          MessageBox.warning(
            "Informe o código da permissão."
          );

          return;
        }

        if (!name) {

          MessageBox.warning(
            "Informe o nome da permissão."
          );

          return;
        }

        if (!category) {

          MessageBox.warning(
            "Informe a categoria da permissão."
          );

          return;
        }

        try {

          this
            ._saveEditPermissionButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._selectedPermissionAsset.id +
              "/permissions/" +
              this._editingPermission.id,
              {
                method:
                  "PUT",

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
                    code,
                    name,
                    category,
                    risk
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível atualizar a permissão.";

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

            throw new Error(message);
          }

          this
            ._editPermissionDialog
            .close();

          await this._loadPermissions(
            this._selectedPermissionAsset.id
          );

          MessageToast.show(
            "Permissão atualizada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao atualizar permissão."
          );

        } finally {

          this
            ._saveEditPermissionButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // ATIVAR PERMISSÃO
      // ======================================================

      onActivatePermission: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const permission =
          event
            .getSource()
            .getBindingContext(
              "permissions"
            )
            .getObject();

        MessageBox.confirm(
          "Deseja ativar a permissão \"" +
          permission.code +
          "\"?",
          {
            title:
              "Ativar Permissão",

            emphasizedAction:
              MessageBox.Action.OK,

            actions: [
              MessageBox.Action.OK,
              MessageBox.Action.CANCEL
            ],

            onClose:
              async function (action) {

                if (
                  action !==
                  MessageBox.Action.OK
                ) {
                  return;
                }

                await this._activatePermission(
                  permission
                );

              }.bind(this)
          }
        );
      },

      // ======================================================
      // EXECUTAR ATIVAÇÃO DA PERMISSÃO
      // ======================================================

      _activatePermission: async function (
        permission
      ) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._selectedPermissionAsset.id +
              "/permissions/" +
              permission.id +
              "/activate",
              {
                method:
                  "PATCH",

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
              "Não foi possível ativar a permissão.";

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

            throw new Error(message);
          }

          await this._loadPermissions(
            this._selectedPermissionAsset.id
          );

          MessageToast.show(
            "Permissão ativada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao ativar permissão."
          );
        }
      },

      // ======================================================
      // INATIVAR PERMISSÃO
      // ======================================================

      onDeactivatePermission: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const permission =
          event
            .getSource()
            .getBindingContext(
              "permissions"
            )
            .getObject();

        MessageBox.confirm(
          "Deseja inativar a permissão \"" +
          permission.code +
          "\"?",
          {
            title:
              "Inativar Permissão",

            emphasizedAction:
              MessageBox.Action.OK,

            actions: [
              MessageBox.Action.OK,
              MessageBox.Action.CANCEL
            ],

            onClose:
              async function (action) {

                if (
                  action !==
                  MessageBox.Action.OK
                ) {
                  return;
                }

                await this._deactivatePermission(
                  permission
                );

              }.bind(this)
          }
        );
      },

      // ======================================================
      // EXECUTAR INATIVAÇÃO DA PERMISSÃO
      // ======================================================

      _deactivatePermission: async function (
        permission
      ) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._selectedPermissionAsset.id +
              "/permissions/" +
              permission.id +
              "/deactivate",
              {
                method:
                  "PATCH",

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
              "Não foi possível inativar a permissão.";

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

            throw new Error(message);
          }

          await this._loadPermissions(
            this._selectedPermissionAsset.id
          );

          MessageToast.show(
            "Permissão inativada com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao inativar permissão."
          );
        }
      },

      // ======================================================
      // TIPO DO PERFIL DE ACESSO
      // ======================================================

      _getAccessProfileKindText: function (kind) {

        switch (kind) {

          case 1:
            return "Padrão";

          case 2:
            return "Privilegiado";

          case 3:
            return "Temporário";

          default:
            return "Não informado";
        }
      },

      _getAccessProfileKindState: function (kind) {

        switch (kind) {

          case 1:
            return "Information";

          case 2:
            return "Warning";

          case 3:
            return "None";

          default:
            return "None";
        }
      },

      // ======================================================
      // GERENCIAR PERFIS DE ACESSO
      // ======================================================

      onManageAccessProfiles: async function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const asset =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        this._selectedAccessProfileAsset =
          asset;

        try {

          if (!this._accessProfilesDialog) {
            this._buildAccessProfilesDialog();
          }

          this
            ._accessProfilesDialog
            .setTitle(
              "Perfis de Acesso - " +
              asset.name
            );

          await this._loadAccessProfiles(
            asset.id
          );

          this
            ._accessProfilesDialog
            .open();

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível carregar os perfis de acesso."
          );
        }
      },

      // ======================================================
      // CONSTRUIR LISTA DE PERFIS DE ACESSO
      // ======================================================

      _buildAccessProfilesDialog: function () {

        this._accessProfilesList =
          new List({

            noDataText:
              "Nenhum perfil de acesso cadastrado para este sistema ou recurso."
          });

        this._accessProfilesList.bindItems({

          path:
            "profiles>/items",

          template:
            new CustomListItem({

              content: [

                new HBox({

                  width: "100%",

                  alignItems:
                    "Center",

                  justifyContent:
                    "SpaceBetween",

                  items: [

                    new VBox({

                      width:
                        "36%",

                      items: [

                        new Title({
                          text:
                            "{profiles>name}",
                          level:
                            "H5"
                        }),

                        new Text({

                          text: {
                            parts: [

                              {
                                path:
                                  "profiles>kindText"
                              },

                              {
                                path:
                                  "profiles>reviewPeriodDays"
                              }

                            ],

                            formatter:
                              function (
                                kindText,
                                reviewPeriodDays
                              ) {

                                return (
                                  kindText +
                                  " • Revisão: " +
                                  reviewPeriodDays +
                                  " dias"
                                );
                              }
                          }
                        })

                      ]
                    }),

                    new ObjectStatus({

                      text:
                        "{profiles>criticalityText}",

                      state:
                        "{profiles>criticalityState}"
                    }),

                    new ObjectStatus({

                      text: {
                        path:
                          "profiles>permissionCount",

                        formatter:
                          function (permissionCount) {

                            return (
                              permissionCount +
                              (
                                permissionCount === 1
                                  ? " permissão"
                                  : " permissões"
                              )
                            );
                          }
                      },

                      state:
                        "None"
                    }),

                    new ObjectStatus({

                      text:
                        "{profiles>statusText}",

                      state:
                        "{profiles>statusState}"
                    }),

                    new HBox({

                      alignItems:
                        "Center",

                      items: [

                        new Button({

                          icon:
                            "sap-icon://edit",

                          type:
                            "Transparent",

                          tooltip:
                            "Editar perfil de acesso",

                          press:
                            this
                              .onEditAccessProfile
                              .bind(this)
                        }),

                        new Button({

                          icon:
                            "sap-icon://accept",

                          type:
                            "Transparent",

                          tooltip:
                            "Ativar perfil de acesso",

                          visible:
                            "{profiles>canActivate}",

                          press:
                            this
                              .onActivateAccessProfile
                              .bind(this)
                        }),

                        new Button({

                          icon:
                            "sap-icon://decline",

                          type:
                            "Transparent",

                          tooltip:
                            "Inativar perfil de acesso",

                          visible:
                            "{profiles>canDeactivate}",

                          press:
                            this
                              .onDeactivateAccessProfile
                              .bind(this)
                        })

                      ]
                    })

                  ]
                })

              ]
            })
        });

        const content =
          new VBox({

            width:
              "100%",

            items: [

              new Text({
                text:
                  "Gerencie os perfis de acesso e as permissões associadas a este sistema ou recurso."
              }),

              this
                ._accessProfilesList
                .addStyleClass(
                  "sapUiSmallMarginTop"
                )

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._accessProfilesDialog =
          new Dialog({

            title:
              "Perfis de Acesso",

            contentWidth:
              "58rem",

            contentHeight:
              "34rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              new Button({

                text:
                  "Novo Perfil",

                icon:
                  "sap-icon://add",

                type:
                  "Emphasized",

                press:
                  this
                    .onCreateAccessProfile
                    .bind(this)
              }),

            endButton:
              new Button({

                text:
                  "Fechar",

                press:
                  function () {

                    this
                      ._accessProfilesDialog
                      .close();

                  }.bind(this)
              })
          });

        this
          ._accessProfilesDialog
          .setModel(
            new JSONModel({
              items: []
            }),
            "profiles"
          );

        this
          .getView()
          .addDependent(
            this._accessProfilesDialog
          );
      },

      // ======================================================
      // CARREGAR PERFIS DE ACESSO
      // ======================================================

      _loadAccessProfiles: async function (assetId) {

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase +
            "/access-profiles?assetId=" +
            encodeURIComponent(assetId),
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

        const mappedProfiles =
          profiles.map(
            function (profile) {

              return {
                ...profile,

                kindText:
                  this._getAccessProfileKindText(
                    profile.kind
                  ),

                kindState:
                  this._getAccessProfileKindState(
                    profile.kind
                  ),

                criticalityText:
                  this._getCriticalityText(
                    profile.criticality
                  ),

                criticalityState:
                  this._getCriticalityState(
                    profile.criticality
                  ),

                statusText:
                  profile.isActive
                    ? "Ativo"
                    : "Inativo",

                statusState:
                  profile.isActive
                    ? "Success"
                    : "Error",

                canActivate:
                  !profile.isActive,

                canDeactivate:
                  profile.isActive
              };
            }.bind(this)
          );

        this
          ._accessProfilesDialog
          .getModel(
            "profiles"
          )
          .setProperty(
            "/items",
            mappedProfiles
          );
      },

      // ======================================================
      // CARREGAR PERMISSÕES PARA PERFIL
      // ======================================================

      _getAccessProfilePermissionOptions:
        async function () {

          if (!this._selectedAccessProfileAsset) {

            throw new Error(
              "Nenhum sistema ou recurso foi selecionado."
            );
          }

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              this._selectedAccessProfileAsset.id +
              "/permissions",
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
              "Não foi possível carregar as permissões disponíveis."
            );
          }

          const permissions =
            await response.json();

          return permissions.filter(
            function (permission) {
              return permission.isActive;
            }
          );
        },

      _fillAccessProfilePermissionSelect:
        function (
          select,
          permissions,
          selectedKeys
        ) {

          select.removeAllItems();

          permissions.forEach(
            function (permission) {

              select.addItem(
                new Item({
                  key:
                    permission.id,

                  text:
                    permission.code +
                    " - " +
                    permission.name
                })
              );
            }
          );

          select.setSelectedKeys(
            selectedKeys || []
          );
        },

      // ======================================================
      // NOVO PERFIL DE ACESSO
      // ======================================================

      onCreateAccessProfile: async function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        if (!this._selectedAccessProfileAsset) {

          MessageBox.warning(
            "Nenhum sistema ou recurso foi selecionado."
          );

          return;
        }

        if (
          !this
            ._selectedAccessProfileAsset
            .isActive
        ) {

          MessageBox.warning(
            "Não é possível cadastrar perfis em um sistema ou recurso inativo."
          );

          return;
        }

        try {

          const permissions =
            await this
              ._getAccessProfilePermissionOptions();

          if (permissions.length === 0) {

            MessageBox.warning(
              "Cadastre e mantenha ativa pelo menos uma permissão antes de criar um perfil de acesso."
            );

            return;
          }

          if (!this._createAccessProfileDialog) {
            this._buildCreateAccessProfileDialog();
          }

          this
            ._accessProfileNameInput
            .setValue("");

          this
            ._accessProfileKindSelect
            .setSelectedKey("1");

          this
            ._accessProfileCriticalitySelect
            .setSelectedKey("2");

          this
            ._accessProfileReviewPeriodInput
            .setValue("180");

          this
            ._fillAccessProfilePermissionSelect(
              this._accessProfilePermissionSelect,
              permissions,
              []
            );

          this
            ._createAccessProfileDialog
            .setTitle(
              "Novo Perfil de Acesso - " +
              this._selectedAccessProfileAsset.name
            );

          this
            ._createAccessProfileDialog
            .open();

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível preparar o cadastro do perfil de acesso."
          );
        }
      },

      // ======================================================
      // CONSTRUIR NOVO PERFIL DE ACESSO
      // ======================================================

      _buildCreateAccessProfileDialog:
        function () {

          this._accessProfileNameInput =
            new Input({
              width: "100%",
              placeholder:
                "Ex.: Administrador de Usuários"
            });

          this._accessProfileKindSelect =
            new Select({

              width:
                "100%",

              items: [

                new Item({
                  key: "1",
                  text: "Padrão"
                }),

                new Item({
                  key: "2",
                  text: "Privilegiado"
                }),

                new Item({
                  key: "3",
                  text: "Temporário"
                })

              ]
            });

          this._accessProfileCriticalitySelect =
            new Select({

              width:
                "100%",

              items: [

                new Item({
                  key: "1",
                  text: "Baixa"
                }),

                new Item({
                  key: "2",
                  text: "Média"
                }),

                new Item({
                  key: "3",
                  text: "Alta"
                }),

                new Item({
                  key: "4",
                  text: "Crítica"
                })

              ]
            });

          this._accessProfileReviewPeriodInput =
            new Input({
              width: "100%",
              type: "Number",
              value: "180",
              placeholder:
                "Ex.: 180"
            });

          this._accessProfilePermissionSelect =
            new MultiComboBox({
              width: "100%",
              placeholder:
                "Selecione uma ou mais permissões"
            });

          const content =
            new VBox({

              width:
                "100%",

              items: [

                new Label({
                  text:
                    "Nome do perfil",
                  required: true,
                  labelFor:
                    this._accessProfileNameInput
                }),

                this._accessProfileNameInput,

                new Label({
                  text:
                    "Tipo do perfil",
                  required: true,
                  labelFor:
                    this._accessProfileKindSelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._accessProfileKindSelect,

                new Label({
                  text:
                    "Criticidade",
                  required: true,
                  labelFor:
                    this._accessProfileCriticalitySelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._accessProfileCriticalitySelect,

                new Label({
                  text:
                    "Período de revisão (dias)",
                  required: true,
                  labelFor:
                    this._accessProfileReviewPeriodInput
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._accessProfileReviewPeriodInput,

                new Label({
                  text:
                    "Permissões",
                  required: true,
                  labelFor:
                    this._accessProfilePermissionSelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._accessProfilePermissionSelect

              ]
            });

          content.addStyleClass(
            "sapUiSmallMargin"
          );

          this._saveAccessProfileButton =
            new Button({

              text:
                "Cadastrar",

              type:
                "Emphasized",

              press:
                this
                  ._saveAccessProfile
                  .bind(this)
            });

          this._createAccessProfileDialog =
            new Dialog({

              title:
                "Novo Perfil de Acesso",

              contentWidth:
                "38rem",

              contentHeight:
                "34rem",

              verticalScrolling:
                true,

              stretchOnPhone:
                true,

              content: [
                content
              ],

              beginButton:
                this._saveAccessProfileButton,

              endButton:
                new Button({

                  text:
                    "Cancelar",

                  press:
                    function () {

                      this
                        ._createAccessProfileDialog
                        .close();

                    }.bind(this)
                })
            });

          this
            .getView()
            .addDependent(
              this._createAccessProfileDialog
            );
        },

      // ======================================================
      // SALVAR NOVO PERFIL DE ACESSO
      // ======================================================

      _saveAccessProfile: async function () {

        if (!this._selectedAccessProfileAsset) {

          MessageBox.error(
            "Não foi possível identificar o sistema ou recurso."
          );

          return;
        }

        const name =
          this
            ._accessProfileNameInput
            .getValue()
            .trim();

        const kind =
          Number(
            this
              ._accessProfileKindSelect
              .getSelectedKey()
          );

        const criticality =
          Number(
            this
              ._accessProfileCriticalitySelect
              .getSelectedKey()
          );

        const reviewPeriodDays =
          Number(
            this
              ._accessProfileReviewPeriodInput
              .getValue()
          );

        const permissionIds =
          this
            ._accessProfilePermissionSelect
            .getSelectedKeys();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do perfil de acesso."
          );

          return;
        }

        if (
          !Number.isInteger(reviewPeriodDays) ||
          reviewPeriodDays < 1 ||
          reviewPeriodDays > 3650
        ) {

          MessageBox.warning(
            "Informe um período de revisão entre 1 e 3650 dias."
          );

          return;
        }

        if (permissionIds.length === 0) {

          MessageBox.warning(
            "Selecione pelo menos uma permissão."
          );

          return;
        }

        try {

          this
            ._saveAccessProfileButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/access-profiles",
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

                    assetId:
                      this._selectedAccessProfileAsset.id,

                    name,
                    kind,
                    criticality,
                    permissionIds,
                    reviewPeriodDays
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível cadastrar o perfil de acesso.";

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

            throw new Error(message);
          }

          this
            ._createAccessProfileDialog
            .close();

          await this._loadAccessProfiles(
            this._selectedAccessProfileAsset.id
          );

          MessageToast.show(
            "Perfil de acesso cadastrado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao cadastrar perfil de acesso."
          );

        } finally {

          this
            ._saveAccessProfileButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // EDITAR PERFIL DE ACESSO
      // ======================================================

      onEditAccessProfile:
        async function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

          const profile =
            event
              .getSource()
              .getBindingContext(
                "profiles"
              )
              .getObject();

          this._editingAccessProfile =
            profile;

          try {

            const permissions =
              await this
                ._getAccessProfilePermissionOptions();

            if (permissions.length === 0) {

              MessageBox.warning(
                "Não existem permissões ativas disponíveis para editar este perfil."
              );

              return;
            }

            if (!this._editAccessProfileDialog) {
              this._buildEditAccessProfileDialog();
            }

            this
              ._editAccessProfileNameInput
              .setValue(
                profile.name || ""
              );

            this
              ._editAccessProfileKindSelect
              .setSelectedKey(
                String(profile.kind)
              );

            this
              ._editAccessProfileCriticalitySelect
              .setSelectedKey(
                String(profile.criticality)
              );

            this
              ._editAccessProfileReviewPeriodInput
              .setValue(
                String(
                  profile.reviewPeriodDays || 180
                )
              );

            this
              ._fillAccessProfilePermissionSelect(
                this._editAccessProfilePermissionSelect,
                permissions,
                profile.permissionIds || []
              );

            this
              ._editAccessProfileDialog
              .setTitle(
                "Editar Perfil de Acesso - " +
                profile.name
              );

            this
              ._editAccessProfileDialog
              .open();

          } catch (error) {

            MessageBox.error(
              error.message ||
              "Não foi possível preparar a edição do perfil de acesso."
            );
          }
        },

      // ======================================================
      // CONSTRUIR EDIÇÃO DE PERFIL DE ACESSO
      // ======================================================

      _buildEditAccessProfileDialog:
        function () {

          this._editAccessProfileNameInput =
            new Input({
              width: "100%"
            });

          this._editAccessProfileKindSelect =
            new Select({

              width:
                "100%",

              items: [

                new Item({
                  key: "1",
                  text: "Padrão"
                }),

                new Item({
                  key: "2",
                  text: "Privilegiado"
                }),

                new Item({
                  key: "3",
                  text: "Temporário"
                })

              ]
            });

          this._editAccessProfileCriticalitySelect =
            new Select({

              width:
                "100%",

              items: [

                new Item({
                  key: "1",
                  text: "Baixa"
                }),

                new Item({
                  key: "2",
                  text: "Média"
                }),

                new Item({
                  key: "3",
                  text: "Alta"
                }),

                new Item({
                  key: "4",
                  text: "Crítica"
                })

              ]
            });

          this._editAccessProfileReviewPeriodInput =
            new Input({
              width: "100%",
              type: "Number"
            });

          this._editAccessProfilePermissionSelect =
            new MultiComboBox({
              width: "100%",
              placeholder:
                "Selecione uma ou mais permissões"
            });

          const content =
            new VBox({

              width:
                "100%",

              items: [

                new Label({
                  text:
                    "Nome do perfil",
                  required: true,
                  labelFor:
                    this._editAccessProfileNameInput
                }),

                this._editAccessProfileNameInput,

                new Label({
                  text:
                    "Tipo do perfil",
                  required: true,
                  labelFor:
                    this._editAccessProfileKindSelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._editAccessProfileKindSelect,

                new Label({
                  text:
                    "Criticidade",
                  required: true,
                  labelFor:
                    this._editAccessProfileCriticalitySelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._editAccessProfileCriticalitySelect,

                new Label({
                  text:
                    "Período de revisão (dias)",
                  required: true,
                  labelFor:
                    this._editAccessProfileReviewPeriodInput
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._editAccessProfileReviewPeriodInput,

                new Label({
                  text:
                    "Permissões",
                  required: true,
                  labelFor:
                    this._editAccessProfilePermissionSelect
                }).addStyleClass(
                  "sapUiSmallMarginTop"
                ),

                this._editAccessProfilePermissionSelect

              ]
            });

          content.addStyleClass(
            "sapUiSmallMargin"
          );

          this._saveEditAccessProfileButton =
            new Button({

              text:
                "Salvar alterações",

              type:
                "Emphasized",

              press:
                this
                  ._saveEditAccessProfile
                  .bind(this)
            });

          this._editAccessProfileDialog =
            new Dialog({

              title:
                "Editar Perfil de Acesso",

              contentWidth:
                "38rem",

              contentHeight:
                "34rem",

              verticalScrolling:
                true,

              stretchOnPhone:
                true,

              content: [
                content
              ],

              beginButton:
                this._saveEditAccessProfileButton,

              endButton:
                new Button({

                  text:
                    "Cancelar",

                  press:
                    function () {

                      this
                        ._editAccessProfileDialog
                        .close();

                    }.bind(this)
                })
            });

          this
            .getView()
            .addDependent(
              this._editAccessProfileDialog
            );
        },

      // ======================================================
      // SALVAR EDIÇÃO DO PERFIL DE ACESSO
      // ======================================================

      _saveEditAccessProfile:
        async function () {

          if (
            !this._selectedAccessProfileAsset ||
            !this._editingAccessProfile
          ) {

            MessageBox.error(
              "Não foi possível identificar o perfil de acesso."
            );

            return;
          }

          const name =
            this
              ._editAccessProfileNameInput
              .getValue()
              .trim();

          const kind =
            Number(
              this
                ._editAccessProfileKindSelect
                .getSelectedKey()
            );

          const criticality =
            Number(
              this
                ._editAccessProfileCriticalitySelect
                .getSelectedKey()
            );

          const reviewPeriodDays =
            Number(
              this
                ._editAccessProfileReviewPeriodInput
                .getValue()
            );

          const permissionIds =
            this
              ._editAccessProfilePermissionSelect
              .getSelectedKeys();

          if (!name) {

            MessageBox.warning(
              "Informe o nome do perfil de acesso."
            );

            return;
          }

          if (
            !Number.isInteger(reviewPeriodDays) ||
            reviewPeriodDays < 1 ||
            reviewPeriodDays > 3650
          ) {

            MessageBox.warning(
              "Informe um período de revisão entre 1 e 3650 dias."
            );

            return;
          }

          if (permissionIds.length === 0) {

            MessageBox.warning(
              "Selecione pelo menos uma permissão."
            );

            return;
          }

          try {

            this
              ._saveEditAccessProfileButton
              .setEnabled(false);

            const token =
              await this
                .getOwnerComponent()
                .getAccessToken();

            const response =
              await fetch(
                this._apiBase +
                "/access-profiles/" +
                this._editingAccessProfile.id,
                {
                  method:
                    "PUT",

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
                      name,
                      kind,
                      criticality,
                      reviewPeriodDays,
                      permissionIds
                    })
                }
              );

            const responseText =
              await response.text();

            if (!response.ok) {

              let message =
                "Não foi possível atualizar o perfil de acesso.";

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

              throw new Error(message);
            }

            this
              ._editAccessProfileDialog
              .close();

            await this._loadAccessProfiles(
              this._selectedAccessProfileAsset.id
            );

            MessageToast.show(
              "Perfil de acesso atualizado com sucesso."
            );

          } catch (error) {

            MessageBox.error(
              error.message ||
              "Erro ao atualizar perfil de acesso."
            );

          } finally {

            this
              ._saveEditAccessProfileButton
              .setEnabled(true);
          }
        },

      // ======================================================
      // ATIVAR PERFIL DE ACESSO
      // ======================================================

      onActivateAccessProfile:
        function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

          const profile =
            event
              .getSource()
              .getBindingContext(
                "profiles"
              )
              .getObject();

          MessageBox.confirm(
            "Deseja ativar o perfil \"" +
            profile.name +
            "\"?",
            {
              title:
                "Ativar Perfil de Acesso",

              emphasizedAction:
                MessageBox.Action.OK,

              actions: [
                MessageBox.Action.OK,
                MessageBox.Action.CANCEL
              ],

              onClose:
                async function (action) {

                  if (
                    action !==
                    MessageBox.Action.OK
                  ) {
                    return;
                  }

                  await this
                    ._activateAccessProfile(
                      profile
                    );

                }.bind(this)
            }
          );
        },

      _activateAccessProfile:
        async function (profile) {

          try {

            const token =
              await this
                .getOwnerComponent()
                .getAccessToken();

            const response =
              await fetch(
                this._apiBase +
                "/access-profiles/" +
                profile.id +
                "/activate",
                {
                  method:
                    "PATCH",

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
                "Não foi possível ativar o perfil de acesso.";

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

              throw new Error(message);
            }

            await this._loadAccessProfiles(
              this._selectedAccessProfileAsset.id
            );

            MessageToast.show(
              "Perfil de acesso ativado com sucesso."
            );

          } catch (error) {

            MessageBox.error(
              error.message ||
              "Erro ao ativar perfil de acesso."
            );
          }
        },

      // ======================================================
      // INATIVAR PERFIL DE ACESSO
      // ======================================================

      onDeactivateAccessProfile:
        function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

          const profile =
            event
              .getSource()
              .getBindingContext(
                "profiles"
              )
              .getObject();

          MessageBox.confirm(
            "Deseja inativar o perfil \"" +
            profile.name +
            "\"?",
            {
              title:
                "Inativar Perfil de Acesso",

              emphasizedAction:
                MessageBox.Action.OK,

              actions: [
                MessageBox.Action.OK,
                MessageBox.Action.CANCEL
              ],

              onClose:
                async function (action) {

                  if (
                    action !==
                    MessageBox.Action.OK
                  ) {
                    return;
                  }

                  await this
                    ._deactivateAccessProfile(
                      profile
                    );

                }.bind(this)
            }
          );
        },

      _deactivateAccessProfile:
        async function (profile) {

          try {

            const token =
              await this
                .getOwnerComponent()
                .getAccessToken();

            const response =
              await fetch(
                this._apiBase +
                "/access-profiles/" +
                profile.id +
                "/deactivate",
                {
                  method:
                    "PATCH",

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
                "Não foi possível inativar o perfil de acesso.";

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

              throw new Error(message);
            }

            await this._loadAccessProfiles(
              this._selectedAccessProfileAsset.id
            );

            MessageToast.show(
              "Perfil de acesso inativado com sucesso."
            );

          } catch (error) {

            MessageBox.error(
              error.message ||
              "Erro ao inativar perfil de acesso."
            );
          }
        },

      // ======================================================
      // ATIVAR SISTEMA / RECURSO
      // ======================================================

      onActivateAsset: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const asset =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        MessageBox.confirm(
          "Deseja ativar \"" +
          asset.name +
          "\"?",
          {
            title:
              "Ativar Sistema / Recurso",

            emphasizedAction:
              MessageBox.Action.OK,

            actions: [
              MessageBox.Action.OK,
              MessageBox.Action.CANCEL
            ],

            onClose:
              async function (action) {

                if (
                  action !==
                  MessageBox.Action.OK
                ) {
                  return;
                }

                await this._activateAsset(
                  asset
                );

              }.bind(this)
          }
        );
      },

      // ======================================================
      // EXECUTAR ATIVAÇÃO DO SISTEMA
      // ======================================================

      _activateAsset: async function (asset) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              asset.id +
              "/activate",
              {
                method:
                  "PATCH",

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
              "Não foi possível ativar o sistema ou recurso.";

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

            throw new Error(message);
          }

          await this._loadAssets();

          MessageToast.show(
            "Sistema / Recurso ativado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao ativar sistema ou recurso."
          );
        }
      },

      // ======================================================
      // INATIVAR SISTEMA / RECURSO
      // ======================================================

      onDeactivateAsset: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const asset =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        MessageBox.confirm(
          "Deseja inativar \"" +
          asset.name +
          "\"?",
          {
            title:
              "Inativar Sistema / Recurso",

            emphasizedAction:
              MessageBox.Action.OK,

            actions: [
              MessageBox.Action.OK,
              MessageBox.Action.CANCEL
            ],

            onClose:
              async function (action) {

                if (
                  action !==
                  MessageBox.Action.OK
                ) {
                  return;
                }

                await this._deactivateAsset(
                  asset
                );

              }.bind(this)
          }
        );
      },

      // ======================================================
      // EXECUTAR INATIVAÇÃO DO SISTEMA
      // ======================================================

      _deactivateAsset: async function (asset) {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/assets/" +
              asset.id +
              "/deactivate",
              {
                method:
                  "PATCH",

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
              "Não foi possível inativar o sistema ou recurso.";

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

            throw new Error(message);
          }

          await this._loadAssets();

          MessageToast.show(
            "Sistema / Recurso inativado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao inativar sistema ou recurso."
          );
        }
      }

    }
  );
});