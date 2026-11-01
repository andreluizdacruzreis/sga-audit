sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox",
  "sap/m/Dialog", "sap/m/Button", "sap/m/TextArea", "sap/m/VBox", "sap/m/Text", "sap/m/URLHelper"
], function (Controller, JSONModel, MessageBox, Dialog, Button, TextArea, VBox, Text, URLHelper) {
  "use strict";
  const API = "/api/v1/privacy/actions";
  function blank(ropaId, me) {
    return {ropaActivityId:ropaId || "", title:"", description:"", priority:"MEDIUM",
      responsibleUserId:me || "", validatorUserId:"", dueDate:""};
  }
  function isoDate(date) { return date ? new Date(date).toISOString().slice(0,10) : ""; }
  function brDate(date) { return date ? new Date(date).toLocaleDateString("pt-BR") : "—"; }
  const STATUS = {OPEN:"Aberto",IN_PROGRESS:"Em execução",PENDING_VALIDATION:"Em validação",COMPLETED:"Concluído"};
  const PRIORITY = {LOW:"Baixa",MEDIUM:"Média",HIGH:"Alta",CRITICAL:"Crítica"};
  const DEADLINE = {
    COMPLETED:{label:"Concluído",state:"Success"},
    OVERDUE:{label:"Vencido",state:"Error"},
    NEXT_7:{label:"Até 7 dias",state:"Warning"},
    NEXT_30:{label:"Até 30 dias",state:"Information"},
    ON_TIME:{label:"No prazo",state:"None"}
  };
  function displayPlan(row) {
    const deadline=DEADLINE[row.dueState] || DEADLINE.ON_TIME;
    return Object.assign({},row,{
      dueText:brDate(row.dueAt),
      dueLabel:deadline.label,
      dueValueState:deadline.state,
      statusLabel:STATUS[row.status] || row.status,
      statusValueState:row.status==="COMPLETED"?"Success":row.status==="PENDING_VALIDATION"?"Information":"None",
      priorityLabel:PRIORITY[row.priority] || row.priority,
      priorityValueState:row.priority==="CRITICAL"?"Error":row.priority==="HIGH"?"Warning":"None"
    });
  }
  return Controller.extend("brgaap.sga.controller.LgpdActions", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy:false,error:"",items:[],loaded:false,editing:false,
        summary:{},users:[],ropa:[],isAdmin:false,currentUserId:"",search:"",statusFilter:"",priorityFilter:"",dueFilter:"",page:1,total:0,
        form:blank(),detail:{},evidenceLabel:"",evidenceUrl:"",resolution:""}),"lgpdActions");
      this._route = this.getOwnerComponent().getRouter().getRoute("lgpdActions");
      this._route.attachPatternMatched(this._matched, this);
    },
    onExit: function () { this._route.detachPatternMatched(this._matched, this); },
    _m: function () { return this.getView().getModel("lgpdActions"); },
    _request: async function (path, method, data, revision) {
      const token = await this.getOwnerComponent().getAccessToken();
      const headers = {Authorization:"Bearer " + token};
      if (data !== undefined) headers["Content-Type"] = "application/json";
      if (revision) headers["If-Match"] = '"' + revision + '"';
      const response = await fetch(API + path, {
        method:method || "GET", headers, cache:"no-store",
        body:data === undefined ? undefined : JSON.stringify(data)
      });
      const body = await response.json().catch(function () { return {}; });
      if (!response.ok) throw new Error(body.message || ("Falha HTTP " + response.status));
      return body;
    },
    _matched: async function (evt) {
      const m=this._m(); m.setProperty("/editing",false); m.setProperty("/error",""); m.setProperty("/busy",true);
      try {
        const info=await this._request("/lookups");
        m.setProperty("/users",[{id:"",fullName:"Selecione"}].concat(info.users || []));
        m.setProperty("/ropa",[{id:"",code:"",name:"Selecione uma operação ROPA",display:"Selecione uma operação ROPA"}].concat(
          (info.ropa || []).map(function(x) { return Object.assign({},x,{display:x.code + " — " + x.name}); })));
        m.setProperty("/currentUserId",info.currentUserId);m.setProperty("/isAdmin",info.isAdmin);
        await this._reload();
        const args=evt.getParameter("arguments") || {};
        const query=args["?query"] || {};
        if (query.ropaId && (info.ropa || []).some(function(x) {return x.id === query.ropaId;})) this.onNew(query.ropaId);
      } catch (e) {m.setProperty("/error",e.message);} finally {m.setProperty("/busy",false);}
    },
    _reload: async function () {
      const m=this._m();const qs=new URLSearchParams({page:String(m.getProperty("/page")||1)});
      if(m.getProperty("/statusFilter"))qs.set("status",m.getProperty("/statusFilter"));
      if(m.getProperty("/priorityFilter"))qs.set("priority",m.getProperty("/priorityFilter"));
      if(m.getProperty("/dueFilter"))qs.set("due",m.getProperty("/dueFilter"));
      if(m.getProperty("/search"))qs.set("q",m.getProperty("/search"));
      const result=await Promise.all([this._request("?"+qs.toString()),this._request("/summary")]);
      m.setProperty("/items",(result[0].items||[]).map(displayPlan));
      m.setProperty("/total",result[0].total||0);m.setProperty("/summary",result[1]||{});m.setProperty("/loaded",true);
    },
    onRefresh: async function() {const m=this._m();m.setProperty("/busy",true);m.setProperty("/error","");
      try{await this._reload();}catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onSearch: function(){this._m().setProperty("/page",1);this.onRefresh();},
    onQuickOverdue: function(){this._m().setProperty("/dueFilter","OVERDUE");this.onSearch();},
    onQuick7Days: function(){this._m().setProperty("/dueFilter","NEXT_7");this.onSearch();},
    onClearFilters: function(){const m=this._m();m.setProperty("/search","");m.setProperty("/statusFilter","");
      m.setProperty("/priorityFilter","");m.setProperty("/dueFilter","");this.onSearch();},
    onPrevious: function(){const m=this._m();m.setProperty("/page",Math.max(1,m.getProperty("/page")-1));this.onRefresh();},
    onNext: function(){const m=this._m();m.setProperty("/page",m.getProperty("/page")+1);this.onRefresh();},
    onNew: function(ropaId){const m=this._m();m.setProperty("/form",blank(typeof ropaId==="string"?ropaId:"",m.getProperty("/currentUserId")));
      m.setProperty("/detail",{status:"OPEN"});m.setProperty("/resolution","");m.setProperty("/editing",true);m.setProperty("/error","");},
    _load: async function(id) {
      const m=this._m();const d=await this._request("/"+id);m.setProperty("/detail",d);
      m.setProperty("/form",Object.assign({},d,{dueDate:isoDate(d.dueAt),validatorUserId:d.validatorUserId||""}));
      m.setProperty("/resolution",d.resolution||"");m.setProperty("/editing",true);m.setProperty("/error","");
      return d;
    },
    onOpen: async function(evt){const ctx=evt.getSource().getBindingContext("lgpdActions");if(!ctx)return;
      const m=this._m();m.setProperty("/busy",true);try{await this._load(ctx.getObject().id);}catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onClose: function(){this._m().setProperty("/editing",false);},
    _payload: function(){const d=this._m().getProperty("/form");return {
      ropaActivityId:d.ropaActivityId,title:d.title,description:d.description,priority:d.priority,
      responsibleUserId:d.responsibleUserId,validatorUserId:d.validatorUserId||null,
      dueAt:d.dueDate?new Date(d.dueDate+"T23:59:00Z").toISOString():null
    };},
    onSave: async function(){const m=this._m(),d=m.getProperty("/detail");m.setProperty("/busy",true);
      try {const result=await this._request(d.id?"/"+d.id:"",d.id?"PUT":"POST",this._payload(),d.revision);
        await this._load(result.id);await this._reload();MessageBox.success("Plano de ação salvo e auditado.");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    _act: async function(path,body){const m=this._m(),d=m.getProperty("/detail");if(!d.id)return;
      m.setProperty("/busy",true);
      try{await this._request("/"+d.id+path,"POST",body,d.revision);
        await this._load(d.id);await this._reload();MessageBox.success("Operação registrada na auditoria.");return true;
      }catch(e){m.setProperty("/error",e.message);return false;}finally{m.setProperty("/busy",false);}},
    onStart: function(){this._act("/start");},
    onAddEvidence: async function(){const m=this._m();const label=m.getProperty("/evidenceLabel"),url=m.getProperty("/evidenceUrl");
      const ok=await this._act("/evidence",{label:label,url:url});
      if(ok){m.setProperty("/evidenceLabel","");m.setProperty("/evidenceUrl","");}},
    onSubmit: function(){this._act("/submit",{resolution:this._m().getProperty("/resolution")});},
    _reason: function(title,callback){const area=new TextArea({width:"100%",rows:4,maxLength:1000,placeholder:"Justificativa de pelo menos 10 caracteres"});
      const dialog=new Dialog({title:title,content:[new VBox({items:[new Text({text:"A decisão será registrada em auditoria."}),area]})],
        beginButton:new Button({text:"Confirmar",type:"Emphasized",press:function(){const t=area.getValue().trim();
          if(t.length<10){MessageBox.warning("Informe pelo menos 10 caracteres.");return;}dialog.close();callback(t);}}),
        endButton:new Button({text:"Cancelar",press:function(){dialog.close();}}),afterClose:function(){dialog.destroy();}});
      dialog.open();},
    onApprove: function(){this._reason("Validar e encerrar plano",function(reason){this._act("/review",{decision:"APPROVED",reason});}.bind(this));},
    onReturn: function(){this._reason("Devolver plano",function(reason){this._act("/review",{decision:"RETURNED",reason});}.bind(this));},
    onHistory: async function(){const m=this._m(),d=m.getProperty("/detail");if(!d.id)return;
      try{const r=await this._request("/"+d.id+"/history");const lines=(r.items||[]).map(function(x){
        return brDate(x.createdAt)+" · "+x.action+" · "+x.actor+" · "+x.note+" · SHA-256 "+x.stateSha256;});
        MessageBox.information(lines.join("\n")||"Sem registros.",{title:"Trilha de ações"});
      }catch(e){MessageBox.error(e.message);}},
    onOpenEvidence: function(event){const ctx=event.getSource().getBindingContext("lgpdActions");
      const item=ctx && ctx.getObject();
      if(item && /^https:\/\//i.test(item.url)) URLHelper.redirect(item.url,true);},
    onInventory: function(){this.getOwnerComponent().getRouter().navTo("ropa");},
    onDashboard: function(){this.getOwnerComponent().getRouter().navTo("ropaDashboard");}
  });
});
