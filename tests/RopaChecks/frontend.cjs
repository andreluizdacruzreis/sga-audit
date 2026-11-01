const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
function load(file, dependencies) {
  let exported;
  const sandbox = {sap:{ui:{define:(names,factory)=>{exported=factory(...names.map(n=>dependencies[n]||{}));}}}, console};
  vm.runInNewContext(fs.readFileSync(path.join(root,file),'utf8'),sandbox,{filename:file});
  return exported;
}
const permissions=load('frontend/webapp/model/RolePermissions.js');
assert.equal(permissions.build(['SGA.User'],false,['Privacy']).canPrivacy,true);
assert.equal(permissions.build(['SGA.User'],false,[]).canPrivacy,false);
assert.equal(permissions.build(['SGA.User'],true,['Privacy']).canPrivacy,false);
const controller=load('frontend/webapp/controller/Ropa.controller.js',{'sap/ui/core/mvc/Controller':{extend:(name,obj)=>obj}});
const fields={'/draft':{name:'Tratamento de exemplo',agentRole:'CONTROLLER'},'/dataCategoriesText':'Contato; S: saúde; Identificação',
'/subjectCategoriesText':'candidatos; colaboradores','/securityMeasuresText':'criptografia; controle de acesso'};
const payload=controller._payload.call({_model:()=>({getProperty:(key)=>fields[key]})});
assert.equal(payload.dataCategories.length,3);
assert.equal(payload.dataCategories[1].sensitive,true);
assert.equal(payload.dataCategories[1].name,'saúde');
assert.equal(payload.dataCategories[0].sensitive,false);
assert.equal(payload.subjectCategories.length,2);
assert.equal(payload.securityMeasures.length,2);
console.log('ROPA UI5: permissões e categorias genéricas validadas.');

// Nova tela: o link para uma operação usa a rota existente do inventário,
// repassando apenas o código (sem dados de titulares).
const dashboard=load('frontend/webapp/controller/RopaDashboard.controller.js',
  {'sap/ui/core/mvc/Controller':{extend:(name,obj)=>obj}});
let route, params;
dashboard.onOpenItem.call({
  getOwnerComponent:()=>({getRouter:()=>({navTo:(r,p)=>{route=r;params=p;}})})
}, {getSource:()=>({getBindingContext:()=>({getObject:()=>({code:'ROP-000004'})})})});
assert.equal(route,'ropa');
assert.equal(params['?query'].q,'ROP-000004');
const manifest=JSON.parse(fs.readFileSync(path.join(root,'frontend/webapp/manifest.json'),'utf8'));
const routes=manifest['sap.ui5'].routing.routes;
assert(routes.some(x=>x.name==='ropaDashboard' && x.pattern==='privacy/dashboard'));
assert(routes.some(x=>x.name==='ropa' && x.pattern.includes('?query:')));
console.log('ROPA Dashboard: roteamento protegido e navegação ao inventário validados.');
