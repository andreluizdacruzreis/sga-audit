sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox"
], function (Controller, JSONModel, MessageToast, MessageBox) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.FinanceAccounts", {
    onInit: function () {
      this.getView().setModel(new JSONModel({
        accounts: [],
        form: { id: "", name: "", institution: "", type: "checking" },
        editing: false
      }), "financeUi");
    },
    onBack: function () { this.getOwnerComponent().getRouter().navTo("financePersonal"); },
    onClear: function () {
      var model = this.getView().getModel("financeUi");
      model.setProperty("/form", { id: "", name: "", institution: "", type: "checking" });
      model.setProperty("/editing", false);
    },
    onEdit: function (event) {
      var record = event.getSource().getBindingContext("financeUi").getObject();
      var model = this.getView().getModel("financeUi");
      model.setProperty("/form", { id: record.id, name: record.name, institution: record.institution, type: record.type });
      model.setProperty("/editing", true);
    },
    onSave: function () {
      var model = this.getView().getModel("financeUi");
      var form = model.getProperty("/form");
      var name = String(form.name || "").trim();
      var institution = String(form.institution || "").trim();
      var allowedTypes = ["checking", "savings", "cash", "investment"];
      if (name.length < 2 || name.length > 100) { MessageBox.warning("Informe um nome entre 2 e 100 caracteres."); return; }
      if (institution.length > 120) { MessageBox.warning("A instituiÃ§Ã£o deve ter no mÃ¡ximo 120 caracteres."); return; }
      if (allowedTypes.indexOf(form.type) === -1) { MessageBox.warning("Tipo de conta invÃ¡lido."); return; }
      var accounts = model.getProperty("/accounts").slice();
      var id = form.id;
      if (id) {
        var index = accounts.findIndex(function (a) { return a.id === id; });
        if (index < 0) { MessageBox.error("Registro nÃ£o encontrado nesta sessÃ£o."); return; }
        accounts[index] = Object.assign({}, accounts[index], { name: name, institution: institution, type: form.type });
      } else {
        accounts.push({ id: "temp-" + Date.now() + "-" + Math.random().toString(36).slice(2), name: name, institution: institution, type: form.type, active: true });
      }
      model.setProperty("/accounts", accounts);
      this.onClear();
      MessageToast.show("Registro temporÃ¡rio atualizado. Nenhum dado foi enviado ao servidor.");
    },
    onToggle: function (event) {
      var record = event.getSource().getBindingContext("financeUi").getObject();
      var model = this.getView().getModel("financeUi");
      var accounts = model.getProperty("/accounts").map(function (a) {
        return a.id === record.id ? Object.assign({}, a, { active: !a.active }) : a;
      });
      model.setProperty("/accounts", accounts);
      MessageToast.show("SituaÃ§Ã£o alterada somente nesta sessÃ£o.");
    }
  });
});