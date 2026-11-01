sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel",
  "sap/m/MessageBox", "sap/m/Dialog", "sap/m/TextArea", "sap/m/Button", "sap/m/VBox", "sap/m/Text"
], function (Controller, JSONModel, MessageBox, Dialog, TextArea, Button, VBox, Text) {
  "use strict";
  const API = "/api/v1/privacy/ropa";
  const blank = function () { return {
    name:"",businessProcess:"",purpose:"",agentRole:"CONTROLLER",departmentId:"",
    reviewerUserId:"",companyApplicationId:"",controllerName:"",necessityJustification:"",
    legalBasis:"",legalBasisJustification:"",sharingDescription:"",internationalTransfer:false,
    transferCountry:"",transferMechanism:"",includesMinors:false,minorsSafeguards:"",
    retentionRule:"",disposalMethod:"",nonDigitalJustification:""
  }; };
  const split = function (text) { return (text || "").split(";").map(s => s.trim()).filter(Boolean); };
  const dataCategories = function (text) { return split(text).map(s => ({
    name: s.toLowerCase().startsWith("s:") ? s.slice(2).trim() : s,
    sensitive: s.toLowerCase().startsWith("s:")
  })); };
  const asText = function (categories) { return (categories || []).map(c => (c.sensitive ? "S: " : "") + c.name).join("; "); };
  return Controller.extend("brgaap.sga.controller.Ropa", {
    onInit: function () {
      this.getView().setModel(new JSONModel({busy:false,error:"",items:[],total:0,page:1,statusFilter:"",search:"",
        editing:false,isAdmin:false,canEdit:false,currentUserId:"",currentDepartmentId:"",departments:[],applications:[],
        detail:{status:"DRAFT"},draft:blank(),subjectCategoriesText:"",dataCategoriesText:"",securityMeasuresText:""}),"ropa");
      this.getOwnerComponent().getRouter().getRoute("ropa").attachPatternMatched(this._matched,this);
    },
    _model: function () { return this.getView().getModel("ropa"); },
    _request: async function (path, method, body, revision) {
      const token = await this.getOwnerComponent().getAccessToken();
      const headers = {Authorization:"Bearer "+token};
      if (body !== undefined) headers["Content-Type"] = "application/json";
      if (revision) headers["If-Match"] = '"'+revision+'"';
      const response = await fetch(API+path, {method:method||"GET",headers,cache:"no-store",
        body:body === undefined ? undefined : JSON.stringify(body)});
      const data = await response.json().catch(function () { return {}; });
      if (!response.ok) throw new Error([data.message || "Falha na operação.",(data.issues || []).join("; ")].filter(Boolean).join(" "));
      return data;
    },
    _matched: async function (e) {
      const m=this._model();
      const args = e && e.getParameter("arguments");
      const query = args && args["?query"];
      const code = query && typeof query.q === "string" ? query.q.slice(0, 120) : "";
      const createNew = !!(query && query.action === "new");
      m.setProperty("/search",code);
      m.setProperty("/page",1);
      m.setProperty("/editing",false);
      m.setProperty("/busy",true);m.setProperty("/error","");
      try {
        const l=await this._request("/lookups");
        m.setProperty("/isAdmin",l.isAdmin);m.setProperty("/currentUserId",l.currentUserId);
        m.setProperty("/currentDepartmentId",l.currentDepartmentId||"");
        m.setProperty("/departments",[{id:"",name:"Selecione"}].concat(l.departments||[]));
        m.setProperty("/applications",[{id:"",name:"Nenhuma / não digital"}].concat(l.applications||[]));
        await this._reload();
        if (createNew) this.onNew();
      } catch(e) {m.setProperty("/error",e.message);} finally {m.setProperty("/busy",false);}
    },
    _reload: async function () {
      const m=this._model();const p=new URLSearchParams({page:String(m.getProperty("/page"))});
      if(m.getProperty("/statusFilter"))p.set("status",m.getProperty("/statusFilter"));
      if(m.getProperty("/search"))p.set("q",m.getProperty("/search"));
      const d=await this._request("?"+p.toString());m.setProperty("/items",d.items||[]);m.setProperty("/total",d.total||0);
    },
    onRefresh: async function () {const m=this._model();m.setProperty("/busy",true);m.setProperty("/error","");try{await this._reload();}catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onSearch: function () {this._model().setProperty("/page",1);this.onRefresh();},
    onPrevious: function () {const m=this._model();m.setProperty("/page",Math.max(1,m.getProperty("/page")-1));this.onRefresh();},
    onNext: function () {const m=this._model();m.setProperty("/page",m.getProperty("/page")+1);this.onRefresh();},
    onNew: function () {
      const m=this._model();const input=blank();input.departmentId=m.getProperty("/currentDepartmentId");
      m.setProperty("/draft",input);m.setProperty("/detail",{status:"DRAFT"});m.setProperty("/editing",true);
      m.setProperty("/canEdit",true);m.setProperty("/subjectCategoriesText","");m.setProperty("/dataCategoriesText","");
      m.setProperty("/securityMeasuresText","");m.setProperty("/error","");
    },
    onOpen: async function (e) {
      const item=e.getSource().getBindingContext("ropa").getObject();const m=this._model();m.setProperty("/busy",true);
      try { const d=await this._request("/"+item.id);m.setProperty("/detail",d);
        m.setProperty("/draft",Object.assign(blank(),d,{departmentId:d.departmentId||"",companyApplicationId:d.companyApplicationId||"",reviewerUserId:d.reviewerUserId||""}));
        m.setProperty("/dataCategoriesText",asText(d.dataCategories));
        m.setProperty("/subjectCategoriesText",(d.subjectCategories||[]).join("; "));
        m.setProperty("/securityMeasuresText",(d.securityMeasures||[]).join("; "));
        m.setProperty("/canEdit",m.getProperty("/isAdmin") || d.ownerUserId===m.getProperty("/currentUserId"));
        m.setProperty("/editing",true);m.setProperty("/error","");
      } catch(err){m.setProperty("/error",err.message);} finally{m.setProperty("/busy",false);}
    },
    onClose: function(){this._model().setProperty("/editing",false);},
    _payload: function(){const m=this._model(),d=m.getProperty("/draft");return Object.assign({},d,{
      departmentId:d.departmentId||null,reviewerUserId:d.reviewerUserId||null,companyApplicationId:d.companyApplicationId||null,
      dataCategories:dataCategories(m.getProperty("/dataCategoriesText")),
      subjectCategories:split(m.getProperty("/subjectCategoriesText")),securityMeasures:split(m.getProperty("/securityMeasuresText"))
    });},
    _sync: async function(id){const m=this._model();const d=await this._request("/"+id);m.setProperty("/detail",d);
      m.setProperty("/draft",Object.assign(blank(),d,{departmentId:d.departmentId||"",companyApplicationId:d.companyApplicationId||"",reviewerUserId:d.reviewerUserId||""}));
      await this._reload();},
    onSave: async function(){const m=this._model(),d=m.getProperty("/detail");m.setProperty("/busy",true);
      try{const saved=await this._request(d.id?"/"+d.id:"",d.id?"PUT":"POST",this._payload(),d.revision);
        await this._sync(saved.id);MessageBox.success("Rascunho salvo e auditado.");m.setProperty("/error","");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    onSubmit: async function(){await this._act("/submit","POST");},
    _act:async function(path,method,body){const m=this._model(),d=m.getProperty("/detail");if(!d.id){MessageBox.warning("Salve o rascunho antes de continuar.");return;}
      m.setProperty("/busy",true);try{await this._request("/"+d.id+path,method||"POST",body,d.revision);
        await this._sync(d.id);MessageBox.success("Etapa registrada na trilha de auditoria.");m.setProperty("/error","");
      }catch(e){m.setProperty("/error",e.message);}finally{m.setProperty("/busy",false);}},
    _reason: function(title,callback){const text=new TextArea({width:"100%",rows:4,maxLength:1000,placeholder:"Justifique sua decisão (mínimo de 5 caracteres)"});
      const dlg=new Dialog({title,content:[new VBox({items:[new Text({text:"A justificativa será registrada na auditoria."}),text]})],
        beginButton:new Button({text:"Confirmar",type:"Emphasized",press:function(){const value=text.getValue().trim();if(value.length<5){MessageBox.warning("Informe uma justificativa de pelo menos 5 caracteres.");return;}dlg.close();callback(value);}}),
        endButton:new Button({text:"Cancelar",press:function(){dlg.close();}}),afterClose:function(){dlg.destroy();}});dlg.open();},
    onApprove:function(){this._reason("Aprovar operação",function(reason){this._act("/review","POST",{decision:"APPROVED",reason});}.bind(this));},
    onReturn:function(){this._reason("Devolver para correção",function(reason){this._act("/review","POST",{decision:"RETURNED",reason});}.bind(this));},
    onRetire:function(){this._reason("Desativar operação",function(reason){this._act("/retire","POST",{reason});}.bind(this));},
    onHistory:async function(){const id=this._model().getProperty("/detail/id");if(!id)return;
      try{const d=await this._request("/"+id+"/history");const msg=(d.items||[]).map(x=>x.action+" · v"+x.approvedVersion+" · "+new Date(x.createdAt).toLocaleString("pt-BR")+" · "+x.actor+" · hash "+x.snapshotSha256).join("\n")||"Nenhuma decisão registrada.";
        MessageBox.information(msg,{title:"Histórico imutável de decisões"});}catch(e){MessageBox.error(e.message);}},
    onExport:async function(){try{const token=await this.getOwnerComponent().getAccessToken();const r=await fetch(API+"/export.csv",{headers:{Authorization:"Bearer "+token},cache:"no-store"});if(!r.ok)throw new Error("Não foi possível exportar.");
      const url=URL.createObjectURL(await r.blob());const a=document.createElement("a");a.href=url;a.download="sga-ropa-aprovados.csv";document.body.appendChild(a);a.click();a.remove();setTimeout(function(){URL.revokeObjectURL(url);},2000);
    }catch(e){MessageBox.error(e.message);}}
  });
});
