sap.ui.define([
  "sap/m/Dialog", "sap/m/VBox", "sap/m/Text", "sap/m/Input", "sap/m/TextArea", "sap/m/Label", "sap/m/Button", "sap/m/List", "sap/m/StandardListItem", "sap/m/MessageBox"
], function (Dialog, VBox, Text, Input, TextArea, Label, Button, List, StandardListItem, MessageBox) {
  "use strict";
  async function api(controller, id, path, body) {
    const token = await controller.getOwnerComponent().getAccessToken();
    const response = await fetch("/api/v1/users/" + encodeURIComponent(id) + path, {
      method: body === undefined ? "GET" : "POST", cache: "no-store",
      headers: {Authorization: "Bearer " + token, "Content-Type": "application/json"},
      body: body === undefined ? undefined : JSON.stringify(body)
    });
    const data = await response.json().catch(function () {return {};});
    if (!response.ok) throw new Error(data.message || "Não foi possível processar o desligamento.");
    return data;
  }
  return {
    open: async function (controller) {
      if (!controller.getOwnerComponent().getModel("permissions").getProperty("/canManageCatalogs")) return;
      const id = controller.getView().getModel().getProperty("/id"); if (!id) return;
      controller.getView().setBusy(true);
      let preview;
      try {preview = await api(controller, id, "/offboarding-preview");}
      catch (error) {MessageBox.error(error.message);return;}
      finally {controller.getView().setBusy(false);}
      if (!preview.canExecute) {MessageBox.warning(preview.blockReason || "Desligamento indisponível para esta conta.");return;}
      const reason = new TextArea({width:"100%", rows:3, maxLength:1000});
      const email = new Input({width:"100%", placeholder:preview.corporateEmail});
      const list = new List({noDataText:"Nenhum vínculo de acesso ativo."});
      preview.accesses.forEach(function (x) {list.addItem(new StandardListItem({
        title:x.asset + " / " + x.profile, description:x.environment + " — " + x.scope
      }));});
      const dialog = new Dialog({title:"Desligar usuário no SGA",contentWidth:"42rem",content:[
        new VBox({items:[
          new Text({text:preview.fullName + " — " + preview.corporateEmail}),
          new Text({text:"O cadastro será inativado. " + preview.activeAccessCount + " vínculos ativos serão revogados e " + preview.openRequestCount + " solicitações em aberto serão canceladas. " + (preview.hasLogin ? "As sessões da conta serão invalidadas." : "Não há conta de login vinculada.")}).addStyleClass("sapUiSmallMarginTop"),
          new Text({text:"A remoção dos acessos nos sistemas externos deve ser executada também nesses ambientes."}).addStyleClass("sapUiSmallMarginTop"),
          list,
          new Label({text:"Motivo do desligamento",labelFor:reason.getId()}).addStyleClass("sapUiSmallMarginTop"),reason,
          new Label({text:"Digite o e-mail do usuário para confirmar",labelFor:email.getId()}).addStyleClass("sapUiSmallMarginTop"),email
        ]}).addStyleClass("sapUiSmallMargin")
      ]});
      const submit = new Button({text:"Confirmar desligamento",type:"Reject",press:async function () {
        if (!reason.getValue().trim() || email.getValue().trim().toLowerCase() !== preview.corporateEmail.toLowerCase()) {
          MessageBox.warning("Informe o motivo e confirme o e-mail do usuário.");return;
        }
        submit.setEnabled(false);dialog.setBusy(true);
        try {
          const data = await api(controller,id,"/offboard",{reason:reason.getValue(),confirmationEmail:email.getValue(),expectedVersion:preview.version});
          dialog.close();
          if (controller._userId === id) await controller._onMatched({getParameter:function () {return {userId:id};}});
          MessageBox.success(data.message + " Vínculos revogados: " + data.revokedAccesses + ". Solicitações canceladas: " + data.cancelledRequests + ".");
        } catch (error) {MessageBox.error(error.message);}
        finally {if (!dialog.isDestroyed()) {dialog.setBusy(false);submit.setEnabled(true);}}
      }});
      dialog.setBeginButton(submit);
      dialog.setEndButton(new Button({text:"Cancelar",press:function () {if (!dialog.getBusy()) dialog.close();}}));
      dialog.attachAfterClose(function () {dialog.destroy();});controller.getView().addDependent(dialog);dialog.open();
    }
  };
});
