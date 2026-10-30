sap.ui.define(["sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox"], function (Controller, JSONModel, MessageBox) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.AuditTrail", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy: false, allowed: false, items: [], actions: [],
        filter: {actor: "", action: "", result: "", from: "", to: ""}, page: 1, pageText: "", previous: false, next: false,
        hasDetail: false, detail: {}}), "audit");
      this.getView().getModel("audit").setSizeLimit(1000);
      this.getOwnerComponent().getRouter().getRoute("auditTrail").attachPatternMatched(this._enter, this);
    },
    _api: async function (path) {
      const token = await this.getOwnerComponent().getAccessToken();
      const response = await fetch("/api/v1/audit-trail" + path, {headers: {Authorization: "Bearer " + token}, cache: "no-store"});
      if (!response.ok) {
        const data = await response.json().catch(function () {return {};});
        throw new Error(data.message || (response.status === 403 ? "Consulta permitida somente a administradores e auditores." : "Não foi possível consultar a auditoria."));
      }
      return response.json();
    },
    _run: async function (action) {
      const m = this.getView().getModel("audit"); m.setProperty("/busy", true);
      try {await action.call(this);} catch (e) {MessageBox.error(e.message);} finally {m.setProperty("/busy", false);}
    },
    _enter: function () {
      this._run(async function () {
        const m = this.getView().getModel("audit");
        m.setProperty("/items", []); m.setProperty("/hasDetail", false); m.setProperty("/allowed", false);
        const token = await this.getOwnerComponent().getAccessToken();
        if (!token || !this.getOwnerComponent().getModel("session").getProperty("/canAudit"))
          throw new Error("Consulta permitida somente a administradores e auditores.");
        const data = await this._api("/options");
        m.setProperty("/actions", [{key: "", text: "Todas"}].concat(data.actions.map(function (x) {return {key: x, text: x};})));
        m.setProperty("/allowed", true); await this._load(1);
      });
    },
    _stamp: function (value) {
      if (!value) return "";
      return new Intl.DateTimeFormat("pt-BR", {timeZone: "America/Sao_Paulo",day:"2-digit",month:"2-digit",year:"numeric",hour:"2-digit",minute:"2-digit",second:"2-digit",hourCycle:"h23"}).format(new Date(value));
    },
    _load: async function (page) {
      const m = this.getView().getModel("audit"), f = m.getProperty("/filter");
      if (f.from && f.to && f.from > f.to) throw new Error("A data inicial não pode ser posterior à final.");
      const params = new URLSearchParams({page: String(page)});
      Object.keys(f).forEach(function (key) {if (f[key]) params.set(key, f[key]);});
      const data = await this._api("/?" + params.toString());
      data.items.forEach(function (x) {x.createdText = this._stamp(x.createdAt); x.resultState = x.result === "SUCCESS" ? "Success" : "Error";}.bind(this));
      m.setProperty("/items", data.items); m.setProperty("/page", data.page);
      m.setProperty("/previous", data.page > 1); m.setProperty("/next", data.page * data.pageSize < data.total);
      m.setProperty("/pageText", "Página " + data.page + " — " + data.total + " eventos encontrados");
      m.setProperty("/hasDetail", false); this.byId("auditTable").removeSelections(true);
    },
    onSearch: function () {this._run(async function () {await this._load(1);});},
    onClear: function () {this.getView().getModel("audit").setProperty("/filter", {actor:"",action:"",result:"",from:"",to:""});this.onSearch();},
    onPrevious: function () {this._run(async function () {await this._load(this.getView().getModel("audit").getProperty("/page") - 1);});},
    onNext: function () {this._run(async function () {await this._load(this.getView().getModel("audit").getProperty("/page") + 1);});},
    _json: function (value) {if (!value) return "Sem conteúdo registrado.";try {return JSON.stringify(JSON.parse(value), null, 2);} catch (e) {return value;}},
    onSelect: function (event) {
      const row = event.getParameter("listItem"); if (!row) return;
      const id = row.getBindingContext("audit").getProperty("id");
      this._run(async function () {
        const data = await this._api("/" + id); data.createdText = this._stamp(data.createdAt);
        data.beforeText = this._json(data.beforeJson); data.afterText = this._json(data.afterJson);
        const m = this.getView().getModel("audit"); m.setProperty("/detail", data);m.setProperty("/hasDetail", true);
      });
    }
  });
});
