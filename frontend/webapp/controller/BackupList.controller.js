sap.ui.define([
  "sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel", "sap/m/MessageBox", "sap/m/Dialog", "sap/m/VBox", "sap/m/HBox", "sap/m/Text", "sap/m/Label", "sap/m/Input", "sap/m/TextArea", "sap/m/Button", "sap/m/Select", "sap/ui/core/Item", "sap/m/DatePicker", "sap/m/DateTimePicker", "sap/m/TimePicker", "sap/m/CheckBox", "sap/m/Title", "brgaap/sga/util/BackupEvidence"
], function (Controller, JSONModel, MessageBox, Dialog, VBox, HBox, Text, Label, Input, TextArea, Button, Select, Item, DatePicker, DateTimePicker, TimePicker, CheckBox, Title, BackupEvidence) {
  "use strict";
  const emptyId="00000000-0000-0000-0000-000000000000";
  const enums={environment:[["Production","Produção"],["Homologation","Homologação"],["Development","Desenvolvimento"]],kind:[["Database","Banco de dados"],["VirtualMachine","Máquina virtual"],["Files","Arquivos"],["Application","Aplicação"],["Other","Outro"]],criticality:[["Low","Baixa"],["Medium","Média"],["High","Alta"],["Critical","Crítica"]],frequency:[["Daily","Diária"],["Weekly","Semanal"],["Monthly","Mensal"],["Yearly","Anual"]],weekday:[["0","Domingo"],["1","Segunda"],["2","Terça"],["3","Quarta"],["4","Quinta"],["5","Sexta"],["6","Sábado"]],encryption:[["Unknown","Não informado"],["Enabled","Habilitada (declarada)"],["Disabled","Desabilitada"]],protection:[["Unknown","Não informada"],["Immutable","Imutável (declarada)"],["Offline","Offline (declarada)"],["Standard","Sem isolamento declarado"]],outcome:[["Success","Sucesso"],["Warning","Alerta"],["Failed","Falha"]]};
  const stateText={Inactive:"Inativa",Scheduled:"Agendada",Success:"Sucesso",Warning:"Alerta",Failed:"Falha",Overdue:"Atrasada",Waiting:"Aguardando"};
  const rpoText={Inactive:"Inativa",Within:"Dentro da meta",Outside:"Fora da meta",Missing:"Sem ponto recuperável",Waiting:"Aguardando"};
  function label(items,key){return (items.find(function(x){return x[0]===key;})||[key,key])[1];}
  return Controller.extend("brgaap.sga.controller.BackupList",{
    onDatabases:function(){this.getOwnerComponent().getRouter().navTo("databaseBackups");},
    onInit:function(){const m=new JSONModel({busy:false,search:"",targets:[],items:[],trend:[],summary:{},truncated:false});m.setSizeLimit(10000);this.getView().setModel(m,"backup");this.getView().setModel(new JSONModel({busy:false,items:[],total:0,page:1,error:""}),"restoreAudit");this.getView().setModel(new JSONModel({busy:false,items:[],total:0,covered:0,neverTested:0,overdue:0,noPolicy:0,failed:0,unlinkedTests:0,error:""}),"restoreCoverage");this.getOwnerComponent().getRouter().getRoute("backups").attachPatternMatched(this.onRefresh,this);},
    _api:async function(path,body,method){const token=await this.getOwnerComponent().getAccessToken();const r=await fetch("/api/v1/backups/"+path,{method:method||(body?"POST":"GET"),cache:"no-store",headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},body:body?JSON.stringify(body):undefined});const data=await r.json().catch(function(){return {};});if(!r.ok)throw new Error(data.message||"Falha na operação ("+r.status+").");return data;},
    _date:function(value){return value?new Date(value).toLocaleString("pt-BR",{timeZone:"America/Sao_Paulo"}):"—";},
    _row:function(event){return event.getSource().getBindingContext("backup").getObject();},
    onRefresh:async function(){const m=this.getView().getModel("backup");if(m.getProperty("/busy"))return;m.setProperty("/busy",true);try{
      const data=await this._api("overview?search="+encodeURIComponent(m.getProperty("/search")||""));
      const covered=new Set(data.items.filter(function(x){return x.routine.active;}).map(function(x){return x.routine.targetId;}));
      data.targets.forEach(function(t){t.managedAssetText=t.managedAssetId?("Vinculado ao ativo corporativo · "+t.managedAssetId):"Sem vínculo corporativo";t.environmentText=label(enums.environment,t.environment);t.criticalityText=label(enums.criticality,t.criticality);t.coverageText=!t.active?"Fora do escopo ativo":covered.has(t.id)?"Com rotina":"Sem rotina ativa";t.coverageState=t.active&&!covered.has(t.id)?"Error":t.active?"Success":"None";});
      data.items.forEach(function(x){x.stateText=stateText[x.state];x.stateColor=["Failed","Overdue"].includes(x.state)?"Error":x.state==="Success"?"Success":x.state==="Warning"?"Warning":"Information";x.rpoText=rpoText[x.rpoState];x.rpoColor=["Outside","Missing"].includes(x.rpoState)?"Error":x.rpoState==="Within"?"Success":"None";x.dueText=this._date(x.lastDueAt);x.nextText=this._date(x.nextDueAt);x.restoreText=this._date(x.nextRestoreDueAt);x.pointText=this._date(x.recoveryPointAt);const r=x.routine;x.scheduleText=label(enums.frequency,r.frequency)+" às "+String(Math.floor(r.runAtMinutes/60)).padStart(2,"0")+":"+String(r.runAtMinutes%60).padStart(2,"0")+" (Brasília)"+(r.frequency==="Weekly"?" • "+label(enums.weekday,String(r.weekday)):r.frequency==="Monthly"?" • dia "+r.dayOfMonth:r.frequency==="Yearly"?" • dia "+r.dayOfMonth+"/"+r.monthOfYear:"");}.bind(this));
      const max=Math.max(1,...data.trend.map(function(x){return x.success+x.failed+x.warning;}));data.trend.forEach(function(x){x.label=x.date.slice(5).split("-").reverse().join("/");x.successPercent=100*x.success/max;x.failedPercent=100*x.failed/max;x.warningPercent=100*x.warning/max;x.successText=String(x.success);x.failedText=String(x.failed);x.warningText=String(x.warning);});
      data.summary.successText=data.summary.successRate===null?"—":data.summary.successRate.toLocaleString("pt-BR")+"%";
      m.setProperty("/updatedText","Atualizado em "+this._date(data.now)+" • Brasília");
      ["targets","items","trend","summary","truncated","now"].forEach(function(k){m.setProperty("/"+k,data[k]);});
    }catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}},
    _dialog:function(title,fields,initial,save){
      const controls={},box=new VBox({width:"100%"}).addStyleClass("sapUiSmallMargin"),d=new Dialog({title:title,contentWidth:"46rem",verticalScrolling:true,content:[box]});
      fields.forEach(function(f){let c;const value=initial[f.key];if(f.kind==="select")c=new Select({width:"100%",forceSelection:false,selectedKey:value==null?"":String(value),enabled:!f.disabled,items:f.options.map(function(x){return new Item({key:String(x[0]),text:x[1]});})});
        else if(f.kind==="check")c=new CheckBox({selected:!!value,enabled:!f.disabled});
        else if(f.kind==="date")c=new DatePicker({width:"100%",value:value||"",valueFormat:"yyyy-MM-dd",displayFormat:"dd/MM/yyyy",editable:!f.disabled});
        else if(f.kind==="datetime")c=new DateTimePicker({width:"100%",dateValue:value?new Date(value):undefined,displayFormat:"dd/MM/yyyy HH:mm",editable:!f.disabled});
        else if(f.kind==="time")c=new TimePicker({width:"100%",value:value||"00:00",valueFormat:"HH:mm",displayFormat:"HH:mm",editable:!f.disabled});
        else if(f.kind==="area")c=new TextArea({width:"100%",value:value||"",rows:3,maxLength:f.max||2000,editable:!f.disabled});
        else c=new Input({width:"100%",value:value==null?"":String(value),type:f.kind==="number"?"Number":"Text",maxLength:f.max||500,editable:!f.disabled});
        controls[f.key]=c;box.addItem(new Label({text:f.label,required:!!f.required,labelFor:c.getId()}));box.addItem(c);
      });
      const submit=new Button({text:"Salvar",type:"Emphasized",press:async function(){if(d.getBusy())return;d.setBusy(true);submit.setEnabled(false);try{
        const body={};fields.forEach(function(f){const c=controls[f.key];let value=f.kind==="select"?c.getSelectedKey():f.kind==="check"?c.getSelected():f.kind==="datetime"?c.getDateValue()?.toISOString()||null:c.getValue();if(f.required&&(value===null||value===""||value===undefined))throw new Error("Preencha: "+f.label);if(f.kind==="date"&&value&&!c.getDateValue())throw new Error("Data inválida: "+f.label);if(f.kind==="time"&&(!/^\d{2}:\d{2}$/.test(value)||!c.getDateValue()))throw new Error("Horário inválido.");if(f.kind==="number"){if(value!==""&&!Number.isSafeInteger(Number(value)))throw new Error("Informe um número inteiro: "+f.label);value=value===""?null:Number(value);}body[f.key]=value;});
        await save(body);d.close();await this.onRefresh();MessageBox.success("Registro salvo.");
      }catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed()){d.setBusy(false);submit.setEnabled(true);}}}.bind(this)});
      d.setBeginButton(submit);d.setEndButton(new Button({text:"Cancelar",press:function(){if(!d.getBusy())d.close();}}));d.attachAfterClose(function(){d.destroy();});this.getView().addDependent(d);d.open();
    },
    onCreateTarget:function(){this._target(null);},onEditTarget:function(e){this._target(this._row(e));},
    _target:async function(row){try{const assetsData=await this._api("managed-assets");const assets=assetsData.items||[];const options=[["","Sem vínculo corporativo"]].concat(assets.map(function(a){return[a.id,a.name+" · "+a.environment+" · "+a.kind];}));if(row&&row.managedAssetId&&!assets.some(function(a){return a.id===row.managedAssetId;}))options.push([row.managedAssetId,"Vínculo atual (ativo inativo ou indisponível)"]);const fields=[{key:"managedAssetId",label:"Ativo do inventário corporativo (opcional)",kind:"select",options:options},{key:"code",label:"Código único (ex.: SIPEF-SC-PG-PRD)",required:true,max:80,disabled:!!row},{key:"name",label:"Nome do recurso / banco",required:true,max:180},{key:"product",label:"Produto",required:true,max:120},{key:"customer",label:"Cliente / unidade",required:true,max:160},...[["environment","Ambiente"],["kind","Tipo"],["criticality","Criticidade"]].map(function(x){return{key:x[0],label:x[1],kind:"select",options:enums[x[0]],required:true};}),{key:"notes",label:"Escopo e observações",kind:"area"},{key:"active",label:"Recurso no escopo ativo",kind:"check"}];if(row)fields.push({key:"reason",label:"Justificativa da alteração / retirada de escopo",kind:"area",max:1000,required:true});this._dialog(row?"Editar recurso":"Cadastrar recurso no escopo",fields,row||{active:true,environment:"Production",kind:"Database",criticality:"High"},async function(body){body.revision=row?row.revision:emptyId;body.managedAssetId=body.managedAssetId||null;await this._api("targets"+(row?"/"+row.id:""),body,row?"PUT":"POST");}.bind(this));if(assetsData.truncated)MessageBox.warning("Lista de ativos limitada aos primeiros 2.000 registros.");}catch(e){MessageBox.error(e.message);}},
    onCreateRoutine:function(){this._routine(null);},onEditRoutine:function(e){this._routine(this._row(e));},
    _routine:async function(row){try{
      const users=await this._api("recipients"),targets=this.getView().getModel("backup").getProperty("/targets");const r=row?row.routine:null;
      const fields=[{key:"targetId",label:"Recurso protegido",kind:"select",options:targets.filter(t=>t.active||r&&t.id===r.targetId).map(t=>[t.id,t.code+" — "+t.name]),required:true,disabled:!!r},{key:"name",label:"Nome da rotina",required:true,max:160},{key:"ownerUserId",label:"Responsável",kind:"select",options:users.filter(u=>u.status==="Active").map(u=>[u.id,u.fullName+" — "+u.corporateEmail]),required:true},
      {key:"frequency",label:"Periodicidade",kind:"select",options:enums.frequency,required:true},{key:"runAt",label:"Horário previsto (Brasília)",kind:"time",required:true},{key:"weekday",label:"Dia da semana (somente semanal)",kind:"select",options:enums.weekday,required:true},
      {key:"dayOfMonth",label:"Dia do mês (mensal / anual; 31 usa último dia se necessário)",kind:"number",required:true},{key:"monthOfYear",label:"Mês (somente anual; 1 a 12)",kind:"number",required:true},{key:"startOn",label:"Início da vigência da agenda",kind:"date",required:true},
      ...[["graceMinutes","Tolerância de atraso (minutos; até 10080)"],["retentionDays","Retenção planejada (dias; até 36500)"],["rpoMinutes","RPO — perda máxima de dados (minutos; até 525600)"],["rtoMinutes","RTO — meta de recuperação (minutos; até 525600)"],["restoreIntervalDays","Intervalo entre testes bem-sucedidos (dias; até 3660)"]].map(x=>({key:x[0],label:x[1],kind:"number",required:true})),
      {key:"storageLocation",label:"Localização da cópia (sem credenciais)",required:true,max:500},{key:"encryption",label:"Criptografia da cópia",kind:"select",options:enums.encryption,required:true},{key:"protection",label:"Proteção da cópia",kind:"select",options:enums.protection,required:true},{key:"controlsEvidence",label:"Referência da evidência de criptografia / isolamento",kind:"area"},{key:"policyReference",label:"Referência da política aprovada / documento interno",required:true,max:500},{key:"active",label:"Rotina ativa",kind:"check"}];
      if(r)fields.push({key:"reason",label:"Justificativa da alteração",kind:"area",required:true,max:1000});
      const initial=r?Object.assign({},r,{runAt:String(Math.floor(r.runAtMinutes/60)).padStart(2,"0")+":"+String(r.runAtMinutes%60).padStart(2,"0")}):{frequency:"Daily",runAt:"00:00",weekday:"0",dayOfMonth:1,monthOfYear:1,startOn:new Date().toLocaleDateString("sv-SE"),graceMinutes:120,retentionDays:30,rpoMinutes:1440,rtoMinutes:240,restoreIntervalDays:90,encryption:"Unknown",protection:"Unknown",active:true};
      this._dialog(r?"Editar política de backup":"Cadastrar rotina e política",fields,initial,async function(body){const parts=body.runAt.split(":").map(Number);body.runAtMinutes=parts[0]*60+parts[1];delete body.runAt;body.weekday=Number(body.weekday);body.revision=r?r.revision:emptyId;await this._api("routines"+(r?"/"+r.id:""),body,r?"PUT":"POST");}.bind(this));
    }catch(e){MessageBox.error(e.message);}},
    _recordFields:function(){return [{key:"startedAt",label:"Início (fuso do navegador: "+Intl.DateTimeFormat().resolvedOptions().timeZone+")",kind:"datetime",required:true},{key:"endedAt",label:"Término (mesmo fuso; até agora)",kind:"datetime",required:true},{key:"outcome",label:"Resultado",kind:"select",options:enums.outcome,required:true},{key:"evidence",label:"Referência da evidência (relatório, chamado ou caminho do log)",kind:"area",required:true},{key:"notes",label:"Observações e critérios utilizados",kind:"area"},{key:"followUp",label:"Ação de acompanhamento (obrigatória para falha / alerta)",kind:"area"}];},
    onRun:function(e){const row=this._row(e);if(!row.lastDueAt){MessageBox.information("A rotina ainda não possui uma ocorrência prevista até agora. Confira a vigência e a agenda.");return;}const fields=[{key:"scheduledFor",label:"Ocorrência da agenda atendida (fuso do navegador)",kind:"datetime",required:true},...this._recordFields(),{key:"recoveryPointAt",label:"Data/hora do último dado recuperável (obrigatória para sucesso)",kind:"datetime"},{key:"sizeBytes",label:"Tamanho da cópia em bytes (obrigatório para sucesso)",kind:"number"}];this._dialog("Registrar execução — "+row.routine.name,fields,{scheduledFor:row.lastDueAt,startedAt:new Date().toISOString(),endedAt:new Date().toISOString(),outcome:"Success"},async function(body){await this._api("routines/"+row.routine.id+"/runs",body);}.bind(this));},
    onRestore:async function(e){const row=this._row(e);try{const h=await this._api("routines/"+row.routine.id+"/history"),eligible=h.runs.filter(x=>x.outcome==="Success"&&!x.voided);if(!eligible.length)throw new Error("Registre primeiro uma execução bem-sucedida desta rotina.");const fields=[{key:"runId",label:"Cópia utilizada no teste",kind:"select",options:eligible.map(x=>[x.id,this._date(x.endedAt)+" — "+x.id]),required:true},...this._recordFields(),{key:"integrityVerified",label:"Integridade e critérios funcionais conferidos",kind:"check"}];fields.find(x=>x.key==="outcome").options=enums.outcome.filter(x=>x[0]!=="Warning");this._dialog("Registrar teste de restauração",fields,{startedAt:new Date().toISOString(),endedAt:new Date().toISOString(),outcome:"Success"},async function(body){await this._api("routines/"+row.routine.id+"/restore-tests",body);}.bind(this));}catch(error){MessageBox.error(error.message);}},
    onHistory:async function(e){const row=this._row(e);try{const h=await this._api("routines/"+row.routine.id+"/history"),box=new VBox().addStyleClass("sapUiSmallMargin");if(h.truncated)box.addItem(new Text({text:"Exibindo os 500 registros mais recentes de cada categoria."}));
      box.addItem(new Title({text:"Execuções",level:"H3"}));h.runs.forEach(function(x){box.addItem(new Text({text:(x.voided?"INVALIDADO • ":"")+label(enums.outcome,x.outcome)+" • Previsto: "+this._date(x.scheduledFor)+" • Término: "+this._date(x.endedAt)}).addStyleClass("sapUiSmallMarginTop"));box.addItem(new Text({text:"Ponto recuperável: "+this._date(x.recoveryPointAt)+" • Retenção planejada até: "+this._date(x.retainUntil)}));box.addItem(new Text({text:"Evidência: "+x.evidence+" | Acompanhamento: "+(x.followUp||"—")+" | Observações: "+(x.notes||"—")+" | Registrado por: "+x.createdBy}));box.addItem(new Button({text:"Arquivos de evidência",press:function(){BackupEvidence.open(this,row.routine.id,"runs",x);}.bind(this)}));box.addItem(new Button({text:"Política vigente na execução",press:function(){this._snapshot(x.policySnapshotJson);}.bind(this)}));if(!x.voided)box.addItem(new Button({text:"Invalidar registro",press:function(){d.close();this._void(row.routine.id,"runs",x.id);}.bind(this)}));else box.addItem(new Text({text:"Motivo: "+x.voidReason}));}.bind(this));if(!h.runs.length)box.addItem(new Text({text:"Nenhuma execução registrada."}));
      box.addItem(new Title({text:"Testes de restauração",level:"H3"}).addStyleClass("sapUiMediumMarginTop"));h.tests.forEach(function(x){const duration=(new Date(x.endedAt)-new Date(x.startedAt))/60000;box.addItem(new Text({text:(x.voided?"INVALIDADO • ":"")+label(enums.outcome,x.outcome)+" • "+this._date(x.endedAt)+" • Duração do teste: "+duration.toFixed(1)+" min • Meta RTO: "+x.rtoMinutesSnapshot+" min • "+(duration<=x.rtoMinutesSnapshot?"Dentro da meta de tempo":"Acima da meta de tempo")} ).addStyleClass("sapUiSmallMarginTop"));box.addItem(new Text({text:"Cópia: "+x.runId+" | Integridade conferida: "+(x.integrityVerified?"Sim":"Não")+" | Evidência: "+x.evidence+" | Acompanhamento: "+(x.followUp||"—")+" | Observações: "+(x.notes||"—")}));box.addItem(new Button({text:"Arquivos de evidência",press:function(){BackupEvidence.open(this,row.routine.id,"restore-tests",x);}.bind(this)}));if(!x.voided)box.addItem(new Button({text:"Invalidar teste",press:function(){d.close();this._void(row.routine.id,"restore-tests",x.id);}.bind(this)}));else box.addItem(new Text({text:"Motivo: "+x.voidReason}));}.bind(this));if(!h.tests.length)box.addItem(new Text({text:"Nenhum teste registrado."}));
      const d=new Dialog({title:"Histórico — "+row.routine.name,contentWidth:"60rem",content:[box],endButton:new Button({text:"Fechar",press:function(){d.close();}})});d.attachAfterClose(function(){d.destroy();});this.getView().addDependent(d);d.open();
    }catch(error){MessageBox.error(error.message);}},
    _snapshot:function(value){let text=value;try{text=JSON.stringify(JSON.parse(value),null,2);}catch(error){}const d=new Dialog({title:"Política preservada no registro da execução",contentWidth:"45rem",content:[new TextArea({value:text,editable:false,width:"100%",rows:18})],endButton:new Button({text:"Fechar",press:function(){d.close();}})});d.attachAfterClose(function(){d.destroy();});this.getView().addDependent(d);d.open();},
    // Rastreabilidade administrativa de restaurações: sem conexão com servidores dos clientes.
    _restoreApi:async function(path,body){return this._api("databases/restore-tests"+(path||""),body);},
    onRestoreAuditSelect:function(e){if(e.getParameter("key")==="restoreAudit")this.onRefreshRestoreAudit();if(e.getParameter("key")==="restoreCoverage")this.onRefreshRestoreCoverage();},
    onRefreshRestoreAudit:async function(page){
      const m=this.getView().getModel("restoreAudit");if(m.getProperty("/busy"))return;
      if(typeof page==="number")m.setProperty("/page",Math.max(1,page));
      m.setProperty("/busy",true);
      try{const data=await this._restoreApi("?page="+m.getProperty("/page"));
        (data.items||[]).forEach(function(x){x.displayStarted=this._date(x.startedAt);x.displayFinished=this._date(x.finishedAt);x.resultText=({Running:"Em execução",Scheduled:"Agendado",Passed:"Aprovado",PassedWithRemarks:"Aprovado com ressalvas",Failed:"Reprovado",Inconclusive:"Inconclusivo"})[x.result]||x.result;x.resultState=x.result==="Failed"?"Error":x.result==="Passed"?"Success":x.result==="PassedWithRemarks"?"Warning":"Information";}.bind(this));
        m.setProperty("/items",data.items||[]);m.setProperty("/total",data.total||0);m.setProperty("/page",data.page||1);m.setProperty("/error","");
      }catch(ex){m.setProperty("/error",ex.message);MessageBox.error(ex.message);}finally{m.setProperty("/busy",false);}
    },
    onRefreshRestoreCoverage:async function(){
      const m=this.getView().getModel("restoreCoverage");if(m.getProperty("/busy"))return;m.setProperty("/busy",true);
      try{const data=await this._restoreApi("/coverage");const labels={Covered:"Em dia",NeverTested:"Nunca testado",Overdue:"Vencido",NoPolicy:"Sem periodicidade definida",Failed:"Último teste com falha"};
        (data.items||[]).forEach(function(x){x.statusText=labels[x.state]||x.state;x.statusState=x.state==="Covered"?"Success":x.state==="NoPolicy"?"Warning":"Error";x.lastText=this._date(x.lastApprovedAt);x.dueText=this._date(x.nextDueAt);x.coverageDetail=(x.neverApproved?"Sem aprovação registrada · ":"Com aprovação registrada · ")+(x.noPolicy?"Prazo não definido":"Prazo definido")+(x.recentFailure?" · Falha recente":"");}.bind(this));
        Object.keys(data).forEach(function(k){m.setProperty("/"+k,data[k]);});m.setProperty("/error","");
      }catch(e){m.setProperty("/error",e.message);MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}
    },
    onLinkHistoricalRestore:async function(e){
      const row=this._auditRow(e);
      if(row.backupTargetId){MessageBox.information("Esse teste já está vinculado ao inventário.");return;}
      try{
        const data=await this._api("overview");
        const opts=[["","Selecione o banco correspondente"]].concat((data.targets||[]).filter(function(x){return x.active&&x.kind==="Database";}).map(function(x){return [x.id,x.code+" — "+x.name+" / "+x.customer];}));
        this._dialog("Vincular teste histórico — "+row.databaseName,[
          {key:"backupTargetId",label:"Recurso protegido (confirme manualmente a correspondência)",kind:"select",options:opts,required:true},
          {key:"reason",label:"Justificativa da associação para auditoria",kind:"area",required:true,max:1000}
        ],{},async function(body){
          await this._restoreApi("/"+row.id+"/link-target",{revision:row.revision,backupTargetId:body.backupTargetId,reason:body.reason});
          await this.onRefreshRestoreAudit();await this.onRefreshRestoreCoverage();
        }.bind(this));
      }catch(ex){MessageBox.error(ex.message);}
    },
    onRestoreTimeline:function(e){
      const row=this._auditRow(e);
      this._restoreApi("/"+row.id+"/timeline").then(function(data){
        const box=new VBox({width:"100%"}).addStyleClass("sapUiSmallMargin");
        if(!(data.items||[]).length)box.addItem(new Text({text:"Nenhum evento registrado para este teste."}));
        (data.items||[]).forEach(function(x){
          box.addItem(new Title({text:this._date(x.createdAt)+" · "+x.action,level:"H5"}));
          box.addItem(new Text({text:"Responsável: "+x.actor,wrapping:true}));
          box.addItem(new Text({text:x.description||"",wrapping:true}).addStyleClass("sapUiTinyMarginBottom"));
          if(x.afterJson)box.addItem(new Text({text:x.afterJson,wrapping:true}).addStyleClass("sapUiSmallMarginBottom"));
        }.bind(this));
        const d=new Dialog({title:"Histórico auditável — "+row.databaseName,contentWidth:"50rem",contentHeight:"65vh",verticalScrolling:true,content:[box],endButton:new Button({text:"Fechar",press:function(){d.close();}})});
        d.attachAfterClose(function(){d.destroy();});this.getView().addDependent(d);d.open();
      }.bind(this)).catch(function(err){MessageBox.error(err.message);});
    },
    onRestoreAuditNext:function(){const m=this.getView().getModel("restoreAudit");if(m.getProperty("/page")*30<m.getProperty("/total"))this.onRefreshRestoreAudit(m.getProperty("/page")+1);},
    onRestoreAuditPrevious:function(){const m=this.getView().getModel("restoreAudit");if(m.getProperty("/page")>1)this.onRefreshRestoreAudit(m.getProperty("/page")-1);},
    _auditRow:function(e){return e.getSource().getBindingContext("restoreAudit").getObject();},
    onCreateRestoreAudit:async function(e){
      const retest=e&&e.getSource().getBindingContext("restoreAudit")?this._auditRow(e):null;
      const now=new Date().toISOString(), earlier=new Date(Date.now()-3600000).toISOString();
      let targetOptions=[["","Sem vínculo — registro histórico"]];
      try{const catalog=await this._api("overview");targetOptions=targetOptions.concat((catalog.targets||[]).filter(function(t){return t.active&&t.kind==="Database";}).map(function(t){return [t.id,t.code+" — "+t.name];}));}
      catch(err){MessageBox.error("Não foi possível carregar o cadastro de recursos: "+err.message);return;}
      const fields=[
        {key:"backupTargetId",label:"Recurso protegido do inventário (vínculo de cobertura)",kind:"select",options:targetOptions},
        {key:"systemName",label:"Sistema / produto",required:true,max:180},
        {key:"customerName",label:"Cliente / unidade",required:true,max:180},
        {key:"databaseName",label:"Nome do banco",required:true,max:180},
        {key:"engine",label:"SGBD e versão (ex.: PostgreSQL 16)",required:true,max:50},
        {key:"criticality",label:"Criticidade",kind:"select",options:enums.criticality,required:true},
        {key:"sourceServer",label:"Servidor de origem (referência; sem credenciais)",required:true,max:253},
        {key:"targetEnvironment",label:"Ambiente de restauração isolado",required:true,max:50},
        {key:"targetServer",label:"Servidor de destino",required:true,max:253},
        {key:"backupReference",label:"Identificador / localização do backup (sem segredo)",required:true,max:1000},
        {key:"backupTakenAt",label:"Data/hora da cópia",kind:"datetime",required:true},
        {key:"startedAt",label:"Início real do teste",kind:"datetime",required:true},
        {key:"rpoTargetMinutes",label:"Meta RPO (minutos; opcional)",kind:"number"},
        {key:"rtoTargetMinutes",label:"Meta RTO (minutos; opcional)",kind:"number"},
        {key:"executor",label:"Responsável executor",required:true,max:254},
        {key:"ticketReference",label:"Chamado / referência da mudança",required:true,max:250},
        {key:"notes",label:"Objetivo, procedimento e observações",kind:"area",max:2000}
      ];
      const initial=retest?{backupTargetId:retest.backupTargetId||"",systemName:retest.systemName,customerName:retest.customerName,databaseName:retest.databaseName,engine:retest.engine,criticality:retest.criticality,sourceServer:retest.sourceServer,targetEnvironment:retest.targetEnvironment,targetServer:retest.targetServer,backupReference:retest.backupReference,backupTakenAt:retest.backupTakenAt,startedAt:now,rpoTargetMinutes:retest.rpoTargetMinutes,rtoTargetMinutes:retest.rtoTargetMinutes,executor:retest.executor,ticketReference:retest.ticketReference,notes:"Reteste do registro "+retest.id}: {criticality:"High",backupTakenAt:earlier,startedAt:now};
      this._dialog(retest?"Registrar reteste de restauração":"Novo teste de restauração",fields,initial,async function(body){body.retestOfId=retest?retest.id:null;body.backupTargetId=body.backupTargetId||null;await this._restoreApi("",body);await this.onRefreshRestoreAudit();}.bind(this));
    },
    onFinishRestoreAudit:function(e){
      const row=this._auditRow(e),opts=[["Passed","Aprovado"],["PassedWithRemarks","Aprovado com ressalvas"],["Failed","Reprovado"],["Inconclusive","Inconclusivo"]],checks=[["Passed","Aprovado"],["Failed","Reprovado"],["NotApplicable","Não aplicável"]];
      const fields=[{key:"finishedAt",label:"Término efetivo do teste",kind:"datetime",required:true},
        ...[["accessCheck","Acesso ao banco restaurado"],["schemaCheck","Schemas e objetos"],["dataCheck","Consistência de dados"],["applicationCheck","Validação da aplicação"]].map(function(x){return {key:x[0],label:x[1],kind:"select",options:checks,required:true};}),
        {key:"result",label:"Resultado consolidado",kind:"select",options:opts,required:true},
        {key:"validator",label:"Responsável pela validação",required:true,max:254},
        {key:"evidenceReference",label:"Referência da evidência / logs (obrigatório)",required:true,max:1000},
        {key:"failureDescription",label:"Falhas / causa provável (obrigatório se falhou/inconclusivo)",kind:"area",max:2000},
        {key:"correctiveAction",label:"Ação corretiva (obrigatória se falhou/inconclusivo)",kind:"area",max:2000},
        {key:"correctionOwner",label:"Responsável pela correção",max:254},
        {key:"correctionDueAt",label:"Prazo da correção",kind:"datetime"},
        {key:"notes",label:"Ressalvas, justificativas e observações",kind:"area",max:2000}
      ];
      this._dialog("Encerrar teste: "+row.databaseName,fields,{finishedAt:new Date().toISOString(),accessCheck:"Passed",schemaCheck:"Passed",dataCheck:"Passed",applicationCheck:"Passed",result:"Passed"},async function(body){
        if(["Failed","Inconclusive"].includes(body.result)&&(!body.failureDescription||!body.correctiveAction||!body.correctionOwner||!body.correctionDueAt))throw new Error("Falha ou teste inconclusivo exige descrição, ação, responsável e prazo.");
        if(body.result==="PassedWithRemarks"&&!body.notes)throw new Error("Informe as ressalvas nas observações.");
        body.revision=row.revision;await this._restoreApi("/"+row.id+"/finish",body);await this.onRefreshRestoreAudit();
      }.bind(this));
    },
    onShowRestoreAudit:function(e){const row=this._auditRow(e);this._restoreApi("/"+row.id).then(function(x){
      const lines=[["Recurso vinculado",x.backupTargetId],["Sistema",x.systemName],["Cliente",x.customerName],["Banco",x.databaseName],["SGBD",x.engine],["Criticidade",x.criticality],["Origem",x.sourceServer],["Destino",x.targetEnvironment+" / "+x.targetServer],["Cópia",x.backupReference],["Chamado",x.ticketReference],["Executor",x.executor],["Validador",x.validator],["Início",this._date(x.startedAt)],["Conclusão",this._date(x.finishedAt)],["Resultado",x.result],["RPO (meta)",x.rpoTargetMinutes],["RTO (meta)",x.rtoTargetMinutes],["Duração (min)",x.actualRecoveryMinutes],["Acesso",x.accessCheck],["Estrutura",x.schemaCheck],["Dados",x.dataCheck],["Aplicação",x.applicationCheck],["Evidência",x.evidenceReference],["Falha",x.failureDescription],["Ação corretiva",x.correctiveAction],["Responsável correção",x.correctionOwner],["Prazo correção",this._date(x.correctionDueAt)],["Reteste de",x.retestOfId],["Observações",x.notes],["Criado por",x.createdBy],["Data cadastro",this._date(x.createdAt)]];
      const box=new VBox({width:"100%"}).addStyleClass("sapUiSmallMargin");lines.forEach(function(line){box.addItem(new Label({text:line[0]}));box.addItem(new Text({text:String(line[1]??"—"),wrapping:true}).addStyleClass("sapUiTinyMarginBottom"));});
      const dlg=new Dialog({title:"Dossiê do teste — "+x.databaseName,contentWidth:"45rem",contentHeight:"65vh",verticalScrolling:true,content:[box],endButton:new Button({text:"Fechar",press:function(){dlg.close();}})});dlg.attachAfterClose(function(){dlg.destroy();});this.getView().addDependent(dlg);dlg.open();
    }.bind(this)).catch(function(err){MessageBox.error(err.message);});},
    _void:function(routineId,type,id){this._dialog("Invalidar registro preservando o histórico",[{key:"reason",label:"Justificativa da invalidação",kind:"area",required:true,max:1000}],{},async function(body){await this._api("routines/"+routineId+"/"+type+"/"+id+"/void",body);}.bind(this));}
  });
});
