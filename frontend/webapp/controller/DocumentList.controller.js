sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox", "sap/m/Dialog", "sap/m/VBox", "sap/m/Text", "sap/m/Title", "sap/m/Label", "sap/m/Input", "sap/m/TextArea", "sap/m/Select", "sap/ui/core/Item", "sap/m/DatePicker", "sap/m/Button", "sap/m/Link", "sap/m/MessageStrip", "sap/ui/unified/FileUploader", "sap/ui/model/Filter", "sap/ui/model/FilterOperator", "brgaap/sga/util/DocumentAcknowledgements"
], function (Controller, JSONModel, MessageBox, Dialog, VBox, Text, Title, Label, Input, TextArea, Select, Item, DatePicker, Button, Link, MessageStrip, FileUploader, Filter, FilterOperator, DocumentAcknowledgements) {
  "use strict";
  const kinds = {Policy: "Política", POP: "POP", Standard: "Norma", Plan: "Plano", Manual: "Manual", WorkInstruction: "Instrução de trabalho"};
  const states = {Draft: "Rascunho", InReview: "Em aprovação", Published: "Publicado", Obsolete: "Obsoleto"};
  const classes = {Public: "Pública", Internal: "Interna", Confidential: "Confidencial", Restricted: "Restrita"};
  const zero = "00000000-0000-0000-0000-000000000000";
  return Controller.extend("brgaap.sga.controller.DocumentList", {
    onInit: function () {
      const model = new JSONModel({busy: false, search: "", kind: "", state: "", items: [], summary: {}, truncated: false}); model.setSizeLimit(5000);
      this.getView().setModel(model, "docs"); this.getOwnerComponent().getRouter().getRoute("documents").attachPatternMatched(this._matched, this);
    },
    _matched: async function (e) { await this.onRefresh(); const id=e.getParameter("arguments")?.["?query"]?.documentId; if (/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(id||"")) this._detail(id); },
    onScienceDashboard: function () { this.getOwnerComponent().getRouter().navTo("scienceDashboard"); },
    onBack: function () { this.getOwnerComponent().getRouter().navTo("dashboard"); },
    _date: function (v) { return v ? new Date(v).toLocaleString("pt-BR", {timeZone: "America/Sao_Paulo"}) : "—"; },
    _day: function (v) { return v ? v.split("-").reverse().join("/") : "—"; },
    _api: async function (path, body, method) {
      const token = await this.getOwnerComponent().getAccessToken();
      const response = await fetch("/api/v1/documents" + path, {method: method || (body ? "POST" : "GET"), cache: "no-store", headers: {Authorization: "Bearer " + token, "Content-Type": "application/json"}, body: body ? JSON.stringify(body) : undefined});
      const data = await response.json().catch(function () { return {}; }); if (!response.ok) throw new Error(data.message || "Falha na operação (" + response.status + ")."); return data;
    },
    onRefresh: async function () {
      const m = this.getView().getModel("docs"); if (m.getProperty("/busy")) return; m.setProperty("/busy", true);
      try {
        const data = await this._api("?search=" + encodeURIComponent(m.getProperty("/search") || ""));
        data.items.forEach(function (x) {
          x.kindText = kinds[x.document.kind]; x.latestText = x.latest ? "v" + x.latest.number + " • " + states[x.latest.state] : "—";
          x.stateColor = x.latest && x.latest.state === "Published" ? "Success" : x.latest && x.latest.state === "InReview" ? "Warning" : "None";
          x.publishedText = x.published ? "v" + x.published.number + " • Vigência: " + this._day(x.published.effectiveOn) : "Sem versão publicada";
          x.reviewText = x.published ? this._day(x.published.reviewOn) : "—"; x.reviewColor = x.published && x.published.reviewOn < data.today ? "Error" : "None";
        }.bind(this));
        ["items", "summary", "truncated"].forEach(function (key) { m.setProperty("/" + key, data[key]); }); this.onFilter();
      } catch (error) { MessageBox.error(error.message); } finally { m.setProperty("/busy", false); }
    },
    onFilter: function () {
      const m = this.getView().getModel("docs"), filters = [], tables = this.getView().findAggregatedObjects(true, function (c) { return c.isA("sap.m.Table"); });
      if (m.getProperty("/kind")) filters.push(new Filter("document/kind", FilterOperator.EQ, m.getProperty("/kind")));
      if (m.getProperty("/state")) filters.push(new Filter("latest/state", FilterOperator.EQ, m.getProperty("/state")));
      if (tables[0] && tables[0].getBinding("items")) tables[0].getBinding("items").filter(filters);
    },
    onCreate: function () { this._form(null, null, false); },
    onDetail: function (event) { this._detail(event.getSource().getBindingContext("docs").getObject().document.id); },
    _form: async function (doc, version, edit) {
      try {
        const users = await this._api("/recipients"), list = await this._api(""), controls = {}, box = new VBox({width: "100%"}).addStyleClass("sapUiSmallMargin");
        const usersOptions = users.filter(function (u) { return u.status === "Active"; }).map(function (u) { return [u.id, u.fullName + " — " + u.corporateEmail]; });
        const fields = [
          {key: "code", label: "Código único", max: 80, disabled: !!doc}, {key: "kind", label: "Tipo de documento", options: Object.entries(kinds), disabled: !!doc},
          {key: "title", label: "Título", max: 200}, {key: "category", label: "Categoria", max: 120}, {key: "summary", label: "Objetivo e escopo", area: true, max: 3000, optional: true},
          {key: "classification", label: "Classificação da informação", options: Object.entries(classes)},
          {key: "ownerUserId", label: "Responsável pelo documento", options: usersOptions}, {key: "approverUserId", label: "Aprovador (outro usuário ativo com acesso ao módulo)", options: usersOptions},
          {key: "policyDocumentId", label: "Política de referência", optional: true, options: [["", "Sem vínculo"]].concat(list.items.filter(function (x) { return x.document.kind === "Policy" && (!doc || x.document.id !== doc.id); }).map(function (x) { return [x.document.id, x.document.code + " — " + (x.latest ? x.latest.title : "")]; }))},
          {key: "officialUrl", label: "Link oficial HTTPS (pode complementar o PDF)", max: 1500, optional: true},
          {key: "effectiveOn", label: "Início da vigência", date: true}, {key: "reviewOn", label: "Próxima revisão", date: true},
          {key: "changeNotes", label: "Descrição das alterações / justificativa desta versão", area: true, max: 2000}
        ];
        const initial = Object.assign({kind: "Policy", classification: "Internal", effectiveOn: new Date().toLocaleDateString("sv-SE"), reviewOn: new Date(new Date().setFullYear(new Date().getFullYear() + 1)).toLocaleDateString("sv-SE")}, version || {}, doc ? {code: doc.code, kind: doc.kind} : {});
        if (version && !edit) initial.changeNotes = "";
        fields.forEach(function (f) {
          const value = initial[f.key] || ""; let c;
          if (f.options) c = new Select({width: "100%", forceSelection: false, selectedKey: value, enabled: !f.disabled, items: f.options.map(function (o) { return new Item({key: o[0], text: o[1]}); })});
          else if (f.date) c = new DatePicker({width: "100%", value: value, valueFormat: "yyyy-MM-dd", displayFormat: "dd/MM/yyyy"});
          else if (f.area) c = new TextArea({width: "100%", value: value, rows: 3, maxLength: f.max});
          else c = new Input({width: "100%", value: value, maxLength: f.max, editable: !f.disabled});
          controls[f.key] = c; box.addItem(new Label({text: f.label, required: !f.optional, labelFor: c.getId()})); box.addItem(c);
        });
        let saving = false;
        const dialog = new Dialog({title: edit ? "Editar rascunho" : doc ? "Criar nova versão" : "Cadastrar documento", contentWidth: "48rem", content: [box], beginButton: new Button({text: "Salvar rascunho", type: "Emphasized", press: async function () {
          if (saving) return; saving = true; dialog.setBusy(true);
          try {
            const body = {revision: edit ? version.revision : zero};
            fields.forEach(function (f) { const c = controls[f.key], value = f.options ? c.getSelectedKey() : c.getValue().trim(); if (!f.optional && !value) throw new Error("Preencha: " + f.label); if (f.date && !c.getDateValue()) throw new Error("Data inválida: " + f.label); body[f.key] = f.key === "policyDocumentId" ? value || null : value; });
            const result = await this._api(doc ? "/" + doc.id + "/versions" + (edit ? "/" + version.id : "") : "", body, edit ? "PUT" : "POST");
            dialog.close(); await this.onRefresh(); this._detail(doc ? doc.id : result.id);
          } catch (error) { MessageBox.error(error.message); } finally { saving = false; if (!dialog.isDestroyed()) dialog.setBusy(false); }
        }.bind(this)}), endButton: new Button({text: "Cancelar", press: function () { if (!saving) dialog.close(); }})});
        dialog.attachAfterClose(function () { dialog.destroy(); }); this.getView().addDependent(dialog); dialog.open();
      } catch (error) { MessageBox.error(error.message); }
    },
    _action: function (id, version, action, done) {
      const titles = {submit: "Enviar para aprovação", approve: "Aprovar e publicar", reject: "Rejeitar e devolver ao rascunho", withdraw: "Retirar da aprovação", obsolete: "Tornar versão obsoleta"};
      const reason = new TextArea({width: "100%", rows: 4, maxLength: 1000, placeholder: "Justificativa obrigatória"}); let saving = false;
      const d = new Dialog({title: titles[action], contentWidth: "35rem", content: [reason], beginButton: new Button({text: "Confirmar", type: "Emphasized", press: async function () {
        if (saving) return; if (!reason.getValue().trim()) { MessageBox.error("Informe a justificativa."); return; } saving = true; d.setBusy(true);
        try { await this._api("/" + id + "/versions/" + version.id + "/" + action, {revision: version.revision, reason: reason.getValue().trim()}); d.close(); await done(); await this.onRefresh(); } catch (e) { MessageBox.error(e.message); } finally { saving = false; if (!d.isDestroyed()) d.setBusy(false); }
      }.bind(this)}), endButton: new Button({text: "Cancelar", press: function () { if (!saving) d.close(); }})}); d.attachAfterClose(function () { d.destroy(); }); this.getView().addDependent(d); d.open();
    },
    _file: async function (id, version, file, open) {
      // Abre a janela no gesto do usuário; o conteúdo só chega após autorização da API.
      const tab = open ? window.open("about:blank", "_blank") : null; if (tab) tab.opener = null;
      try {
        const token = await this.getOwnerComponent().getAccessToken(), response = await fetch("/api/v1/documents/" + id + "/versions/" + version.id + "/files/" + file.id, {cache: "no-store", headers: {Authorization: "Bearer " + token}});
        if (!response.ok) { const e = await response.json().catch(function () { return {}; }); throw new Error(e.message || "Falha ao obter PDF (" + response.status + ")."); }
        const url = URL.createObjectURL(await response.blob());
        if (open && tab) tab.location.replace(url); else { const a = document.createElement("a"); a.href = url; a.download = "SGA-Documento-v" + version.number + ".pdf"; document.body.appendChild(a); a.click(); a.remove(); }
        setTimeout(function () { URL.revokeObjectURL(url); }, 60000);
      } catch (e) { if (tab) tab.close(); MessageBox.error(e.message); }
    },
    _detail: async function (id) {
      try {
        const data = await this._api("/" + id), users = await this._api("/recipients"), names = new Map(users.map(function (u) { return [u.id, u.fullName]; })), box = new VBox({width: "100%"}).addStyleClass("sapUiSmallMargin");
        let busy = false;
        const dialog = new Dialog({title: data.document.code + " — " + kinds[data.document.kind], contentWidth: "60rem", content: [box], endButton: new Button({text: "Fechar", press: function () { if (!busy) dialog.close(); }})});
        const refresh = async function () { dialog.close(); await this._detail(id); }.bind(this);
        box.addItem(new Button({text: "Distribuir e acompanhar ciência", icon: "sap-icon://task", press: function () { dialog.close(); DocumentAcknowledgements.open(this, data.document, function () { this._detail(id); }.bind(this)); }.bind(this)}));
        if (!data.versions.some(function (v) { return ["Draft", "InReview"].includes(v.state); })) box.addItem(new Button({text: "Criar nova versão", icon: "sap-icon://add-document", type: "Emphasized", press: function () { dialog.close(); this._form(data.document, data.versions[0], false); }.bind(this)}));
        data.versions.forEach(function (v) {
          const files = data.files.filter(function (f) { return f.versionId === v.id; });
          box.addItem(new Title({text: "Versão " + v.number + " • " + states[v.state] + " — " + v.title, level: "H3", wrapping: true}).addStyleClass("sapUiMediumMarginTop"));
          ["Categoria: " + v.category + " • Classificação: " + classes[v.classification], "Responsável: " + (names.get(v.ownerUserId) || v.ownerUserId) + " • Aprovador: " + (names.get(v.approverUserId) || v.approverUserId), "Vigência: " + this._day(v.effectiveOn) + " • Próxima revisão: " + this._day(v.reviewOn), "Objetivo / escopo: " + (v.summary || "—"), "Alterações: " + v.changeNotes, "Criada por " + v.createdBy + " em " + this._date(v.createdAt)].forEach(function (text) { box.addItem(new Text({text: text})); });
          if (v.policyDocumentId) box.addItem(new Button({text: "Consultar política de referência", press: function () { this._detail(v.policyDocumentId); }.bind(this)}));
          if (v.officialUrl) box.addItem(new Link({text: "Acessar link oficial", href: v.officialUrl, target: "_blank"}));
          if (v.publishedAt) box.addItem(new Text({text: "Publicada por " + v.publishedBy + " em " + this._date(v.publishedAt)}));
          if (v.lastDecisionReason) box.addItem(new Text({text: "Última decisão: " + v.lastDecisionReason}));
          if (v.obsoleteAt) box.addItem(new Text({text: "Obsoleta desde " + this._date(v.obsoleteAt) + " • Motivo: " + v.obsoleteReason}));
          files.forEach(function (f) {
            box.addItem(new Text({text: (f.isCurrent ? "PDF ATUAL: " : "PDF SUBSTITUÍDO: ") + f.originalFileName + " • " + (f.size / 1048576).toFixed(2) + " MiB • " + f.createdBy + " • " + this._date(f.createdAt)}).addStyleClass("sapUiSmallMarginTop"));
            box.addItem(new Text({text: "SHA-256: " + f.sha256}));
            box.addItem(new Button({text: "Abrir documento", icon: "sap-icon://pdf-attachment", press: function () { this._file(id, v, f, true); }.bind(this)}));
            box.addItem(new Button({text: "Baixar PDF", icon: "sap-icon://download", press: function () { this._file(id, v, f, false); }.bind(this)}));
          }.bind(this));
          if (v.state === "Draft") {
            box.addItem(new Button({text: "Editar rascunho", press: function () { dialog.close(); this._form(data.document, v, true); }.bind(this)}));
            const uploader = new FileUploader({buttonText: "Selecionar PDF", fileType: ["pdf"], maximumFileSize: 10, uploadOnChange: false}), fileLabel = new Text({text: "Anexe o PDF antes de enviar para aprovação. Substituições no rascunho preservam os PDFs anteriores."}); let selected = null;
            uploader.attachChange(function (e) { selected = (e.getParameter("files") || [])[0] || null; });
            uploader.attachTypeMissmatch(function () { selected = null; MessageBox.error("Selecione um PDF."); }); uploader.attachFileSizeExceed(function () { selected = null; MessageBox.error("Limite: 10 MiB."); });
            box.addItem(fileLabel); box.addItem(uploader); box.addItem(new Button({text: files.length ? "Substituir PDF do rascunho" : "Anexar PDF", press: async function () {
              if (busy) return; if (!selected || !selected.size || selected.size > 10485760 || !/\.pdf$/i.test(selected.name)) { MessageBox.error("Selecione um PDF com conteúdo e até 10 MiB."); return; }
              busy = true; dialog.setBusy(true);
              try {
                const token = await this.getOwnerComponent().getAccessToken(), r = await fetch("/api/v1/documents/" + id + "/versions/" + v.id + "/file", {method: "POST", headers: {Authorization: "Bearer " + token, "Content-Type": "application/octet-stream", "X-SGA-FileName": encodeURIComponent(selected.name), "X-SGA-Revision": v.revision}, body: selected});
                const result = await r.json().catch(function () { return {}; }); if (!r.ok) throw new Error(result.message || "Falha ao anexar PDF."); await refresh();
              } catch (e) { MessageBox.error(e.message); } finally { busy = false; if (!dialog.isDestroyed()) dialog.setBusy(false); }
            }.bind(this)}));
            box.addItem(new Button({text: "Enviar para aprovação", type: "Emphasized", press: function () { if (!busy) this._action(id, v, "submit", refresh); }.bind(this)}));
          }
          if (v.state === "InReview") {
            if (v.approverUserId === data.accountId && v.submittedByUserId !== data.accountId && v.ownerUserId !== data.accountId) ["approve", "reject"].forEach(function (action) { box.addItem(new Button({text: action === "approve" ? "Aprovar e publicar" : "Rejeitar", type: action === "approve" ? "Emphasized" : "Default", press: function () { this._action(id, v, action, refresh); }.bind(this)})); }.bind(this));
            box.addItem(new Button({text: "Retirar da aprovação para corrigir", press: function () { this._action(id, v, "withdraw", refresh); }.bind(this)}));
          }
          if (v.state === "Published") box.addItem(new Button({text: "Tornar obsoleta", press: function () { this._action(id, v, "obsolete", refresh); }.bind(this)}));
        }.bind(this));
        box.addItem(new MessageStrip({text: "A classificação é uma identificação documental. Todos os operadores com este módulo liberado podem consultar seu acervo. O acesso ao link externo segue as permissões do repositório de origem.", type: "Information", showIcon: true}).addStyleClass("sapUiSmallMarginTop"));
        dialog.attachAfterClose(function () { dialog.destroy(); }); this.getView().addDependent(dialog); dialog.open();
      } catch (e) { MessageBox.error(e.message); }
    }
  });
});
