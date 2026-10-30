sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox",
  "sap/ui/model/Filter",
  "sap/ui/model/FilterOperator",
  "sap/m/Dialog",
  "sap/m/VBox",
  "sap/m/Label",
  "sap/m/Input",
  "sap/m/Button",
  "sap/m/List",
  "sap/m/StandardListItem",
  "sap/m/Text",
  "brgaap/sga/model/TicketAccess",
  "brgaap/sga/model/AdmissionChecklist"
], function (
  Controller,
  JSONModel,
  MessageToast,
  MessageBox,
  Filter,
  FilterOperator,
  Dialog,
  VBox,
  Label,
  Input,
  Button,
  List,
  StandardListItem,
  Text,
  TicketAccess, AdmissionChecklist
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.DepartmentList",
    {

      onAdmissionTemplates: function(){AdmissionChecklist.configure(this);},
      onCoordinators: function(){TicketAccess.administration(this,"coordinators");},
      _apiBase: "/api/v1",

      // ======================================================
      // INICIALIZAÇÃO
      // ======================================================

      onInit: function () {
        this._loadDepartments();
      },

      // ======================================================
      // CARREGAR DEPARTAMENTOS
      // ======================================================

      _loadDepartments: async function () {

        try {

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase + "/departments",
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
              "Não foi possível carregar os departamentos."
            );
          }

          const departments =
            await response.json();

          this
            .getView()
            .setModel(
              new JSONModel({
                departments: departments
              })
            );

        } catch (error) {

          MessageToast.show(
            error.message ||
            "Erro ao carregar departamentos."
          );

          this
            .getView()
            .setModel(
              new JSONModel({
                departments: []
              })
            );
        }
      },

      // ======================================================
      // PESQUISA
      // ======================================================

      onSearch: function (event) {

        const value =
          event.getParameter("query");

        const binding =
          this
            .byId("departmentsTable")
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
                "acronym",
                FilterOperator.Contains,
                value
              )

            ],

            and: false
          })
        );
      },

      // ======================================================
      // NOVO DEPARTAMENTO
      // ======================================================

      onCreateDepartment: function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        if (!this._createDepartmentDialog) {
          this._buildCreateDepartmentDialog();
        }

        this
          ._departmentNameInput
          .setValue("");

        this
          ._departmentAcronymInput
          .setValue("");

        this
          ._createDepartmentDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR DIÁLOGO DE NOVO DEPARTAMENTO
      // ======================================================

      _buildCreateDepartmentDialog: function () {

        this._departmentNameInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Financeiro"
          });

        this._departmentAcronymInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: FIN",
            maxLength: 20
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text: "Nome do departamento",
                required: true,
                labelFor:
                  this._departmentNameInput
              }),

              this._departmentNameInput,

              new Label({
                text: "Sigla",
                required: true,
                labelFor:
                  this._departmentAcronymInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._departmentAcronymInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveDepartmentButton =
          new Button({
            text: "Cadastrar",
            type: "Emphasized",

            press:
              this._saveDepartment.bind(this)
          });

        this._createDepartmentDialog =
          new Dialog({
            title: "Novo Departamento",

            contentWidth:
              "32rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveDepartmentButton,

            endButton:
              new Button({
                text: "Cancelar",

                press: function () {
                  this
                    ._createDepartmentDialog
                    .close();
                }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._createDepartmentDialog
          );
      },

      // ======================================================
      // SALVAR NOVO DEPARTAMENTO
      // ======================================================

      _saveDepartment: async function () {

        const name =
          this
            ._departmentNameInput
            .getValue()
            .trim();

        const acronym =
          this
            ._departmentAcronymInput
            .getValue()
            .trim()
            .toUpperCase();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do departamento."
          );

          this
            ._departmentNameInput
            .focus();

          return;
        }

        if (!acronym) {

          MessageBox.warning(
            "Informe a sigla do departamento."
          );

          this
            ._departmentAcronymInput
            .focus();

          return;
        }

        try {

          this
            ._saveDepartmentButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase + "/departments",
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
                    name: name,
                    acronym: acronym
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível cadastrar o departamento.";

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
            ._createDepartmentDialog
            .close();

          await this._loadDepartments();

          MessageToast.show(
            "Departamento cadastrado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao cadastrar departamento."
          );

        } finally {

          this
            ._saveDepartmentButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // EDITAR DEPARTAMENTO
      // ======================================================

      onEditDepartment: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        event.cancelBubble();

        const department =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        this._editingDepartmentId =
          department.id;

        if (!this._editDepartmentDialog) {
          this._buildEditDepartmentDialog();
        }

        this
          ._editDepartmentNameInput
          .setValue(
            department.name || ""
          );

        this
          ._editDepartmentAcronymInput
          .setValue(
            department.acronym || ""
          );

        this
          ._editDepartmentDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR EDIÇÃO DE DEPARTAMENTO
      // ======================================================

      _buildEditDepartmentDialog: function () {

        this._editDepartmentNameInput =
          new Input({
            width: "100%"
          });

        this._editDepartmentAcronymInput =
          new Input({
            width: "100%",
            maxLength: 20
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text: "Nome do departamento",
                required: true,
                labelFor:
                  this._editDepartmentNameInput
              }),

              this._editDepartmentNameInput,

              new Label({
                text: "Sigla",
                required: true,
                labelFor:
                  this._editDepartmentAcronymInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editDepartmentAcronymInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveEditDepartmentButton =
          new Button({
            text: "Salvar alterações",
            type: "Emphasized",

            press:
              this._saveEditDepartment.bind(this)
          });

        this._editDepartmentDialog =
          new Dialog({
            title: "Editar Departamento",

            contentWidth:
              "32rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveEditDepartmentButton,

            endButton:
              new Button({
                text: "Cancelar",

                press: function () {
                  this
                    ._editDepartmentDialog
                    .close();
                }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._editDepartmentDialog
          );
      },

      // ======================================================
      // SALVAR EDIÇÃO DO DEPARTAMENTO
      // ======================================================

      _saveEditDepartment: async function () {

        const name =
          this
            ._editDepartmentNameInput
            .getValue()
            .trim();

        const acronym =
          this
            ._editDepartmentAcronymInput
            .getValue()
            .trim()
            .toUpperCase();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do departamento."
          );

          return;
        }

        if (!acronym) {

          MessageBox.warning(
            "Informe a sigla do departamento."
          );

          return;
        }

        try {

          this
            ._saveEditDepartmentButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/departments/" +
              this._editingDepartmentId,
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
                    name: name,
                    acronym: acronym
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível atualizar o departamento.";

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
            ._editDepartmentDialog
            .close();

          await this._loadDepartments();

          MessageToast.show(
            "Departamento atualizado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao atualizar departamento."
          );

        } finally {

          this
            ._saveEditDepartmentButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // GERENCIAR CARGOS
      // ======================================================

      onManageJobTitles: async function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        event.cancelBubble();

        const department =
          event
            .getSource()
            .getBindingContext()
            .getObject();

        try {

          this._selectedDepartment =
            department;

          if (!this._jobTitlesDialog) {
            this._buildJobTitlesDialog();
          }

          this
            ._jobTitlesDialog
            .setTitle(
              "Cargos - " +
              department.name
            );

          await this._loadJobTitles(
            department.id
          );

          this
            ._jobTitlesDialog
            .open();

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Não foi possível carregar os cargos."
          );
        }
      },

      // ======================================================
      // CONSTRUIR DIÁLOGO DE CARGOS
      // ======================================================

      _buildJobTitlesDialog: function () {

        this._jobTitlesList =
          new List({
            noDataText:
              "Nenhum cargo cadastrado para este departamento."
          });

        /*
         * Cada cargo fica clicável.
         *
         * Ao clicar na linha, abrimos a edição.
         */
        this._jobTitlesList.bindItems({
          path: "jobTitles>/items",

          template:
            new StandardListItem({
              title:
                "{jobTitles>name}",

              description:
                "{jobTitles>level}",

              info:
                "{jobTitles>type}",

              icon:
                "sap-icon://employee",

              type:
                "Navigation",

              press:
                this.onEditJobTitle.bind(this)
            })
        });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Text({
                text:
                  "Clique em um cargo para editar suas informações."
              }),

              this
                ._jobTitlesList
                .addStyleClass(
                  "sapUiSmallMarginTop"
                )

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._jobTitlesDialog =
          new Dialog({
            title: "Cargos",

            contentWidth:
              "42rem",

            contentHeight:
              "28rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              new Button({
                text: "Novo Cargo",
                icon: "sap-icon://add",
                type: "Emphasized",

                press:
                  this.onCreateJobTitle.bind(this)
              }),

            endButton:
              new Button({
                text: "Fechar",

                press: function () {
                  this
                    ._jobTitlesDialog
                    .close();
                }.bind(this)
              })
          });

        this
          ._jobTitlesDialog
          .setModel(
            new JSONModel({
              items: []
            }),
            "jobTitles"
          );

        this
          .getView()
          .addDependent(
            this._jobTitlesDialog
          );
      },

      // ======================================================
      // CARREGAR CARGOS
      // ======================================================

      _loadJobTitles: async function (departmentId) {

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase + "/job-titles",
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
            "Não foi possível carregar os cargos."
          );
        }

        const allJobTitles =
          await response.json();

        const jobTitles =
          allJobTitles.filter(
            function (jobTitle) {

              return (
                jobTitle.departmentId ===
                departmentId
              );
            }
          );

        this
          ._jobTitlesDialog
          .getModel("jobTitles")
          .setProperty(
            "/items",
            jobTitles
          );
      },

      // ======================================================
      // NOVO CARGO
      // ======================================================

      onCreateJobTitle: function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        if (!this._selectedDepartment) {

          MessageBox.warning(
            "Selecione um departamento."
          );

          return;
        }

        if (!this._createJobTitleDialog) {
          this._buildCreateJobTitleDialog();
        }

        this
          ._jobTitleNameInput
          .setValue("");

        this
          ._jobTitleLevelInput
          .setValue("");

        this
          ._jobTitleTypeInput
          .setValue("");

        this
          ._createJobTitleDialog
          .setTitle(
            "Novo Cargo - " +
            this._selectedDepartment.name
          );

        this
          ._createJobTitleDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR NOVO CARGO
      // ======================================================

      _buildCreateJobTitleDialog: function () {

        this._jobTitleNameInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Analista Financeiro"
          });

        this._jobTitleLevelInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Analista"
          });

        this._jobTitleTypeInput =
          new Input({
            width: "100%",
            placeholder:
              "Ex.: Operacional"
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text: "Cargo",
                required: true,
                labelFor:
                  this._jobTitleNameInput
              }),

              this._jobTitleNameInput,

              new Label({
                text: "Nível",
                required: true,
                labelFor:
                  this._jobTitleLevelInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._jobTitleLevelInput,

              new Label({
                text: "Tipo",
                required: true,
                labelFor:
                  this._jobTitleTypeInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._jobTitleTypeInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveJobTitleButton =
          new Button({
            text: "Cadastrar",
            type: "Emphasized",

            press:
              this._saveJobTitle.bind(this)
          });

        this._createJobTitleDialog =
          new Dialog({
            title: "Novo Cargo",

            contentWidth:
              "32rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveJobTitleButton,

            endButton:
              new Button({
                text: "Cancelar",

                press: function () {
                  this
                    ._createJobTitleDialog
                    .close();
                }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._createJobTitleDialog
          );
      },

      // ======================================================
      // SALVAR NOVO CARGO
      // ======================================================

      _saveJobTitle: async function () {

        if (!this._selectedDepartment) {

          MessageBox.warning(
            "Departamento não selecionado."
          );

          return;
        }

        const name =
          this
            ._jobTitleNameInput
            .getValue()
            .trim();

        const level =
          this
            ._jobTitleLevelInput
            .getValue()
            .trim();

        const type =
          this
            ._jobTitleTypeInput
            .getValue()
            .trim();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do cargo."
          );

          return;
        }

        if (!level) {

          MessageBox.warning(
            "Informe o nível do cargo."
          );

          return;
        }

        if (!type) {

          MessageBox.warning(
            "Informe o tipo do cargo."
          );

          return;
        }

        try {

          this
            ._saveJobTitleButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase + "/job-titles",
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

                    departmentId:
                      this._selectedDepartment.id,

                    name:
                      name,

                    level:
                      level,

                    type:
                      type
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível cadastrar o cargo.";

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
            ._createJobTitleDialog
            .close();

          await this._loadJobTitles(
            this._selectedDepartment.id
          );

          MessageToast.show(
            "Cargo cadastrado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao cadastrar cargo."
          );

        } finally {

          this
            ._saveJobTitleButton
            .setEnabled(true);
        }
      },

      // ======================================================
      // EDITAR CARGO
      // ======================================================

      onEditJobTitle: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

        const jobTitle =
          event
            .getSource()
            .getBindingContext("jobTitles")
            .getObject();

        this._editingJobTitle =
          jobTitle;

        if (!this._editJobTitleDialog) {
          this._buildEditJobTitleDialog();
        }

        this
          ._editJobTitleNameInput
          .setValue(
            jobTitle.name || ""
          );

        this
          ._editJobTitleLevelInput
          .setValue(
            jobTitle.level || ""
          );

        this
          ._editJobTitleTypeInput
          .setValue(
            jobTitle.type || ""
          );

        this
          ._editJobTitleDialog
          .setTitle(
            "Editar Cargo - " +
            jobTitle.name
          );

        this
          ._editJobTitleDialog
          .open();
      },

      // ======================================================
      // CONSTRUIR EDIÇÃO DE CARGO
      // ======================================================

      _buildEditJobTitleDialog: function () {

        this._editJobTitleNameInput =
          new Input({
            width: "100%"
          });

        this._editJobTitleLevelInput =
          new Input({
            width: "100%"
          });

        this._editJobTitleTypeInput =
          new Input({
            width: "100%"
          });

        const content =
          new VBox({
            width: "100%",

            items: [

              new Label({
                text: "Cargo",
                required: true,
                labelFor:
                  this._editJobTitleNameInput
              }),

              this._editJobTitleNameInput,

              new Label({
                text: "Nível",
                required: true,
                labelFor:
                  this._editJobTitleLevelInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editJobTitleLevelInput,

              new Label({
                text: "Tipo",
                required: true,
                labelFor:
                  this._editJobTitleTypeInput
              }).addStyleClass(
                "sapUiSmallMarginTop"
              ),

              this._editJobTitleTypeInput

            ]
          });

        content.addStyleClass(
          "sapUiSmallMargin"
        );

        this._saveEditJobTitleButton =
          new Button({
            text: "Salvar alterações",
            type: "Emphasized",

            press:
              this._saveEditJobTitle.bind(this)
          });

        this._editJobTitleDialog =
          new Dialog({
            title: "Editar Cargo",

            contentWidth:
              "32rem",

            stretchOnPhone:
              true,

            content: [
              content
            ],

            beginButton:
              this._saveEditJobTitleButton,

            endButton:
              new Button({
                text: "Cancelar",

                press: function () {
                  this
                    ._editJobTitleDialog
                    .close();
                }.bind(this)
              })
          });

        this
          .getView()
          .addDependent(
            this._editJobTitleDialog
          );
      },

      // ======================================================
      // SALVAR EDIÇÃO DO CARGO
      // ======================================================

      _saveEditJobTitle: async function () {

        if (!this._editingJobTitle) {

          MessageBox.error(
            "Não foi possível identificar o cargo."
          );

          return;
        }

        const name =
          this
            ._editJobTitleNameInput
            .getValue()
            .trim();

        const level =
          this
            ._editJobTitleLevelInput
            .getValue()
            .trim();

        const type =
          this
            ._editJobTitleTypeInput
            .getValue()
            .trim();

        if (!name) {

          MessageBox.warning(
            "Informe o nome do cargo."
          );

          return;
        }

        if (!level) {

          MessageBox.warning(
            "Informe o nível do cargo."
          );

          return;
        }

        if (!type) {

          MessageBox.warning(
            "Informe o tipo do cargo."
          );

          return;
        }

        try {

          this
            ._saveEditJobTitleButton
            .setEnabled(false);

          const token =
            await this
              .getOwnerComponent()
              .getAccessToken();

          const response =
            await fetch(
              this._apiBase +
              "/job-titles/" +
              this._editingJobTitle.id,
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

                    departmentId:
                      this._editingJobTitle
                        .departmentId,

                    name:
                      name,

                    level:
                      level,

                    type:
                      type
                  })
              }
            );

          const responseText =
            await response.text();

          if (!response.ok) {

            let message =
              "Não foi possível atualizar o cargo.";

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
            ._editJobTitleDialog
            .close();

          await this._loadJobTitles(
            this._editingJobTitle
              .departmentId
          );

          MessageToast.show(
            "Cargo atualizado com sucesso."
          );

        } catch (error) {

          MessageBox.error(
            error.message ||
            "Erro ao atualizar cargo."
          );

        } finally {

          this
            ._saveEditJobTitleButton
            .setEnabled(true);
        }
      }

    }
  );
});