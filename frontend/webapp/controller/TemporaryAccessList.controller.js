sap.ui.define(["sap/ui/core/mvc/Controller","sap/ui/model/json/JSONModel","sap/m/MessageBox","sap/m/Dialog","sap/m/VBox","sap/m/Text","sap/m/Label","sap/m/DatePicker","sap/m/TextArea","sap/m/Button"],function(Controller,JSONModel,MessageBox,Dialog,VBox,Text,Label,DatePicker,TextArea,Button){
  "use strict";
  return Controller.extend("brgaap.sga.controller.TemporaryAccessList",{
    onInit:function(){this.getView().setModel(new JSONModel({busy:false,allItems:[],items:[],status:"all",search:"",countText:""}),"temporary");this.getView().getModel("temporary").setSizeLimit(10000);this.getOwnerComponent().getRouter().getRoute("temporaryAccesses").attachPatternMatched(this.onRefresh,this);},
    _api:async function(path,body){const token=await this.getOwnerComponent().getAccessToken();const response=await fetch("/api/v1/temporary-accesses"+path,{method:body===undefined?"GET":"POST",cache:"no-store",headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},body:body===undefined?undefined:JSON.stringify(body)});const data=await response.json().catch(function(){return {};});if(!response.ok)throw new Error(data.message||"Não foi possível concluir a operação.");return data;},
    _load:async function(){const data=await this._api("/"),m=this.getView().getModel("temporary");data.items.forEach(function(x){x.startText=x.startDate.split("-").reverse().join("/");x.endText=x.endDate.split("-").reverse().join("/");x.scopeText=x.environment+" — "+x.scope;x.state=x.status==="Expirado"?"Error":x.status==="Expira em breve"?"Warning":x.status==="Revogado"?"None":"Success";x.renewalText=x.pendingRenewalId?"Renovação em andamento":"";});m.setProperty("/allItems",data.items);this._filter();},
    _run:async function(fn){const m=this.getView().getModel("temporary");m.setProperty("/busy",true);try{await fn.call(this);}catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}},
    onRefresh:function(){return this._run(this._load);},
    _normalize:function(value){return String(value||"").normalize("NFD").replace(/[\u0300-\u036f]/g,"").toLowerCase();},
    _filter:function(){const m=this.getView().getModel("temporary"),status=m.getProperty("/status"),term=this._normalize(m.getProperty("/search")).trim(),all=m.getProperty("/allItems");const items=all.filter(function(x){return(status==="all"||x.status===status)&&(!term||this._normalize(x.userName+" "+x.assetName+" "+x.profileName).includes(term));}.bind(this));m.setProperty("/items",items);m.setProperty("/countText",items.length+" de "+all.length+" vínculos temporários");},
    onSearch:function(event){this.getView().getModel("temporary").setProperty("/search",event.getParameter("newValue")??event.getParameter("query")??"");this._filter();},
    onFilter:function(event){this.getView().getModel("temporary").setProperty("/status",event.getParameter("selectedItem").getKey());this._filter();},
    onRequests:function(){this.getOwnerComponent().getRouter().navTo("accessRequests");},
    onRenew:function(event){this._dialog(event,true);},
    onClose:function(event){this._dialog(event,false);},
    _dialog:function(event,renew){
      const item=event.getSource().getBindingContext("temporary").getObject();if(renew?!item.canRenew:!item.canClose)return;
      const reason=new TextArea({width:"100%",rows:3,maxLength:1000}),date=new DatePicker({valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy",width:"100%"});
      const box=new VBox({items:[new Text({text:item.userName+" — "+item.assetName+" / "+item.profileName}),new Text({text:"Término atual: "+item.endText})]}).addStyleClass("sapUiSmallMargin");
      if(renew){box.addItem(new Text({text:"A nova data só será aplicada após aprovação e provisionamento da solicitação."}));box.addItem(new Label({text:"Novo término",labelFor:date.getId()}));box.addItem(date);}else{box.addItem(new Text({text:"O vínculo será revogado no SGA e renovações em aberto serão canceladas. A remoção em sistemas externos deve ser executada também nesses ambientes."}));}
      box.addItem(new Label({text:renew?"Justificativa":"Motivo do encerramento",labelFor:reason.getId()}));box.addItem(reason);
      const dialog=new Dialog({title:renew?"Solicitar renovação":"Encerrar vínculo temporário",contentWidth:"36rem",content:[box]});
      const submit=new Button({text:renew?"Solicitar renovação":"Confirmar encerramento",type:renew?"Emphasized":"Reject",press:async function(){
        if(!reason.getValue().trim()){MessageBox.warning("Informe a justificativa ou motivo.");return;}
        if(renew&&(!date.getDateValue()||date.getValue()<=item.endDate)){MessageBox.warning("Informe uma data posterior ao término atual.");return;}
        submit.setEnabled(false);dialog.setBusy(true);
        try{const result=await this._api("/"+item.id+(renew?"/renewal":"/close"),renew?{newEndDate:date.getValue(),justification:reason.getValue()}:{reason:reason.getValue()});dialog.close();await this.onRefresh();MessageBox.success(result.message);}
        catch(e){MessageBox.error(e.message);}finally{if(!dialog.isDestroyed()){dialog.setBusy(false);submit.setEnabled(true);}}
      }.bind(this)});
      dialog.setBeginButton(submit);dialog.setEndButton(new Button({text:"Cancelar",press:function(){if(!dialog.getBusy())dialog.close();}}));dialog.attachAfterClose(function(){dialog.destroy();});this.getView().addDependent(dialog);dialog.open();
    }
  });
});
