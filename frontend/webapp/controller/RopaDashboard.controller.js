sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox"
], function (Controller, JSONModel, MessageBox) {
  "use strict";

  function prepare(data) {
    const d = data || {};
    const active = Number(d.active) || 0;
    const approved = Number(d.approved) || 0;
    return Object.assign({}, d, {
      active: active,
      approvalPercent: active ? Math.round(100 * approved / active) : 0,
      approvalLabel: active ? approved + " de " + active + " registros ativos aprovados" : "Nenhum registro ativo",
      generatedText: d.generatedAt ? new Date(d.generatedAt).toLocaleString("pt-BR") : "—",
      priorities: (d.priorities || []).map(function (x) {
        return Object.assign({}, x, {
          dueText: x.nextReviewDueAt ? new Date(x.nextReviewDueAt).toLocaleDateString("pt-BR") : "—"
        });
      }),
      sensitiveItems: d.sensitiveItems || []
    });
  }

  return Controller.extend("brgaap.sga.controller.RopaDashboard", {
    onInit: function () {
      this.getView().setModel(new JSONModel({
        busy: false, loaded: false, error: "", active: 0, approved: 0,
        priorities: [], sensitiveItems: [], approvalPercent: 0
      }), "privacyDash");
      this.getOwnerComponent().getRouter().getRoute("ropaDashboard").attachPatternMatched(this.onRefresh, this);
    },
    onExit: function () {
      this.getOwnerComponent().getRouter().getRoute("ropaDashboard").detachPatternMatched(this.onRefresh, this);
    },
    onRefresh: async function () {
      const m = this.getView().getModel("privacyDash");
      m.setProperty("/busy", true);
      m.setProperty("/error", "");
      try {
        const token = await this.getOwnerComponent().getAccessToken();
        const response = await fetch("/api/v1/privacy/ropa/dashboard", {
          headers: {Authorization: "Bearer " + token}, cache: "no-store"
        });
        if (!response.ok) throw new Error(response.status === 403 ?
          "Você não tem permissão para consultar este painel." :
          "Não foi possível carregar os indicadores (HTTP " + response.status + ").");
        const data = prepare(await response.json());
        m.setData(Object.assign({busy: false, loaded: true, error: ""}, data));
      } catch (e) {
        // Não exibir dados potencialmente desatualizados após falha.
        m.setData({busy: false, loaded: false, error: e.message,
          active: 0, approved: 0, priorities: [], sensitiveItems: [], approvalPercent: 0});
      } finally {
        m.setProperty("/busy", false);
      }
    },
    onNewTreatment: function () {
      this.getOwnerComponent().getRouter().navTo("ropa", {"?query": {action: "new"}});
    },
    onActions: function () { this.getOwnerComponent().getRouter().navTo("lgpdActions"); },
    onRisks: function () { this.getOwnerComponent().getRouter().navTo("privacyRisks"); },
    onCreateAction: function (event) {
      const ctx = event.getSource().getBindingContext("privacyDash");
      const item = ctx && ctx.getObject();
      if (!item || !item.id) { MessageBox.warning("Operação não identificada."); return; }
      this.getOwnerComponent().getRouter().navTo("lgpdActions", {"?query": {ropaId: item.id}});
    },
    onInventory: function () {
      this.getOwnerComponent().getRouter().navTo("ropa");
    },
    onOpenItem: function (event) {
      const ctx = event.getSource().getBindingContext("privacyDash");
      const item = ctx && ctx.getObject();
      if (!item || !item.code) { MessageBox.warning("Operação não identificada."); return; }
      this.getOwnerComponent().getRouter().navTo("ropa", {"?query": {q: item.code}});
    }
  });
});
