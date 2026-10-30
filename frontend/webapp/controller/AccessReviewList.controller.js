sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox", "sap/m/MessageToast",
  "sap/m/Dialog", "sap/m/TextArea", "sap/m/VBox", "sap/m/Text", "sap/m/Button"
], function (Controller, JSONModel, MessageBox, MessageToast, Dialog, TextArea, VBox, Text, Button) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.AccessReviewList", {
    onInit: function () {
      this.getView().setModel(new JSONModel({ campaigns: [], allCampaigns: [], search: "", statusFilter: "all", campaignCountText: "0 campanhas", items: [], busy: false, canCreate: false,
        canDecide: false, canExecute: false, hasCampaign: false, campaignDueText: "", campaign: null, showCreate: false,
        options: { users: [], departments: [], assets: [] }, form: { name: "", reviewerUserId: "", dueDate: "", departmentId: "", assetId: "" }
      }), "reviews");
      this.getView().getModel("reviews").setSizeLimit(10000);
      this.getOwnerComponent().getRouter().getRoute("accessReviews").attachPatternMatched(this.onRefresh, this);
      this.getOwnerComponent().getRouter().getRoute("accessReviewDetail").attachPatternMatched(this._onCampaignRoute, this);
    },
    _api: async function (path, body) {
      const token = await this.getOwnerComponent().getAccessToken();
      const response = await fetch("/api/v1/access-review-campaigns" + path, {
        method: body === undefined ? "GET" : "POST",
        headers: { Authorization: "Bearer " + token, "Content-Type": "application/json" },
        body: body === undefined ? undefined : JSON.stringify(body)
      });
      if (!response.ok) {
        const error = await response.json().catch(function () { return {}; });
        throw new Error(error.message || (response.status === 403 ? "Você não possui permissão para esta operação." : "Não foi possível concluir a operação."));
      }
      return response.json();
    },
    _run: async function (action) {
      const model = this.getView().getModel("reviews");
      model.setProperty("/busy", true);
      try { await action.call(this); }
      catch (error) { MessageBox.error(error.message); }
      finally { model.setProperty("/busy", false); }
    },
    _load: async function () {
      const data = await this._api("/");
      const m = this.getView().getModel("reviews");
      data.campaigns.forEach(function (c) { c.pendingText = c.pending + " / " + c.total; c.dueDateText = c.dueDate.split("-").reverse().join("/"); });
      m.setProperty("/allCampaigns", data.campaigns); m.setProperty("/canCreate", data.canCreate);
      this._applyFilters();
      if (m.getProperty("/campaign")) await this._detail(m.getProperty("/campaign/id"));
    },
    _formatTimestamp: function (value) {
      if (!value) return "";
      const date = new Date(value);
      if (Number.isNaN(date.getTime())) return "";
      return new Intl.DateTimeFormat("pt-BR", {
        timeZone: "America/Sao_Paulo", day: "2-digit", month: "2-digit", year: "numeric",
        hour: "2-digit", minute: "2-digit", second: "2-digit", hourCycle: "h23"
      }).format(date) + " (Brasília)";
    },
    _normalize: function (value) {
      return String(value || "").normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();
    },
    _applyFilters: function () {
      const m = this.getView().getModel("reviews");
      const query = this._normalize(m.getProperty("/search")).trim();
      const status = m.getProperty("/statusFilter");
      const all = m.getProperty("/allCampaigns") || [];
      const visible = all.filter(function (c) {
        const matchesSearch = !query || this._normalize(c.name + " " + (c.reviewerName || "")).includes(query);
        const matchesStatus = status === "all" || (status === "revocations" ? c.pendingRevocations > 0 : c.status === status);
        return matchesSearch && matchesStatus;
      }.bind(this));
      m.setProperty("/campaigns", visible);
      m.setProperty("/campaignCountText", visible.length + " de " + all.length + " campanhas");
      const selected = m.getProperty("/campaign/id");
      if (selected && !visible.some(function (c) { return c.id === selected; })) {
        m.setProperty("/campaign", null); m.setProperty("/hasCampaign", false);
        m.setProperty("/items", []); m.setProperty("/canDecide", false);
        this.byId("campaignTable").removeSelections(true);
      }
    },
    onSearch: function (event) {
      const value = event.getParameter("newValue") ?? event.getParameter("query") ?? "";
      this.getView().getModel("reviews").setProperty("/search", value); this._applyFilters();
    },
    onStatusFilter: function (event) {
      this.getView().getModel("reviews").setProperty("/statusFilter", event.getParameter("selectedItem").getKey());
      this._applyFilters();
    },
    onClearFilters: function () {
      const m = this.getView().getModel("reviews");
      m.setProperty("/search", ""); m.setProperty("/statusFilter", "all"); this._applyFilters();
    },
    _onCampaignRoute: function (event) {
      const id = event.getParameter("arguments").campaignId;
      this._run(async function () {
        const m = this.getView().getModel("reviews");
        m.setProperty("/search", ""); m.setProperty("/statusFilter", "all");
        m.setProperty("/campaign", null); m.setProperty("/hasCampaign", false); m.setProperty("/items", []);
        m.setProperty("/showCreate", false);
        await this._load(); await this._detail(id);
      });
    },
    onRefresh: function () { this._run(this._load); },
    onNew: function () {
      this._run(async function () {
        const m = this.getView().getModel("reviews");
        m.setProperty("/options", await this._api("/options"));
        m.setProperty("/form", { name: "", reviewerUserId: "", dueDate: "", departmentId: "", assetId: "" });
        m.setProperty("/showCreate", true);
      });
    },
    onCancelCreate: function () { this.getView().getModel("reviews").setProperty("/showCreate", false); },
    onCreate: function () {
      this._run(async function () {
        const m = this.getView().getModel("reviews"), f = m.getProperty("/form");
        if (!f.name.trim() || !f.reviewerUserId || !f.dueDate) throw new Error("Preencha nome, responsável e prazo.");
        const result = await this._api("/", { name: f.name, reviewerUserId: f.reviewerUserId, dueDate: f.dueDate,
          departmentId: f.departmentId || null, assetId: f.assetId || null });
        m.setProperty("/showCreate", false); await this._load(); await this._detail(result.id);
        MessageToast.show("Campanha criada com os acessos vigentes do escopo.");
      });
    },
    onSelect: function (event) {
      const row = event.getParameter("listItem");
      if (row) this._run(async function () { await this._detail(row.getBindingContext("reviews").getProperty("id")); });
    },
    _detail: async function (id) {
      const data = await this._api("/" + id), m = this.getView().getModel("reviews");
      data.items.forEach(function (item) {
        item.decidedAtText = this._formatTimestamp(item.decidedAt);
        item.scopeText = (item.environment || "") + " — " + (item.scope || "");
        item.decisionText = item.decision === "Keep" ? "Manter" : item.decision === "RevokeRequested" ? "Revogação solicitada" : "Pendente";
        item.canDecide = data.canDecide && !data.campaign.completedAt && !item.completedAt;
        item.canExecute = data.canExecute && item.decision === "RevokeRequested" && !item.revocationExecutedAt;
        item.executionText = item.revocationExecutedAt ? "Revogada em " + this._formatTimestamp(item.revocationExecutedAt) + " por " + item.revocationExecutedBy : "";
      }.bind(this));
      m.setProperty("/hasCampaign", true);
      m.setProperty("/campaignDueText", "Prazo: " + data.campaign.dueDate.split("-").reverse().join("/"));
      m.setProperty("/campaign", data.campaign); m.setProperty("/items", data.items);
      m.setProperty("/canDecide", data.canDecide && !data.campaign.completedAt);
      m.setProperty("/canExecute", data.canExecute);
    },
    onDecide: function (event) {
      const item = event.getSource().getBindingContext("reviews").getObject();
      const decision = event.getSource().data("decision");
      const dialog = new Dialog({ title: decision === "Keep" ? "Manter acesso" : "Solicitar revogação", contentWidth: "30rem" });
      const text = new TextArea({ width: "100%", rows: 4, maxLength: 1000, placeholder: "Justificativa obrigatória" });
      dialog.addContent(new VBox({ items: [new Text({ text: item.userName + " — " + item.assetName + " / " + item.profileName }), text] }).addStyleClass("sapUiSmallMargin"));
      dialog.setBeginButton(new Button({ text: "Registrar", type: "Emphasized", press: function () {
        if (!text.getValue().trim()) { MessageToast.show("Informe a justificativa."); return; }
        const justification = text.getValue(); dialog.close();
        this._run(async function () {
          const id = this.getView().getModel("reviews").getProperty("/campaign/id");
          await this._api("/" + id + "/items/" + item.id + "/decision", { decision: decision, justification: justification });
          await this._load(); MessageToast.show("Decisão registrada.");
        });
      }.bind(this) }));
      dialog.setEndButton(new Button({ text: "Cancelar", press: function () { dialog.close(); } }));
      dialog.attachAfterClose(function () { dialog.destroy(); }); this.getView().addDependent(dialog); dialog.open();
    },
    onExecute: function (event) {
      const item = event.getSource().getBindingContext("reviews").getObject();
      MessageBox.confirm("Executar a revogação de " + item.userName + " em " + item.assetName + "?", {
        onClose: function (action) {
          if (action !== MessageBox.Action.OK) return;
          this._run(async function () {
            const id = this.getView().getModel("reviews").getProperty("/campaign/id");
            await this._api("/" + id + "/items/" + item.id + "/execute-revocation", {}); await this._load();
            MessageToast.show("Revogação registrada no SGA.");
          });
        }.bind(this)
      });
    },
    onExport: function () {
      this._run(async function () {
        const id = this.getView().getModel("reviews").getProperty("/campaign/id");
        if (!id) throw new Error("Selecione uma campanha para exportar.");
        const token = await this.getOwnerComponent().getAccessToken();
        const response = await fetch("/api/v1/access-review-campaigns/" + id + "/export", {
          headers: { Authorization: "Bearer " + token }, cache: "no-store"
        });
        if (!response.ok) {
          const data = await response.json().catch(function () { return {}; });
          throw new Error(data.message || (response.status === 403 ? "Você não possui permissão para exportar esta campanha." : "Não foi possível exportar as evidências."));
        }
        const blob = await response.blob();
        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        const disposition = response.headers.get("Content-Disposition") || "";
        const filename = /filename="?([^";]+)"?/i.exec(disposition);
        link.href = url;
        link.download = filename ? filename[1] : "SGA_Revisao_" + id + ".csv";
        document.body.appendChild(link);
        try { link.click(); }
        finally { link.remove(); setTimeout(function () { URL.revokeObjectURL(url); }, 1000); }
        MessageToast.show("Exportação preparada para download.");
      });
    },
    onComplete: function () {
      this._run(async function () {
        const id = this.getView().getModel("reviews").getProperty("/campaign/id");
        await this._api("/" + id + "/complete", {}); await this._load(); MessageToast.show("Campanha concluída.");
      });
    }
  });
});
