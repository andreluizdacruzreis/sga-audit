sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox",
  "sap/m/Dialog", "sap/m/VBox", "sap/m/Label", "sap/m/Input", "sap/m/TextArea", "sap/m/Text",
  "sap/m/Button", "sap/m/Select", "sap/ui/core/Item", "sap/m/DatePicker", "brgaap/sga/util/NotebookDocuments","brgaap/sga/model/EquipmentRecovery","brgaap/sga/model/AssetMaintenance","brgaap/sga/model/AssetInventory"
], function (Controller, JSONModel, MessageBox, Dialog, VBox, Label, Input, TextArea, Text, Button, Select, Item, DatePicker, NotebookDocuments, EquipmentRecovery, AssetMaintenance, AssetInventory) {
  "use strict";
  const kinds = {Notebook:"Notebook",Desktop:"Desktop",Phone:"Celular / telefone",Monitor:"Monitor",Tablet:"Tablet",Peripheral:"Periférico",Other:"Outro equipamento"};
  const criticalities = {Unclassified:"Não avaliada",Low:"Baixa",Medium:"Média",High:"Alta",Critical:"Crítica"};
  const classifications = {Unclassified:"Não classificada",Public:"Pública",Internal:"Interna",Confidential:"Confidencial",Restricted:"Restrita"};
  const statuses = { Available: "Disponível", Maintenance: "Em manutenção", Retired: "Baixado", Lost: "Extraviado" };
  return Controller.extend("brgaap.sga.controller.NotebookList", {
    onInit: function () {
      const model = new JSONModel({ busy: false, items: [], allItems: [], history: [], users: [], userId: "", search: "", status: "all", type: "all", department: "all", governance: "all", departments: [], owners: [], tab: "inventory", canManage: false, canEdit: false, readAll: false });
      model.setSizeLimit(100000); this.getView().setModel(model, "notebooks");
      this.getOwnerComponent().getRouter().getRoute("notebooks").attachPatternMatched(this._matched, this);
      this.getOwnerComponent().getRouter().getRoute("userNotebooks").attachPatternMatched(this._matched, this);
    },
    _api: async function (path, body, method) {
      const token = await this.getOwnerComponent().getAccessToken();
      const r = await fetch("/api/v1/" + path, { method: method || (body ? "POST" : "GET"), cache: "no-store",
        headers: { Authorization: "Bearer " + token, "Content-Type": "application/json" }, body: body ? JSON.stringify(body) : undefined });
      const data = await r.json().catch(function () { return {}; });
      if (!r.ok) throw new Error(data.message || "Não foi possível concluir a operação (" + r.status + ").");
      return data;
    },
    _matched: async function (e) {
      const m = this.getView().getModel("notebooks"), id = e.getParameter("arguments").userId || "";
      m.setProperty("/userId", id); m.setProperty("/tab", id ? "history" : "inventory");
      m.setProperty("/search", ""); m.setProperty("/status", "all"); m.setProperty("/type","all");m.setProperty("/department","all");m.setProperty("/governance","all"); await this.onRefresh();const query=e.getParameter("arguments")["?query"]||{};if(query.collectionId)await EquipmentRecovery.open(this,query.collectionId);if(/^[0-9a-f-]{36}$/i.test(query.custodyDocumentsId||""))await NotebookDocuments.open(this,{id:query.custodyDocumentsId});
    },
    _date: function (value) { return value ? value.slice(0, 10).split("-").reverse().join("/") : "—"; },
    onRefresh: async function () {
      const m = this.getView().getModel("notebooks"); if (m.getProperty("/busy")) return;
      m.setProperty("/busy", true);
      try {
        const data = await this._api("notebooks/");
        ["canManage", "canEdit", "readAll", "today"].forEach(function (k) { m.setProperty("/" + k, data[k]); });
        if (data.readAll) {
          const users = await this._api("notebooks/recipients");
          const options=await this._api("notebooks/inventory-options");
          m.setProperty("/departments",[{id:"all",name:"Todos os departamentos"}].concat(options.departments));
          m.setProperty("/owners",options.owners);
          m.setProperty("/users", [{id: "", fullName: "Todos os usuários"}].concat(users));
        }
        const query = m.getProperty("/userId") ? "?userId=" + encodeURIComponent(m.getProperty("/userId")) : "";
        const history = await this._api("notebooks/history" + query);
        history.items.forEach(function (x) { x.deliveredText = this._date(x.deliveredOn); x.returnedText = this._date(x.returnedOn); x.expectedText = this._date(x.expectedReturnOn); }.bind(this));
        m.setProperty("/history", history.items);
        data.items.forEach(function (x) {
          x.securityHold=(data.holds||[]).includes(x.id);
          x.lifecycle=x.current?"InUse":x.reservation?"Reserved":x.status!=="Available"?x.status:x.securityHold?"PendingRelease":"Available";
          x.criticalityText=criticalities[x.criticality]||"Não avaliada";
          x.classificationText=classifications[x.informationClassification]||"Não classificada";
          x.governancePending=!x.managingDepartmentId||!x.assetOwnerUserId||!x.assetOwnerActive||x.criticality==="Unclassified"||x.informationClassification==="Unclassified";
          x.typeText=kinds[x.equipmentType]||x.equipmentType;
          x.statusText = x.reservation ? "Reservado · "+x.reservation.code : x.current ? "Em uso" : data.readAll ? x.securityHold&&x.status==="Available" ? "Aguardando liberação" : statuses[x.status] : "Histórico próprio";
          x.holder = x.current ? x.current.userName : "—";
          x.expectedText = this._date(x.current && x.current.expectedReturnOn);
          x.attention = x.current ? (!x.current.userActive ? "Responsável inativo: devolução pendente" : x.current.expectedReturnOn && x.current.expectedReturnOn < data.today ? "Devolução em atraso" : "") : "";
          x.state = x.securityHold ? "Warning" : x.reservation ? "Warning" : x.attention ? "Error" : x.current ? "Information" : x.status === "Available" ? "Success" : "Warning";
          x.warrantyText=this._date(x.warrantyUntil);x.warrantySoon=!!x.warrantyUntil&&x.warrantyUntil>=data.today&&x.warrantyUntil<=new Date(new Date(data.today+"T12:00:00Z").getTime()+30*86400000).toISOString().slice(0,10);
          x.canDeliver = !x.maintenanceOpen && data.canManage && !x.current && !x.reservation && !x.securityHold && x.status === "Available";
          x.canReturn = data.canManage && !!x.current; x.canEdit = data.canEdit;
        }.bind(this));
        const counts={available:0,reserved:0,inUse:0,other:0,total:data.items.length,pending:0,critical:0,warrantySoon:0,maintenance:0};
        data.items.forEach(x=>{counts[x.lifecycle==="InUse"?"inUse":x.lifecycle==="Reserved"?"reserved":x.lifecycle==="Available"?"available":"other"]++;if(x.warrantySoon)counts.warrantySoon++;if(x.maintenanceOpen)counts.maintenance++;if(x.governancePending)counts.pending++;if(["High","Critical"].includes(x.criticality))counts.critical++;});
        m.setProperty("/summary",counts);m.setProperty("/distribution",Object.keys(kinds).map(k=>({name:kinds[k],count:data.items.filter(x=>x.equipmentType===k).length,percent:counts.total?Math.round(data.items.filter(x=>x.equipmentType===k).length*100/counts.total):0})).filter(x=>x.count));
        m.setProperty("/allItems", data.items); this._filter();
      } catch (e) { MessageBox.error(e.message); } finally { m.setProperty("/busy", false); }
    },
    _normalize: function (s) { return String(s || "").normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase(); },
    _filter: function () {
      const m = this.getView().getModel("notebooks"), term = this._normalize(m.getProperty("/search")), state = m.getProperty("/status"), user = m.getProperty("/userId");
      const ids = new Set(m.getProperty("/history").map(function (x) { return x.notebookId; }));
      m.setProperty("/items", m.getProperty("/allItems").filter(function (x) {
        return (m.getProperty("/type")==="all"||x.equipmentType===m.getProperty("/type")) &&
          (m.getProperty("/department")==="all"||x.managingDepartmentId===m.getProperty("/department")) &&
          (m.getProperty("/governance")==="all"||x.governancePending) && (!user || ids.has(x.id)) && (!term || this._normalize([x.assetTag, x.serialNumber, x.manufacturer, x.model, x.hostname, x.typeText,x.location, x.holder].join(" ")).includes(term)) &&
          (state === "all" || (state === "inUse" ? !!x.current : state === "attention" ? !!x.attention : state === "reserved" ? !!x.reservation : state === "warrantySoon" ? x.warrantySoon : state === "PendingRelease" ? x.lifecycle==="PendingRelease" : !x.current && !x.reservation && x.lifecycle === state));
      }.bind(this)));
    },
    onSearch: function (e) { this.getView().getModel("notebooks").setProperty("/search", e.getParameter("newValue") || ""); this._filter(); },
    onStatus: function () { this._filter(); },
    onUser: function () { return this.onRefresh(); },
    _item: function (e) { return e.getSource().getBindingContext("notebooks").getObject(); },
    _dialog: function (title, fields, save) {
      const box = new VBox({ width: "100%" }).addStyleClass("sapUiResponsiveContentPadding");
      fields.forEach(function (f) { if (f.label) box.addItem(new Label({ text: f.label, required: !!f.required, labelFor: f.control.getId() })); box.addItem(f.control); });
      const d = new Dialog({ title: title, contentWidth: "40rem", verticalScrolling: true, content: [box] });
      d.addStyleClass("sgaUnifiedDialog");
      const submit = new Button({ text: "Confirmar", type: "Emphasized", press: async function () {
        submit.setEnabled(false); d.setBusy(true);
        try { await save(); d.close(); await this.onRefresh(); MessageBox.success("Registro salvo."); }
        catch (e) { MessageBox.error(e.message); } finally { if (!d.isDestroyed()) { d.setBusy(false); submit.setEnabled(true); } }
      }.bind(this) });
      d.setBeginButton(submit); d.setEndButton(new Button({ text: "Cancelar", press: function () { if (!d.getBusy()) d.close(); } }));
      d.attachAfterClose(function () { d.destroy(); }); this.getView().addDependent(d); d.open();
    },
    onInventoryCampaigns:function(){AssetInventory.open(this);},
    onMaintenances:function(){AssetMaintenance.open(this);},
    onAssetMaintenance:function(e){const row=this._item(e);AssetMaintenance.open(this,{notebookId:row.id,assetTag:row.assetTag});},
    onRecoveries: function(){EquipmentRecovery.list(this);},
    onCreate: function () { this._edit(null); },
    onEdit: function (e) { this._edit(this._item(e)); },
    _edit: function (row) {
      if (!this.getView().getModel("notebooks").getProperty("/canEdit")) return;
      const type=new Select({width:"100%",selectedKey:row?row.equipmentType:"Notebook",enabled:!row||!row.current&&!row.reservation,items:Object.keys(kinds).map(k=>new Item({key:k,text:kinds[k]}))});
      const controls = {}, fields = [{label:"Tipo de equipamento",required:true,control:type}], definitions = [
        ["assetTag", "Patrimônio", 80, true], ["serialNumber", "Número de série", 120, true],
        ["manufacturer", "Fabricante", 120, true], ["model", "Modelo", 160, true], ["hostname", "Hostname (quando aplicável)", 160, false], ["location", "Localização / unidade", 180, false], ["notes", "Observações", 2000, false]
      ];
      definitions.forEach(function (f) {
        controls[f[0]] = new Input({value: row ? row[f[0]] : "", maxLength: f[2], width: "100%", editable: !(row && ["assetTag", "serialNumber"].includes(f[0]))});
        fields.push({label: f[1], required: f[3], control: controls[f[0]]});
      });
      const state = new Select({width: "100%", selectedKey: row ? row.status : "Available", enabled: !!row && !row.current && !row.reservation,
        items: Object.keys(statuses).map(function (k) { return new Item({key:k,text:statuses[k]}); })});
      fields.push({label:"Situação (em uso é calculado pela custódia)",control:state});
      const m=this.getView().getModel("notebooks");
      const dept=new Select({width:"100%",forceSelection:false,selectedKey:row&&row.managingDepartmentId||"",items:[new Item({key:"",text:"Não informado"})].concat(m.getProperty("/departments").filter(x=>x.id!=="all").map(x=>new Item({key:x.id,text:x.name})))});
      const owner=new Select({width:"100%",forceSelection:false,selectedKey:row&&row.assetOwnerUserId||"",items:[new Item({key:"",text:"Não informado"})].concat(m.getProperty("/owners").map(x=>new Item({key:x.id,text:x.fullName})))});
      if(row&&row.assetOwnerUserId&&!m.getProperty("/owners").some(x=>x.id===row.assetOwnerUserId))owner.addItem(new Item({key:row.assetOwnerUserId,text:(row.assetOwner||"Responsável anterior")+" (inativo — substitua)"}));
      const criticality=new Select({width:"100%",selectedKey:row&&row.criticality||"Unclassified",items:Object.keys(criticalities).map(k=>new Item({key:k,text:criticalities[k]}))});
      const classification=new Select({width:"100%",selectedKey:row&&row.informationClassification||"Unclassified",items:Object.keys(classifications).map(k=>new Item({key:k,text:classifications[k]}))});
      fields.push({control:new Text({text:"Governança do ativo: o responsável pela gestão é distinto do colaborador que recebe o equipamento. Classifique conforme as políticas internas; não registre senhas ou dados pessoais nas observações."})},
        {label:"Departamento gestor",control:dept},{label:"Responsável pela gestão do ativo",control:owner},{label:"Criticidade para o negócio",control:criticality},{label:"Classificação da informação tratada",control:classification});
      const supplier=new Input({width:"100%",maxLength:180,value:row&&row.supplier||""}),reference=new Input({width:"100%",maxLength:300,value:row&&row.purchaseReference||""});
      const purchased=new DatePicker({width:"100%",value:row&&row.purchasedOn||"",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"}),warranty=new DatePicker({width:"100%",value:row&&row.warrantyUntil||"",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"});
      const purchaseCost=new Input({width:"100%",value:row&&row.purchaseCost!=null?String(row.purchaseCost).replace(".",","):""});
      fields.push({label:"Fornecedor",control:supplier},{label:"Referência da compra / documento",control:reference},{label:"Data da aquisição",control:purchased},{label:"Garantia até",control:warranty},{label:"Custo de aquisição em R$ (opcional, sem separador de milhar)",control:purchaseCost});
      const reason = new TextArea({width:"100%",maxLength:1000,rows:2}); if(row)fields.push({label:"Justificativa",required:true,control:reason});
      this._dialog(row ? "Editar equipamento" : "Cadastrar equipamento", fields, async function () {
        const body = {}; definitions.forEach(function(f){body[f[0]]=controls[f[0]].getValue().trim();});
        if(definitions.some(function(f){return f[3]&&!body[f[0]];}))throw new Error("Preencha os campos obrigatórios.");
        if(row&&!reason.getValue().trim())throw new Error("Informe a justificativa.");
        if((purchased.getValue()&&!purchased.getDateValue())||(warranty.getValue()&&!warranty.getDateValue())||(purchaseCost.getValue().trim()&&!/^\d+([,.]\d{1,2})?$/.test(purchaseCost.getValue().trim())))throw new Error("Confira as datas e o custo da aquisição.");
        body.acquisition={supplier:supplier.getValue(),reference:reference.getValue(),purchasedOn:purchased.getValue()||null,warrantyUntil:warranty.getValue()||null,cost:purchaseCost.getValue().trim()?Number(purchaseCost.getValue().replace(",",".")):null};
        body.inventory={departmentId:dept.getSelectedKey()||null,ownerUserId:owner.getSelectedKey()||null,criticality:criticality.getSelectedKey(),classification:classification.getSelectedKey()};
        body.equipmentType=type.getSelectedKey();body.status=state.getSelectedKey();body.reason=reason.getValue();body.revision=row?row.revision:"00000000-0000-0000-0000-000000000000";
        await this._api("notebooks/"+(row?row.id:""),body,row?"PUT":"POST");
      }.bind(this));
    },
    onDeliver: function(e){this._move(this._item(e),"deliver");},
    onReturn: function(e){this._move(this._item(e),"return");},
    onTransfer: function(e){this._move(this._item(e),"transfer");},
    _move: function(row,action){
      const m=this.getView().getModel("notebooks");if(!m.getProperty("/canManage"))return;
      const users=m.getProperty("/users").filter(function(u){return u.status==="Active"&&(!row.current||u.id!==row.current.userId);});
      const user=new Select({width:"100%",forceSelection:false,selectedKey:"",items:users.map(function(u){return new Item({key:u.id,text:u.fullName+" — "+u.corporateEmail});})});
      const date=new DatePicker({width:"100%",value:m.getProperty("/today"),valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"});
      const expected=new DatePicker({width:"100%",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"});
      const condition=new TextArea({width:"100%",maxLength:1000,rows:2}),accessories=new TextArea({width:"100%",maxLength:1000,rows:2});
      const notes=new TextArea({width:"100%",maxLength:2000,rows:2}),reason=new TextArea({width:"100%",maxLength:1000,rows:2});
      const returned=new TextArea({width:"100%",maxLength:1000,rows:2}),returnedAccessories=new TextArea({width:"100%",maxLength:1000,rows:2});
      const fields=[{control:new Text({text:row.assetTag+" — "+row.model+(row.current?" | Responsável atual: "+row.current.userName:"")})}];
      if(action!=="return")fields.push({label:"Novo responsável",required:true,control:user});
      fields.push({label:"Data da movimentação",required:true,control:date});
      if(action!=="return")fields.push({label:"Previsão de devolução (opcional)",control:expected});
      if(action==="transfer")fields.push({label:"Condição recebida do responsável anterior",required:true,control:returned},{label:"Acessórios devolvidos pelo responsável anterior",control:returnedAccessories});
      fields.push({label:action==="return"?"Condição recebida":"Condição na entrega",required:true,control:condition},
        {label:action==="return"?"Acessórios devolvidos":"Acessórios entregues",control:accessories},
        {label:"Observações",control:notes},{label:"Justificativa",required:true,control:reason});
      this._dialog({deliver:"Entregar equipamento",return:"Registrar devolução",transfer:"Transferir responsabilidade"}[action],fields,async function(){
        if(!date.getDateValue()||!condition.getValue().trim()||!reason.getValue().trim())throw new Error("Preencha data, condição e justificativa.");
        if(action!=="return"&&!user.getSelectedKey())throw new Error("Selecione o novo responsável.");
        if(expected.getValue()&&!expected.getDateValue())throw new Error("Previsão de devolução inválida.");
        if(action==="transfer"&&!returned.getValue().trim())throw new Error("Informe a condição na devolução anterior.");
        await this._api("notebooks/"+row.id+"/movement",{action:action,revision:row.revision,custodyId:row.current?row.current.id:null,
          userId:user.getSelectedKey()||"00000000-0000-0000-0000-000000000000",date:date.getValue(),expectedReturnOn:action==="return"?null:expected.getValue()||null,
          condition:condition.getValue(),accessories:accessories.getValue(),notes:notes.getValue(),reason:reason.getValue(),returnCondition:returned.getValue(),returnAccessories:returnedAccessories.getValue()});
      }.bind(this));
    },
    onEquipmentHistory: async function(e){
      const row=this._item(e);try{
        const data=await this._api("notebooks/history?notebookId="+row.id);
        const box=new VBox().addStyleClass("sapUiSmallMargin");
        data.items.forEach(function(x){box.addItem(new Text({text:x.userName+" — "+x.userEmail+" | "+this._date(x.deliveredOn)+" até "+(x.returnedOn?this._date(x.returnedOn):"Em custódia")} ).addStyleClass("sapUiSmallMarginTop"));
          box.addItem(new Text({text:(kinds[x.equipmentType]||x.equipmentType||"Notebook")+" · "+(x.equipmentLocation||"Localização não informada")}));
          if(x.returnReference)box.addItem(new Text({text:"Recolhimento patrimonial: "+x.returnReference}));
          if(x.sourceTicketCode)box.addItem(new Text({text:"Origem: chamado "+x.sourceTicketCode+" · "+(kinds[x.equipmentType]||x.equipmentType)+" · "+(x.equipmentLocation||"Localização não informada")}));
          box.addItem(new Text({text:"Entrega: "+x.deliveryCondition+" | Acessórios: "+(x.accessories||"—")}));
          box.addItem(new Text({text:"Observações de entrega: "+(x.deliveryNotes||"—")}));
          if(x.returnedOn){box.addItem(new Text({text:"Devolução: "+x.returnCondition+" | Acessórios: "+(x.returnedAccessories||"—")}));box.addItem(new Text({text:"Observações de devolução: "+(x.returnNotes||"—")}));}
          box.addItem(new Button({text:"Termos e documentos",icon:"sap-icon://documents",press:function(){NotebookDocuments.open(this,x);}.bind(this)}));
          box.addItem(new Text({text:"Registrado por: "+x.createdBy+(x.updatedBy?" | Devolução por: "+x.updatedBy:"")}));
        }.bind(this));if(!data.items.length)box.addItem(new Text({text:"Nenhuma custódia registrada."}));
        const d=new Dialog({title:"Histórico — "+row.assetTag,contentWidth:"50rem",content:[box],endButton:new Button({text:"Fechar",press:function(){d.close();}})});d.attachAfterClose(function(){d.destroy();});this.getView().addDependent(d);d.open();
      }catch(error){MessageBox.error(error.message);}
    },
    onAssetChanges:async function(e){
      const row=this._item(e);let page=1;const box=new VBox().addStyleClass("sapUiResponsiveContentPadding");
      const d=new Dialog({title:"Trilha do ativo — "+row.assetTag,contentWidth:"46rem",content:[box],endButton:new Button({text:"Fechar",press:()=>d.close()})}).addStyleClass("sgaUnifiedDialog");
      const load=async()=>{d.setBusy(true);try{const data=await this._api("notebooks/"+row.id+"/changes?page="+page);box.destroyItems();box.addItem(new Text({text:"Alterações cadastrais e movimentações registradas no SGA. Reservas, termos e conferências mantêm suas trilhas nos módulos de origem."}));data.items.forEach(x=>{box.addItem(new Text({text:new Date(x.createdAt).toLocaleString("pt-BR")+" · "+x.actor}).addStyleClass("sapUiSmallMarginTop"));box.addItem(new Text({text:({MAINTENANCE_START:"Início de manutenção",MAINTENANCE_ASSIGN:"Troca de responsável pela manutenção",MAINTENANCE_SUBMIT:"Serviço enviado para conferência",MAINTENANCE_APPROVE:"Conferência aprovada e ativo liberado",MAINTENANCE_REJECT:"Conferência reprovada / retrabalho",MAINTENANCE_CANCEL:"Manutenção cancelada sem serviço",CREATE_NOTEBOOK:"Cadastro",UPDATE_NOTEBOOK:"Atualização cadastral",DELIVER_NOTEBOOK:"Entrega",RETURN_NOTEBOOK:"Devolução",TRANSFER_NOTEBOOK:"Transferência"})[x.action]||x.action}));box.addItem(new Text({text:x.description||"—"}));});if(!data.total)box.addItem(new Text({text:"Nenhum registro encontrado."}));box.addItem(new Text({text:"Página "+page+" · "+data.total+" registros"}).addStyleClass("sapUiSmallMarginTop"));box.addItem(new Button({text:"Anterior",enabled:page>1,press:()=>{page--;load();}}));box.addItem(new Button({text:"Próxima",enabled:page*20<data.total,press:()=>{page++;load();}}));}catch(error){MessageBox.error(error.message);}finally{if(!d.isDestroyed())d.setBusy(false);}};
      d.attachAfterClose(()=>d.destroy());this.getView().addDependent(d);d.open();await load();
    },
    onDocuments:function(e){return NotebookDocuments.open(this,this._item(e));},
    onHistoryDetails:function(e){const x=this._item(e);this.onEquipmentHistory({getSource:function(){return{getBindingContext:function(){return{getObject:function(){return{id:x.notebookId,assetTag:x.assetTag};}};}};}});}
  });
});
