const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const root=path.resolve(__dirname,'../..');
const manifest=JSON.parse(fs.readFileSync(path.join(root,'frontend/webapp/manifest.json'),'utf8'));
const routes=manifest['sap.ui5'].routing.routes;
assert(routes.some(r=>r.name==='lgpdActions' && r.pattern.includes('privacy/actions')));
assert(manifest['sap.ui5'].routing.targets.lgpdActions.viewName==='LgpdActions');
const controller=fs.readFileSync(path.join(root,'frontend/webapp/controller/LgpdActions.controller.js'),'utf8');
for(const f of ['onSave','onStart','onAddEvidence','onSubmit','onApprove','onReturn','onHistory'])
  assert(controller.includes(f+':') || controller.includes(f+': '),'Handler não encontrado: '+f);
const view=fs.readFileSync(path.join(root,'frontend/webapp/view/LgpdActions.view.xml'),'utf8');
for(const f of ['onSave','onStart','onAddEvidence','onSubmit','onApprove','onReturn','onHistory'])
  assert(view.includes('press=".'+f+'"'),'Evento não vinculado: '+f);
const app=fs.readFileSync(path.join(root,'frontend/webapp/view/App.view.xml'),'utf8');
assert(app.includes('key="lgpdActions"'));
console.log('LGPD 1.40 UI5: rota, menu e ações de workflow integrados.');
