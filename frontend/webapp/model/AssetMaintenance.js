sap.ui.define(["sap/m/Dialog","sap/m/VBox","sap/m/HBox","sap/m/Title","sap/m/Text","sap/m/Label","sap/m/Select","sap/ui/core/Item","sap/m/TextArea","sap/m/Input","sap/m/DatePicker","sap/m/Button","sap/m/MessageStrip","sap/m/MessageBox","sap/m/ObjectStatus","sap/m/ProgressIndicator"],function(Dialog,VBox,HBox,Title,Text,Label,Select,Item,TextArea,Input,DatePicker,Button,Strip,MessageBox,ObjectStatus,ProgressIndicator){
 "use strict";
 const states={InProgress:"Em manutenção",AwaitingInspection:"Aguardando conferência",Completed:"Concluída e liberada",Cancelled:"Cancelada sem liberação"};
 const money=x=>Number(x||0).toLocaleString("pt-BR",{style:"currency",currency:"BRL"});
 const date=x=>x?String(x).slice(0,10).split("-").reverse().join("/"):"—";
 function field(b,label,c){b.addItem(new Label({text:label,labelFor:c.getId()}));b.addItem(c);return c;}
 function modal(c,title,b){const d=new Dialog({title,contentWidth:"54rem",stretch:window.innerWidth<700,content:[b.addStyleClass("sapUiResponsiveContentPadding")],endButton:new Button({text:"Fechar",press:()=>{if(!d.getBusy())d.close();}})}).addStyleClass("sgaUnifiedDialog");c.getView().addDependent(d);d.attachAfterClose(()=>d.destroy());d.open();return d;}
 async function api(c,path,body){const token=await c.getOwnerComponent().getAccessToken(),r=await fetch("/api/v1/notebooks/maintenance"+path,{method:body?"POST":"GET",headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},body:body?JSON.stringify(body):undefined,cache:"no-store"}),data=await r.json().catch(()=>({}));if(!r.ok)throw new Error(data.message||"Não foi possível acessar a manutenção ("+r.status+").");return data;}
 async function refresh(c){if(c.onRefresh)await c.onRefresh();}
 async function create(c,filter,done){try{
  const data=await api(c,"/options"+(filter.ticketId?"?ticketId="+filter.ticketId:"")),box=new VBox({width:"100%"});
  box.addItem(new Strip({text:"A manutenção exige chamado em atendimento ou pendente com responsável atribuído e ativo devolvido, sem reservas. Os textos abaixo serão compartilhados com a equipe de Patrimônio. Não copie informações de RH, senhas ou dados sensíveis do chamado.",showIcon:true,type:"Information"}));
  const ticket=field(box,"Chamado em atendimento",new Select({width:"100%",forceSelection:false,selectedKey:filter.ticketId||"",items:[new Item({key:"",text:"Selecione"})].concat(data.tickets.map(t=>new Item({key:t.id,text:t.code+" · "+t.title})))}));
  const unit=field(box,"Ativo devolvido e sem reserva",new Select({width:"100%",forceSelection:false,selectedKey:filter.notebookId||"",items:[new Item({key:"",text:"Selecione"})].concat(data.units.map(n=>new Item({key:n.id,text:n.assetTag+" · "+n.model})))}));
  const start=field(box,"Início da manutenção",new DatePicker({width:"100%",value:data.today,valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"}));
  const due=field(box,"Previsão de retorno",new DatePicker({width:"100%",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy"}));
  const defect=field(box,"Defeito ou necessidade (20 a 2000 caracteres)",new TextArea({width:"100%",rows:4,maxLength:2000}));
  box.addItem(new Text({text:"Você será o responsável inicial. O serviço será conferido por outra pessoa autorizada. "+data.limits}));
  const d=modal(c,"Iniciar manutenção vinculada ao chamado",box);d.setBeginButton(new Button({text:"Iniciar e indisponibilizar ativo",type:"Emphasized",press:async()=>{if(d.getBusy())return;const selected=data.units.find(x=>x.id===unit.getSelectedKey());if(!selected||!ticket.getSelectedKey()||!start.getDateValue()||!due.getDateValue()||defect.getValue().trim().length<20){MessageBox.error("Selecione chamado, ativo, datas e descreva o defeito.");return;}d.setBusy(true);try{await api(c,"",{notebookId:selected.id,ticketId:ticket.getSelectedKey(),assetRevision:selected.revision,startedOn:start.getValue(),expectedOn:due.getValue(),defect:defect.getValue()});d.close();await done();}catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed())d.setBusy(false);}}}));
 }catch(e){MessageBox.error(e.message);}}
 async function operate(c,row,action,done){const m=row.maintenance,box=new VBox({width:"100%"});box.addItem(new Title({text:row.assetTag+" · "+states[m.state],level:"H3"}));const controls={};
  if(action==="submit"){
   controls.diagnosis=field(box,"Diagnóstico (20 a 4000 caracteres)",new TextArea({width:"100%",rows:3,maxLength:4000,value:m.diagnosis||""}));
   controls.provider=field(box,"Assistência técnica ou execução interna",new Input({width:"100%",maxLength:180,value:m.provider||""}));
   controls.work=field(box,"Serviço executado (20 a 4000 caracteres)",new TextArea({width:"100%",rows:3,maxLength:4000,value:m.workPerformed||""}));
   controls.evidence=field(box,"Evidência / referência documental (20 a 2000 caracteres)",new TextArea({width:"100%",rows:3,maxLength:2000,value:m.evidence||""}));
   controls.cost=field(box,"Custo do serviço em R$ (ex.: 150,50; zero para sem custo)",new Input({width:"100%",value:String(m.cost||0).replace(".",",")}));
   controls.date=field(box,"Data do serviço",new DatePicker({width:"100%",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy",value:m.servicedOn||new Date(Date.now()-10800000).toISOString().slice(0,10)}));
  }else{
   if(action==="approve"||action==="reject")box.addItem(new Strip({text:"Confira o serviço, a evidência e os testes. A aprovação libera o ativo para novas entregas. A reprovação mantém o ativo indisponível e devolve o serviço para execução. Você deve ser diferente do responsável e de quem enviou o serviço.",showIcon:true,type:"Warning"}));
   if(action==="cancel")box.addItem(new Text({text:"Cancelamento permitido somente antes de registrar serviço. O ativo continuará em manutenção; a disponibilização posterior exige atualização explícita com justificativa."}));
   controls.reason=field(box,"Testes, resultado e decisão / justificativa (mínimo 20 caracteres)",new TextArea({width:"100%",rows:4,maxLength:action==="assign"||action==="cancel"?1000:4000}));
  }
  const d=modal(c,{submit:"Registrar serviço e enviar para conferência",approve:"Conferir e liberar ativo",reject:"Reprovar e solicitar retrabalho",cancel:"Cancelar manutenção sem serviço",assign:"Assumir manutenção"}[action],box);
  d.setBeginButton(new Button({text:action==="approve"?"Aprovar conferência e liberar":"Confirmar",type:"Emphasized",press:async()=>{if(d.getBusy())return;const body={revision:m.revision,action};
   if(action==="submit"){const raw=controls.cost.getValue().trim();if(!/^\d+([,.]\d{1,2})?$/.test(raw)||!controls.date.getDateValue()){MessageBox.error("Informe custo sem separador de milhar, com até duas casas decimais, e uma data válida.");return;}Object.assign(body,{diagnosis:controls.diagnosis.getValue(),provider:controls.provider.getValue(),work:controls.work.getValue(),evidence:controls.evidence.getValue(),cost:Number(raw.replace(",",".")),servicedOn:controls.date.getValue()});}
   else{body.reason=controls.reason.getValue();if(body.reason.trim().length<20){MessageBox.error("Descreva a decisão em pelo menos 20 caracteres.");return;}}
   d.setBusy(true);try{await api(c,"/"+m.id,body);d.close();await done();}catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed())d.setBusy(false);}}
  }));
 }
 async function open(c,filter){filter=filter||{};let page=1,state="";const box=new VBox({width:"100%"}),d=modal(c,"Manutenção de ativos"+(filter.assetTag?" · "+filter.assetTag:""),box);
  const load=async()=>{if(d.isDestroyed())return;d.setBusy(true);try{
   const params=new URLSearchParams({page:String(page)});if(filter.ticketId)params.set("ticketId",filter.ticketId);if(filter.notebookId)params.set("notebookId",filter.notebookId);if(state)params.set("state",state);
   const data=await api(c,"?"+params.toString());box.destroyItems();const cards=new HBox({wrap:"Wrap"});[["Em execução / conferência",data.summary.active],["Aguardando conferência",data.summary.waiting],["Retorno em atraso",data.summary.late],["Custo registrado",money(data.summary.cost)]].forEach(([label,value])=>cards.addItem(new VBox({items:[new Text({text:label}),new Title({text:String(value),level:"H2"})]}).addStyleClass("sgaSurface sapUiSmallMarginEnd sapUiSmallMarginBottom")));box.addItem(cards);
   box.addItem(new Text({text:"Indicadores abrangem o histórico do filtro de ativo/chamado. Custos incluem serviços enviados para conferência, inclusive retrabalho; cada manutenção mantém o último valor total informado."}));
   if(data.distribution&&data.distribution.length){box.addItem(new Title({text:"Até 5 ativos por custo de manutenção",level:"H3"}));const max=Math.max(...data.distribution.map(x=>Number(x.cost)),1);data.distribution.forEach(x=>{box.addItem(new Text({text:x.assetTag+" · "+x.count+" manutenções registradas"}));box.addItem(new ProgressIndicator({percentValue:Math.round(Number(x.cost)*100/max),displayValue:money(x.cost),state:"Information"}));});}
   const select=new Select({width:"100%",selectedKey:state,items:[new Item({key:"",text:"Todas as situações"})].concat(Object.keys(states).map(k=>new Item({key:k,text:states[k]}))),change:()=>{state=select.getSelectedKey();page=1;load();}});box.addItem(select);
   if(!data.canStart)box.addItem(new Text({text:"Consulta patrimonial. Para iniciar ou tratar manutenção, é necessário acesso ao atendimento de chamados."}));
   box.addItem(new Button({visible:!!data.canStart,text:"Iniciar manutenção",icon:"sap-icon://add",press:()=>create(c,filter,async()=>{await refresh(c);await load();})}));
   for(const row of data.items){const m=row.maintenance,b=new VBox({width:"100%"}).addStyleClass("sgaSurface sapUiSmallMarginTop");b.addItem(new Title({text:row.assetTag+(row.ticketCode?" · "+row.ticketCode:""),level:"H3"}));b.addItem(new ObjectStatus({text:states[m.state],state:m.state==="Completed"?"Success":m.state==="AwaitingInspection"?"Warning":"Information"}));
    ["Responsável: "+row.owner,"Início: "+date(m.startedOn)+" · Previsão: "+date(m.expectedOn),"Defeito: "+m.defect].forEach(text=>b.addItem(new Text({text,wrapping:true})));
    if(m.expectedOn<data.today&&["InProgress","AwaitingInspection"].includes(m.state))b.addItem(new ObjectStatus({text:"Retorno em atraso",state:"Error"}));
    if(m.workPerformed)["Diagnóstico: "+m.diagnosis,"Serviço: "+m.workPerformed,"Execução: "+m.provider+" · "+date(m.servicedOn)+" · "+money(m.cost),"Evidência: "+m.evidence].forEach(text=>b.addItem(new Text({text,wrapping:true})));
    if(m.inspection)b.addItem(new Text({text:"Última conferência: "+(row.reviewer||"—")+" · "+m.inspection,wrapping:true}));if(m.lastReason)b.addItem(new Text({text:"Justificativa: "+m.lastReason,wrapping:true}));
    const done=async()=>{await refresh(c);await load();};
    if(row.canOperate&&m.state==="InProgress"){
     if(m.ownerUserId===data.viewerId)b.addItem(new Button({text:"Registrar serviço",type:"Emphasized",press:()=>operate(c,row,"submit",done)}));
     else b.addItem(new Button({text:"Assumir manutenção",press:()=>operate(c,row,"assign",done)}));
     if(m.ownerUserId===data.viewerId&&!m.workPerformed)b.addItem(new Button({text:"Cancelar sem serviço",press:()=>operate(c,row,"cancel",done)}));
    }
    if(row.canOperate&&m.state==="AwaitingInspection"&&data.viewerId!==m.ownerUserId&&data.viewerId!==m.submittedBy)[["approve","Conferir e liberar"],["reject","Reprovar / retrabalho"]].forEach(([a,text])=>b.addItem(new Button({text,type:a==="approve"?"Emphasized":"Default",press:()=>operate(c,row,a,done)})));
    if(m.state==="AwaitingInspection"&&data.viewerId===m.submittedBy)b.addItem(new Text({text:"Aguardando conferência por outro operador autorizado."}));box.addItem(b);
   }
   if(!data.filtered)box.addItem(new Text({text:"Nenhuma manutenção registrada para os filtros."}).addStyleClass("sapUiSmallMarginTop"));
   box.addItem(new Text({text:"Página "+page+" · "+data.filtered+" registros"}));box.addItem(new Button({text:"Anterior",enabled:page>1,press:()=>{page--;load();}}));box.addItem(new Button({text:"Próxima",enabled:page*20<data.filtered,press:()=>{page++;load();}}));
  }catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed())d.setBusy(false);}};await load();
 }
 return {open};
});
