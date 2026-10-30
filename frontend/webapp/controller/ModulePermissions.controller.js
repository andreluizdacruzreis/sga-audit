sap.ui.define(["sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox", "sap/ui/core/Item"], function (Controller, JSONModel, MessageBox, Item) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.ModulePermissions", {
    onInit: function () {
      const m = new JSONModel({users:[],userId:"",modules:[],reason:"",revision:"00000000-0000-0000-0000-000000000000",busy:false,loaded:false,isAdmin:false});
      m.setSizeLimit(100000);this.getView().setModel(m,"modules");
      ["modulePermissions","userModulePermissions"].forEach(function(name){this.getOwnerComponent().getRouter().getRoute(name).attachPatternMatched(this._matched,this);}.bind(this));
    },
    _api: async function (path,body) {
      const token=await this.getOwnerComponent().getAccessToken();
      const r=await fetch("/api/v1/module-permissions"+path,{method:body?"PUT":"GET",cache:"no-store",headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},body:body?JSON.stringify(body):undefined});
      const data=await r.json().catch(function(){return {};});if(!r.ok)throw new Error(data.message||"Não foi possível consultar os módulos.");return data;
    },
    _matched: async function (event) {
      const m=this.getView().getModel("modules");m.setProperty("/busy",true);m.setProperty("/loaded",false);
      try {
        const users=await this._api("/users");
        if (!Array.isArray(users)) throw new Error("A API não retornou uma lista de contas válida.");
        m.setProperty("/users",users);
        const selector=this.byId("moduleUser");
        selector.destroyItems();
        users.forEach(function(user){
          selector.addItem(new Item({key:user.id,text:user.fullName+" — "+user.corporateEmail}));
        });
        m.setProperty("/userId",event.getParameter("arguments").userId||"");
        await this._load();
      }catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}
    },
    _load: async function () {
      const m=this.getView().getModel("modules"),id=m.getProperty("/userId");m.setProperty("/loaded",false);m.setProperty("/modules",[]);m.setProperty("/reason","");
      if(!id)return;
      const data=await this._api("/"+id);if(id!==m.getProperty("/userId"))return;
      m.setProperty("/modules",data.modules);m.setProperty("/revision",data.revision);m.setProperty("/isAdmin",data.isAdmin);m.setProperty("/loaded",true);
    },
    onSelect:async function(event){const m=this.getView().getModel("modules");const selected=event.getParameter("selectedItem");m.setProperty("/userId",selected?selected.getKey():"");m.setProperty("/busy",true);try{await this._load();}catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}},
    onSave:async function(){
      const m=this.getView().getModel("modules");if(!m.getProperty("/loaded")||m.getProperty("/isAdmin")||m.getProperty("/busy"))return;
      if(!m.getProperty("/reason").trim()){MessageBox.warning("Informe a justificativa.");return;}
      m.setProperty("/busy",true);
      try{const data=await this._api("/"+m.getProperty("/userId"),{modules:m.getProperty("/modules"),revision:m.getProperty("/revision"),reason:m.getProperty("/reason")});await this._load();MessageBox.success(data.message);}
      catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}
    }
  });
});
