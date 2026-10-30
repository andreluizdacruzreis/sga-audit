sap.ui.define(["sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox"], function (Controller, JSONModel, MessageBox) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.PendingAlerts", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy:false,allItems:[],items:[],kind:"all",overdueText:"",dueSoonText:"",revocationText:"",updatedText:"",countText:""}),"alerts");
      this.getView().getModel("alerts").setSizeLimit(10000);
      this.getOwnerComponent().getRouter().getRoute("pendingAlerts").attachPatternMatched(this.onRefresh,this);
    },
    onRefresh: async function () {
      const m=this.getView().getModel("alerts");m.setProperty("/busy",true);
      try {
        const token=await this.getOwnerComponent().getAccessToken();
        const response=await fetch("/api/v1/access-review-campaigns/pending-alerts",{headers:{Authorization:"Bearer "+token},cache:"no-store"});
        const data=await response.json().catch(function(){return {};});
        if(!response.ok)throw new Error(data.message||"Não foi possível carregar as pendências.");
        data.items.forEach(function(x){x.dueDateText=x.dueDate.split("-").reverse().join("/");x.pendingText=x.kind==="revocations"?x.pendingCount+" revogações pendentes":x.pendingCount+" decisões pendentes";});
        m.setProperty("/allItems",data.items);
        m.setProperty("/overdueText","Campanhas vencidas: "+data.summary.overdueCampaigns);
        m.setProperty("/dueSoonText","Vencem em até 7 dias: "+data.summary.dueSoonCampaigns);
        m.setProperty("/revocationText","Revogações pendentes: "+data.summary.pendingRevocations);
        const date=new Intl.DateTimeFormat("pt-BR",{timeZone:"America/Sao_Paulo",day:"2-digit",month:"2-digit",year:"numeric",hour:"2-digit",minute:"2-digit",second:"2-digit",hourCycle:"h23"}).format(new Date(data.generatedAt));
        m.setProperty("/updatedText","Atualizado em "+date+" (Brasília)");this._filter();
      }catch(error){m.setProperty("/allItems",[]);m.setProperty("/items",[]);m.setProperty("/overdueText","");m.setProperty("/dueSoonText","");m.setProperty("/revocationText","");m.setProperty("/updatedText","");m.setProperty("/countText","");MessageBox.error(error.message);}
      finally{m.setProperty("/busy",false);}
    },
    _filter:function(){const m=this.getView().getModel("alerts"),kind=m.getProperty("/kind"),all=m.getProperty("/allItems");const items=all.filter(function(x){return kind==="all"||x.kind===kind;});m.setProperty("/items",items);m.setProperty("/countText",items.length+" de "+all.length+" alertas");},
    onFilter:function(event){this.getView().getModel("alerts").setProperty("/kind",event.getParameter("selectedItem").getKey());this._filter();},
    onOpenCampaign:function(event){const id=event.getSource().getBindingContext("alerts").getProperty("campaignId");this.getOwnerComponent().getRouter().navTo("accessReviewDetail",{campaignId:id});}
  });
});
