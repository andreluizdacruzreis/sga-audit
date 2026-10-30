sap.ui.define(["sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox"], function (Controller, JSONModel, MessageBox) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.ChangePassword", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy: false}), "password");
      this.getOwnerComponent().getRouter().getRoute("changePassword").attachPatternMatched(function () {this._clear();}, this);
    },
    _clear: function () { ["currentPassword", "newPassword", "confirmPassword"].forEach(function (id) {this.byId(id).setValue("");}, this); },
    onSave: async function () {
      const current = this.byId("currentPassword").getValue(), value = this.byId("newPassword").getValue();
      if (!current || value !== this.byId("confirmPassword").getValue()) {MessageBox.warning("Informe a senha atual e confirme a nova senha corretamente."); return;}
      if (current === value || value.length < 12 || !/[A-Z]/.test(value) || !/[a-z]/.test(value) || !/[0-9]/.test(value) || !/[^a-zA-Z0-9]/.test(value)) {
        MessageBox.warning("Use uma senha diferente da atual, com pelo menos 12 caracteres, maiúscula, minúscula, número e símbolo.");return;
      }
      this.getView().getModel("password").setProperty("/busy", true);
      try {
        const component = this.getOwnerComponent(), token = await component.getAccessToken();
        const response = await fetch("/api/v1/auth/change-password", {method:"POST",headers:{Authorization:"Bearer " + token,"Content-Type":"application/json"},
          body: JSON.stringify({currentPassword: current,newPassword:value})});
        const data = await response.json().catch(function () {return {};});
        if (!response.ok) throw new Error(data.message || "Não foi possível alterar a senha.");
        this._clear();
        await component.logout();
        MessageBox.success("Senha alterada. Entre novamente com a nova senha.");
      } catch (error) {MessageBox.error(error.message);}
      finally {this.getView().getModel("password").setProperty("/busy",false);}
    },
    onLogout: async function () {this._clear();await this.getOwnerComponent().logout();}
  });
});
