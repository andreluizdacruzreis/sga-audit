const fs=require('node:fs');
const assert=require('node:assert/strict');
const path=require('node:path');
const root=path.resolve(__dirname,'../..');
const view=fs.readFileSync(path.join(root,'frontend/webapp/view/LgpdActions.view.xml'),'utf8');
const controller=fs.readFileSync(path.join(root,'frontend/webapp/controller/LgpdActions.controller.js'),'utf8');
const api=fs.readFileSync(path.join(root,'backend/src/SGA.Api/LgpdActionEndpoints.cs'),'utf8');
for(const f of ['onQuickOverdue','onQuick7Days','onClearFilters']) {
  assert(view.includes('press=".'+f+'"'), 'Botão de filtro sem ação: '+f);
  assert(controller.includes(f+':'), 'Controlador sem ação: '+f);
}
for(const f of ['statusFilter','priorityFilter','dueFilter']) {
  assert(view.includes('lgpdActions>/'+f),'Filtro não exibido: '+f);
  assert(controller.includes('"/'+f+'"'),'Filtro não usado no controlador: '+f);
}
for(const f of ['OVERDUE','NEXT_7','NEXT_30']) {
  assert(view.includes('key="'+f+'"'));
  assert(api.includes('due == "'+f+'"'));
}
assert(controller.includes('map(displayPlan)'));
assert(view.includes('dueValueState'));
assert(api.includes('LgpdActionDeadlineRules.Classify'));
console.log('LGPD 1.40.1: filtros, alertas e vínculos UI5/API OK.');
