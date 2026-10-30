sap.ui.define([
  "sap/ui/core/mvc/Controller","sap/ui/model/json/JSONModel","sap/m/MessageBox","sap/m/Dialog","sap/m/VBox","sap/m/Label","sap/m/Input","sap/m/TextArea","sap/m/Button","sap/m/Select","sap/ui/core/Item","sap/m/CheckBox","sap/m/Text","sap/m/SearchField","sap/m/MessageToast","sap/m/DateTimePicker"
],function(Controller,JSONModel,MessageBox,Dialog,VBox,Label,Input,TextArea,Button,Select,Item,CheckBox,Text,SearchField,Toast,DateTimePicker){
  "use strict";
  const states={Queued:["Na fila","Information"],Running:["Gerando","Warning"],Ready:["Disponível","Success"],Failed:["Falhou","Error"],Expired:["Expirado","None"],Unavailable:["Arquivo indisponível","Warning"]};
  const env={Production:"Produção",Homologation:"Homologação",Development:"Desenvolvimento"};
  const codes={TEMP_FILE_UNAVAILABLE:"O arquivo temporário não está mais disponível. Solicite uma nova geração.",STORAGE_LIMIT:"Limite de armazenamento atingido. Aguarde a expiração dos arquivos ou ajuste a capacidade no servidor.",SUCCESS:"Concluído",GENERATION_FAILED:"Confira a conexão, permissões do PostgreSQL, versão do pg_dump, certificado, armazenamento, tempo e tamanho limite no servidor.",WORKER_INTERRUPTED:"Executor interrompido. Solicite uma nova geração.",ACCESS_REVOKED:"Permissão removida antes da execução."};
  return Controller.extend("brgaap.sga.controller.DatabaseBackupList",{
    onInit:function(){this.getView().setModel(new JSONModel({items:[],jobs:[],page:1,total:0,isAdmin:false,busy:false,summary:{},search:"",executorReady:false,temporary:false,deliveryText:"",downloading:false,deliveries:[],deliveryPage:1,deliveryTotal:0,deliverySummary:{requested:0,approved:0,delivered:0,acknowledged:0,revoked:0,rejected:0}}),"dbbackup");this.getOwnerComponent().getRouter().getRoute("databaseBackups").attachPatternMatched(this.onRefresh,this);},
    onExit:function(){clearTimeout(this._timer);},
    _api:async function(path,body,method){const token=await this.getOwnerComponent().getAccessToken();const r=await fetch("/api/v1/backups/databases"+path,{method:method||(body?"POST":"GET"),headers:{Authorization:"Bearer "+token,"Content-Type":"application/json"},cache:"no-store",body:body?JSON.stringify(body):undefined});const data=await r.json().catch(()=>({}));if(!r.ok)throw new Error(data.message||data.detail||data.title||"Falha na operação ("+r.status+").");return data;},
    _row:function(e){return e.getSource().getBindingContext("dbbackup").getObject();},
    _date:function(s){return s?new Date(s).toLocaleString("pt-BR",{timeZone:"America/Sao_Paulo"}):"—";},
    onBack:function(){this.getOwnerComponent().getRouter().navTo("backups");},
    onRefresh:async function(){const m=this.getView().getModel("dbbackup");if(m.getProperty("/busy"))return;clearTimeout(this._timer);m.setProperty("/busy",true);try{
      const list=await this._api(""),result=await this._api("/jobs?page="+m.getProperty("/page"));
       const deliveryResult=await this._api("/deliveries?page="+m.getProperty("/deliveryPage"));
       const deliveryStates={Requested:["Solicitada","Information"],Approved:["Aprovada","Success"],Rejected:["Rejeitada","Error"],Delivered:["Disponibilizada","Warning"],Acknowledged:["Recebimento registrado","Success"],Revoked:["Acesso revogado","None"]};
       deliveryResult.items.forEach(x=>{const st=deliveryStates[x.state]||[x.state,"None"];x.stateText=st[0];x.stateColor=st[1];x.createdText=this._date(x.createdAt);x.deliveredText=this._date(x.deliveredAt);x.recipientTypeText=({Development:"Desenvolvimento",QA:"QA",Customer:"Cliente",Other:"Outro"})[x.recipientType]||x.recipientType;});
       m.setProperty("/deliveries",deliveryResult.items);m.setProperty("/deliveryTotal",deliveryResult.total);
      m.setProperty("/executorReady",!!list.executorReady);m.setProperty("/temporary",list.deliveryMode==="Temporary");
      m.setProperty("/deliveryText",list.deliveryMode==="Temporary"?"Download para o computador · arquivo temporário no servidor por até "+list.retentionHours+" hora(s) · limite por arquivo: "+(list.maxBytes/1024/1024).toFixed(0)+" MB.":"Gere o arquivo e use o botão Baixar quando estiver disponível.");
      list.items.forEach(x=>{x.environmentText=env[x.environment]||x.environment;});
      result.items.forEach(x=>{const s=states[x.state]||[x.state,"None"];x.stateText=s[0];x.stateColor=s[1];x.createdText=this._date(x.createdAt);x.expiresText=this._date(x.expiresAt);x.sizeText=x.sizeBytes?(x.sizeBytes/1024/1024).toFixed(1)+" MB":"—";x.environmentText=env[x.environment];x.resultText=codes[x.resultCode]||"";});
      const term=(m.getProperty("/search")||"").toLowerCase();m.setProperty("/items",list.items.filter(x=>!term||(x.name+" "+x.environmentText).toLowerCase().includes(term)));m.setProperty("/isAdmin",list.isAdmin);m.setProperty("/truncated",list.truncated);m.setProperty("/jobs",result.items);m.setProperty("/total",result.total);
      m.setProperty("/summary",{sources:list.items.length,requestable:list.items.filter(x=>x.canRequest).length,downloadable:list.items.filter(x=>x.canDownload).length});
      const route=this.getOwnerComponent().getRouter().getHashChanger().getHash();if(route==="backups/databases")this._timer=setTimeout(this.onRefresh.bind(this),15000);
    }catch(e){MessageBox.error(e.message);}finally{m.setProperty("/busy",false);}},
    onPrevious:function(){const m=this.getView().getModel("dbbackup");m.setProperty("/page",Math.max(1,m.getProperty("/page")-1));this.onRefresh();},
    onNext:function(){const m=this.getView().getModel("dbbackup");m.setProperty("/page",m.getProperty("/page")+1);this.onRefresh();},
    _dialog:function(title,content,save){const d=new Dialog({title:title,contentWidth:"48rem",content:[content],beginButton:new Button({text:"Salvar",type:"Emphasized",press:async()=>{if(d.getBusy())return;d.setBusy(true);try{await save();d.close();await this.onRefresh();}catch(e){MessageBox.error(e.message);}finally{if(!d.isDestroyed())d.setBusy(false);}}}),endButton:new Button({text:"Cancelar",press:()=>{if(!d.getBusy())d.close();}})});d.attachAfterClose(()=>d.destroy());this.getView().addDependent(d);d.open();return d;},
    onCreate:function(){this._edit({active:true,environment:"Homologation",revision:"00000000-0000-0000-0000-000000000000"});},
    onEdit:async function(e){try{const id=this._row(e).id,data=await this._api("/administration");const row=data.sources.find(x=>x.id===id);if(!row)throw new Error("Cadastro não encontrado.");this._edit(row);}catch(error){MessageBox.error(error.message);}},
    _edit:function(row){
      const box=new VBox().addStyleClass("sapUiSmallMargin"),name=new Input({value:row.name||"",maxLength:180}),environment=new Select({selectedKey:row.environment,items:Object.keys(env).map(k=>new Item({key:k,text:env[k]}))}),server=new Input({value:row.server||"",maxLength:253,placeholder:"postgres-server-sas01.postgres.database.azure.com"}),port=new Input({value:String(row.port||5432),type:"Number",width:"10rem"}),database=new Input({value:row.databaseName||"",maxLength:63,placeholder:"Ex.: SGA-PROD"}),username=new Input({value:row.username||"",maxLength:254,placeholder:"Conta PostgreSQL autorizada a exportar o banco"}),password=new Input({value:"",type:"Password",maxLength:4096,placeholder:row.passwordConfigured?"Deixe vazio para manter a senha atual":"Informe a senha do banco"}),active=new CheckBox({text:"Cadastro ativo",selected:row.active}),reason=new TextArea({width:"100%",maxLength:1000,rows:3});
      password.addEventDelegate({onAfterRendering:function(){const element=password.getFocusDomRef();if(element)element.setAttribute("autocomplete","new-password");}});
      if(row.legacyReference)box.addItem(new Text({text:"Este cadastro usa a configuração por referência. Para passar a configurar pela tela, preencha os dados e a senha uma vez. O acesso anterior funciona até você salvar a conversão."}));
      [["Sistema / cliente",name],["Ambiente",environment],["Servidor PostgreSQL (somente hostname)",server],["Porta",port],["Nome do banco de dados",database],["Usuário do banco",username],[row.passwordConfigured?"Nova senha (opcional)":"Senha do banco",password],["",active],["Justificativa",reason]].forEach(v=>{if(v[0])box.addItem(new Label({text:v[0],labelFor:v[1]}));box.addItem(v[1]);});
      box.addItem(new Text({text:row.passwordConfigured?"Senha configurada. Por segurança, ela nunca é devolvida à tela.":"A senha será criptografada no servidor e não será exibida novamente. Somente o administrador configura conexões; a liberação para solicitar e baixar permanece separada."}));
      this._dialog(row.id?"Editar banco":"Cadastrar banco PostgreSQL",box,async()=>{
        if(!name.getValue().trim()||!server.getValue().trim()||!database.getValue().trim()||!username.getValue().trim())throw new Error("Preencha sistema, servidor, banco e usuário.");
        if(Number(port.getValue())!==5432)throw new Error("Para Azure PostgreSQL Flexible Server, informe a porta 5432.");
        if(!row.passwordConfigured&&!password.getValue())throw new Error("Informe a senha do banco.");
        if(!reason.getValue().trim())throw new Error("Informe a justificativa.");
        await this._api(row.id?"/"+row.id:"",{name:name.getValue().trim(),environment:environment.getSelectedKey(),server:server.getValue().trim(),port:Number(port.getValue()),databaseName:database.getValue().trim(),username:username.getValue().trim(),password:password.getValue()||null,active:active.getSelected(),revision:row.revision,reason:reason.getValue()},row.id?"PUT":"POST");
        password.setValue("");
      });
    },
    onPermissions:async function(e){try{const row=this._row(e),data=await this._api("/"+row.id+"/grants"),options=await this._api("/administration"),box=new VBox().addStyleClass("sapUiSmallMargin"),choices=new Map();
      box.addItem(new Text({text:"O usuário também precisa ter acesso ao módulo Backups. Solicitar e baixar são permissões independentes. Quem pode baixar acessa os backups disponíveis deste banco, incluindo solicitações de outros usuários. Administradores gerais possuem acesso integral."}));
      const users=new Map(options.users.map(x=>[x.id,{userId:x.id,fullName:x.fullName,corporateEmail:x.corporateEmail}]));data.users.forEach(x=>users.set(x.userId,x));
      if(options.users.length>2000||users.size>500)box.addItem(new Text({text:"A lista tem muitos usuários. Esta tela permite até 500 liberações por banco; usuários fora das primeiras 2000 contas ativas não são oferecidos nesta versão."}));
      const entries=[];for(const u of users.values()){const grant=data.users.find(x=>x.userId===u.userId)||{},r=new CheckBox({text:"Solicitar",selected:!!grant.canRequest}),d=new CheckBox({text:"Baixar",selected:!!grant.canDownload}),v=new VBox({items:[new Text({text:u.fullName+" — "+u.corporateEmail}),r,d]}).addStyleClass("sapUiSmallMarginTop");entries.push({text:(u.fullName+" "+u.corporateEmail).toLowerCase(),box:v});choices.set(u.userId,{r:r,d:d});}
      box.addItem(new SearchField({placeholder:"Buscar usuário cadastrado",liveChange:e=>{const term=e.getParameter("newValue").toLowerCase();entries.forEach(x=>x.box.setVisible(x.text.includes(term)));}}));entries.forEach(x=>box.addItem(x.box));const reason=new TextArea({width:"100%",maxLength:1000,rows:3,placeholder:"Justificativa obrigatória"});box.addItem(reason);
      this._dialog("Permissões — "+row.name,box,async()=>{if(!reason.getValue().trim())throw new Error("Informe a justificativa.");const selected=[];choices.forEach((v,id)=>{if(v.r.getSelected()||v.d.getSelected())selected.push({userId:id,canRequest:v.r.getSelected(),canDownload:v.d.getSelected()});});await this._api("/"+row.id+"/grants",{revision:data.revision,users:selected,reason:reason.getValue()},"PUT");});
    }catch(error){MessageBox.error(error.message);}},
    onRequest:function(e){const row=this._row(e),reason=new TextArea({width:"100%",maxLength:1000,rows:4,placeholder:"Finalidade e referência do chamado / autorização"}),box=new VBox({items:[new Text({text:"Gerar cópia completa de "+row.name+" ("+row.environmentText+"). O arquivo contém os dados do banco. A operação pode consumir recursos do servidor."}),reason]}).addStyleClass("sapUiSmallMargin");const dialog=this._dialog("Solicitar backup",box,async()=>{if(!reason.getValue().trim())throw new Error("Informe a finalidade.");await this._api("/"+row.id+"/requests",{reason:reason.getValue()});});dialog.getBeginButton().setText("Gerar backup");},
    onDownload:async function(e){if(this._downloading)return;const row=this._row(e);let handle,writable;this._downloading=true;this.getView().getModel("dbbackup").setProperty("/downloading",true);try{
      // Acquire the picker during the user gesture, then stream large files directly to disk.
      if(window.showSaveFilePicker)handle=await window.showSaveFilePicker({suggestedName:"SGA-"+row.id.replace(/-/g,"")+".backup"});
      else if(row.sizeBytes>256*1024*1024)throw new Error("Para arquivos acima de 256 MB, utilize Microsoft Edge ou Chrome com suporte a gravação direta em disco.");
      const token=await this.getOwnerComponent().getAccessToken(),response=await fetch("/api/v1/backups/databases/jobs/"+row.id+"/download",{cache:"no-store",headers:{Authorization:"Bearer "+token}});
      if(!response.ok){const data=await response.json().catch(()=>({}));throw new Error(data.message||data.title||"Não foi possível baixar o arquivo.");}
      if(handle){writable=await handle.createWritable();await response.body.pipeTo(writable);writable=null;}
      else{const blob=await response.blob(),url=URL.createObjectURL(blob),a=document.createElement("a");a.href=url;a.download="SGA-"+row.id.replace(/-/g,"")+".backup";a.click();setTimeout(()=>URL.revokeObjectURL(url),60000);}
    }catch(error){if(writable)await writable.abort().catch(()=>{});if(error.name!=="AbortError")MessageBox.error(error.message);}finally{this._downloading=false;this.getView().getModel("dbbackup").setProperty("/downloading",false);}}
    ,onDeliveryPrev:function(){const m=this.getView().getModel("dbbackup");m.setProperty("/deliveryPage",Math.max(1,m.getProperty("/deliveryPage")-1));this.onRefresh();},
    onDeliveryNext:function(){const m=this.getView().getModel("dbbackup");m.setProperty("/deliveryPage",m.getProperty("/deliveryPage")+1);this.onRefresh();},
    onDeliveryCreate:function(){
      const select=(arr)=>new Select({width:"100%",items:arr.map(x=>new Item({key:x[0],text:x[1]}))});
      const systemName=new Input({width:"100%",maxLength:180,placeholder:"Ex.: SIPEF / SES-PE"});
      const serverName=new Input({width:"100%",maxLength:253,placeholder:"Ex.: postgres-server-sas01.postgres.database.azure.com"});
      const databaseName=new Input({width:"100%",maxLength:180,placeholder:"Ex.: SIPEF_SES_PE_PROD"});
      const environment=select([["Production","Produção"],["Homologation","Homologação"],["Development","Desenvolvimento"]]);
      const purpose=new TextArea({width:"100%",maxLength:2000,rows:4});
      const ticket=new Input({width:"100%",maxLength:250});
      const recipientType=select([["Development","Desenvolvimento"],["QA","Qualidade (QA)"],["Customer","Cliente"],["Other","Outro"]]);
      const recipientName=new Input({width:"100%",maxLength:180});
      const recipientContact=new Input({width:"100%",maxLength:254});
      const classification=select([["Internal","Interno"],["Confidential","Confidencial"],["Restricted","Restrito"]]);
      const safeguards=new TextArea({width:"100%",rows:3,maxLength:2000,placeholder:"Ex.: autorização, mascaramento de dados, canal seguro e prazo de acesso"});
      const box=new VBox().addStyleClass("sapUiSmallMargin");
      [["Sistema / cliente",systemName],["Servidor de origem (referência, sem conexão)",serverName],["Nome do banco",databaseName],["Ambiente",environment],["Finalidade detalhada",purpose],["Chamado ou referência da autorização",ticket],["Tipo de destinatário",recipientType],["Nome do destinatário",recipientName],["Contato do destinatário",recipientContact],["Classificação dos dados",classification],["Medidas de proteção",safeguards]].forEach(([name,c])=>{box.addItem(new Label({text:name,labelFor:c,required:true}));box.addItem(c);});
      box.addItem(new Text({text:"A abertura registra o pedido para análise. Nenhum backup é gerado ou entregue automaticamente."}));
      const dialog=this._dialog("Solicitar disponibilização de backup",box,async()=>{
        const body={sourceId:null,systemName:systemName.getValue().trim(),serverName:serverName.getValue().trim(),databaseName:databaseName.getValue().trim(),environment:environment.getSelectedKey(),purpose:purpose.getValue().trim(),ticketReference:ticket.getValue().trim(),recipientType:recipientType.getSelectedKey(),recipientName:recipientName.getValue().trim(),recipientContact:recipientContact.getValue().trim(),dataClassification:classification.getSelectedKey(),safeguards:safeguards.getValue().trim()};
        if(!body.systemName||!body.serverName||!body.databaseName||!body.purpose||!body.ticketReference||!body.recipientName||!body.recipientContact||!body.safeguards)throw new Error("Preencha todos os campos obrigatórios.");
        await this._api("/deliveries",body);Toast.show("Solicitação registrada para análise.");
      });dialog.getBeginButton().setText("Registrar solicitação");
    },
    onDeliveryAction:function(e){
      const item=e.getSource().getBindingContext("dbbackup").getObject();
      if(!this.getView().getModel("dbbackup").getProperty("/isAdmin")){MessageBox.error("Ação restrita ao administrador.");return;}
      const options=({Requested:[["approve","Aprovar"],["reject","Rejeitar"]],Approved:[["deliver","Registrar disponibilização"]],Delivered:[["acknowledge","Registrar confirmação de recebimento"],["revoke","Registrar revogação"]],Acknowledged:[["revoke","Registrar revogação"]]})[item.state]||[];
      if(!options.length){MessageBox.information("Não há ações disponíveis para este estado.");return;}
      const type=new Select({width:"100%",items:options.map(([k,v])=>new Item({key:k,text:v}))});
      const reason=new TextArea({width:"100%",rows:3,maxLength:2000});
      const channel=new Select({width:"100%",items:[["SFTP","SFTP"],["CorporateChannel","Canal corporativo"],["SecurePortal","Portal seguro"],["Other","Outro canal autorizado"]].map(([k,v])=>new Item({key:k,text:v}))});
      const reference=new Input({width:"100%",maxLength:1000,placeholder:"Protocolo, caminho ou referência sem credenciais"});
      const expires=new DateTimePicker({width:"100%",dateValue:new Date(Date.now()+24*3600000),displayFormat:"dd/MM/yyyy HH:mm"});
      const jobId=new Input({width:"100%",placeholder:"UUID do job correspondente (opcional)"});
      const box=new VBox().addStyleClass("sapUiSmallMargin");
      [["Ação",type],["Justificativa ou evidência",reason],["Canal de disponibilização",channel],["Referência da entrega",reference],["Expiração do acesso",expires],["Job do backup (opcional)",jobId]].forEach(([label,c],idx)=>{const delivery=idx>=2;const visible=()=>!delivery||type.getSelectedKey()==="deliver";box.addItem(new Label({text:label,labelFor:c,visible:visible()}));box.addItem(c);if(delivery){c.setVisible(visible());c.data("labelControl",box.getItems()[box.getItems().length-2]);}});
      type.attachChange(()=>[channel,reference,expires,jobId].forEach(c=>{const visible=type.getSelectedKey()==="deliver";c.setVisible(visible);c.data("labelControl").setVisible(visible);}));
      box.addItem(new Text({text:"Registro administrativo: esta ação não transfere arquivos nem confirma automaticamente o recebimento externo."}));
      this._dialog("Rastreabilidade — "+item.sourceName,box,async()=>{
        const selected=type.getSelectedKey(),data={revision:item.revision,action:selected,reason:reason.getValue().trim(),channel:null,reference:null,expiresAt:null,jobId:null};
        if(!data.reason)throw new Error("Informe a justificativa ou evidência da ação.");
        if(selected==="deliver"){
          data.channel=channel.getSelectedKey();data.reference=reference.getValue().trim();const dt=expires.getDateValue();if(!dt||dt<=new Date()||!data.reference)throw new Error("Informe referência da entrega e prazo de expiração futuro.");data.expiresAt=dt.toISOString();
          if(jobId.getValue().trim()){if(!/^[0-9a-f]{8}-[0-9a-f-]{27}$/i.test(jobId.getValue().trim()))throw new Error("UUID do job inválido.");data.jobId=jobId.getValue().trim();}
        }
        await this._api("/deliveries/"+item.id+"/actions",data);Toast.show("Evento registrado na auditoria.");
      });
    },
    onDeliveryDetail:function(e){
      const item=e.getSource().getBindingContext("dbbackup").getObject();const box=new VBox().addStyleClass("sapUiSmallMargin");
      [["Sistema",item.systemName||item.sourceName],["Servidor de origem",item.serverName],["Banco de dados",item.databaseName],["Ambiente",env[item.environment]||item.environment],["Solicitado em",item.createdText],["Solicitante",item.createdBy],["Finalidade",item.purpose],["Referência",item.ticketReference],["Destinatário",item.recipientName+" — "+item.recipientContact],["Tipo",item.recipientTypeText],["Classificação",item.dataClassification],["Medidas de proteção",item.safeguards],["Situação",item.stateText],["Aprovador",item.approvedBy],["Aprovado em",this._date(item.approvedAt)],["Justificativa de aprovação",item.approvalReason],["Canal da entrega",item.deliveryChannel],["Referência da entrega",item.deliveryReference],["Disponibilizado por",item.deliveredBy],["Disponibilizado em",this._date(item.deliveredAt)],["Validade",this._date(item.accessExpiresAt)],["Confirmação de recebimento",item.acknowledgementEvidence],["Recebimento registrado em",this._date(item.acknowledgedAt)],["Evidência da revogação",item.revocationEvidence],["Revogado em",this._date(item.revokedAt)],["Job relacionado",item.jobId]].forEach(([label,value])=>{box.addItem(new Label({text:label}));box.addItem(new Text({text:value||"—",wrapping:true}));});
      const d=new Dialog({title:"Detalhes da solicitação",contentWidth:"55rem",contentHeight:"75vh",verticalScrolling:true,content:[box],endButton:new Button({text:"Fechar",press:()=>d.close()})});d.attachAfterClose(()=>d.destroy());this.getView().addDependent(d);d.open();
    },
  });
});
