sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox",
  "sap/m/Dialog", "sap/m/Button", "sap/m/TextArea", "sap/m/VBox", "sap/m/Text"
], function (Controller, JSONModel, MessageBox, Dialog, Button, TextArea, VBox, Text) {
  "use strict";
  const API = "/api/v1/privacy/risks";
  const LEVEL = {LOW:"Baixo", MODERATE:"Moderado", HIGH:"Alto", CRITICAL:"Crítico"};
  function blank(ropaId) {
    return {ropaActivityId:ropaId||"", title:"", threat:"", potentialHarm:"", existingControls:"",
      mitigation:"", likelihood:3, impact:3, residualLikelihood:2, residualImpact:2,
      reviewerUserId:"", actionPlanId:"", ripdEvaluationRequired:false, ripdJustification:""};
  }
  function decorate(x) {
    const level=x.inherentLevel||"MODERATE", residual=x.residualLevel||"MODERATE";
    return Object.assign({},x,{inherentText:(x.inherentScore||0)+" · "+(LEVEL[level]||level),
      residualText:(x.residualScore||0)+" · "+(LEVEL[residual]||residual),
      inherentState:level==="CRITICAL"?"Error":level==="HIGH"?"Warning":"Information",
      residualState:residual==="CRITICAL"?"Error":residual==="HIGH"?"Warning":"Information"});
  }
  return Controller.extend("brgaap.sga.controller.PrivacyRisks", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy:false,error:"",items:[],total:0,page:1,loaded:false,
        summary:{},ropa:[],users:[],actions:[],currentUserId:"",isAdmin:false,
        statusFilter:"",ropaFilter:"",reportRopaId:"",editing:false,detail:{},form:blank()}),"privacyRisks");
      this._route=this.getOwnerComponent().getRouter().getRoute("privacyRisks");
      this._route.attachPatternMatched(this._matched,this);
    },
    onExit:function(){this._route.detachPatternMatched(this._matched,this);},
    _m:function(){return this.getView().getModel("privacyRisks");},
    _request:async function(path,method,data,revision) {
      const token=await this.getOwnerComponent().getAccessToken();
      const headers={Authorization:"Bearer "+token};
      if(data!==undefined) headers["Content-Type"]="application/json";
      if(revision) headers["If-Match"]='"'+revision+'"';
      const result=await fetch(API+path,{method:method||"GET",headers,cache:"no-store",
        body:data===undefined?undefined:JSON.stringify(data)});
      const body=await result.json().catch(function(){return {};});
      if(!result.ok) throw new Error(body.message||("Falha HTTP "+result.status));
      return body;
    },
    _matched:async function(evt){const m=this._m();m.setProperty("/busy",true);m.setProperty("/error","");
      try {
        const info=await this._request("/lookups");
        m.setProperty("/ropa",[{id:"",code:"",name:"Selecione",display:"Selecione"}].concat(
          (info.ropa||[]).map(function(x){return Object.assign({},x,{display:x.code+" — "+x.name});})));
        m.setProperty("/users",[{id:"",fullName:"Selecione"}].concat(info.users||[]));
        m.setProperty("/actions",[{id:"",title:"Sem vínculo",display:"Sem vínculo"}].concat(
          (info.actions||[]).map(function(x){return Object.assign({},x,{display:x.title});})));
        m.setProperty("/currentUserId",info.currentUserId);m.setProperty("/isAdmin",info.isAdmin);
        await this._reload();
        const q=(evt.getParameter("arguments")||{})["?query"]||{};
        if(q.ropaId && (info.ropa||[]).some(function(x){return x.id===q.ropaId;})) this.onNew(q.ropaId);
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}
    },
    _reload:async function(){const m=this._m();
      const qs=new URLSearchParams({page:String(m.getProperty("/page")||1)});
      if(m.getProperty("/statusFilter")) qs.set("status",m.getProperty("/statusFilter"));
      if(m.getProperty("/ropaFilter")) qs.set("ropaActivityId",m.getProperty("/ropaFilter"));
      const results=await Promise.all([this._request("?"+qs.toString()),this._request("/summary")]);
      m.setProperty("/items",(results[0].items||[]).map(decorate));m.setProperty("/total",results[0].total||0);
      m.setProperty("/summary",results[1]||{});m.setProperty("/loaded",true);
    },
    onRefresh:async function(){const m=this._m();m.setProperty("/busy",true);m.setProperty("/error","");
      try{await this._reload();}catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onFilter:function(){this._m().setProperty("/page",1);this.onRefresh();},
    onPrevious:function(){const m=this._m();m.setProperty("/page",Math.max(1,m.getProperty("/page")-1));this.onRefresh();},
    onNext:function(){const m=this._m();m.setProperty("/page",m.getProperty("/page")+1);this.onRefresh();},
    onNew:function(ropaId){const m=this._m();m.setProperty("/form",blank(typeof ropaId==="string"?ropaId:""));
      m.setProperty("/detail",{status:"DRAFT"});m.setProperty("/editing",true);m.setProperty("/error","");},
    onClose:function(){this._m().setProperty("/editing",false);},
    _load:async function(id){const m=this._m(),r=await this._request("/"+id);
      m.setProperty("/detail",decorate(r));m.setProperty("/form",Object.assign({},r,{
        reviewerUserId:r.reviewerUserId||"",actionPlanId:r.actionPlanId||""}));
      m.setProperty("/editing",true);return r;},
    onOpen:async function(evt){const ctx=evt.getSource().getBindingContext("privacyRisks");if(!ctx)return;
      const m=this._m();m.setProperty("/busy",true);try{await this._load(ctx.getObject().id);}catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    _payload:function(){const r=this._m().getProperty("/form");return {
      ropaActivityId:r.ropaActivityId,title:r.title,threat:r.threat,potentialHarm:r.potentialHarm,
      existingControls:r.existingControls,mitigation:r.mitigation,
      likelihood:Number(r.likelihood),impact:Number(r.impact),
      residualLikelihood:Number(r.residualLikelihood),residualImpact:Number(r.residualImpact),
      reviewerUserId:r.reviewerUserId||null,actionPlanId:r.actionPlanId||null,
      ripdEvaluationRequired:!!r.ripdEvaluationRequired,ripdJustification:r.ripdJustification
    };},
    onSave:async function(){const m=this._m(),d=m.getProperty("/detail");m.setProperty("/busy",true);m.setProperty("/error","");
      try{const result=await this._request(d.id?"/"+d.id:"",d.id?"PUT":"POST",this._payload(),d.revision);
        await this._load(result.id);await this._reload();MessageBox.success("Avaliação salva como rascunho.");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    _act:async function(path,data){const m=this._m(),d=m.getProperty("/detail");if(!d.id)return;
      m.setProperty("/busy",true);m.setProperty("/error","");
      try{await this._request("/"+d.id+path,"POST",data,d.revision);
        await this._load(d.id);await this._reload();MessageBox.success("Decisão registrada com auditoria.");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onSubmit:function(){this._act("/submit");},
    _reason:function(title,callback){const area=new TextArea({width:"100%",rows:4,maxLength:1000,
      placeholder:"Justificativa de pelo menos 10 caracteres"});
      const dlg=new Dialog({title,content:[new VBox({items:[new Text({text:"Decisão registrada na trilha de auditoria."}),area]})],
        beginButton:new Button({text:"Confirmar",type:"Emphasized",press:function(){const value=area.getValue().trim();
          if(value.length<10){MessageBox.warning("Informe pelo menos 10 caracteres.");return;}
          dlg.close();callback(value);}}),endButton:new Button({text:"Cancelar",press:function(){dlg.close();}}),
        afterClose:function(){dlg.destroy();}});dlg.open();},
    onApprove:function(){this._reason("Aprovar avaliação de risco",function(reason){this._act("/review",{decision:"APPROVED",reason});}.bind(this));},
    onReturn:function(){this._reason("Devolver para ajustes",function(reason){this._act("/review",{decision:"RETURNED",reason});}.bind(this));},
    onHistory:async function(){const d=this._m().getProperty("/detail");if(!d.id)return;
      try{const data=await this._request("/"+d.id+"/history");const lines=(data.items||[]).map(function(e){
        return new Date(e.createdAt).toLocaleString("pt-BR")+" · "+e.action+" · "+e.actor+" · "+e.note;});
        MessageBox.information(lines.join("\n")||"Sem eventos.",{title:"Histórico auditável"});
      }catch(e){MessageBox.error(e.message);}},
    onGenerateRipd:async function(){const m=this._m(),id=m.getProperty("/reportRopaId")||m.getProperty("/form/ropaActivityId");
      if(!id){MessageBox.warning("Selecione uma operação ROPA para gerar a minuta.");return;}
      m.setProperty("/busy",true);
      try{const token=await this.getOwnerComponent().getAccessToken();
        const response=await fetch(API+"/ropa/"+encodeURIComponent(id)+"/ripd.pdf",{
          headers:{Authorization:"Bearer "+token},cache:"no-store"});
        if(!response.ok){const error=await response.json().catch(function(){return {};});throw new Error(error.message||("Falha HTTP "+response.status));}
        const blob=await response.blob(),url=URL.createObjectURL(blob),anchor=document.createElement("a");
        anchor.href=url;anchor.download="RIPD-minuta-"+id+".pdf";document.body.appendChild(anchor);anchor.click();anchor.remove();
        setTimeout(function(){URL.revokeObjectURL(url);},1500);
        MessageBox.information("Minuta RIPD emitida sob demanda. É necessária análise e aprovação formal antes de utilizá-la como relatório final.");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onInventory:function(){this.getOwnerComponent().getRouter().navTo("ropa");},
    onActions:function(){this.getOwnerComponent().getRouter().navTo("lgpdActions");},
    onDashboard:function(){this.getOwnerComponent().getRouter().navTo("ropaDashboard");}
  });
});
