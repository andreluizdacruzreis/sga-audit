sap.ui.define([
  "sap/m/Dialog", "sap/m/VBox", "sap/m/Text", "sap/m/Title", "sap/m/Label", "sap/m/Button", "sap/m/TextArea", "sap/m/MessageStrip", "sap/m/MessageBox", "sap/ui/unified/FileUploader"
], function (Dialog, VBox, Text, Title, Label, Button, TextArea, MessageStrip, MessageBox, FileUploader) {
  "use strict";
  return {
    open: function (controller, routineId, type, record) {
      if (!["runs", "restore-tests"].includes(type)) throw new Error("Tipo de registro inválido.");
      const base = "routines/" + routineId + "/" + type + "/" + record.id + "/evidence";
      const box = new VBox({width: "100%"}).addStyleClass("sapUiSmallMargin");
      let file = null, busy = false;
      const dialog = new Dialog({title: "Arquivos de evidência — " + (type === "runs" ? "execução" : "restauração"), contentWidth: "52rem", content: [box]});
      dialog.setEndButton(new Button({text: "Fechar", press: function () { if (!busy) dialog.close(); }}));
      dialog.attachAfterClose(function () { dialog.destroy(); });
      controller.getView().addDependent(dialog);
      function text(value) { box.addItem(new Text({text: value, wrapping: true})); }
      async function run(action) {
        if (busy) return;
        busy = true; dialog.setBusy(true);
        try { await action(); } catch (error) { MessageBox.error(error.message); }
        finally { busy = false; if (!dialog.isDestroyed()) dialog.setBusy(false); }
      }
      async function request(path, options) {
        const token = await controller.getOwnerComponent().getAccessToken();
        const response = await fetch("/api/v1/backups/" + path, Object.assign({}, options, {cache: "no-store", headers: Object.assign({}, options && options.headers, {Authorization: "Bearer " + token})}));
        if (!response.ok) {
          const data = await response.json().catch(function () { return {}; });
          throw new Error(data.message || "Falha na operação (" + response.status + ").");
        }
        return response;
      }
      function invalidate(item) {
        const reason = new TextArea({width: "100%", rows: 4, maxLength: 1000, placeholder: "Informe o motivo da invalidação"});
        let saving = false;
        const confirmation = new Dialog({title: "Invalidar anexo preservando o arquivo", contentWidth: "35rem", content: [reason], beginButton: new Button({text: "Invalidar", type: "Emphasized", press: async function () {
          if (saving) return;
          const value = reason.getValue().trim();
          if (!value) { MessageBox.error("Informe a justificativa."); return; }
          saving = true; confirmation.setBusy(true);
          await run(async function () {
            await controller._api(base + "/" + item.id + "/void", {reason: value});
            confirmation.close(); await load();
          });
          saving = false; if (!confirmation.isDestroyed()) confirmation.setBusy(false);
        }}), endButton: new Button({text: "Cancelar", press: function () { if (!saving) confirmation.close(); }})});
        confirmation.attachAfterClose(function () { confirmation.destroy(); });
        controller.getView().addDependent(confirmation); confirmation.open();
      }
      async function load() {
        const data = await controller._api(base);
        file = null; box.destroyItems();
        box.addItem(new MessageStrip({text: "Anexe relatórios e logs de evidência, sem senhas ou cópias do banco. PDF, PNG, JPG, TXT, LOG e CSV; até 10 MiB por arquivo. Limite por registro: 20 arquivos e 100 MiB, incluindo invalidados.", type: "Information", showIcon: true}));
        text("Armazenados: " + data.items.length + "/" + data.maxFiles + " arquivos • " + (data.totalBytes / 1048576).toFixed(2) + " MiB");
        if (data.parentVoided) {
          box.addItem(new MessageStrip({text: "Registro invalidado: os arquivos permanecem disponíveis para consulta, sem novos envios.", type: "Warning", showIcon: true}));
        } else {
          const description = new TextArea({width: "100%", rows: 3, maxLength: 1000, placeholder: "O que este arquivo comprova?"});
          const uploader = new FileUploader({width: "100%", buttonText: "Selecionar arquivo", fileType: ["pdf", "png", "jpg", "jpeg", "txt", "log", "csv"], maximumFileSize: 10, multiple: false, uploadOnChange: false,
            change: function (event) { file = (event.getParameter("files") || [])[0] || null; },
            typeMissmatch: function () { file = null; MessageBox.error("Formato permitido: PDF, PNG, JPG, TXT, LOG ou CSV."); },
            fileSizeExceed: function () { file = null; MessageBox.error("O arquivo deve ter no máximo 10 MiB."); }
          });
          const full = data.items.length >= data.maxFiles || data.totalBytes >= data.maxTotalBytes;
          uploader.setEnabled(!full);
          box.addItem(new Label({text: "Descrição da evidência", required: true, labelFor: description.getId()})); box.addItem(description); box.addItem(uploader);
          box.addItem(new Button({text: "Anexar evidência", type: "Emphasized", enabled: !full, press: function () { run(async function () {
            const detail = description.getValue().trim();
            if (!file || !file.size || file.size > data.maxBytes) throw new Error("Selecione um arquivo com conteúdo e até 10 MiB.");
            if (!/\.(pdf|png|jpe?g|txt|log|csv)$/i.test(file.name)) throw new Error("Formato de arquivo não permitido.");
            if (!detail) throw new Error("Descreva a evidência antes de anexar.");
            await request(base, {method: "POST", headers: {"Content-Type": "application/octet-stream", "X-SGA-FileName": encodeURIComponent(file.name), "X-SGA-Description": encodeURIComponent(detail)}, body: file});
            await load();
          }); }}));
        }
        box.addItem(new Title({text: "Histórico de anexos", level: "H3"}).addStyleClass("sapUiMediumMarginTop"));
        if (!data.items.length) text("Nenhum arquivo anexado a este registro.");
        data.items.forEach(function (item) {
          box.addItem(new Title({text: (item.voided ? "INVALIDADO • " : "") + item.originalFileName, level: "H4", wrapping: true}).addStyleClass("sapUiSmallMarginTop"));
          text(item.description + " • " + (item.size / 1048576).toFixed(2) + " MiB");
          text("Anexado por " + item.createdBy + " em " + controller._date(item.createdAt));
          text("SHA-256: " + item.sha256);
          if (item.voided) text("Invalidado por " + item.updatedBy + " em " + controller._date(item.updatedAt) + " • Motivo: " + item.voidReason);
          box.addItem(new Button({text: "Baixar arquivo", icon: "sap-icon://download", press: function () { run(async function () {
            const response = await request(base + "/" + item.id + "/download");
            const blob = await response.blob(), url = URL.createObjectURL(blob), anchor = document.createElement("a");
            anchor.href = url; anchor.download = item.fileName; document.body.appendChild(anchor); anchor.click(); anchor.remove();
            setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
          }); }}));
          if (!item.voided) box.addItem(new Button({text: "Invalidar anexo", press: function () { if (!busy) invalidate(item); }}));
        });
      }
      dialog.open(); run(load);
    }
  };
});
