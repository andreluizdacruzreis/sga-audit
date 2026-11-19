sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox"
], function (Controller, JSONModel, MessageToast, MessageBox) {
  "use strict";

  // ATIVACAO FUTURA, apos testes de RLS, identidade e endpoint.
  // Nao alterar este valor durante a fase de previa.
  var API_ENABLED = false;
  var API_PATH = "/api/v1/finance/personal/accounts";
  var TYPES = ["checking", "savings", "cash", "investment", "digital_wallet"];

  function blankForm() {
    return { id: "", name: "", institution: "", type: "checking" };
  }

  function normalizeAccount(a) {
    return {
      id: a.id,
      name: a.name || "",
      institution: a.institution || "",
      type: a.accountType || a.type || "checking",
      active: typeof a.isActive === "boolean" ? a.isActive : a.active !== false,
      currencyCode: a.currencyCode || "BRL"
    };
  }

  return Controller.extend("brgaap.sga.controller.FinanceAccounts", {
    onInit: function () {
      this.getView().setModel(new JSONModel({
        accounts: [], form: blankForm(), editing: false,
        busy: false, apiEnabled: API_ENABLED,
        notice: API_ENABLED
          ? "Operações financeiras sujeitas à autorização do servidor."
          : "Prévia interativa: registros temporários, sem gravação no servidor. Não utilize dados financeiros reais."
      }), "financeUi");
      this.getOwnerComponent().getRouter().getRoute("financeAccountsPersonal")
        .attachPatternMatched(this._onMatched, this);
    },

    onExit: function () {
      this.getOwnerComponent().getRouter().getRoute("financeAccountsPersonal")
        .detachPatternMatched(this._onMatched, this);
    },

    _onMatched: function () {
      if (API_ENABLED) {
        this._loadAccounts();
      }
    },

    onBack: function () {
      this.getOwnerComponent().getRouter().navTo("financePersonal");
    },

    onClear: function () {
      var model = this.getView().getModel("financeUi");
      model.setProperty("/form", blankForm());
      model.setProperty("/editing", false);
    },

    onEdit: function (event) {
      var model = this.getView().getModel("financeUi");
      if (model.getProperty("/busy")) { return; }
      var record = event.getSource().getBindingContext("financeUi").getObject();
      model.setProperty("/form", {
        id: record.id, name: record.name,
        institution: record.institution, type: record.type
      });
      model.setProperty("/editing", true);
    },

    _request: async function (path, method, body) {
      // Apenas chamado quando API_ENABLED foi explicitamente ativado.
      var token = await this.getOwnerComponent().getAccessToken();
      if (!token) { throw new Error("Sessão expirada. Entre novamente no SGA."); }
      var headers = { Authorization: "Bearer " + token };
      if (body !== undefined) { headers["Content-Type"] = "application/json"; }
      var response = await fetch(API_PATH + path, {
        method: method || "GET",
        headers: headers,
        cache: "no-store",
        body: body === undefined ? undefined : JSON.stringify(body)
      });
      if (!response.ok) {
        if (response.status === 401) { throw new Error("Sua sessão não está autenticada."); }
        if (response.status === 403) { throw new Error("Acesso financeiro não autorizado. Nenhuma operação foi realizada."); }
        if (response.status === 404) { throw new Error("Conta não encontrada ou indisponível."); }
        var data = await response.json().catch(function () { return {}; });
        throw new Error(data.message || ("Erro ao consultar o servidor (HTTP " + response.status + ")."));
      }
      if (response.status === 204) { return null; }
      return response.json();
    },

    _loadAccounts: async function () {
      var model = this.getView().getModel("financeUi");
      model.setProperty("/busy", true);
      try {
        var items = await this._request("/", "GET");
        if (!Array.isArray(items)) { throw new Error("Resposta inesperada da API financeira."); }
        model.setProperty("/accounts", items.map(normalizeAccount));
      } catch (error) {
        model.setProperty("/accounts", []);
        MessageBox.error(error.message);
      } finally {
        model.setProperty("/busy", false);
      }
    },

    onSave: async function () {
      var model = this.getView().getModel("financeUi");
      if (model.getProperty("/busy")) { return; }
      var form = model.getProperty("/form");
      var name = String(form.name || "").trim();
      var institution = String(form.institution || "").trim();
      if (name.length < 2 || name.length > 150) {
        MessageBox.warning("Informe um nome entre 2 e 150 caracteres."); return;
      }
      if (institution.length > 150) {
        MessageBox.warning("A instituição deve ter no máximo 150 caracteres."); return;
      }
      if (TYPES.indexOf(form.type) === -1) {
        MessageBox.warning("Tipo de conta inválido."); return;
      }
      if (!API_ENABLED) {
        var accounts = model.getProperty("/accounts").slice();
        var id = form.id;
        if (id) {
          var index = accounts.findIndex(function (a) { return a.id === id; });
          if (index < 0) { MessageBox.error("Conta temporária não encontrada."); return; }
          accounts[index] = Object.assign({}, accounts[index], {
            name: name, institution: institution, type: form.type
          });
        } else {
          accounts.push({
            id: "temp-" + Date.now() + "-" + Math.random().toString(36).slice(2),
            name: name, institution: institution, type: form.type,
            currencyCode: "BRL", active: true
          });
        }
        model.setProperty("/accounts", accounts);
        this.onClear();
        MessageToast.show("Conta atualizada somente nesta sessão.");
        return;
      }
      model.setProperty("/busy", true);
      try {
        var payload = { name: name, institution: institution || null, accountType: form.type };
        if (form.id) {
          await this._request("/" + encodeURIComponent(form.id), "PUT", payload);
        } else {
          await this._request("/", "POST", payload);
        }
        this.onClear();
        MessageToast.show("Conta salva no servidor.");
        // Evita executar _loadAccounts concorrente com o indicador busy.
        model.setProperty("/busy", false);
        await this._loadAccounts();
      } catch (error) {
        MessageBox.error(error.message);
      } finally {
        model.setProperty("/busy", false);
      }
    },

    onToggle: async function (event) {
      var model = this.getView().getModel("financeUi");
      if (model.getProperty("/busy")) { return; }
      var record = event.getSource().getBindingContext("financeUi").getObject();
      if (!API_ENABLED) {
        model.setProperty("/accounts", model.getProperty("/accounts").map(function (a) {
          return a.id === record.id ? Object.assign({}, a, { active: !a.active }) : a;
        }));
        MessageToast.show("Situação alterada somente nesta sessão.");
        return;
      }
      model.setProperty("/busy", true);
      try {
        await this._request("/" + encodeURIComponent(record.id) + "/status", "PATCH", {
          isActive: !record.active
        });
        model.setProperty("/busy", false);
        await this._loadAccounts();
        MessageToast.show("Situação atualizada no servidor.");
      } catch (error) {
        MessageBox.error(error.message);
      } finally {
        model.setProperty("/busy", false);
      }
    }
  });
});
