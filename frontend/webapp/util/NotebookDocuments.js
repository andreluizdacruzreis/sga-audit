sap.ui.define([
  "sap/m/Dialog", "sap/m/VBox", "sap/m/HBox", "sap/m/Text", "sap/m/Title", "sap/m/Label",
  "sap/m/Button", "sap/m/Select", "sap/ui/core/Item", "sap/m/TextArea", "sap/m/MessageStrip",
  "sap/m/MessageBox", "sap/ui/unified/FileUploader"
], function (Dialog, VBox, HBox, Text, Title, Label, Button, Select, Item, TextArea, MessageStrip, MessageBox, FileUploader) {
  "use strict";
  const labels = { Delivery: "Termo de entrega", Return: "Termo de devolução", SignedDelivery: "Entrega — arquivo assinado anexado", SignedReturn: "Devolução — arquivo assinado anexado" };
  const MAX_BYTES = 10 * 1024 * 1024;
  return {
    open: async function (controller, custody) {
      const component = controller.getOwnerComponent();
      const base = "notebooks/custodies/" + encodeURIComponent(custody.id) + "/documents";
      let documents = [], selectedFile = null, running = false;
      const contents = new VBox({ width: "100%" }).addStyleClass("sapUiSmallMargin");
      const listing = new VBox({ width: "100%" });
      const term = new Select({ width: "100%", forceSelection: false, selectedKey: "" });
      const reason = new TextArea({ width: "100%", rows: 2, maxLength: 1000, placeholder: "Ex.: termo de entrega conferido e assinado pelo colaborador" });
      const uploader = new FileUploader({
        width: "100%", fileType: ["pdf"], mimeType: ["application/pdf"], maximumFileSize: 10,
        buttonText: "Escolher PDF", placeholder: "Documento assinado (até 10 MB)", uploadOnChange: false,
        change: function (event) { selectedFile = (event.getParameter("files") || [])[0] || null; },
        typeMissmatch: function () { selectedFile = null; uploader.clear(); MessageBox.warning("Selecione um arquivo PDF."); },
        fileSizeExceed: function () { selectedFile = null; uploader.clear(); MessageBox.warning("O PDF deve ter no máximo 10 MB."); }
      });
      const dialog = new Dialog({
        title: "Documentos da custódia", contentWidth: "55rem", verticalScrolling: true, content: [contents],
        endButton: new Button({ text: "Fechar", press: function () { if (!running) dialog.close(); } })
      });
      dialog.attachAfterClose(function () { dialog.destroy(); });
      controller.getView().addDependent(dialog);
      const request = controller._api.bind(controller);
      const errorResponse = async function (response) {
        const data = await response.json().catch(function () { return {}; });
        return new Error(data.message || "Não foi possível concluir a operação (" + response.status + ").");
      };
      const download = async function (document) {
        const token = await component.getAccessToken();
        const response = await fetch("/api/v1/" + base + "/" + document.id + "/download", {
          cache: "no-store", headers: { Authorization: "Bearer " + token }
        });
        if (!response.ok) throw await errorResponse(response);
        const blob = await response.blob(), url = URL.createObjectURL(blob), link = window.document.createElement("a");
        link.href = url; link.download = document.fileName; window.document.body.appendChild(link); link.click(); link.remove();
        window.setTimeout(function () { URL.revokeObjectURL(url); }, 30000);
      };
      const run = async function (operation) {
        if (running) return;
        running = true; dialog.setBusy(true);
        try { await operation(); } catch (error) { MessageBox.error(error.message); }
        finally { running = false; if (!dialog.isDestroyed()) dialog.setBusy(false); }
      };
      const reload = async function () {
        const data = await request(base + "/"); documents = data.items;
        const previous = term.getSelectedKey(); term.destroyItems(); listing.destroyItems();
        if (!documents.length) listing.addItem(new Text({ text: "Nenhum documento emitido para esta custódia." }));
        documents.forEach(function (document) {
          const box = new VBox().addStyleClass("sapUiSmallMarginTop");
          box.addItem(new Title({ text: labels[document.kind] || document.kind, level: "H5" }));
          box.addItem(new Text({ text: "Registrado em " + new Date(document.createdAt).toLocaleString("pt-BR") + " por " + document.createdBy }));
          box.addItem(new Text({ text: "Arquivo: " + document.fileName + " • " + (document.size / 1024).toFixed(1) + " KB" }));
          if (document.termId) box.addItem(new Text({ text: "Vinculado ao termo: " + document.termId }));
          box.addItem(new Text({ text: "Identificação SHA-256: " + document.sha256, wrapping: true }));
          if (document.reason) box.addItem(new Text({ text: "Registro: " + document.reason }));
          box.addItem(new Button({ text: "Baixar PDF", icon: "sap-icon://download", press: function () { run(function () { return download(document); }); } }));
          listing.addItem(box);
          if (!document.termId) term.addItem(new Item({ key: document.id, text: labels[document.kind] + " — " + document.id }));
        });
        term.setSelectedKey(documents.some(function (d) { return d.id === previous && !d.termId; }) ? previous : "");
      };
      const generate = function (kind) {
        run(async function () {
          const response = await request(base + "/terms", { kind: kind });
          await reload();
          const document = documents.find(function (d) { return d.id === response.id; });
          if (document) await download(document);
        });
      };
      contents.addItem(new Text({ text: custody.assetTag + " • " + custody.userName + " • Entrega: " + controller._date(custody.deliveredOn) }));
      contents.addItem(new MessageStrip({
        text: "O termo emitido é preservado. Confira os dados antes de assinar. Anexos adicionais mantêm os anteriores no histórico. O sistema armazena o arquivo; a assinatura deve ser conferida pelo responsável.",
        type: "Information", showIcon: true
      }).addStyleClass("sapUiSmallMarginTop"));
      contents.addItem(new HBox({ wrap: "Wrap", items: [
        new Button({ text: "Gerar / baixar termo de entrega", icon: "sap-icon://pdf-attachment", press: function () { generate("Delivery"); } }),
        new Button({ text: "Gerar / baixar termo de devolução", enabled: !!custody.returnedOn, press: function () { generate("Return"); } })
      ] }).addStyleClass("sapUiSmallMarginTop"));
      contents.addItem(listing);
      contents.addItem(new Title({ text: "Anexar documento assinado", level: "H4" }).addStyleClass("sapUiMediumMarginTop"));
      contents.addItem(new Label({ text: "Termo correspondente", required: true, labelFor: term.getId() })); contents.addItem(term);
      contents.addItem(new Label({ text: "Arquivo PDF", required: true, labelFor: uploader.getId() })); contents.addItem(uploader);
      contents.addItem(new Label({ text: "Justificativa / observações da conferência", required: true, labelFor: reason.getId() })); contents.addItem(reason);
      contents.addItem(new Button({ text: "Anexar ao histórico", type: "Emphasized", press: function () {
        run(async function () {
          if (!term.getSelectedKey()) throw new Error("Selecione o termo correspondente. Emita o termo primeiro, se necessário.");
          if (!selectedFile || !/\.pdf$/i.test(selectedFile.name)) throw new Error("Selecione o PDF assinado.");
          if (!selectedFile.size || selectedFile.size > MAX_BYTES) throw new Error("O PDF deve ter conteúdo e no máximo 10 MB.");
          if (!reason.getValue().trim()) throw new Error("Informe a justificativa / observações da conferência.");
          const token = await component.getAccessToken();
          const response = await fetch("/api/v1/" + base + "/" + term.getSelectedKey() + "/signed", {
            method: "POST", cache: "no-store", headers: { Authorization: "Bearer " + token, "Content-Type": "application/pdf", "X-SGA-Reason": encodeURIComponent(reason.getValue().trim()) },
            body: selectedFile
          });
          if (!response.ok) throw await errorResponse(response);
          const data = await response.json();
          selectedFile = null; uploader.clear(); reason.setValue(""); await reload(); MessageBox.success(data.message);
        });
      } }).addStyleClass("sapUiSmallMarginTop"));
      dialog.open(); await run(reload);
    }
  };
});
