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
  "sap/m/Select",
  "sap/ui/core/Item",
  "sap/m/Button"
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
  Select,
  Item,
  Button
) {
  "use strict";

  return Controller.extend("brgaap.sga.controller.UserList", {

    _apiBase: "/api/v1",

    // ======================================================
    // INICIALIZAÇÃO
    // ======================================================

    onInit: function () {
      this.getOwnerComponent().getRouter().getRoute("users").attachPatternMatched(this._loadUsers, this);
    },

    // ======================================================
    // CARREGAR USUÁRIOS
    // ======================================================

    _loadUsers: async function () {
      try {

        const token =
          await this.getOwnerComponent().getAccessToken();

        const response =
          await fetch(this._apiBase + "/users", {
            headers: {
              "Accept": "application/json",
              "Authorization": "Bearer " + token
            }
          });

        if (!response.ok) {
          throw new Error("Falha ao carregar usuários.");
        }

        const data =
          await response.json();

        const items = data.map(function (user) {

          let statusText = "";
          let statusState = "None";

          switch (user.status) {

            case "Active":
              statusText = "Ativo";
              statusState = "Success";
              break;

            case "Inactive":
              statusText = "Inativo";
              statusState = "Error";
              break;

            case "PendingActivation":
              statusText = "Aguardando ativação";
              statusState = "Warning";
              break;

            case "Suspended":
              statusText = "Suspenso";
              statusState = "Warning";
              break;

            case "OnLeave":
              statusText = "Afastado";
              statusState = "Information";
              break;

            default:
              statusText = user.status || "";
              statusState = "None";
              break;
          }

          return {
            ...user,

            statusText: statusText,
            statusState: statusState,

            canActivate:
              user.status !== "Active" && user.status !== "Suspended" && user.status !== "PendingActivation",
            canRequestAdmission: user.status === "PendingActivation",
            canResumeHr: user.status === "Suspended",

            canDeactivate:
              user.status === "Active"
          };
        });

        this.getView().setModel(
          new JSONModel({
            items: items
          })
        );

      } catch (error) {

        MessageToast.show(
          error.message ||
          "Erro ao carregar usuários."
        );

        this.getView().setModel(
          new JSONModel({
            items: []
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
        this.byId("usersTable")
          .getBinding("items");

      if (!value) {
        binding.filter([]);
        return;
      }

      binding.filter(
        new Filter({
          filters: [

            new Filter(
              "fullName",
              FilterOperator.Contains,
              value
            ),

            new Filter(
              "corporateEmail",
              FilterOperator.Contains,
              value
            ),

            new Filter(
              "employeeNumber",
              FilterOperator.Contains,
              value
            )

          ],

          and: false
        })
      );
    },

    // ======================================================
    // ABRIR USUÁRIO
    // ======================================================

    onOpenUser: function (event) {

      const id =
        event
          .getSource()
          .getBindingContext()
          .getProperty("id");

      this
        .getOwnerComponent()
        .getRouter()
        .navTo(
          "userDetail",
          {
            userId: id
          }
        );
    },

    // ======================================================
    // VISUALIZAR ACESSOS
    // ======================================================

    onToggleAccesses: function (event) {

      event.cancelBubble();

      MessageToast.show(
        "A expansão inline utiliza /users/{id}/accesses e será ativada no incremento de perfis e permissões."
      );
    },

    // ======================================================
    // ATIVAR USUÁRIO
    // ======================================================

    onRequestAdmission: function () { this.getOwnerComponent().getRouter().navTo("myTickets", {"?query": {onboarding:"true"}}); },
    onResumeHr: function (event) {
      if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;
      event.cancelBubble();const u=event.getSource().getBindingContext().getObject(),box=new VBox({width:"100%"}).addStyleClass("sapUiSmallMargin"),email=new Input({width:"100%",maxLength:254,placeholder:u.corporateEmail}),reason=new Input({width:"100%",maxLength:1000,placeholder:"Justificativa da retomada autorizada"});box.addItem(new Label({text:"Confirme o e-mail: "+u.corporateEmail,labelFor:email}));box.addItem(email);box.addItem(new Label({text:"Justificativa",labelFor:reason}));box.addItem(reason);const d=new Dialog({title:"Retomar após afastamento · "+u.fullName,contentWidth:"40rem",content:[box],endButton:new Button({text:"Cancelar",press:()=>{if(!d.getBusy())d.close();}})});this.getView().addDependent(d);d.attachAfterClose(()=>d.destroy());d.setBeginButton(new Button({text:"Retomar cadastro e vínculos elegíveis",type:"Emphasized",press:async()=>{if(d.getBusy())return;if(!reason.getValue().trim()||email.getValue().trim().toLowerCase()!==u.corporateEmail.toLowerCase()){MessageBox.error("Confirme o e-mail e informe a justificativa.");return;}d.setBusy(true);try{const token=await this.getOwnerComponent().getAccessToken(),r=await fetch("/api/v1/users/"+u.id+"/resume-hr",{method:"POST",headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},body:JSON.stringify({reason:reason.getValue().trim(),confirmationEmail:email.getValue().trim()})}),result=await r.json().catch(()=>({}));if(!r.ok)throw Error(result.message||"Falha na retomada.");d.close();await this._loadUsers();MessageBox.success(result.message+" Retomados: "+result.resumed+"; permanecem suspensos: "+result.remaining+".");}catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed())d.setBusy(false);}}}));d.open();
    },

    onActivateUser: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

      event.cancelBubble();

      const user =
        event
          .getSource()
          .getBindingContext()
          .getObject();

      MessageBox.confirm(
        "Deseja ativar o usuário " +
        user.fullName +
        "?",
        {
          title: "Ativar usuário",

          emphasizedAction:
            MessageBox.Action.OK,

          onClose: async function (action) {

            if (
              action !==
              MessageBox.Action.OK
            ) {
              return;
            }

            try {

              const token =
                await this
                  .getOwnerComponent()
                  .getAccessToken();

              const response =
                await fetch(
                  this._apiBase +
                  "/users/" +
                  user.id +
                  "/activate",
                  {
                    method: "PATCH",

                    headers: {
                      "Authorization":
                        "Bearer " + token
                    }
                  }
                );

              if (!response.ok) {
                throw new Error(
                  "Não foi possível ativar o usuário."
                );
              }

              await this._loadUsers();

              MessageToast.show(
                "Usuário ativado com sucesso."
              );

            } catch (error) {

              MessageBox.error(
                error.message ||
                "Erro ao ativar usuário."
              );
            }
          }.bind(this)
        }
      );
    },

    // ======================================================
    // INATIVAR USUÁRIO
    // ======================================================

    onDeactivateUser: function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

      event.cancelBubble();

      const user =
        event
          .getSource()
          .getBindingContext()
          .getObject();

      MessageBox.confirm(
        "Deseja realmente inativar o usuário " +
        user.fullName +
        "?",
        {
          title: "Inativar usuário",

          emphasizedAction:
            MessageBox.Action.OK,

          onClose: async function (action) {

            if (
              action !==
              MessageBox.Action.OK
            ) {
              return;
            }

            try {

              const token =
                await this
                  .getOwnerComponent()
                  .getAccessToken();

              const response =
                await fetch(
                  this._apiBase +
                  "/users/" +
                  user.id +
                  "/deactivate",
                  {
                    method: "PATCH",

                    headers: {
                      "Authorization":
                        "Bearer " + token
                    }
                  }
                );

              if (!response.ok) {
                throw new Error(
                  "Não foi possível inativar o usuário."
                );
              }

              await this._loadUsers();

              MessageToast.show(
                "Usuário inativado com sucesso."
              );

            } catch (error) {

              MessageBox.error(
                error.message ||
                "Erro ao inativar usuário."
              );
            }
          }.bind(this)
        }
      );
    },

    // ======================================================
    // EDITAR USUÁRIO
    // ======================================================

    onEditUser: async function (event) {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

      event.cancelBubble();

      const user =
        event
          .getSource()
          .getBindingContext()
          .getObject();

      try {

        if (!this._editUserDialog) {
          this._buildEditUserDialog();
        }

        this._editingUserId =
          user.id;

        await this._loadEditUserLookups(
          user
        );

        this._editFullNameInput.setValue(
          user.fullName || ""
        );

        this._editEmailInput.setValue(
          user.corporateEmail || ""
        );

        this._editEmployeeNumberInput.setValue(
          user.employeeNumber || ""
        );

        this._editEmploymentTypeSelect.setSelectedKey(
          String(user.employmentType || 1)
        );

        this._editUserDialog.open();

      } catch (error) {

        MessageBox.error(
          error.message ||
          "Não foi possível abrir a edição do usuário."
        );
      }
    },

    // ======================================================
    // CONSTRUIR DIÁLOGO DE EDIÇÃO
    // ======================================================

    _buildEditUserDialog: function () {

      this._editFullNameInput =
        new Input({
          width: "100%"
        });

      this._editEmailInput =
        new Input({
          width: "100%"
        });

      this._editEmployeeNumberInput =
        new Input({
          width: "100%"
        });

      this._editDepartmentSelect =
        new Select({
          width: "100%",

          change:
            this._onEditDepartmentChange.bind(this)
        });

      this._editJobTitleSelect =
        new Select({
          width: "100%"
        });

      this._editEmploymentTypeSelect =
        new Select({
          width: "100%"
        });

      this._editEmploymentTypeSelect.addItem(
        new Item({
          key: "1",
          text: "Colaborador"
        })
      );

      this._editEmploymentTypeSelect.addItem(
        new Item({
          key: "2",
          text: "Contratado"
        })
      );

      this._editEmploymentTypeSelect.addItem(
        new Item({
          key: "3",
          text: "Terceiro"
        })
      );

      this._editEmploymentTypeSelect.addItem(
        new Item({
          key: "4",
          text: "Estagiário"
        })
      );

      const formContent =
        new VBox({
          width: "100%",

          items: [

            new Label({
              text: "Nome completo",
              required: true,
              labelFor:
                this._editFullNameInput
            }),

            this._editFullNameInput,

            new Label({
              text: "E-mail corporativo",
              required: true,
              labelFor:
                this._editEmailInput
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._editEmailInput,

            new Label({
              text: "Matrícula",
              required: true,
              labelFor:
                this._editEmployeeNumberInput
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._editEmployeeNumberInput,

            new Label({
              text: "Departamento",
              required: true,
              labelFor:
                this._editDepartmentSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._editDepartmentSelect,

            new Label({
              text: "Cargo",
              required: true,
              labelFor:
                this._editJobTitleSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._editJobTitleSelect,

            new Label({
              text: "Tipo de vínculo",
              required: true,
              labelFor:
                this._editEmploymentTypeSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._editEmploymentTypeSelect
          ]
        });

      formContent.addStyleClass(
        "sapUiSmallMargin"
      );

      this._saveEditUserButton =
        new Button({
          text: "Salvar alterações",
          type: "Emphasized",

          press:
            this._saveEditUser.bind(this)
        });

      this._editUserDialog =
        new Dialog({
          title: "Editar Usuário",

          contentWidth:
            "36rem",

          stretchOnPhone:
            true,

          content: [
            formContent
          ],

          beginButton:
            this._saveEditUserButton,

          endButton:
            new Button({
              text: "Cancelar",

              press: function () {
                this
                  ._editUserDialog
                  .close();
              }.bind(this)
            })
        });

      this
        .getView()
        .addDependent(
          this._editUserDialog
        );
    },

    // ======================================================
    // CARREGAR LOOKUPS DA EDIÇÃO
    // ======================================================

    _loadEditUserLookups: async function (user) {

      const token =
        await this
          .getOwnerComponent()
          .getAccessToken();

      const responses =
        await Promise.all([

          fetch(
            this._apiBase +
            "/departments",
            {
              headers: {
                "Accept":
                  "application/json",

                "Authorization":
                  "Bearer " + token
              }
            }
          ),

          fetch(
            this._apiBase +
            "/job-titles",
            {
              headers: {
                "Accept":
                  "application/json",

                "Authorization":
                  "Bearer " + token
              }
            }
          )

        ]);

      const departmentsResponse =
        responses[0];

      const jobTitlesResponse =
        responses[1];

      if (!departmentsResponse.ok) {
        throw new Error(
          "Não foi possível carregar os departamentos."
        );
      }

      if (!jobTitlesResponse.ok) {
        throw new Error(
          "Não foi possível carregar os cargos."
        );
      }

      const departments =
        await departmentsResponse.json();

      this._allEditJobTitles =
        await jobTitlesResponse.json();

      this
        ._editDepartmentSelect
        .removeAllItems();

      departments.forEach(
        function (department) {

          this
            ._editDepartmentSelect
            .addItem(
              new Item({
                key: department.id,
                text: department.name
              })
            );

        }.bind(this)
      );

      this
        ._editDepartmentSelect
        .setSelectedKey(
          user.departmentId
        );

      this._fillEditJobTitles(
        user.departmentId
      );

      this
        ._editJobTitleSelect
        .setSelectedKey(
          user.jobTitleId
        );
    },

    // ======================================================
    // TROCA DE DEPARTAMENTO NA EDIÇÃO
    // ======================================================

    _onEditDepartmentChange: function (event) {

      const departmentId =
        event
          .getSource()
          .getSelectedKey();

      this._fillEditJobTitles(
        departmentId
      );
    },

    // ======================================================
    // CARGOS DA EDIÇÃO
    // ======================================================

    _fillEditJobTitles: function (departmentId) {

      this
        ._editJobTitleSelect
        .removeAllItems();

      if (!this._allEditJobTitles) {
        return;
      }

      const filteredJobTitles =
        this._allEditJobTitles.filter(
          function (jobTitle) {

            return (
              jobTitle.departmentId ===
              departmentId
            );
          }
        );

      filteredJobTitles.forEach(
        function (jobTitle) {

          this
            ._editJobTitleSelect
            .addItem(
              new Item({
                key: jobTitle.id,
                text: jobTitle.name
              })
            );

        }.bind(this)
      );

      if (
        filteredJobTitles.length > 0
      ) {

        this
          ._editJobTitleSelect
          .setSelectedKey(
            filteredJobTitles[0].id
          );
      }
    },

    // ======================================================
    // SALVAR EDIÇÃO
    // ======================================================

    _saveEditUser: async function () {

      const fullName =
        this
          ._editFullNameInput
          .getValue()
          .trim();

      const corporateEmail =
        this
          ._editEmailInput
          .getValue()
          .trim();

      const employeeNumber =
        this
          ._editEmployeeNumberInput
          .getValue()
          .trim();

      const departmentId =
        this
          ._editDepartmentSelect
          .getSelectedKey();

      const jobTitleId =
        this
          ._editJobTitleSelect
          .getSelectedKey();

      const employmentType =
        Number(
          this
            ._editEmploymentTypeSelect
            .getSelectedKey()
        );

      if (!fullName) {
        MessageBox.warning(
          "Informe o nome completo."
        );
        return;
      }

      if (!corporateEmail) {
        MessageBox.warning(
          "Informe o e-mail corporativo."
        );
        return;
      }

      if (
        !corporateEmail
          .toLowerCase()
          .endsWith("@brgaap.com")
      ) {
        MessageBox.warning(
          "O e-mail deve utilizar o domínio @brgaap.com."
        );
        return;
      }

      if (!employeeNumber) {
        MessageBox.warning(
          "Informe a matrícula."
        );
        return;
      }

      if (!departmentId) {
        MessageBox.warning(
          "Selecione um departamento."
        );
        return;
      }

      if (!jobTitleId) {
        MessageBox.warning(
          "Selecione um cargo."
        );
        return;
      }

      const payload = {
        fullName: fullName,
        corporateEmail: corporateEmail,
        employeeNumber: employeeNumber,
        departmentId: departmentId,
        jobTitleId: jobTitleId,
        employmentType: employmentType
      };

      try {

        this
          ._saveEditUserButton
          .setEnabled(false);

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase +
            "/users/" +
            this._editingUserId,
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
                JSON.stringify(
                  payload
                )
            }
          );

        const responseText =
          await response.text();

        if (!response.ok) {

          let message =
            "Não foi possível atualizar o usuário.";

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
          ._editUserDialog
          .close();

        await this._loadUsers();

        MessageToast.show(
          "Usuário atualizado com sucesso."
        );

      } catch (error) {

        MessageBox.error(
          error.message ||
          "Erro ao atualizar usuário."
        );

      } finally {

        this
          ._saveEditUserButton
          .setEnabled(true);
      }
    },

    // ======================================================
    // NOVO USUÁRIO
    // ======================================================

    onCreateUser: async function () {
        if (!this.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;

      try {

        if (!this._createUserDialog) {
          this._buildCreateUserDialog();
        }

        this._clearCreateUserForm();

        await this._loadCreateUserLookups();

        this._createUserDialog.open();

      } catch (error) {

        MessageBox.error(
          error.message ||
          "Não foi possível abrir o cadastro de usuário."
        );
      }
    },

    // ======================================================
    // CONSTRUIR DIÁLOGO DE CADASTRO
    // ======================================================

    _buildCreateUserDialog: function () {

      this._fullNameInput =
        new Input({
          placeholder:
            "Ex.: André Luiz da Cruz Reis",
          width: "100%"
        });

      this._emailInput =
        new Input({
          placeholder:
            "nome.sobrenome@brgaap.com",
          width: "100%"
        });

      this._employeeNumberInput =
        new Input({
          placeholder:
            "Ex.: 001",
          width: "100%"
        });

      this._departmentSelect =
        new Select({
          width: "100%",

          change:
            this._onDepartmentChange.bind(this)
        });

      this._jobTitleSelect =
        new Select({
          width: "100%"
        });

      this._employmentTypeSelect =
        new Select({
          width: "100%",
          selectedKey: "1"
        });

      this._employmentTypeSelect.addItem(
        new Item({
          key: "1",
          text: "Colaborador"
        })
      );

      this._employmentTypeSelect.addItem(
        new Item({
          key: "2",
          text: "Contratado"
        })
      );

      this._employmentTypeSelect.addItem(
        new Item({
          key: "3",
          text: "Terceiro"
        })
      );

      this._employmentTypeSelect.addItem(
        new Item({
          key: "4",
          text: "Estagiário"
        })
      );

      const formContent =
        new VBox({
          width: "100%",

          items: [

            new Label({
              text: "Nome completo",
              required: true,
              labelFor:
                this._fullNameInput
            }),

            this._fullNameInput,

            new Label({
              text: "E-mail corporativo",
              required: true,
              labelFor:
                this._emailInput
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._emailInput,

            new Label({
              text: "Matrícula",
              required: true,
              labelFor:
                this._employeeNumberInput
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._employeeNumberInput,

            new Label({
              text: "Departamento",
              required: true,
              labelFor:
                this._departmentSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._departmentSelect,

            new Label({
              text: "Cargo",
              required: true,
              labelFor:
                this._jobTitleSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._jobTitleSelect,

            new Label({
              text: "Tipo de vínculo",
              required: true,
              labelFor:
                this._employmentTypeSelect
            }).addStyleClass(
              "sapUiSmallMarginTop"
            ),

            this._employmentTypeSelect
          ]
        });

      formContent.addStyleClass(
        "sapUiSmallMargin"
      );

      this._saveUserButton =
        new Button({
          text: "Cadastrar",
          type: "Emphasized",

          press:
            this._saveNewUser.bind(this)
        });

      this._createUserDialog =
        new Dialog({
          title: "Novo Usuário",

          contentWidth:
            "36rem",

          stretchOnPhone:
            true,

          content: [
            formContent
          ],

          beginButton:
            this._saveUserButton,

          endButton:
            new Button({
              text: "Cancelar",

              press: function () {
                this
                  ._createUserDialog
                  .close();
              }.bind(this)
            })
        });

      this
        .getView()
        .addDependent(
          this._createUserDialog
        );
    },

    // ======================================================
    // LOOKUPS DO CADASTRO
    // ======================================================

    _loadCreateUserLookups: async function () {

      const token =
        await this
          .getOwnerComponent()
          .getAccessToken();

      const responses =
        await Promise.all([

          fetch(
            this._apiBase +
            "/departments",
            {
              headers: {
                "Accept":
                  "application/json",

                "Authorization":
                  "Bearer " + token
              }
            }
          ),

          fetch(
            this._apiBase +
            "/job-titles",
            {
              headers: {
                "Accept":
                  "application/json",

                "Authorization":
                  "Bearer " + token
              }
            }
          )

        ]);

      const departmentsResponse =
        responses[0];

      const jobTitlesResponse =
        responses[1];

      if (!departmentsResponse.ok) {
        throw new Error(
          "Não foi possível carregar os departamentos."
        );
      }

      if (!jobTitlesResponse.ok) {
        throw new Error(
          "Não foi possível carregar os cargos."
        );
      }

      const departments =
        await departmentsResponse.json();

      this._allJobTitles =
        await jobTitlesResponse.json();

      this
        ._departmentSelect
        .removeAllItems();

      departments.forEach(
        function (department) {

          this
            ._departmentSelect
            .addItem(
              new Item({
                key: department.id,
                text: department.name
              })
            );

        }.bind(this)
      );

      if (departments.length > 0) {

        const departmentId =
          departments[0].id;

        this
          ._departmentSelect
          .setSelectedKey(
            departmentId
          );

        this._fillJobTitles(
          departmentId
        );
      }
    },

    // ======================================================
    // TROCA DE DEPARTAMENTO NO CADASTRO
    // ======================================================

    _onDepartmentChange: function (event) {

      const departmentId =
        event
          .getSource()
          .getSelectedKey();

      this._fillJobTitles(
        departmentId
      );
    },

    // ======================================================
    // CARGOS DO CADASTRO
    // ======================================================

    _fillJobTitles: function (departmentId) {

      this
        ._jobTitleSelect
        .removeAllItems();

      if (!this._allJobTitles) {
        return;
      }

      const filteredJobTitles =
        this._allJobTitles.filter(
          function (jobTitle) {

            return (
              jobTitle.departmentId ===
              departmentId
            );
          }
        );

      filteredJobTitles.forEach(
        function (jobTitle) {

          this
            ._jobTitleSelect
            .addItem(
              new Item({
                key: jobTitle.id,
                text: jobTitle.name
              })
            );

        }.bind(this)
      );

      if (
        filteredJobTitles.length > 0
      ) {

        this
          ._jobTitleSelect
          .setSelectedKey(
            filteredJobTitles[0].id
          );
      }
    },

    // ======================================================
    // LIMPAR CADASTRO
    // ======================================================

    _clearCreateUserForm: function () {

      if (!this._fullNameInput) {
        return;
      }

      this
        ._fullNameInput
        .setValue("");

      this
        ._emailInput
        .setValue("");

      this
        ._employeeNumberInput
        .setValue("");

      this
        ._employmentTypeSelect
        .setSelectedKey("1");

      this
        ._departmentSelect
        .removeAllItems();

      this
        ._jobTitleSelect
        .removeAllItems();

      this._allJobTitles = [];
    },

    // ======================================================
    // SALVAR NOVO USUÁRIO
    // ======================================================

    _saveNewUser: async function () {

      const fullName =
        this
          ._fullNameInput
          .getValue()
          .trim();

      const corporateEmail =
        this
          ._emailInput
          .getValue()
          .trim();

      const employeeNumber =
        this
          ._employeeNumberInput
          .getValue()
          .trim();

      const departmentId =
        this
          ._departmentSelect
          .getSelectedKey();

      const jobTitleId =
        this
          ._jobTitleSelect
          .getSelectedKey();

      const employmentType =
        Number(
          this
            ._employmentTypeSelect
            .getSelectedKey()
        );

      if (!fullName) {
        MessageBox.warning(
          "Informe o nome completo."
        );
        return;
      }

      if (!corporateEmail) {
        MessageBox.warning(
          "Informe o e-mail corporativo."
        );
        return;
      }

      if (
        !corporateEmail
          .toLowerCase()
          .endsWith("@brgaap.com")
      ) {
        MessageBox.warning(
          "O e-mail deve utilizar o domínio @brgaap.com."
        );
        return;
      }

      if (!employeeNumber) {
        MessageBox.warning(
          "Informe a matrícula."
        );
        return;
      }

      if (!departmentId) {
        MessageBox.warning(
          "Selecione um departamento."
        );
        return;
      }

      if (!jobTitleId) {
        MessageBox.warning(
          "Selecione um cargo."
        );
        return;
      }

      const payload = {
        fullName: fullName,
        corporateEmail: corporateEmail,
        employeeNumber: employeeNumber,
        departmentId: departmentId,
        jobTitleId: jobTitleId,
        employmentType: employmentType
      };

      try {

        this
          ._saveUserButton
          .setEnabled(false);

        const token =
          await this
            .getOwnerComponent()
            .getAccessToken();

        const response =
          await fetch(
            this._apiBase +
            "/users",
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
                JSON.stringify(
                  payload
                )
            }
          );

        const responseText =
          await response.text();

        if (!response.ok) {

          let message =
            "Não foi possível cadastrar o usuário.";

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
          ._createUserDialog
          .close();

        await this._loadUsers();

        MessageToast.show(
          "Usuário cadastrado com sucesso."
        );

      } catch (error) {

        MessageBox.error(
          error.message ||
          "Erro ao cadastrar usuário."
        );

      } finally {

        this
          ._saveUserButton
          .setEnabled(true);
      }
    }

  });
});